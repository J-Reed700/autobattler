namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Flags a commander whose results sit far from the median of its peers.</summary>
internal static class ParityFlag
{
    /// <summary>The win-rate gap, in percentage points, beyond which a commander is out of line.</summary>
    private const double WinGapLimit = 8.0;

    /// <summary>The gap in remaining HP, in percentage points, beyond which a commander is out of line.</summary>
    private const double HpGapLimit = 15.0;

    /// <summary>The verdict for a commander whose win rate and remaining HP differ from the peer medians by the given gaps.</summary>
    public static string Evaluate(double winGap, double hpGap)
    {
        if (winGap > WinGapLimit || hpGap > HpGapLimit)
        {
            return "[OP COMMANDER]";
        }

        if (winGap < -WinGapLimit || hpGap < -HpGapLimit)
        {
            return "[WEAK COMMANDER]";
        }

        return "PARITY OK";
    }
}
