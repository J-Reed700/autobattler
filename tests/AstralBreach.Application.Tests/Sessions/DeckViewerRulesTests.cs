using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// The deck's snapshot carries the run's answer to the deck viewer's gear rule, so the viewer asks none of its own:
/// which cards can carry items.
/// </summary>
public sealed class DeckViewerRulesTests : IClassFixture<RealContentFixture>
{
    private const ulong Seed = 20261201UL;

    private readonly RealContentFixture _content;

    public DeckViewerRulesTests(RealContentFixture content) => _content = content;

    [Fact]
    public void EachDeckCardSaysWhetherItCanCarryGear()
    {
        RunSnapshot run = NewRun().GetSnapshot();
        ItemDefId starterItem = Assert.Single(run.Inventory.ItemStash);

        Assert.Contains(run.Inventory.Deck, static card => card.Loadout.Gear.CanCarryItems);
        Assert.Contains(run.Inventory.Deck, static card => !card.Loadout.Gear.CanCarryItems);
        Assert.All(run.Inventory.Deck, card => Assert.Equal(
            card.Loadout.Gear.CanCarryItems ? RunOperationError.None : RunOperationError.CardCannotEquipItems,
            NewRun().EquipItemOnCard(card.RunCardId, starterItem).Error));
    }

    // The seeded run just started, started afresh each time so that every equip is the run's first.
    private RunSession NewRun() => _content.StartRun(new InMemoryRunRepository(), Seed);
}
