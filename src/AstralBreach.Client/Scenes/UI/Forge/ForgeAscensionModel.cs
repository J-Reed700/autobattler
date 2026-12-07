namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>Everything the Forge Camp's Ascend Unit tab displays for the current Forge visit: its offered tribute choices.</summary>
internal sealed record ForgeAscensionModel(IReadOnlyList<ForgeAscendOfferModel> Offers);
