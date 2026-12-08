namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>The target unit rows and shared sacrifice options belonging to one Forge Ascension tribute offer.</summary>
internal sealed record ForgeAscendOfferChoices(
    IReadOnlyList<ForgeAscendTargetModel> Targets,
    ForgeAscendSharedSacrifices SharedSacrifices);
