using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class HeroCosmeticsTests
{
    private static readonly CommanderDefId CmdId = new("vaelis");
    private static readonly UnitDefId CmdUnitId = new("commander_vaelis");
    private static readonly CosmeticDefId CrownId = new("cos_crown_scrapyard_halo");
    private static readonly CosmeticDefId AuraId = new("cos_aura_solar_corona");

    private static IReadOnlyList<HeroCosmeticDefinition> CreateCosmeticPool() =>
    [
        new(CrownId, "Scrapyard Halo", "Zero-stat crown", CosmeticSlot.Crown, CosmeticRarity.Uncommon, "halo_torus", "#FF8C3B", "#B8C4D4"),
        new(AuraId, "Corona Orbit", "Zero-stat aura", CosmeticSlot.Aura, CosmeticRarity.Mythic, "corona_rings", "#FFB347", "#A66BFF")
    ];

    private static CommanderDefinition CreateCommander() =>
        new(
            CmdId,
            CmdUnitId,
            "Vaelis",
            "Shield Marshal",
            "aegis",
            "Test commander",
            new RelicDefId("relic_starter"),
            [new CardDefId("card_starter")]);

    private static UnitDefinition CreateCommanderUnit() =>
        new(
            CmdUnitId,
            "Vaelis",
            UnitClass.Commander,
            MovementArchetype.Bulwark,
            TargetingPriority.Nearest,
            new UnitStats(120, 12, 10, 1.0, 2, 100, 10.0, 0.0, 1.5, 0.0, 1, 15),
            Reforming: false);

    private static IReadOnlyList<CardDefinition> CreateCardPool() =>
    [
        new(new CardDefId("card_starter"), "Strike", "Starter", CardType.Order, 1, CardTargetRule.AnyEnemy, FactionTag: "aegis", Rarity: CardRarity.Starter),
        new(new CardDefId("card_c1"), "Guard", "Common", CardType.Order, 1, CardTargetRule.AnyAlly, FactionTag: "aegis", Rarity: CardRarity.Common),
        new(new CardDefId("card_c2"), "Pulse", "Common", CardType.Order, 1, CardTargetRule.AnyEnemy, FactionTag: "neutral", Rarity: CardRarity.Common),
        new(new CardDefId("card_c3"), "Wave", "Common", CardType.Order, 1, CardTargetRule.AnyEnemy, FactionTag: "aegis", Rarity: CardRarity.Rare)
    ];

    private static IReadOnlyList<RelicDefinition> CreateRelicPool() =>
    [
        new(new RelicDefId("relic_starter"), "Starter Core", "Desc", Trigger: null, RelicRarity.Starter, "aegis", new RelicPassiveModifiers(StartingCommanderShield: 10)),
        new(new RelicDefId("relic_elite"), "Elite Core", "Desc", Trigger: null, RelicRarity.Common, "aegis", new RelicPassiveModifiers(BonusMaxEnergy: 1)),
        new(new RelicDefId("relic_boss"), "Boss Core", "Desc", Trigger: null, RelicRarity.Boss, "neutral", new RelicPassiveModifiers(BonusEnergyPerPhase: 1))
    ];

    private static IReadOnlyList<ItemDefinition> CreateItemPool() =>
    [
        new(new ItemDefId("item_armor"), "Alloy Plate", "Desc", ItemRarity.Common, BonusMaxHp: 20)
    ];

    private static ActMap CreateNodeTestMap()
    {
        var nodes = new List<MapNode>
        {
            new(new MapNodeId(1), 0, 0, MapNodeType.Elite, EncounterId: new EncounterDefId("enc_elite"), EventId: null, NextNodeIds: [new MapNodeId(2)], Modifier: SectorModifier.Overclocked),
            new(new MapNodeId(2), 1, 0, MapNodeType.Boss, EncounterId: new EncounterDefId("enc_boss"), EventId: null, NextNodeIds: [], Modifier: SectorModifier.None)
        };
        return new ActMap(1, 2, 1, nodes, new MapNodeId(2));
    }

    [Fact]
    public void EliteDropRewardsCosmeticOnTopWithoutCompetingWithRelicOrGear()
    {
        ActMap map = CreateNodeTestMap();
        RunAggregate run = RunAggregate.StartNew(CreateCommander(), CreateCommanderUnit(), BattleModeKind.TacticalClash, 42UL, map, itemPool: []);
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();
        IReadOnlyList<ItemDefinition> items = CreateItemPool();
        IReadOnlyList<HeroCosmeticDefinition> cosmetics = CreateCosmeticPool();

        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1), cards, relics, items));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 100, cards, relics, items, cosmetics));

        BattleRewardState? reward = run.PendingReward;
        Assert.NotNull(reward);
        Assert.NotNull(reward.RelicReward);
        Assert.NotNull(reward.ItemReward);
        Assert.NotNull(reward.CosmeticReward);

        // Claiming Cosmetic must NEVER lock out Relic or Gear.
        Assert.Equal(RunOperationError.None, run.ClaimRewardCosmetic());
        Assert.Equal(RunOperationError.None, run.ClaimRewardRelic());
        Assert.Equal(RunOperationError.None, run.ClaimRewardItem());
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
    }

    [Fact]
    public void BossVictoriesGuaranteeAdditiveCosmeticTrophyDrops()
    {
        ActMap map = CreateNodeTestMap();
        RunAggregate baseRun = RunAggregate.StartNew(CreateCommander(), CreateCommanderUnit(), BattleModeKind.TacticalClash, 77UL, map, itemPool: []);
        IReadOnlyList<CardDefinition> cards = CreateCardPool();
        IReadOnlyList<RelicDefinition> relics = CreateRelicPool();
        IReadOnlyList<HeroCosmeticDefinition> cosmetics = CreateCosmeticPool();

        RunAggregate bossRun = RunAggregate.FromMemento(
            baseRun.ToMemento() with { CurrentNodeId = new MapNodeId(2), Phase = RunPhase.InBattle },
            CreateCommander(),
            map);
        Assert.Equal(RunOperationError.None, bossRun.CompleteBattle(BattleOutcome.Victory, 95, cards, relics, cosmeticPool: cosmetics));
        Assert.Equal(RunPhase.ActTransition, bossRun.Phase);
        Assert.NotNull(bossRun.PendingActTransition?.CosmeticReward);

        // Final Act 3 boss drops VictoryCosmeticReward cleanly.
        RunMemento act3Memento = bossRun.ToMemento() with { ActNumber = RunAggregate.TotalActs, Phase = RunPhase.InBattle };
        RunAggregate act3Run = RunAggregate.FromMemento(act3Memento, CreateCommander(), map);
        Assert.Equal(RunOperationError.None, act3Run.CompleteBattle(BattleOutcome.Victory, 90, cards, relics, cosmeticPool: cosmetics));
        Assert.Equal(RunPhase.Victory, act3Run.Phase);
        Assert.NotNull(act3Run.VictoryCosmeticReward);
    }

    [Fact]
    public void MetaProfileCosmeticUnlockEquipAndUnequipMaintainImmutability()
    {
        MetaProfile profile = MetaProfile.Empty
            .UnlockCosmetic(CrownId)
            .UnlockCosmetic(CrownId); // idempotent

        Assert.Single(profile.SafeUnlockedCosmeticIds);
        Assert.Throws<InvalidOperationException>(() => profile.EquipCosmetic(CmdId, CosmeticSlot.Aura, AuraId)); // still locked
        Assert.Empty(profile.GetEquippedCosmetics(CmdId));

        profile = profile
            .UnlockCosmetic(AuraId)
            .EquipCosmetic(CmdId, CosmeticSlot.Crown, CrownId)
            .EquipCosmetic(CmdId, CosmeticSlot.Aura, AuraId);

        Assert.True(profile.IsCosmeticUnlocked(CrownId));
        Assert.True(profile.IsCosmeticUnlocked(AuraId));
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> eq = profile.GetEquippedCosmetics(CmdId);
        Assert.Equal(CrownId, eq[CosmeticSlot.Crown]);
        Assert.Equal(AuraId, eq[CosmeticSlot.Aura]);

        MetaProfile unequipped = profile.EquipCosmetic(CmdId, CosmeticSlot.Crown, null);
        Assert.False(unequipped.GetEquippedCosmetics(CmdId).ContainsKey(CosmeticSlot.Crown));
        Assert.Equal(AuraId, unequipped.GetEquippedCosmetics(CmdId)[CosmeticSlot.Aura]);
    }

    [Fact]
    public void EquippingWhatASlotAlreadyHoldsLeavesTheProfileAsItIs()
    {
        MetaProfile dressed = MetaProfile.Empty.UnlockCosmetic(CrownId).EquipCosmetic(CmdId, CosmeticSlot.Crown, CrownId);

        Assert.Same(dressed, dressed.EquipCosmetic(CmdId, CosmeticSlot.Crown, CrownId));
        Assert.Same(dressed, dressed.EquipCosmetic(CmdId, CosmeticSlot.Aura, cosmeticId: null));
        MetaProfile undressed = MetaProfile.Empty;
        Assert.Same(undressed, undressed.EquipCosmetic(CmdId, CosmeticSlot.Crown, cosmeticId: null));
    }
}
