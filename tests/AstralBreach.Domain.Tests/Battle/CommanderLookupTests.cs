using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>Which unit leads a side: the one that side's own triggers act from.</summary>
public sealed class CommanderLookupTests
{
    /// <summary>An enemy side led by a commander rather than a boss is led by that commander.</summary>
    [Fact]
    public void AnEnemyCommanderLeadsTheEnemySide()
    {
        UnitDefId enemyCommanderId = new("unit_net_enemy_commander");
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(new UnitDefinitionBuilder().Named(enemyCommanderId, "Net Enemy Commander").OfClass(UnitClass.Commander).Build())
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(enemyCommanderId, 6, 1, StartingTier: PromotionTiers.Base))
            .Build();
        Unit enemyCommander = Assert.Single(battle.GetAliveUnits(Faction.Enemy), unit => unit.IsCommander);

        Assert.Same(enemyCommander, battle.GetCommander(Faction.Enemy));
    }
}
