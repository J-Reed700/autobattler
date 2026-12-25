using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

/// <summary>
/// Copies of a real battle snapshot with one figure changed, for the tests of the bot's rules. A unit is matched by
/// its id, so a unit read before an earlier edit still finds itself.
/// </summary>
internal static class SnapshotEdits
{
    /// <summary>The snapshot with <paramref name="unit"/> on <paramref name="hp"/> health, the commander's status too when it is the commander.</summary>
    public static BattleSnapshot WithHealth(this BattleSnapshot snapshot, UnitSnapshot unit, int hp)
    {
        BattleSnapshot edited = snapshot.WithUnit(unit, u => u with { Condition = u.Condition with { CurrentHp = hp } });
        return unit.Profile.UnitClass == UnitClass.Commander
            ? edited with { Commander = edited.Commander with { CurrentHp = hp } }
            : edited;
    }

    /// <summary>The snapshot with <paramref name="unit"/> on <paramref name="maxHp"/> maximum health, the commander's status too when it is the commander.</summary>
    public static BattleSnapshot WithMaxHealth(this BattleSnapshot snapshot, UnitSnapshot unit, int maxHp)
    {
        BattleSnapshot edited = snapshot.WithUnit(unit, u => u with { Stats = u.Stats with { MaxHp = maxHp } });
        return unit.Profile.UnitClass == UnitClass.Commander
            ? edited with { Commander = edited.Commander with { MaxHp = maxHp } }
            : edited;
    }

    public static BattleSnapshot WithShield(this BattleSnapshot snapshot, UnitSnapshot unit, int shield) =>
        snapshot.WithUnit(unit, u => u with { Condition = u.Condition with { Shield = shield } });

    public static BattleSnapshot WithFlux(this BattleSnapshot snapshot, UnitSnapshot unit, int flux) =>
        snapshot.WithUnit(unit, u => u with { Stats = u.Stats with { Flux = flux } });

    public static BattleSnapshot WithStatus(this BattleSnapshot snapshot, UnitSnapshot unit, StatusType status, int stacks) =>
        snapshot.WithUnit(unit, u => u with
        {
            Condition = u.Condition with { Statuses = new Dictionary<StatusType, int>(u.Condition.Statuses) { [status] = stacks } },
        });

    public static BattleSnapshot WithPolarity(this BattleSnapshot snapshot, BattlePolarity polarity) =>
        snapshot with { Flow = snapshot.Flow with { Polarity = polarity } };

    /// <summary>The snapshot with every enemy gone from the board.</summary>
    public static BattleSnapshot WithoutEnemies(this BattleSnapshot snapshot) =>
        snapshot with
        {
            Battlefield = snapshot.Battlefield with { Units = [.. snapshot.Battlefield.Units.Where(u => u.Faction == Faction.Player)] },
        };

    public static BattleSnapshot WithPosition(this BattleSnapshot snapshot, UnitSnapshot unit, HexCoord hex) =>
        snapshot.WithUnit(unit, u => u with { Position = hex });

    public static BattleSnapshot WithEmbers(this BattleSnapshot snapshot, int stars) =>
        snapshot with { Resources = snapshot.Resources with { Embers = stars } };

    public static BattleSnapshot WithEnergy(this BattleSnapshot snapshot, int energy) =>
        snapshot with { Resources = snapshot.Resources with { Energy = energy, WholeEnergy = energy } };

    private static BattleSnapshot WithUnit(this BattleSnapshot snapshot, UnitSnapshot unit, Func<UnitSnapshot, UnitSnapshot> edit) =>
        snapshot with
        {
            Battlefield = snapshot.Battlefield with
            {
                Units = [.. snapshot.Battlefield.Units.Select(u => u.Id == unit.Id ? edit(u) : u)],
            },
        };
}
