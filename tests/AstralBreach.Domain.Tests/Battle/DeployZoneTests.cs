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

    /// <summary>The commander widens the zone to the hexes beside it wherever it stands, past the starting columns too.</summary>
    [Fact]
    public void TheCommanderWidensTheZoneToTheHexesBesideItAfterLeavingTheStartingColumns()
    {
        var builder = new BattleBuilder();
        BattleAggregate battle = builder.Build();
        HexCoord besideTheCommander = HexCoord.FromOffset(3, 2);
        Assert.False(battle.IsValidPlayerDeployZoneHex(besideTheCommander));

        builder.Grid.RelocateUnit(battle.PlayerCommanderId, HexCoord.FromOffset(2, 2));

        Assert.True(battle.IsValidPlayerDeployZoneHex(besideTheCommander));
    }

    /// <summary>A player Banner widens the zone to the hexes beside it, past the starting columns.</summary>
    [Fact]
    public void APlayerBannerWidensTheZoneToTheHexesBesideIt()
    {
        UnitDefId bannerId = new("unit_net_player_banner");
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(new UnitDefinitionBuilder().Named(bannerId, "Net Player Banner").OfClass(UnitClass.Banner).Build())
            .Build();
        HexCoord besideTheBanner = HexCoord.FromOffset(3, 0);
        Assert.False(battle.IsValidPlayerDeployZoneHex(besideTheBanner));

        Assert.NotNull(battle.TryDeployUnitFromCard(bannerId, Faction.Player, HexCoord.FromOffset(2, 0), new CardInstanceId(1), DeployedCardLoadouts.Plain));

        Assert.True(battle.IsValidPlayerDeployZoneHex(besideTheBanner));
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
