namespace Simulator.Engine;

/// <summary>A unit's books for a year in working hours: f + c + l = product (Fundamental Principles, 7 d).</summary>
/// <param name="F">Fixed means of production: the wear on machines and buildings.</param>
/// <param name="C">Circulating means of production: raw materials, energy, freight.</param>
/// <param name="L">Living labour: the hours worked.</param>
/// <param name="Output">How many were made.</param>
public sealed record UnitBooks(Hours F, Hours C, Hours L, long Output)
{
    public Hours Product => F + C + L;

    /// <summary>The production time of one item, in hours.</summary>
    public decimal HoursPerItem => Product.InHours / Output;

    /// <summary>Day one: the means of production are converted by the key number. The hours worked are hours already.</summary>
    public static UnitBooks Open(MoneyBooks money, KeyNumber key) => new(
        key.Convert(money.FixedMeans),
        key.Convert(money.CirculatingMeans),
        Hours.From(money.HoursWorked),
        money.Output);
}
