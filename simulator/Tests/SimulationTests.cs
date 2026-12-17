using Simulator.Engine;

namespace Simulator.Tests;

/// <summary>Build step 3: the clock starts, and one crate goes through cutting with two shoemakers.</summary>
public class SimulationTests
{
    private static string BookFactory =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "scenarios", "book-factory.json"));

    private static Scenario Scenario => Engine.Scenario.Parse(BookFactory);

    private static (Simulation Simulation, Run Run, List<SimEvent> Events) ThroughCutting()
    {
        var scenario = Scenario;
        var cutting = scenario.Definitions.Functions.Single(f => f.Id == "fn.cutting");
        var simulation = new Simulation(cutting, scenario.World.People, scenario.Clock.FirstTick);
        var run = simulation.StartRun();
        var events = new List<SimEvent>();
        for (var t = 0; t < 24 * 60 && !run.Done; t++)
            events.AddRange(simulation.Step());
        return (simulation, run, events);
    }

    [Fact]
    public void The_crate_starts_Monday_0800_and_finishes_1000_with_3_hours_of_work()
    {
        var clock = Scenario.Clock;
        var (_, run, _) = ThroughCutting();

        Assert.True(run.Done);
        Assert.Equal(new DateTime(2027, 1, 4, 8, 0, 0), clock.At(run.Started));
        Assert.Equal(DayOfWeek.Monday, clock.At(run.Started).DayOfWeek);
        Assert.Equal(new DateTime(2027, 1, 4, 10, 0, 0), clock.At(run.Finished!.Value));
        Assert.Equal(Hours.From(3), run.L);
    }

    [Fact]
    public void Who_works_which_step_follows_the_fixed_rule()
    {
        // Steps 1 and 2 start together, the lower step id taking the lower person id. Ben goes on to step 3;
        // step 4 waits for all three, and at 09:40 both are free, so Ana (id 1) takes it.
        var (simulation, _, _) = ThroughCutting();
        var first = Scenario.Clock.FirstTick;

        Assert.Equal(
        [
            new WorkLogEntry(2, 1, 2, first, 40),
            new WorkLogEntry(2, 1, 3, first + 40, 20),
            new WorkLogEntry(1, 1, 1, first, 100),
            new WorkLogEntry(1, 1, 4, first + 100, 20),
        ], simulation.WorkLog);
    }

    [Fact]
    public void The_crates_hours_rise_as_they_work_and_match_the_work_log()
    {
        var (simulation, run, events) = ThroughCutting();

        var finished = events.OfType<StepFinished>().Select(e => e.L.InHours * 60).ToList();
        Assert.Equal([80m, 120m, 160m, 180m], finished);
        Assert.Equal(Hours.FromMinutes(simulation.WorkLog.Sum(w => w.Minutes)), run.L);
    }

    [Fact]
    public void Two_runs_give_the_same_log()
    {
        Assert.Equal(ThroughCutting().Events, ThroughCutting().Events, new EventComparer());
    }

    [Fact]
    public void A_step_with_nobody_to_crew_it_waits()
    {
        var scenario = Scenario;
        var cutting = scenario.Definitions.Functions.Single(f => f.Id == "fn.cutting");
        var simulation = new Simulation(cutting, [], scenario.Clock.FirstTick);
        var run = simulation.StartRun();
        simulation.Step(24 * 60);

        Assert.False(run.Done);
        Assert.All(run.Steps, s => Assert.Equal(StepPhase.Waiting, s.Phase));
        Assert.Equal(new Hours(0), run.L);
    }

    [Theory]
    [InlineData("\"id\": 2, \"name\": \"Ben Okafor\", \"role\": \"role.shoemaker\"", "\"id\": 2, \"name\": \"Ben Okafor\", \"role\": \"role.shoemakr\"")] // a role that isn't there
    [InlineData("\"id\": 2, \"name\": \"Ben Okafor\"", "\"id\": 1, \"name\": \"Ben Okafor\"")]                                                       // two people with one id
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
            (StepFinished x, StepFinished y) => x with { People = [] } == y with { People = [] } && x.People.SequenceEqual(y.People),
            _ => object.Equals(a, b),
        };

        public int GetHashCode(SimEvent e) => e.Tick.GetHashCode();
    }
}
