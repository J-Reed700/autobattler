namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The stat line under a commander's name.</summary>
/// <param name="Base">The commander's hull and deck, e.g. "88 HP  ·  10 CARDS".</param>
/// <param name="Cleared">The deepest breach the commander cleared, e.g. "  ·  CLEARED D3"; null until they win a run.</param>
internal sealed record CommanderStatsModel(string Base, string? Cleared);
