using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Diagnostics.Goldens.Vault;

/// <summary>
/// Vault states the seeded run can't reach quickly, each made from the vault's real snapshot by changing only what the
/// state needs.
/// </summary>
internal static class VaultSnapshots
{
    /// <summary>The vault with no gear on offer.</summary>
    public static RunSnapshot NoGear(RunSnapshot vault) => WithVault(vault, Vault(vault) with { OfferedItemId = null });

    /// <summary>The vault with no relic on offer.</summary>
    public static RunSnapshot NoRelic(RunSnapshot vault) => WithVault(vault, Vault(vault) with { OfferedRelicId = null });

    /// <summary>The vault screen's snapshot with no vault in it.</summary>
    public static RunSnapshot NoVault(RunSnapshot vault) => WithVault(vault, null);

    /// <summary>The run's deck with every card upgraded as far as it goes, so none can take an upgrade.</summary>
    public static RunSnapshot NothingToUpgrade(RunSnapshot vault) => vault with
    {
        Inventory = vault.Inventory with
        {
            Deck = [.. vault.Inventory.Deck.Select(card => card with { Forge = card.Forge with { Upgrade = null } })]
        }
    };

    private static RunSnapshot WithVault(RunSnapshot vault, VaultCacheSnapshot? cache) =>
        vault with { PhaseState = vault.PhaseState with { ActiveVault = cache } };

    private static VaultCacheSnapshot Vault(RunSnapshot vault) =>
        vault.PhaseState.ActiveVault ?? throw new InvalidOperationException("The snapshot has no vault to change.");
}
