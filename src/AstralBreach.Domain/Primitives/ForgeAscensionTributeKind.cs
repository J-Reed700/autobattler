namespace AstralBreach.Domain.Primitives;

/// <summary>
/// A tribute an Astral Forge Camp can demand to permanently ascend a Unit card's starting deployment tier. A Forge
/// Camp rolls its offered tributes, distinct from each other, from those the run can pay when it opens; what each
/// costs is <c>ForgeAscensionRules</c>'s, and what each destroys is <see cref="ForgeAscensionTributeKinds"/>'s.
/// </summary>
public enum ForgeAscensionTributeKind
{
    /// <summary>Destroys another Unit card of the deck.</summary>
    UnitCannibalize = 0,

    /// <summary>Costs Commander hull HP and permanent Max HP.</summary>
    BloodTithe = 1,

    /// <summary>Costs only Salvage.</summary>
    AstralBullion = 2,

    /// <summary>Smelts an owned Cybernetic Gear item.</summary>
    GearSmelt = 3,

    /// <summary>Dismantles a relic other than the commander's starting relic.</summary>
    RelicOffering = 4,

    /// <summary>Destroys another upgraded card of the deck.</summary>
    OverclockedPurge = 5,

    /// <summary>Destroys a card of the deck that is not a Unit.</summary>
    TacticalLiquidation = 6
}
