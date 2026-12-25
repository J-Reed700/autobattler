using AstralBreach.Application.Services;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class DraftRunTests
{
    [Fact]
    public void TheRunKeepsItsOwnCopyOfTheDeckAndRelicsItIsGiven()
    {
        List<BattleDeckCard> deck = [BattleDeckCard.Unmodified(new CardDefId("a"))];
        List<RelicDefId> relics = [new RelicDefId("r")];
        var run = new DraftRun(deck, relics, maxHp: 100);

        deck.Add(BattleDeckCard.Unmodified(new CardDefId("b")));
        relics.Clear();
        run.AddCard(new CardDefId("c"), upgradeLevel: 0, PromotionTiers.Veteran);

        Assert.Equal(["a", "c"], run.Deck.Select(c => c.CardId.Value));
        Assert.Equal(PromotionTiers.Veteran, run.Deck[^1].StartingTier);
        Assert.Equal(["r"], run.Relics.Select(r => r.Value));
    }

    [Fact]
    public void ARunStartsAtFullHp()
    {
        var run = new DraftRun([], [], maxHp: 80);

        Assert.Equal(80, run.CurrentHp);
        Assert.Equal(80, run.MaxHp);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(100)]
    public void AWonFightLeavesTheHpItWasWonWith(int hpLeft)
    {
        var run = new DraftRun([], [], maxHp: 100);

        run.Record(Fight(won: true, hpLeft));

        Assert.Equal(hpLeft, run.CurrentHp);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(101)]
    public void AWonFightWithHpOutsideOneToBattleMaxThrows(int hpLeft)
    {
        var run = new DraftRun([], [], maxHp: 100);

        Assert.Throws<ArgumentOutOfRangeException>(() => run.Record(Fight(won: true, hpLeft)));
    }

    [Fact]
    public void AWonFightWithTemporaryMaxHpBonusCarriesAtMostRunMaxHp()
    {
        var run = new DraftRun([], [], maxHp: 82);

        run.Record(RealBattle.Outcome(won: true, hpLeft: 83, maxHp: 100, hpLeftPercent: 83, pulses: 5));

        Assert.Equal(82, run.CurrentHp);
    }

    [Fact]
    public void AWonFightDoesNotHealTheRunToFull()
    {
        var run = new DraftRun([], [], maxHp: 100);

        run.Record(Fight(won: true, hpLeft: 10));
        run.Record(Fight(won: true, hpLeft: 20));

        Assert.Equal(20, run.CurrentHp);
    }

    [Fact]
    public void ALostFightCountsAsFoughtButNotClearedAndLeavesTheHpAlone()
    {
        var run = new DraftRun([], [], maxHp: 100);
        run.Record(Fight(won: true, hpLeft: 40));

        run.Record(Fight(won: false, hpLeft: 0));
        DraftTrialOutcome outcome = run.ToOutcome();

        Assert.Equal(40, run.CurrentHp);
        Assert.Equal(1, outcome.FightsCleared);
        Assert.Equal(2, outcome.FightsSimulated);
    }

    [Fact]
    public void EveryFightAddsItsUnattributedDotToTheRunWhetherWonOrNot()
    {
        var run = new DraftRun([], [], maxHp: 100);

        run.Record(Fight(won: true, hpLeft: 40));
        run.Record(Fight(won: false, hpLeft: 0));

        Assert.Equal(2 * RealBattle.Fought().Telemetry.UnattributedStatusDamage, run.ToOutcome().TotalUnattributedDot);
    }

    [Fact]
    public void ARunThatClearedTheWholeCampaignEndsWithItsHpAsAPercentOfMax()
    {
        var run = new DraftRun([], [], maxHp: 80);

        for (int fight = 0; fight < DraftCampaign.Fights.Length; fight++)
        {
            run.Record(Fight(won: true, hpLeft: 20));
        }

        Assert.Equal(25.0, run.ToOutcome().FinalHpPercent);
    }

    [Fact]
    public void ARunThatFellShortOfTheWholeCampaignEndsWithNoHpPercent()
    {
        var run = new DraftRun([], [], maxHp: 80);

        for (int fight = 0; fight < DraftCampaign.Fights.Length - 1; fight++)
        {
            run.Record(Fight(won: true, hpLeft: 20));
        }

        Assert.Equal(0.0, run.ToOutcome().FinalHpPercent);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void NonPositiveMaxHpIsRefused(int maxHp)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DraftRun([], [], maxHp));
    }

    private static BattleTrialOutcome Fight(bool won, int hpLeft) =>
        RealBattle.Outcome(won, hpLeft, maxHp: 100, hpLeftPercent: hpLeft, pulses: 5);
}
