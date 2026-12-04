using System.Globalization;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Writes rule figures as the whole numbers the text shows, so a text built from a rule's figures says exactly what the
/// rule does: a figure that is not whole at the precision shown is a fault in the rule, not text to round.
/// </summary>
public static class FigureText
{
    /// <summary>How far floating-point arithmetic may leave a figure from the one its text shows (1.15 - 1.0 is 14.999…%).</summary>
    private const double FigureTolerance = 1e-9;

    /// <summary>A multiplier as the whole percentage it adds: 1.25 is "25".</summary>
    /// <exception cref="ArgumentOutOfRangeException">The multiplier does not add a whole percentage.</exception>
    public static string PercentOver(double multiplier) => WholePercent(multiplier - 1.0, multiplier, nameof(multiplier));

    /// <summary>A multiplier as the whole percentage it takes off: 0.65 is "35".</summary>
    /// <exception cref="ArgumentOutOfRangeException">The multiplier does not take off a whole percentage.</exception>
    public static string PercentUnder(double multiplier) => WholePercent(1.0 - multiplier, multiplier, nameof(multiplier));

    /// <summary>A fraction as a whole percentage: 0.20 is "20".</summary>
    /// <exception cref="ArgumentOutOfRangeException">The fraction is not a whole percentage.</exception>
    public static string Percent(double fraction) => WholePercent(fraction, fraction, nameof(fraction));

    /// <summary>A whole amount.</summary>
    public static string Amount(int amount) => amount.ToString(CultureInfo.InvariantCulture);

    /// <summary>A figure that is not a percentage, to at most two decimal places: 0.15 is "0.15" and 1 is "1".</summary>
    public static string Figure(double figure) => figure.ToString("0.##", CultureInfo.InvariantCulture);

    /// <summary>A span of seconds to one decimal place: 1 is "1.0".</summary>
    /// <exception cref="ArgumentOutOfRangeException">The span is not a whole number of tenths of a second.</exception>
    public static string Seconds(double seconds)
    {
        double tenths = seconds * 10.0;
        if (Math.Abs(tenths - Math.Round(tenths)) > FigureTolerance)
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), seconds, $"{seconds} seconds is not a whole number of tenths, so its text cannot show it exactly.");
        }

        return seconds.ToString("0.0", CultureInfo.InvariantCulture);
    }

    /// <summary>The share of its threshold an execute needs against a boss, as the one share the text can word.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The share is not one half, so "halved" would misstate it.</exception>
    public static string Halved(double share) => Math.Abs(share - 0.5) <= FigureTolerance
        ? "halved"
        : throw new ArgumentOutOfRangeException(nameof(share), share, $"A share of {share} is not \"halved\", so the text cannot say it.");

    private static string WholePercent(double fraction, double value, string paramName)
    {
        double percent = fraction * 100.0;
        double whole = Math.Round(percent);
        if (Math.Abs(percent - whole) > FigureTolerance)
        {
            throw new ArgumentOutOfRangeException(paramName, value, string.Create(
                CultureInfo.InvariantCulture, $"{value} does not give a whole percentage ({percent}%), so its text cannot show it exactly."));
        }

        return ((int)whole).ToString(CultureInfo.InvariantCulture);
    }
}
