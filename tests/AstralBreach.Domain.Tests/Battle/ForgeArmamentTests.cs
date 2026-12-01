using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>Whom the Forge synergy's armament shields as an augment is fitted.</summary>
public sealed class ForgeArmamentTests
{
    private static readonly AugmentDefId PlainId = new("aug_net_plain");

    /// <summary>An enemy reads only its own side's Forge, which shields no armament, so the player's Forge squad brings it none.</summary>
    [Fact]
    public void AnAugmentFittedToAnEnemyBringsItNoArmament()
    {
        BattleAggregate battle = BesideAForgeSquad();
        Assert.True(battle.SynergiesOf(Faction.Player).ForgeArmamentShield > 0);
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
            .WithTraits(UnitTrait.Forge)
            .Build();
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(commander)
            .WithUnit(new UnitDefinitionBuilder().Named(allyId, "Net Forge Ally").WithTraits(UnitTrait.Forge).Build())
            .WithAugment(PlainId, new TriggerDefinition(PlainId, "Net Plain", "", new TriggerReaction("", TriggerPriority.Augment, false, false, []), new TriggerAttachment()))
            .Build();
        Assert.NotNull(battle.DeployUnitFromCard(allyId, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(1)));
        return battle;
    }
}
