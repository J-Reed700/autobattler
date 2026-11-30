using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// Where a standee's unit ranks, which picks how big it stands and how it glows: large for a commander or boss, a
/// legendary hero or not, and its tier, a veteran's from tier 2 and an apex unit's from tier 3.
/// </summary>
internal readonly record struct StandeeRank(bool Large, bool Hero, int Tier)
{
    // The least tier of a veteran.
    private const int VeteranTier = 2;

    // The least tier of an apex unit.
    private const int ApexTier = 3;

    /// <summary>True from tier 2.</summary>
    public bool Veteran => Tier >= VeteranTier;

    /// <summary>True from tier 3.</summary>
    public bool Apex => Tier >= ApexTier;

    public static StandeeRank Of(UnitSnapshot unit) => new(
        unit.Profile.UnitClass is UnitClass.Commander or UnitClass.Boss,
        unit.Profile.IsLegendaryHero,
        unit.Loadout.Tier);
}
