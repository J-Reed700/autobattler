using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The commanders the title offers, in the order it lists them, and which of them stays selected.</summary>
internal static class CommanderRoster
{
    /// <summary>
    /// The catalog's commanders as the title lists them: by the roster order their content gives, which is unique.
    /// </summary>
    public static IReadOnlyList<CommanderDefinition> Order(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return [.. catalog.Commanders.Values.OrderBy(static commander => commander.RosterOrder)];
    }

    /// <summary>
    /// The commander the title keeps selected once it offers <paramref name="catalog"/>'s commanders:
    /// <paramref name="selected"/> while the catalog has them, else the first the title lists. Content validation
    /// guarantees the catalog has at least one.
    /// </summary>
    public static CommanderDefId KeptSelection(CommanderDefId? selected, IContentCatalog catalog) =>
        selected is { } kept && catalog.Commanders.ContainsKey(kept) ? kept : Order(catalog)[0].Id;
}
