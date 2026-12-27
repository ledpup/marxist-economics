using System.Text.Json;
using System.Text.Json.Serialization;

namespace Simulator.Engine;

/// <summary>
/// What a scenario file holds. For now: one unit's yearly books in money, the recipes of its functions,
/// when the clock starts and the working day, the people who work, the machines and tools they work with,
/// how many batches to start each day, the year its books are kept for, and what comes in through the gate.
/// </summary>
/// <param name="Year">The year the books are kept for. The run starts before it, so the line is full when it opens.</param>
/// <param name="Gate">What the rest of the economy supplies, at its day-one prices (gap 4).</param>
public sealed record Scenario(
    decimal MoneyPerHour, MoneyBooks Unit, Definitions Definitions, Clock Clock, World World, ProductionOrder Production,
    DateRange? Year = null, IReadOnlyList<GatePrice>? Gate = null)
{
    public IReadOnlyList<GatePrice> Gate { get; init; } = Gate ?? [];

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
        if (scenario.Year is { } year)
        {
            year.Check("The year");
            if (year.From < scenario.Clock.StartDate)
                throw new ScenarioException("The year starts before the clock does.");
        }
        if (scenario.Gate.Count > 0 || scenario.World.Building is not null)
            MeansOfProduction.Open(scenario);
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

/// <summary>
/// A product the gate supplies, priced as the money books of the year before day one give it: how much was bought,
/// what it cost, and the freight on it. Converted once by the key number, then kept in hours (gap 52).
/// </summary>
/// <param name="Line">The line of the unit's books it goes in, as a translation key (upper leather, soles, the gate's other goods).</param>
public sealed record GatePrice(string Product, decimal Quantity, decimal Money, decimal Freight, string Line);
