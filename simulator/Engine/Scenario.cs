using System.Text.Json;

namespace Simulator.Engine;

/// <summary>What a scenario file holds. For now: one unit's yearly books, in money.</summary>
public sealed record Scenario(decimal MoneyPerHour, MoneyBooks Unit)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        // A missing or misspelt field stops the run, rather than being read as zero.
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,
    };

    public static Scenario Parse(string json) =>
        JsonSerializer.Deserialize<Scenario>(json, Options)
        ?? throw new JsonException("The scenario is empty.");
}

/// <summary>A unit's books for a year before day one. The means of production are in money; the work is already in hours.</summary>
public sealed record MoneyBooks(
    string NameKey,
    decimal FixedMeans,
    decimal CirculatingMeans,
    decimal HoursWorked,
    long Output);
