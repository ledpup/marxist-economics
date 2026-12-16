using Simulator.Engine;

namespace Simulator.Tests;

/// <summary>Build step 2: one crate on paper, from the recipes for the shoe factory (plans: shoe-chain-recipes.md).</summary>
public class CrateTests
{
    private static string BookFactory =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "scenarios", "book-factory.json"));

    private static IReadOnlyList<Function> Functions => Scenario.Parse(BookFactory).Definitions.Functions;

    [Fact]
    public void A_crate_takes_1200_minutes_of_work_60_a_pair()
    {
        Assert.Equal([180, 600, 300, 120], Functions.Select(f => f.StandardLabourMinutes));
        Assert.Equal(1_200, Functions.Sum(f => f.StandardLabourMinutes));
        Assert.Equal(60m, Functions.Sum(f => f.StandardLabourPerUnit));
    }

    [Fact]
    public void The_longest_chains_are_120_390_275_and_120_minutes()
    {
        Assert.Equal([120, 390, 275, 120], Functions.Select(f => f.LongestChain().Minutes));
    }

    [Fact]
    public void The_longest_chain_through_lasting_is_the_recipes()
    {
        // Recipes for the shoe chain, lasting: "the longest chain being 1 → 3 → 4 → 5 → 6 → 8 → 9 → 10 → 11".
        var lasting = Functions.Single(f => f.Id == "fn.lasting");
        Assert.Equal([1, 3, 4, 5, 6, 8, 9, 10, 11], lasting.LongestChain().Steps);
    }

    [Fact]
    public void A_crate_uses_21_kWh_and_ends_as_20_pairs_of_shoes()
    {
        var inputs = Definitions.InputsFromOutside(Functions);
        Assert.Equal(21m, inputs.Single(i => i.Product == "prod.electricity").Quantity);
        Assert.DoesNotContain(inputs, i => i.Product is "prod.cut-uppers" or "prod.closed-uppers" or "prod.soled-shoes");

        var outputs = Definitions.OutputsToOutside(Functions);
        Assert.Equal(new OutputLine("prod.shoes", 20, OutputKind.Main), outputs.Single(o => o.Kind == OutputKind.Main));
    }

    [Theory]
    [InlineData("\"product\": \"prod.polishing-machine\"", "\"product\": \"prod.polishing-machin\"")] // a product that isn't there
    [InlineData("\"role\": \"role.shoemaker\", \"people\": 2", "\"role\": \"role.shoemakr\", \"people\": 2")] // a role that isn't there
    [InlineData("\"after\": [1, 2, 3]", "\"after\": [1, 2, 5]")]                  // a step that isn't there
    [InlineData("\"until\": 11", "\"until\": 2")]                               // until a step that doesn't come later
    [InlineData("\"kind\": \"byProduct\"", "\"kind\": \"main\"")]               // two main outputs
    public void A_broken_recipe_stops_the_run(string from, string to)
    {
        var json = BookFactory;
        var at = json.IndexOf(from, StringComparison.Ordinal);
        Assert.True(at >= 0, $"Not in the scenario: {from}");
        Assert.Throws<ScenarioException>(() => Scenario.Parse(json[..at] + to + json[(at + from.Length)..]));
    }

    [Fact]
    public void Steps_that_wait_for_each_other_stop_the_run()
    {
        var function = new Function("fn.test", [], [new OutputLine("prod.x", 1, OutputKind.Main)],
        [
            new Step(1, StepKind.Machine, 10, After: [2]),
            new Step(2, StepKind.Machine, 10, After: [1]),
        ]);
        var definitions = new Definitions([], [new Product("prod.x", Measure.Piece)], [function]);

        Assert.Throws<ScenarioException>(definitions.Check);
    }
}
