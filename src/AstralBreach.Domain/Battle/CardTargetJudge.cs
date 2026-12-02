using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Where a card may be played in the battle now, decided once for the play and for the board that lights its
/// targets. A card's type decides how it is judged, and an order's target rule decides what it may be aimed at.
/// Whether the card can be played at all — the battle still running, the card in hand, its Energy, Stars and health
/// cost paid — is the play's to check, before and after this.
/// </summary>
public static class CardTargetJudge
{
    /// <summary>The refusal a play of <paramref name="card"/> at <paramref name="hex"/> gives, or what it lands on. It changes nothing.</summary>
    public static CardTargetVerdict Judge(BattleAggregate battle, CardTargeting card, HexCoord? hex)
    {
        ArgumentNullException.ThrowIfNull(battle);
        ArgumentNullException.ThrowIfNull(card);

        return card.CardType switch
        {
            CardType.Unit => ForUnit(battle, card, hex),
            CardType.Banner => ForBanner(battle, card, hex),
            CardType.Augment => ForAugment(battle, card, hex),
            CardType.Order => ForOrder(battle, card, hex),
            _ => throw new ArgumentOutOfRangeException(nameof(card), card.CardType, "The card has an unknown card type.")
        };
    }

    // A unit card deploys onto an open hex in the player's deploy zone, or promotes a living allied copy of its unit.
    private static CardTargetVerdict ForUnit(BattleAggregate battle, CardTargeting card, HexCoord? hex)
    {
        if (card.DeployUnitDefId is not { } unitDefId || hex is not { } at)
        {
            return CardTargetVerdict.Refused(BattleCommandError.UnitCardNeedsTargetHex);
        }

        if (battle.Grid.GetOccupant(at) is { } occupantId)
        {
            Unit? occupant = battle.GetUnit(occupantId);
            return occupant is not null && occupant.IsAlive && occupant.Faction == Faction.Player && occupant.Definition.Id == unitDefId
                ? CardTargetVerdict.Promoting(occupant)
                : CardTargetVerdict.Refused(BattleCommandError.HexHeldByOtherUnit);
        }

        return battle.IsValidPlayerDeployHex(at)
            ? CardTargetVerdict.Allowed(null)
            : CardTargetVerdict.Refused(BattleCommandError.HexOutsideDeployZone);
    }

    private static CardTargetVerdict ForBanner(BattleAggregate battle, CardTargeting card, HexCoord? hex)
    {
        if (!card.DeployUnitDefId.HasValue || hex is not { } at)
        {
            return CardTargetVerdict.Refused(BattleCommandError.BannerNeedsTargetHex);
        }

        return battle.IsValidPlayerDeployHex(at)
            ? CardTargetVerdict.Allowed(null)
            : CardTargetVerdict.Refused(BattleCommandError.HexNotOpenDeployHex);
    }

    private static CardTargetVerdict ForAugment(BattleAggregate battle, CardTargeting card, HexCoord? hex)
    {
        if (!card.CarriesAugment || !hex.HasValue)
        {
            return CardTargetVerdict.Refused(BattleCommandError.AugmentNeedsTarget);
        }

        return LandOn(LivingUnitAt(battle, hex, Faction.Player), BattleCommandError.AugmentNeedsLivingAlly);
    }

    private static CardTargetVerdict ForOrder(BattleAggregate battle, CardTargeting card, HexCoord? hex) => card.TargetRule switch
    {
        CardTargetRule.AnyAlly => ForAllyOrder(battle, card, hex),
        CardTargetRule.AnyEnemy => LandOn(LivingUnitAt(battle, hex, Faction.Enemy), BattleCommandError.OrderNeedsLivingEnemy),
        CardTargetRule.AnyUnit => LandOn(LivingUnitAt(battle, hex, null), BattleCommandError.OrderNeedsLivingUnit),
        CardTargetRule.AnyHex => hex is { } at && battle.Grid.IsInBounds(at)
            ? CardTargetVerdict.Allowed(null)
            : CardTargetVerdict.Refused(BattleCommandError.OrderNeedsBoardHex),
        CardTargetRule.OpenHexForCommander => hex is { } open && battle.Grid.IsInBounds(open) && !battle.Grid.IsOccupied(open)
            ? CardTargetVerdict.Allowed(battle.PlayerCommander)
            : CardTargetVerdict.Refused(BattleCommandError.OrderNeedsOpenHexForCommander),
        // An order by a rule that names no target may be played anywhere.
        CardTargetRule.None or CardTargetRule.DeployOrPromoteHex or CardTargetRule.EmptyDeployHex => CardTargetVerdict.Allowed(null),
        _ => throw new ArgumentOutOfRangeException(nameof(card), card.TargetRule, "The order has an unknown target rule.")
    };

    // A card that sacrifices its target cannot be aimed at the commander.
    private static CardTargetVerdict ForAllyOrder(BattleAggregate battle, CardTargeting card, HexCoord? hex)
    {
        Unit? ally = LivingUnitAt(battle, hex, Faction.Player);
        if (ally is null)
        {
            return CardTargetVerdict.Refused(BattleCommandError.OrderNeedsLivingAlly);
        }

        return ally.IsCommander && card.SacrificesTarget
            ? CardTargetVerdict.Refused(BattleCommandError.CannotSacrificeCommander)
            : CardTargetVerdict.Allowed(ally);
    }

    private static CardTargetVerdict LandOn(Unit? target, BattleCommandError refusal) =>
        target is null ? CardTargetVerdict.Refused(refusal) : CardTargetVerdict.Allowed(target);

    // The living unit on the hex, of the faction asked for if one is.
    private static Unit? LivingUnitAt(BattleAggregate battle, HexCoord? hex, Faction? faction)
    {
        Unit? unit = hex is { } at && battle.Grid.GetOccupant(at) is { } occupantId ? battle.GetUnit(occupantId) : null;
        return unit is not null && unit.IsAlive && (faction is not { } wanted || unit.Faction == wanted) ? unit : null;
    }
}
