using AstralBreach.Domain.Primitives;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>One sacrificeable asset (card, gear item, or relic) listed in Step 3 of the Forge's Ascend tab.</summary>
internal sealed record ForgeAscendSacrificeRowModel(
    ForgeSacrifice Key,
    string Title,
    string Badge,
    string Description,
    CardArtSubject? Portrait);
