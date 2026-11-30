using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Domain Service validating and resolving Unit (Deploy/Promote), Banner, Order, and Augment card plays.
/// </summary>
public sealed class CardPlayService : ICardPlayService
{
    private readonly IAbilityEffectRegistry _effects;

    public CardPlayService(IAbilityEffectRegistry effects)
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

        if (!EnergyAffordability.CanPayFor(battle.Energy, card))
        {
            return CardPlayOutcome.Fail(card.Definition.IsXCost ? BattleCommandError.XCostNeedsEnergy : BattleCommandError.NotEnoughEnergy);
        }

        if (!StarAffordability.CanPayFor(battle.Stars, card))
        {
            return CardPlayOutcome.Fail(BattleCommandError.NotEnoughStars);
        }

        int cost = EnergyAffordability.CostToPlay(battle.Energy, card);
        int xValue = EnergyAffordability.XValue(battle.Energy, card);
        int starCost = StarAffordability.CostToPlay(card);

        CardPlayOutcome outcome = card.Definition.CardType switch
        {
            CardType.Unit => ResolveUnitCard(battle, card, targetHex, cost, starCost),
            CardType.Banner => ResolveBannerCard(battle, card, targetHex, cost, starCost),
            CardType.Augment => ResolveAugmentCard(battle, card, targetHex, cost, starCost),
            CardType.Order => ResolveOrderCard(battle, card, targetHex, cost, starCost, xValue),
            _ => throw new InvalidOperationException($"Card {card.Definition.Id} has an unknown card type: {card.Definition.CardType}.")
        };

        if (outcome.Succeeded && card.Definition.StarsGranted > 0)
        {
            battle.AddStars(card.Definition.StarsGranted);
        }

        return outcome;
    }

    private static bool TrySpendCardCosts(BattleAggregate battle, int energyCost, int starCost)
    {
        if (energyCost < 0 || !EnergyAffordability.Covers(battle.Energy, energyCost) || starCost < 0 || !StarAffordability.Covers(battle.Stars, starCost))
        {
            return false;
        }

        if (!battle.TrySpendEnergy(energyCost))
        {
            return false;
        }

        if (starCost > 0 && !battle.TrySpendStars(starCost))
        {
            battle.AddEnergy(energyCost);
            return false;
        }

        return true;
    }

    private static CardPlayOutcome ResolveUnitCard(BattleAggregate battle, CardInstance card, HexCoord? targetHex, int cost, int starCost)
    {
        if (!card.Definition.DeployUnitDefId.HasValue || !targetHex.HasValue)
        {
            return CardPlayOutcome.Fail(BattleCommandError.UnitCardNeedsTargetHex);
        }

        HexCoord hex = targetHex.Value;
        UnitDefId unitDefId = card.Definition.DeployUnitDefId.Value;

        // Play on existing matching allied unit => PROMOTE!
        UnitId? existingOccupant = battle.Grid.GetOccupant(hex);
        if (existingOccupant.HasValue)
        {
            Unit? existing = battle.GetUnit(existingOccupant.Value);
            if (existing is not null &&
                existing.IsAlive &&
                existing.Faction == Faction.Player &&
                existing.Definition.Id == unitDefId)
            {
                if (!TrySpendCardCosts(battle, cost, starCost))
                {
                    return CardPlayOutcome.Fail(BattleCommandError.InsufficientEnergyOrStars);
                }

                battle.PromoteUnit(existing.Id);
                battle.Deck.MoveFromHandToExhausted(card.Id);
                return CardPlayOutcome.Promoted(existing.Id);
            }

            return CardPlayOutcome.Fail(BattleCommandError.HexHeldByOtherUnit);
        }

        if (!battle.IsValidPlayerDeployHex(hex))
        {
            return CardPlayOutcome.Fail(BattleCommandError.HexOutsideDeployZone);
        }

        if (!TrySpendCardCosts(battle, cost, starCost))
        {
            return CardPlayOutcome.Fail(BattleCommandError.InsufficientEnergyOrStars);
        }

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
            return CardPlayOutcome.Fail(BattleCommandError.UnitDeployFailed);
        }

        battle.Deck.MoveFromHandToDeployed(card.Id, deployed.Id);
        return CardPlayOutcome.Ok(deployed.Id);
    }

    private static CardPlayOutcome ResolveBannerCard(BattleAggregate battle, CardInstance card, HexCoord? targetHex, int cost, int starCost)
    {
        if (!card.Definition.DeployUnitDefId.HasValue || !targetHex.HasValue)
        {
            return CardPlayOutcome.Fail(BattleCommandError.BannerNeedsTargetHex);
        }

        HexCoord hex = targetHex.Value;
        if (!battle.IsValidPlayerDeployHex(hex))
        {
            return CardPlayOutcome.Fail(BattleCommandError.HexNotOpenDeployHex);
        }

        if (!TrySpendCardCosts(battle, cost, starCost))
        {
            return CardPlayOutcome.Fail(BattleCommandError.InsufficientEnergyOrStars);
        }

        Unit? banner = battle.DeployUnitFromCard(
            card.Definition.DeployUnitDefId.Value,
            Faction.Player,
            hex,
            card.Id,
            card.UpgradeLevel,
            card.Enchantment,
            card.EquippedItems);
        if (banner is null)
        {
            return CardPlayOutcome.Fail(BattleCommandError.BannerDeployFailed);
        }

        battle.Deck.MoveFromHandToDeployed(card.Id, banner.Id);
        return CardPlayOutcome.Ok(banner.Id);
    }

    private static CardPlayOutcome ResolveAugmentCard(BattleAggregate battle, CardInstance card, HexCoord? targetHex, int cost, int starCost)
    {
        if (!card.Definition.AugmentDefId.HasValue || !targetHex.HasValue)
        {
            return CardPlayOutcome.Fail(BattleCommandError.AugmentNeedsTarget);
        }

        UnitId? occ = battle.Grid.GetOccupant(targetHex.Value);
        Unit? target = occ.HasValue ? battle.GetUnit(occ.Value) : null;
        if (target is null || !target.IsAlive || target.Faction != Faction.Player)
        {
            return CardPlayOutcome.Fail(BattleCommandError.AugmentNeedsLivingAlly);
        }

        if (!TrySpendCardCosts(battle, cost, starCost))
        {
            return CardPlayOutcome.Fail(BattleCommandError.InsufficientEnergyOrStars);
        }

        if (!battle.AttachAugment(target.Id, card.Definition.AugmentDefId.Value))
        {
            return CardPlayOutcome.Fail(BattleCommandError.AugmentAttachFailed);
        }

        battle.EventBus.Flush();
        battle.TryTriggerFirstAugmentRefund();
        battle.Deck.MoveFromHandToExhausted(card.Id);
        return CardPlayOutcome.Ok(target.Id);
    }

    private CardPlayOutcome ResolveOrderCard(BattleAggregate battle, CardInstance card, HexCoord? targetHex, int cost, int starCost, int xValue)
    {
        Unit? targetUnit = null;

        switch (card.Definition.TargetRule)
        {
            case CardTargetRule.AnyAlly:
                targetUnit = ResolveTargetUnit(battle, targetHex, Faction.Player);
                if (targetUnit is null)
                {
                    return CardPlayOutcome.Fail(BattleCommandError.OrderNeedsLivingAlly);
                }

                if (targetUnit.IsCommander &&
                    card.Definition.OrderEffects is not null &&
                    card.Definition.OrderEffects.Any(e => string.Equals(e.EffectKey, "sacrifice_ally_for_burst", StringComparison.OrdinalIgnoreCase)))
                {
                    return CardPlayOutcome.Fail(BattleCommandError.CannotSacrificeCommander);
                }

                break;

            case CardTargetRule.AnyEnemy:
                targetUnit = ResolveTargetUnit(battle, targetHex, Faction.Enemy);
                if (targetUnit is null)
                {
                    return CardPlayOutcome.Fail(BattleCommandError.OrderNeedsLivingEnemy);
                }

                break;

            case CardTargetRule.AnyUnit:
                targetUnit = ResolveTargetUnit(battle, targetHex, null);
                if (targetUnit is null)
                {
                    return CardPlayOutcome.Fail(BattleCommandError.OrderNeedsLivingUnit);
                }

                break;

            case CardTargetRule.AnyHex:
                if (!targetHex.HasValue || !battle.Grid.IsInBounds(targetHex.Value))
                {
                    return CardPlayOutcome.Fail(BattleCommandError.OrderNeedsBoardHex);
                }

                break;

            case CardTargetRule.OpenHexForCommander:
                if (!targetHex.HasValue || !battle.Grid.IsInBounds(targetHex.Value) || battle.Grid.IsOccupied(targetHex.Value))
                {
                    return CardPlayOutcome.Fail(BattleCommandError.OrderNeedsOpenHexForCommander);
                }

                targetUnit = battle.PlayerCommander;
                break;
        }

        if (card.Definition.OrderEffects is not null)
        {
            int selfDamage = 0;
            for (int i = 0; i < card.Definition.OrderEffects.Count; i++)
            {
                EffectSpec eff = card.Definition.OrderEffects[i];
                if (string.Equals(eff.EffectKey, "damage_commander_self", StringComparison.OrdinalIgnoreCase) && eff.Amount > 0)
                {
                    selfDamage += eff.Amount;
                }
            }

            if (selfDamage >= battle.PlayerCommander.CurrentHp)
            {
                return CardPlayOutcome.Fail(BattleCommandError.CommanderHpTooLow);
            }
        }

        if (!TrySpendCardCosts(battle, cost, starCost))
        {
            return CardPlayOutcome.Fail(BattleCommandError.InsufficientEnergyOrStars);
        }

        if (card.Definition.OrderEffects is not null)
        {
            var ctx = new EffectExecutionContext(
                Battle: battle,
                SourceUnit: battle.PlayerCommander,
                SourceFaction: Faction.Player,
                PrimaryTarget: targetUnit,
                TargetHex: targetHex,
                IsAbilityEffect: true,
                SourceHex: card.Definition.TargetRule == CardTargetRule.AnyHex ? targetHex : null,
                XValue: xValue);

            _effects.ExecuteEffects(card.Definition.OrderEffects, ctx);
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

    private static Unit? ResolveTargetUnit(BattleAggregate battle, HexCoord? hex, Faction? requiredFaction)
    {
        if (!hex.HasValue)
        {
            return null;
        }

        UnitId? occ = battle.Grid.GetOccupant(hex.Value);
        if (!occ.HasValue)
        {
            return null;
        }

        Unit? unit = battle.GetUnit(occ.Value);
        if (unit is null || !unit.IsAlive)
        {
            return null;
        }

        if (requiredFaction.HasValue && unit.Faction != requiredFaction.Value)
        {
            return null;
        }

        return unit;
    }
}
