using Simulator.Engine;

namespace Simulator.App;

/// <summary>
/// Build step 5b: a week at the factory. Everyone who works there, each with a weekday off, and the machines, so a
/// step waits for a free machine as well as for people. The production order starts its crates each morning.
/// The week is one line a day, with what held up the crates that didn't finish, then the hours by role and the use
/// of the machines. The log is step 4's, with every crate in it, and the work log is summed by person.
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
        var roles = scenario.World.People.ToDictionary(p => p.Id, p => p.Role);
        string People(IEnumerable<int> ids) => string.Join(", ", ids.Select(id => names[id]));
        string What(string function, int step) => m.Get($"{function}.{step}");

        var simulation = new Simulation(scenario.Definitions, scenario.World, clock, scenario.Production);
        var events = new List<SimEvent>();
        var end = clock.FirstTick + (Days - 1) * MinutesPerDay + ShiftMinutes(clock);
        while (simulation.Now <= end) // The last tick is Friday's end itself, when the crates are left.
            events.AddRange(simulation.Step());

        // A crate is finished when the function that nothing else takes from is done with it.
        var last = functions.Single(f => functions.All(g => g.Inputs.All(i => i.Product != f.MainOutput.Product)));
        var first = functions.Single(f => f.Id == scenario.Production.Function);
        var started = simulation.Runs.Where(r => r.Function == first).ToList();
        var finished = simulation.Runs.Where(r => r.Function == last && r.Done).ToList();

        // One line a day, for the crates and then for the hours. Everyone goes home at the end of it, so each entry in the work log falls in one day.
        var workLog = simulation.WorkLog;
        static long Minutes(IEnumerable<WorkLogEntry> entries) => entries.Sum(w => (long)w.Minutes);
        static string InHours(long minutes) => Hours(Engine.Hours.FromMinutes(minutes));
        static bool OnCrate(WorkLogEntry w) => w.Pooled is null;

        var week = new Page();
        var crateRows = new List<IReadOnlyList<string>>();
        var hourRows = new List<IReadOnlyList<string>>();
        for (var d = 0; d < Days; d++)
        {
            var from = clock.FirstTick + d * MinutesPerDay;
            var to = from + MinutesPerDay;
            bool Today(long tick) => tick >= from && tick < to;
            var worked = workLog.Where(w => Today(w.Start)).ToList();
            var heldUp = simulation.HeldUp(from, from + ShiftMinutes(clock));
            crateRows.Add(
            [
                Day(from),
                started.Count(r => Today(r.Started)).ToString(),
                finished.Count(r => Today(r.Finished!.Value)).ToString(),
                heldUp.Count.ToString(),
                string.Join(", ", heldUp.GroupBy(h => h.For)
                    .OrderBy(g => g.Key is null).ThenByDescending(g => g.Count()).ThenBy(g => g.Key, StringComparer.Ordinal)
                    .Select(g => m.Get("week.held-up-by", ("count", g.Count().ToString()), ("name", m.Get(g.Key ?? "week.not-held-up"))))),
            ]);
            hourRows.Add(
            [
                Day(from),
                worked.Select(w => w.Person).Distinct().Count().ToString(),
                InHours(Minutes(worked.Where(OnCrate))),
                InHours(Minutes(worked.Where(w => !OnCrate(w)))),
                InHours(Minutes(worked)),
            ]);
        }
        week.Table(
            [m.Get("week.day"), ">" + m.Get("week.started"), ">" + m.Get("week.finished"), ">" + m.Get("week.in-progress"), m.Get("week.held-up")],
            crateRows);
        week.Text(m.Get("week.held-up-note"));
        week.Text(m.Get("week.summary",
            ("started", started.Count.ToString()),
            ("finished", finished.Count.ToString())));
        var each = finished.Select(r => r.L).Distinct().OrderBy(l => l.Seconds).ToList();
        if (each.Count == 1)
            week.Text(m.Get("week.each", ("hours", Hours(each[0]))));
        else if (each.Count > 1)
            week.Text(m.Get("week.each-range", ("low", Hours(each[0])), ("high", Hours(each[^1]))));

        week.Heading(m.Get("week.hours-title"));
        week.Table(
            [m.Get("week.day"), ">" + m.Get("week.people"), ">" + m.Get("week.hours"), ">" + m.Get("week.pooled"), ">" + m.Get("week.worked")],
            hourRows);
        week.Text(m.Get("week.equation",
            ("onCrates", InHours(Minutes(workLog.Where(OnCrate)))),
            ("pooled", InHours(Minutes(workLog.Where(w => !OnCrate(w))))),
            ("worked", InHours(Minutes(workLog)))));

        // Where the hours went, by role.
        IReadOnlyList<string> HoursRow(string name, IReadOnlyList<WorkLogEntry> entries) =>
        [
            name,
            InHours(Minutes(entries.Where(OnCrate))),
            .. PooledKinds.Select(kind => InHours(Minutes(entries.Where(w => w.Pooled == kind)))),
            InHours(Minutes(entries)),
        ];
        week.Table(
            [m.Get("week.role"), ">" + m.Get("week.hours"),
             .. PooledKinds.Select(kind => ">" + m.Get(PooledKey(kind))), ">" + m.Get("week.worked")],
            scenario.Definitions.Roles
                .Select(role => HoursRow(
                    m.Get("crate.count", ("count", roles.Values.Count(r => r == role.Id).ToString()), ("name", m.Get(role.Id))),
                    workLog.Where(w => roles[w.Person] == role.Id).ToList()))
                .Append(HoursRow(m.Get("week.everyone", ("count", roles.Count.ToString())), workLog)));

        // The machines: how much they were used, and how long crates stood waiting for them.
        week.Heading(m.Get("week.machines"));
        week.Table(
            [m.Get("week.machine"), ">" + m.Get("week.how-many"), ">" + m.Get("week.in-use"), ">" + m.Get("week.waited-for")],
            simulation.EquipmentUse.Select(e => (IReadOnlyList<string>)
            [
                m.Get(e.Product),
                e.Count.ToString(),
                ((decimal)e.Minutes / (e.Count * simulation.WorkingMinutes)).ToString("0%"),
                InHours(simulation.Waits.Where(w => w.For == e.Product).Sum(w => (long)w.Minutes)),
            ]));
        week.Text(m.Get("week.machines-note"));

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
            EveryoneStopped s => Shift(e, s.For == PooledWork.Cleaning ? "log.cleaning-started" : "log.break-started"),
            EveryoneBack => Shift(e, "log.break-ended"),
            RunStarted r => Run(e, "log.start", "green", "log.run-started", r.Crate, r.Function, r.L),
            StepStarted s => Step(e, "log.start", "green", s.Crate, s.Function, s.Step, s.People, s.L),
            StepResumed s => Step(e, "log.resume", "green", s.Crate, s.Function, s.Step, s.People, s.L),
            StepPaused s => Step(e, "log.pause", "yellow", s.Crate, s.Function, s.Step, s.People, s.L),
            StepWaits s => new(Time(e.Tick), m.Get("log.wait"), "yellow", m.Get("log.step-waits",
                ("function", m.Get(s.Function)), ("crate", s.Crate.ToString()), ("step", s.Step.ToString()),
                ("what", What(s.Function, s.Step)), ("name", m.Get(s.For))), Hours(s.L)),
            StepFinished s => Step(e, "log.finish", "blue", s.Crate, s.Function, s.Step, s.People, s.L),
            RunWaits r => Run(e, "log.wait", "yellow", "log.run-waits", r.Crate, r.Function, r.L),
            RunFinished r => Run(e, "log.done", "bold green", "log.run-finished", r.Crate, r.Function, r.L),
            _ => throw new InvalidOperationException($"No log line for {e}."),
        });

        var log = new Page();
        log.Heading(m.Get("run.log"));
        log.Log([m.Get("log.time"), m.Get("log.kind"), m.Get("log.hours"), m.Get("log.what")], lines);

        log.Heading(m.Get("worklog.title"));
        log.Table(
            [m.Get("worklog.person"), m.Get("week.role"), ">" + m.Get("week.hours"), ">" + m.Get("week.pooled"), ">" + m.Get("week.worked")],
            scenario.World.People.OrderBy(p => p.Id).Select(p =>
            {
                var entries = workLog.Where(w => w.Person == p.Id).ToList();
                return (IReadOnlyList<string>)
                [
                    p.Name,
                    m.Get(p.Role),
                    InHours(Minutes(entries.Where(OnCrate))),
                    InHours(Minutes(entries.Where(w => !OnCrate(w)))),
                    InHours(Minutes(entries)),
                ];
            }));
        return (week, log);
    }

    /// <summary>The kinds of pooled time, in the order the columns show them.</summary>
    private static readonly PooledWork[] PooledKinds = [PooledWork.Waiting, PooledWork.Break, PooledWork.Cleaning, PooledWork.Support];

    private static string PooledKey(PooledWork kind) => "pooled." + kind.ToString().ToLowerInvariant();

    private static int ShiftMinutes(Clock clock) =>
        (clock.DayEnds.Hour - clock.DayStarts.Hour) * 60 + clock.DayEnds.Minute - clock.DayStarts.Minute;

    /// <summary>Hours to two decimals, as the screen shows them.</summary>
    private static string Hours(Hours hours) => hours.InHours.ToString("#,0.00");
}
