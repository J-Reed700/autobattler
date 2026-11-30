using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>
/// Lists, in a fixed order, the targets the autopilot tries for a card. The first one the rules accept is
/// used, so the order is the whole policy: promote before deploying, enemies before allies, commander last.
/// </summary>
internal static class TargetCandidates
{
    private static readonly ImmutableArray<HexCoord?> NoTarget = [null];

    public static IReadOnlyList<HexCoord?> For(CardSnapshot card, BattleSnapshot snapshot, BattleBoardAdapter board)
    {
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(board);

        IEnumerable<HexCoord?> candidates = card.CardType switch
        {
            CardType.Unit => PromotionTargets(card, snapshot).Concat(OpenDeployHexes(board)),
            CardType.Banner => OpenDeployHexes(board),
            CardType.Augment => AlliesCommanderLast(snapshot),
            CardType.Order => ForOrder(card.TargetRule, snapshot, board),
            _ => throw new InvalidOperationException($"The autopilot has no targeting for card type {card.CardType}.")
        };
        return candidates.ToList();
    }

    private static IEnumerable<HexCoord?> ForOrder(CardTargetRule rule, BattleSnapshot snapshot, BattleBoardAdapter board) => rule switch
    {
        CardTargetRule.None => NoTarget,
        CardTargetRule.AnyAlly => AlliesCommanderLast(snapshot),
        CardTargetRule.AnyEnemy or CardTargetRule.AnyHex => UnitPositions(snapshot, Faction.Enemy),
        CardTargetRule.AnyUnit => UnitPositions(snapshot, Faction.Enemy).Concat(UnitPositions(snapshot, Faction.Player)),
        CardTargetRule.OpenHexForCommander => OpenHexes(snapshot, board),
        CardTargetRule.DeployOrPromoteHex or CardTargetRule.EmptyDeployHex => OpenDeployHexes(board),
        _ => throw new InvalidOperationException($"The autopilot has no targeting for target rule {rule}.")
    };

    private static IEnumerable<HexCoord?> PromotionTargets(CardSnapshot card, BattleSnapshot snapshot) =>
        snapshot.Units
            .Where(u => u.Faction == Faction.Player && u.DefId == card.DeployUnitDefId)
            .Select(u => (HexCoord?)u.Position);

    private static IEnumerable<HexCoord?> OpenDeployHexes(BattleBoardAdapter board) =>
        board.AllHexes.Where(board.IsValidPlayerDeployHex).Select(h => (HexCoord?)h);

    private static IEnumerable<HexCoord?> OpenHexes(BattleSnapshot snapshot, BattleBoardAdapter board)
    {
        var occupied = snapshot.Units.Select(u => u.Position).ToHashSet();
        return board.AllHexes.Where(h => !occupied.Contains(h)).Select(h => (HexCoord?)h);
    }

    private static IEnumerable<HexCoord?> AlliesCommanderLast(BattleSnapshot snapshot) =>
        snapshot.Units
            .Where(u => u.Faction == Faction.Player)
            .OrderBy(u => u.UnitClass == UnitClass.Commander)
            .ThenBy(u => u.Id)
            .Select(u => (HexCoord?)u.Position);

    private static IEnumerable<HexCoord?> UnitPositions(BattleSnapshot snapshot, Faction faction) =>
        snapshot.Units.Where(u => u.Faction == faction).Select(u => (HexCoord?)u.Position);
}
