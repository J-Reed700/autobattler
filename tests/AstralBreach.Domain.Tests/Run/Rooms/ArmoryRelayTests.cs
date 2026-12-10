using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>The armory relay of an act-two map, entered after its treasure vault's salvage cache is claimed.</summary>
public sealed class ArmoryRelayTests
{
    private readonly RunAggregate _run = VaultAndArmoryRun.Start();

    public ArmoryRelayTests()
    {
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, _run.ClaimVaultSalvageCache());
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(2)));
    }

    [Fact]
    public void EnteringAnArmoryOpensItWithGearAndRequisitionCardsOffered()
    {
        Assert.Equal(RunPhase.ArmoryRelay, _run.Phase);
        Assert.NotNull(_run.ActiveArmory);
        Assert.NotEmpty(_run.ActiveArmory!.GearChoices);
        Assert.NotEmpty(_run.ActiveArmory.RequisitionCards);
    }

    [Fact]
    public void AnActTwoArmoryRequisitionsCardsUpgradedOneLevel()
    {
        Assert.Equal(1, _run.ActiveArmory!.RequisitionUpgradeLevel); // Act 2 Armory offers +1 cards
    }

    [Fact]
    public void ARequisitionedCardJoinsTheDeckAtItsOfferedStartingTier()
    {
        CardDefId requisitioned = _run.ActiveArmory!.RequisitionCards[0];
        int expectedTier = _run.ActiveArmory.StartingTier(0);

        Assert.Equal(RunOperationError.None, _run.ClaimArmoryCard(requisitioned));

        RunCardEntry joined = _run.Deck[^1];
        Assert.Equal(requisitioned, joined.CardDefId);
        Assert.Equal(expectedTier, joined.StartingTier);
    }

    [Fact]
    public void ReplicatingADeckCardAddsACopyAndLeavesTheArmory()
    {
        int deckBefore = _run.Deck.Count;
        RunCardEntry cardToCopy = _run.Deck[0];

        Assert.Equal(RunOperationError.None, _run.ReplicateDeckCardAtArmory(cardToCopy.RunCardId));
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
        Assert.Equal(deckBefore + 1, _run.Deck.Count);
        Assert.Equal(cardToCopy.CardDefId, _run.Deck[^1].CardDefId);
    }

    [Fact]
    public void ActOneArmoryNeverPromotesAndLaterActsRollPromotedAndApexUnitCards()
    {
        var commander = VanguardWorld.Commander();
        ActMap act1Map = TestMaps.Linear(actNumber: 1, (MapNodeType.ArmoryRelay, null, null));
        ActMap act2Map = TestMaps.Linear(actNumber: 2, (MapNodeType.ArmoryRelay, null, null));
        ActMap act5Map = TestMaps.Linear(actNumber: RunActs.Total, (MapNodeType.ArmoryRelay, null, null));
        TestContent act1Content = VanguardWorld.Content(commander, act1Map);
        TestContent act2Content = VanguardWorld.Content(commander, act2Map);
        TestContent act5Content = VanguardWorld.Content(commander, act5Map);
        bool sawAct2Promoted = false;
        bool sawAct5Apex = false;

        for (ulong seed = 1; seed <= 120; seed++)
        {
            ArmoryRelayState a1 = OpenArmory(commander, act1Map, act1Content, seed);
            Assert.All(a1.RequisitionStartingTiers, static tier => Assert.Equal(PromotionTiers.Base, tier));

            ArmoryRelayState a2 = OpenArmory(commander, act2Map, act2Content, seed);
            for (int i = 0; i < a2.RequisitionCards.Count; i++)
            {
                if (PromotionTiers.IsPromoted(a2.StartingTier(i)))
                {
                    Assert.Equal(CardType.Unit, act2Content.Cards[a2.RequisitionCards[i]].Play.CardType);
                    sawAct2Promoted = true;
                }
            }

            ArmoryRelayState a5 = OpenArmory(commander, act5Map, act5Content, seed);
            if (a5.RequisitionStartingTiers.Any(PromotionTiers.IsApexTier))
            {
                sawAct5Apex = true;
            }
        }

        Assert.True(sawAct2Promoted, "Act 2 Armory should roll promoted Unit cards.");
        Assert.True(sawAct5Apex, "Act 5 Armory should roll Apex Unit cards.");
    }

    [Fact]
    public void ClaimingAPromotedArmoryCardPreservesItsPromotedStartingTier()
    {
        var commander = VanguardWorld.Commander();
        ActMap act5Map = TestMaps.Linear(actNumber: RunActs.Total, (MapNodeType.ArmoryRelay, null, null));
        TestContent content = VanguardWorld.Content(commander, act5Map);

        for (ulong seed = 1; seed <= 120; seed++)
        {
            RunAggregate run = TestRuns.Start(commander, act5Map, seed, content);
            Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
            ArmoryRelayState armory = run.ActiveArmory!;
            int promotedIndex = Enumerable.Range(0, armory.RequisitionCards.Count)
                .FirstOrDefault(i => PromotionTiers.IsPromoted(armory.StartingTier(i)), -1);
            if (promotedIndex < 0)
            {
                continue;
            }

            CardDefId cardId = armory.RequisitionCards[promotedIndex];
            int expectedTier = armory.StartingTier(promotedIndex);
            Assert.Equal(RunOperationError.None, run.ClaimArmoryCard(cardId));
            Assert.Equal(expectedTier, run.Deck[^1].StartingTier);
            return;
        }

        Assert.Fail("Expected at least one promoted Armory requisition card in Act 5.");
    }

    private static ArmoryRelayState OpenArmory(
        AstralBreach.Domain.Content.CommanderDefinition commander,
        ActMap map,
        TestContent content,
        ulong seed)
    {
        RunAggregate run = TestRuns.Start(commander, map, seed, content);
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        return run.ActiveArmory!;
    }
}
