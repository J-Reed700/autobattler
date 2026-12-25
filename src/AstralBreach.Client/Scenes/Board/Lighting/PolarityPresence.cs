using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.Board.Lighting;

/// <summary>Whether a battle's polarity is in play, so the board's lights take its warmth or chill.</summary>
internal static class PolarityPresence
{
    /// <summary>Whether polarity is active in <paramref name="snapshot"/>, as reported by the battle flow snapshot.</summary>
    public static bool IsActive(BattleSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.Flow.IsPolarityActive;
    }
}
