using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests;

/// <summary>A card's gear snapshot answers whether it can carry another item, so a screen never restates the item limit.</summary>
public sealed class RunCardGearSnapshotTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(RunLoadout.MaxItemsPerUnit - 1, true)]
    [InlineData(RunLoadout.MaxItemsPerUnit, false)]
    public void ACardCarriesAnotherItemWhileItHasASlotLeft(int carried, bool free)
    {
        var gear = new RunCardGearSnapshot(CanCarryItems: true, [.. Enumerable.Range(0, carried).Select(i => new ItemDefId($"item_{i}"))]);

        Assert.Equal(free, gear.HasFreeItemSlot);
    }
}
