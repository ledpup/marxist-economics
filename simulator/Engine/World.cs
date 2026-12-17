namespace Simulator.Engine;

/// <summary>When the run starts. A tick is one minute, counted from midnight at the start of the first day.</summary>
/// <param name="StartDate">The first day.</param>
/// <param name="DayStarts">When work starts each day.</param>
public sealed record Clock(DateOnly StartDate, TimeOnly DayStarts)
{
    /// <summary>The tick at which the first day's work starts.</summary>
    public long FirstTick => DayStarts.Hour * 60 + DayStarts.Minute;

    /// <summary>The date and time of a tick. Worked out from the start date, never from the real clock.</summary>
    public DateTime At(long tick) => StartDate.ToDateTime(TimeOnly.MinValue).AddMinutes(tick);
}

/// <summary>What the scenario starts with besides the catalogue. For now: the people.</summary>
public sealed record World(IReadOnlyList<Person> People)
{
    /// <summary>Stops the run if two people share an id or someone has a role that isn't there.</summary>
    public void Check(Definitions definitions)
    {
        var twice = People.GroupBy(p => p.Id).FirstOrDefault(g => g.Count() > 1);
        if (twice is not null)
            throw new ScenarioException($"Two people with id {twice.Key}.");

        var roles = definitions.Roles.Select(r => r.Id).ToHashSet();
        foreach (var person in People)
            if (!roles.Contains(person.Role))
                throw new ScenarioException($"Person {person.Id}: no role {person.Role}.");
    }
}

/// <summary>Someone who works (plans: data model, Person). The name is plain text, not translated.</summary>
/// <param name="Id">The lowest free id is chosen first when several people could take a step.</param>
/// <param name="Role">Their work. For now one each, at standard pace.</param>
public sealed record Person(int Id, string Name, string Role);
