using AstralBreach.Domain.Battle.Economy;
using AstralBreach.Domain.Battle.Polarity;
using AstralBreach.Domain.Battle.Spawning;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Pulses;

/// <summary>
/// Starts a pulse of the clash, in this order: the per-pulse allowances renew, the polarity turns after the first
/// pulse, the Forge synergy grants Stars, the waves due arrive, and the pulse's openings apply to everyone then on the
/// board.
/// </summary>
internal sealed class PulseStart(
    IReadOnlyList<IPulseAllowance> allowances,
    PolarityTide tide,
    CommandEconomy economy,
    BattleSynergies synergies,
    EnemyWaves waves,
    PulseOpening opening,
    BattleTimeline timeline)
{
    /// <summary>Starts the timeline's current pulse in the name of <paramref name="commanderId"/> and returns the newly arrived enemies.</summary>
    public IReadOnlyList<Unit> Start(UnitId commanderId)
    {
        RenewAllowances();
        if (timeline.PulseNumber > ReinforcementWaves.OpeningPulse)
        {
            tide.Shift(bonusConduit: 0, commanderId);
        }

        GrantForgeStars();
        IReadOnlyList<Unit> arrived = waves.SpawnDue(timeline.PulseNumber);
        opening.Apply(commanderId);
        return arrived;
    }

    /// <summary>
    /// Starts a real-time battle's first pulse, which needs no polarity turn, wave or opening: its allowances start
    /// fresh and the Forge synergy grants its Stars.
    /// </summary>
    public void StartRealtime()
    {
        RenewAllowances();
        GrantForgeStars();
    }

    private void RenewAllowances()
    {
        foreach (IPulseAllowance allowance in allowances)
        {
            allowance.BeginPulse();
        }
    }

    /// <summary>The player's Forge synergy grants Stars as a pulse starts: none below its first tier.</summary>
    private void GrantForgeStars() => economy.AddEmbers(synergies.For(Faction.Player).ForgePulseEmbers);
}
