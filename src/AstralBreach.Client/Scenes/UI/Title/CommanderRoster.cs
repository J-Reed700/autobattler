using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The commanders the title offers, in the order it lists them, and which of them stays selected.</summary>
internal static class CommanderRoster
{
    /// <summary>
    /// The catalog's commanders as the title lists them: Vaelis, Kaelen, Vexia, Solarius, Selene and Varek, then any
    /// other by name.
    /// </summary>
    public static IReadOnlyList<CommanderDefinition> Order(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return [.. catalog.Commanders.Values.OrderBy(Rank).ThenBy(static commander => commander.Name, StringComparer.Ordinal)];
    }

    /// <summary>
    /// The commander the title keeps selected once it offers <paramref name="catalog"/>'s commanders:
    /// <paramref name="selected"/> while the catalog has them, else the first the title lists (or still
    /// <paramref name="selected"/> when the catalog has none).
    /// </summary>
    public static CommanderDefId KeptSelection(CommanderDefId selected, IContentCatalog catalog)
    {
        IReadOnlyList<CommanderDefinition> commanders = Order(catalog);
        return commanders.Count > 0 && !catalog.Commanders.ContainsKey(selected) ? commanders[0].Id : selected;
    }

    private static int Rank(CommanderDefinition commander) => commander.Id.Value switch
    {
        "vaelis" => 0,
        "kaelen" => 1,
        "vexia" => 2,
        "solarius" => 3,
        "selene" => 4,
        "varek" => 5,
        _ => 6,
    };
}
