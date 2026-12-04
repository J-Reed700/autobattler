using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// The deck's snapshot carries the run's answers to the deck viewer's rules, so the viewer asks none of its own: which
/// cards can carry items, and which are heroes.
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

    [Fact]
    public void EachDeckCardSaysWhetherItIsAHero()
    {
        string[] deck = ["card_seraphina_solar_vanguard", "card_orbital_barrage", "card_railgunner", "card_aegis_bulwark", "card_mana_relay", "card_shield_reflect"];
        var repository = new InMemoryRunRepository();
        _content.StartRun(repository, Seed);
        TestHelpers.SaveEditedRun(repository, memento => memento with
        {
            Deck = new RunDeck([.. deck.Select((id, index) => RunCardEntry.Joining(new RunCardId(index + 1), new CardDefId(id), upgradeLevel: 0))], NextRunCardId: new RunCardId(deck.Length + 1))
        });

        RunSnapshot run = _content.Resume(repository).GetSnapshot();

        Assert.Equal(deck, run.Inventory.Deck.Select(static card => card.Definition.Id.Value));
        Assert.Equal(
            ["card_seraphina_solar_vanguard", "card_orbital_barrage"],
            run.Inventory.Deck.Where(static card => card.IsHero).Select(static card => card.Definition.Id.Value));
    }

    // The seeded run just started, started afresh each time so that every equip is the run's first.
    private RunSession NewRun() => _content.StartRun(new InMemoryRunRepository(), Seed);
}
