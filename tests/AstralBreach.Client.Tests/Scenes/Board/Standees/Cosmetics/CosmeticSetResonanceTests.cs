using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Cosmetics;

public sealed class CosmeticSetResonanceTests
{
    [Fact]
    public void ResonanceGrowsFromNoSetToAPartialSetToACompleteOne()
    {
        var partial = new ActiveCosmeticSetSnapshot(CosmeticSetId.MachVanguard, 2, 4, IsComplete: false);
        var complete = new ActiveCosmeticSetSnapshot(CosmeticSetId.MachVanguard, 4, 4, IsComplete: true);

        float none = CosmeticSetResonance.Of(null);

        Assert.Equal(0.0f, none);
        Assert.True(CosmeticSetResonance.Of(partial) > none);
        Assert.True(CosmeticSetResonance.Of(complete) > CosmeticSetResonance.Of(partial));
    }
}
