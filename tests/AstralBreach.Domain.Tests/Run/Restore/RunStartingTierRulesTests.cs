using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// The rule in RunStartingTierRules, for each place a run holds a card's starting tier: the card rules throw on any
/// tier outside <see cref="PromotionTiers.Base"/> to <see cref="PromotionTiers.Apex"/>, so the restore refuses one
/// before the content check or card rules see it.
/// </summary>
public sealed class RunStartingTierRulesTests
{
    private static readonly ImmutableArray<(string Name, string Holder, Func<int, RunMemento> AtTier)> Holders =
    [
        ("deck card", $"deck card {RunCardId.First}", static tier => RestoreFixture.StartedWithFirstCard(card => card with { StartingTier = tier })),
        ("reward card choice", "reward card choice 1", static tier => RestoreFixture.AtReward(reward => reward with
        {
            CardDraft = reward.CardDraft with { StartingTiers = [reward.CardDraft.StartingTiers[0], tier, .. reward.CardDraft.StartingTiers.Skip(2)] }
        })),
        ("Void Market card offer", "Void Market card offer 0", static tier => RestoreFixture.AtShop(shop => shop with
        {
            Cards = [shop.Cards[0] with { StartingTier = tier }, .. shop.Cards.Skip(1)]
        })),
        ("armory requisition card", "armory requisition card 0", static tier => RestoreFixture.AtArmory().WithRoom(room => room with
        {
            Stops = room.Stops with
            {
                Armory = RestoreFixture.Armory with { RequisitionStartingTiers = [tier, .. RestoreFixture.Armory.RequisitionStartingTiers.Skip(1)] }
            }
        }))
    ];

    public static TheoryData<string, int> Cases()
    {
        var cases = new TheoryData<string, int>();
        foreach ((string name, _, _) in Holders)
        {
            cases.Add(name, PromotionTiers.Base - 1);
            cases.Add(name, PromotionTiers.PastApex);
        }

        return cases;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void TheRestoreRefusesACardAtAStartingTierTheCardRulesDoNotHave(string holderName, int tier)
    {
        (_, string holder, Func<int, RunMemento> atTier) = Holders.Single(h => h.Name == holderName);

        RestoreCase.OnMap(
            holderName,
            $"Saved {holder} is at starting tier {tier}; valid tiers are {PromotionTiers.Base} to {PromotionTiers.Apex}.",
            () => atTier(tier)).AssertRefused();
    }

    /// <summary>
    /// A save that is both damaged (out-of-range starting tier) and out of date (unknown card ID) must be reported as
    /// damaged (<see cref="UnreachableStateException"/>), not as unknown content.
    /// </summary>
    [Fact]
    public void OutOfRangeStartingTierIsReportedAsDamagedEvenWhenTheCardIdIsUnknown()
    {
        RunMemento damagedAndOutOfDate = RestoreFixture.StartedWithFirstCard(
            static card => card with { CardDefId = new CardDefId("card_removed"), StartingTier = PromotionTiers.PastApex });

        UnreachableStateException error = Assert.Throws<UnreachableStateException>(
            () => RestoreFixture.Restore(damagedAndOutOfDate, RestoreFixture.Map));

        Assert.Contains($"Saved deck card {RunCardId.First} is at starting tier {PromotionTiers.PastApex};", error.Message, StringComparison.Ordinal);
    }
}
