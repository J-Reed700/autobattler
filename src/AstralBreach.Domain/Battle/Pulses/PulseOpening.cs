using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Pulses;

/// <summary>
/// What happens to the units on the board as a pulse opens: the Spire's escalation of the enemy, the player's
/// synergies, and the sector's modifiers.
/// </summary>
internal sealed class PulseOpening(
    bool isBossEncounter,
    SectorCombatScaling sectorScaling,
    BattleRoster roster,
    PlayerSynergies synergies,
    UnitEffects effects,
    BattleTimeline timeline)
{
    /// <summary>The Spire escalates the enemy from this pulse on; a boss fight holds out a pulse longer.</summary>
    private const int EscalationStartPulse = 4;

    private const int BossEscalationStartPulse = 5;

    private const double EscalationPerPulse = 0.15;

    /// <summary>The sector's opening stasis holds the units in the middle columns, where the lines first meet.</summary>
    private const int FrontlineFirstColumn = 2;

    private const int FrontlineLastColumn = 4;

    /// <summary>Applies the pulse's openings in the name of <paramref name="commanderId"/>.</summary>
    public void Apply(UnitId commanderId)
    {
        EscalateEnemies();
        ApplySynergies(commanderId);
        ApplySectorModifiers();
    }

    /// <summary>
    /// Staggers the first move and attack of each ready unit by its id, so the units do not all lurch a hex on the
    /// pulse's first tick: 0.30s to 0.65s to move, 0.20s to 0.35s to attack.
    /// </summary>
    public void StaggerCooldowns()
    {
        foreach (Unit unit in roster.GetAlive(faction: null))
        {
            if (unit.MoveCooldownTicks <= 0)
            {
                unit.MoveCooldownTicks = 6 + ((unit.Id.Value * 3) % 8);
            }

            if (unit.AttackCooldownTicks <= 0.0)
            {
                unit.AttackCooldownTicks = 4 + (unit.Id.Value % 4);
            }
        }
    }

    private void EscalateEnemies()
    {
        int startPulse = isBossEncounter ? BossEscalationStartPulse : EscalationStartPulse;
        if (timeline.PulseNumber < startPulse)
        {
            return;
        }

        int stacks = timeline.PulseNumber - startPulse + 1;
        double multiplier = 1.0 + (stacks * EscalationPerPulse);
        foreach (Unit enemy in roster.GetAlive(Faction.Enemy))
        {
            enemy.SetEscalationMultiplier(multiplier);
        }
    }

    /// <summary>The player's synergies shield the player's units and hold the enemy's in stasis.</summary>
    private void ApplySynergies(UnitId commanderId)
    {
        int teamShield = TraitSynergyService.GetPulseStartTeamShield(synergies.Active);
        foreach (Unit ally in roster.GetAlive(Faction.Player))
        {
            effects.GrantShield(commanderId, ally.Id, teamShield);
        }

        int enemyStasis = TraitSynergyService.GetChronoPulseStartEnemyStasis(synergies.Active);
        foreach (Unit enemy in roster.GetAlive(Faction.Enemy))
        {
            effects.ApplyStatus(commanderId, enemy.Id, StatusType.Stasis, enemyStasis);
        }
    }

    /// <summary>The sector grants every unit with mana a little each pulse, and holds the frontline in stasis on the first.</summary>
    private void ApplySectorModifiers()
    {
        if (sectorScaling.PulseStartManaBonus > 0)
        {
            foreach (Unit unit in roster.GetAlive(faction: null).Where(unit => unit.Stats.MaxMana > 0))
            {
                effects.GrantMana(unit.Id, unit.Id, sectorScaling.PulseStartManaBonus);
            }
        }

        if (timeline.PulseNumber == 1 && sectorScaling.OpeningFrontlineStasis > 0)
        {
            foreach (Unit unit in roster.GetAlive(faction: null).Where(unit => !unit.IsCommander && IsOnFrontline(unit)))
            {
                effects.ApplyStatus(unit.Id, unit.Id, StatusType.Stasis, sectorScaling.OpeningFrontlineStasis);
            }
        }
    }

    private bool IsOnFrontline(Unit unit) =>
        roster.PositionOf(unit.Id) is HexCoord hex && hex.ToOffset().Col is >= FrontlineFirstColumn and <= FrontlineLastColumn;
}
