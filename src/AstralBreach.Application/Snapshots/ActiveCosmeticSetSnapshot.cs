using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>A faction cosmetic set worn by a commander in enough pieces to resonate, evaluated by the Domain.</summary>
/// <param name="SetId">The faction set.</param>
/// <param name="EquippedCount">How many pieces of the set are worn.</param>
/// <param name="TotalPieces">Total pieces in the complete set.</param>
/// <param name="IsComplete">Whether every piece in the set is worn.</param>
public sealed record ActiveCosmeticSetSnapshot(
    CosmeticSetId SetId,
    int EquippedCount,
    int TotalPieces,
    bool IsComplete);
