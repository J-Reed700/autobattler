using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// What the Reliquary Vault holds when it is opened: an item leaning rare, an unowned relic, and a Salvage cache that
/// grows with the act. The player takes one of the three.
/// </summary>
internal static class VaultCache
{
    private const ulong VaultSalt = 0xBB67AE8584CAA73BUL;
    private const int BaseSalvageOffer = 75;
    private const int SalvageOfferRisePerAct = 30;

    /// <summary>From this act on, the vault leans to rare relics and mythic items.</summary>
    private const int RarerFindsFromAct = 2;

    public static (RunState State, RunRoom Room) Open(RunState state, RunContent content)
    {
        (RunState stepped, DeterministicRng rng) = state.Step(VaultSalt);
        int actNumber = stepped.ActNumber;
        bool rarer = actNumber >= RarerFindsFromAct;
        ItemDefId? item = content.ItemPool.IsEmpty
            ? null
            : ItemPicker.PickWeighted(content.ItemPool, rng, new ItemDraw(AlwaysPreferHighRarity: true, actNumber, BoostMythic: rarer)).Id;
        List<RelicDefinition> relics = RunPickers.UnownedRelics(stepped, content).Pick(count: 1, rng, preferRare: rarer);
        RelicDefId? relic = relics.Count > 0 ? relics[0].Id : null;
        int salvage = BaseSalvageOffer + ((actNumber - 1) * SalvageOfferRisePerAct);
        return (stepped, new VaultRoom(new VaultCacheState(item, relic, salvage)));
    }
}
