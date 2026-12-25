using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Lighting;

namespace AstralBreach.Client.Tests.Scenes.Board.Lighting;

public sealed class PolarityPresenceTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PolarityPresenceMatchesTheBattleFlowSnapshot(bool isActive)
    {
        BattleSnapshot battle = TestBattle.With();
        battle = battle with { Flow = battle.Flow with { IsPolarityActive = isActive } };

        Assert.Equal(isActive, PolarityPresence.IsActive(battle));
    }
}
