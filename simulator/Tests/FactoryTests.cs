using Simulator.Engine;

namespace Simulator.Tests;

/// <summary>
/// Build step 5b: a week at the factory, with everyone who works there, their weekday off, breaks and cleaning,
/// and its machines. Still 8 crates a day once the line is full; hours on crates + hours pooled = hours worked.
/// </summary>
public class FactoryTests
{
    private const int Day = 24 * 60;

    private static Scenario Scenario => Engine.Scenario.Parse(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "scenarios", "book-factory.json")));

    /// <summary>Monday 08:00 to Friday 16:00.</summary>
    private static (Simulation Simulation, List<SimEvent> Events) Week(Scenario scenario)
    {
        var simulation = new Simulation(scenario.Definitions, scenario.World, scenario.Clock, scenario.Production);
        var events = new List<SimEvent>();
        while (simulation.Now <= scenario.Clock.FirstTick + 4 * Day + 8 * 60)
            events.AddRange(simulation.Step());
        return (simulation, events);
    }

    private static Scenario With(string machine, int count)
    {
        var scenario = Scenario;
        return scenario with
        {
            World = scenario.World with
            {
                Equipment = scenario.World.Equipment.Select(e => e.Product == machine ? e with { Count = count } : e).ToList(),
            },
        };
    }

    private static int[] FinishedEachDay(Simulation simulation) => Enumerable.Range(0, 5)
        .Select(d => simulation.Runs.Count(r => r.Function.Id == "fn.finishing" && r.Finished >= d * Day && r.Finished < (d + 1) * Day))
        .ToArray();

    private static long Minutes(IEnumerable<WorkLogEntry> entries) => entries.Sum(w => (long)w.Minutes);

    // Who works there, and when.

    [Fact]
    public void Everyone_who_works_there_is_the_plans_43()
    {
        // Shoe chain, Units and Support work: 36 shoemakers, two of them part-time, a designer, and 6 support workers.
        var people = Scenario.World.People;

        Assert.Equal(43, people.Count);
        int How_many(string role) => people.Count(p => p.Role == role);
        Assert.Equal([36, 1, 2, 2, 2], new[] { "role.shoemaker", "role.designer", "role.clerk", "role.storeperson", "role.maintenance-fitter" }.Select(How_many));
        Assert.Equal(2, people.Count(p => p.Starts is not null || p.Ends is not null));
    }

    [Fact]
    public void Days_off_are_spread_evenly_over_the_week()
    {
        var people = Scenario.World.People;

        // Two have chosen to work all five days (gap 44).
        Assert.Equal(2, people.Count(p => p.DayOff is null));
        Assert.All(people.Where(p => p.DayOff is not null), p => Assert.InRange(p.DayOff!.Value, DayOfWeek.Monday, DayOfWeek.Friday));
        // Over the factory, and within each role, no weekday has more than one person more off than another.
        foreach (var group in people.GroupBy(p => p.Role).Append(people.GroupBy(_ => "everyone").Single()))
        {
            var off = Enumerable.Range(1, 5).Select(d => group.Count(p => p.DayOff == (DayOfWeek)d)).ToList();
            Assert.InRange(off.Max() - off.Min(), 0, 1);
        }
    }

    [Fact]
    public void A_full_timer_works_32_hours_or_40_by_choice_and_a_part_timer_16()
    {
        var scenario = Scenario;
        var log = Week(scenario).Simulation.WorkLog;

        foreach (var person in scenario.World.People)
        {
            var partTime = person.Starts is not null || person.Ends is not null;
            Assert.Equal((partTime ? 16 : person.DayOff is null ? 40 : 32) * 60, Minutes(log.Where(w => w.Person == person.Id)));
        }
    }

    [Fact]
    public void Nobody_works_on_their_day_off_outside_their_hours_or_on_two_things_at_once()
    {
        var scenario = Scenario;
        var people = scenario.World.People.ToDictionary(p => p.Id);

        foreach (var person in Week(scenario).Simulation.WorkLog.GroupBy(w => w.Person))
        {
            var entries = person.OrderBy(w => w.Start).ToList();
            for (var i = 1; i < entries.Count; i++)
                Assert.True(entries[i - 1].Start + entries[i - 1].Minutes <= entries[i].Start);
            Assert.All(entries, w =>
            {
                Assert.True(scenario.Clock.AtWork(people[w.Person], w.Start));
                Assert.True(scenario.Clock.AtWork(people[w.Person], w.Start + w.Minutes - 1));
            });
        }
    }

    // The step's two answers.

    [Fact]
    public void Still_8_crates_a_day_once_the_line_is_full_each_with_20_hours_in_it()
    {
        var simulation = Week(Scenario).Simulation;

        Assert.Equal([0, 0, 8, 8, 8], FinishedEachDay(simulation));
        Assert.All(simulation.Runs.Where(r => r.Function.Id == "fn.finishing" && r.Done), r => Assert.Equal(Hours.From(20), r.L));
    }

    [Fact]
    public void Hours_on_crates_and_hours_pooled_are_the_hours_worked()
    {
        var scenario = Scenario;
        var simulation = Week(scenario).Simulation;

        // Three counts that don't come from each other: the crates' own hours, the pooled entries, and the hours
        // everyone was due to work: 39 full-timers for 32 hours, 2 for 40 and 2 part-timers for 16.
        var onCrates = simulation.Runs.Sum(r => r.WorkedHere.Seconds) / 60;
        var pooled = Minutes(simulation.WorkLog.Where(w => w.Pooled is not null));
        Assert.Equal((39 * 32 + 2 * 40 + 2 * 16) * 60, onCrates + pooled);
        Assert.Equal(Minutes(simulation.WorkLog.Where(w => w.Pooled is null)), onCrates);
    }

    [Fact]
    public void Support_workers_go_on_no_crate_and_everyone_stops_for_breaks_and_cleaning()
    {
        var scenario = Scenario;
        var log = Week(scenario).Simulation.WorkLog;
        var shoemakers = scenario.World.People.Where(p => p.Role == "role.shoemaker").Select(p => p.Id).ToHashSet();

        Assert.All(log.Where(w => !shoemakers.Contains(w.Person)), w => Assert.True(w.Pooled is not null and not PooledWork.Waiting));
        Assert.All(log.Where(w => shoemakers.Contains(w.Person)), w => Assert.NotEqual(PooledWork.Support, w.Pooled));
        for (long t = 0; t < 5 * Day; t++)
            if (scenario.Clock.StoppedFor(t) is { } stop)
                Assert.All(log.Where(w => w.Start <= t && w.Start + w.Minutes > t), w => Assert.Equal(stop, w.Pooled));
    }

    [Fact]
    public void The_work_is_shared_evenly_among_the_shoemakers()
    {
        // The share of each shoemaker's working time that went on crates, part-timers and five-day people included.
        var scenario = Scenario;
        var log = Week(scenario).Simulation.WorkLog;
        var shares = scenario.World.People.Where(p => p.Role == "role.shoemaker").Select(p =>
        {
            var theirs = log.Where(w => w.Person == p.Id).ToList();
            var onCrates = Minutes(theirs.Where(w => w.Pooled is null));
            return (decimal)onCrates / (onCrates + Minutes(theirs.Where(w => w.Pooled is PooledWork.Waiting)));
        }).ToList();

        Assert.InRange(shares.Max() - shares.Min(), 0, 0.10m);
    }

    // The machines.

    [Fact]
    public void No_more_of_a_machine_is_in_use_than_there_is()
    {
        // Counted from the steps' own times: a step has its machine from its start to its finish, nights included.
        var scenario = Scenario;
        var (simulation, events) = Week(scenario);
        var finishes = events.OfType<StepFinished>().ToDictionary(e => (e.Crate, e.Function, e.Step), e => e.Tick);

        foreach (var machine in scenario.World.Equipment)
        {
            var changes = new List<(long Tick, int Count)>();
            foreach (var run in simulation.Runs)
                foreach (var state in run.Steps.Where(s => s.Started is not null))
                    foreach (var line in state.Step.Equipment.Where(e => e.Product == machine.Product))
                    {
                        changes.Add((state.Started!.Value, line.Count));
                        if (finishes.TryGetValue((run.Crate, run.Function.Id, line.Until ?? state.Step.Id), out var freed))
                            changes.Add((freed, -line.Count));
                    }
            var inUse = 0;
            foreach (var (_, count) in changes.OrderBy(c => c.Tick).ThenBy(c => c.Count))
                Assert.InRange(inUse += count, 0, machine.Count);
        }
    }

    [Fact]
    public void A_crate_waits_for_a_free_machine()
    {
        // Two presses and 8 crates on Monday morning: the third waits. Its linings are cut meanwhile, so it stands
        // still from the third crate's turn at the boards until a press is free, 100 minutes and a break after 08:00.
        var scenario = Scenario;
        var (simulation, _) = Week(scenario);
        var third = simulation.Runs.Single(r => r.Crate == 3 && r.Function.Id == "fn.cutting");

        Assert.Equal(scenario.Clock.FirstTick + 100, third.Steps.Single(s => s.Step.Id == 1).Started);
        Assert.Contains(simulation.Waits, w => w is { Crate: 3, For: "prod.clicking-press" });
    }

    [Fact]
    public void Lasts_stay_with_the_crate_until_the_eleventh_step()
    {
        // With one set of 20 pairs, a second crate can't start lasting until the first has given its lasts up.
        var simulation = Week(With("prod.last", 20)).Simulation;
        var lasting = simulation.Runs.Where(r => r.Function.Id == "fn.lasting" && r.Steps[0].Started is not null)
            .OrderBy(r => r.Steps[0].Started).ToList();

        Assert.True(lasting.Count > 2);
        for (var i = 1; i < lasting.Count; i++)
            Assert.True(lasting[i - 1].Steps.Single(s => s.Step.Id == 11).Phase == StepPhase.Done
                && lasting[i].Steps[0].Started >= lasting[i - 1].Finished);
    }

    [Theory]
    [InlineData("prod.clicking-press", 1)]
    [InlineData("prod.skiving-machine", 1)]
    [InlineData("prod.sewing-machine", 6)]
    public void With_fewer_machines_the_line_falls_behind(string machine, int count)
    {
        var simulation = Week(With(machine, count)).Simulation;

        Assert.True(FinishedEachDay(simulation).Max() < 8);
        Assert.Equal(machine, simulation.Waits.Where(w => w.For != "prod.clicking-press" || machine == w.For)
            .GroupBy(w => w.For).MaxBy(g => g.Sum(w => w.Minutes))!.Key);
    }

    [Fact]
    public void With_too_few_shoemakers_crates_wait_for_people()
    {
        var scenario = Scenario;
        var few = scenario with { World = scenario.World with { People = scenario.World.People.Where(p => p.Id <= 10).ToList() } };
        var simulation = Week(few).Simulation;

        Assert.Contains(simulation.Waits, w => w.For == "role.shoemaker");
    }

    [Fact]
    public void Every_unfinished_crate_is_counted_once_with_what_held_it_up()
    {
        var scenario = Scenario;
        var simulation = Week(scenario).Simulation;

        for (var d = 0; d < 5; d++)
        {
            var from = scenario.Clock.FirstTick + d * Day;
            var heldUp = simulation.HeldUp(from, from + 8 * 60);
            var expected = (d + 1) * 8 - FinishedEachDay(simulation).Take(d + 1).Sum();
            Assert.Equal(expected, heldUp.Count);
            Assert.Equal(expected, heldUp.Select(h => h.Crate).Distinct().Count());
        }
    }

    // Handing a step over.

    [Fact]
    public void Someone_else_takes_up_a_step_left_by_a_person_on_their_day_off()
    {
        var scenario = Scenario;
        var (simulation, events) = Week(scenario);
        var people = scenario.World.People.ToDictionary(p => p.Id);

        // Every step left at the end of a day is taken up the next morning, by people who are there.
        var pauses = events.OfType<StepPaused>().Where(e => e.Tick < 4 * Day).ToList();
        var resumes = events.OfType<StepResumed>().ToList();
        Assert.NotEmpty(pauses);
        var handedOver = 0;
        foreach (var pause in pauses)
        {
            var resume = resumes.First(r => r.Tick >= pause.Tick && (r.Crate, r.Function, r.Step) == (pause.Crate, pause.Function, pause.Step));
            Assert.All(resume.People, id => Assert.True(scenario.Clock.AtWork(people[id], resume.Tick)));
            if (pause.People.All(id => scenario.Clock.AtWork(people[id], resume.Tick)))
                Assert.Equal(pause.People, resume.People);
            else
                handedOver++;
        }
        Assert.True(handedOver > 0);
    }

    [Fact]
    public void Two_runs_give_the_same_work_log_and_waits()
    {
        var (a, b) = (Week(Scenario).Simulation, Week(Scenario).Simulation);

        Assert.Equal(a.WorkLog, b.WorkLog);
        Assert.Equal(a.Waits, b.Waits);
    }
}
