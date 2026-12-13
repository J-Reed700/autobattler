using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Queries;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle.Queries;

public sealed class BattleDeploymentPreviewTests
{
    private static readonly DeployedCardLoadout BaseLoadout = new(UpgradeLevel: 0, PromotionTiers.Base, Enchantment: null, EquippedItems: []);
    private readonly ITargetingPolicy _targeting = new TargetingPolicyResolver();
    private readonly IMovementPolicy _movement = new MovementPolicyResolver(new AStarHexPathfinder());

    [Fact]
    public void ForecastsReachTargetRedirectedEnemiesCommanderGuardAndSynergyBreakthrough()
    {
        (BattleAggregate battle, Dictionary<UnitDefId, UnitDefinition> catalog, CardInstance card) = BuildBulwarkPreviewSetup();
        HexCoord deployHex = HexCoord.FromOffset(2, 2);

        DeploymentPreview preview = Assert.IsType<DeploymentPreview>(
            BattleDeploymentPreview.Compute(battle, _targeting, _movement, catalog, card, deployHex));

        Assert.False(preview.IsPromotion);
        Assert.Contains(HexCoord.FromOffset(3, 2), preview.ReachHexes);
        Assert.Equal(HexCoord.FromOffset(3, 2), preview.Action.Target?.TargetPosition);
        Assert.True(preview.Action.Target?.IsInRange);
        Assert.Equal(battle.Grid.GetUnitPosition(battle.PlayerCommanderId), preview.Action.GuardedCommanderHex);
        Assert.Single(preview.RedirectedEnemies);
        Assert.Equal(TargetReason.Taunted, preview.RedirectedEnemies[0].NewReason);
        SynergyPreviewDelta delta = Assert.Single(preview.SynergyDeltas);
        Assert.Equal((UnitTrait.Aegis, 1, 2, 0, 1, true), (delta.Trait, delta.PreviousCount, delta.NewCount, delta.PreviousTier, delta.NewTier, delta.CrossesTier));
    }

    [Fact]
    public void ForecastsPhaseStalkerOpeningBlinkLandingHex()
    {
        UnitDefinition stalkerDef = new UnitDefinitionBuilder()
            .Named(new UnitDefId("unit_prev_stalker"), "Preview Stalker")
            .Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.Furthest).WithRange(1).Build();
        UnitDefinition enemyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_prev_backliner"), "Backliner").WithRange(1).Build();
        CardInstance card = DeployCard(stalkerDef.Id);
        var catalog = new Dictionary<UnitDefId, UnitDefinition> { [stalkerDef.Id] = stalkerDef, [enemyDef.Id] = enemyDef };

        BattleAggregate battle = new BattleBuilder()
            .WithUnit(stalkerDef).WithUnit(enemyDef)
            .WithSpawns(new EnemySpawnSpec(enemyDef.Id, Col: 5, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();

        DeploymentPreview preview = Assert.IsType<DeploymentPreview>(
            BattleDeploymentPreview.Compute(battle, _targeting, _movement, catalog, card, HexCoord.FromOffset(1, 2)));

        HexCoord landing = Assert.IsType<HexCoord>(preview.Action.BlinkLandingHex);
        Assert.Equal(1, landing.DistanceTo(HexCoord.FromOffset(5, 2)));
        Assert.Contains(HexCoord.FromOffset(5, 2), preview.ReachHexes);
        Assert.True(preview.Action.Target?.IsInRange);
    }

    [Fact]
    public void MarksPromotionAndReturnsNullForRefusedHexOrOrderCard()
    {
        UnitDefinition allyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_prev_promo"), "Promo Ally").WithRange(1).Build();
        CardInstance deployCard = DeployCard(allyDef.Id);
        var orderCard = new CardInstance(new CardInstanceId(99), new CardDefinition(
            new CardDefId("card_prev_order"), "Order", "No deploy", FactionTags.Neutral,
            new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.AnyHex)),
            upgradeLevel: 0, enchantment: null, equippedItems: [], startingTier: PromotionTiers.Base);
        var catalog = new Dictionary<UnitDefId, UnitDefinition> { [allyDef.Id] = allyDef };
        BattleAggregate battle = new BattleBuilder().WithUnit(allyDef).Build();
        HexCoord promoHex = HexCoord.FromOffset(1, 2);
        battle.TryDeployUnitFromCard(allyDef.Id, Faction.Player, promoHex, new CardInstanceId(1), BaseLoadout);

        DeploymentPreview promo = Assert.IsType<DeploymentPreview>(
            BattleDeploymentPreview.Compute(battle, _targeting, _movement, catalog, deployCard, promoHex));
        Assert.True(promo.IsPromotion);
        Assert.Empty(promo.RedirectedEnemies);
        Assert.Empty(promo.SynergyDeltas);

        Assert.Null(BattleDeploymentPreview.Compute(battle, _targeting, _movement, catalog, deployCard, HexCoord.FromOffset(6, 5)));
        Assert.Null(BattleDeploymentPreview.Compute(battle, _targeting, _movement, catalog, orderCard, promoHex));
    }

    private static (BattleAggregate Battle, Dictionary<UnitDefId, UnitDefinition> Catalog, CardInstance Card) BuildBulwarkPreviewSetup()
    {
        UnitDefinition partnerDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_prev_partner"), "Partner").WithTraits(UnitTrait.Aegis).Build();
        UnitDefinition bulwarkDef = new UnitDefinitionBuilder()
            .Named(new UnitDefId("unit_prev_bulwark"), "Preview Bulwark")
            .Moving(MovementArchetype.Bulwark).WithRange(1).WithTraits(UnitTrait.Aegis).Build();
        UnitDefinition enemyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_prev_enemy"), "Preview Enemy").WithRange(1).Build();
        var catalog = new Dictionary<UnitDefId, UnitDefinition> { [partnerDef.Id] = partnerDef, [bulwarkDef.Id] = bulwarkDef, [enemyDef.Id] = enemyDef };

        BattleAggregate battle = new BattleBuilder()
            .WithUnit(partnerDef).WithUnit(bulwarkDef).WithUnit(enemyDef)
            .WithSpawns(new EnemySpawnSpec(enemyDef.Id, Col: 3, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        battle.TryDeployUnitFromCard(partnerDef.Id, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(1), BaseLoadout);
        return (battle, catalog, DeployCard(bulwarkDef.Id));
    }

    private static CardInstance DeployCard(UnitDefId unitDefId) =>
        new(new CardInstanceId(50), new CardDefinition(
            new CardDefId($"card_{unitDefId.Value}"), "Deploy", "Deploys unit", FactionTags.Neutral,
            new CardCost(1), new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: unitDefId)),
            upgradeLevel: 0, enchantment: null, equippedItems: [], startingTier: PromotionTiers.Base);
}
