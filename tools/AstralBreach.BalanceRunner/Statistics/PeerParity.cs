using System.Collections.Immutable;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>Judges each of a set of peers against the median of the set.</summary>
internal static class PeerParity
{
    /// <summary>The <see cref="ParityFlag"/> verdict on each peer, in the order of <paramref name="peers"/>; no peers throws.</summary>
    public static ImmutableArray<string> Statuses(IReadOnlyList<PeerResult> peers)
    {
        ArgumentNullException.ThrowIfNull(peers);
        double medianWin = Median.Of(peers.Select(p => p.WinPercent));
        double medianHp = Median.Of(peers.Select(p => p.HpPercent));

        return [.. peers.Select(p => ParityFlag.Evaluate(p.WinPercent - medianWin, p.HpPercent - medianHp))];
    }
}
