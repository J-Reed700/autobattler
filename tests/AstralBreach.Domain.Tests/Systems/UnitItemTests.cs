using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Systems.SystemsContent;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class UnitItemTests
{
    private static readonly ItemDefinition ThornsCarapace = new(
        new ItemDefId("item_thorns_carapace"),
        "Thorns Carapace",
        "+30 Max HP, +4 Armor, and 6 Thorns damage.",
        ItemRarity.Common,
        new StatModifier { MaxHp = 30, Armor = 4 },
        Passives: new ItemPassives(ThornsDamage: 6));

    [Fact]
    public void ThornsCarapaceRaisesItsHoldersStatsAndGrantsThornsToBothItsHolderAndAnEnemyThatEquipsIt()
    {
        (_, Unit playerBulwark, Unit enemy) = ArmBothSidesWithThorns();

        Assert.Equal(140, playerBulwark.Stats.MaxHp); // 110 + 30
        Assert.Equal(9, playerBulwark.Stats.Armor);    // 5 + 4
        Assert.Equal(6, playerBulwark.ThornsDamage);
        Assert.Equal(6, enemy.ThornsDamage);
    }

    [Fact]
    public void ThornsCarapaceReflectsFluxDamageWithoutInfiniteRecursionWhenBothUnitsHaveThorns()
    {
        (BattleAggregate battle, Unit playerBulwark, Unit enemy) = ArmBothSidesWithThorns();
        int enemyHpBefore = enemy.CurrentHp;
        int playerHpBefore = playerBulwark.CurrentHp;

        // Enemy basic attack (isAbilityDamage: false) hits playerBulwark for 12 Kinetic -> mitigated to 3 HP damage (12 - 9 Armor).
        // PlayerBulwark's Thorns reflects 6 Flux back to enemy WITHOUT triggering enemy's Thorns in an infinite loop!
        battle.DealDamage(enemy.Id, playerBulwark.Id, 12, DamageType.Kinetic, DamageOrigin.Attack);

        Assert.Equal(playerHpBefore - 3, playerBulwark.CurrentHp);
        Assert.Equal(enemyHpBefore - 6, enemy.CurrentHp);
    }

    [Fact]
    public void ExecutionersEdgeExecutesNonBossAtEighteenPercentAndRespectsHalfThresholdForBosses()
    {
        var execEdge = new ItemDefinition(
            new ItemDefId("item_executioners_edge"),
            "Executioner's Edge",
            "Executes enemies at <= 18% HP.",
            ItemRarity.Rare,
            new StatModifier { Attack = 8, CritChance = 0.20 },
            Passives: new ItemPassives(ExecuteThresholdPercent: 0.18));

        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_exec_test"),
            "Execute Test",
            [
                new EnemySpawnSpec(EnemyDummyId, 5, 1, StartingTier: PromotionTiers.Base),
                new EnemySpawnSpec(EnemyBossId, 5, 3, StartingTier: PromotionTiers.Base)
            ],
            BattlefieldLayout.Standard7x6,
            EncounterTier.Boss);

        BattleAggregate battle = SystemsBattle.Create(new() { Encounter = encounter, CommanderItems = [execEdge] });
        Unit commander = battle.PlayerCommander;
        Assert.Equal(0.18, commander.ExecuteThresholdPercent, precision: 6);

        Unit nonBoss = battle.GetAliveUnits(Faction.Enemy).First(u => !u.IsBoss);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).First(u => u.IsBoss);

        // Non-boss (100 MaxHp): hit for 82 -> 18 HP (18% <= 18%) -> executed immediately!
        battle.DealDamage(commander.Id, nonBoss.Id, 82, DamageType.True, DamageOrigin.Ability);
        Assert.False(nonBoss.IsAlive);
        Assert.Equal(0, nonBoss.CurrentHp);

        // Boss (100 MaxHp, half threshold = 9%): hit for 85 -> 15 HP (15% > 9%) -> NOT executed!
        battle.DealDamage(commander.Id, boss.Id, 85, DamageType.True, DamageOrigin.Ability);
        Assert.True(boss.IsAlive);
        Assert.Equal(15, boss.CurrentHp);

        // Boss hit for 6 more -> 9 HP (9% <= 9%) -> executed immediately!
        battle.DealDamage(commander.Id, boss.Id, 6, DamageType.True, DamageOrigin.Ability);
        Assert.False(boss.IsAlive);
        Assert.Equal(0, boss.CurrentHp);
    }

    [Fact]
    public void ManaPrismStartsUnitAtFiftyPercentManaAndBoostsManaRegen()
    {
        var manaPrism = new ItemDefinition(
            new ItemDefId("item_mana_prism"),
            "Mana Prism",
            "+5.0 Mana Regen and starts battle with 50% Mana.",
            ItemRarity.Common,
            new StatModifier { ManaRegen = 5.0 },
            new LoadoutOpening(StartingManaPercent: 0.50));

        var unitCardDef = new CardDefinition(
            new CardDefId("card_aegis_bulwark"),
            "Aegis Bulwark",
            "Deploy Bulwark",
            FactionTags.Neutral,
            new CardCost(1),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: AegisBulwarkId));

        Dictionary<UnitDefId, UnitDefinition> units = BaseUnitCatalog();
        UnitDefinition aegisBulwark = units[AegisBulwarkId];
        units[AegisBulwarkId] = aegisBulwark with { BaseStats = aegisBulwark.BaseStats with { Mana = new UnitMana(Max: 80, Regen: 2.0) } };

        var cards = new List<CardInstance>
        {
            new(new CardInstanceId(1), unitCardDef, upgradeLevel: 0, enchantment: null, equippedItems: [manaPrism], PromotionTiers.Base)
        };

        BattleAggregate battle = SystemsBattle.Create(new() { Cards = cards, UnitCatalog = units });
        battle.BeginCommandPhase();

        var cardPlay = SystemsBattle.CardPlay();
        CardPlayOutcome deployed = cardPlay.PlayCard(battle, battle.Deck.Hand[0].Id, HexCoord.FromOffset(2, 2));
        Assert.True(deployed.Succeeded);

        Unit bulwark = battle.GetUnit(deployed.AffectedUnitId!.Value)!;
        Assert.Equal(40.0, bulwark.Mana, precision: 6); // 50% of 80 MaxMana
        Assert.Equal(7.0, bulwark.EffectiveManaRegen, precision: 6); // 2.0 base + 5.0 item
    }

    private static (BattleAggregate Battle, Unit PlayerBulwark, Unit Enemy) ArmBothSidesWithThorns()
    {
        var cards = new List<CardInstance>
        {
            new(new CardInstanceId(1), DeployCard("card_aegis_bulwark", AegisBulwarkId), upgradeLevel: 0, enchantment: null, equippedItems: [ThornsCarapace], PromotionTiers.Base)
        };

        BattleAggregate battle = SystemsBattle.Create(new() { Cards = cards });
        battle.BeginCommandPhase();

        CardPlayOutcome deployed = SystemsBattle.CardPlay().PlayCard(battle, battle.Deck.Hand[0].Id, HexCoord.FromOffset(2, 2));
        Assert.True(deployed.Succeeded);

        Unit playerBulwark = battle.GetUnit(deployed.AffectedUnitId!.Value)!;
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        enemy.ApplyItem(ThornsCarapace); // Both units have Thorns = 6!
        return (battle, playerBulwark, enemy);
    }
}
