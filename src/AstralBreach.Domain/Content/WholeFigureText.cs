using System.Globalization;

namespace AstralBreach.Domain.Content;

/// <summary>
/// Writes rule values as the whole figures their display text shows, so the text is built from the values the rules
/// use. Display text in the Domain breaks ARCHITECTURE §1; this and the texts built with it are a known pre-existing
/// violation, to move to the Client.
/// </summary>
internal static class WholeFigureText
{
    /// <summary>How far floating-point arithmetic may leave a percentage from its whole number (1.15 - 1.0 is 14.999…).</summary>
    private const double PercentTolerance = 1e-9;

    /// <summary>A multiplier as the whole percentage it adds: 1.25 is "25".</summary>
    /// <exception cref="ArgumentOutOfRangeException">The multiplier does not add a whole percentage.</exception>
    public static string PercentOver(double multiplier) => WholePercent(multiplier - 1.0, multiplier, nameof(multiplier));

    /// <summary>A multiplier as the whole percentage it takes off: 0.85 is "15".</summary>
    /// <exception cref="ArgumentOutOfRangeException">The multiplier does not take off a whole percentage.</exception>
    public static string PercentUnder(double multiplier) => WholePercent(1.0 - multiplier, multiplier, nameof(multiplier));

    /// <summary>A fraction as a whole percentage: 0.20 is "20".</summary>
    /// <exception cref="ArgumentOutOfRangeException">The fraction is not a whole percentage.</exception>
    public static string Percent(double fraction) => WholePercent(fraction, fraction, nameof(fraction));

    /// <summary>A whole amount.</summary>
    public static string Amount(int amount) => amount.ToString(CultureInfo.InvariantCulture);

    private static string WholePercent(double fraction, double value, string paramName)
    {
        double percent = fraction * 100.0;
        double whole = Math.Round(percent);
        if (Math.Abs(percent - whole) > PercentTolerance)
        {
            throw new ArgumentOutOfRangeException(paramName, value, string.Create(
                CultureInfo.InvariantCulture, $"{value} does not give a whole percentage ({percent}%), so its text cannot show it exactly."));
        }

        return ((int)whole).ToString(CultureInfo.InvariantCulture);
    }
}
