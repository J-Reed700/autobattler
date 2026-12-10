using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Domain Service validating and resolving Unit (Deploy/Promote), Banner, Order, and Augment card plays. Where a card
/// may land is <see cref="CardTargetJudge"/>'s to decide, after the card is found paid for and before its costs are spent.
/// A play happens whole or changes nothing: everything that can refuse it is judged before its costs are spent, so
/// nothing after the spend can fail. A play that happens is followed by the battle's judgement, once its events are
/// delivered, so a play that decides the battle ends it.
/// </summary>
public sealed class CardPlayService : ICardPlayService
{
    private readonly IEffectExecutor _effects;

    public CardPlayService(IEffectExecutor effects)
    {
        _effects = effects ?? throw new ArgumentNullException(nameof(effects));
    }

    public CardPlayOutcome PlayCard(BattleAggregate battle, CardInstanceId cardId, HexCoord? targetHex)
    {
        ArgumentNullException.ThrowIfNull(battle);

        if (battle.Outcome != BattleOutcome.InProgress)
        {
            return CardPlayOutcome.Fail(BattleCommandError.BattleEnded);
        }

        CardInstance? card = battle.Deck.FindInHand(cardId);
        if (card is null)
        {
            return CardPlayOutcome.Fail(BattleCommandError.CardNotInHand);
        }

        RequireNamedContent(battle, card.Definition);
        if (!EnergyAffordability.CanPayFor(battle.Energy, card.EnergyCost))
        {
            return CardPlayOutcome.Fail(card.Definition.Cost.IsXCost ? BattleCommandError.XCostNeedsEnergy : BattleCommandError.NotEnoughEnergy);
        }

        if (!StarAffordability.CanPayFor(battle.Stars, card))
        {
            return CardPlayOutcome.Fail(BattleCommandError.NotEnoughStars);
        }

        CardTargetVerdict verdict = CardTargetJudge.Judge(battle, card.Definition.Play.Targeting(), targetHex);
        CardPlayOutcome outcome = verdict.IsAllowed ? Resolve(battle, card, targetHex, verdict) : CardPlayOutcome.Fail(verdict.Refusal);
        if (outcome.Succeeded)
        {
            battle.AddStars(card.Definition.Play.StarsGranted);
            battle.EvaluateOutcome();
        }

        return outcome;
    }

    private CardPlayOutcome Resolve(BattleAggregate battle, CardInstance card, HexCoord? targetHex, CardTargetVerdict verdict) =>
        card.Definition.Play.CardType switch
        {
            CardType.Unit when verdict.Promotes => PromoteAlly(battle, card, AllowedUnit(verdict)),
            CardType.Unit or CardType.Banner => DeployFromCard(battle, card, targetHex),
            CardType.Augment => AttachAugment(battle, card, AllowedUnit(verdict)),
            CardType.Order => ResolveOrderCard(battle, card, targetHex, verdict.Target),
            _ => throw new InvalidOperationException($"Card {card.Definition.Id} has an unknown card type: {card.Definition.Play.CardType}.")
        };

    // Content validation keeps every unit and augment a card names in the battle's catalogs, so one that is missing is a
    // fault, raised before the play spends or moves anything.
    private static void RequireNamedContent(BattleAggregate battle, CardDefinition card)
    {
        if (card.Play.DeployUnitDefId is UnitDefId unitDefId && !battle.HoldsUnit(unitDefId))
        {
            throw new InvalidOperationException($"Card {card.Id} deploys unit '{unitDefId}', which is not in the battle's unit catalog.");
        }

        if (card.Play.AugmentDefId is AugmentDefId augmentDefId && !battle.HoldsAugment(augmentDefId))
        {
            throw new InvalidOperationException($"Card {card.Id} attaches augment '{augmentDefId}', which is not in the battle's augment catalog.");
        }
    }

    // PlayCard refuses a card unless the Energy and Stars cover its cost, and nothing between that check and this spend
    // spends either, so a spend that fails here means the battle's state broke that promise.
    private static void SpendCardCosts(BattleAggregate battle, CardInstance card)
    {
        int energyCost = EnergyAffordability.CostToPlay(battle.Energy, card.EnergyCost);
        if (!battle.TrySpendEnergy(energyCost))
        {
            throw new InvalidOperationException($"A card's {energyCost} Energy could not be spent after its play was allowed.");
        }

        int starCost = StarAffordability.CostToPlay(card);
        if (!battle.TrySpendStars(starCost))
        {
            throw new InvalidOperationException($"Energy was spent on a card whose {starCost} Stars the player no longer has.");
        }
    }

    private static CardPlayOutcome PromoteAlly(BattleAggregate battle, CardInstance card, Unit ally)
    {
        SpendCardCosts(battle, card);

        if (!battle.TryPromoteUnitFromCard(ally.Id, LoadoutOf(card)))
        {
            throw new InvalidOperationException($"Card {card.Definition.Id} was allowed to promote unit {ally.Id.Value}, which the battle then refused.");
        }

        battle.PlayableDeck.MoveFromHandToExhausted(card.Id);
        return CardPlayOutcome.Promoted(ally.Id);
    }

    // The judge allowed the deploy only for a card that names its unit and an open hex in the deploy zone to put it on.
    private static CardPlayOutcome DeployFromCard(BattleAggregate battle, CardInstance card, HexCoord? targetHex)
    {
        UnitDefId unitDefId = card.Definition.Play.DeployUnitDefId ?? throw new InvalidOperationException($"Card {card.Definition.Id} was allowed a deploy without a unit.");
        HexCoord hex = targetHex ?? throw new InvalidOperationException($"Card {card.Definition.Id} was allowed a deploy without a hex.");

        SpendCardCosts(battle, card);

        Unit deployed = battle.TryDeployUnitFromCard(unitDefId, Faction.Player, hex, card.Id, LoadoutOf(card))
            ?? throw new InvalidOperationException($"Card {card.Definition.Id} was allowed a deploy onto {hex}, which the board then refused.");

        battle.PlayableDeck.MoveFromHandToDeployed(card.Id, deployed.Id);
        return CardPlayOutcome.Ok(deployed.Id);
    }

    private static DeployedCardLoadout LoadoutOf(CardInstance card) =>
        new(card.UpgradeLevel, card.StartingTier, card.Enchantment, card.EquippedItems);

    // The judge allowed the attach only for a card that carries an augment, onto a living ally.
    private static CardPlayOutcome AttachAugment(BattleAggregate battle, CardInstance card, Unit ally)
    {
        AugmentDefId augmentId = card.Definition.Play.AugmentDefId ?? throw new InvalidOperationException($"Card {card.Definition.Id} was allowed an attach without an augment.");

        SpendCardCosts(battle, card);

        if (!battle.TryAttachAugment(ally.Id, augmentId))
        {
            throw new InvalidOperationException($"Card {card.Definition.Id} was allowed onto unit {ally.Id.Value}, which then took no augment.");
        }

        battle.EventBus.Flush();
        battle.TryTriggerFirstAugmentRefund();
        battle.PlayableDeck.MoveFromHandToExhausted(card.Id);
        return CardPlayOutcome.Ok(ally.Id);
    }

    private CardPlayOutcome ResolveOrderCard(BattleAggregate battle, CardInstance card, HexCoord? targetHex, Unit? targetUnit)
    {
        if (!HealthAffordability.CanPayFor(battle.PlayerCommander.CurrentHp, card))
        {
            return CardPlayOutcome.Fail(BattleCommandError.CommanderHpTooLow);
        }

        int xValue = EnergyAffordability.XValue(battle.Energy, card.EnergyCost);
        SpendCardCosts(battle, card);

        if (card.Definition.Play.OrderEffects is IReadOnlyList<EffectStep> orderEffects)
        {
            var context = new EffectContext(
                Battle: battle,
                SourceUnit: battle.PlayerCommander,
                SourceFaction: Faction.Player,
                PrimaryTarget: targetUnit,
                TargetHex: targetHex,
                SourceHex: card.Definition.Play.TargetRule == CardTargetRule.AnyHex ? targetHex : null,
                XValue: xValue);

            _effects.Execute(orderEffects, context);
        }

        battle.EventBus.Flush();
        if (card.Definition.Play.ExhaustsOnPlay)
        {
            battle.PlayableDeck.MoveFromHandToExhausted(card.Id);
        }
        else
        {
            battle.PlayableDeck.MoveFromHandToDiscard(card.Id);
        }

        return CardPlayOutcome.Ok(targetUnit?.Id);
    }

    // The unit a promotion or an augment lands on: the judge allows neither without one.
    private static Unit AllowedUnit(CardTargetVerdict verdict) =>
        verdict.Target ?? throw new InvalidOperationException("A card was allowed onto a unit its verdict doesn't name.");
}
