namespace Simulator.Engine;

/// <summary>The catalogue a scenario defines: fixed for the whole run (plans: data model, Definitions).</summary>
public sealed record Definitions(
    IReadOnlyList<Role> Roles,
    IReadOnlyList<Product> Products,
    IReadOnlyList<Function> Functions)
{
    /// <summary>
    /// What the functions together take in from elsewhere: every input that none of them makes as its main output,
    /// added up by product, in the order the recipes first name them.
    /// </summary>
    public static IReadOnlyList<RecipeLine> InputsFromOutside(IReadOnlyList<Function> functions)
    {
        var madeHere = functions.Select(f => f.MainOutput.Product).ToHashSet();
        return Total(functions.SelectMany(f => f.Inputs).Where(i => !madeHere.Contains(i.Product)));
    }

    /// <summary>What the functions together give out: every output that none of them takes as an input.</summary>
    public static IReadOnlyList<OutputLine> OutputsToOutside(IReadOnlyList<Function> functions)
    {
        var usedHere = functions.SelectMany(f => f.Inputs).Select(i => i.Product).ToHashSet();
        return functions.SelectMany(f => f.Outputs).Where(o => !usedHere.Contains(o.Product)).ToList();
    }

    private static List<RecipeLine> Total(IEnumerable<RecipeLine> lines) =>
        lines.GroupBy(l => l.Product).Select(g => new RecipeLine(g.Key, g.Sum(l => l.Quantity))).ToList();

    /// <summary>Stops the run if anything names a product, role or step that isn't there, or the steps go round in a circle.</summary>
    public void Check()
    {
        Unique(Roles.Select(r => r.Id), "role");
        Unique(Products.Select(p => p.Id), "product");
        Unique(Functions.Select(f => f.Id), "function");

        var products = Products.Select(p => p.Id).ToHashSet();
        var roles = Roles.Select(r => r.Id).ToHashSet();

        foreach (var function in Functions)
        {
            var where = function.Id;
            foreach (var product in function.Inputs.Select(i => i.Product)
                         .Concat(function.Outputs.Select(o => o.Product))
                         .Concat(function.Steps.SelectMany(s => s.Equipment).Select(e => e.Product)))
                if (!products.Contains(product))
                    throw new ScenarioException($"{where}: no product {product}.");

            if (function.Outputs.Count(o => o.Kind == OutputKind.Main) != 1)
                throw new ScenarioException($"{where}: a recipe has exactly one main output.");

            Unique(function.Steps.Select(s => s.Id.ToString()), $"step in {where}");
            var steps = function.Steps.ToDictionary(s => s.Id);
            if (steps.Count == 0)
                throw new ScenarioException($"{where}: a recipe has at least one step.");

            foreach (var step in function.Steps)
            {
                var at = $"{where}, step {step.Id}";
                if (step.Minutes <= 0)
                    throw new ScenarioException($"{at}: minutes must be more than 0.");
                if (step.Kind == StepKind.Hand && step.Crew.Count == 0)
                    throw new ScenarioException($"{at}: a hand step needs a crew.");
                foreach (var crew in step.Crew)
                {
                    if (!roles.Contains(crew.Role))
                        throw new ScenarioException($"{at}: no role {crew.Role}.");
                    if (crew.People <= 0)
                        throw new ScenarioException($"{at}: a crew line needs at least one person.");
                }
                foreach (var after in step.After)
                    if (!steps.ContainsKey(after))
                        throw new ScenarioException($"{at}: waits for step {after}, which isn't there.");
                foreach (var equipment in step.Equipment)
                {
                    if (equipment.Count <= 0)
                        throw new ScenarioException($"{at}: equipment needs a count of at least 1.");
                    if (equipment.Until is { } until && !function.Follows(until, step.Id))
                        throw new ScenarioException($"{at}: keeps equipment until step {until}, which doesn't come after it.");
                }
            }

            function.CheckForCircles();
        }
    }

    private static void Unique(IEnumerable<string> ids, string what)
    {
        var twice = ids.GroupBy(id => id).FirstOrDefault(g => g.Count() > 1);
        if (twice is not null)
            throw new ScenarioException($"Two of {what} {twice.Key}.");
    }
}

/// <summary>A kind of work (plans: data model, Role).</summary>
public sealed record Role(string Id, RoleWork Work);

/// <summary>Whether a role crews the steps of the recipes, or its hours go to the unit's pooled time (gap 55).</summary>
public enum RoleWork { Direct, Support }

/// <summary>A kind of thing; its id is also its name's translation key (plans: data model, Product).</summary>
public sealed record Product(string Id, Measure Unit);

/// <summary>What a product is counted in. Metric only (gap 23).</summary>
public enum Measure { Pair, Piece, M2, Kg, M, KWh, M3, Box, Basket }

/// <summary>A scenario that can't be run, and why.</summary>
public sealed class ScenarioException(string message) : Exception(message);
