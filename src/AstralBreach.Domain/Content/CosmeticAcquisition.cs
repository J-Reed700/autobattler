using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>Which faction set a cosmetic belongs to and how the player unlocks it.</summary>
/// <param name="SetId">The faction set this piece belongs to.</param>
/// <param name="Unlock">How the cosmetic is earned.</param>
public sealed record CosmeticAcquisition(CosmeticSetId SetId, CosmeticUnlockRule Unlock);
