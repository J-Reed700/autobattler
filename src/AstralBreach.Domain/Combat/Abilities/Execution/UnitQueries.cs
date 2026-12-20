using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>Ways of picking living units on the board that several effect rules share.</summary>
internal static class UnitQueries
{
    /// <summary>The faction's living units within radius hexes of center, in ID order.</summary>
    public static List<Unit> WithinRadius(IBattleCombatContext battle, Faction faction, HexCoord center, int radius) =>
    [
        .. battle.GetAliveUnits(faction)
            .Where(unit => battle.Grid.GetUnitPosition(unit.Id).HasValue && battle.Grid.DistanceFromHexToUnit(center, unit.Id) <= radius)
            .OrderBy(unit => unit.Id),
    ];

    /// <summary>
    /// The faction's living units, nearest center first. Ties, units off the board and every unit when there is
    /// no center go by ID.
    /// </summary>
    public static List<Unit> NearestFirst(IBattleCombatContext battle, Faction faction, HexCoord? center) =>
    [
        .. battle.GetAliveUnits(faction)
            .OrderBy(unit => center.HasValue && battle.Grid.GetUnitPosition(unit.Id).HasValue
                ? battle.Grid.DistanceFromHexToUnit(center.Value, unit.Id)
                : int.MaxValue)
            .ThenBy(unit => unit.Id),
    ];

    /// <summary>The faction's living unit with the least health plus shield; ties go to the lower ID.</summary>
    public static Unit? LowestHealth(IBattleCombatContext battle, Faction faction)
    {
        IReadOnlyList<Unit> alive = battle.GetAliveUnits(faction);
        Unit? best = null;
        (int EffectiveHp, UnitId Id) bestKey = default;
        for (int i = 0; i < alive.Count; i++)
        {
            Unit unit = alive[i];
            var key = (unit.CurrentHp + unit.Shield, unit.Id);
            if (best is null || key.CompareTo(bestKey) < 0)
            {
                best = unit;
                bestKey = key;
            }
        }

        return best;
    }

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
