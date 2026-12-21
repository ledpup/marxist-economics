namespace Simulator.Engine;

/// <summary>When the run starts, and the working day. A tick is one minute, counted from midnight at the start of the first day.</summary>
/// <param name="StartDate">The first day.</param>
/// <param name="DayStarts">When the shift starts each day.</param>
/// <param name="DayEnds">When it ends. Work in progress then waits for the morning.</param>
/// <param name="Breaks">When everyone at work stops for a break. Breaks are worked time (gap 44).</param>
/// <param name="Cleaning">When everyone at work stops to clean, until cleaning is rostered (gap 75).</param>
public sealed record Clock(
    DateOnly StartDate, TimeOnly DayStarts, TimeOnly DayEnds, IReadOnlyList<TimeSlot>? Breaks = null, TimeSlot? Cleaning = null)
{
    private const int MinutesPerDay = 24 * 60;

    public IReadOnlyList<TimeSlot> Breaks { get; init; } = Breaks ?? [];

    /// <summary>The tick at which the first day's work starts.</summary>
    public long FirstTick => Minute(DayStarts);

    /// <summary>Whether the minute starting at this tick is in the shift.</summary>
    public bool OnShift(long tick) => tick % MinutesPerDay >= Minute(DayStarts) && tick % MinutesPerDay < Minute(DayEnds);

    public bool IsDayStart(long tick) => tick % MinutesPerDay == Minute(DayStarts);

    public bool IsDayEnd(long tick) => tick % MinutesPerDay == Minute(DayEnds);

    /// <summary>Whether someone is at work in the minute starting at this tick: in their hours, and not on their day off.</summary>
    public bool AtWork(Person person, long tick) =>
        tick % MinutesPerDay >= Minute(person.Starts ?? DayStarts)
        && tick % MinutesPerDay < Minute(person.Ends ?? DayEnds)
        && At(tick).DayOfWeek != person.DayOff;

    /// <summary>What everyone at work has stopped for in the minute starting at this tick, if anything.</summary>
    public PooledWork? StoppedFor(long tick) =>
        Breaks.Any(b => In(b, tick)) ? PooledWork.Break
        : Cleaning is { } cleaning && In(cleaning, tick) ? PooledWork.Cleaning
        : null;

    private static bool In(TimeSlot slot, long tick) =>
        tick % MinutesPerDay >= Minute(slot.Starts) && tick % MinutesPerDay < Minute(slot.Starts) + slot.Minutes;

    private static int Minute(TimeOnly time) => time.Hour * 60 + time.Minute;

    /// <summary>
    /// Stops the run if the day ends before it starts, or a break or the cleaning falls outside it or on another.
    /// A shift through midnight isn't needed yet.
    /// </summary>
    public void Check()
    {
        if (DayEnds <= DayStarts)
            throw new ScenarioException("The working day ends before it starts.");

        var free = Minute(DayStarts);
        foreach (var slot in Breaks.Concat(Cleaning is { } cleaning ? [cleaning] : []).OrderBy(s => s.Starts))
        {
            if (slot.Minutes <= 0)
                throw new ScenarioException($"The break or cleaning at {slot.Starts:HH:mm} has no minutes.");
            if (Minute(slot.Starts) < free || Minute(slot.Starts) + slot.Minutes > Minute(DayEnds))
                throw new ScenarioException($"The break or cleaning at {slot.Starts:HH:mm} is outside the working day, or overlaps another.");
            free = Minute(slot.Starts) + slot.Minutes;
        }
    }

    /// <summary>The date and time of a tick. Worked out from the start date, never from the real clock.</summary>
    public DateTime At(long tick) => StartDate.ToDateTime(TimeOnly.MinValue).AddMinutes(tick);
}

/// <summary>A time of day and how long it lasts.</summary>
public sealed record TimeSlot(TimeOnly Starts, int Minutes);

/// <summary>What the scenario starts with besides the catalogue. For now: the people, and the machines and tools.</summary>
public sealed record World(IReadOnlyList<Person> People, IReadOnlyList<Equipment> Equipment)
{
    /// <summary>
    /// Stops the run if two people share an id, someone has a role that isn't there or hours outside the working
    /// day, or a step needs more of a machine than there is, so that it could never start.
    /// </summary>
    public void Check(Definitions definitions, Clock clock)
    {
        var twice = People.GroupBy(p => p.Id).FirstOrDefault(g => g.Count() > 1);
        if (twice is not null)
            throw new ScenarioException($"Two people with id {twice.Key}.");

        var roles = definitions.Roles.Select(r => r.Id).ToHashSet();
        foreach (var person in People)
            if (!roles.Contains(person.Role))
                throw new ScenarioException($"Person {person.Id}: no role {person.Role}.");
        foreach (var person in People)
        {
            var (starts, ends) = (person.Starts ?? clock.DayStarts, person.Ends ?? clock.DayEnds);
            if (starts < clock.DayStarts || ends > clock.DayEnds || ends <= starts)
                throw new ScenarioException($"Person {person.Id}: their hours aren't in the working day.");
        }

        var twoLines = Equipment.GroupBy(e => e.Product).FirstOrDefault(g => g.Count() > 1);
        if (twoLines is not null)
            throw new ScenarioException($"Two lines of equipment for {twoLines.Key}.");
        var products = definitions.Products.Select(p => p.Id).ToHashSet();
        foreach (var equipment in Equipment)
            if (!products.Contains(equipment.Product))
                throw new ScenarioException($"Equipment: no product {equipment.Product}.");
        foreach (var function in definitions.Functions)
            foreach (var step in function.Steps)
                foreach (var need in step.Equipment.GroupBy(e => e.Product))
                {
                    var has = Equipment.FirstOrDefault(e => e.Product == need.Key)?.Count ?? 0;
                    if (need.Sum(e => e.Count) > has)
                        throw new ScenarioException(
                            $"{function.Id}, step {step.Id}: needs {need.Sum(e => e.Count)} of {need.Key}, and there are {has}.");
                }
    }
}

/// <summary>How many of a machine or tool there are. They are all alike for now, so they are counted, not named.</summary>
public sealed record Equipment(string Product, int Count);

/// <summary>Someone who works (plans: data model, Person). The name is plain text, not translated.</summary>
/// <param name="Id">The lowest free id is chosen first when several people could take a step.</param>
/// <param name="Role">Their work. For now one each, at standard pace.</param>
/// <param name="DayOff">Their weekday off (gap 44). None: they have chosen to work all five days.</param>
/// <param name="Starts">When their shift starts, if it isn't when the day does: a part-timer's afternoon.</param>
/// <param name="Ends">When it ends, if it isn't when the day does: a part-timer's morning.</param>
public sealed record Person(
    int Id, string Name, string Role, DayOfWeek? DayOff = null, TimeOnly? Starts = null, TimeOnly? Ends = null);
