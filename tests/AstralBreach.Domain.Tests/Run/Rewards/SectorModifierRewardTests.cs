using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Rewards;

/// <summary>
/// What the sector modifiers of an act-two map change in their rewards: an Overclocked elite allows both major spoils,
/// and the skirmish after it, under Flux Surge, drops only upgraded cards.
/// </summary>
public sealed class SectorModifierRewardTests
{
    private readonly MapNodeId _apexNode = new(1);
    private readonly MapNodeId _surgeNode = new(2);
    private readonly RunAggregate _run;

    public SectorModifierRewardTests()
    {
        CommanderDefinition commander = VanguardWorld.Commander();
        var item = new ItemDefinition(new ItemDefId("item_mythic"), "Apex Core", "Mythic", ItemRarity.Mythic, new StatModifier { Attack = 8 });
        var apex = new MapNode(_apexNode, new MapNodePlacement(0, 0), MapNodeType.Elite, new EncounterDefId("enc_elite"), null, [_surgeNode], SectorModifier.Overclocked);
        var surge = new MapNode(_surgeNode, new MapNodePlacement(1, 0), MapNodeType.Skirmish, new EncounterDefId("enc_skirm"), null, [new MapNodeId(3)], SectorModifier.FluxSurge);
        var boss = new MapNode(new MapNodeId(3), new MapNodePlacement(2, 0), MapNodeType.Boss, new EncounterDefId("enc_boss"), null, []);
        var map = new ActMap(2, 3, 1, [apex, surge, boss], boss.Id);
        TestContent content = VanguardWorld.Content(commander, map) with { Items = new Dictionary<ItemDefId, ItemDefinition> { [item.Id] = item } };
        _run = Start(commander, map, 0x5151UL, content);
        Assert.Equal(RunOperationError.None, _run.SelectNode(_apexNode));
        Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 90, NoCosmetics));
    }

    [Fact]
    public void AnOverclockedEliteAllowsClaimingBothMajorSpoils()
    {
        // Apex Elite: allows claiming BOTH Relic and Gear.
        Assert.NotNull(_run.PendingReward);
        Assert.True(_run.PendingReward!.MajorSpoils.AllowBoth);
        Assert.Equal(RunOperationError.None, _run.ClaimRewardRelic());
        Assert.Equal(RunOperationError.None, _run.ClaimRewardItem());
        Assert.Equal(RunOperationError.None, _run.FinishRewardAndReturnToMap());
    }

    [Fact]
    public void AnOverclockedEliteAllowsClaimingTheGearBeforeTheRelic()
    {
        Assert.Equal(RunOperationError.None, _run.ClaimRewardItem());
        Assert.Equal(RunOperationError.None, _run.ClaimRewardRelic());
        Assert.Equal(RunOperationError.None, _run.FinishRewardAndReturnToMap());
    }

    [Fact]
    public void AFluxSurgeSkirmishOffersEveryRewardCardPreUpgraded()
    {
        // Flux Surge: guarantees all reward cards drop pre-upgraded (+1).
        WinTheSurgeSkirmishAfterTheApexElite();

        Assert.NotNull(_run.PendingReward?.CardDraft.UpgradeLevels);
        Assert.All(_run.PendingReward!.CardDraft.UpgradeLevels!, static lvl => Assert.Equal(1, lvl));
    }

    [Fact]
    public void AFluxSurgeRewardCardEntersTheDeckUpgraded()
    {
        WinTheSurgeSkirmishAfterTheApexElite();

        CardDefId picked = _run.PendingReward!.CardDraft.Choices[0];
        Assert.Equal(RunOperationError.None, _run.ClaimRewardCard(picked));
        Assert.Equal(1, _run.Deck[^1].UpgradeLevel);
    }

    /// <summary>Claims both spoils of the elite, returns to the map and wins the skirmish whose sector is Flux Surge.</summary>
    private void WinTheSurgeSkirmishAfterTheApexElite()
    {
        Assert.Equal(RunOperationError.None, _run.ClaimRewardRelic());
        Assert.Equal(RunOperationError.None, _run.ClaimRewardItem());
        Assert.Equal(RunOperationError.None, _run.FinishRewardAndReturnToMap());
        Assert.Equal(RunOperationError.None, _run.SelectNode(_surgeNode));
        Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 85, NoCosmetics));
    }
}
