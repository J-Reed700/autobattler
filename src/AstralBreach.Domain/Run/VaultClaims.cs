using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Taking one of the vault's finds, which closes it and returns the run to the map.</summary>
internal static class VaultClaims
{
    private const ulong SalvageCacheSalt = 0x6A09E667F3BCC908UL;

    public static RunChange ClaimItem(RunState state) => WithVault(state, vault => vault.OfferedItemId is { } itemId
        ? RunChange.To((state with { Loadout = state.Loadout.Stashing(itemId) })
            .BackOnMap("Recovered Cybernetic Gear from the Reliquary Vault."))
        : RunChange.Refused(RunOperationError.VaultItemUnavailable));

    public static RunChange ClaimRelic(RunState state) => WithVault(state, vault => vault.OfferedRelicId is { } relicId
        ? RunChange.To((state with { Loadout = state.Loadout.Gaining(relicId) })
            .BackOnMap("Secured an ancient Relic from the Reliquary Vault."))
        : RunChange.Refused(RunOperationError.VaultRelicUnavailable));

    /// <summary>The Salvage cache also upgrades a random card of the deck.</summary>
    public static RunChange ClaimSalvageCache(RunState state) => WithVault(state, vault =>
    {
        int salvage = vault.SalvageOffer;
        (RunState stepped, DeterministicRng rng) = state.Earning(salvage).Step(SalvageCacheSalt);
        return RunChange.To((stepped with { Deck = stepped.Deck.UpgradingRandomCard(rng) })
            .BackOnMap($"Extracted +{salvage} Salvage & calibrated a random deck schematic."));
    });

    private static RunChange WithVault(RunState state, Func<VaultCacheState, RunChange> claim) =>
        state.Position.Room is VaultRoom room ? claim(room.Vault) : RunChange.Refused(RunOperationError.NoActiveVault);
}
