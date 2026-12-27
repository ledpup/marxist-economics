namespace Simulator.Engine;

/// <summary>
/// Day one for the means of production (plans: the key number). What the gate supplies, the machines and tools, and
/// the building, each converted once from its money in the scenario to hours by the key number, and kept in hours
/// from then on. Rates are kept as fractions, hours over quantity, and an entry's hours are what the running total
/// of its quantity has reached less what it had reached before, rounded to the second, so totals balance exactly
/// (plans: accounting, numbers).
/// </summary>
public sealed class MeansOfProduction
{
    private readonly Dictionary<string, GateRate> gate;
    private readonly Dictionary<string, AssetRate> assets;

    private MeansOfProduction(KeyNumber key, Dictionary<string, GateRate> gate, Dictionary<string, AssetRate> assets,
        Building? building, int openDaysAYear)
    {
        Key = key;
        this.gate = gate;
        this.assets = assets;
        Building = building;
        OpenDaysAYear = openDaysAYear;
    }

    public KeyNumber Key { get; }

    /// <summary>The gate's products, as the scenario lists them, in hours.</summary>
    public IEnumerable<GateRate> Gate => gate.Values;

    /// <summary>The machines and tools, in hours.</summary>
    public IEnumerable<AssetRate> Equipment => assets.Values;

    public Building? Building { get; }

    /// <summary>Hours of the building, as converted on day one.</summary>
    public decimal BuildingHours => Building is null ? 0 : Building.Money * Key.HoursPerMoney;

    /// <summary>The days the units are open in the scenario's year: what the building's wear a day is spread over.</summary>
    public int OpenDaysAYear { get; }

    public GateRate? PriceOf(string product) => gate.GetValueOrDefault(product);

    public AssetRate? AssetOf(string product) => assets.GetValueOrDefault(product);

    /// <summary>The building's wear over a number of open days, from its first.</summary>
    public Hours BuildingWear(decimal days) =>
        Building is null ? new Hours(0) : Hours.From(days * BuildingHours / (Building.Life.Quantity * OpenDaysAYear));

    /// <summary>Converts the scenario's means of production, and stops the run if any is missing or can't be used.</summary>
    public static MeansOfProduction Open(Scenario scenario)
    {
        if (scenario.MoneyPerHour <= 0)
            throw new ScenarioException("The key number needs money per hour of more than 0.");
        var key = new KeyNumber(scenario.MoneyPerHour);
        var products = scenario.Definitions.Products.Select(p => p.Id).ToHashSet();

        var gate = new Dictionary<string, GateRate>();
        foreach (var price in scenario.Gate)
        {
            var at = $"Gate, {price.Product}";
            if (!products.Contains(price.Product))
                throw new ScenarioException($"{at}: no such product.");
            if (price.Quantity <= 0 || price.Money < 0 || price.Freight < 0)
                throw new ScenarioException($"{at}: needs a quantity of more than 0, and no money below 0.");
            if (!gate.TryAdd(price.Product, new GateRate(price.Product, price.Line, price.Quantity,
                    price.Money * key.HoursPerMoney, price.Freight * key.HoursPerMoney)))
                throw new ScenarioException($"{at}: priced twice.");
        }

        var needed = Definitions.InputsFromOutside(scenario.Definitions.Functions).Select(i => i.Product)
            .Concat(scenario.World.Building?.DailyUse.Select(u => u.Product) ?? []);
        foreach (var product in needed)
            if (!gate.ContainsKey(product))
                throw new ScenarioException($"{product} comes from outside, and the gate has no price for it.");

        var assets = new Dictionary<string, AssetRate>();
        foreach (var equipment in scenario.World.Equipment)
        {
            var at = $"Equipment, {equipment.Product}";
            if (equipment.Money is not { } money || equipment.Life is not { } life)
                throw new ScenarioException($"{at}: needs its money and its life, for its wear.");
            if (money < 0 || life.Quantity <= 0 || life.Measure == LifeMeasure.Years)
                throw new ScenarioException($"{at}: needs no money below 0, and a life of more than 0 in hours used or units made.");
            assets[equipment.Product] = new AssetRate(equipment.Product, money * key.HoursPerMoney, life);
        }

        var building = scenario.World.Building;
        var openDays = 0;
        if (building is not null)
        {
            if (building.Money < 0 || building.Life.Quantity <= 0 || building.Life.Measure != LifeMeasure.Years)
                throw new ScenarioException($"{building.Id}: needs no money below 0, and a life of more than 0 years.");
            if (scenario.Year is not { } year)
                throw new ScenarioException($"{building.Id}: its wear a day needs the year, to count the days it is open.");
            openDays = scenario.Clock.OpenDays(year);
            if (openDays == 0)
                throw new ScenarioException("The units aren't open on any day of the year.");
        }

        return new MeansOfProduction(key, gate, assets, building, openDays);
    }
}

/// <summary>A product from the gate in hours: its goods and the freight on them, for a quantity.</summary>
public sealed record GateRate(string Product, string Line, decimal Quantity, decimal GoodsHours, decimal FreightHours)
{
    /// <summary>The goods' hours in a running total of the quantity taken.</summary>
    public Hours Goods(decimal taken) => Hours.From(taken * GoodsHours / Quantity);

    public Hours Freight(decimal taken) => Hours.From(taken * FreightHours / Quantity);
}

/// <summary>A machine or tool in hours, and its life: its wear is its hours ÷ its life, for each unit of use.</summary>
public sealed record AssetRate(string Product, decimal Hours, Life Life)
{
    /// <summary>The wear in a running total of use, in the life's measure: hours used, or units made.</summary>
    public Hours Wear(decimal use) => Engine.Hours.From(use * Hours / Life.Quantity);
}
