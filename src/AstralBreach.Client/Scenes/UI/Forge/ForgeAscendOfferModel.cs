using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>One of the Forge Camp's selectable Ascension tribute offers and its pre-mapped target &amp; sacrifice rows.</summary>
internal sealed record ForgeAscendOfferModel(
    ForgeAscensionTributeKind Tribute,
    string TributeTitle,
    string VeteranLine,
    string ApexLine,
    string SacrificeStepHeader,
    bool RequiresSacrificePick,
    ForgeAscendOfferChoices Choices);
