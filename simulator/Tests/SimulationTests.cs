using Simulator.Engine;

namespace Simulator.Tests;

/// <summary>
/// Build steps 3 and 4: the clock starts, and one crate goes through the shoe factory with two shoemakers.
/// The shift ends at 16:00 and work in progress waits for the morning. The scenario now has everyone in the factory,
/// with days off, breaks and cleaning; these steps' answers are for its first two shoemakers, both at work every
/// day, and a day without breaks, so the tests take only that. Its machines are more than one crate needs.
/// </summary>
public class SimulationTests
{
    private static string BookFactory =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "scenarios", "book-factory.json"));

    /// <summary>The scenario with only Ana Ruiz and Ben Okafor, the two shoemakers of steps 3 and 4, and no breaks.</summary>
    private static Scenario Scenario
    {
        get
        {
            var scenario = Engine.Scenario.Parse(BookFactory);
            return scenario with
            {
                Clock = scenario.Clock with { Breaks = [], Cleaning = null },
                World = scenario.World with
                {
                    People = scenario.World.People.Where(p => p.Id <= 2).Select(p => p with { DayOff = null }).ToList(),
                },
            };
        }
    }

    /// <summary>The work on crates, without the time spent waiting.</summary>
    private static IEnumerable<WorkLogEntry> OnCrates(Simulation simulation) => simulation.WorkLog.Where(w => w.Pooled is null);

    /// <summary>Runs one crate from the first function until it is through them all, or a week has gone by.</summary>
    private static (Simulation Simulation, List<SimEvent> Events) ThroughFactory()
    {
        var scenario = Scenario;
        var functions = scenario.Definitions.Functions;
        var simulation = new Simulation(scenario.Definitions, scenario.World, scenario.Clock);
        simulation.StartRun(functions[0]);
        var events = new List<SimEvent>();
        for (var t = 0; t < 7 * 24 * 60 && simulation.Runs.Count(r => r.Done) < functions.Count; t++)
            events.AddRange(simulation.Step());
        return (simulation, events);
    }

    // Step 3: through cutting.

    [Fact]
    public void Cutting_starts_Monday_0800_and_finishes_1000_with_3_hours_of_work()
    {
        var clock = Scenario.Clock;
        var cutting = ThroughFactory().Simulation.Runs[0];

        Assert.Equal("fn.cutting", cutting.Function.Id);
        Assert.Equal(new DateTime(2026, 12, 14, 8, 0, 0), clock.At(cutting.Started));
        Assert.Equal(DayOfWeek.Monday, clock.At(cutting.Started).DayOfWeek);
        Assert.Equal(new DateTime(2026, 12, 14, 10, 0, 0), clock.At(cutting.Finished!.Value));
        Assert.Equal(Hours.From(3), cutting.L);
    }

    [Fact]
    public void Who_works_which_step_of_cutting_follows_the_fixed_rule()
    {
        // Steps 1 and 2 start together, the lower step id taking the lower person id. Ben goes on to step 3;
        // step 4 waits for all three, and at 09:40 both are free. Ben has waited since 09:00, so it goes to Ben.
        var simulation = ThroughFactory().Simulation;
        var first = Scenario.Clock.FirstTick;

        Assert.Equal(
        [
            new WorkLogEntry(2, 1, 2, first, 40),
            new WorkLogEntry(2, 1, 3, first + 40, 20),
            new WorkLogEntry(1, 1, 1, first, 100),
            new WorkLogEntry(2, 1, 4, first + 100, 20),
        ], simulation.WorkLog.Where(w => w.Run == 1));
    }

    [Fact]
    public void The_crates_hours_rise_as_they_work_through_cutting()
    {
        var events = ThroughFactory().Events;

        var finished = events.OfType<StepFinished>().Where(e => e.Function == "fn.cutting").Select(e => e.L.InHours * 60);
        Assert.Equal([80m, 120m, 160m, 180m], finished);
    }

    // Step 4: through the whole factory.

    [Fact]
    public void The_crate_finishes_Tuesday_1505_with_20_hours_of_work()
    {
        var clock = Scenario.Clock;
        var runs = ThroughFactory().Simulation.Runs;

        Assert.Equal(["fn.cutting", "fn.closing", "fn.lasting", "fn.finishing"], runs.Select(r => r.Function.Id));
        Assert.All(runs, r => Assert.Equal(1, r.Crate));
        Assert.Equal(new DateTime(2026, 12, 15, 15, 5, 0), clock.At(runs[^1].Finished!.Value));
        Assert.Equal(DayOfWeek.Tuesday, clock.At(runs[^1].Finished!.Value).DayOfWeek);
        Assert.Equal(Hours.From(20), runs[^1].L);
    }

    [Fact]
    public void Each_function_adds_its_standard_labour_and_hands_the_crate_on_at_once()
    {
        var runs = ThroughFactory().Simulation.Runs;

        Assert.Equal([180, 600, 300, 120], runs.Select(r => r.WorkedHere.Seconds / 60));
        for (var i = 1; i < runs.Count; i++)
        {
            Assert.Equal(runs[i - 1].Finished, runs[i].Started);
            Assert.Equal(runs[i - 1].L, runs[i].CarriedIn);
        }
    }

    [Fact]
    public void Closing_waits_overnight_for_its_last_step()
    {
        // Closing's step 7 ends at 16:00 with the shift; step 8 waits for Tuesday 08:00.
        var clock = Scenario.Clock;
        var (simulation, events) = ThroughFactory();
        var closing = simulation.Runs.Single(r => r.Function.Id == "fn.closing");

        var waits = Assert.Single(events.OfType<RunWaits>());
        Assert.Equal(new RunWaits(clock.FirstTick + 8 * 60, 1, "fn.closing", Hours.From(12.5m)), waits);
        Assert.Equal(new DateTime(2026, 12, 15, 8, 0, 0), clock.At(closing.Steps.Single(s => s.Step.Id == 8).Started!.Value));
    }

    [Fact]
    public void Nobody_works_off_shift_and_the_work_log_matches_the_crate()
    {
        var clock = Scenario.Clock;
        var simulation = ThroughFactory().Simulation;

        Assert.All(simulation.WorkLog, w =>
        {
            Assert.True(clock.OnShift(w.Start));
            Assert.True(clock.OnShift(w.Start + w.Minutes - 1));
        });
        Assert.Equal(Hours.FromMinutes(OnCrates(simulation).Sum(w => w.Minutes)), simulation.Runs[^1].L);
    }

    [Fact]
    public void A_step_cut_by_the_end_of_the_shift_pauses_and_resumes_in_the_morning()
    {
        // A crate that comes in at 15:30: cutting's steps 1 and 2 get 30 minutes on Monday, and the rest on Tuesday.
        var scenario = Scenario;
        var simulation = new Simulation(scenario.Definitions, scenario.World, scenario.Clock);
        simulation.Step(7 * 60 + 30);
        var cutting = simulation.StartRun(scenario.Definitions.Functions[0]);
        var events = new List<SimEvent>();
        while (!cutting.Done)
            events.AddRange(simulation.Step());

        var monday = 15 * 60 + 30;
        var tuesday = 24 * 60 + 8 * 60;
        Assert.Equal([1, 2], events.OfType<StepPaused>().Select(e => e.Step));
        Assert.All(events.OfType<StepPaused>(), e => Assert.Equal(16 * 60, e.Tick));
        Assert.Equal([1, 2], events.OfType<StepResumed>().Select(e => e.Step));
        Assert.All(events.OfType<StepResumed>(), e => Assert.Equal(tuesday, e.Tick));
        Assert.Equal(
        [
            new WorkLogEntry(1, 1, 1, monday, 30),
            new WorkLogEntry(2, 1, 2, monday, 30),
            new WorkLogEntry(2, 1, 2, tuesday, 10),
            new WorkLogEntry(2, 1, 3, tuesday + 10, 20),
            new WorkLogEntry(1, 1, 1, tuesday, 70),
            new WorkLogEntry(2, 1, 4, tuesday + 70, 20),
        ], OnCrates(simulation));
        Assert.Equal(tuesday + 90, cutting.Finished);
        Assert.Equal(Hours.From(3), cutting.L);
    }

    [Fact]
    public void A_step_with_nobody_to_crew_it_waits()
    {
        var scenario = Scenario;
        var simulation = new Simulation(scenario.Definitions, scenario.World with { People = [] }, scenario.Clock);
        var run = simulation.StartRun(scenario.Definitions.Functions[0]);
        simulation.Step(24 * 60);

        Assert.False(run.Done);
        Assert.All(run.Steps, s => Assert.Equal(StepPhase.Waiting, s.Phase));
        Assert.Equal(new Hours(0), run.L);
    }

    [Fact]
    public void Two_runs_give_the_same_log()
    {
        Assert.Equal(ThroughFactory().Events, ThroughFactory().Events, new EventComparer());
    }

    [Theory]
    [InlineData("\"id\": 2, \"name\": \"Ben Okafor\", \"role\": \"role.shoemaker\"", "\"id\": 2, \"name\": \"Ben Okafor\", \"role\": \"role.shoemakr\"")] // a role that isn't there
    [InlineData("\"id\": 2, \"name\": \"Ben Okafor\"", "\"id\": 1, \"name\": \"Ben Okafor\"")]                                                       // two people with one id
    [InlineData("\"dayEnds\": \"16:00\"", "\"dayEnds\": \"07:00\"")]                                                                                 // a day that ends before it starts
    [InlineData("\"starts\": \"15:48\"", "\"starts\": \"15:55\"")] // cleaning that goes on after the day ends
    [InlineData("\"starts\": \"12:30\"", "\"starts\": \"10:10\"")] // two breaks at once
    [InlineData("\"ends\": \"12:00\"", "\"ends\": \"17:00\"")]     // a shift that ends after the day does
    [InlineData("\"product\": \"prod.sewing-machine\", \"count\": 8", "\"product\": \"prod.sewing-machine\", \"count\": 1")] // a step that needs more machines than there are
    [InlineData("{ \"product\": \"prod.chiller\", \"count\": 1 }", "{ \"product\": \"prod.chillr\", \"count\": 1 }")]             // a machine that isn't there
    public void A_broken_world_stops_the_run(string from, string to)
    {
        var json = BookFactory;
        Assert.Contains(from, json);
        Assert.Throws<ScenarioException>(() => Engine.Scenario.Parse(json.Replace(from, to)));
    }

    /// <summary>Events hold lists, which records compare by reference; compare them by their contents.</summary>
    private sealed class EventComparer : IEqualityComparer<SimEvent>
    {
        public bool Equals(SimEvent? a, SimEvent? b) => (a, b) switch
        {
            (StepStarted x, StepStarted y) => x with { People = [] } == y with { People = [] } && x.People.SequenceEqual(y.People),
            (StepPaused x, StepPaused y) => x with { People = [] } == y with { People = [] } && x.People.SequenceEqual(y.People),
            (StepResumed x, StepResumed y) => x with { People = [] } == y with { People = [] } && x.People.SequenceEqual(y.People),
            (StepFinished x, StepFinished y) => x with { People = [] } == y with { People = [] } && x.People.SequenceEqual(y.People),
            _ => object.Equals(a, b),
        };

        public int GetHashCode(SimEvent e) => e.Tick.GetHashCode();
    }
}
