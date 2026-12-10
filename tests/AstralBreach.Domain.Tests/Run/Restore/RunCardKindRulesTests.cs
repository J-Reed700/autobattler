using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// One case per clause in RunCardKindRules: only cards that take gear carry it, only Unit cards start above the base
/// tier, and spoils never offer starter cards.
/// The geared unit card on <see cref="RestoreFixture.OnTheBoss"/> is the accepted side of the gear clauses.
/// </summary>
public sealed class RunCardKindRulesTests
{
    private static readonly ImmutableArray<RestoreCase> Cases =
    [
        RestoreCase.OnMap("Order card carrying items", $"Saved deck card {FirstOrderCard} carries items, but Order cards can't.",
            static () => WithFirstOrderCard(static card => card with { EquippedItemIds = [RestoreContent.Item] })),
        RestoreCase.OnMap("Order card enchanted", $"Saved deck card {FirstOrderCard} is enchanted, but Order cards can't be.",
            static () => WithFirstOrderCard(static card => card with { EnchantmentId = RestoreContent.Enchantment })),
        RestoreCase.OnMap("Order card ascended", $"Saved deck card {FirstOrderCard} is at starting tier {PromotionTiers.Veteran}, but Order cards can't ascend.",
            static () => WithFirstOrderCard(static card => card with { StartingTier = PromotionTiers.Veteran })),
        RestoreCase.OnMap("reward choice an Order that ascended", $"Saved reward card choice 0 is at starting tier {PromotionTiers.Veteran}, but Order cards can't ascend.",
            static () => RestoreFixture.AtReward(static reward => reward with { CardDraft = reward.CardDraft with { Choices = [new CardDefId("card_volley"), .. reward.CardDraft.Choices.Skip(1)], StartingTiers = [PromotionTiers.Veteran, .. reward.CardDraft.StartingTiers.Skip(1)] } })),
        RestoreCase.OnMap("Void Market card offer a Banner that ascended", $"Saved Void Market card offer 0 is at starting tier {PromotionTiers.Veteran}, but Banner cards can't ascend.",
            static () => RestoreFixture.AtShop(static shop => shop with { Cards = [shop.Cards[0] with { CardDefId = new CardDefId("card_standard"), StartingTier = PromotionTiers.Veteran }, .. shop.Cards.Skip(1)] })),
        RestoreCase.OnMap("armory requisition an Order that ascended", $"Saved armory requisition card 0 is at starting tier {PromotionTiers.Veteran}, but Order cards can't ascend.",
            static () => RestoreFixture.AtArmory().WithRoom(static room => room with
            {
                Stops = room.Stops with
                {
                    Armory = RestoreFixture.Armory with
                    {
                        RequisitionCards = [new CardDefId("card_volley"), .. RestoreFixture.Armory.RequisitionCards.Skip(1)],
                        RequisitionStartingTiers = [PromotionTiers.Veteran, .. RestoreFixture.Armory.RequisitionStartingTiers.Skip(1)]
                    }
                }
            })),
        RestoreCase.OnMap("starter card as a reward choice", $"Saved reward card choice {RestoreContent.StarterUnit} is a starter card, which spoils never offer.",
            static () => RestoreFixture.AtReward(static reward => reward with { CardDraft = reward.CardDraft with { Choices = [RestoreContent.StarterUnit, .. reward.CardDraft.Choices.Skip(1)] } })),
        RestoreCase.OnMap("starter card as an armory requisition", $"Saved armory requisition card {RestoreContent.StarterUnit} is a starter card, which spoils never offer.",
            static () => RestoreFixture.AtArmory().WithRoom(static room => room with { Stops = room.Stops with { Armory = RestoreFixture.Armory with { RequisitionCards = [RestoreContent.StarterUnit, .. RestoreFixture.Armory.RequisitionCards.Skip(1)] } } })),
        RestoreCase.OnMap("starter card in Void Market shop", $"Saved Void Market card offer {RestoreContent.StarterUnit} is a starter card, which spoils never offer.",
            static () => RestoreFixture.AtShop(static shop => shop with { Cards = [shop.Cards[0] with { CardDefId = RestoreContent.StarterUnit }, .. shop.Cards.Skip(1)] }))
    ];

    /// <summary>The run-card ID of the first Order card in the started run's deck.</summary>
    private static RunCardId FirstOrderCard => RestoreFixture.Started().Deck.Cards.First(static card => card.CardDefId == RestoreContent.StarterOrder).RunCardId;

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesAStateNoRunReaches(string caseName) => Cases.Single(c => c.Name == caseName).AssertRefused();

    private static RunMemento WithFirstOrderCard(Func<RunCardEntry, RunCardEntry> change) => RestoreFixture.Started()
        .WithDeck(deck => deck with { Cards = [.. deck.Cards.Select(card => card.RunCardId == FirstOrderCard ? change(card) : card)] });
}
