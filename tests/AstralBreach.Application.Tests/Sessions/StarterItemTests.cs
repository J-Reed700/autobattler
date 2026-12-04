using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>The item a new run starts with in its stash.</summary>
public sealed class StarterItemTests : IClassFixture<RealContentFixture>
{
    private const ulong Seed = 424242UL;

    private readonly RealContentFixture _content;
    private readonly RunSnapshot _first;
    private readonly RunSnapshot _second;

    public StarterItemTests(RealContentFixture content)
    {
        _content = content;
        _first = content.StartRun(new InMemoryRunRepository(), Seed).GetSnapshot();
        _second = content.StartRun(new InMemoryRunRepository(), Seed).GetSnapshot();
    }

    [Fact]
    public void ANewRunStartsWithExactlyOneItemInTheStash()
    {
        Assert.Single(_first.Inventory.ItemStash);
    }

    [Fact]
    public void TheSameSeedGrantsTheSameStarterItem()
    {
        Assert.Equal(_first.Inventory.ItemStash, _second.Inventory.ItemStash);
    }

    [Fact]
    public void TheStarterItemIsCommon()
    {
        ItemDefId starterItemId = Assert.Single(_first.Inventory.ItemStash);

        ItemDefinition starterItem = _content.Catalog.GetItem(starterItemId);

        Assert.Equal(ItemRarity.Common, starterItem.Rarity);
    }
}
