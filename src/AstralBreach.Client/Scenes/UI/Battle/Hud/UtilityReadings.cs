namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>What the top bar's utility buttons read: the sound.</summary>
internal static class UtilityReadings
{
    /// <summary>The sound button's readout: off in the enemy's color while <paramref name="muted"/>, or on.</summary>
    public static SoundReading Sound(bool muted) =>
        muted ? new SoundReading("SFX OFF", BattleTone.EnemyAccent) : new SoundReading("SFX ON", BattleTone.TextSecondary);
}
