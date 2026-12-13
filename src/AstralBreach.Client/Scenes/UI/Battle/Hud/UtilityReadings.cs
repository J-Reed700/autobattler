using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>What the top bar's utility buttons read: the sound and the tactical freeze state.</summary>
internal static class UtilityReadings
{
    /// <summary>The sound button's readout: off in the enemy's color while <paramref name="muted"/>, or on.</summary>
    public static SoundReading Sound(bool muted) =>
        muted ? new SoundReading("SFX OFF", BattleTone.EnemyAccent) : new SoundReading("SFX ON", BattleTone.TextSecondary);

    /// <summary>
    /// The tactical-freeze readout for <paramref name="phase"/> and <paramref name="paused"/>: only active clashes can
    /// freeze, and single-tick stepping is shown only while frozen.
    /// </summary>
    public static PauseReading Pause(BattlePhase phase, bool paused) => phase switch
    {
        BattlePhase.ClashPulse when paused => new PauseReading(Disabled: false, StepVisible: true, "|>", BattleTone.ShieldCyan),
        BattlePhase.ClashPulse => new PauseReading(Disabled: false, StepVisible: false, "||", BattleTone.TextSecondary),
        BattlePhase.Command or BattlePhase.Ended => new PauseReading(Disabled: true, StepVisible: false, "||", BattleTone.TextDim),
        _ => throw new ArgumentOutOfRangeException(nameof(phase), phase, "Unhandled battle phase.")
    };
}
