using Simulator.Engine;

namespace Simulator.App;

/// <summary>
/// Build step 3: the clock starts, and one crate goes through the first function (cutting) with the scenario's people.
/// The log says who starts and finishes which step, and when; the crate's hours rise as they work.
/// </summary>
internal static class CrateThroughCutting
{
    /// <summary>If the crate isn't done in a day, something can't be crewed: stop rather than run forever.</summary>
    private const int MaxTicks = 24 * 60;

    public static Page Build(Scenario scenario, Messages m)
    {
        var function = scenario.Definitions.Functions[0];
        var clock = scenario.Clock;
        var names = scenario.World.People.ToDictionary(p => p.Id, p => p.Name);
        string Time(long tick) => clock.At(tick).ToString("ddd d MMM HH:mm");
        string People(IEnumerable<int> ids) => string.Join(", ", ids.Select(id => names[id]));
        string What(int step) => m.Get($"{function.Id}.{step}");

        var simulation = new Simulation(function, scenario.World.People, clock.FirstTick);
        var run = simulation.StartRun();
        var events = new List<SimEvent>();
        for (var t = 0; t < MaxTicks && !run.Done; t++)
            events.AddRange(simulation.Step());

        var fn = m.Get(function.Id);
        var log = events.Select(e => e switch
        {
            RunStarted r => new LogLine(Time(r.Tick), m.Get("log.start"), "green",
                m.Get("log.run-started", ("function", fn), ("run", r.Run.ToString())), Hours(new Hours(0))),
            StepStarted s => new LogLine(Time(s.Tick), m.Get("log.start"), "green",
                m.Get("log.step-started", ("function", fn), ("run", s.Run.ToString()), ("step", s.Step.ToString()),
                    ("what", What(s.Step)), ("people", People(s.People))), Hours(s.L)),
            StepFinished s => new LogLine(Time(s.Tick), m.Get("log.finish"), "blue",
                m.Get("log.step-finished", ("function", fn), ("run", s.Run.ToString()), ("step", s.Step.ToString()),
                    ("what", What(s.Step)), ("people", People(s.People))), Hours(s.L)),
            RunFinished r => new LogLine(Time(r.Tick), m.Get("log.done"), "bold green",
                m.Get("log.run-finished", ("function", fn), ("run", r.Run.ToString())), Hours(r.L)),
            _ => throw new InvalidOperationException($"No log line for {e}."),
        });

        var page = new Page();
        page.Heading(m.Get("run.log"));
        page.Log([m.Get("log.time"), m.Get("log.kind"), m.Get("log.hours"), m.Get("log.what")], log);

        if (!run.Done)
        {
            page.Text(m.Get("run.not-done", ("run", run.Id.ToString()), ("hours", Hours(run.L))));
            return page;
        }

        var minutes = simulation.WorkLog.Sum(w => w.Minutes);
        page.Text(m.Get("run.summary",
            ("run", run.Id.ToString()),
            ("start", Time(run.Started)),
            ("finish", Time(run.Finished!.Value)),
            ("elapsed", (run.Finished.Value - run.Started).ToString("#,0")),
            ("minutes", minutes.ToString("#,0")),
            ("hours", Hours(run.L))));

        page.Heading(m.Get("worklog.title"));
        page.Table(
            [m.Get("worklog.person"), ">" + m.Get("worklog.step"), m.Get("worklog.what"), m.Get("worklog.start"), ">" + m.Get("worklog.minutes")],
            simulation.WorkLog.OrderBy(w => w.Person).ThenBy(w => w.Start).Select(w => (IReadOnlyList<string>)
                [names[w.Person], w.Step.ToString(), What(w.Step), Time(w.Start), w.Minutes.ToString("#,0")]));
        page.Text(m.Get("worklog.total", ("minutes", minutes.ToString("#,0")), ("hours", Hours(Engine.Hours.FromMinutes(minutes)))));
        return page;
    }

    /// <summary>Hours to two decimals, as the screen shows them.</summary>
    private static string Hours(Hours hours) => hours.InHours.ToString("0.00");
}
