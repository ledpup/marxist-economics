namespace Simulator.Engine;

/// <summary>
/// The clock running over one function's work (plans: simulation engine, Production). Each tick is one minute:
/// steps that can start do, everyone on a step works a minute, and steps whose minutes are worked finish.
/// For now there are no shifts, machines or stock: a run's steps wait only for each other and for a crew.
/// </summary>
public sealed class Simulation
{
    private readonly Function function;
    private readonly List<Person> people;
    private readonly HashSet<int> busy = [];
    private readonly List<Run> runs = [];
    private readonly List<WorkLogEntry> workLog = [];
    private readonly List<SimEvent> pending = [];

    public Simulation(Function function, IEnumerable<Person> people, long startTick)
    {
        this.function = function;
        this.people = people.OrderBy(p => p.Id).ToList();
        Now = startTick;
    }

    /// <summary>The current tick: minutes since midnight at the start of the first day.</summary>
    public long Now { get; private set; }

    /// <summary>Every run, oldest first.</summary>
    public IReadOnlyList<Run> Runs => runs;

    /// <summary>Each person's minutes on each step they worked, in the order the steps finished.</summary>
    public IReadOnlyList<WorkLogEntry> WorkLog => workLog;

    /// <summary>Starts a batch now. Its steps start at the next tick that has a crew for them.</summary>
    public Run StartRun()
    {
        var run = new Run(runs.Count + 1, function, Now);
        runs.Add(run);
        pending.Add(new RunStarted(Now, run.Id, function.Id));
        return run;
    }

    /// <summary>Advances the clock by some minutes and says what happened, in order.</summary>
    public IReadOnlyList<SimEvent> Step(int ticks = 1)
    {
        var events = new List<SimEvent>(pending);
        pending.Clear();
        for (var i = 0; i < ticks; i++)
        {
            StartSteps(events);
            Work();
            Now++;
            FinishSteps(events);
        }
        return events;
    }

    private IEnumerable<Run> Open => runs.Where(r => !r.Done).OrderBy(r => r.Started).ThenBy(r => r.Id);

    /// <summary>The oldest run goes first, then the lower step id; of the free people with the role, the lowest id.</summary>
    private void StartSteps(List<SimEvent> events)
    {
        foreach (var run in Open)
            foreach (var state in run.Steps)
            {
                if (state.Phase != StepPhase.Waiting || !state.Step.After.All(run.IsDone))
                    continue;
                var crew = FindCrew(state.Step);
                if (crew is null)
                    continue;
                state.Phase = StepPhase.Running;
                state.Started = Now;
                state.Crew = crew;
                busy.UnionWith(crew);
                events.Add(new StepStarted(Now, run.Id, function.Id, state.Step.Id, crew, run.L));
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

    /// <summary>One minute on every running step. Each person on it adds a minute of work to the run's l.</summary>
    private void Work()
    {
        foreach (var run in Open)
            foreach (var state in run.Steps.Where(s => s.Phase == StepPhase.Running))
            {
                state.MinutesWorked++;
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
                foreach (var person in state.Crew)
                    workLog.Add(new WorkLogEntry(person, run.Id, state.Step.Id, state.Started!.Value, state.MinutesWorked));
                events.Add(new StepFinished(Now, run.Id, function.Id, state.Step.Id, state.Crew, run.L));
            }
            if (run.Steps.All(s => s.Phase == StepPhase.Done))
            {
                run.Finished = Now;
                events.Add(new RunFinished(Now, run.Id, function.Id, run.L));
            }
        }
    }
}

/// <summary>A batch being made: where its hours build up, step by step (plans: data model, Run).</summary>
public sealed class Run
{
    internal Run(int id, Function function, long started)
    {
        Id = id;
        Function = function;
        Started = started;
        Steps = function.Steps.OrderBy(s => s.Id).Select(s => new StepState(s)).ToList();
    }

    public int Id { get; }
    public Function Function { get; }
    public long Started { get; }
    public long? Finished { get; internal set; }
    public bool Done => Finished is not null;

    /// <summary>Its steps, by id.</summary>
    public IReadOnlyList<StepState> Steps { get; }

    /// <summary>Living labour built up so far: the minutes worked on its steps.</summary>
    public Hours L { get; internal set; }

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
}

public enum StepPhase { Waiting, Running, Done }

/// <summary>A person's minutes on one step of one run (plans: data model, the books, WorkLog).</summary>
public sealed record WorkLogEntry(int Person, int Run, int Step, long Start, int Minutes);

/// <summary>Something that happened, at a tick, for the log.</summary>
public abstract record SimEvent(long Tick);

public sealed record RunStarted(long Tick, int Run, string Function) : SimEvent(Tick);

/// <param name="L">The run's hours of work so far.</param>
public sealed record StepStarted(long Tick, int Run, string Function, int Step, IReadOnlyList<int> People, Hours L) : SimEvent(Tick);

/// <param name="L">The run's hours of work so far.</param>
public sealed record StepFinished(long Tick, int Run, string Function, int Step, IReadOnlyList<int> People, Hours L) : SimEvent(Tick);

/// <param name="L">The run's hours of work in all.</param>
public sealed record RunFinished(long Tick, int Run, string Function, Hours L) : SimEvent(Tick);
