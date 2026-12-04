namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>A Unit or Banner deck card on the enchant tab.</summary>
/// <param name="Card">The card.</param>
/// <param name="CostedName">The card's cost and title, e.g. "[2⚡] Railgunner +1".</param>
/// <param name="Name">The card's printed name, which the confirm bar names it by.</param>
internal sealed record ForgeEnchantCardModel(ForgeCardModel Card, string CostedName, string Name);
