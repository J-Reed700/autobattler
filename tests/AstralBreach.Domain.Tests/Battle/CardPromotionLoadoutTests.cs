using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// Promoting an allied copy on the board with a unit card keeps the card's starting tier, upgrade level, enchantment
/// and equipped items instead of discarding them.
/// </summary>
public sealed class CardPromotionLoadoutTests
{
    private static readonly UnitDefId AllyId = new("unit_net_ally");
    private static readonly CardDefId AllyCardId = new("card_net_ally");
    private static readonly AugmentDefId EnchantAugmentId = new("aug_net_enchant");
    private static readonly AugmentDefId ItemAugmentId = new("aug_net_item");
    private static readonly HexCoord AllyHex = HexCoord.FromOffset(1, 1);

    [Theory]
    [InlineData(PromotionTiers.Base, PromotionTiers.Veteran)]
    [InlineData(PromotionTiers.Veteran, PromotionTiers.Apex)]
    [InlineData(PromotionTiers.Apex, PromotionTiers.PastApex)]
    [InlineData(PromotionTiers.PastApex, PromotionTiers.PastApex + 1)]
    public void NextTierAdvancesByOneAndRejectsBelowBase(int currentTier, int expectedNext)
    {
        Assert.Equal(expectedNext, PromotionTiers.Next(currentTier));
        Assert.Throws<ArgumentOutOfRangeException>(() => PromotionTiers.Next(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => PromotionTiers.Next(-1));
    }

    [Theory]
    [InlineData(PromotionTiers.Base, PromotionTiers.Base, PromotionTiers.Veteran)]
    [InlineData(PromotionTiers.Base, PromotionTiers.Veteran, PromotionTiers.Apex)]
    [InlineData(PromotionTiers.Base, PromotionTiers.Apex, PromotionTiers.Apex)]
    [InlineData(PromotionTiers.Veteran, PromotionTiers.Base, PromotionTiers.Apex)]
    [InlineData(PromotionTiers.Veteran, PromotionTiers.Veteran, PromotionTiers.Apex)]
    [InlineData(PromotionTiers.Veteran, PromotionTiers.Apex, PromotionTiers.Apex)]
    [InlineData(PromotionTiers.Apex, PromotionTiers.Base, PromotionTiers.PastApex)]
    [InlineData(PromotionTiers.Apex, PromotionTiers.Veteran, PromotionTiers.PastApex)]
    [InlineData(PromotionTiers.Apex, PromotionTiers.Apex, PromotionTiers.PastApex)]
    [InlineData(PromotionTiers.PastApex, PromotionTiers.Base, PromotionTiers.PastApex + 1)]
    public void TierAfterCardPromotionCombinesTiersUpToApexAndAlwaysAddsAtLeastOne(
        int currentTier,
        int cardStartingTier,
        int expectedTier) =>
        Assert.Equal(expectedTier, PromotionTiers.TierAfterCardPromotion(currentTier, cardStartingTier));

    [Theory]
    [InlineData(0, PromotionTiers.Base)]
    [InlineData(-1, PromotionTiers.Base)]
    [InlineData(PromotionTiers.Base, 0)]
    [InlineData(PromotionTiers.Base, PromotionTiers.PastApex)]
    public void TierAfterCardPromotionRejectsOutOfRangeTiers(int currentTier, int cardStartingTier) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PromotionTiers.TierAfterCardPromotion(currentTier, cardStartingTier));

    [Theory]
    [InlineData(PromotionTiers.Veteran)]
    [InlineData(PromotionTiers.Apex)]
    public void PlayingAPromotedUnitCardOntoABaseAllyLiftsItToApexWithBothUnlocksAndOneEvent(int cardStartingTier)
    {
        CardInstance card = UnitCard(new CardInstanceId(2), startingTier: cardStartingTier);
        (BattleAggregate battle, Unit ally, RecordingEventListener events, TriggerDefinition[] unlocks) =
            BattleWithDeployedAllyAndCard(card);

        CardPlayOutcome outcome = Play(battle, card.Id, AllyHex);

        Assert.True(outcome.Succeeded);
        Assert.True(outcome.WasPromotion);
        Assert.Equal(PromotionTiers.Apex, ally.Tier);
        Assert.Equal(
            [
                unlocks.Single(u => u.Attachment.Unlock is ArchetypeUnlock a && a.Archetype == ally.Definition.Profile.MovementArchetype).Id,
                unlocks.Single(u => u.Attachment.Unlock is ApexUnlock).Id
            ],
            ally.AttachedAugments.Select(augment => augment.Id));
        UnitPromotedEvent promoted = Assert.Single(events.Events.OfType<UnitPromotedEvent>());
        Assert.Equal(ally.Id, promoted.UnitId);
        Assert.Equal(PromotionTiers.Apex, promoted.NewTier);
    }

    [Fact]
    public void PlayingAnApexCardOntoAnApexAllyStillPromotesPastApex()
    {
        CardInstance card = UnitCard(new CardInstanceId(2), startingTier: PromotionTiers.Apex);
        (BattleAggregate battle, Unit ally, _, _) = BattleWithDeployedAllyAndCard(card, initialDeployTier: PromotionTiers.Apex);

        CardPlayOutcome outcome = Play(battle, card.Id, AllyHex);

        Assert.True(outcome.Succeeded);
        Assert.Equal(PromotionTiers.PastApex, ally.Tier);
    }

    [Fact]
    public void PromotingWithAnUpgradedUnitCardTransfersUpgradeStats()
    {
        CardInstance plainCard = UnitCard(new CardInstanceId(2));
        (BattleAggregate plainBattle, Unit plainAlly, _, _) = BattleWithDeployedAllyAndCard(plainCard);
        Assert.True(Play(plainBattle, plainCard.Id, AllyHex).Succeeded);

        CardInstance upgradedCard = UnitCard(new CardInstanceId(2), upgradeLevel: CardUpgradeLevel.Upgraded);
        (BattleAggregate upgradedBattle, Unit upgradedAlly, _, _) = BattleWithDeployedAllyAndCard(upgradedCard);
        Assert.True(Play(upgradedBattle, upgradedCard.Id, AllyHex).Succeeded);

        UnitStats expected = plainAlly.Stats.WithCardUpgradeBonus(CardUpgradeLevel.Upgraded);
        Assert.Equal(expected.MaxHp, upgradedAlly.Stats.MaxHp);
        Assert.Equal(expected.Offense.Attack, upgradedAlly.Stats.Offense.Attack);
        Assert.Equal(expected.Offense.Flux, upgradedAlly.Stats.Offense.Flux);
    }

    [Fact]
    public void PromotingWithAnEnchantedUnitCardTransfersStatsShieldManaAndAugment()
    {
        var enchantment = new CardEnchantmentDefinition(
            new EnchantmentDefId("ench_net_test"),
            "Net Enchant",
            string.Empty,
            StatBonuses: new StatModifier { MaxHp = 20, Attack = 7 },
            Opening: new LoadoutOpening(StartingShield: 14, StartingManaPercent: 0.5, GrantedAugmentId: EnchantAugmentId));
        CardInstance card = UnitCard(new CardInstanceId(2), enchantment: enchantment);
        (BattleAggregate battle, Unit ally, _, _) = BattleWithDeployedAllyAndCard(card);
        int attackBefore = ally.Stats.Offense.Attack;

        Assert.True(Play(battle, card.Id, AllyHex).Succeeded);

        int promotedPlainAttack = UnitTierBonus.OnPromotionTo(
            PromotionTiers.Veteran,
            ally.Definition,
            ally.Definition.BaseStats,
            executeThresholdPercent: 0.0).StatsAfter.Offense.Attack;
        Assert.Equal(promotedPlainAttack + 7, ally.Stats.Offense.Attack);
        Assert.True(ally.Stats.Offense.Attack > attackBefore + 7);
        Assert.Equal(14, ally.Shield);
        Assert.Equal(ally.Stats.Mana.Max * 0.5, ally.Mana, precision: 6);
        Assert.Contains(ally.AttachedAugments, augment => augment.Id == EnchantAugmentId);
    }

    [Fact]
    public void PromotingWithAGearedUnitCardTransfersEquippedItemsPassivesAndOpenings()
    {
        var item = new ItemDefinition(
            new ItemDefId("item_net_test"),
            "Net Gear",
            string.Empty,
            StatBonuses: new StatModifier { MaxHp = 30, Armor = 4 },
            Opening: new LoadoutOpening(StartingShield: 18, StartingManaPercent: 0.25, GrantedAugmentId: ItemAugmentId),
            Passives: new ItemPassives(ThornsDamage: 6, ExecuteThresholdPercent: 0.20));
        CardInstance card = UnitCard(new CardInstanceId(2), equippedItems: [item]);
        (BattleAggregate battle, Unit ally, _, _) = BattleWithDeployedAllyAndCard(card);

        Assert.True(Play(battle, card.Id, AllyHex).Succeeded);

        Assert.Equal([item], ally.EquippedItems);
        Assert.Equal(18, ally.Shield);
        Assert.Equal(ally.Stats.Mana.Max * 0.25, ally.Mana, precision: 6);
        Assert.Equal(6, ally.ThornsDamage);
        Assert.Equal(0.20, ally.ExecuteThresholdPercent, precision: 6);
        Assert.Contains(ally.AttachedAugments, augment => augment.Id == ItemAugmentId);
    }

    [Fact]
    public void TryPromoteUnitFromCardRejectsInvalidStartingTierEvenWhenDeadAndReturnsFalseForDeadUnit()
    {
        (BattleAggregate battle, Unit ally, _, _) = BattleWithDeployedAllyAndCard(UnitCard(new CardInstanceId(2)));
        var badLoadout = new DeployedCardLoadout(0, PromotionTiers.PastApex, null, []);

        Assert.Throws<ArgumentOutOfRangeException>(() => battle.TryPromoteUnitFromCard(ally.Id, badLoadout));

        battle.DealDamage(null, ally.Id, 10_000, DamageType.True, DamageOrigin.Attack);
        Assert.Throws<ArgumentOutOfRangeException>(() => battle.TryPromoteUnitFromCard(ally.Id, badLoadout));
        Assert.False(battle.TryPromoteUnitFromCard(ally.Id, DeployedCardLoadouts.Plain));
    }

    [Fact]
    public void TryPromoteUnitFromCardFlushesEventsImmediatelySoPromotionRelicsFireBeforeNextTick()
    {
        const int promotionShield = 15;
        CardInstance card = UnitCard(new CardInstanceId(2), startingTier: PromotionTiers.Veteran);
        (BattleAggregate battle, Unit ally, RecordingEventListener events, _) =
            BattleWithDeployedAllyAndCard(card, relic: PromotionShieldRelic(promotionShield));

        Assert.True(battle.TryPromoteUnitFromCard(ally.Id, DeployedCardLoadouts.Plain));

        Assert.Equal(promotionShield, ally.Shield);
        UnitPromotedEvent promoted = Assert.Single(events.Events.OfType<UnitPromotedEvent>());
        Assert.Equal(ally.Id, promoted.UnitId);
        Assert.Equal(PromotionTiers.Veteran, promoted.NewTier);
    }

    [Fact]
    public void PlayingAPromotingCardFiresPromotionRelicsBeforePlayCardReturns()
    {
        const int promotionShield = 15;
        CardInstance card = UnitCard(new CardInstanceId(2), startingTier: PromotionTiers.Veteran);
        (BattleAggregate battle, Unit ally, _, _) =
            BattleWithDeployedAllyAndCard(card, relic: PromotionShieldRelic(promotionShield));

        CardPlayOutcome outcome = Play(battle, card.Id, AllyHex);

        Assert.True(outcome.Succeeded);
        Assert.Equal(PromotionTiers.Apex, ally.Tier);
        Assert.Equal(promotionShield, ally.Shield);
    }

    private static (BattleAggregate Battle, Unit Ally, RecordingEventListener Events, TriggerDefinition[] Unlocks)
        BattleWithDeployedAllyAndCard(
            CardInstance card,
            int initialDeployTier = PromotionTiers.Base,
            RelicDefinition? relic = null)
    {
        UnitDefinition allyDef = new UnitDefinitionBuilder()
            .Named(AllyId, "Net Ally")
            .Build();
        TriggerDefinition[] unlocks = [.. PromotionUnlocks.Inert()];
        BattleBuilder builder = new BattleBuilder()
            .WithUnit(allyDef)
            .WithAugment(EnchantAugmentId, InertAugment(EnchantAugmentId))
            .WithAugment(ItemAugmentId, InertAugment(ItemAugmentId))
            .WithCards(card);
        if (relic is not null)
        {
            builder.WithRelic(relic);
        }

        foreach (TriggerDefinition unlock in unlocks)
        {
            builder.WithAugment(unlock.Id, unlock);
        }

        RecordingEventListener events = RecordingEventListener.AttachTo(builder.Bus);
        BattleAggregate battle = builder.Build();
        battle.EnterRealtimeMode(startingEnergy: 5);
        var deployLoadout = new DeployedCardLoadout(0, initialDeployTier, null, []);
        Unit ally = battle.TryDeployUnitFromCard(AllyId, Faction.Player, AllyHex, new CardInstanceId(1), deployLoadout)
            ?? throw new InvalidOperationException("Failed to deploy test ally.");
        return (battle, ally, events, unlocks);
    }

    private static CardInstance UnitCard(
        CardInstanceId id,
        int upgradeLevel = 0,
        int startingTier = PromotionTiers.Base,
        CardEnchantmentDefinition? enchantment = null,
        IReadOnlyList<ItemDefinition>? equippedItems = null)
    {
        var definition = new CardDefinition(
            AllyCardId,
            "Net Ally",
            string.Empty,
            FactionTags.Neutral,
            new CardCost(Energy: 1),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: AllyId));
        return new CardInstance(id, definition, upgradeLevel, enchantment, equippedItems ?? [], startingTier);
    }

    private static TriggerDefinition InertAugment(AugmentDefId id) =>
        new(id, id.Value, string.Empty, Reaction: null, new TriggerAttachment());

    private static RelicDefinition PromotionShieldRelic(int shield) =>
        new(
            new RelicDefId("relic_net_promote_shield"),
            "Promotion Ward",
            string.Empty,
            FactionTags.Neutral,
            Trigger: new TriggerDefinition(
                new AugmentDefId("relic_net_promote_shield_trigger"),
                "Promotion Ward",
                string.Empty,
                new TriggerReaction(
                    DomainEventKinds.For<UnitPromotedEvent>(),
                    TriggerPriority.Relic,
                    TriggerScope.Allied,
                    [new TargetedStep(
                        new PrimaryTargetSelector(),
                        [new GrantShieldAction(new FlatAmount(shield))],
                        [])],
                    AfterActivations: 1,
                    FireOnce: false),
                new TriggerAttachment()));

    private static CardPlayOutcome Play(BattleAggregate battle, CardInstanceId cardId, HexCoord hex) =>
        new CardPlayService(new EffectExecutor()).PlayCard(battle, cardId, hex);
}
