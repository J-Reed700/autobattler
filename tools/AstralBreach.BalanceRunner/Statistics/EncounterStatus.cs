using System.Globalization;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Judges whether an encounter's win rate leaves it a fair fight.</summary>
internal static class EncounterStatus
{
    private const double TooEasyAbovePercent = 95.0;
    private const double TooHardBelowPercent = 20.0;

    /// <summary>The label for an encounter that <paramref name="winRatePercent"/> of the trials won.</summary>
    public static string Classify(double winRatePercent)
    {
        if (winRatePercent > TooEasyAbovePercent)
        {
            return string.Create(CultureInfo.InvariantCulture, $"TOO EASY (>{TooEasyAbovePercent:0.#}%)");
        }

        return winRatePercent < TooHardBelowPercent
            ? string.Create(CultureInfo.InvariantCulture, $"TOO HARD (<{TooHardBelowPercent:0.#}%)")
            : "BALANCED";
    }
}
