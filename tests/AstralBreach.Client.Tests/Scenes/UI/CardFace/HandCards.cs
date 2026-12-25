using AstralBreach.Domain.Content;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CardFace;

/// <summary>
/// Cards in the hand, built from the board's test card: a common "Test Card" costing 1 Energy the player has, with
/// nothing carried. A test states what it changes from it.
/// </summary>
internal static class HandCards
{
    /// <summary>A card of <paramref name="cardType"/> that targets by <paramref name="targetRule"/>.</summary>
    public static CardSnapshot Of(CardType cardType, CardTargetRule targetRule = CardTargetRule.None) =>
        TestBattle.Card(cardType, targetRule);

    /// <summary><paramref name="card"/> when the player lacks the Energy for it.</summary>
    public static CardSnapshot ShortOfEnergy(this CardSnapshot card) =>
        card with
        {
            Cost = card.Cost with
            {
                HasEnoughEnergy = false,
                Refusal = card.Cost.Energy.IsXCost ? BattleCommandError.XCostNeedsEnergy : BattleCommandError.NotEnoughEnergy
            }
        };

    /// <summary><paramref name="card"/> costing <paramref name="energy"/>.</summary>
    public static CardSnapshot Costing(this CardSnapshot card, EnergyCostSnapshot energy) =>
        card with { Cost = card.Cost with { Energy = energy } };

    /// <summary><paramref name="card"/> costing <paramref name="stars"/> Stars as well, which the player has or lacks as <paramref name="hasEnough"/> says.</summary>
    public static CardSnapshot CostingStars(this CardSnapshot card, int stars, bool hasEnough) =>
        card with
        {
            Cost = card.Cost with
            {
                EmberCost = stars,
                HasEnoughEmbers = hasEnough,
                Refusal = card.Cost.Refusal != BattleCommandError.None
                    ? card.Cost.Refusal
                    : hasEnough
                        ? BattleCommandError.None
                        : BattleCommandError.NotEnoughEmber
            }
        };

    /// <summary><paramref name="card"/> once it breaks when played.</summary>
    public static CardSnapshot Fractured(this CardSnapshot card) => card with { IsFractured = true };

    /// <summary><paramref name="card"/> as a hero.</summary>
    public static CardSnapshot AsHero(this CardSnapshot card) =>
        card with { Profile = card.Profile with { IsHero = true } };

    /// <summary><paramref name="card"/> described as <paramref name="description"/>.</summary>
    public static CardSnapshot Described(this CardSnapshot card, string description) =>
        card with { Profile = card.Profile with { Description = description } };

    /// <summary><paramref name="card"/> deploying a legendary hero.</summary>
    public static CardSnapshot AsLegendaryHero(this CardSnapshot card) =>
        card with { Payload = card.Payload with { IsLegendaryHero = true } };

    /// <summary><paramref name="card"/> while its unit reforms.</summary>
    public static CardSnapshot Reforming(this CardSnapshot card) =>
        card with { Payload = card.Payload with { IsReforming = true } };

    /// <summary><paramref name="card"/> fitting the <paramref name="slotCategory"/> slot.</summary>
    public static CardSnapshot InSlot(this CardSnapshot card, ArmamentSlot slotCategory) =>
        card with { Payload = card.Payload with { AugmentSlot = slotCategory } };

    /// <summary><paramref name="card"/> granting <paramref name="stars"/> Stars when played.</summary>
    public static CardSnapshot GrantingStars(this CardSnapshot card, int stars) =>
        card with { Payload = card.Payload with { EmbersGranted = stars } };

    /// <summary><paramref name="card"/> at <paramref name="upgradeLevel"/>.</summary>
    public static CardSnapshot UpgradedTo(this CardSnapshot card, int upgradeLevel) =>
        card with { Loadout = card.Loadout with { UpgradeLevel = upgradeLevel } };

    /// <summary><paramref name="card"/> carrying <paramref name="gearCount"/> items and the enchantment named <paramref name="enchantment"/>, if any.</summary>
    public static CardSnapshot Carrying(this CardSnapshot card, int gearCount, string? enchantment) => card with
    {
        Loadout = card.Loadout with
        {
            EnchantmentName = enchantment,
            EquippedItemIds = [.. Enumerable.Range(1, gearCount).Select(i => new ItemDefId($"item_test_{i}"))]
        }
    };
}
