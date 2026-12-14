namespace Simulator.Engine;

/// <summary>
/// The GIC's one-off conversion of money to hours, used on day one and never again
/// (Fundamental Principles, 17 c). If an hour of work is 0.80 in money, 1 in money is 1.25 hours.
/// </summary>
public sealed record KeyNumber(decimal MoneyPerHour)
{
    public decimal HoursPerMoney => 1 / MoneyPerHour;

    public Hours Convert(decimal money) => Hours.From(money / MoneyPerHour);
}
