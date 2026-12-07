namespace AstralBreach.Application.Snapshots;

/// <summary>The open non-combat stop room, when the run is at a Void Market, Reliquary Vault, Armory Relay, or Forge Camp.</summary>
public sealed record RunStopRoomsSnapshot(
    ShopSnapshot? ActiveShop,
    VaultCacheSnapshot? ActiveVault,
    ArmoryRelaySnapshot? ActiveArmory,
    ForgeCampSnapshot? ActiveForge)
{
    public static RunStopRoomsSnapshot None { get; } = new(null, null, null, null);
}
