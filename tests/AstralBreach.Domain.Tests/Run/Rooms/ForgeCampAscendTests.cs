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
using AstralBreach.TestSupport;
using static AstralBreach.Domain.Tests.Run.Rooms.ForgeCampFixture;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>
/// Permanent unit tier ascension at an Astral Forge Camp: rolling 3 distinct tributes per Forge visit, refusing
/// unoffered tributes, steep Salvage + sacrifice costs across all seven tributes, Armory replication preserving rank,
/// and deploying an ascended card into battle.
/// </summary>
public sealed class ForgeCampAscendTests
{
    private static readonly UnitDefId AllyId = new("unit_ascend_ally");

    [Fact]
    public void EnteringAForgeRollsThreeDistinctTributesFromTheEligiblePoolAcrossSteps()
    {
        var seen = new HashSet<ForgeAscensionTributeKind>();
        RunMemento atMap = WithRichLoadout(RestoreFixture.Started());
        for (int step = 0; step < 80; step++)
        {
            IReadOnlyList<ForgeAscensionTributeKind> tributes = RolledAt(atMap, step);
            Assert.Equal(ForgeCampState.TributeOfferCount, tributes.Count);
            Assert.Equal(tributes.Count, tributes.Distinct().Count());
            seen.UnionWith(tributes);
        }

        Assert.Equal(Enum.GetValues<ForgeAscensionTributeKind>().Length, seen.Count);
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
            run.UseForgeAscend(unitId, ForgeAscensionPayments.WithRelic(ForgeAscensionTributeKind.RelicOffering, ExtraRelicId)));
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
            run.UseForgeAscend(targetId, ForgeAscensionPayments.WithCard(ForgeAscensionTributeKind.UnitCannibalize, targetId)));
        Assert.Equal(
            RunOperationError.InvalidSacrificeCard,
            run.UseForgeAscend(targetId, ForgeAscensionPayments.WithCard(ForgeAscensionTributeKind.UnitCannibalize, orderId)));

        int stashBefore = run.ItemStash.Count;
        Assert.Equal(
            RunOperationError.None,
            run.UseForgeAscend(targetId, ForgeAscensionPayments.WithCard(ForgeAscensionTributeKind.UnitCannibalize, victimId)));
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
                ForgeAscensionPayments.WithGear(ForgeAscensionTributeKind.GearSmelt, GearSacrificeTarget.FromCard(targetId, GearItemId))));
        RunCardEntry ascended = fromTarget.Deck.Single(c => c.RunCardId == targetId);
        Assert.Equal(PromotionTiers.Veteran, ascended.StartingTier);
        Assert.Empty(ascended.EquippedItemIds);
        Assert.Equal(0, fromTarget.Salvage);

        RunAggregate fromCommander = AtForgeWithTribute(ForgeAscensionTributeKind.GearSmelt, salvage: veteranSalvage);
        Assert.Equal(
            RunOperationError.None,
            fromCommander.UseForgeAscend(
                fromCommander.Deck[0].RunCardId,
                ForgeAscensionPayments.WithGear(ForgeAscensionTributeKind.GearSmelt, GearSacrificeTarget.FromCommander(GearItemId))));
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
            run.UseForgeAscend(run.Deck[0].RunCardId, ForgeAscensionPayments.WithRelic(ForgeAscensionTributeKind.RelicOffering, starterRelic)));

        Assert.Equal(
            RunOperationError.None,
            run.UseForgeAscend(run.Deck[0].RunCardId, ForgeAscensionPayments.WithRelic(ForgeAscensionTributeKind.RelicOffering, ExtraRelicId)));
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
            purge.UseForgeAscend(purge.Deck[0].RunCardId, ForgeAscensionPayments.WithCard(ForgeAscensionTributeKind.OverclockedPurge, unupgradedId)));
        Assert.Equal(
            RunOperationError.None,
            purge.UseForgeAscend(purge.Deck[0].RunCardId, ForgeAscensionPayments.WithCard(ForgeAscensionTributeKind.OverclockedPurge, upgradedId)));
        Assert.Equal(PromotionTiers.Veteran, purge.Deck.Single(c => c.RunCardId == new RunCardId(1)).StartingTier);

        int liquidateSalvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.TacticalLiquidation, PromotionTiers.Veteran);
        RunAggregate liquidate = AtForgeWithTribute(ForgeAscensionTributeKind.TacticalLiquidation, salvage: liquidateSalvage + 40);
        Assert.Equal(
            RunOperationError.InvalidSacrificeCard,
            liquidate.UseForgeAscend(liquidate.Deck[0].RunCardId, ForgeAscensionPayments.WithCard(ForgeAscensionTributeKind.TacticalLiquidation, liquidate.Deck[1].RunCardId)));
        Assert.Equal(
            RunOperationError.None,
            liquidate.UseForgeAscend(liquidate.Deck[0].RunCardId, ForgeAscensionPayments.WithCard(ForgeAscensionTributeKind.TacticalLiquidation, liquidate.Deck[4].RunCardId)));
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
        var veteranCard = new CardInstance(new CardInstanceId(1), cardDef, upgradeLevel: 0, enchantment: null, equippedItems: [], PromotionTiers.Veteran);
        var secondCopy = new CardInstance(new CardInstanceId(2), cardDef, upgradeLevel: 0, enchantment: null, equippedItems: [], PromotionTiers.Veteran);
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

    [Fact]
    public void UnknownTargetCardAndMinimumSizeDeckCardSacrificeAreRefused()
    {
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.AstralBullion, salvage: 700);
        Assert.Equal(
            RunOperationError.RunCardNotFound,
            run.UseForgeAscend(new RunCardId(9999), ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.AstralBullion)));

        int cannibalizeSalvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.UnitCannibalize, PromotionTiers.Veteran);
        RunAggregate smallestDeck = AtForgeWithTribute(
            ForgeAscensionTributeKind.UnitCannibalize,
            salvage: cannibalizeSalvage,
            deckTransform: deck => deck with { Cards = [.. deck.Cards.Take(RunDeck.MinimumSize)] });
        Assert.Equal(
            RunOperationError.DeckAtMinimumSize,
            smallestDeck.UseForgeAscend(
                smallestDeck.Deck[0].RunCardId,
                ForgeAscensionPayments.WithCard(ForgeAscensionTributeKind.UnitCannibalize, smallestDeck.Deck[1].RunCardId)));
    }

    [Theory]
    [InlineData(PromotionTiers.Base - 1)]
    [InlineData(PromotionTiers.PastApex)]
    public void CardInstanceRefusesOutOfRangeStartingTierOnAUnitCard(int invalidTier)
    {
        CardDefinition unitCard = RestoreContent.For(RestoreFixture.Map).Cards[RestoreContent.StarterUnit];
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new CardInstance(new CardInstanceId(1), unitCard, upgradeLevel: 0, enchantment: null, equippedItems: [], invalidTier));
    }

    [Theory]
    [InlineData(PromotionTiers.Base)]
    [InlineData(PromotionTiers.PastApex)]
    public void ForgeAscensionRulesRefusesOutOfRangeTargetTier(int invalidTargetTier)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.AstralBullion, invalidTargetTier));
        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionRules.HullHpCost(ForgeAscensionTributeKind.BloodTithe, invalidTargetTier));
        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionRules.MaxHpCost(ForgeAscensionTributeKind.BloodTithe, invalidTargetTier));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(RunActs.Total + 1)]
    public void CardStartingTierOddsRefusesUnknownActNumber(int invalidAct)
    {
        CardDefinition unitCard = RestoreContent.For(RestoreFixture.Map).Cards[RestoreContent.StarterUnit];
        var rng = new DeterministicRng(1UL);
        Assert.Throws<ArgumentOutOfRangeException>(() => CardStartingTierOdds.RollForReward(unitCard, invalidAct, rng));
        Assert.Throws<ArgumentOutOfRangeException>(() => CardStartingTierOdds.RollForShop(unitCard, invalidAct, rng));
    }
}
