using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Battle;

public readonly record struct CardPlayOutcome(bool Success, string? ErrorMessage = null, bool WasPromotion = false, UnitId? AffectedUnitId = null)
{
    public static CardPlayOutcome Ok(UnitId? affectedUnitId = null, bool wasPromotion = false) =>
        new(true, null, wasPromotion, affectedUnitId);

    public static CardPlayOutcome Fail(string error) => new(false, error);
}

public interface ICardPlayService
{
    CardPlayOutcome PlayCard(BattleAggregate battle, CardInstanceId cardId, HexCoord? targetHex);
}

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
            return CardPlayOutcome.Fail("Battle has already ended.");
        }

        CardInstance? card = battle.Deck.FindInHand(cardId);
        if (card is null)
        {
            return CardPlayOutcome.Fail($"Card {cardId} is not in hand.");
        }

        int cost;
        int xValue = 0;
        if (card.Definition.IsXCost)
        {
            int spentX = (int)Math.Floor(battle.Energy + 1e-9);
            int effectiveX = spentX + card.UpgradeLevel;
            if (effectiveX <= 0)
            {
                return CardPlayOutcome.Fail("X-Cost card requires at least 1 Energy.");
            }

            cost = spentX;
            xValue = effectiveX;
        }
        else
        {
            cost = card.EffectiveCost;
            if (battle.Energy + 1e-9 < cost)
            {
                return CardPlayOutcome.Fail($"Not enough Energy (need {cost}, have {battle.Energy:F1}).");
            }
        }

        int starCost = Math.Max(0, card.Definition.StarCost);
        if (starCost > battle.Stars)
        {
            return CardPlayOutcome.Fail($"Not enough Stars (need {starCost}, have {battle.Stars}).");
        }

        CardPlayOutcome outcome = card.Definition.CardType switch
        {
            CardType.Unit => ResolveUnitCard(battle, card, targetHex, cost, starCost),
            CardType.Banner => ResolveBannerCard(battle, card, targetHex, cost, starCost),
            CardType.Augment => ResolveAugmentCard(battle, card, targetHex, cost, starCost),
            CardType.Order => ResolveOrderCard(battle, card, targetHex, cost, starCost, xValue),
            _ => CardPlayOutcome.Fail($"Unsupported card type: {card.Definition.CardType}.")
        };

        if (outcome.Success && card.Definition.StarsGranted > 0)
        {
            battle.AddStars(card.Definition.StarsGranted);
        }

        return outcome;
    }

    private static bool TrySpendCardCosts(BattleAggregate battle, int energyCost, int starCost)
    {
        if (energyCost < 0 || battle.Energy + 1e-9 < energyCost || starCost < 0 || battle.Stars < starCost)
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
            return CardPlayOutcome.Fail("Unit card requires a target hex and unit definition.");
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
                    return CardPlayOutcome.Fail("Insufficient Energy or Stars.");
                }

                battle.PromoteUnit(existing.Id);
                battle.Deck.MoveFromHandToExhausted(card.Id);
                return CardPlayOutcome.Ok(existing.Id, wasPromotion: true);
            }

            return CardPlayOutcome.Fail("Target hex is occupied by a non-matching unit.");
        }

        if (!battle.IsValidPlayerDeployHex(hex))
        {
            return CardPlayOutcome.Fail($"Hex {hex} is outside your valid deployment zone.");
        }

        if (!TrySpendCardCosts(battle, cost, starCost))
        {
            return CardPlayOutcome.Fail("Insufficient Energy or Stars.");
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
            return CardPlayOutcome.Fail("Failed to deploy unit on hex.");
        }

        battle.Deck.MoveFromHandToDeployed(card.Id, deployed.Id);
        return CardPlayOutcome.Ok(deployed.Id);
    }

    private static CardPlayOutcome ResolveBannerCard(BattleAggregate battle, CardInstance card, HexCoord? targetHex, int cost, int starCost)
    {
        if (!card.Definition.DeployUnitDefId.HasValue || !targetHex.HasValue)
        {
            return CardPlayOutcome.Fail("Banner card requires an open target hex.");
        }

        HexCoord hex = targetHex.Value;
        if (!battle.IsValidPlayerDeployHex(hex))
        {
            return CardPlayOutcome.Fail($"Hex {hex} is not a valid open deployment hex.");
        }

        if (!TrySpendCardCosts(battle, cost, starCost))
        {
            return CardPlayOutcome.Fail("Insufficient Energy or Stars.");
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
            return CardPlayOutcome.Fail("Failed to deploy banner.");
        }

        battle.Deck.MoveFromHandToDeployed(card.Id, banner.Id);
        return CardPlayOutcome.Ok(banner.Id);
    }

    private static CardPlayOutcome ResolveAugmentCard(BattleAggregate battle, CardInstance card, HexCoord? targetHex, int cost, int starCost)
    {
        if (!card.Definition.AugmentDefId.HasValue || !targetHex.HasValue)
        {
            return CardPlayOutcome.Fail("Augment card requires a target allied unit.");
        }

        UnitId? occ = battle.Grid.GetOccupant(targetHex.Value);
        Unit? target = occ.HasValue ? battle.GetUnit(occ.Value) : null;
        if (target is null || !target.IsAlive || target.Faction != Faction.Player)
        {
            return CardPlayOutcome.Fail("Augment must target a living allied unit.");
        }

        if (!TrySpendCardCosts(battle, cost, starCost))
        {
            return CardPlayOutcome.Fail("Insufficient Energy or Stars.");
        }

        if (!battle.AttachAugment(target.Id, card.Definition.AugmentDefId.Value))
        {
            return CardPlayOutcome.Fail("Failed to attach augment.");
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
                    return CardPlayOutcome.Fail("Order requires a living allied unit target.");
                }

                if (targetUnit.IsCommander &&
                    card.Definition.OrderEffects is not null &&
                    card.Definition.OrderEffects.Any(e => string.Equals(e.EffectKey, "sacrifice_ally_for_burst", StringComparison.OrdinalIgnoreCase)))
                {
                    return CardPlayOutcome.Fail("Cannot sacrifice your Commander.");
                }

                break;

            case CardTargetRule.AnyEnemy:
                targetUnit = ResolveTargetUnit(battle, targetHex, Faction.Enemy);
                if (targetUnit is null)
                {
                    return CardPlayOutcome.Fail("Order requires a living enemy unit target.");
                }

                break;

            case CardTargetRule.AnyUnit:
                targetUnit = ResolveTargetUnit(battle, targetHex, null);
                if (targetUnit is null)
                {
                    return CardPlayOutcome.Fail("Order requires a living unit target.");
                }

                break;

            case CardTargetRule.AnyHex:
                if (!targetHex.HasValue || !battle.Grid.IsInBounds(targetHex.Value))
                {
                    return CardPlayOutcome.Fail("Order requires a valid hex on the board.");
                }

                break;

            case CardTargetRule.OpenHexForCommander:
                if (!targetHex.HasValue || !battle.Grid.IsInBounds(targetHex.Value) || battle.Grid.IsOccupied(targetHex.Value))
                {
                    return CardPlayOutcome.Fail("Order requires an open hex to blink the Commander.");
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
                return CardPlayOutcome.Fail("Commander HP too low to pay self-damage cost.");
            }
        }

        if (!TrySpendCardCosts(battle, cost, starCost))
        {
            return CardPlayOutcome.Fail("Insufficient Energy or Stars.");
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
