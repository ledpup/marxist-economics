namespace Simulator.Engine;

/// <summary>
/// The clock running over a unit's functions (plans: simulation engine, Production). Each tick is one minute:
/// steps that can start do, everyone on a step works a minute, and steps whose minutes are worked finish.
/// When a run is done, its crate goes straight on to the function that takes its main output.
/// Steps with a crew work only in the shift; a step left unfinished at the end of it waits for the morning.
/// With a production order, its batches start at the function it names each time the shift starts.
/// For now there are no machines or stock: a run's steps wait only for each other, a crew and the shift.
/// </summary>
public sealed class Simulation
{
    private readonly IReadOnlyList<Function> functions;
    private readonly List<Person> people;
    private readonly Clock clock;
    private readonly HashSet<int> busy = [];
    private readonly List<Run> runs = [];
    private readonly List<WorkLogEntry> workLog = [];
    private readonly List<SimEvent> pending = [];
    private readonly ProductionOrder? order;
    private int crates;

    public Simulation(IReadOnlyList<Function> functions, IEnumerable<Person> people, Clock clock, ProductionOrder? order = null)
    {
        this.functions = functions;
        this.people = people.OrderBy(p => p.Id).ToList();
        this.clock = clock;
        this.order = order;
        Now = clock.FirstTick;
    }

    /// <summary>The current tick: minutes since midnight at the start of the first day.</summary>
    public long Now { get; private set; }

    /// <summary>Every run, oldest first.</summary>
    public IReadOnlyList<Run> Runs => runs;

    /// <summary>
    /// Each person's minutes on each step they worked, in the order they stopped. A step the shift cuts
    /// in two has two entries, so no two of a person's entries overlap.
    /// </summary>
    public IReadOnlyList<WorkLogEntry> WorkLog => workLog;

    /// <summary>Starts a new crate at a function now. Its steps start at the next tick that has a crew and a shift for them.</summary>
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
            Work();
            Now++;
            FinishSteps(events);
        }
        return events;
    }

    private Run NewRun(int crate, Function function, Hours carriedIn)
    {
        var run = new Run(runs.Count + 1, crate, function, Now, carriedIn);
        runs.Add(run);
        return run;
    }

    private IEnumerable<Run> Open => runs.Where(r => !r.Done).OrderBy(r => r.Started).ThenBy(r => r.Id);

    private static IEnumerable<StepState> Running(Run run, bool crewed) =>
        run.Steps.Where(s => s.Phase == StepPhase.Running && (s.Step.Crew.Count > 0) == crewed);

    /// <summary>
    /// At the start of the shift, paused steps resume and the day's batches start; at its end, steps with a crew
    /// pause and runs wait.
    /// </summary>
    private void ShiftChanges(List<SimEvent> events)
    {
        if (clock.IsDayStart(Now))
        {
            events.Add(new DayStarted(Now));
            foreach (var run in Open)
                foreach (var state in Running(run, crewed: true))
                {
                    state.SegmentStart = Now;
                    events.Add(new StepResumed(Now, run.Crate, run.Function.Id, state.Step.Id, state.Crew, run.L));
                }
            if (order is not null)
            {
                var function = functions.Single(f => f.Id == order.Function);
                for (var i = 0; i < order.BatchesPerDay; i++)
                    StartRun(function);
            }
        }
        else if (clock.IsDayEnd(Now))
        {
            events.Add(new DayEnded(Now));
            foreach (var run in Open)
            {
                foreach (var state in Running(run, crewed: true))
                {
                    LogWork(run, state);
                    events.Add(new StepPaused(Now, run.Crate, run.Function.Id, state.Step.Id, state.Crew, run.L));
                }
                events.Add(new RunWaits(Now, run.Crate, run.Function.Id, run.L));
            }
        }
    }

    /// <summary>
    /// The oldest run goes first, then the lower step id; of the free people with the role, the lowest id.
    /// A step with a crew starts only in the shift; a machine left running alone can start at any time.
    /// </summary>
    private void StartSteps(List<SimEvent> events)
    {
        foreach (var run in Open)
            foreach (var state in run.Steps)
            {
                if (state.Phase != StepPhase.Waiting || !state.Step.After.All(run.IsDone))
                    continue;
                if (state.Step.Crew.Count > 0 && !clock.OnShift(Now))
                    continue;
                var crew = FindCrew(state.Step);
                if (crew is null)
                    continue;
                state.Phase = StepPhase.Running;
                state.Started = Now;
                state.SegmentStart = Now;
                state.Crew = crew;
                busy.UnionWith(crew);
                events.Add(new StepStarted(Now, run.Crate, run.Function.Id, state.Step.Id, crew, run.L));
            }
    }

    private List<int>? FindCrew(Step step)
    {
        var crew = new List<int>();
        foreach (var line in step.Crew)
        {
            var free = people.Where(p => p.Role == line.Role && !busy.Contains(p.Id) && !crew.Contains(p.Id))
                .Take(line.People).Select(p => p.Id).ToList();
            if (free.Count < line.People)
                return null;
            crew.AddRange(free);
        }
        return crew;
    }

    /// <summary>
    /// One minute on every running step: those with a crew in the shift only, a machine left alone at any time.
    /// Each person on a step adds a minute of work to the run's l.
    /// </summary>
    private void Work()
    {
        var onShift = clock.OnShift(Now);
        foreach (var run in Open)
            foreach (var state in run.Steps.Where(s => s.Phase == StepPhase.Running))
            {
                if (state.Crew.Count > 0 && !onShift)
                    continue;
                state.MinutesWorked++;
                state.SegmentMinutes++;
                run.L += Hours.FromMinutes(state.Crew.Count);
            }
    }

    private void FinishSteps(List<SimEvent> events)
    {
        foreach (var run in Open.ToList())
        {
            foreach (var state in run.Steps.Where(s => s.Phase == StepPhase.Running && s.MinutesWorked == s.Step.Minutes))
            {
                state.Phase = StepPhase.Done;
                busy.ExceptWith(state.Crew);
                LogWork(run, state);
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

    private void LogWork(Run run, StepState state)
    {
        if (state.SegmentMinutes > 0)
            foreach (var person in state.Crew)
                workLog.Add(new WorkLogEntry(person, run.Id, state.Step.Id, state.SegmentStart, state.SegmentMinutes));
        state.SegmentMinutes = 0;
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

    internal bool IsDone(int stepId) => Steps.Single(s => s.Step.Id == stepId).Phase == StepPhase.Done;
}

/// <summary>Where one step of a run has got to.</summary>
public sealed class StepState(Step step)
{
    public Step Step { get; } = step;
    public StepPhase Phase { get; internal set; }
    public long? Started { get; internal set; }
    public int MinutesWorked { get; internal set; }

    /// <summary>The ids of the people on it.</summary>
    public IReadOnlyList<int> Crew { get; internal set; } = [];

    /// <summary>When the current stretch of work began, and its minutes so far: one work log entry.</summary>
    internal long SegmentStart { get; set; }
    internal int SegmentMinutes { get; set; }
}

public enum StepPhase { Waiting, Running, Done }

/// <summary>A person's minutes on one step of one run, worked without a break (plans: data model, the books, WorkLog).</summary>
public sealed record WorkLogEntry(int Person, int Run, int Step, long Start, int Minutes);

/// <summary>Something that happened, at a tick, for the log. L is the crate's hours of work at that moment.</summary>
public abstract record SimEvent(long Tick);

public sealed record DayStarted(long Tick) : SimEvent(Tick);

public sealed record DayEnded(long Tick) : SimEvent(Tick);

public sealed record RunStarted(long Tick, int Crate, string Function, Hours L) : SimEvent(Tick);

public sealed record StepStarted(long Tick, int Crate, string Function, int Step, IReadOnlyList<int> People, Hours L) : SimEvent(Tick);

public sealed record StepPaused(long Tick, int Crate, string Function, int Step, IReadOnlyList<int> People, Hours L) : SimEvent(Tick);

public sealed record StepResumed(long Tick, int Crate, string Function, int Step, IReadOnlyList<int> People, Hours L) : SimEvent(Tick);

public sealed record StepFinished(long Tick, int Crate, string Function, int Step, IReadOnlyList<int> People, Hours L) : SimEvent(Tick);

/// <summary>A crate still in progress at the end of the shift, waiting for the morning.</summary>
public sealed record RunWaits(long Tick, int Crate, string Function, Hours L) : SimEvent(Tick);

public sealed record RunFinished(long Tick, int Crate, string Function, Hours L) : SimEvent(Tick);
