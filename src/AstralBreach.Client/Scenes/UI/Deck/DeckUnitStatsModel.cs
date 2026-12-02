namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>A deployed unit's stats, in two lines.</summary>
/// <param name="Primary">Its HP and attack, e.g. "HP 12  ·  ATK 3".</param>
/// <param name="Secondary">Its flux, armor and range, e.g. "FLX 0  ·  ARM 1  ·  RNG 1".</param>
internal sealed record DeckUnitStatsModel(string Primary, string Secondary);
