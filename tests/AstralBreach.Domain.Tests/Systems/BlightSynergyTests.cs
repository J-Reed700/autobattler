using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Systems.SystemsContent;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class BlightSynergyTests
{
    private readonly CombatTickService _tickService = SystemsBattle.TickService();

    [Fact]
    public void BlightTierOneSetsThreeFluxPerStack()
    {
        (BattleAggregate battle, _) = ClashWithBlightedEnemy();

        Assert.Equal(1, TraitSynergyService.GetTier(battle.SynergiesOf(Faction.Player).Active, UnitTrait.Blight));
        Assert.Equal(3, battle.SynergiesOf(Faction.Player).BlightDotPerStack);
    }

    [Fact]
    public void BlightBurnsNothingBeforeTheFirstSecondPasses()
    {
        (BattleAggregate battle, Unit enemy) = ClashWithBlightedEnemy();

        StepTicks(battle, 19);

        Assert.Equal(100, enemy.CurrentHp);
        Assert.Equal(4, enemy.Statuses.GetStacks(StatusType.Blight));
    }

    [Fact]
    public void BlightBurnsStacksTimesThreeFluxAtTickTwentyAndDecaysOneStack()
    {
        (BattleAggregate battle, Unit enemy) = ClashWithBlightedEnemy();

        // Tick 20 (1.0s): 4 Blight stacks * 3 Flux/stack = 12 Flux damage, then decays 1 stack (4 -> 3).
        StepTicks(battle, 20);

        Assert.Equal(88, enemy.CurrentHp);
        Assert.Equal(3, enemy.Statuses.GetStacks(StatusType.Blight));
    }

    [Fact]
    public void BlightBurnsTheRemainingStacksAgainAtTickForty()
    {
        (BattleAggregate battle, Unit enemy) = ClashWithBlightedEnemy();

        // Tick 40 (2.0s): 3 Blight stacks * 3 Flux/stack = 9 Flux damage, then decays 1 stack (3 -> 2).
        StepTicks(battle, 40);

        Assert.Equal(79, enemy.CurrentHp);
        Assert.Equal(2, enemy.Statuses.GetStacks(StatusType.Blight));
    }

    private void StepTicks(BattleAggregate battle, int ticks)
    {
        for (int t = 1; t <= ticks; t++)
        {
            _tickService.StepTick(battle);
        }
    }

    private static (BattleAggregate Battle, Unit Enemy) ClashWithBlightedEnemy()
    {
        var blight1Id = new UnitDefId("blight_spitter");
        var blight2Id = new UnitDefId("plague_harvester");
        UnitStats spitterStats = DefaultStats with { Offense = DefaultStats.Offense with { Attack = 0 }, Mana = DefaultStats.Mana with { Max = 0 }, Range = 0 };
        Dictionary<UnitDefId, UnitDefinition> units = BaseUnitCatalog();
        units[blight1Id] = UnitDef(blight1Id, UnitClass.Champion, spitterStats, traits: [UnitTrait.Blight]);
        units[blight2Id] = UnitDef(blight2Id, UnitClass.Champion, spitterStats, traits: [UnitTrait.Blight]);

        CardDefinition c1 = DeployCard("c_b1", blight1Id);
        CardDefinition c2 = DeployCard("c_b2", blight2Id);
        BattleAggregate battle = SystemsBattle.Create(new()
        {
            Cards = [CardInstance.Unmodified(new CardInstanceId(1), c1), CardInstance.Unmodified(new CardInstanceId(2), c2)],
            UnitCatalog = units
        });
        battle.BeginCommandPhase();

        CardPlayService cardPlay = SystemsBattle.CardPlay();
        cardPlay.PlayCard(battle, battle.Deck.Hand.First(c => c.Definition.Id == c1.Id).Id, HexCoord.FromOffset(1, 2));
        cardPlay.PlayCard(battle, battle.Deck.Hand.First(c => c.Definition.Id == c2.Id).Id, HexCoord.FromOffset(1, 3));

        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        battle.ApplyStatus(battle.PlayerCommanderId, enemy.Id, StatusType.Blight, 4);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        return (battle, enemy);
    }
}
