using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>Everything the Forge Camp's Ascend Unit tab displays for the current Forge visit: its offered tribute choices.</summary>
/// <param name="Offers">The tributes the forge offers, which is at least one.</param>
/// <param name="TabTooltip">What the tab's tooltip says.</param>
/// <param name="TributeStepHeader">The header over the tribute cards.</param>
/// <param name="ChooseTributePrompt">What the confirm bar asks before a tribute is picked.</param>
internal sealed record ForgeAscensionModel(
    IReadOnlyList<ForgeAscendOfferModel> Offers,
    string TabTooltip,
    string TributeStepHeader,
    string ChooseTributePrompt)
{
    /// <summary>The offer for <paramref name="tribute"/>.</summary>
    /// <exception cref="InvalidOperationException">The forge doesn't offer the tribute: a pick is only ever made on a shown offer.</exception>
    public ForgeAscendOfferModel OfferFor(ForgeAscensionTributeKind tribute) => Offers.FirstOrDefault(offer => offer.Tribute == tribute)
        ?? throw new InvalidOperationException($"The tribute picked on the ascend tab ({tribute}) isn't one the ascend tab offers.");
}
