using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>The commander's hull readout: current over max, its color, and how full its bar is.</summary>
internal sealed record HullReading(string Text, BattleTone Tone, float Fill)
{
    private const double WarningShare = 0.4;

    /// <summary>
    /// The readout for <paramref name="commander"/>: green above 40% of max hull, the enemy's color at or below it.
    /// This readout keeps its own threshold; the shared hull color turns red at 35%.
    /// </summary>
    public static HullReading For(CommanderStatusSnapshot commander)
    {
        bool healthy = commander.CurrentHp > commander.MaxHp * WarningShare;
        float fill = commander.MaxHp > 0
            ? Math.Clamp(commander.CurrentHp / (float)commander.MaxHp, 0.0f, 1.0f)
            : 0.0f;
        return new HullReading(HullReadoutText.For(commander.CurrentHp, commander.MaxHp), healthy ? BattleTone.HpGreen : BattleTone.EnemyAccent, fill);
    }
}
