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
/// With the means of production, a run takes what it needs from the gate when it starts (c), and each minute a
/// machine or tool is worked passes on its wear (f); tooling wears by the units made with it. Each open day the
/// building passes on its wear and uses its own electricity, to the unit's pooled time.
/// </summary>
public sealed class Simulation
{
    private readonly IReadOnlyList<Function> functions;
    private readonly IReadOnlyList<Equipment> equipment;
    private readonly HashSet<string> supportRoles;
    private readonly List<Person> people;
    private readonly Clock clock;
    private readonly ProductionOrder? order;
    private readonly MeansOfProduction? means;
    private readonly HashSet<string> fromOutside;
    private readonly List<Run> runs = [];
    private readonly List<Run> open = [];
    private readonly List<SimEvent> pending = [];
    private readonly List<Wait> waits = [];
    private int crates;

    // Looked up by key only, never gone through in order, so runs repeat.
    private readonly Dictionary<int, (Run Run, StepState State)> on = [];
    private readonly Dictionary<string, int> free;
    private readonly Dictionary<string, long> inUse;
    private readonly Dictionary<int, Person> byId;
    private readonly Dictionary<int, WorkLogEntry> current = [];
    private readonly List<WorkLogEntry> closed = [];
    private readonly Dictionary<int, (long OnCrates, long Waiting)> shared = [];
    private readonly Dictionary<int, int> lastWait = [];
    private readonly List<Withdrawal> withdrawals = [];
    private readonly List<AssetUse> assetUses = [];
    private readonly Dictionary<(int Run, string Asset), int> lastUse = [];
    private readonly Dictionary<string, decimal> taken = [];
    private decimal buildingDays;

    // Who works today, worked out once a day.
    private long today = -1;
    private bool openToday;
    private readonly HashSet<int> workToday = [];

    public Simulation(Definitions definitions, World world, Clock clock, ProductionOrder? order = null, MeansOfProduction? means = null)
    {
        functions = definitions.Functions;
        this.means = means;
        fromOutside = Definitions.InputsFromOutside(functions).Select(i => i.Product).ToHashSet();
        equipment = world.Equipment;
        supportRoles = definitions.Roles.Where(r => r.Work == RoleWork.Support).Select(r => r.Id).ToHashSet();
        people = world.People.OrderBy(p => p.Id).ToList();
        byId = people.ToDictionary(p => p.Id);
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
        [.. closed, .. people.Where(p => current.ContainsKey(p.Id)).Select(p => current[p.Id])];

    /// <summary>What the unit took from the gate, in the order it took it: for a run's inputs, or for the building's own use.</summary>
    public IReadOnlyList<Withdrawal> Withdrawals => withdrawals;

    /// <summary>The wear passed on by the machines, tools and building, in the order the uses began.</summary>
    public IReadOnlyList<AssetUse> AssetUses => assetUses;

    /// <summary>The runs not yet done, oldest first.</summary>
    public IReadOnlyList<Run> OpenRuns => open;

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

    /// <summary>
    /// The unit's books for a stretch of time, from its entries: f is the wear passed on, c what was taken from the
    /// gate, l the minutes in the work log, and the output what the last function finished. A stretch that starts or
    /// ends in the middle of a work log entry takes the minutes of it that fall inside.
    /// </summary>
    public UnitBooks Books(long from, long to)
    {
        bool In(long tick) => tick >= from && tick < to;
        var last = functions.Single(f => functions.All(g => g.Inputs.All(i => i.Product != f.MainOutput.Product)));
        return new UnitBooks(
            new Hours(assetUses.Where(u => In(u.Start)).Sum(u => u.Hours.Seconds)),
            new Hours(withdrawals.Where(w => In(w.Tick)).Sum(w => (w.Goods + w.Freight).Seconds)),
            Hours.FromMinutes(WorkLog.Sum(w => Math.Max(0, Math.Min(to, w.Start + w.Minutes) - Math.Max(from, w.Start)))),
            (long)runs.Where(r => r.Function == last && r.Finished is { } done && In(done)).Sum(r => r.Function.MainOutput.Quantity));
    }

    /// <summary>The working minutes so far: those in the shift, less breaks and cleaning.</summary>
    public long WorkingMinutes { get; private set; }

    /// <summary>Starts a new crate at a function now. Its steps start at the next tick that has a crew, a machine and a shift for them.</summary>
    public Run StartRun(Function function)
    {
        var run = NewRun(++crates, function, default, default, default);
        pending.Add(new RunStarted(Now, run.Crate, function.Id, run.L));
        return run;
    }

    /// <summary>Advances the clock by some minutes and says what happened, in order.</summary>
    public IReadOnlyList<SimEvent> Step(int ticks = 1)
    {
        var events = new List<SimEvent>();
        for (var i = 0; i < ticks; i++)
        {
            Today();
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

    /// <summary>
    /// Runs the clock up to a tick, without keeping the events. Stretches when nobody is at work and nothing is
    /// running are passed over at once, since nothing can happen in them: nights, weekends and closures.
    /// </summary>
    public void RunTo(long end)
    {
        while (Now < end)
        {
            Today();
            if (Idle())
                Now = Math.Min(end, NextShift());
            else
                Step();
        }
    }

    /// <summary>Nobody at work, no shift starting or ending, and no step running or about to start on its own.</summary>
    private bool Idle() =>
        pending.Count == 0
        && !(openToday && (clock.InShiftHours(Now) || clock.IsDayEnd(Now)))
        && !open.Any(r => r.Steps.Any(s => s.Phase == StepPhase.Running
            || s.Phase == StepPhase.Waiting && s.Step.Crew.Count == 0 && s.Step.After.All(r.IsDone)));

    /// <summary>The start of the next shift after now.</summary>
    private long NextShift()
    {
        var start = clock.FirstTick % Clock.MinutesPerDay;
        for (var day = clock.DateOf(Now); ; day = day.AddDays(1))
        {
            var tick = clock.Midnight(day) + start;
            if (tick > Now && clock.IsOpen(day))
                return tick;
        }
    }

    /// <summary>Works out once a day whether the units are open and who is at work.</summary>
    private void Today()
    {
        var day = Now / Clock.MinutesPerDay;
        if (day == today)
            return;
        today = day;
        var date = clock.DateOf(Now);
        openToday = clock.IsOpen(date);
        workToday.Clear();
        foreach (var person in people)
            if (clock.WorksOn(person, date))
                workToday.Add(person.Id);
    }

    private bool AtWork(Person person) => workToday.Contains(person.Id) && clock.InTheirHours(person, Now);

    /// <summary>Whether this minute is in the shift, and not a break or the cleaning.</summary>
    private bool Working => openToday && clock.InShiftHours(Now) && clock.StoppedFor(Now) is null;

    /// <summary>A run starts at a function, with what the crate carries in, and takes what it needs from the gate.</summary>
    private Run NewRun(int crate, Function function, Hours f, Hours c, Hours l)
    {
        var run = new Run(runs.Count + 1, crate, function, Now, f, c, l);
        runs.Add(run);
        open.Add(run);
        if (means is not null)
            foreach (var input in function.Inputs.Where(i => fromOutside.Contains(i.Product)))
                run.C += Take(input.Product, input.Quantity, run.Id);
        return run;
    }

    /// <summary>Takes a quantity from the gate, and enters it in the books. Its hours are the goods and the freight on them.</summary>
    private Hours Take(string product, decimal quantity, int? run)
    {
        var price = means!.PriceOf(product)!;
        var before = taken.GetValueOrDefault(product);
        var after = taken[product] = before + quantity;
        var goods = price.Goods(after) - price.Goods(before);
        var freight = price.Freight(after) - price.Freight(before);
        withdrawals.Add(new Withdrawal(Now, run, product, quantity, goods, freight));
        return goods + freight;
    }

    /// <summary>
    /// Passes on an asset's wear for some use, to a run or, with none, to pooled time. Its hours are what the run's
    /// total use of it has reached less what it had reached before. Use by the same run in the minute after its
    /// last goes on the same entry.
    /// </summary>
    private Hours Wear(Run? run, string asset, decimal use, int minutes, Func<decimal, Hours> wear, decimal before)
    {
        var hours = wear(before + use) - wear(before);
        var key = (run?.Id ?? 0, asset);
        if (minutes > 0 && lastUse.TryGetValue(key, out var last) && assetUses[last] is var entry
            && entry.Start + entry.Minutes == Now)
        {
            assetUses[last] = entry with { Minutes = entry.Minutes + minutes, Use = entry.Use + use, Hours = entry.Hours + hours };
            return hours;
        }
        lastUse[key] = assetUses.Count;
        assetUses.Add(new AssetUse(Now, minutes, asset, run?.Id, use, hours));
        return hours;
    }

    private IEnumerable<Run> Open => open;

    /// <summary>
    /// At the start of the day its batches start. When anyone goes home, the step they are on pauses, keeping its
    /// machine. At the end of the day every run still open waits for the morning.
    /// </summary>
    private void ShiftChanges(List<SimEvent> events)
    {
        if (clock.IsDayStart(Now))
        {
            events.Add(new DayStarted(Now));
            if (means?.Building is { } building)
            {
                Wear(null, building.Id, 1, 0, means.BuildingWear, buildingDays++);
                foreach (var use in building.DailyUse)
                    Take(use.Product, use.Quantity, null);
            }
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
        else if (openToday && clock.StoppedFor(Now) is { } stop && clock.StoppedFor(Now - 1) != stop)
            events.Add(new EveryoneStopped(Now, stop));
        else if (openToday && clock.InShiftHours(Now) && clock.StoppedFor(Now) is null && clock.StoppedFor(Now - 1) is { } over)
            events.Add(new EveryoneBack(Now, over));

        foreach (var run in Open)
            foreach (var state in run.Steps.Where(s => s.Phase == StepPhase.Running))
            {
                if (state.Crew.All(id => AtWork(byId[id])))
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
                    if (state.Crew.All(id => IsFree(byId[id])))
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

    private bool IsFree(Person person) => AtWork(person) && !on.ContainsKey(person.Id);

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
            if (lastWait.TryGetValue(run.Id, out var last) && waits[last] is var wait
                && (wait.Step, wait.For) == now && wait.Start + wait.Minutes == Now)
                waits[last] = wait with { Minutes = wait.Minutes + 1 };
            else
            {
                lastWait[run.Id] = waits.Count;
                waits.Add(new Wait(run.Crate, run.Id, now.Step, now.For, Now, 1));
            }
        }
    }

    /// <summary>
    /// One minute on every running step: those with a crew only while people are working, a machine left alone at
    /// any time. Each person on a step adds a minute of work to the run's l, and each machine or tool it works with
    /// a minute of its wear to the run's f.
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
                if (means is not null)
                    foreach (var line in state.Step.Equipment)
                        if (means.AssetOf(line.Product) is { Life.Measure: LifeMeasure.HoursUsed } asset)
                            run.F += Wear(run, line.Product, line.Count / 60m, 1, asset.Wear, run.Used(line.Product, line.Count / 60m));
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
            var before = current.GetValueOrDefault(person.Id);
            WorkLogEntry? entry = null;
            if (AtWork(person))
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
                current[person.Id] = before with { Minutes = before.Minutes + 1 };
                continue;
            }
            if (before is not null)
                closed.Add(before);
            if (entry is null)
                current.Remove(person.Id);
            else
                current[person.Id] = entry;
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
                if (means is not null)
                    foreach (var line in state.Step.Equipment)
                        if (means.AssetOf(line.Product) is { Life.Measure: LifeMeasure.UnitsMade } tooling)
                        {
                            var made = run.Function.MainOutput.Quantity;
                            run.F += Wear(run, line.Product, made, 0, tooling.Wear, run.Used(line.Product, made));
                        }
                foreach (var hold in run.Holds.Where(h => h.Until == state.Step.Id))
                    free[hold.Product] += hold.Count;
                run.Holds.RemoveAll(h => h.Until == state.Step.Id);
                events.Add(new StepFinished(Now, run.Crate, run.Function.Id, state.Step.Id, state.Crew, run.L));
            }
            if (run.Steps.All(s => s.Phase == StepPhase.Done))
            {
                run.Finished = Now;
                open.Remove(run);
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
        var moved = NewRun(run.Crate, next, run.F, run.C, run.L);
        events.Add(new RunStarted(Now, moved.Crate, next.Id, moved.L));
    }
}

/// <summary>A crate being made at one function: where its hours build up, step by step (plans: data model, Run).</summary>
public sealed class Run
{
    internal Run(int id, int crate, Function function, long started, Hours carriedF, Hours carriedC, Hours carriedIn)
    {
        Id = id;
        Crate = crate;
        Function = function;
        Started = started;
        CarriedF = carriedF;
        CarriedC = carriedC;
        CarriedIn = carriedIn;
        F = carriedF;
        C = carriedC;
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

    /// <summary>The wear and the materials the crate came in with, from the functions before this one.</summary>
    public Hours CarriedF { get; }

    public Hours CarriedC { get; }

    /// <summary>Fixed means of production so far: the wear on the machines and tools it was worked with.</summary>
    public Hours F { get; internal set; }

    /// <summary>Circulating means of production so far: what it took from the gate, with the freight on it.</summary>
    public Hours C { get; internal set; }

    /// <summary>All its hours: f + c + l.</summary>
    public Hours Product => F + C + L;

    private readonly Dictionary<string, decimal> used = [];

    /// <summary>Adds use of an asset at this function, and says how much there was before.</summary>
    internal decimal Used(string asset, decimal use)
    {
        var before = used.GetValueOrDefault(asset);
        used[asset] = before + use;
        return before;
    }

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

/// <summary>
/// Something taken from the gate (plans: accounting, withdrawn from the community): for a run's inputs, or with no
/// run for the building's own use. Its hours are the goods' and the freight's, both c.
/// </summary>
public sealed record Withdrawal(long Tick, int? Run, string Product, decimal Quantity, Hours Goods, Hours Freight);

/// <summary>
/// An asset's past labour passing into a product as f (plans: data model, AssetUse). Charged to a run, or with none
/// to the unit's pooled time, as the building's day is. Use is in the asset's own measure: hours used, units made or
/// days; minutes is how long it was used for, and none for use that isn't timed.
/// </summary>
public sealed record AssetUse(long Start, int Minutes, string Asset, int? Run, decimal Use, Hours Hours);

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
