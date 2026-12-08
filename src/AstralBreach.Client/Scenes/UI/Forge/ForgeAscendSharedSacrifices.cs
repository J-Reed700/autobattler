namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// Sacrifices shared across every ascendable target (Gear or Relics) and, for a tribute that destroys no asset, the
/// resource ledger text shown before a unit is picked.
/// </summary>
internal sealed record ForgeAscendSharedSacrifices(
    IReadOnlyList<ForgeAscendSacrificeRowModel> Items,
    string? DefaultLedgerNote);
