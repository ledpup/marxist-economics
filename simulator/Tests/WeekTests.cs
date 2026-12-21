using Simulator.Engine;

namespace Simulator.Tests;

/// <summary>
/// Build step 5a: many crates at once. The factory's 36 shoemakers all work every day, and the production order
/// starts 8 crates at cutting each morning. The scenario now has days off, breaks, the support workers and the
/// factory's machines (step 5b, FactoryTests); this step's answers are without them, so the tests take them out.
/// </summary>
public class WeekTests
{
    private const int Day = 24 * 60;

    private static string BookFactory =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "scenarios", "book-factory.json"));

    /// <summary>The scenario with its shoemakers only, all at work every day, no breaks, and more machines than they can use.</summary>
    private static Scenario Scenario
    {
        get
        {
            var scenario = Engine.Scenario.Parse(BookFactory);
            return scenario with
            {
                Clock = scenario.Clock with { Breaks = [], Cleaning = null },
                World = new World(
                    scenario.World.People.Where(p => p.Role == "role.shoemaker")
                        .Select(p => p with { DayOff = null, Starts = null, Ends = null }).ToList(),
                    scenario.World.Equipment.Select(e => e with { Count = 10_000 }).ToList()),
            };
        }
    }

    private static IEnumerable<WorkLogEntry> OnCrates(Simulation simulation) => simulation.WorkLog.Where(w => w.Pooled is null);

    /// <summary>Monday 08:00 to Friday 16:00.</summary>
    private static (Scenario Scenario, Simulation Simulation, List<SimEvent> Events) Week()
    {
        var scenario = Scenario;
        var simulation = new Simulation(scenario.Definitions, scenario.World, scenario.Clock, scenario.Production);
        var events = new List<SimEvent>();
        while (simulation.Now < scenario.Clock.FirstTick + 4 * Day + 8 * 60)
            events.AddRange(simulation.Step());
        return (scenario, simulation, events);
    }

    private static List<Run> Finished(Simulation simulation) =>
        simulation.Runs.Where(r => r.Function.Id == "fn.finishing" && r.Done).ToList();

    [Fact]
    public void The_factory_has_36_shoemakers_and_starts_8_crates_a_day()
    {
        var scenario = Scenario;

        Assert.Equal(36, scenario.World.People.Count(p => p.Role == "role.shoemaker"));
        Assert.Equal(new ProductionOrder("fn.cutting", 8), scenario.Production);
    }

    [Fact]
    public void Eight_crates_start_at_cutting_each_morning()
    {
        var (scenario, simulation, _) = Week();
        var cutting = simulation.Runs.Where(r => r.Function.Id == "fn.cutting").ToList();

        Assert.Equal(40, cutting.Count);
        Assert.Equal(Enumerable.Range(1, 40), cutting.Select(r => r.Crate));
        for (var d = 0; d < 5; d++)
            Assert.Equal(8, cutting.Count(r => r.Started == scenario.Clock.FirstTick + d * Day));
    }

    [Fact]
    public void Once_the_line_is_full_8_crates_finish_a_day()
    {
        var (scenario, simulation, _) = Week();
        var finished = Finished(simulation);
        int On(int d) => finished.Count(r => r.Finished >= d * Day && r.Finished < (d + 1) * Day);

        Assert.Equal([0, 8, 8, 8, 8], Enumerable.Range(0, 5).Select(On));
        Assert.Equal(Enumerable.Range(1, 32), finished.Select(r => r.Crate).Order());
        Assert.All(finished, r => Assert.True(scenario.Clock.OnShift(r.Finished!.Value - 1)));
    }

    [Fact]
    public void Each_finished_crate_has_20_hours_of_work_in_it()
    {
        Assert.All(Finished(Week().Simulation), r => Assert.Equal(Hours.From(20), r.L));
    }

    [Fact]
    public void Once_the_line_is_full_160_hours_a_day_go_on_crates()
    {
        var simulation = Week().Simulation;
        long On(int d) => OnCrates(simulation).Where(w => w.Start >= d * Day && w.Start < (d + 1) * Day).Sum(w => (long)w.Minutes);

        Assert.All(Enumerable.Range(1, 4), d => Assert.Equal(160 * 60, On(d)));
    }

    [Fact]
    public void The_work_log_adds_up_to_the_hours_on_the_crates()
    {
        var simulation = Week().Simulation;

        Assert.Equal(
            OnCrates(simulation).Sum(w => (long)w.Minutes) * 60,
            simulation.Runs.Sum(r => r.WorkedHere.Seconds));
    }

    [Fact]
    public void Nobody_works_two_steps_at_once_or_off_shift()
    {
        var (scenario, simulation, _) = Week();

        foreach (var person in simulation.WorkLog.GroupBy(w => w.Person))
        {
            var entries = person.OrderBy(w => w.Start).ToList();
            for (var i = 1; i < entries.Count; i++)
                Assert.True(entries[i - 1].Start + entries[i - 1].Minutes <= entries[i].Start);
        }
        Assert.All(simulation.WorkLog, w =>
        {
            Assert.True(scenario.Clock.OnShift(w.Start));
            Assert.True(scenario.Clock.OnShift(w.Start + w.Minutes - 1));
        });
    }

    [Fact]
    public void Two_runs_give_the_same_work_log()
    {
        Assert.Equal(Week().Simulation.WorkLog, Week().Simulation.WorkLog);
    }

    [Theory]
    [InlineData("\"function\": \"fn.cutting\",\n    \"batchesPerDay\": 8", "\"function\": \"fn.cuting\",\n    \"batchesPerDay\": 8")] // a function that isn't there
    [InlineData("\"batchesPerDay\": 8", "\"batchesPerDay\": -1")]                                                                // fewer than no crates
    public void A_broken_production_order_stops_the_run(string from, string to)
    {
        var json = BookFactory.ReplaceLineEndings("\n");
        Assert.Contains(from, json);
        Assert.Throws<ScenarioException>(() => Engine.Scenario.Parse(json.Replace(from, to)));
    }
}
