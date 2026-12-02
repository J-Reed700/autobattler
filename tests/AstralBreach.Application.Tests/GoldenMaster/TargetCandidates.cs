using System.Collections.Immutable;
using AstralBreach.Application.Services;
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

    public static IReadOnlyList<HexCoord?> For(CardSnapshot card, BattleSnapshot snapshot, BattleSession session)
    {
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(session);

        IEnumerable<HexCoord?> candidates = card.Profile.CardType switch
        {
            CardType.Unit => PromotionTargets(card, snapshot).Concat(OpenDeployHexes(session)),
            CardType.Banner => OpenDeployHexes(session),
            CardType.Augment => AlliesCommanderLast(snapshot),
            CardType.Order => ForOrder(card.Profile.TargetRule, snapshot, session),
            _ => throw new InvalidOperationException($"The autopilot has no targeting for card type {card.Profile.CardType}.")
        };
        return candidates.ToList();
    }

    private static IEnumerable<HexCoord?> ForOrder(CardTargetRule rule, BattleSnapshot snapshot, BattleSession session) => rule switch
    {
        CardTargetRule.None => NoTarget,
        CardTargetRule.AnyAlly => AlliesCommanderLast(snapshot),
        CardTargetRule.AnyEnemy or CardTargetRule.AnyHex => UnitPositions(snapshot, Faction.Enemy),
        CardTargetRule.AnyUnit => UnitPositions(snapshot, Faction.Enemy).Concat(UnitPositions(snapshot, Faction.Player)),
        CardTargetRule.OpenHexForCommander => OpenHexes(snapshot, session.Board),
        CardTargetRule.DeployOrPromoteHex or CardTargetRule.EmptyDeployHex => OpenDeployHexes(session),
        _ => throw new InvalidOperationException($"The autopilot has no targeting for target rule {rule}.")
    };

    private static IEnumerable<HexCoord?> PromotionTargets(CardSnapshot card, BattleSnapshot snapshot) =>
        snapshot.Battlefield.Units
            .Where(u => u.Faction == Faction.Player && u.Profile.DefId == card.Payload.DeployUnitDefId)
            .Select(u => (HexCoord?)u.Position);

    private static IEnumerable<HexCoord?> OpenDeployHexes(BattleSession session) =>
        session.Board.Hexes.Where(session.IsValidPlayerDeployHex).Select(h => (HexCoord?)h);

    private static IEnumerable<HexCoord?> OpenHexes(BattleSnapshot snapshot, BattleBoardSnapshot board)
    {
        var occupied = snapshot.Battlefield.Units.Select(u => u.Position).ToHashSet();
        return board.Hexes.Where(h => !occupied.Contains(h)).Select(h => (HexCoord?)h);
    }

    private static IEnumerable<HexCoord?> AlliesCommanderLast(BattleSnapshot snapshot) =>
        snapshot.Battlefield.Units
            .Where(u => u.Faction == Faction.Player)
            .OrderBy(u => u.Profile.UnitClass == UnitClass.Commander)
            .ThenBy(u => u.Id)
            .Select(u => (HexCoord?)u.Position);

    private static IEnumerable<HexCoord?> UnitPositions(BattleSnapshot snapshot, Faction faction) =>
        snapshot.Battlefield.Units.Where(u => u.Faction == faction).Select(u => (HexCoord?)u.Position);
}
