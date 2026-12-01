using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Transitions;

/// <summary>The transition a run opens when it wins an act's boss: what it pays and heals, and the relic it offers.</summary>
public sealed class ActTransitionTests
{
    private readonly RunAggregate _run = CampaignRun.StartAtFirstTransition();

    [Fact]
    public void AnActOneBossVictoryOpensTheActTransitionPhase()
    {
        Assert.Equal(RunPhase.ActTransition, _run.Phase);
        Assert.Equal(110, _run.MaxHp);
        Assert.Equal(85, _run.CurrentHp); // 30 + 50% of 110 (55) = 85
        Assert.Equal(80 + BattleSalvage.BossReward, _run.Salvage);
    }

    [Fact]
    public void TheTransitionRecordsTheActsAndWhatItPaidAndHealed()
    {
        ActTransitionState? transition1 = _run.PendingActTransition;

        Assert.NotNull(transition1);
        Assert.Equal(1, transition1!.CompletedActNumber);
        Assert.Equal(2, transition1.NextActNumber);
        Assert.Equal(BattleSalvage.BossReward, transition1.Awards.SalvageAwarded);
        Assert.Equal(55, transition1.Awards.HpRestored);
        Assert.Equal(10, transition1.Awards.MaxHpBonus);
    }

    [Fact]
    public void TheTransitionOffersThreeRelicsUnclaimed()
    {
        ActTransitionState transition1 = _run.PendingActTransition!;

        Assert.Equal(3, transition1.RelicChoices.Count);
        Assert.Null(transition1.ClaimedRelicId);
    }

    [Fact]
    public void TheTransitionOffersBossRelicsFirstAndNeverTheStartingRelic()
    {
        // Boss relics prioritized first, then Rare, never offering starter/owned relics.
        ActTransitionState transition1 = _run.PendingActTransition!;

        Assert.Contains(VanguardWorld.BossRelic1Id, transition1.RelicChoices);
        Assert.Contains(VanguardWorld.BossRelic2Id, transition1.RelicChoices);
        Assert.DoesNotContain(VanguardWorld.StartingRelicId, transition1.RelicChoices);
    }

    [Fact]
    public void ARelicTheTransitionDidNotOfferCannotBeClaimed()
    {
        Assert.Equal(RunOperationError.RelicNotOffered, _run.ClaimActTransitionRelic(new RelicDefId("nonexistent")));
    }

    [Fact]
    public void AnOfferedRelicIsClaimedIntoTheRunsRelics()
    {
        ActTransitionState transition1 = _run.PendingActTransition!;
        RelicDefId chosenBossRelic = transition1.RelicChoices[0];

        Assert.Equal(RunOperationError.None, _run.ClaimActTransitionRelic(chosenBossRelic));
        Assert.Contains(chosenBossRelic, _run.Relics);
        Assert.Equal(chosenBossRelic, _run.PendingActTransition!.ClaimedRelicId);
    }

    [Fact]
    public void OnlyOneRelicCanBeClaimedFromATransition()
    {
        ActTransitionState transition1 = _run.PendingActTransition!;
        Assert.Equal(RunOperationError.None, _run.ClaimActTransitionRelic(transition1.RelicChoices[0]));

        Assert.Equal(RunOperationError.RelicAlreadyClaimed, _run.ClaimActTransitionRelic(transition1.RelicChoices[1]));
    }
}
