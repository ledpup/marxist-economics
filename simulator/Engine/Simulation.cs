namespace Simulator.Engine;

/// <summary>
/// The clock running over a unit's functions (plans: simulation engine, Production). Each tick is one minute:
/// steps that can start do, everyone on a step works a minute, and steps whose minutes are worked finish.
/// When a run is done, its crate goes straight on to the function that takes its main output.
/// Steps with a crew work only while the crew is at work; a step left unfinished when they go home is taken up
/// again by the same people if they are there next morning, or by whoever is free if it is their day off.
/// With a production order, its batches start at the function it names each time the shift starts.
/// For now there is no stock: a run's steps wait for each other, for a crew, and for a free machine.
/// Every minute that anyone is at work goes in the work log, on a crate or to pooled time.
/// </summary>
public sealed class Simulation
{
    private readonly IReadOnlyList<Function> functions;
    private readonly IReadOnlyList<Equipment> equipment;
    private readonly HashSet<string> supportRoles;
    private readonly List<Person> people;
    private readonly Clock clock;
    private readonly ProductionOrder? order;
    private readonly List<Run> runs = [];
    private readonly List<SimEvent> pending = [];
    private readonly List<Wait> waits = [];
    private int crates;

    // Looked up by key only, never gone through in order, so runs repeat.
    private readonly Dictionary<int, (Run Run, StepState State)> on = [];
    private readonly Dictionary<string, int> free;
    private readonly Dictionary<string, long> inUse;
    private readonly Dictionary<int, WorkLogEntry> open = [];
    private readonly List<WorkLogEntry> closed = [];
    private readonly Dictionary<int, (long OnCrates, long Waiting)> shared = [];

    public Simulation(Definitions definitions, World world, Clock clock, ProductionOrder? order = null)
    {
        functions = definitions.Functions;
        equipment = world.Equipment;
        supportRoles = definitions.Roles.Where(r => r.Work == RoleWork.Support).Select(r => r.Id).ToHashSet();
        people = world.People.OrderBy(p => p.Id).ToList();
        free = equipment.ToDictionary(e => e.Product, e => e.Count);
        inUse = equipment.ToDictionary(e => e.Product, _ => 0L);
        this.clock = clock;
        this.order = order;
        Now = clock.FirstTick;
    }

    /// <summary>The current tick: minutes since midnight at the start of the first day.</summary>
    public long Now { get; private set; }

    /// <summary>Every run, oldest first.</summary>
    public IReadOnlyList<Run> Runs => runs;

    /// <summary>
    /// Every minute each person was at work, on a step or pooled: first the stretches that are over, in the order
    /// they ended, then what each person is on now. A step cut in two by a break or the end of a shift has two
    /// entries, so no two of a person's entries overlap.
    /// </summary>
    public IReadOnlyList<WorkLogEntry> WorkLog =>
        [.. closed, .. people.Where(p => open.ContainsKey(p.Id)).Select(p => open[p.Id])];

    /// <summary>
    /// The times a crate stood still while people were working: none of its steps was being worked on, and the
    /// next one lacked a machine or people. In the order they began.
    /// </summary>
    public IReadOnlyList<Wait> Waits => waits;

    /// <summary>
    /// The crates not finished at a tick, and what each waited for longest since another tick: a machine or a role,
    /// or nothing, if it never stood still and only has more work left in it.
    /// </summary>
    public IReadOnlyList<(int Crate, string? For)> HeldUp(long since, long at) =>
        runs.Where(r => r.Started <= at && (r.Finished is not { } finished || finished > at))
            .Select(r => r.Crate).Distinct().Order()
            .Select(crate => (crate, waits.Where(w => w.Crate == crate && w.Start >= since && w.Start < at)
                .GroupBy(w => w.For).MaxBy(g => g.Sum(w => w.Minutes))?.Key))
            .ToList();

    /// <summary>
    /// The minutes each machine or tool was taken by a crate, added up over all there are of it, and counting only
    /// the working minutes.
    /// </summary>
    public IReadOnlyList<EquipmentUse> EquipmentUse =>
        equipment.Select(e => new EquipmentUse(e.Product, e.Count, inUse[e.Product])).ToList();

    /// <summary>The working minutes so far: those in the shift, less breaks and cleaning.</summary>
    public long WorkingMinutes { get; private set; }

    /// <summary>Starts a new crate at a function now. Its steps start at the next tick that has a crew, a machine and a shift for them.</summary>
    public Run StartRun(Function function)
    {
        var run = NewRun(++crates, function, new Hours(0));
        pending.Add(new RunStarted(Now, run.Crate, function.Id, run.L));
        return run;
    }

    /// <summary>Advances the clock by some minutes and says what happened, in order.</summary>
    public IReadOnlyList<SimEvent> Step(int ticks = 1)
    {
        var events = new List<SimEvent>();
        for (var i = 0; i < ticks; i++)
        {
            ShiftChanges(events);
            events.AddRange(pending);
            pending.Clear();
            StartSteps(events);
            if (Working)
                LogWaits(events);
            Work();
            LogWork();
            Now++;
            FinishSteps(events);
        }
        return events;
    }

    /// <summary>Whether this minute is in the shift, and not a break or the cleaning.</summary>
    private bool Working => clock.OnShift(Now) && clock.StoppedFor(Now) is null;

    private Run NewRun(int crate, Function function, Hours carriedIn)
    {
        var run = new Run(runs.Count + 1, crate, function, Now, carriedIn);
        runs.Add(run);
        return run;
    }

    private IEnumerable<Run> Open => runs.Where(r => !r.Done).OrderBy(r => r.Started).ThenBy(r => r.Id);

    /// <summary>
    /// At the start of the day its batches start. When anyone goes home, the step they are on pauses, keeping its
    /// machine. At the end of the day every run still open waits for the morning.
    /// </summary>
    private void ShiftChanges(List<SimEvent> events)
    {
        if (clock.IsDayStart(Now))
        {
            events.Add(new DayStarted(Now));
            if (order is not null)
            {
                var function = functions.Single(f => f.Id == order.Function);
                for (var i = 0; i < order.BatchesPerDay; i++)
                    StartRun(function);
            }
        }

        var dayEnds = clock.IsDayEnd(Now);
        if (dayEnds)
            events.Add(new DayEnded(Now));
        else if (clock.StoppedFor(Now) is { } stop && clock.StoppedFor(Now - 1) != stop)
            events.Add(new EveryoneStopped(Now, stop));
        else if (clock.OnShift(Now) && clock.StoppedFor(Now) is null && clock.StoppedFor(Now - 1) is { } over)
            events.Add(new EveryoneBack(Now, over));

        foreach (var run in Open)
            foreach (var state in run.Steps.Where(s => s.Phase == StepPhase.Running))
            {
                if (state.Crew.All(id => clock.AtWork(people.Single(p => p.Id == id), Now)))
                    continue;
                state.Phase = StepPhase.Paused;
                foreach (var person in state.Crew)
                    on.Remove(person);
                events.Add(new StepPaused(Now, run.Crate, run.Function.Id, state.Step.Id, state.Crew, run.L));
            }

        if (dayEnds)
            foreach (var run in Open)
                events.Add(new RunWaits(Now, run.Crate, run.Function.Id, run.L));
    }

    /// <summary>
    /// People go back to the steps they left first. Then the oldest run goes first, then the lower step id; of the
    /// free people with the role, the one who has spent least of their time on crates. A step with a crew starts only while people are working;
    /// a machine left running alone can start at any time.
    /// </summary>
    private void StartSteps(List<SimEvent> events)
    {
        if (Working)
            foreach (var run in Open)
                foreach (var state in run.Steps.Where(s => s.Phase == StepPhase.Paused))
                    if (state.Crew.All(id => IsFree(people.Single(p => p.Id == id))))
                        Start(run, state, state.Crew, events);

        foreach (var run in Open)
            foreach (var state in run.Steps)
            {
                state.WaitingFor = null;
                if (state.Phase is not (StepPhase.Waiting or StepPhase.Paused) || !state.Step.After.All(run.IsDone))
                    continue;
                if (state.Step.Crew.Count > 0 && !Working)
                    continue;
                var (crew, shortOf) = FindCrew(state);
                state.WaitingFor = (state.Phase == StepPhase.Waiting ? MissingEquipment(run, state.Step) : null) ?? shortOf;
                if (state.WaitingFor is null)
                    Start(run, state, crew, events);
            }
    }

    private void Start(Run run, StepState state, IReadOnlyList<int> crew, List<SimEvent> events)
    {
        var resumes = state.Phase == StepPhase.Paused;
        if (!resumes)
        {
            Take(run, state.Step);
            state.Started = Now;
        }
        state.Phase = StepPhase.Running;
        state.Crew = crew;
        foreach (var person in crew)
            on[person] = (run, state);
        events.Add(resumes
            ? new StepResumed(Now, run.Crate, run.Function.Id, state.Step.Id, crew, run.L)
            : new StepStarted(Now, run.Crate, run.Function.Id, state.Step.Id, crew, run.L));
    }

    private bool IsFree(Person person) => clock.AtWork(person, Now) && !on.ContainsKey(person.Id);

    /// <summary>
    /// The share of someone's time spent on crates so far, breaks and cleaning left out. A share and not a number of
    /// minutes, so that part-timers and those back from a day off aren't loaded with work to catch up.
    /// </summary>
    private decimal ShareOnCrates(Person person) =>
        shared.TryGetValue(person.Id, out var time) ? (decimal)time.OnCrates / (time.OnCrates + time.Waiting) : 0;

    /// <summary>
    /// Finds a step's crew: those who were on it before go first, then whoever has spent the least of their time on
    /// crates, so that the work is shared evenly, and then the lowest id. If there aren't enough, says which role is short.
    /// </summary>
    private (IReadOnlyList<int> Crew, string? ShortOf) FindCrew(StepState state)
    {
        var found = new List<int>();
        foreach (var line in state.Step.Crew)
        {
            var some = people.Where(p => p.Role == line.Role && IsFree(p) && !found.Contains(p.Id))
                .OrderByDescending(p => state.Crew.Contains(p.Id)).ThenBy(ShareOnCrates).ThenBy(p => p.Id)
                .Take(line.People).Select(p => p.Id).ToList();
            if (some.Count < line.People)
                return (found, line.Role);
            found.AddRange(some);
        }
        return (found, null);
    }

    /// <summary>How many of a machine a run kept from a step that is done, for a later one to use (gap 79).</summary>
    private static int Kept(Run run, string product) =>
        run.Holds.Where(h => h.Product == product && run.IsDone(h.TakenBy)).Sum(h => h.Count);

    /// <summary>The first machine or tool a step needs that isn't free, and that its run isn't keeping already.</summary>
    private string? MissingEquipment(Run run, Step step) =>
        step.Equipment.GroupBy(e => e.Product)
            .FirstOrDefault(g => g.Sum(e => e.Count) - Kept(run, g.Key) > free[g.Key])?.Key;

    /// <summary>
    /// Takes a step's equipment until it ends, or until the later step its line names. What the run is already
    /// keeping is used, and not taken twice.
    /// </summary>
    private void Take(Run run, Step step)
    {
        foreach (var lines in step.Equipment.GroupBy(e => e.Product))
        {
            var kept = Kept(run, lines.Key);
            foreach (var line in lines)
            {
                var taken = Math.Max(0, line.Count - kept);
                kept = Math.Max(0, kept - line.Count);
                if (taken == 0)
                    continue;
                free[line.Product] -= taken;
                run.Holds.Add(new Hold(line.Product, taken, step.Id, line.Until ?? step.Id));
            }
        }
    }

    /// <summary>Notes each run that stands still this minute, and what its first step that could go on is waiting for.</summary>
    private void LogWaits(List<SimEvent> events)
    {
        foreach (var run in Open)
        {
            var stuck = run.Steps.Any(s => s.Phase == StepPhase.Running)
                ? null
                : run.Steps.FirstOrDefault(s => s.WaitingFor is not null);
            var before = run.StandsFor;
            run.StandsFor = stuck is null ? null : (stuck.Step.Id, stuck.WaitingFor!);
            if (run.StandsFor is not { } now)
                continue;
            if (before != now)
                events.Add(new StepWaits(Now, run.Crate, run.Function.Id, now.Step, now.For, run.L));
            var last = waits.FindLastIndex(w => w.Run == run.Id);
            if (last >= 0 && waits[last] is var wait
                && (wait.Step, wait.For) == now && wait.Start + wait.Minutes == Now)
                waits[last] = wait with { Minutes = wait.Minutes + 1 };
            else
                waits.Add(new Wait(run.Crate, run.Id, now.Step, now.For, Now, 1));
        }
    }

    /// <summary>
    /// One minute on every running step: those with a crew only while people are working, a machine left alone at
    /// any time. Each person on a step adds a minute of work to the run's l.
    /// </summary>
    private void Work()
    {
        foreach (var run in Open)
            foreach (var state in run.Steps.Where(s => s.Phase == StepPhase.Running))
            {
                if (state.Crew.Count > 0 && !Working)
                    continue;
                state.MinutesWorked++;
                run.L += Hours.FromMinutes(state.Crew.Count);
            }

        if (!Working)
            return;
        WorkingMinutes++;
        foreach (var e in equipment)
            inUse[e.Product] += e.Count - free[e.Product];
    }

    /// <summary>One minute in the work log for everyone at work: on their step, or to pooled time.</summary>
    private void LogWork()
    {
        var stoppedFor = clock.StoppedFor(Now);
        foreach (var person in people)
        {
            var before = open.GetValueOrDefault(person.Id);
            WorkLogEntry? entry = null;
            if (clock.AtWork(person, Now))
            {
                var pooled = stoppedFor
                    ?? (supportRoles.Contains(person.Role) ? PooledWork.Support
                        : on.ContainsKey(person.Id) ? null
                        : PooledWork.Waiting);
                entry = pooled is null && on[person.Id] is var (run, state)
                    ? new WorkLogEntry(person.Id, run.Id, state.Step.Id, Now, 1)
                    : new WorkLogEntry(person.Id, null, null, Now, 1, pooled);
                var (onCrates, waiting) = shared.GetValueOrDefault(person.Id);
                if (pooled is null)
                    shared[person.Id] = (onCrates + 1, waiting);
                else if (pooled is PooledWork.Waiting)
                    shared[person.Id] = (onCrates, waiting + 1);
            }

            if (before is not null && entry is not null
                && (before.Run, before.Step, before.Pooled) == (entry.Run, entry.Step, entry.Pooled))
            {
                open[person.Id] = before with { Minutes = before.Minutes + 1 };
                continue;
            }
            if (before is not null)
                closed.Add(before);
            if (entry is null)
                open.Remove(person.Id);
            else
                open[person.Id] = entry;
        }
    }

    private void FinishSteps(List<SimEvent> events)
    {
        foreach (var run in Open.ToList())
        {
            foreach (var state in run.Steps.Where(s => s.Phase == StepPhase.Running && s.MinutesWorked == s.Step.Minutes))
            {
                state.Phase = StepPhase.Done;
                foreach (var person in state.Crew)
                    on.Remove(person);
                foreach (var hold in run.Holds.Where(h => h.Until == state.Step.Id))
                    free[hold.Product] += hold.Count;
                run.Holds.RemoveAll(h => h.Until == state.Step.Id);
                events.Add(new StepFinished(Now, run.Crate, run.Function.Id, state.Step.Id, state.Crew, run.L));
            }
            if (run.Steps.All(s => s.Phase == StepPhase.Done))
            {
                run.Finished = Now;
                events.Add(new RunFinished(Now, run.Crate, run.Function.Id, run.L));
                MoveOn(run, events);
            }
        }
    }

    /// <summary>
    /// The crate goes to the first function that takes its main output, and a run starts there at once.
    /// It is moved inside the building, so it isn't a transfer: it keeps its hours as they are.
    /// </summary>
    private void MoveOn(Run run, List<SimEvent> events)
    {
        var product = run.Function.MainOutput.Product;
        var next = functions.FirstOrDefault(f => f.Inputs.Any(i => i.Product == product));
        if (next is null)
            return;
        var moved = NewRun(run.Crate, next, run.L);
        events.Add(new RunStarted(Now, moved.Crate, next.Id, moved.L));
    }
}

/// <summary>A crate being made at one function: where its hours build up, step by step (plans: data model, Run).</summary>
public sealed class Run
{
    internal Run(int id, int crate, Function function, long started, Hours carriedIn)
    {
        Id = id;
        Crate = crate;
        Function = function;
        Started = started;
        CarriedIn = carriedIn;
        L = carriedIn;
        Steps = function.Steps.OrderBy(s => s.Id).Select(s => new StepState(s)).ToList();
    }

    public int Id { get; }

    /// <summary>The crate's number. It keeps it from function to function.</summary>
    public int Crate { get; }

    public Function Function { get; }
    public long Started { get; }
    public long? Finished { get; internal set; }
    public bool Done => Finished is not null;

    /// <summary>Its steps, by id.</summary>
    public IReadOnlyList<StepState> Steps { get; }

    /// <summary>The hours the crate came in with, from the functions before this one.</summary>
    public Hours CarriedIn { get; }

    /// <summary>Living labour on the crate so far: what it came in with, and the minutes worked on its steps here.</summary>
    public Hours L { get; internal set; }

    /// <summary>The hours worked on it at this function.</summary>
    public Hours WorkedHere => L - CarriedIn;

    /// <summary>The machines and tools it has taken, and won't share until it frees them (gap 79).</summary>
    internal List<Hold> Holds { get; } = [];

    /// <summary>If it stands still: the step that can't go on, and the machine or role it waits for.</summary>
    internal (int Step, string For)? StandsFor { get; set; }

    internal bool IsDone(int stepId) => Steps.Single(s => s.Step.Id == stepId).Phase == StepPhase.Done;
}

/// <summary>Equipment a run has taken: at which step, and at the end of which it is freed.</summary>
internal sealed record Hold(string Product, int Count, int TakenBy, int Until);

/// <summary>Where one step of a run has got to.</summary>
public sealed class StepState(Step step)
{
    public Step Step { get; } = step;
    public StepPhase Phase { get; internal set; }
    public long? Started { get; internal set; }
    public int MinutesWorked { get; internal set; }

    /// <summary>The ids of the people on it, or while it is paused, of those who left it.</summary>
    public IReadOnlyList<int> Crew { get; internal set; } = [];

    /// <summary>The machine or role it lacks this minute, if it could go on but for that.</summary>
    internal string? WaitingFor { get; set; }
}

/// <summary>A paused step has been left by its crew, and keeps its machine until someone takes it up again.</summary>
public enum StepPhase { Waiting, Running, Paused, Done }

/// <summary>
/// A person's minutes on one thing without a break: a step of a run, or pooled time, when run and step are empty
/// (plans: data model, the books, WorkLog).
/// </summary>
public sealed record WorkLogEntry(int Person, int? Run, int? Step, long Start, int Minutes, PooledWork? Pooled = null);

/// <summary>Worked time that goes on no crate (plans: accounting, the production time of a batch).</summary>
public enum PooledWork { Waiting, Break, Cleaning, Support }

/// <summary>A stretch in which a crate stood still while people were working, and the machine or role it stood for.</summary>
public sealed record Wait(int Crate, int Run, int Step, string For, long Start, int Minutes);

/// <summary>How many there are of a machine or tool, and the working minutes they were taken, added up.</summary>
public sealed record EquipmentUse(string Product, int Count, long Minutes);

/// <summary>Something that happened, at a tick, for the log. L is the crate's hours of work at that moment.</summary>
public abstract record SimEvent(long Tick);

public sealed record DayStarted(long Tick) : SimEvent(Tick);

public sealed record DayEnded(long Tick) : SimEvent(Tick);

/// <summary>Everyone at work stops, for a break or to clean.</summary>
public sealed record EveryoneStopped(long Tick, PooledWork For) : SimEvent(Tick);

public sealed record EveryoneBack(long Tick, PooledWork From) : SimEvent(Tick);

public sealed record RunStarted(long Tick, int Crate, string Function, Hours L) : SimEvent(Tick);

public sealed record StepStarted(long Tick, int Crate, string Function, int Step, IReadOnlyList<int> People, Hours L) : SimEvent(Tick);

/// <summary>A crate stands still: its step could go on, but for a machine or a role.</summary>
public sealed record StepWaits(long Tick, int Crate, string Function, int Step, string For, Hours L) : SimEvent(Tick);

public sealed record StepPaused(long Tick, int Crate, string Function, int Step, IReadOnlyList<int> People, Hours L) : SimEvent(Tick);

public sealed record StepResumed(long Tick, int Crate, string Function, int Step, IReadOnlyList<int> People, Hours L) : SimEvent(Tick);

public sealed record StepFinished(long Tick, int Crate, string Function, int Step, IReadOnlyList<int> People, Hours L) : SimEvent(Tick);

/// <summary>A crate still in progress at the end of the shift, waiting for the morning.</summary>
public sealed record RunWaits(long Tick, int Crate, string Function, Hours L) : SimEvent(Tick);

public sealed record RunFinished(long Tick, int Crate, string Function, Hours L) : SimEvent(Tick);
