using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Primitives;

public sealed class CosmeticSlotsTests
{
    // A fifth slot is a design change: it needs a set piece for every set and a place on the standee, so it fails here first.
    [Fact]
    public void ACommanderWearsCosmeticsInFourSlots() => Assert.Equal(4, CosmeticSlots.Count);
}
