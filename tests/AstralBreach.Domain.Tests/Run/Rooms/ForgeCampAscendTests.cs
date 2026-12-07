using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Battle;
using AstralBreach.Domain.Tests.Combat;
using AstralBreach.Domain.Tests.Run.Restore;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>
/// Permanent unit tier ascension at an Astral Forge Camp: rolling 3 distinct tributes per Forge visit, refusing
/// unoffered tributes, steep Salvage + sacrifice costs across all seven tributes, Armory replication preserving rank,
/// and deploying an ascended card into battle.
/// </summary>
public sealed class ForgeCampAscendTests
{
    private static readonly ItemDefId GearItemId = RestoreContent.Item;
    private static readonly UnitDefId AllyId = new("unit_ascend_ally");

    private static RelicDefId ExtraRelicId =>
        RestoreContent.For(RestoreFixture.Map).Relics.Keys.First(id => id != RestoreContent.StartingRelic);

    [Fact]
    public void EnteringAForgeRollsThreeDistinctTributesFromTheEligiblePoolAcrossSteps()
    {
        var seen = new HashSet<ForgeAscensionTributeKind>();
        RunMemento atMap = RestoreFixture.Started();
        MapNode forgeNode = RestoreFixture.NodeOf(MapNodeType.ForgeCamp);
        List<MapNodeId> prefixPath = PathToParentOf(RestoreFixture.Map, forgeNode);

        for (int step = 0; step < 80; step++)
        {
            RunMemento ready = WithRichLoadout(atMap) with
            {
                Progress = atMap.Progress with { StepCounter = step },
                Position = atMap.Position with
                {
                    CurrentNodeId = prefixPath.Count > 0 ? prefixPath[^1] : null,
                    VisitedNodeIds = prefixPath,
                    Phase = RunPhase.MapNavigation,
                    Room = new RunRoomMemento(null, null, null, null, RunRoomStops.None)
                }
            };
            RunAggregate run = RestoreFixture.Restore(ready, RestoreFixture.Map);
            Assert.Equal(RunOperationError.None, run.SelectNode(forgeNode.Id));
            Assert.NotNull(run.ActiveForge);
            IReadOnlyList<ForgeAscensionTributeKind> tributes = run.ActiveForge!.AscensionTributes;
            Assert.Equal(ForgeCampState.TributeOfferCount, tributes.Count);
            Assert.Equal(tributes.Count, tributes.Distinct().Count());
            foreach (ForgeAscensionTributeKind tribute in tributes)
            {
                seen.Add(tribute);
            }
        }

        Assert.Equal(7, seen.Count);
    }

    [Fact]
    public void UnofferedTributeIsRefusedAndPlayerCanPickAnyOfTheThreeOfferedOptions()
    {
        RunAggregate run = AtForgeWithTributes(
            [ForgeAscensionTributeKind.AstralBullion, ForgeAscensionTributeKind.BloodTithe, ForgeAscensionTributeKind.UnitCannibalize],
            salvage: 700);
        RunCardId unitId = run.Deck[0].RunCardId;

        Assert.Equal(
            RunOperationError.TributeNotOffered,
            run.UseForgeAscend(unitId, ForgeAscensionPayment.WithRelic(ForgeAscensionTributeKind.RelicOffering, ExtraRelicId)));
        Assert.Equal(
            RunOperationError.None,
            run.UseForgeAscend(unitId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.BloodTithe)));
        Assert.Equal(PromotionTiers.Veteran, run.Deck.Single(c => c.RunCardId == unitId).StartingTier);
    }

    [Fact]
    public void AstralBullionChargesSteepSalvageAndAscendsBaseToVeteranAndVeteranToApex()
    {
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.AstralBullion, salvage: 700);
        RunCardId unitId = run.Deck[0].RunCardId;

        Assert.Equal(RunOperationError.None, run.UseForgeAscend(unitId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.AstralBullion)));
        Assert.Equal(PromotionTiers.Veteran, run.Deck.Single(c => c.RunCardId == unitId).StartingTier);
        Assert.Equal(700 - ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.AstralBullion, PromotionTiers.Veteran), run.Salvage);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);

        RunAggregate secondForge = AtForgeWithTribute(
            ForgeAscensionTributeKind.AstralBullion,
            salvage: 700,
            deckTransform: deck => deck.Replacing(deck.Cards[0] with { StartingTier = PromotionTiers.Veteran }));

        Assert.Equal(
            RunOperationError.None,
            secondForge.UseForgeAscend(secondForge.Deck[0].RunCardId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.AstralBullion)));
        Assert.Equal(PromotionTiers.Apex, secondForge.Deck[0].StartingTier);
        Assert.Equal(700 - ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.AstralBullion, PromotionTiers.Apex), secondForge.Salvage);
    }

    [Fact]
    public void BloodTitheSacrificesHullMaxHpAndSalvageAndRefusesLethalOrUnderfundedCost()
    {
        int veteranSalvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.BloodTithe, PromotionTiers.Veteran);
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.BloodTithe, salvage: veteranSalvage + 50);
        int hpBefore = run.CurrentHp;
        int maxBefore = run.MaxHp;

        Assert.Equal(
            RunOperationError.None,
            run.UseForgeAscend(run.Deck[0].RunCardId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.BloodTithe)));
        Assert.Equal(PromotionTiers.Veteran, run.Deck[0].StartingTier);
        Assert.Equal(hpBefore - ForgeAscensionRules.HullHpCost(ForgeAscensionTributeKind.BloodTithe, PromotionTiers.Veteran), run.CurrentHp);
        Assert.Equal(maxBefore - ForgeAscensionRules.MaxHpCost(ForgeAscensionTributeKind.BloodTithe, PromotionTiers.Veteran), run.MaxHp);
        Assert.Equal(50, run.Salvage);

        RunAggregate lowHp = AtForgeWithTribute(ForgeAscensionTributeKind.BloodTithe, salvage: veteranSalvage, currentHp: 12);
        Assert.Equal(
            RunOperationError.InsufficientHullHp,
            lowHp.UseForgeAscend(lowHp.Deck[0].RunCardId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.BloodTithe)));

        RunAggregate lowSalvage = AtForgeWithTribute(ForgeAscensionTributeKind.BloodTithe, salvage: veteranSalvage - 1);
        Assert.Equal(
            RunOperationError.InsufficientSalvage,
            lowSalvage.UseForgeAscend(lowSalvage.Deck[0].RunCardId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.BloodTithe)));
    }

    [Fact]
    public void UnitCannibalizeDestroysAnotherUnitCardChargesSalvageAndReturnsGearToStash()
    {
        int veteranSalvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.UnitCannibalize, PromotionTiers.Veteran);
        RunAggregate run = AtForgeWithTribute(
            ForgeAscensionTributeKind.UnitCannibalize,
            salvage: veteranSalvage + 25,
            deckTransform: deck => deck.Replacing(deck.Cards[1] with { EquippedItemIds = [GearItemId] }));
        RunCardId targetId = run.Deck[0].RunCardId;
        RunCardId victimId = run.Deck[1].RunCardId;
        RunCardId orderId = run.Deck[4].RunCardId;

        Assert.Equal(
            RunOperationError.InvalidSacrificeCard,
            run.UseForgeAscend(targetId, ForgeAscensionPayment.WithCard(ForgeAscensionTributeKind.UnitCannibalize, targetId)));
        Assert.Equal(
            RunOperationError.InvalidSacrificeCard,
            run.UseForgeAscend(targetId, ForgeAscensionPayment.WithCard(ForgeAscensionTributeKind.UnitCannibalize, orderId)));

        int stashBefore = run.ItemStash.Count;
        Assert.Equal(
            RunOperationError.None,
            run.UseForgeAscend(targetId, ForgeAscensionPayment.WithCard(ForgeAscensionTributeKind.UnitCannibalize, victimId)));
        Assert.DoesNotContain(run.Deck, c => c.RunCardId == victimId);
        Assert.Equal(PromotionTiers.Veteran, run.Deck.Single(c => c.RunCardId == targetId).StartingTier);
        Assert.Equal(25, run.Salvage);
        Assert.Equal(stashBefore + 1, run.ItemStash.Count);
    }

    [Fact]
    public void GearSmeltDestroysGearFromStashCommanderOrEvenTheTargetUnitItself()
    {
        int veteranSalvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.GearSmelt, PromotionTiers.Veteran);
        RunAggregate fromTarget = AtForgeWithTribute(
            ForgeAscensionTributeKind.GearSmelt,
            salvage: veteranSalvage,
            deckTransform: deck => deck.Replacing(deck.Cards[0] with { EquippedItemIds = [GearItemId] }));
        RunCardId targetId = fromTarget.Deck[0].RunCardId;

        Assert.Equal(
            RunOperationError.None,
            fromTarget.UseForgeAscend(
                targetId,
                ForgeAscensionPayment.WithGear(ForgeAscensionTributeKind.GearSmelt, GearSacrificeTarget.FromCard(targetId, GearItemId))));
        RunCardEntry ascended = fromTarget.Deck.Single(c => c.RunCardId == targetId);
        Assert.Equal(PromotionTiers.Veteran, ascended.StartingTier);
        Assert.Empty(ascended.EquippedItemIds);
        Assert.Equal(0, fromTarget.Salvage);

        RunAggregate fromCommander = AtForgeWithTribute(ForgeAscensionTributeKind.GearSmelt, salvage: veteranSalvage);
        Assert.Equal(
            RunOperationError.None,
            fromCommander.UseForgeAscend(
                fromCommander.Deck[0].RunCardId,
                ForgeAscensionPayment.WithGear(ForgeAscensionTributeKind.GearSmelt, GearSacrificeTarget.FromCommander(GearItemId))));
        Assert.Empty(fromCommander.CommanderEquippedItemIds);
    }

    [Fact]
    public void RelicOfferingDismantlesNonStarterRelicAndProtectsStarterRelic()
    {
        int veteranSalvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.RelicOffering, PromotionTiers.Veteran);
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.RelicOffering, salvage: veteranSalvage);
        RelicDefId starterRelic = run.Relics[0];

        Assert.Equal(
            RunOperationError.StarterRelicProtected,
            run.UseForgeAscend(run.Deck[0].RunCardId, ForgeAscensionPayment.WithRelic(ForgeAscensionTributeKind.RelicOffering, starterRelic)));

        Assert.Equal(
            RunOperationError.None,
            run.UseForgeAscend(run.Deck[0].RunCardId, ForgeAscensionPayment.WithRelic(ForgeAscensionTributeKind.RelicOffering, ExtraRelicId)));
        Assert.DoesNotContain(ExtraRelicId, run.Relics);
        Assert.Contains(starterRelic, run.Relics);
        Assert.Equal(PromotionTiers.Veteran, run.Deck[0].StartingTier);
        Assert.Equal(0, run.Salvage);
    }

    [Fact]
    public void OverclockedPurgeRequiresAnUpgradedCardAndTacticalLiquidationRequiresNonUnitPlusSalvage()
    {
        int purgeSalvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.OverclockedPurge, PromotionTiers.Veteran);
        RunAggregate purge = AtForgeWithTribute(ForgeAscensionTributeKind.OverclockedPurge, salvage: purgeSalvage);
        RunCardId unupgradedId = purge.Deck[1].RunCardId;
        RunCardId upgradedId = purge.Deck[4].RunCardId;

        Assert.Equal(
            RunOperationError.InvalidSacrificeCard,
            purge.UseForgeAscend(purge.Deck[0].RunCardId, ForgeAscensionPayment.WithCard(ForgeAscensionTributeKind.OverclockedPurge, unupgradedId)));
        Assert.Equal(
            RunOperationError.None,
            purge.UseForgeAscend(purge.Deck[0].RunCardId, ForgeAscensionPayment.WithCard(ForgeAscensionTributeKind.OverclockedPurge, upgradedId)));
        Assert.Equal(PromotionTiers.Veteran, purge.Deck.Single(c => c.RunCardId == new RunCardId(1)).StartingTier);

        int liquidateSalvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.TacticalLiquidation, PromotionTiers.Veteran);
        RunAggregate liquidate = AtForgeWithTribute(ForgeAscensionTributeKind.TacticalLiquidation, salvage: liquidateSalvage + 40);
        Assert.Equal(
            RunOperationError.InvalidSacrificeCard,
            liquidate.UseForgeAscend(liquidate.Deck[0].RunCardId, ForgeAscensionPayment.WithCard(ForgeAscensionTributeKind.TacticalLiquidation, liquidate.Deck[1].RunCardId)));
        Assert.Equal(
            RunOperationError.None,
            liquidate.UseForgeAscend(liquidate.Deck[0].RunCardId, ForgeAscensionPayment.WithCard(ForgeAscensionTributeKind.TacticalLiquidation, liquidate.Deck[4].RunCardId)));
        Assert.Equal(40, liquidate.Salvage);
    }

    [Fact]
    public void NonUnitAndMaxTierCardsAreRefusedAndArmoryReplicatePreservesStartingTier()
    {
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.AstralBullion, salvage: 700);
        RunCardId bannerId = run.Deck[8].RunCardId;
        Assert.Equal(
            RunOperationError.CardCannotAscend,
            run.UseForgeAscend(bannerId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.AstralBullion)));

        RunAggregate maxTier = AtForgeWithTribute(
            ForgeAscensionTributeKind.AstralBullion,
            salvage: 700,
            deckTransform: deck => deck.Replacing(deck.Cards[0] with { StartingTier = PromotionTiers.Apex }));
        Assert.Equal(
            RunOperationError.CardAtMaxTier,
            maxTier.UseForgeAscend(maxTier.Deck[0].RunCardId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.AstralBullion)));

        RunDeck deck = RunDeck.Starting([VanguardWorld.UnitCardId]);
        RunCardEntry veteran = deck.Cards[0] with { StartingTier = PromotionTiers.Veteran };
        RunDeck replicated = deck.Replacing(veteran).Replicating(veteran);
        Assert.Equal(PromotionTiers.Veteran, replicated.Cards[1].StartingTier);
    }

    [Fact]
    public void DeployingAPermanentlyAscendedCardEntersAtThatTierAndCanStillPromoteToApex()
    {
        UnitDefinition allyDef = new UnitDefinitionBuilder().Named(AllyId, "Ascended Ally").Build();
        var cardDef = new CardDefinition(
            new CardDefId("card_ascended_ally"),
            "Ascended Ally",
            "Deploys an ally.",
            FactionTags.Neutral,
            new CardCost(1),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: AllyId));
        var veteranCard = new CardInstance(new CardInstanceId(1), cardDef, startingTier: PromotionTiers.Veteran);
        var secondCopy = new CardInstance(new CardInstanceId(2), cardDef, startingTier: PromotionTiers.Veteran);
        BattleBuilder builder = new BattleBuilder()
            .WithUnit(allyDef)
            .WithCards(veteranCard, secondCopy);
        foreach (TriggerDefinition unlock in PromotionUnlocks.Inert())
        {
            builder.WithAugment(unlock.Id, unlock);
        }

        BattleAggregate battle = builder.Build();
        battle.BeginCommandPhase();
        battle.AddPlayerEnergy(5);
        var service = new CardPlayService(new EffectExecutor());

        HexCoord hex = HexCoord.FromOffset(1, 2);
        CardPlayOutcome deployed = service.PlayCard(battle, veteranCard.Id, hex);
        Assert.True(deployed.Succeeded, $"Deploy failed: {deployed.Error}");
        Unit unit = battle.GetUnit(deployed.AffectedUnitId!.Value);
        Assert.Equal(PromotionTiers.Veteran, unit.Tier);
        Assert.Single(unit.AttachedAugments);

        CardPlayOutcome promoted = service.PlayCard(battle, secondCopy.Id, hex);
        Assert.True(promoted.Succeeded, $"Promote failed: {promoted.Error}");
        Assert.Equal(PromotionTiers.Apex, unit.Tier);
        Assert.Equal(2, unit.AttachedAugments.Count);
    }

    private static RunMemento WithRichLoadout(RunMemento memento)
    {
        // Starter deck in RestoreFixture is [0..3 Units, 4..7 Orders, 8..11 Banners].
        RunDeck upgradedDeck = memento.Deck.Replacing(memento.Deck.Cards[4] with { UpgradeLevel = CardUpgradeLevel.Upgraded });
        RunLoadout loaded = new(
            [.. memento.Loadout.Relics, ExtraRelicId],
            [GearItemId],
            [GearItemId]);
        return memento with { Deck = upgradedDeck, Loadout = loaded };
    }

    private static RunAggregate AtForgeWithTribute(
        ForgeAscensionTributeKind tribute,
        int salvage,
        int? currentHp = null,
        Func<RunDeck, RunDeck>? deckTransform = null) =>
        AtForgeWithTributes([tribute], salvage, currentHp, deckTransform);

    private static RunAggregate AtForgeWithTributes(
        IReadOnlyList<ForgeAscensionTributeKind> tributes,
        int salvage,
        int? currentHp = null,
        Func<RunDeck, RunDeck>? deckTransform = null)
    {
        RunMemento memento = WithRichLoadout(RestoreFixture.AtForge());
        RunDeck deck = deckTransform is null ? memento.Deck : deckTransform(memento.Deck);
        RunResources resources = memento.Resources with
        {
            Salvage = salvage,
            CurrentHp = currentHp ?? memento.Resources.CurrentHp
        };
        RunMemento edited = memento with
        {
            Resources = resources,
            Deck = deck,
            Position = memento.Position with
            {
                Room = memento.Position.Room with
                {
                    Stops = memento.Position.Room.Stops with { Forge = new ForgeCampState(tributes) }
                }
            }
        };
        return RestoreFixture.Restore(edited, RestoreFixture.Map);
    }

    private static List<MapNodeId> PathToParentOf(ActMap map, MapNode target)
    {
        var path = new List<MapNodeId>();
        MapNode current = target;
        while (current.Placement.Floor > 0)
        {
            MapNode parent = map.Nodes.First(n => n.NextNodeIds.Contains(current.Id));
            path.Add(parent.Id);
            current = parent;
        }

        path.Reverse();
        return path;
    }
}
