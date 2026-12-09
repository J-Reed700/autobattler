namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// The per-target Step 3 details for an ascendable unit: its eligible card sacrifices and, for a tribute that destroys
/// no asset, its resource ledger note.
/// </summary>
internal sealed record ForgeAscendTargetOptions(
    IReadOnlyList<ForgeAscendSacrificeRowModel> CardSacrifices,
    string? LedgerNote);
