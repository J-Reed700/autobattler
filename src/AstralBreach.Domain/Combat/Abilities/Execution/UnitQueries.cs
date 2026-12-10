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
    public static Unit? LowestHealth(IBattleCombatContext battle, Faction faction) =>
        battle.GetAliveUnits(faction)
            .OrderBy(unit => unit.CurrentHp + unit.Shield)
            .ThenBy(unit => unit.Id)
            .FirstOrDefault();

    /// <summary>
    /// The faction's living unit with the lowest share of its Max HP left, shield aside; equal shares go to the lower
    /// ID. A share is a quotient of whole numbers, which division rounds exactly enough that equal shares compare equal
    /// and unequal ones keep their order.
    /// </summary>
    public static Unit? LowestHealthRatio(IBattleCombatContext battle, Faction faction) =>
        battle.GetAliveUnits(faction)
            .OrderBy(unit => unit.CurrentHp / (double)unit.Stats.MaxHp)
            .ThenBy(unit => unit.Id)
            .FirstOrDefault();

    /// <summary>
    /// The hex of the faction's forward-most living unit on the board (by <see cref="FactionSides.ForwardColumn"/>),
    /// breaking column ties by most adjacent living allies and then lowest unit ID.
    /// </summary>
    public static HexCoord? FrontlinePosition(IBattleCombatContext battle, Faction faction) =>
        battle.GetAliveUnits(faction)
            .Select(unit => (Unit: unit, Pos: battle.Grid.GetUnitPosition(unit.Id)))
            .Where(pair => pair.Pos.HasValue)
            .OrderByDescending(pair => faction.ForwardColumn(pair.Pos!.Value))
            .ThenByDescending(pair => battle.LivingNeighbours(pair.Pos!.Value, faction).Count)
            .ThenBy(pair => pair.Unit.Id)
            .Select(pair => pair.Pos)
            .FirstOrDefault();
}
