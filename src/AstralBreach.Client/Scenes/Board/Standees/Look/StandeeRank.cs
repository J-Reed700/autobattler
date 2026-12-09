using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// Where a standee's unit ranks, which picks how big it stands and how it glows: colossal for multi-hex bosses, large
/// for a commander or boss, a legendary hero or not, and its promotion stage, a veteran's from the Veteran stage and an
/// apex unit's from Apex.
/// </summary>
internal readonly record struct StandeeRank(bool Large, bool Hero, PromotionStage Stage, UnitFootprint Footprint)
{
    /// <summary>True when the unit occupies more than one board hex.</summary>
    public bool Colossal => UnitFootprints.IsMultiHex(Footprint);

    /// <summary>True when the unit occupies the 7-hex Leviathan ring footprint.</summary>
    public bool Leviathan => Footprint == UnitFootprint.LeviathanRing;

    /// <summary>True from the Veteran stage.</summary>
    public bool Veteran => Stage.IsPromoted();

    /// <summary>True from the Apex stage.</summary>
    public bool Apex => Stage.HasReachedApex();

    public static StandeeRank Of(UnitSnapshot unit) => new(
        unit.Profile.UnitClass is UnitClass.Commander or UnitClass.Boss,
        unit.Profile.IsLegendaryHero,
        unit.Loadout.ShownPromotion,
        unit.Footprint);
}
