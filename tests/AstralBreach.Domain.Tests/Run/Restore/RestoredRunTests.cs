using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// A restored run is the run it was saved from: it plays on to the same states, drawing the same random steps and
/// giving out the same run-card IDs.
/// </summary>
public sealed class RestoredRunTests
{
    [Fact]
    public void ARestoredRunPlaysOnAsTheRunItWasSavedFrom()
    {
        RunPlayer original = RunPlayer.Start(RestoreFixture.Seed, RestoreContent.CommanderUnit, breachDepth: 0)
            .SelectVia(RestoreFixture.NodeOf(MapNodeType.VoidMarket));
        RunPlayer restored = RunPlayer.Playing(RestoreFixture.Restore(original.Memento(), RestoreFixture.Map));

        foreach (RunPlayer player in (RunPlayer[])[original, restored])
        {
            player.Do(player.Run.RerollShop(RestoreContent.Cards, RestoreContent.Relics, RestoreContent.Items)).Do(player.Run.LeaveShop());
            player.SelectVia(player.Run.Map.GetNode(player.Run.Map.BossNodeId)).WinBattle();
        }

        Assert.Equivalent(original.Memento(), restored.Memento(), strict: true);
        ulong[] salts = [0x1111UL, 0x2222UL, 0x3333UL];
        Assert.Equal(salts.Select(original.Run.DeriveStepSeed), salts.Select(restored.Run.DeriveStepSeed));
    }
}
