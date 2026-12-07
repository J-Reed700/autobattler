namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>Sacrifices shared across every ascendable target (Gear or Relics) and the default resource ledger text.</summary>
internal sealed record ForgeAscendSharedSacrifices(
    IReadOnlyList<ForgeAscendSacrificeRowModel> Items,
    string DefaultLedgerNote);
