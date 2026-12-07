using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>An active faction cosmetic set worn by a commander, evaluated by the Domain.</summary>
/// <param name="SetId">The faction set.</param>
/// <param name="EquippedCount">How many pieces of the set are worn.</param>
/// <param name="TotalPieces">Total pieces in the complete set.</param>
/// <param name="HasResonance">Whether enough pieces are worn for the resonance aura.</param>
/// <param name="IsComplete">Whether every piece in the set is worn.</param>
public sealed record ActiveCosmeticSetSnapshot(
    CosmeticSetId SetId,
    int EquippedCount,
    int TotalPieces,
    bool HasResonance,
    bool IsComplete);
