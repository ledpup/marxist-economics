using Simulator.Engine;

namespace Simulator.App;

/// <summary>
/// Build step 5a: many crates at once. The scenario's people all work every day of the week, and the production
/// order starts its crates each morning. Machines are not yet a limit: a step waits only for people.
/// The week is one line a day; the log is step 4's, with every crate in it, and the work log is summed by person.
/// </summary>
internal static class WeekAtFactory
{
    /// <summary>A week: Monday to Friday. Weekends aren't in the clock yet, so the run stops at Friday's end.</summary>
    private const int Days = 5;

    private const int MinutesPerDay = 24 * 60;

    public static (Page Week, Page Log) Build(Scenario scenario, Messages m)
    {
        var functions = scenario.Definitions.Functions;
        var clock = scenario.Clock;
        var names = scenario.World.People.ToDictionary(p => p.Id, p => p.Name);
        string Time(long tick) => clock.At(tick).ToString("ddd d MMM HH:mm");
        string Day(long tick) => clock.At(tick).ToString("ddd d MMM");
        string People(IEnumerable<int> ids) => string.Join(", ", ids.Select(id => names[id]));
        string What(string function, int step) => m.Get($"{function}.{step}");

        var simulation = new Simulation(functions, scenario.World.People, clock, scenario.Production);
        var events = new List<SimEvent>();
        var end = clock.FirstTick + (Days - 1) * MinutesPerDay + ShiftMinutes(clock);
        while (simulation.Now < end)
            events.AddRange(simulation.Step());

        // A crate is finished when the function that nothing else takes from is done with it.
        var last = functions.Single(f => functions.All(g => g.Inputs.All(i => i.Product != f.MainOutput.Product)));
        var first = functions.Single(f => f.Id == scenario.Production.Function);
        var started = simulation.Runs.Where(r => r.Function == first).ToList();
        var finished = simulation.Runs.Where(r => r.Function == last && r.Done).ToList();

        // One line a day. The work log is cut at the end of the shift, so each entry falls in one day.
        var week = new Page();
        var rows = new List<IReadOnlyList<string>>();
        for (var d = 0; d < Days; d++)
        {
            var from = clock.FirstTick + d * MinutesPerDay;
            var to = from + MinutesPerDay;
            bool Today(long tick) => tick >= from && tick < to;
            var minutes = simulation.WorkLog.Where(w => Today(w.Start)).Sum(w => w.Minutes);
            var inProgress = started.Count(r => r.Started < to) - finished.Count(r => r.Finished < to);
            rows.Add(
            [
                Day(from),
                scenario.World.People.Count.ToString(),
                started.Count(r => Today(r.Started)).ToString(),
                finished.Count(r => Today(r.Finished!.Value)).ToString(),
                inProgress.ToString(),
                Hours(Engine.Hours.FromMinutes(minutes)),
            ]);
        }
        week.Table(
            [m.Get("week.day"), ">" + m.Get("week.people"), ">" + m.Get("week.started"), ">" + m.Get("week.finished"),
             ">" + m.Get("week.in-progress"), ">" + m.Get("week.hours")],
            rows);

        var onCrates = Engine.Hours.FromMinutes(simulation.WorkLog.Sum(w => w.Minutes));
        week.Text(m.Get("week.summary",
            ("started", started.Count.ToString()),
            ("finished", finished.Count.ToString()),
            ("hours", Hours(onCrates))));
        var each = finished.Select(r => r.L).Distinct().OrderBy(l => l.Seconds).ToList();
        if (each.Count == 1)
            week.Text(m.Get("week.each", ("hours", Hours(each[0]))));
        else if (each.Count > 1)
            week.Text(m.Get("week.each-range", ("low", Hours(each[0])), ("high", Hours(each[^1]))));

        // The log: every event of the week, as in step 4, and the work log summed by person.
        LogLine Run(SimEvent e, string kind, string colour, string key, int crate, string function, Hours l) =>
            new(Time(e.Tick), m.Get(kind), colour, m.Get(key, ("function", m.Get(function)), ("crate", crate.ToString())), Hours(l));
        LogLine Step(SimEvent e, string kind, string colour, int crate, string function, int step, IEnumerable<int> people, Hours l) =>
            new(Time(e.Tick), m.Get(kind), colour, m.Get(people.Any() ? "log.step" : "log.step-machine",
                ("function", m.Get(function)), ("crate", crate.ToString()), ("step", step.ToString()),
                ("what", What(function, step)), ("people", People(people))), Hours(l));
        LogLine Shift(SimEvent e, string key) => new(Time(e.Tick), m.Get("log.day"), "grey", m.Get(key), "");

        var lines = events.Select(e => e switch
        {
            DayStarted => Shift(e, "log.day-started"),
            DayEnded => Shift(e, "log.day-ended"),
            RunStarted r => Run(e, "log.start", "green", "log.run-started", r.Crate, r.Function, r.L),
            StepStarted s => Step(e, "log.start", "green", s.Crate, s.Function, s.Step, s.People, s.L),
            StepResumed s => Step(e, "log.resume", "green", s.Crate, s.Function, s.Step, s.People, s.L),
            StepPaused s => Step(e, "log.pause", "yellow", s.Crate, s.Function, s.Step, s.People, s.L),
            StepFinished s => Step(e, "log.finish", "blue", s.Crate, s.Function, s.Step, s.People, s.L),
            RunWaits r => Run(e, "log.wait", "yellow", "log.run-waits", r.Crate, r.Function, r.L),
            RunFinished r => Run(e, "log.done", "bold green", "log.run-finished", r.Crate, r.Function, r.L),
            _ => throw new InvalidOperationException($"No log line for {e}."),
        });

        var log = new Page();
        log.Heading(m.Get("run.log"));
        log.Log([m.Get("log.time"), m.Get("log.kind"), m.Get("log.hours"), m.Get("log.what")], lines);

        log.Heading(m.Get("worklog.title"));
        var byPerson = simulation.WorkLog.GroupBy(w => w.Person).ToDictionary(g => g.Key, g => g.Sum(w => w.Minutes));
        log.Table(
            [m.Get("worklog.person"), ">" + m.Get("worklog.minutes"), ">" + m.Get("worklog.hours")],
            scenario.World.People.OrderBy(p => p.Id).Select(p => (IReadOnlyList<string>)
            [
                p.Name,
                byPerson.GetValueOrDefault(p.Id).ToString("#,0"),
                Hours(Engine.Hours.FromMinutes(byPerson.GetValueOrDefault(p.Id))),
            ]));
        log.Text(m.Get("worklog.week-total",
            ("minutes", simulation.WorkLog.Sum(w => w.Minutes).ToString("#,0")),
            ("hours", Hours(onCrates))));
        return (week, log);
    }

    private static int ShiftMinutes(Clock clock) =>
        (clock.DayEnds.Hour - clock.DayStarts.Hour) * 60 + clock.DayEnds.Minute - clock.DayStarts.Minute;

    /// <summary>Hours to two decimals, as the screen shows them.</summary>
    private static string Hours(Hours hours) => hours.InHours.ToString("#,0.00");
}
