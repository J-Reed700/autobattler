using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>Which hexes lie in the player's deploy zone.</summary>
public sealed class DeployZoneTests
{
    /// <summary>A hex off the board is outside the zone, even beside the commander, whose neighbours are otherwise in it.</summary>
    [Fact]
    public void AHexOffTheBoardIsOutsideTheZoneEvenBesideTheCommander()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        (int column, int row) = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value.ToOffset();
        Assert.Equal(0, column);

        Assert.False(battle.IsValidPlayerDeployZoneHex(HexCoord.FromOffset(column - 1, row)));
    }

    /// <summary>Only the player's own Banners widen the zone: a hex past the starting columns beside an enemy Banner stays outside it.</summary>
    [Fact]
    public void AnEnemyBannerWidensNoZone()
    {
        UnitDefId bannerId = new("unit_net_enemy_banner");
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(new UnitDefinitionBuilder().Named(bannerId, "Net Enemy Banner").OfClass(UnitClass.Banner).Build())
            .WithSpawns(new EnemySpawnSpec(bannerId, 4, 0, StartingTier: PromotionTiers.Base))
            .Build();
        Assert.NotNull(battle.Grid.GetOccupant(HexCoord.FromOffset(4, 0)));

        Assert.False(battle.IsValidPlayerDeployZoneHex(HexCoord.FromOffset(3, 0)));
    }
}
