using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// One of the open Astral Forge Camp's offered Ascension payment options, carrying every ascendable Unit card's
/// pre-computed cost, eligible sacrifices, and affordability verdict under this tribute.
/// </summary>
public sealed record ForgeAscensionOfferSnapshot(
    ForgeAscensionTributeKind Tribute,
    ForgeAscensionTierPriceSnapshot VeteranPrice,
    ForgeAscensionTierPriceSnapshot ApexPrice,
    IReadOnlyList<ForgeAscensionOptionSnapshot> AscensionOptions,
    ForgeAscensionSacrificesSnapshot Sacrifices);
