using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>What the top bar's utility buttons read: the battle mode, the deck or the gear in the stash, and the sound.</summary>
internal static class UtilityReadings
{
    /// <summary>The mode button's label for <paramref name="mode"/>.</summary>
    public static string ModeLabel(BattleModeKind mode) => mode == BattleModeKind.TacticalClash ? "MODE: TACTICAL" : "MODE: BLITZ";

    /// <summary>The deck button's label: the gear in the stash, if any, or else the cards in the deck.</summary>
    public static string DeckLabel(int deckCount, int stashCount) =>
        stashCount > 0 ? $"DECK ({stashCount} GEAR)" : $"DECK ({deckCount})";

    /// <summary>The sound button's readout: off in the enemy's color while <paramref name="muted"/>, or on.</summary>
    public static SoundReading Sound(bool muted) =>
        muted ? new SoundReading("SFX OFF", BattleTone.EnemyAccent) : new SoundReading("SFX ON", BattleTone.TextSecondary);
}
