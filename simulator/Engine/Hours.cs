namespace Simulator.Engine;

/// <summary>An amount of working time, held as whole seconds so the books always balance exactly.</summary>
public readonly record struct Hours(long Seconds)
{
    private const int SecondsPerHour = 3600;

    /// <summary>Rounds to the nearest second.</summary>
    public static Hours From(decimal hours) =>
        new((long)decimal.Round(hours * SecondsPerHour, MidpointRounding.AwayFromZero));

    /// <summary>The same time in hours, for showing on screen. The books never use this.</summary>
    public decimal InHours => (decimal)Seconds / SecondsPerHour;

    public static Hours operator +(Hours a, Hours b) => new(a.Seconds + b.Seconds);
}
