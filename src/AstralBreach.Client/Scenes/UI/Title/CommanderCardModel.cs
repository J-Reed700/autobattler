using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>What a commander's card on the title shows.</summary>
/// <param name="Id">The commander, whom the card's select button selects.</param>
/// <param name="Identity">Who the commander is: portrait, faction, name and title.</param>
/// <param name="Stats">The commander's hull and deck, and the deepest breach they cleared.</param>
/// <param name="Description">Who the commander is, in words, with the glossary's keywords.</param>
/// <param name="Relic">The relic a run with the commander starts with.</param>
internal sealed record CommanderCardModel(
    CommanderDefId Id,
    CommanderIdentityModel Identity,
    CommanderStatsModel Stats,
    string Description,
    CommanderRelicModel Relic);
