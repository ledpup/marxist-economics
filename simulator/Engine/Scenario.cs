using System.Text.Json;
using System.Text.Json.Serialization;

namespace Simulator.Engine;

/// <summary>
/// What a scenario file holds. For now: one unit's yearly books in money, the recipes of its functions,
/// when the clock starts and the working day, and the people who work.
/// </summary>
public sealed record Scenario(decimal MoneyPerHour, MoneyBooks Unit, Definitions Definitions, Clock Clock, World World)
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
        scenario.World.Check(scenario.Definitions);
        scenario.Clock.Check();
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
