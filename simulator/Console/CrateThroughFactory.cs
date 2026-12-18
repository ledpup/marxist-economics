using Simulator.Engine;

namespace Simulator.App;

/// <summary>
/// Build steps 3 and 4: the clock starts, and one crate goes through the factory, function by function, with the
/// scenario's people. The log says who starts and finishes which step, and when; the crate's hours rise as they work.
/// The shift ends at the end of the working day, and work in progress waits for the morning.
/// </summary>
internal static class CrateThroughFactory
{
    /// <summary>If the crate isn't done in a week, something can't be crewed: stop rather than run forever.</summary>
    private const int MaxTicks = 7 * 24 * 60;

    public static Page Build(Scenario scenario, Messages m)
    {
        var functions = scenario.Definitions.Functions;
        var clock = scenario.Clock;
        var names = scenario.World.People.ToDictionary(p => p.Id, p => p.Name);
        string Time(long tick) => clock.At(tick).ToString("ddd d MMM HH:mm");
        string People(IEnumerable<int> ids) => string.Join(", ", ids.Select(id => names[id]));
        string What(string function, int step) => m.Get($"{function}.{step}");

        var simulation = new Simulation(functions, scenario.World.People, clock);
        simulation.StartRun(functions[0]);
        bool Done() => simulation.Runs.Count(r => r.Done) == functions.Count;
        var events = new List<SimEvent>();
        for (var t = 0; t < MaxTicks && !Done(); t++)
            events.AddRange(simulation.Step());

        LogLine Run(SimEvent e, string kind, string colour, string key, int crate, string function, Hours l) =>
            new(Time(e.Tick), m.Get(kind), colour, m.Get(key, ("function", m.Get(function)), ("crate", crate.ToString())), Hours(l));
        LogLine Step(SimEvent e, string kind, string colour, int crate, string function, int step, IEnumerable<int> people, Hours l) =>
            new(Time(e.Tick), m.Get(kind), colour, m.Get(people.Any() ? "log.step" : "log.step-machine",
                ("function", m.Get(function)), ("crate", crate.ToString()), ("step", step.ToString()),
                ("what", What(function, step)), ("people", People(people))), Hours(l));
        LogLine Day(SimEvent e, string key) => new(Time(e.Tick), m.Get("log.day"), "grey", m.Get(key), "");

        var log = events.Select(e => e switch
        {
            DayStarted => Day(e, "log.day-started"),
            DayEnded => Day(e, "log.day-ended"),
            RunStarted r => Run(e, "log.start", "green", "log.run-started", r.Crate, r.Function, r.L),
            StepStarted s => Step(e, "log.start", "green", s.Crate, s.Function, s.Step, s.People, s.L),
            StepResumed s => Step(e, "log.resume", "green", s.Crate, s.Function, s.Step, s.People, s.L),
            StepPaused s => Step(e, "log.pause", "yellow", s.Crate, s.Function, s.Step, s.People, s.L),
            StepFinished s => Step(e, "log.finish", "blue", s.Crate, s.Function, s.Step, s.People, s.L),
            RunWaits r => Run(e, "log.wait", "yellow", "log.run-waits", r.Crate, r.Function, r.L),
            RunFinished r => Run(e, "log.done", "bold green", "log.run-finished", r.Crate, r.Function, r.L),
            _ => throw new InvalidOperationException($"No log line for {e}."),
        });

        var page = new Page();
        page.Heading(m.Get("run.log"));
        page.Log([m.Get("log.time"), m.Get("log.kind"), m.Get("log.hours"), m.Get("log.what")], log);

        var runs = simulation.Runs;
        if (!Done())
        {
            var last = runs[^1];
            page.Text(m.Get("run.not-done", ("crate", last.Crate.ToString()), ("function", m.Get(last.Function.Id)), ("hours", Hours(last.L))));
            return page;
        }

        string Minutes(Hours hours) => (hours.Seconds / 60).ToString("#,0");
        var total = runs[^1].L;
        page.Text(m.Get("run.summary",
            ("crate", runs[0].Crate.ToString()),
            ("start", Time(runs[0].Started)),
            ("finish", Time(runs[^1].Finished!.Value)),
            ("minutes", Minutes(total)),
            ("hours", Hours(total))));
        page.Table(
            [m.Get("run.function"), m.Get("run.started"), m.Get("run.finished"), ">" + m.Get("run.minutes"), ">" + m.Get("log.hours")],
            runs.Select(r => (IReadOnlyList<string>)
                [m.Get(r.Function.Id), Time(r.Started), Time(r.Finished!.Value), Minutes(r.WorkedHere), Hours(r.L)]));

        var byRun = runs.ToDictionary(r => r.Id);
        var minutes = simulation.WorkLog.Sum(w => w.Minutes);
        page.Heading(m.Get("worklog.title"));
        page.Table(
            [m.Get("worklog.person"), m.Get("run.function"), ">" + m.Get("worklog.step"), m.Get("worklog.what"), m.Get("worklog.start"), ">" + m.Get("worklog.minutes")],
            simulation.WorkLog.OrderBy(w => w.Person).ThenBy(w => w.Start).Select(w => (IReadOnlyList<string>)
            [
                names[w.Person], m.Get(byRun[w.Run].Function.Id), w.Step.ToString(),
                What(byRun[w.Run].Function.Id, w.Step), Time(w.Start), w.Minutes.ToString("#,0"),
            ]));
        page.Text(m.Get("worklog.total", ("minutes", minutes.ToString("#,0")), ("hours", Hours(Engine.Hours.FromMinutes(minutes)))));
        return page;
    }

    /// <summary>Hours to two decimals, as the screen shows them.</summary>
    private static string Hours(Hours hours) => hours.InHours.ToString("0.00");
}
