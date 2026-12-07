namespace AstralBreach.Domain.Primitives;

/// <summary>
/// The steep tribute demanded by an Astral Forge Camp to permanently ascend a Unit card's starting deployment tier.
/// Each Forge Camp rolls one tribute deterministically from the player's eligible pool upon entry.
/// </summary>
public enum ForgeAscensionTributeKind
{
    /// <summary>Destroy another Unit card in your deck (+ Salvage for Apex).</summary>
    UnitCannibalize = 0,

    /// <summary>Sacrifice Commander Hull HP and permanent Max HP.</summary>
    BloodTithe = 1,

    /// <summary>Pay a heavy Salvage vault fee.</summary>
    AstralBullion = 2,

    /// <summary>Permanently smelt an owned Cybernetic Gear item (+ Salvage for Apex).</summary>
    GearSmelt = 3,

    /// <summary>Permanently dismantle a non-starter Relic (+ Salvage for Apex).</summary>
    RelicOffering = 4,

    /// <summary>Destroy another +1 Upgraded card in your deck (+ Salvage for Apex).</summary>
    OverclockedPurge = 5,

    /// <summary>Destroy an Order, Augment, or Banner card plus Salvage.</summary>
    TacticalLiquidation = 6
}
