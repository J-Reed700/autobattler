using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Plays the battle on for a fixed stretch after an execution: into a clash pulse if it is still in the
/// command phase, then a second of ticks. What an execution left behind that no event shows, such as a
/// listener it registered or a flag it set, shows in what the battle does next.
/// </summary>
internal static class BattleDrive
{
    // One second of battle, so work the battle does once a second, such as a status's damage over time, runs.
    public const int Ticks = BattleAggregate.TicksPerSecond;

    public static void Run(BattleAggregate battle, ICombatTickService ticks)
    {
        HarnessFaultException.ThrowIfNull(battle);
        HarnessFaultException.ThrowIfNull(ticks);
        if (battle.Phase == BattlePhase.Command)
        {
            battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        }

        for (int tick = 0; tick < Ticks; tick++)
        {
            ticks.StepTick(battle);
        }
    }
}
