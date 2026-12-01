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
    public int EnemyStartingShield(Unit enemy) => ForBattle.EnemyStartingShield.For(enemy.Stats.MaxHp);

    private UnitStats? PlayerStats(UnitStats stats)
    {
        double multiplier = ForBattle.PlayerOffenseMultiplier;
        return multiplier <= 1.0
            ? null
            : stats with
            {
                Offense = stats.Offense with
                {
                    Attack = ScaleOffense(stats.Offense.Attack, multiplier),
                    Flux = ScaleOffense(stats.Offense.Flux, multiplier)
                }
            };
    }

    /// <summary>A boss is scaled as one even in an encounter of a lower tier.</summary>
    private UnitStats? EnemyStats(UnitDefinition definition)
    {
        bool scaledAsEliteOrBoss = definition.Profile.UnitClass == UnitClass.Boss || encounterIsEliteOrBoss;
        EnemyStatScaling scaling = sector.ScalingFor(scaledAsEliteOrBoss).EnemyStats;
        if (!scaling.ChangesStats)
        {
            return null;
        }

        UnitStats stats = definition.BaseStats;
        UnitOffense offense = stats.Offense;
        return stats with
        {
            MaxHp = Math.Max(1, (int)Math.Round(stats.MaxHp * scaling.HpMultiplier)),
            Offense = offense with
            {
                Attack = ScaleOffense(offense.Attack, scaling.DamageMultiplier),
                Flux = ScaleOffense(offense.Flux, scaling.DamageMultiplier),
                Haste = ScaledHaste(offense.Haste, scaling)
            },
            Armor = stats.Armor + scaling.BonusArmor,
        };
    }

    /// <summary>An offense stat the unit has is scaled and kept at least 1; one it lacks stays as it is.</summary>
    private static int ScaleOffense(int value, double multiplier) =>
        value > 0 ? Math.Max(1, (int)Math.Round(value * multiplier)) : value;

    /// <summary>
    /// Adds the act's haste to the unit's, then shortens an elite's or boss's attack cooldown by its multiplier, to no
    /// fewer ticks than the floor, and never slows it. A unit that never attacks gains no haste, as it gains none from a
    /// stat change.
    /// </summary>
    private static double ScaledHaste(double haste, EnemyStatScaling scaling)
    {
        if (haste <= 0.0)
        {
            return haste;
        }

        double hasted = haste + scaling.BonusHaste;
        double cooldownMultiplier = scaling.EliteBossCooldownMultiplier;
        if (cooldownMultiplier is > 0.0 and < 1.0)
        {
            double baseTicks = BattleTimeline.TicksPerSecond / hasted;
            double targetTicks = Math.Max(MinScaledCooldownTicks, baseTicks * cooldownMultiplier);
            hasted = Math.Max(hasted, Math.Round(BattleTimeline.TicksPerSecond / targetTicks, 3));
        }

        return Math.Round(hasted, 3);
    }
}
