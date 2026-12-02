using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>
/// How the sector a battle is fought in changes the units that enter it: the player's offense under a sector that
/// favours it, and the enemy's health, offense, armour and speed as the run goes deeper.
/// </summary>
internal sealed class SectorSpawnScaling(BattleSector sector, bool encounterIsEliteOrBoss)
{
    /// <summary>Below this a scaling factor is taken to be exactly 1.</summary>
    private const double Tolerance = 0.0001;

    /// <summary>A sped-up attack still takes at least this many ticks.</summary>
    private const double MinScaledCooldownTicks = 6.0;

    /// <summary>The sector's scaling for the battle as a whole, which the encounter's tier decides.</summary>
    public SectorCombatScaling ForBattle { get; } = sector.ScalingFor(encounterIsEliteOrBoss);

    /// <summary>The stats a unit of <paramref name="definition"/> enters with when the sector changes them; null when it does not.</summary>
    public UnitStats? StatsFor(UnitDefinition definition, Faction faction) => faction switch
    {
        Faction.Player => PlayerStats(definition.BaseStats),
        Faction.Enemy => EnemyStats(definition),
        _ => throw new ArgumentOutOfRangeException(nameof(faction), faction, "A unit fights for the player or the enemy."),
    };

    /// <summary>The shield an enemy enters with: the sector's flat shield and its share of the enemy's Max HP.</summary>
    public int EnemyStartingShield(Unit enemy) =>
        ForBattle.EnemyStartingShieldFlat + (int)Math.Round(enemy.Stats.MaxHp * ForBattle.EnemyStartingShieldPercent);

    private UnitStats? PlayerStats(UnitStats stats)
    {
        double multiplier = ForBattle.PlayerOffenseMultiplier;
        return multiplier <= 1.0
            ? null
            : stats with { Attack = ScaleOffense(stats.Attack, multiplier), Flux = ScaleOffense(stats.Flux, multiplier) };
    }

    /// <summary>A boss is scaled as one even in an encounter of a lower tier.</summary>
    private UnitStats? EnemyStats(UnitDefinition definition)
    {
        SectorCombatScaling scaling = sector.ScalingFor(definition.UnitClass == UnitClass.Boss || encounterIsEliteOrBoss);
        if (!Changes(scaling))
        {
            return null;
        }

        UnitStats stats = definition.BaseStats;
        return stats with
        {
            MaxHp = Math.Max(1, (int)Math.Round(stats.MaxHp * scaling.EnemyHpMultiplier)),
            Attack = ScaleOffense(stats.Attack, scaling.EnemyDamageMultiplier),
            Flux = ScaleOffense(stats.Flux, scaling.EnemyDamageMultiplier),
            Armor = stats.Armor + scaling.EnemyBonusArmor,
            Haste = Math.Round(ScaledHaste(stats.Haste + scaling.EnemyBonusHaste, scaling.EliteBossCooldownMultiplier), 3),
        };
    }

    private static bool Changes(SectorCombatScaling scaling) =>
        Math.Abs(scaling.EnemyHpMultiplier - 1.0) > Tolerance ||
        Math.Abs(scaling.EnemyDamageMultiplier - 1.0) > Tolerance ||
        scaling.EnemyBonusArmor > 0 ||
        scaling.EnemyBonusHaste > 0.0 ||
        scaling.EliteBossCooldownMultiplier < 1.0;

    /// <summary>An offense stat the unit has is scaled and kept at least 1; one it lacks stays as it is.</summary>
    private static int ScaleOffense(int value, double multiplier) =>
        value > 0 ? Math.Max(1, (int)Math.Round(value * multiplier)) : value;

    /// <summary>
    /// Shortens an elite's or boss's attack cooldown by <paramref name="cooldownMultiplier"/>, to no fewer ticks than
    /// the floor, and never slows it.
    /// </summary>
    private static double ScaledHaste(double haste, double cooldownMultiplier)
    {
        if (cooldownMultiplier is > 0.0 and < 1.0 && haste > 0.0)
        {
            double baseTicks = BattleTimeline.TicksPerSecond / haste;
            double targetTicks = Math.Max(MinScaledCooldownTicks, baseTicks * cooldownMultiplier);
            return Math.Max(haste, Math.Round(BattleTimeline.TicksPerSecond / targetTicks, 3));
        }

        return haste;
    }
}
