using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>
/// Shrine card grants roll act-appropriate upgrade and starting-tier odds and honour drafted-unit upgrade relics; pure
/// random-upgrade choices are refused when every deck card is already upgraded so players never pay HP or Salvage for a
/// no-op, while combo choices stay selectable.
/// </summary>
public sealed class ShrineCardAndUpgradeTests
{
    private static readonly AnomalyEventDefId CardShrineId = new("evt_card_grant");
    private static readonly AnomalyEventDefId UpgradeShrineId = new("evt_upgrade_guard");
    private static readonly RelicDefId UpgradeUnitsRelicId = new("rel_draft_upgrade");

    [Fact]
    public void LateActShrineCardGrantsRollUpgradedAndPromotedCards()
    {
        CommanderDefinition commander = VanguardWorld.Commander();
        ActMap map = TestMaps.Linear(actNumber: RunActs.Total, (MapNodeType.AnomalyShrine, null, CardShrineId));
        TestContent content = ContentWithEvent(commander, map, CardGrantShrine());
        bool sawUpgraded = false;
        bool sawPromoted = false;

        for (ulong seed = 1; seed <= 80; seed++)
        {
            RunAggregate run = Start(commander, map, seed, content);
            Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
            Assert.Equal(RunOperationError.None, run.ResolveAnomalyChoice(0));
            RunCardEntry granted = run.Deck[^1];
            if (granted.UpgradeLevel > 0)
            {
                sawUpgraded = true;
            }

            if (PromotionTiers.IsPromoted(granted.StartingTier))
            {
                Assert.Equal(CardType.Unit, content.Cards[granted.CardDefId].Play.CardType);
                sawPromoted = true;
            }
        }

        Assert.True(sawUpgraded, "Act 5 shrine card grants should roll upgraded cards.");
        Assert.True(sawPromoted, "Act 5 shrine card grants should roll promoted Unit cards.");
    }

    [Fact]
    public void ActOneShrineCardGrantHonoursDraftedUnitUpgradeRelic()
    {
        var relic = new RelicDefinition(
            UpgradeUnitsRelicId,
            "Draft Upgrader",
            "Upgrades drafted units.",
            Modifiers: new RelicPassiveModifiers(Run: new RelicRunModifiers(UpgradeDraftedUnits: true)),
            FactionTag: FactionTags.Neutral);
        CommanderDefinition commander = VanguardWorld.Commander() with
        {
            StartingKit = VanguardWorld.Commander().StartingKit with { RelicId = UpgradeUnitsRelicId }
        };
        ActMap map = TestMaps.Linear(actNumber: RunActs.First, (MapNodeType.AnomalyShrine, null, CardShrineId));
        TestContent baseContent = ContentWithEvent(commander, map, CardGrantShrine());
        var relics = new Dictionary<RelicDefId, RelicDefinition>(baseContent.Relics) { [UpgradeUnitsRelicId] = relic };
        TestContent content = baseContent with { Relics = relics };
        int unitsGranted = 0;

        for (ulong seed = 1; seed <= 60; seed++)
        {
            RunAggregate run = Start(commander, map, seed, content);
            Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
            Assert.Equal(RunOperationError.None, run.ResolveAnomalyChoice(0));
            RunCardEntry granted = run.Deck[^1];
            if (RunCardKinds.TakesDraftUpgrade(content.Cards[granted.CardDefId].Play.CardType))
            {
                Assert.Equal(CardUpgradeLevel.Upgraded, granted.UpgradeLevel);
                unitsGranted++;
            }
        }

        Assert.True(unitsGranted > 0, "Expected at least one drafted Unit/Banner card from the shrine.");
    }

    [Fact]
    public void PureUpgradeChoiceIsRefusedWhenEveryCardInTheDeckIsAlreadyUpgraded()
    {
        RunAggregate run = FullyUpgradedRunAt(UpgradeShrine());
        int hpBefore = run.CurrentHp;

        IReadOnlyList<ShrineChoiceAvailability> choices = run.OpenShrineChoices();
        Assert.Equal(ShrineChoiceRefusal.CardAlreadyUpgraded, choices[0].Refusal);
        Assert.Null(choices[1].Refusal);

        Assert.Equal(RunOperationError.CardAlreadyUpgraded, run.ResolveAnomalyChoice(0));
        Assert.Equal(RunPhase.AnomalyShrine, run.Phase);
        Assert.Equal(hpBefore, run.CurrentHp);
    }

    [Fact]
    public void ComboUpgradeAndRemoveChoiceRemainsSelectableWhenEveryCardIsAlreadyUpgraded()
    {
        RunAggregate run = FullyUpgradedRunAt(UpgradeShrine());
        int deckBefore = run.Deck.Count;

        Assert.Equal(RunOperationError.None, run.ResolveAnomalyChoice(1));
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.Equal(deckBefore - 1, run.Deck.Count);
    }

    [Fact]
    public void EveryNonUpgradeBenefitKeepsAnUpgradeChoiceSelectableWhenEveryCardIsUpgraded()
    {
        AnomalyChoiceDefinition[] comboChoices =
        [
            new("Plus Salvage", "Done.", new AnomalyResourceChange(SalvageDelta: 15), new AnomalyDeckChange(UpgradeRandomCard: true)),
            new("Plus Hp", "Done.", new AnomalyResourceChange(HpDelta: 10), new AnomalyDeckChange(UpgradeRandomCard: true)),
            new("Plus MaxHp", "Done.", new AnomalyResourceChange(MaxHpDelta: 5), new AnomalyDeckChange(UpgradeRandomCard: true)),
            new("Plus Relic", "Done.", Deck: new AnomalyDeckChange(UpgradeRandomCard: true), Loadout: new AnomalyLoadoutChange(GrantRandomRelic: true)),
            new("Plus Item", "Done.", Deck: new AnomalyDeckChange(UpgradeRandomCard: true), Loadout: new AnomalyLoadoutChange(GrantRandomItem: true)),
            new("Plus Card", "Done.", Deck: new AnomalyDeckChange(GrantRandomCard: true, UpgradeRandomCard: true)),
            new("Plus Remove", "Done.", Deck: new AnomalyDeckChange(UpgradeRandomCard: true, RemoveRandomCard: true))
        ];

        foreach (AnomalyChoiceDefinition choice in comboChoices)
        {
            Assert.Null(ShrineResolution.RefusalOf(choice, salvage: 0, hasUpgradableCard: false));
        }

        var freePureUpgrade = new AnomalyChoiceDefinition(
            "Free Pure Upgrade",
            "Done.",
            Deck: new AnomalyDeckChange(UpgradeRandomCard: true));
        Assert.Equal(ShrineChoiceRefusal.CardAlreadyUpgraded, ShrineResolution.RefusalOf(freePureUpgrade, salvage: 0, hasUpgradableCard: false));
        Assert.Null(ShrineResolution.RefusalOf(freePureUpgrade, salvage: 0, hasUpgradableCard: true));

        var pureUpgradeWithCosts = new AnomalyChoiceDefinition(
            "Pure Paid Upgrade",
            "Done.",
            new AnomalyResourceChange(SalvageDelta: -10, HpDelta: -5, MaxHpDelta: -2),
            new AnomalyDeckChange(UpgradeRandomCard: true));

        Assert.Equal(ShrineChoiceRefusal.InsufficientSalvage, ShrineResolution.RefusalOf(pureUpgradeWithCosts, salvage: 9, hasUpgradableCard: false));
        Assert.Equal(ShrineChoiceRefusal.CardAlreadyUpgraded, ShrineResolution.RefusalOf(pureUpgradeWithCosts, salvage: 10, hasUpgradableCard: false));
        Assert.Null(ShrineResolution.RefusalOf(pureUpgradeWithCosts, salvage: 10, hasUpgradableCard: true));
    }

    [Fact]
    public void OpenShrineChoicesThrowsWhenTheRunIsNotAtAShrine()
    {
        CommanderDefinition commander = VanguardWorld.Commander();
        ActMap map = TestMaps.Linear(actNumber: RunActs.First, (MapNodeType.AnomalyShrine, null, CardShrineId));
        RunAggregate run = Start(commander, map, 19UL, ContentWithEvent(commander, map, CardGrantShrine()));

        Assert.Throws<InvalidOperationException>(() => run.OpenShrineChoices());
    }

    private static RunAggregate FullyUpgradedRunAt(AnomalyEventDefinition shrine)
    {
        CommanderDefinition commander = VanguardWorld.Commander();
        int starterCount = commander.StartingKit.DeckCardIds.Count;
        (MapNodeType, EncounterDefId?, AnomalyEventDefId?)[] nodes =
        [
            .. Enumerable.Repeat<(MapNodeType, EncounterDefId?, AnomalyEventDefId?)>((MapNodeType.ForgeCamp, null, null), starterCount),
            (MapNodeType.AnomalyShrine, null, shrine.Id)
        ];
        ActMap map = TestMaps.Linear(actNumber: RunActs.First, nodes);
        TestContent content = ContentWithEvent(commander, map, shrine);
        RunAggregate run = Start(commander, map, 19UL, content);
        for (int i = 0; i < starterCount; i++)
        {
            Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(i + 1)));
            Assert.Equal(RunOperationError.None, run.UseForgeUpgrade(run.Deck[i].RunCardId));
        }

        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(starterCount + 1)));
        return run;
    }

    private static TestContent ContentWithEvent(CommanderDefinition commander, ActMap map, AnomalyEventDefinition shrine) =>
        VanguardWorld.Content(commander, map) with
        {
            AnomalyEvents = new Dictionary<AnomalyEventDefId, AnomalyEventDefinition> { [shrine.Id] = shrine }
        };

    private static AnomalyEventDefinition CardGrantShrine() => new(
        CardShrineId,
        "Card Shrine",
        "Grants a card.",
        [new AnomalyChoiceDefinition("Take Card", "Taken.", Deck: new AnomalyDeckChange(GrantRandomCard: true))]);

    private static AnomalyEventDefinition UpgradeShrine() => new(
        UpgradeShrineId,
        "Upgrade Shrine",
        "Tests upgrade guard.",
        [
            new AnomalyChoiceDefinition(
                "Paid Upgrade Only",
                "Upgraded.",
                new AnomalyResourceChange(HpDelta: -8),
                new AnomalyDeckChange(UpgradeRandomCard: true)),
            new AnomalyChoiceDefinition(
                "Upgrade And Thin",
                "Thinned.",
                Deck: new AnomalyDeckChange(UpgradeRandomCard: true, RemoveRandomCard: true))
        ]);
}
