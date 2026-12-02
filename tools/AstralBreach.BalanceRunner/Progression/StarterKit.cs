using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Progression;

/// <summary>What a commander starts a run with, checked against the catalog: a missing card or relic throws.</summary>
internal sealed class StarterKit(IContentCatalog catalog)
{
    /// <summary>The commander's starting deck, in the order the content lists it.</summary>
    public ImmutableArray<CardDefId> CardIds(CommanderDefinition commander) =>
        [.. commander.StartingKit.DeckCardIds.Select(id => catalog.GetCard(id).Id)];

    /// <summary>The commander's starting relic, alone.</summary>
    public ImmutableArray<RelicDefId> RelicIds(CommanderDefinition commander) =>
        [catalog.GetRelic(commander.StartingKit.RelicId).Id];
}
