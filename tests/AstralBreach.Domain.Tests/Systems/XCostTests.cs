using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Systems.SystemsContent;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class XCostTests
{
    private static readonly CardInstanceId BaseNovaA = new(1);
    private static readonly CardInstanceId BaseNovaB = new(2);
    private static readonly CardInstanceId UpgradedNova = new(3);

    [Fact]
    public void BaseNovaSpendsAllEnergyAndDealsTwelvePerEnergyPlusPlasmaBurnToEveryEnemy()
    {
        (BattleAggregate battle, List<Unit> enemies) = CastBaseNova();

        // Base Astral Nova spent all 3 Energy and dealt 12 * 3 = 36 Flux damage + 2 Plasma Burn to all enemies.
        Assert.Equal(0.0, battle.Energy);
        Assert.Equal(2, enemies.Count);
        Assert.All(enemies, e =>
        {
            Assert.Equal(100 - 36, e.CurrentHp);
            Assert.Equal(2, e.Statuses.GetStacks(StatusType.PlasmaBurn));
        });
    }

    [Fact]
    public void UnupgradedNovaIsRejectedAtZeroEnergy()
    {
        (BattleAggregate battle, List<Unit> enemies) = CastBaseNova();

        CardPlayOutcome rejected = SystemsBattle.CardPlay().PlayCard(battle, BaseNovaB, null);

        Assert.False(rejected.Succeeded);
        Assert.Equal(BattleCommandError.XCostNeedsEnergy, rejected.Error);
        Assert.Contains(battle.Deck.Hand, c => c.Id == BaseNovaB);
        Assert.All(enemies, e => Assert.Equal(100 - 36, e.CurrentHp));
    }

    [Fact]
    public void UpgradedNovaSucceedsAtZeroEnergyWithXOfOne()
    {
        (BattleAggregate battle, List<Unit> enemies) = CastBaseNova();

        // Upgraded Astral Nova (UpgradeLevel = 1) succeeds even at 0 Energy with X = 0 + 1 = 1 (12 * 1 = 12 damage).
        CardPlayOutcome castUpgraded = SystemsBattle.CardPlay().PlayCard(battle, UpgradedNova, null);

        Assert.True(castUpgraded.Succeeded);
        Assert.Equal(0.0, battle.Energy);
        Assert.All(enemies, e => Assert.Equal(100 - 36 - 12, e.CurrentHp));
    }

    private static (BattleAggregate Battle, List<Unit> Enemies) CastBaseNova()
    {
        BattleAggregate battle = SystemsBattle.Create(new()
        {
            Cards = NovaCards(),
            Encounter = EnemiesAt("enc_two_enemies", (5, 1), (5, 3))
        });
        battle.BeginCommandPhase();

        // Spend 2 Energy so 3.0 remains, then the base Nova spends all of it.
        Assert.True(battle.TrySpendEnergy(2));
        Assert.Equal(3.0, battle.Energy);
        Assert.True(SystemsBattle.CardPlay().PlayCard(battle, BaseNovaA, null).Succeeded);

        return (battle, battle.GetAliveUnits(Faction.Enemy).OrderBy(u => u.Id).ToList());
    }

    private static List<CardInstance> NovaCards()
    {
        var astralNovaDef = new CardDefinition(
            new CardDefId("card_astral_nova"),
            "Astral Nova",
            "Spend all Energy (X): Deal 12xX Flux damage + 2 Plasma Burn to ALL enemies.",
            FactionTags.Neutral,
            new CardCost(Energy: 0, IsXCost: true),
            new CardPlay(
                CardType.Order,
                CardTargetRule.None,
                OrderEffects:
                [
                    TestSteps.DamageAllEnemiesPerX(12, fluxRatio: 0.4, plasmaBurn: 2)
                ]));

        return
        [
            new(BaseNovaA, astralNovaDef, upgradeLevel: 0, enchantment: null, equippedItems: [], PromotionTiers.Base),
            new(BaseNovaB, astralNovaDef, upgradeLevel: 0, enchantment: null, equippedItems: [], PromotionTiers.Base),
            new(UpgradedNova, astralNovaDef, upgradeLevel: 1, enchantment: null, equippedItems: [], PromotionTiers.Base)
        ];
    }
}
