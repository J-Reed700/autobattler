namespace AstralBreach.Domain.Run;

/// <summary>
/// The open non-combat stop rooms a saved run can sit in: at most one is set, matching the run's phase.
/// </summary>
public sealed record RunRoomStops(
    ShopState? Shop,
    VaultCacheState? Vault,
    ArmoryRelayState? Armory,
    ForgeCampState? Forge)
{
    public static RunRoomStops None { get; } = new(Shop: null, Vault: null, Armory: null, Forge: null);
}
