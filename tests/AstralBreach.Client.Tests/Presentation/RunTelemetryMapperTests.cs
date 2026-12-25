using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Tests.Scenes.UI.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class RunTelemetryMapperTests
{
    private readonly RunSnapshot _run = TestRuns.Start(ShippedContent.Catalog).GetSnapshot();

    [Fact]
    public void ARunAtNoDepthShowsNone() => Assert.Null(RunTelemetryMapper.Depth(0));

    [Fact]
    public void ANegativeDepthIsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => RunTelemetryMapper.Depth(-1));

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(3, true)]
    [InlineData(5, true)]
    public void ADeepBreachReadsInTheEnemysRedFromDepthThree(int depth, bool harsh)
    {
        RunDepthReading reading = RunTelemetryMapper.Depth(depth)!;

        Assert.Equal(BreachDepthText.Badge(depth), reading.Text);
        Assert.Equal(harsh, reading.IsHarsh);
        Assert.Equal(BreachDepthText.Tooltip(BreachDepthModifiers.ForDepth(depth)), reading.Tooltip);
    }

    [Fact]
    public void WithoutGearInTheStashTheDeckButtonCountsOnlyTheDeck()
    {
        RunInventorySnapshot inventory = _run.Inventory with { ItemStash = [] };

        DeckButtonReading deck = RunTelemetryMapper.Deck(inventory);

        Assert.Equal($"DECK ({inventory.Deck.Count})", deck.Text);
        Assert.False(deck.HasGear);
        Assert.Equal("Open Command Deck & Cybernetic Armory", deck.Tooltip);
    }

    [Fact]
    public void GearInTheStashIsCountedOnTheDeckButtonAndItsTip()
    {
        ItemDefId[] gear = [.. ShippedContent.Catalog.Items.Keys.Take(2)];
        RunInventorySnapshot inventory = _run.Inventory with { ItemStash = gear };

        DeckButtonReading deck = RunTelemetryMapper.Deck(inventory);

        Assert.Equal($"DECK ({inventory.Deck.Count} · 2 GEAR)", deck.Text);
        Assert.True(deck.HasGear);
        Assert.Equal("Open Command Deck & Cybernetic Armory (2 unequipped gear item(s) in stash!)", deck.Tooltip);
    }

    [Fact]
    public void ARelicChipNamesTheRelicWithItsRarityOnHover()
    {
        RelicDefinition relic = ShippedContent.Catalog.Relics.Values.First();

        RelicChipReading chip = RunTelemetryMapper.Relic(relic);

        Assert.Equal(relic.Name, chip.Name);
        Assert.Equal(relic.Rarity, chip.Rarity);
        Assert.Equal(RelicText.Tooltip(relic), chip.Tooltip);
    }
}
