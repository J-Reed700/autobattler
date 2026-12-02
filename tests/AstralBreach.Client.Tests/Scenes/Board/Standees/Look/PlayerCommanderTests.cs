using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class PlayerCommanderTests
{
    [Fact]
    public void ThePlayersCommanderIsThePlayerCommander() =>
        Assert.True(PlayerCommander.Is(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Commander)));

    [Fact]
    public void AnEnemyCommanderIsNot() =>
        Assert.False(PlayerCommander.Is(StandeeUnits.Of(Faction.Enemy).AsClass(UnitClass.Commander)));

    [Fact]
    public void APlayerChampionIsNot() =>
        Assert.False(PlayerCommander.Is(StandeeUnits.Of(Faction.Player)));
}
