using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Scenarios;

/// <summary>
/// The commanders every suite plays, in the order the reports list them. Each fights for its own faction, and the cards
/// that belong to no faction are shared by all of them.
/// </summary>
internal sealed class CommanderRoster
{
    private const string NeutralFactionTag = "neutral";

    // A balance choice: a neutral card has no commander of its own, so the card audit puts it in this one's deck. It is on the roster, so a roster that resolves always has it.
    private static readonly CommanderDefId NeutralAuditCommanderId = new("vaelis");

    private static readonly ImmutableArray<CommanderDefId> CuratedIds =
    [
        NeutralAuditCommanderId,
        new("kaelen"),
        new("vexia"),
        new("solarius"),
        new("selene"),
        new("varek")
    ];

    private CommanderRoster(ImmutableArray<CommanderDefinition> commanders)
    {
        Commanders = commanders;
    }

    /// <summary>The roster's commanders, in roster order.</summary>
    public ImmutableArray<CommanderDefinition> Commanders { get; }

    /// <summary>
    /// The roster as <paramref name="catalog"/> defines it. A commander the catalog lacks throws, as does a roster with
    /// two commanders for one faction.
    /// </summary>
    public static CommanderRoster Resolve(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ImmutableArray<CommanderDefinition> commanders = [.. CuratedIds.Select(catalog.GetCommander)];

        foreach (IGrouping<string, CommanderDefinition> faction in commanders.GroupBy(c => c.FactionTag, StringComparer.OrdinalIgnoreCase))
        {
            if (faction.Count() > 1)
            {
                string names = string.Join(", ", faction.Select(c => $"'{c.Id}'"));
                throw new InvalidOperationException($"The balance roster has more than one commander for faction '{faction.Key}': {names}.");
            }
        }

        return new CommanderRoster(commanders);
    }

    /// <summary>Whether <paramref name="factionTag"/> names no faction: its cards are shared by every commander.</summary>
    public static bool IsNeutral(string factionTag) =>
        string.Equals(factionTag, NeutralFactionTag, StringComparison.OrdinalIgnoreCase);

    /// <summary>The commanders that play a card of <paramref name="factionTag"/>: all of them for a neutral card, else the faction's own.</summary>
    public ImmutableArray<CommanderDefinition> ForCardFaction(string factionTag) =>
        IsNeutral(factionTag) ? Commanders : [CommanderOf(factionTag)];

    /// <summary>The commander whose deck the card audit puts a card of <paramref name="factionTag"/> into.</summary>
    public CommanderDefinition AuditCommanderFor(string factionTag) =>
        IsNeutral(factionTag) ? Commanders.Single(c => c.Id == NeutralAuditCommanderId) : CommanderOf(factionTag);

    private CommanderDefinition CommanderOf(string factionTag) =>
        Commanders.FirstOrDefault(c => string.Equals(c.FactionTag, factionTag, StringComparison.OrdinalIgnoreCase))
        ?? throw new KeyNotFoundException($"No commander on the balance roster fights for faction '{factionTag}'.");
}
