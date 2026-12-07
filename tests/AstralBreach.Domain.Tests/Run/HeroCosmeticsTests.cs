using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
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
        new(CrownId, "Scrapyard Halo", "Zero-stat crown", CosmeticSlot.Crown, CosmeticRarity.Uncommon, new CosmeticLook(CosmeticStyle.HaloTorus, HexColor.Parse("#FF8C3B"), HexColor.Parse("#B8C4D4")), new CosmeticAcquisition(CosmeticSetId.MachVanguard, CosmeticUnlockRule.EliteAndBoss)),
        new(AuraId, "Corona Orbit", "Zero-stat aura", CosmeticSlot.Aura, CosmeticRarity.Mythic, new CosmeticLook(CosmeticStyle.CoronaRings, HexColor.Parse("#FFB347"), HexColor.Parse("#A66BFF")), new CosmeticAcquisition(CosmeticSetId.EclipseSolstice, CosmeticUnlockRule.ActBoss))
    ];

    private static CommanderDefinition CreateCommander() =>
        new(
            CmdId,
            0,
            CmdUnitId,
            "Vaelis",
            "aegis",
            new CommanderBlurb("Shield Marshal", "Test commander"),
            new StartingKit(new RelicDefId("relic_starter"), [new CardDefId("card_starter")]));

    private static UnitDefinition CreateCommanderUnit() =>
        new(
            CmdUnitId,
            "Vaelis",
            new UnitProfile(UnitClass.Commander, MovementArchetype.Bulwark, TargetingPriority.Nearest, Traits: []),
            new UnitStats(120, new UnitOffense(12, 10, 1.0, 0.0, 1.5), 2, new UnitMana(100, 10.0), 0.0, 1, 15),
            Reforming: false,
            new UnitKit(InnateTriggers: []));

    private static IReadOnlyList<CardDefinition> CreateCardPool() =>
    [
        new(new CardDefId("card_starter"), "Strike", "Starter", FactionTag: "aegis", new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.AnyEnemy), Rarity: CardRarity.Starter),
        new(new CardDefId("card_c1"), "Guard", "Common", FactionTag: "aegis", new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.AnyAlly), Rarity: CardRarity.Common),
        new(new CardDefId("card_c2"), "Pulse", "Common", FactionTags.Neutral, new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.AnyEnemy), Rarity: CardRarity.Common),
        new(new CardDefId("card_c3"), "Wave", "Common", FactionTag: "aegis", new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.AnyEnemy), Rarity: CardRarity.Rare)
    ];

    private static IReadOnlyList<RelicDefinition> CreateRelicPool() =>
    [
        new(new RelicDefId("relic_starter"), "Starter Core", "Desc", "aegis", Trigger: null, RelicRarity.Starter, new RelicPassiveModifiers(Battle: new RelicBattleModifiers(StartingCommanderShield: 10))),
        new(new RelicDefId("relic_elite"), "Elite Core", "Desc", "aegis", Trigger: null, RelicRarity.Common, new RelicPassiveModifiers(new RelicCommandModifiers(BonusMaxEnergy: 1))),
        new(new RelicDefId("relic_boss"), "Boss Core", "Desc", FactionTags.Neutral, Trigger: null, RelicRarity.Boss, new RelicPassiveModifiers(new RelicCommandModifiers(BonusEnergyPerPhase: 1)))
    ];

    private static IReadOnlyList<ItemDefinition> CreateItemPool() =>
    [
        new(new ItemDefId("item_armor"), "Alloy Plate", "Desc", ItemRarity.Common, new StatModifier { MaxHp = 20 })
    ];

    private static ActMap CreateNodeTestMap(int actNumber = 1)
    {
        var nodes = new List<MapNode>
        {
            new(new MapNodeId(1), new MapNodePlacement(0, 0), MapNodeType.Elite, new EncounterDefId("enc_elite"), EventId: null, NextNodeIds: [new MapNodeId(2)], Modifier: SectorModifier.Overclocked),
            new(new MapNodeId(2), new MapNodePlacement(1, 0), MapNodeType.Boss, new EncounterDefId("enc_boss"), EventId: null, NextNodeIds: [], Modifier: SectorModifier.None)
        };
        return new ActMap(actNumber, 2, 1, nodes, new MapNodeId(2));
    }

    private static TestContent CreateContent(params ActMap[] maps) =>
        TestContent.ForRun(CreateCommander(), CreateCommanderUnit(), CreateCardPool(), CreateRelicPool(), maps) with
        {
            Items = CreateItemPool().ToDictionary(static item => item.Id),
            Cosmetics = CreateCosmeticPool().ToDictionary(static cosmetic => cosmetic.Id)
        };

    [Fact]
    public void EliteDropRewardsCosmeticOnTopWithoutCompetingWithRelicOrGear()
    {
        ActMap map = CreateNodeTestMap();
        RunAggregate run = TestRuns.Start(CreateCommander(), map, 42UL, CreateContent(map));

        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 100, TestRuns.NoCosmetics));

        BattleRewardState? reward = run.PendingReward;
        Assert.NotNull(reward);
        Assert.NotNull(reward.MajorSpoils.Relic);
        Assert.NotNull(reward.MajorSpoils.Item);
        Assert.NotNull(reward.CosmeticReward);

        // The cosmetic is collected when the battle completes, not claimed, so it never locks out the relic or the gear.
        Assert.Equal(RunOperationError.None, run.ClaimRewardRelic());
        Assert.Equal(RunOperationError.None, run.ClaimRewardItem());
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
    }

    [Fact]
    public void BossVictoriesGuaranteeAdditiveCosmeticTrophyDrops()
    {
        ActMap map = CreateNodeTestMap();
        RunAggregate run = TestRuns.Start(CreateCommander(), map, 77UL, CreateContent(map));

        WinTheActsBoss(run);
        Assert.Equal(RunPhase.ActTransition, run.Phase);
        Assert.NotNull(run.PendingActTransition?.CosmeticReward);

        // Final Act 3 boss drops VictoryCosmeticReward cleanly.
        for (int act = 2; act <= RunActs.Total; act++)
        {
            Assert.Equal(RunOperationError.None, run.AdvanceToNextAct(CreateNodeTestMap(act)));
            WinTheActsBoss(run);
        }

        Assert.Equal(RunPhase.Victory, run.Phase);
        Assert.NotNull(run.VictoryCosmeticReward);
    }

    [Fact]
    public void MetaProfileCosmeticUnlockEquipAndUnequipMaintainImmutability()
    {
        HeroCosmeticDefinition crown = CreateCosmeticPool()[0];
        HeroCosmeticDefinition aura = CreateCosmeticPool()[1];
        MetaProfile profile = MetaProfile.Empty
            .UnlockCosmetic(CrownId)
            .UnlockCosmetic(CrownId); // idempotent

        Assert.Single(profile.UnlockedCosmeticIds);
        Assert.Throws<InvalidOperationException>(() => profile.EquipCosmetic(CmdId, aura)); // still locked
        Assert.Empty(profile.GetEquippedCosmetics(CmdId));

        profile = profile
            .UnlockCosmetic(AuraId)
            .EquipCosmetic(CmdId, crown)
            .EquipCosmetic(CmdId, aura);

        Assert.True(profile.IsCosmeticUnlocked(CrownId));
        Assert.True(profile.IsCosmeticUnlocked(AuraId));
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> eq = profile.GetEquippedCosmetics(CmdId);
        Assert.Equal(CrownId, eq[CosmeticSlot.Crown]);
        Assert.Equal(AuraId, eq[CosmeticSlot.Aura]);

        MetaProfile unequipped = profile.ClearCosmetic(CmdId, CosmeticSlot.Crown);
        Assert.False(unequipped.GetEquippedCosmetics(CmdId).ContainsKey(CosmeticSlot.Crown));
        Assert.Equal(AuraId, unequipped.GetEquippedCosmetics(CmdId)[CosmeticSlot.Aura]);
    }

    [Fact]
    public void EquippingWhatASlotAlreadyHoldsLeavesTheProfileAsItIs()
    {
        HeroCosmeticDefinition crown = CreateCosmeticPool()[0];
        MetaProfile dressed = MetaProfile.Empty.UnlockCosmetic(CrownId).EquipCosmetic(CmdId, crown);

        Assert.Same(dressed, dressed.EquipCosmetic(CmdId, crown));
        Assert.Same(dressed, dressed.ClearCosmetic(CmdId, CosmeticSlot.Aura));
        MetaProfile undressed = MetaProfile.Empty;
        Assert.Same(undressed, undressed.ClearCosmetic(CmdId, CosmeticSlot.Crown));
    }

    [Fact]
    public void MetaProfileValueEqualityAndHashCodeMatchForEqualProfiles()
    {
        HeroCosmeticDefinition crown = CreateCosmeticPool()[0];
        MetaProfile first = MetaProfile.Empty.UnlockCosmetic(CrownId).EquipCosmetic(CmdId, crown);
        MetaProfile second = MetaProfile.Empty.UnlockCosmetic(CrownId).EquipCosmetic(CmdId, crown);

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, second.ClearCosmetic(CmdId, CosmeticSlot.Crown));
    }

    /// <summary>Wins the act's elite, leaves its spoils, then wins its boss.</summary>
    private static void WinTheActsBoss(RunAggregate run)
    {
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, run.CurrentHp, TestRuns.NoCosmetics));
        Assert.Equal(RunOperationError.None, run.FinishRewardAndReturnToMap());
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(2)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, run.CurrentHp, TestRuns.NoCosmetics));
    }
}
