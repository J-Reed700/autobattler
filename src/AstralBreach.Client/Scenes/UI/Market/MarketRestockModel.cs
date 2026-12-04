namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The restock button at the end of the schematic offers' heading.</summary>
/// <param name="Text">The button's label, with the restock's price.</param>
/// <param name="Enabled">Whether the player can restock now.</param>
internal sealed record MarketRestockModel(string Text, bool Enabled);
