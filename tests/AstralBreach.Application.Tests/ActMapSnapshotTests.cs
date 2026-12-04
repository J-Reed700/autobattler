using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests;

/// <summary>The act map snapshot names the floors the layout fixes, so a screen never writes them down.</summary>
public sealed class ActMapSnapshotTests
{
    [Fact]
    public void TheVaultTheForgeAndTheBossSitOnTheFloorsTheLayoutFixes()
    {
        Assert.Equal(ActMapLayout.MidActVaultFloor, ActMapSnapshot.VaultFloor);
        Assert.Equal(ActMapLayout.PreBossForgeFloor, ActMapSnapshot.ForgeFloor);
        Assert.Equal(ActMapLayout.BossFloor, ActMapSnapshot.BossFloor);
    }
}
