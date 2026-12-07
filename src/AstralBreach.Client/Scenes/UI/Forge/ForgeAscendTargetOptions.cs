namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>The per-target Step 2 details for an ascendable unit: its eligible card sacrifices and resource ledger note.</summary>
internal sealed record ForgeAscendTargetOptions(
    IReadOnlyList<ForgeAscendSacrificeRowModel> CardSacrifices,
    string LedgerNote);
