using Simulator.Engine;

namespace Simulator.Tests;

/// <summary>
/// Build step 6: a year at the factory. Materials and the freight on them come in through the gate, the machines and
/// the building wear, and everyone takes paid leave. The run starts on 14 December 2026, so the line is full when the
/// year's books open on 4 January 2027, after the Christmas closure, and it is full again when they close.
/// The answer: 40,000 pairs, f and c as in step 1, and l as near 62,500 as whole people allow.
/// </summary>
public class YearTests(YearTests.Run year) : IClassFixture<YearTests.Run>
{
    /// <summary>The year, run once for all the tests.</summary>
    public sealed class Run
    {
        public Run()
        {
            Scenario = Engine.Scenario.Parse(
                File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "scenarios", "book-factory.json")));
            Means = MeansOfProduction.Open(Scenario);
            Simulation = new Simulation(Scenario.Definitions, Scenario.World, Scenario.Clock, Scenario.Production, Means);
            var clock = Scenario.Clock;
            From = clock.Midnight(Scenario.Year!.From);
            To = clock.Midnight(Scenario.Year.To.AddDays(1));
            Simulation.RunTo(From);
            Opening = State(Simulation);
            Simulation.RunTo(To);
            Closing = State(Simulation);
            Books = Simulation.Books(From, To);
        }

        public Scenario Scenario { get; }
        public MeansOfProduction Means { get; }
        public Simulation Simulation { get; }
        public long From { get; }
        public long To { get; }
        public UnitBooks Books { get; }

        /// <summary>The crates in progress: where each is, and how far each of its steps has got.</summary>
        public IReadOnlyList<string> Opening { get; }
        public IReadOnlyList<string> Closing { get; }

        private static List<string> State(Simulation simulation) => simulation.OpenRuns
            .Select(r => $"{r.Function.Id}: " + string.Join(" ", r.Steps.Select(s => $"{s.Phase}{s.MinutesWorked}")))
            .ToList();
    }

    private static Hours Of(decimal hours) => Hours.From(hours);

    [Fact]
    public void The_year_makes_40000_pairs()
    {
        Assert.Equal(40_000, year.Books.Output);
    }

    [Fact]
    public void The_line_is_as_full_at_the_years_end_as_at_its_start()
    {
        Assert.NotEmpty(year.Opening);
        Assert.Equal(year.Opening, year.Closing);
    }

    [Fact]
    public void f_and_c_are_as_in_step_1()
    {
        var step1 = UnitBooks.Open(year.Scenario.Unit, year.Means.Key);

        Assert.Equal(Of(1_250), year.Books.F);
        Assert.Equal(Of(61_250), year.Books.C);
        Assert.Equal(step1.F, year.Books.F);
        Assert.Equal(step1.C, year.Books.C);
    }

    [Fact]
    public void l_is_62560_hours_as_near_62500_as_whole_people_allow()
    {
        // 43 people work 1,360 hours a week (Shoe chain, People and the day), for 46 weeks.
        Assert.Equal(Of(1_360 * 46), year.Books.L);
    }

    [Fact]
    public void The_months_add_up_to_the_year()
    {
        var clock = year.Scenario.Clock;
        var months = Enumerable.Range(1, 12).Select(n => new DateOnly(2027, n, 1))
            .Select(first => year.Simulation.Books(
                Math.Max(year.From, clock.Midnight(first)), Math.Min(year.To, clock.Midnight(first.AddMonths(1)))))
            .ToList();

        Assert.Equal(year.Books.Output, months.Sum(b => b.Output));
        Assert.Equal(year.Books.F.Seconds, months.Sum(b => b.F.Seconds));
        Assert.Equal(year.Books.C.Seconds, months.Sum(b => b.C.Seconds));
        Assert.Equal(year.Books.L.Seconds, months.Sum(b => b.L.Seconds));
    }

    // What a crate carries.

    [Fact]
    public void Each_crate_finished_in_the_year_carries_the_same_f_c_and_l()
    {
        // f: 900 seconds of wear on the machines and tools. c: 108,270 seconds from the gate: upper leather 15 hours,
        // soles 7, the gate's other goods 5, thread and laces 1.375, freight 1, and 21 kWh for its machines.
        var finished = year.Simulation.Runs.Where(r => r.Function.Id == "fn.finishing" && r.Finished is { } t && t >= year.From && t < year.To);

        Assert.All(finished, r =>
        {
            Assert.Equal(new Hours(900), r.F);
            Assert.Equal(new Hours(108_270), r.C);
            Assert.Equal(Of(20), r.L);
        });
    }

    [Fact]
    public void Each_open_day_the_building_wears_3_hours_and_uses_132_kWh()
    {
        var clock = year.Scenario.Clock;
        var building = year.Simulation.AssetUses.Where(u => u.Run is null && u.Start >= year.From && u.Start < year.To).ToList();
        var own = year.Simulation.Withdrawals.Where(w => w.Run is null && w.Tick >= year.From && w.Tick < year.To).ToList();

        Assert.Equal(250, building.Count);
        Assert.All(building, u => Assert.Equal(Of(3), u.Hours));
        Assert.All(building, u => Assert.True(clock.IsDayStart(u.Start)));
        Assert.Equal(250, own.Count);
        Assert.All(own, w => Assert.Equal((132m, Of(4.4m)), (w.Quantity, w.Goods)));
    }

    // Who works, and when.

    [Fact]
    public void The_factory_is_open_250_days_and_closed_at_weekends_and_Christmas()
    {
        var clock = year.Scenario.Clock;

        Assert.Equal(250, clock.OpenDays(year.Scenario.Year!));
        Assert.All(year.Simulation.WorkLog, w =>
        {
            var day = clock.DateOf(w.Start);
            Assert.True(clock.IsOpen(day));
            Assert.InRange(day.DayOfWeek, DayOfWeek.Monday, DayOfWeek.Friday);
            Assert.False(day >= new DateOnly(2027, 12, 20) && day <= new DateOnly(2027, 12, 31));
        });
    }

    [Fact]
    public void Each_person_works_46_weeks_and_is_credited_6_of_leave()
    {
        var clock = year.Scenario.Clock;
        var log = year.Simulation.WorkLog.Where(w => w.Start >= year.From && w.Start < year.To).ToList();

        foreach (var person in year.Scenario.World.People)
        {
            // Their usual week: 32 hours, 40 for those who work all five days, 16 for a part-timer.
            var week = (person.DayOff is null ? 5 : 4) * (person.Starts is not null || person.Ends is not null ? 4 : 8) * 60;
            Assert.Equal(46 * week, log.Where(w => w.Person == person.Id).Sum(w => w.Minutes));
            Assert.Equal(6 * week, year.Scenario.Year!.Days().Sum(d => clock.LeaveMinutes(person, d)));
        }
    }

    [Fact]
    public void Leave_is_two_blocks_of_two_weeks_spread_over_the_year()
    {
        var people = year.Scenario.World.People;
        var open = Enumerable.Range(0, 50).Select(w => new DateOnly(2027, 1, 4).AddDays(7 * w)).ToList();
        int Away(DateOnly monday, IEnumerable<Person> who) => who.Count(p => p.OnLeave(monday));

        Assert.All(people, p =>
        {
            Assert.Equal(2, p.Leave.Count);
            Assert.All(p.Leave, l => Assert.Equal((DayOfWeek.Monday, 11), (l.From.DayOfWeek, l.To.DayNumber - l.From.DayNumber)));
            // One in each half of the year's 50 open weeks, which turn on Monday 28 June.
            Assert.True(p.Leave[0].To < new DateOnly(2027, 6, 28) && p.Leave[1].From >= new DateOnly(2027, 6, 28));
        });
        // Three or four away in an open week, never both of a support role, and nobody in the week before the
        // closure, so the line is left at the closure as the run's first week left it.
        Assert.All(open.SkipLast(1), monday => Assert.InRange(Away(monday, people), 3, 4));
        Assert.Equal(0, Away(open[^1], people));
        Assert.All(people.Where(p => p.Role != "role.shoemaker").GroupBy(p => p.Role),
            role => Assert.All(open, monday => Assert.InRange(Away(monday, role), 0, 1)));
    }

    // The engine.

    [Fact]
    public void Passing_over_idle_nights_changes_nothing()
    {
        var scenario = year.Scenario;
        Simulation New() => new(scenario.Definitions, scenario.World, scenario.Clock, scenario.Production, year.Means);
        var end = scenario.Clock.Midnight(new DateOnly(2027, 1, 12));
        var minute = New();
        while (minute.Now < end)
            minute.Step();
        var skipping = New();
        skipping.RunTo(end);

        Assert.Equal(minute.WorkLog, skipping.WorkLog);
        Assert.Equal(minute.AssetUses, skipping.AssetUses);
        Assert.Equal(minute.Withdrawals, skipping.Withdrawals);
        Assert.Equal(minute.Runs.Select(r => (r.Finished, r.Product)), skipping.Runs.Select(r => (r.Finished, r.Product)));
    }

    [Theory]
    [InlineData("{ \"product\": \"prod.lace\", \"quantity\": 40000, \"money\": 1200, \"freight\": 20, \"line\": \"books.c.laces-thread\" }",
        "{ \"product\": \"prod.lace\", \"quantity\": 0, \"money\": 1200, \"freight\": 20, \"line\": \"books.c.laces-thread\" }")] // no quantity
    [InlineData(",\n    { \"product\": \"prod.lace\", \"quantity\": 40000, \"money\": 1200, \"freight\": 20, \"line\": \"books.c.laces-thread\" }", "")] // laces with no price
    [InlineData("\"count\": 8, \"money\": 40, ", "\"count\": 8, ")]                                    // a sewing machine with no money
    [InlineData("{ \"from\": \"2027-12-20\", \"to\": \"2027-12-31\" }", "{ \"from\": \"2027-12-31\", \"to\": \"2027-12-20\" }")] // a closure that ends before it starts
    public void A_broken_gate_or_asset_stops_the_run(string from, string to)
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "scenarios", "book-factory.json")).ReplaceLineEndings("\n");
        Assert.Contains(from, json);
        Assert.Throws<ScenarioException>(() => Engine.Scenario.Parse(json.Replace(from, to)));
    }

    [Fact]
    public void The_gates_money_adds_up_to_step_1s_circulating_means()
    {
        Assert.Equal(year.Scenario.Unit.CirculatingMeans, year.Scenario.Gate.Sum(g => g.Money + g.Freight));
    }
}
