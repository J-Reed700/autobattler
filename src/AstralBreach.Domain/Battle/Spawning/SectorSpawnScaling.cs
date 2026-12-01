using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>
/// The stats a unit enters a battle with, and how the sector the battle is fought in changes them: the player's offense
/// under a sector that favours it, and the enemy's health, offense, armour and speed as the run goes deeper.
/// </summary>
internal sealed class SectorSpawnScaling(BattleSector sector, bool encounterIsEliteOrBoss)
{
    /// <summary>A sped-up attack still takes at least this many ticks.</summary>
    private const double MinScaledCooldownTicks = 6.0;

    /// <summary>The sector's scaling for the battle as a whole, which the encounter's tier decides.</summary>
    public SectorCombatScaling ForBattle { get; } = sector.ScalingFor(encounterIsEliteOrBoss);

    /// <summary>
    /// The stats <paramref name="arrival"/> enters with, worked out in this order: its definition's, then the Max HP the
    /// run has given it when it has one, then the sector's scaling of its side.
    /// </summary>
    public UnitStats StatsFor(UnitArrival arrival)
    {
        UnitStats stats = arrival.RunMaxHp is int runMaxHp
            ? arrival.Definition.BaseStats with { MaxHp = runMaxHp }
            : arrival.Definition.BaseStats;
        return arrival.Faction switch
        {
            Faction.Player => PlayerStats(stats),
            Faction.Enemy => EnemyStats(stats, arrival.Definition.Profile.UnitClass),
            _ => throw new ArgumentOutOfRangeException(nameof(arrival), arrival.Faction, "A unit fights for the player or the enemy."),
        };
    }

    /// <summary>The shield an enemy enters with: the sector's flat shield and its share of the enemy's Max HP.</summary>
    public int EnemyStartingShield(Unit enemy) => ForBattle.EnemyStartingShield.For(enemy.Stats.MaxHp);

    /// <summary>A sector that favours the player scales its attack and flux; any other leaves its stats as they are.</summary>
    private UnitStats PlayerStats(UnitStats stats)
    {
        double multiplier = ForBattle.PlayerOffenseMultiplier;
        return multiplier <= 1.0
            ? stats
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
    private UnitStats EnemyStats(UnitStats stats, UnitClass unitClass)
    {
        bool scaledAsEliteOrBoss = unitClass == UnitClass.Boss || encounterIsEliteOrBoss;
        EnemyStatScaling scaling = sector.ScalingFor(scaledAsEliteOrBoss).EnemyStats;
        if (!scaling.ChangesStats)
        {
            return stats;
        }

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
