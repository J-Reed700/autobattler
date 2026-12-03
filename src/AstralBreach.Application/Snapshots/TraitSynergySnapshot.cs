using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A trait a side's living units carry and how far its synergy is active, with the side's bonuses for it: the Client
/// words the bonus of the active tier, or the two tiers still to earn, from the figures in <paramref name="Bonuses"/>
/// and <paramref name="Figures"/>.
/// </summary>
public sealed record TraitSynergySnapshot(
    UnitTrait Trait,
    int UniqueUnitCount,
    int ActiveTier,
    int NextThreshold,
    TraitBonusTable Bonuses,
    TraitSynergyFigures Figures);
