using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Primitives;

public sealed class StatusTypesTests
{
    // The state hash mixes stacks status by status in this order, so a status left out or moved changes every hash.
    [Fact]
    public void EveryStatusIsListedOnceInTheOrderTheEnumDeclaresThem() =>
        Assert.Equal(Enum.GetValues<StatusType>(), StatusTypes.All.AsEnumerable());
}
