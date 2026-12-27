using Simulator.Engine;

namespace Simulator.App;

/// <summary>
/// Build step 6: a year at the factory. What the factory doesn't make comes in through the gate, the machines, tools
/// and building wear, and everyone takes paid leave. The run starts before the year, so the line is full when its books
/// open and full again when they close. The books are shown month by month beside step 1's, then c by line, the wear
/// by machine, and the hours worked and credited.
/// </summary>
internal static class YearAtFactory
{
    public static Page Build(Scenario scenario, Messages m)
    {
        var clock = scenario.Clock;
        var year = scenario.Year ?? throw new ScenarioException("A year at the factory needs the year its books are kept for.");
        var means = MeansOfProduction.Open(scenario);
        var key = means.Key;
        var simulation = new Simulation(scenario.Definitions, scenario.World, clock, scenario.Production, means);
        var (from, to) = (clock.Midnight(year.From), clock.Midnight(year.To.AddDays(1)));
        simulation.RunTo(from);
        var opening = simulation.OpenRuns.Select(r => r.Crate).Distinct().Count();
        simulation.RunTo(to);
        var closing = simulation.OpenRuns.Select(r => r.Crate).Distinct().Count();
        var books = simulation.Books(from, to);
        var step1 = UnitBooks.Open(scenario.Unit, key);
        bool In(long tick) => tick >= from && tick < to;
        string Date(DateOnly date) => date.ToString("ddd d MMM yyyy");

        var page = new Page();
        page.Text(m.Get("year.intro",
            ("start", Date(clock.StartDate)), ("from", Date(year.From)), ("to", Date(year.To)),
            ("opening", opening.ToString()), ("closing", closing.ToString())));

        // Month by month, then the year, then step 1's books.
        IReadOnlyList<string> Row(string name, string days, UnitBooks b) =>
            [name, days, Number(b.Output), Hours(b.F), Hours(b.C), Hours(b.L), Hours(b.Product)];
        var rows = new List<IReadOnlyList<string>>();
        for (var month = new DateOnly(year.From.Year, year.From.Month, 1); month <= year.To; month = month.AddMonths(1))
        {
            var days = new DateRange(Later(month, year.From), Earlier(month.AddMonths(1).AddDays(-1), year.To));
            var open = clock.OpenDays(days);
            if (open == 0)
                continue;
            rows.Add(Row(month.ToString("MMM yyyy"), open.ToString(),
                simulation.Books(clock.Midnight(days.From), clock.Midnight(days.To.AddDays(1)))));
        }
        rows.Add(Row(m.Get("year.the-year"), clock.OpenDays(year).ToString(), books));
        rows.Add(Row(m.Get("year.step-1"), "", step1));
        page.Table(
            [m.Get("year.month"), ">" + m.Get("year.open-days"), ">" + m.Get("year.pairs"),
             ">" + m.Get("year.f"), ">" + m.Get("year.c"), ">" + m.Get("year.l"), ">" + m.Get("year.product")],
            rows);
        page.Text(m.Get("year.months-note"));
        page.Text(m.Get("books.equation",
            ("f", Hours(books.F)), ("c", Hours(books.C)), ("l", Hours(books.L)), ("product", Hours(books.Product))));
        page.Text(m.Get("year.per-pair",
            ("output", Number(books.Output)), ("hours", Number(books.HoursPerItem)), ("step1", Number(step1.HoursPerItem))));

        // c by line: what the year took from the gate, beside the money books of the year before day one, converted.
        var withdrawals = simulation.Withdrawals.Where(w => In(w.Tick)).ToList();
        var prices = scenario.Gate;
        IReadOnlyList<string> CRow(string name, Engine.Hours took, decimal money) => [name, Hours(took), Hours(key.Convert(money))];
        var lines = prices.Select(p => p.Line).Distinct()
            .Select(line => CRow(m.Get(line),
                new Engine.Hours(withdrawals.Where(w => means.PriceOf(w.Product)!.Line == line).Sum(w => w.Goods.Seconds)),
                prices.Where(p => p.Line == line).Sum(p => p.Money)))
            .ToList();
        lines.Insert(lines.FindIndex(l => l[0] == m.Get("books.c.electricity")) + 1, CRow(m.Get("books.c.freight"),
            new Engine.Hours(withdrawals.Sum(w => w.Freight.Seconds)), prices.Sum(p => p.Freight)));
        lines.Add(CRow(m.Get("year.c-total"), books.C, prices.Sum(p => p.Money + p.Freight)));
        page.Heading(m.Get("year.c-title"));
        page.Table([m.Get("books.line"), ">" + m.Get("year.the-year"), ">" + m.Get("year.money-books")], lines);
        var crates = Math.Max(1, simulation.Runs.Count(r => r.Function.Id == scenario.Production.Function && In(r.Started)));
        var buildingUse = withdrawals.Where(w => w.Run is null).ToList();
        page.Text(m.Get("year.c-note",
            ("perCrate", Hours(new Engine.Hours(withdrawals.Where(w => w.Run is not null).Sum(w => (w.Goods + w.Freight).Seconds) / crates))),
            ("building", Hours(new Engine.Hours(buildingUse.Sum(w => w.Goods.Seconds)))),
            ("kWh", Number(buildingUse.Sum(w => w.Quantity)))));

        // f: the wear on each machine and tool, and on the building.
        var uses = simulation.AssetUses.Where(u => In(u.Start)).ToList();
        string Life(Life life) => m.Get("life." + life.Measure.ToString().ToLowerInvariant(), ("quantity", Number(life.Quantity)));
        var wear = means.Equipment.Select(a => (IReadOnlyList<string>)
        [
            m.Get(a.Product),
            scenario.World.Equipment.Single(e => e.Product == a.Product).Count.ToString(),
            Number(decimal.Round(a.Hours, 2)),
            Life(a.Life),
            Hours(new Engine.Hours(uses.Where(u => u.Asset == a.Product).Sum(u => u.Hours.Seconds))),
        ]).ToList();
        if (means.Building is { } building)
            wear.Add(
            [
                m.Get(building.Id), "1", Number(means.BuildingHours), Life(building.Life),
                Hours(new Engine.Hours(uses.Where(u => u.Asset == building.Id).Sum(u => u.Hours.Seconds))),
            ]);
        wear.Add([m.Get("year.f-total"), "", "", "", Hours(books.F)]);
        page.Heading(m.Get("year.f-title"));
        page.Table(
            [m.Get("week.machine"), ">" + m.Get("week.how-many"), ">" + m.Get("year.hours-each"), ">" + m.Get("year.life"), ">" + m.Get("year.wear")],
            wear);
        page.Text(m.Get("year.f-note",
            ("perCrate", Hours(new Engine.Hours(uses.Where(u => u.Run is not null).Sum(u => u.Hours.Seconds) / crates)))));

        // l: the hours worked, on crates and pooled, and the paid leave credited beside them.
        var log = simulation.WorkLog.Where(w => In(w.Start)).ToList();
        var leave = scenario.World.People.Sum(p => (long)year.Days().Sum(d => clock.LeaveMinutes(p, d)));
        page.Heading(m.Get("year.l-title"));
        page.Table(
            [m.Get("week.hours"), ">" + m.Get("week.pooled"), ">" + m.Get("week.worked"), ">" + m.Get("year.leave")],
            [[
                Hours(Engine.Hours.FromMinutes(log.Where(w => w.Pooled is null).Sum(w => (long)w.Minutes))),
                Hours(Engine.Hours.FromMinutes(log.Where(w => w.Pooled is not null).Sum(w => (long)w.Minutes))),
                Hours(books.L),
                Hours(Engine.Hours.FromMinutes(leave)),
            ]]);
        page.Text(m.Get("year.l-note", ("people", scenario.World.People.Count.ToString())));
        return page;
    }

    private static DateOnly Later(DateOnly a, DateOnly b) => a > b ? a : b;

    private static DateOnly Earlier(DateOnly a, DateOnly b) => a < b ? a : b;

    private static string Number(decimal value) => value.ToString("#,0.###");

    /// <summary>Hours to two decimals, as the screen shows them.</summary>
    private static string Hours(Engine.Hours hours) => hours.InHours.ToString("#,0.00");
}
