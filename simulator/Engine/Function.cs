namespace Simulator.Engine;

/// <summary>
/// A production process and its recipe for one batch: what goes in, what comes out, and the steps of the work
/// (plans: data model, Function and Step). Its id is also its name's translation key.
/// </summary>
public sealed record Function(
    string Id,
    IReadOnlyList<RecipeLine> Inputs,
    IReadOnlyList<OutputLine> Outputs,
    IReadOnlyList<Step> Steps)
{
    public OutputLine MainOutput => Outputs.Single(o => o.Kind == OutputKind.Main);

    /// <summary>Standard labour per batch: people × minutes, added over the steps. Parallel steps don't change it.</summary>
    public int StandardLabourMinutes => Steps.Sum(s => s.PersonMinutes);

    /// <summary>Standard labour for one unit of the main output (minutes a pair).</summary>
    public decimal StandardLabourPerUnit => StandardLabourMinutes / MainOutput.Quantity;

    /// <summary>
    /// Elapsed time per batch: the longest chain of steps through their after, at standard pace.
    /// Where two chains are as long, the one through the lower step id is given.
    /// </summary>
    public Chain LongestChain()
    {
        var byId = Steps.ToDictionary(s => s.Id);
        var finish = new Dictionary<int, int>();
        var before = new Dictionary<int, int?>();

        int Finish(int id)
        {
            if (finish.TryGetValue(id, out var done))
                return done;
            int? longest = byId[id].After.Order().Cast<int?>().MaxBy(a => Finish(a!.Value));
            before[id] = longest;
            return finish[id] = (longest is { } l ? Finish(l) : 0) + byId[id].Minutes;
        }

        var last = Steps.Select(s => s.Id).Order().MaxBy(Finish);
        var chain = new List<int>();
        for (int? id = last; id is { } i; id = before[i])
            chain.Add(i);
        chain.Reverse();
        return new Chain(chain, finish[last]);
    }

    /// <summary>Whether a step comes, through after, later than another.</summary>
    internal bool Follows(int later, int earlier)
    {
        var byId = Steps.ToDictionary(s => s.Id);
        if (!byId.ContainsKey(later))
            return false;
        var waiting = new Stack<int>(byId[later].After);
        var seen = new HashSet<int>();
        while (waiting.TryPop(out var id))
        {
            if (id == earlier)
                return true;
            if (seen.Add(id) && byId.TryGetValue(id, out var step))
                foreach (var a in step.After)
                    waiting.Push(a);
        }
        return false;
    }

    internal void CheckForCircles()
    {
        foreach (var step in Steps)
            if (Follows(step.Id, step.Id))
                throw new ScenarioException($"{Id}, step {step.Id}: the steps it waits for wait for it.");
    }
}

/// <summary>A product and its quantity per batch.</summary>
public sealed record RecipeLine(string Product, decimal Quantity);

/// <summary>An output per batch, marked main, by-product or waste (plans: accounting, the by-product method).</summary>
public sealed record OutputLine(string Product, decimal Quantity, OutputKind Kind);

public enum OutputKind { Main, ByProduct, Waste }

/// <summary>One piece of the work on a batch (plans: data model, Step).</summary>
/// <param name="Id">Unique within the function; the lower id goes first when steps compete.</param>
/// <param name="Minutes">At standard pace.</param>
/// <param name="Crew">Empty for a machine left running unattended.</param>
/// <param name="Equipment">The machines and tools it uses. Empty for hand work that uses nothing worth tracking.</param>
/// <param name="After">The steps it waits for. Empty: it can start as soon as the batch does.</param>
public sealed record Step(
    int Id,
    StepKind Kind,
    int Minutes,
    IReadOnlyList<CrewLine>? Crew = null,
    IReadOnlyList<EquipmentLine>? Equipment = null,
    IReadOnlyList<int>? After = null)
{
    public IReadOnlyList<CrewLine> Crew { get; } = Crew ?? [];
    public IReadOnlyList<EquipmentLine> Equipment { get; } = Equipment ?? [];
    public IReadOnlyList<int> After { get; } = After ?? [];

    public int PersonMinutes => Crew.Sum(c => c.People) * Minutes;
}

/// <summary>Who sets the pace: the crew (hand) or the machine (gap 10).</summary>
public enum StepKind { Hand, Machine }

public sealed record CrewLine(string Role, int People);

/// <summary>Equipment a step uses. With until, the batch keeps it until that later step ends (gap 79).</summary>
public sealed record EquipmentLine(string Product, int Count, int? Until = null);

/// <summary>A chain of steps, each waiting for the one before, and its length in minutes.</summary>
public sealed record Chain(IReadOnlyList<int> Steps, int Minutes);
