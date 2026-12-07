using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>An equipped faction cosmetic set that meets the resonance threshold.</summary>
/// <param name="SetId">The resonant faction set.</param>
/// <param name="EquippedCount">Number of pieces of the set currently worn.</param>
/// <param name="TotalPieces">Total pieces in the complete set.</param>
public sealed record ActiveCosmeticSet(CosmeticSetId SetId, int EquippedCount, int TotalPieces)
{
    public bool HasResonance => EquippedCount >= CosmeticSetRules.ResonanceThreshold;
    public bool IsComplete => EquippedCount >= TotalPieces;
}
