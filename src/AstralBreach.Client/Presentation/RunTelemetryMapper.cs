using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Presentation;

/// <summary>Turns a run's settings and holdings into the readings the map's and the battle's top bars share.</summary>
public static class RunTelemetryMapper
{
    // From this depth on the breach readout reads in the enemy's red.
    private const int HarshDepth = 3;

    /// <summary>The deck button's reading for <paramref name="inventory"/>.</summary>
    public static DeckButtonReading Deck(RunInventorySnapshot inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        int stash = inventory.ItemStash.Count;
        return stash > 0
            ? new DeckButtonReading(
                string.Create(CultureInfo.InvariantCulture, $"DECK ({inventory.Deck.Count} · {stash} GEAR)"),
                HasGear: true,
                string.Create(CultureInfo.InvariantCulture, $"Open Command Deck & Cybernetic Armory ({stash} unequipped gear item(s) in stash!)"))
            : new DeckButtonReading(
                string.Create(CultureInfo.InvariantCulture, $"DECK ({inventory.Deck.Count})"),
                HasGear: false,
                "Open Command Deck & Cybernetic Armory");
    }

    /// <summary>The breach depth reading for <paramref name="breachDepth"/>; null at depth 0, which shows none.</summary>
    public static RunDepthReading? Depth(int breachDepth)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(breachDepth);
        if (breachDepth == 0)
        {
            return null;
        }

        BreachDepthModifiers modifiers = BreachDepthModifiers.ForDepth(breachDepth);
        return new RunDepthReading(BreachDepthText.Badge(breachDepth), breachDepth >= HarshDepth, BreachDepthText.Tooltip(modifiers));
    }

    /// <summary>The chip reading of <paramref name="relic"/>.</summary>
    public static RelicChipReading Relic(RelicDefinition relic)
    {
        ArgumentNullException.ThrowIfNull(relic);
        return new RelicChipReading(relic.Name, RelicText.Tooltip(relic), relic.Rarity);
    }
}
