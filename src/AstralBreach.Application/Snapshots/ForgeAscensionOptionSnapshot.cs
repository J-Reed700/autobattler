using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// One Unit card in the run deck that can still ascend at the open Forge Camp, with its next tier, resource cost,
/// eligible card sacrifices (when the tribute burns a card), and whether the player can pay for it right now.
/// </summary>
public sealed record ForgeAscensionOptionSnapshot(
    RunCardId TargetCardId,
    int NextTier,
    ForgeAscensionTierPriceSnapshot Price,
    IReadOnlyList<RunCardId> EligibleSacrificeCardIds,
    bool CanAscendNow);
