using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>Ways of picking living units on the board that several effect rules share.</summary>
internal static class UnitQueries
{
    /// <summary>The faction's living units within radius hexes of center, in ID order.</summary>
    public static List<Unit> WithinRadius(IBattleCombatContext battle, Faction faction, HexCoord center, int radius)
    {
        IReadOnlyList<Unit> alive = battle.GetAliveUnits(faction);
        var result = new List<Unit>(alive.Count);
        for (int i = 0; i < alive.Count; i++)
        {
            Unit unit = alive[i];
            if (battle.Grid.GetUnitPosition(unit.Id).HasValue && battle.Grid.DistanceFromHexToUnit(center, unit.Id) <= radius)
            {
                result.Add(unit);
            }
        }

        result.Sort(static (a, b) => a.Id.CompareTo(b.Id));
        return result;
    }

    /// <summary>
    /// The faction's living units, nearest center first. Ties, units off the board and every unit when there is
    /// no center go by ID.
    /// </summary>
    public static List<Unit> SortedById(IReadOnlyList<Unit> alive)
    {
        var sorted = new List<Unit>(alive.Count);
        for (int i = 0; i < alive.Count; i++)
        {
            sorted.Add(alive[i]);
        }

        sorted.Sort(static (a, b) => a.Id.CompareTo(b.Id));
        return sorted;
    }

    public static List<Unit> NearestFirst(IBattleCombatContext battle, Faction faction, HexCoord? center)
    {
        IReadOnlyList<Unit> alive = battle.GetAliveUnits(faction);
        if (!center.HasValue)
        {
            return SortedById(alive);
        }

        HexCoord c = center.Value;
        var keyed = new List<(int Distance, Unit Unit)>(alive.Count);
        for (int i = 0; i < alive.Count; i++)
        {
            Unit unit = alive[i];
            int dist = battle.Grid.GetUnitPosition(unit.Id).HasValue
                ? battle.Grid.DistanceFromHexToUnit(c, unit.Id)
                : int.MaxValue;
            keyed.Add((dist, unit));
        }

        keyed.Sort(CompareByDistanceThenId);
        var result = new List<Unit>(keyed.Count);
        for (int i = 0; i < keyed.Count; i++)
        {
            result.Add(keyed[i].Unit);
        }

        return result;
    }

    private static int CompareByDistanceThenId((int Distance, Unit Unit) a, (int Distance, Unit Unit) b)
    {
        int cmp = a.Distance.CompareTo(b.Distance);
        return cmp != 0 ? cmp : a.Unit.Id.CompareTo(b.Unit.Id);
    }

    /// <summary>The candidate with the least health plus shield; ties go to the lower ID.</summary>
    public static Unit? LowestHealth(IReadOnlyList<Unit> candidates)
    {
        Unit? best = null;
        (int EffectiveHp, UnitId Id) bestKey = default;
        for (int i = 0; i < candidates.Count; i++)
        {
            Unit unit = candidates[i];
            var key = (unit.EffectiveHp, unit.Id);
            if (best is null || key.CompareTo(bestKey) < 0)
            {
                best = unit;
                bestKey = key;
            }
        }

        return best;
    }

    /// <summary>The faction's living unit with the least health plus shield; ties go to the lower ID.</summary>
    public static Unit? LowestHealth(IBattleCombatContext battle, Faction faction) =>
        LowestHealth(battle.GetAliveUnits(faction));

    /// <summary>
    /// The faction's living unit with the lowest share of its Max HP left, shield aside; equal shares go to the lower
    /// ID. A share is a quotient of whole numbers, which division rounds exactly enough that equal shares compare equal
    /// and unequal ones keep their order.
    /// </summary>
    public static Unit? LowestHealthRatio(IBattleCombatContext battle, Faction faction)
    {
        IReadOnlyList<Unit> alive = battle.GetAliveUnits(faction);
        Unit? best = null;
        (double Ratio, UnitId Id) bestKey = default;
        for (int i = 0; i < alive.Count; i++)
        {
            Unit unit = alive[i];
            var key = (unit.CurrentHp / (double)unit.Stats.MaxHp, unit.Id);
            if (best is null || key.CompareTo(bestKey) < 0)
            {
                best = unit;
                bestKey = key;
            }
        }

        return best;
    }

    /// <summary>
    /// The hex of the faction's forward-most living unit on the board (by <see cref="FactionSides.ForwardColumn"/>),
    /// breaking column ties by most adjacent living allies and then lowest unit ID.
    /// </summary>
    public static HexCoord? FrontlinePosition(IBattleCombatContext battle, Faction faction)
    {
        IReadOnlyList<Unit> alive = battle.GetAliveUnits(faction);
        HexCoord? bestPos = null;
        (int NegColumn, int NegNeighbours, UnitId Id) bestKey = default;
        for (int i = 0; i < alive.Count; i++)
        {
            Unit unit = alive[i];
            if (battle.Grid.GetUnitPosition(unit.Id) is not { } pos)
            {
                continue;
            }

            var key = (-faction.ForwardColumn(pos), -battle.LivingNeighbours(pos, faction).Count, unit.Id);
            if (!bestPos.HasValue || key.CompareTo(bestKey) < 0)
            {
                bestPos = pos;
                bestKey = key;
            }
        }

        return bestPos;
    }
}
