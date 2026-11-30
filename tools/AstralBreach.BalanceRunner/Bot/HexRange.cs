namespace AstralBreach.BalanceRunner.Bot;

/// <summary>The hex distances the bot's rules measure reach by.</summary>
internal static class HexRange
{
    /// <summary>Within one step: a neighbouring hex, or the hex itself.</summary>
    public const int Adjacent = 1;

    /// <summary>Within two steps.</summary>
    public const int Nearby = 2;
}
