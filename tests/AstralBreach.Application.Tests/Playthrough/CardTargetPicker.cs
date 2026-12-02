using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Playthrough;

/// <summary>Where the test player aims each card it holds, or that it leaves the card in hand.</summary>
internal sealed class CardTargetPicker
{
    /// <summary>Rows are tried from the middle of the board outward.</summary>
    private static readonly ImmutableArray<int> RowOrder = [2, 3, 1, 4, 0, 5];

    /// <summary>Front-line units fill the columns nearest the enemy first.</summary>
    private static readonly ImmutableArray<int> FrontColumns = [2, 1, 0];

    private static readonly ImmutableArray<int> BackColumns = [1, 0, 2];

    /// <summary>A unit card is played onto an ally of its kind, promoting it, once the player has this many allies.</summary>
    private const int AlliesNeededToPromote = 3;

    private const int FrontLineRangeLimit = 3;

    private readonly IContentCatalog _catalog;

    public CardTargetPicker(IContentCatalog catalog) => _catalog = catalog;

    public PlayDecision Decide(BattleSession session, BattleSnapshot snapshot, CardSnapshot card) =>
        card.Profile.CardType switch
        {
            CardType.Unit or CardType.Banner => DecideDeployment(session, snapshot, card),
            CardType.Augment => PlayDecision.AtUnit(StrongestAlly(snapshot)),
            CardType.Order => DecideOrder(snapshot, card),
            _ => throw new ArgumentOutOfRangeException(nameof(card), card.Profile.CardType, "The test player has no way to play this kind of card.")
        };

    private PlayDecision DecideDeployment(BattleSession session, BattleSnapshot snapshot, CardSnapshot card)
    {
        if (card.Profile.CardType != CardType.Unit || card.Payload.DeployUnitDefId is not { } deployedUnit)
        {
            return FirstOpenHex(session, BackColumns);
        }

        if (PromotionTarget(snapshot, deployedUnit) is { } promoted)
        {
            return PlayDecision.At(promoted);
        }

        return FirstOpenHex(session, IsFrontLine(deployedUnit) ? FrontColumns : BackColumns);
    }

    private static HexCoord? PromotionTarget(BattleSnapshot snapshot, UnitDefId deployedUnit)
    {
        List<UnitSnapshot> allies = [.. snapshot.Battlefield.Units.Where(static u => u.Faction == Faction.Player)];
        UnitSnapshot? matching = allies.FirstOrDefault(u => u.Profile.DefId == deployedUnit);
        return matching is not null && allies.Count >= AlliesNeededToPromote ? matching.Position : null;
    }

    private bool IsFrontLine(UnitDefId deployedUnit)
    {
        UnitDefinition unit = _catalog.GetUnit(deployedUnit);
        return unit.Profile.MovementArchetype is MovementArchetype.Bulwark or MovementArchetype.Vanguard or MovementArchetype.Swarm
               && unit.BaseStats.Range < FrontLineRangeLimit;
    }

    private static PlayDecision FirstOpenHex(BattleSession session, ImmutableArray<int> columns)
    {
        foreach (int column in columns)
        {
            foreach (int row in RowOrder)
            {
                var hex = HexCoord.FromOffset(column, row);
                if (session.IsValidPlayerDeployHex(hex))
                {
                    return PlayDecision.At(hex);
                }
            }
        }

        return PlayDecision.Skip;
    }

    private static UnitSnapshot? StrongestAlly(BattleSnapshot snapshot) =>
        snapshot.Battlefield.Units
            .Where(static u => u.Faction == Faction.Player)
            .OrderByDescending(static u => u.Profile.UnitClass == UnitClass.Champion ? 1 : 0)
            .ThenByDescending(static u => u.Stats.MaxHp)
            .FirstOrDefault();

    private PlayDecision DecideOrder(BattleSnapshot snapshot, CardSnapshot card) =>
        _catalog.GetCard(card.DefId).Play.TargetRule switch
        {
            CardTargetRule.None => PlayDecision.Untargeted,
            CardTargetRule.AnyEnemy => PlayDecision.AtUnit(WeakestEnemy(snapshot)),
            CardTargetRule.AnyAlly => PlayDecision.AtUnit(MostInjuredAlly(snapshot)),
            CardTargetRule.AnyHex => PlayDecision.AtUnit(snapshot.Battlefield.Units.FirstOrDefault(static u => u.Profile.UnitClass == UnitClass.Commander)),

            // The player has never aimed an order at these, so it keeps those cards in hand.
            CardTargetRule.DeployOrPromoteHex or CardTargetRule.EmptyDeployHex or CardTargetRule.AnyUnit or CardTargetRule.OpenHexForCommander => PlayDecision.Skip,
            var unknown => throw new ArgumentOutOfRangeException(nameof(card), unknown, "The test player has no way to aim an order with this rule.")
        };

    private static UnitSnapshot? WeakestEnemy(BattleSnapshot snapshot) =>
        snapshot.Battlefield.Units
            .Where(static u => u.Faction == Faction.Enemy)
            .OrderBy(static u => u.Condition.CurrentHp)
            .FirstOrDefault();

    private static UnitSnapshot? MostInjuredAlly(BattleSnapshot snapshot) =>
        snapshot.Battlefield.Units
            .Where(static u => u.Faction == Faction.Player)
            .OrderByDescending(static u => u.Stats.MaxHp - u.Condition.CurrentHp)
            .FirstOrDefault();
}
