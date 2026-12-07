using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>One sacrificeable asset (card, gear item, or relic) listed in Step 2 of the Forge's Ascend tab.</summary>
internal sealed record ForgeAscendSacrificeRowModel(
    ForgeAscendSacrificeKey Key,
    string Title,
    string Badge,
    string Description,
    CardArtSubject? Portrait);
