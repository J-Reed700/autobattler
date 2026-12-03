using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Reward;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Reward;

public sealed class RewardTextTests
{
    [Fact]
    public void TheSummaryTellsTheSalvageWonAndWhereTheRunStands()
    {
        RunSnapshot run = TestRuns.Start(ShippedContent.Catalog).GetSnapshot();
        run = run with
        {
            Inventory = run.Inventory with { Salvage = 140 },
            Commander = run.Commander with { CurrentHp = 61, MaxHp = 80 }
        };
        var reward = new BattleRewardSnapshot(
            SalvageReward: 25,
            CardChoices: [],
            CardClaimed: false,
            new MajorSpoilsSnapshot(Relic: null, Item: null, AllowBoth: false, MajorSpoilsOffer.AtMostOne, Settled: true),
            Cosmetic: null);

        Assert.Equal(
            "Salvage +25 ◈ (Total 140 ◈)  ·  Commander HP 61/80  ·  Fractured Champions repaired.",
            RewardText.Summary(reward, run));
    }

    [Fact]
    public void TheDraftTitleSaysWhenTheCardIsAdded()
    {
        Assert.Equal("REQUISITION — CHOOSE 1 CARD TO ADD TO DECK", RewardText.DraftTitle(cardClaimed: false));
        Assert.Equal("REQUISITION COMPLETE — CARD ADDED TO DECK", RewardText.DraftTitle(cardClaimed: true));
    }
}
