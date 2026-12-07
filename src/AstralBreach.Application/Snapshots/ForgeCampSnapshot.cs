namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What the open Astral Forge Camp offers for permanent Unit Ascension: up to three distinct tribute payment options,
/// each carrying every ascendable Unit card's pre-computed cost, eligible sacrifices, and affordability verdict.
/// </summary>
public sealed record ForgeCampSnapshot(IReadOnlyList<ForgeAscensionOfferSnapshot> AscensionOffers);
