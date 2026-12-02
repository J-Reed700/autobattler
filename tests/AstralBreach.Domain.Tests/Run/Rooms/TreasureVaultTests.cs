using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>The treasure vault of an act-two map: what it offers and what its salvage cache pays.</summary>
public sealed class TreasureVaultTests
{
    private readonly RunAggregate _run = VaultAndArmoryRun.Start();

    public TreasureVaultTests()
    {
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
    }

    [Fact]
    public void EnteringAVaultOpensItWithAnItemAndARelicOffered()
    {
        Assert.Equal(RunPhase.TreasureVault, _run.Phase);
        Assert.NotNull(_run.ActiveVault);
        Assert.NotNull(_run.ActiveVault!.OfferedItemId);
        Assert.NotNull(_run.ActiveVault.OfferedRelicId);
    }

    [Fact]
    public void ClaimingTheSalvageCachePaysSalvageAndLeavesTheVault()
    {
        Assert.Equal(RunOperationError.None, _run.ClaimVaultSalvageCache());
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
        Assert.True(_run.Salvage > 80);
    }

    [Fact]
    public void ClaimingTheSalvageCacheUpgradesACard()
    {
        Assert.Equal(RunOperationError.None, _run.ClaimVaultSalvageCache());

        Assert.Contains(_run.Deck, static c => c.UpgradeLevel > 0);
    }
}
