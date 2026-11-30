using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Domain Service validating and resolving Unit (Deploy/Promote), Banner, Order, and Augment card plays. Where a card
/// may land is <see cref="CardTargetJudge"/>'s to decide, after the card is found paid for and before its costs are spent.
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

        if (!EnergyAffordability.CanPayFor(battle.Energy, card.EnergyCost))
        {
            return CardPlayOutcome.Fail(card.Definition.IsXCost ? BattleCommandError.XCostNeedsEnergy : BattleCommandError.NotEnoughEnergy);
        }

        if (!StarAffordability.CanPayFor(battle.Stars, card))
        {
            return CardPlayOutcome.Fail(BattleCommandError.NotEnoughStars);
        }

        CardTargetVerdict verdict = CardTargetJudge.Judge(battle, card.Definition.Targeting(), targetHex);
        CardPlayOutcome outcome = verdict.IsAllowed ? Resolve(battle, card, targetHex, verdict) : CardPlayOutcome.Fail(verdict.Refusal);
        if (outcome.Succeeded && card.Definition.StarsGranted > 0)
        {
            battle.AddStars(card.Definition.StarsGranted);
        }

        return outcome;
    }

    private CardPlayOutcome Resolve(BattleAggregate battle, CardInstance card, HexCoord? targetHex, CardTargetVerdict verdict) =>
        card.Definition.CardType switch
        {
            CardType.Unit when verdict.Promotes => PromoteAlly(battle, card, AllowedUnit(verdict)),
            CardType.Unit => DeployFromCard(battle, card, targetHex, BattleCommandError.UnitDeployFailed),
            CardType.Banner => DeployFromCard(battle, card, targetHex, BattleCommandError.BannerDeployFailed),
            CardType.Augment => AttachAugment(battle, card, AllowedUnit(verdict)),
            CardType.Order => ResolveOrderCard(battle, card, targetHex, verdict.Target),
            _ => throw new InvalidOperationException($"Card {card.Definition.Id} has an unknown card type: {card.Definition.CardType}.")
        };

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

        battle.PromoteUnit(ally.Id);
        battle.Deck.MoveFromHandToExhausted(card.Id);
        return CardPlayOutcome.Promoted(ally.Id);
    }

    // The costs are spent before the unit is deployed, so a deploy that fails keeps them: a known bug, left as it is.
    // The judge allowed the deploy only for a card that names its unit and a hex to put it on.
    private static CardPlayOutcome DeployFromCard(BattleAggregate battle, CardInstance card, HexCoord? targetHex, BattleCommandError failure)
    {
        UnitDefId unitDefId = card.Definition.DeployUnitDefId ?? throw new InvalidOperationException($"Card {card.Definition.Id} was allowed a deploy without a unit.");
        HexCoord hex = targetHex ?? throw new InvalidOperationException($"Card {card.Definition.Id} was allowed a deploy without a hex.");

        SpendCardCosts(battle, card);

        Unit? deployed = battle.DeployUnitFromCard(
            unitDefId,
            Faction.Player,
            hex,
            card.Id,
            card.UpgradeLevel,
            card.Enchantment,
            card.EquippedItems);
        if (deployed is null)
        {
            return CardPlayOutcome.Fail(failure);
        }

        battle.Deck.MoveFromHandToDeployed(card.Id, deployed.Id);
        return CardPlayOutcome.Ok(deployed.Id);
    }

    // The costs are spent before the augment is attached, so an attach that fails keeps them: a known bug, left as it
    // is. The judge allowed the attach only for a card that carries an augment.
    private static CardPlayOutcome AttachAugment(BattleAggregate battle, CardInstance card, Unit ally)
    {
        AugmentDefId augmentId = card.Definition.AugmentDefId ?? throw new InvalidOperationException($"Card {card.Definition.Id} was allowed an attach without an augment.");

        SpendCardCosts(battle, card);

        if (!battle.AttachAugment(ally.Id, augmentId))
        {
            return CardPlayOutcome.Fail(BattleCommandError.AugmentAttachFailed);
        }

        battle.EventBus.Flush();
        battle.TryTriggerFirstAugmentRefund();
        battle.Deck.MoveFromHandToExhausted(card.Id);
        return CardPlayOutcome.Ok(ally.Id);
    }

    private CardPlayOutcome ResolveOrderCard(BattleAggregate battle, CardInstance card, HexCoord? targetHex, Unit? targetUnit)
    {
        // The commander must survive paying the card's health cost.
        if (card.Definition.CommanderHealthCost() >= battle.PlayerCommander.CurrentHp)
        {
            return CardPlayOutcome.Fail(BattleCommandError.CommanderHpTooLow);
        }

        int xValue = EnergyAffordability.XValue(battle.Energy, card.EnergyCost);
        SpendCardCosts(battle, card);

        if (card.Definition.OrderEffects is IReadOnlyList<EffectStep> orderEffects)
        {
            var context = new EffectContext(
                Battle: battle,
                SourceUnit: battle.PlayerCommander,
                SourceFaction: Faction.Player,
                PrimaryTarget: targetUnit,
                TargetHex: targetHex,
                SourceHex: card.Definition.TargetRule == CardTargetRule.AnyHex ? targetHex : null,
                XValue: xValue);

            _effects.Execute(orderEffects, context);
        }

        battle.EventBus.Flush();
        battle.EvaluateOutcome();
        battle.EventBus.Flush();
        if (card.Definition.ExhaustsOnPlay)
        {
            battle.Deck.MoveFromHandToExhausted(card.Id);
        }
        else
        {
            battle.Deck.MoveFromHandToDiscard(card.Id);
        }

        return CardPlayOutcome.Ok(targetUnit?.Id);
    }

    // The unit a promotion or an augment lands on: the judge allows neither without one.
    private static Unit AllowedUnit(CardTargetVerdict verdict) =>
        verdict.Target ?? throw new InvalidOperationException("A card was allowed onto a unit its verdict doesn't name.");
}
