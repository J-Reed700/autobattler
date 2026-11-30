using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>Whom the Forge synergy's armament shields as an augment is fitted.</summary>
public sealed class ForgeArmamentTests
{
    private static readonly AugmentDefId PlainId = new("aug_net_plain");

    /// <summary>The armament is the player's synergy, so an augment fitted to an enemy brings that enemy no shield.</summary>
    [Fact]
    public void AnAugmentFittedToAnEnemyBringsItNoArmament()
    {
        BattleAggregate battle = BesideAForgeSquad();
        Assert.True(TraitSynergyService.GetForgeArmamentShield(battle.ActivePlayerTraits) > 0);
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));

        Assert.True(battle.AttachAugment(enemy.Id, PlainId));

        Assert.Equal(0, enemy.Shield);
    }

    /// <summary>The commander and an ally, two different Forge units, reach the synergy's first tier.</summary>
    private static BattleAggregate BesideAForgeSquad()
    {
        UnitDefId allyId = new("unit_net_forge_ally");
        UnitDefinition commander = new UnitDefinitionBuilder()
            .Named(BattleBuilder.CommanderId, "Net Commander")
            .OfClass(UnitClass.Commander)
            .Build() with { Traits = [UnitTrait.Forge] };
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(commander)
            .WithUnit(new UnitDefinitionBuilder().Named(allyId, "Net Forge Ally").Build() with { Traits = [UnitTrait.Forge] })
            .WithAugment(PlainId, new TriggerDefinition(PlainId, "Net Plain", "", "", TriggerPriority.Augment, false, false, []))
            .Build();
        Assert.NotNull(battle.DeployUnitFromCard(allyId, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(1)));
        return battle;
    }
}
