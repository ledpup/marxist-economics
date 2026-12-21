using System.Text.Json;
using System.Text.Json.Serialization;

namespace Simulator.Engine;

/// <summary>
/// What a scenario file holds. For now: one unit's yearly books in money, the recipes of its functions,
/// when the clock starts and the working day, the people who work, the machines and tools they work with,
/// and how many batches to start each day.
/// </summary>
public sealed record Scenario(
    decimal MoneyPerHour, MoneyBooks Unit, Definitions Definitions, Clock Clock, World World, ProductionOrder Production)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        // A missing or misspelt field stops the run, rather than being read as zero.
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        // Kinds and units are written as words ("hand", "byProduct", "m2", "kWh"), never as numbers.
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) },
    };

    public static Scenario Parse(string json)
    {
        var scenario = JsonSerializer.Deserialize<Scenario>(json, Options)
            ?? throw new JsonException("The scenario is empty.");
        scenario.Definitions.Check();
        scenario.Clock.Check();
        scenario.World.Check(scenario.Definitions, scenario.Clock);
        scenario.Production.Check(scenario.Definitions);
        return scenario;
    }
}

/// <summary>A unit's books for a year before day one. The means of production are in money; the work is already in hours.</summary>
public sealed record MoneyBooks(
    string NameKey,
    decimal FixedMeans,
    decimal CirculatingMeans,
    decimal HoursWorked,
    long Output);

/// <summary>
/// How many batches of a function the unit is to start each working day (plans: data model, ProductionOrder).
/// Given by the scenario for now; a plan policy issues these later. The batches start when the shift does.
/// </summary>
public sealed record ProductionOrder(string Function, int BatchesPerDay)
{
    public void Check(Definitions definitions)
    {
        if (definitions.Functions.All(f => f.Id != Function))
            throw new ScenarioException($"Production order: no function {Function}.");
        if (BatchesPerDay < 0)
            throw new ScenarioException("Production order: fewer than no batches a day.");
    }
}
