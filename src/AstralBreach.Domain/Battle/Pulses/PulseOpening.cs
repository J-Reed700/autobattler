using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Pulses;

/// <summary>
/// What happens to the units on the board as a pulse opens: the Spire's escalation of the enemy, each side's
/// synergies, and the sector's modifiers.
/// </summary>
internal sealed class PulseOpening(
    bool isBossEncounter,
    SectorCombatScaling sectorScaling,
    BattleRoster roster,
    BattleSynergies synergies,
    FoeReaches reaches,
    UnitEffects effects,
    BattleTimeline timeline)
{
    /// <summary>The Spire escalates the enemy from this pulse on; a boss fight holds out a pulse longer.</summary>
    private const int EscalationStartPulse = 4;

    private const int BossEscalationStartPulse = 5;

    private const double EscalationPerPulse = 0.15;

    /// <summary>
    /// Applies the pulse's openings: the player's synergies in the name of <paramref name="commanderId"/>, the
    /// enemy's in its leader's.
    /// </summary>
    public void Apply(UnitId commanderId)
    {
        EscalateEnemies();
        ApplySynergies(Faction.Player, commanderId);
        ApplySynergies(Faction.Enemy, roster.EnemyLeader()?.Id);
        ApplySectorModifiers();
    }

    // The first move and attack of each unit wait by its id, so the units do not all lurch a hex on the pulse's first
    // tick. A move waits MoveStaggerBaseTicks plus up to MoveStaggerSteps - 1 strides of MoveStaggerIdStride ticks (modulo
    // the step count); an attack waits AttackStaggerBaseTicks plus up to AttackStaggerSteps - 1 ticks.
    private const int MoveStaggerBaseTicks = 6;
    private const int MoveStaggerIdStride = 3;
    private const int MoveStaggerSteps = 8;
    private const int AttackStaggerBaseTicks = 4;
    private const int AttackStaggerSteps = 4;

    /// <summary>Staggers the first move and attack of each ready unit by its id.</summary>
    public void StaggerCooldowns()
    {
        foreach (Unit unit in roster.GetAlive(faction: null))
        {
            StaggerUnit(unit);
        }
    }

    /// <summary>Staggers a unit's opening move and attack waits deterministically by its id.</summary>
    public static void StaggerUnit(Unit unit)
    {
        int id = unit.Id.Value;
        unit.StaggerOpeningCooldowns(
            moveTicks: MoveStaggerBaseTicks + ((id * MoveStaggerIdStride) % MoveStaggerSteps),
            attackTicks: AttackStaggerBaseTicks + (id % AttackStaggerSteps));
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

    /// <summary>
    /// A side's synergies shield its units, its Forge units the more, and hold the foes its Chrono synergy reaches in
    /// stasis.
    /// </summary>
    private void ApplySynergies(Faction side, UnitId? sourceId)
    {
        TraitSynergies bonuses = synergies.For(side);
        foreach (Unit ally in roster.GetAlive(side))
        {
            int forgeShield = ally.Definition.Profile.HasTrait(UnitTrait.Forge) ? bonuses.ForgePulseShield : 0;
            effects.GrantAmbientShield(sourceId, ally.Id, bonuses.PulseTeamShield + forgeShield);
        }

        if (bonuses.PulseFoeStasis <= 0)
        {
            return;
        }

        foreach (Unit foe in reaches.Of(side, bonuses.PulseStasisReach))
        {
            effects.ApplyStatus(sourceId, foe.Id, StatusType.Stasis, bonuses.PulseFoeStasis);
        }
    }

    /// <summary>The sector grants every unit with mana a little each pulse, and holds the frontline in stasis on the first.</summary>
    private void ApplySectorModifiers()
    {
        if (sectorScaling.PulseStartManaBonus > 0)
        {
            foreach (Unit unit in roster.GetAlive(faction: null).Where(unit => unit.Stats.Mana.Max > 0))
            {
                effects.GrantMana(unit.Id, unit.Id, sectorScaling.PulseStartManaBonus);
            }
        }

        if (timeline.PulseNumber == ReinforcementWaves.OpeningPulse && sectorScaling.OpeningFrontlineStasis > 0)
        {
            foreach (Unit unit in roster.GetAlive(faction: null).Where(unit => !unit.IsCommander && roster.IsOnFrontline(unit)))
            {
                effects.ApplyStatus(unit.Id, unit.Id, StatusType.Stasis, sectorScaling.OpeningFrontlineStasis);
            }
        }
    }
}
