using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// One Unit card in the run deck that can still ascend at the open Forge Camp, with its price (which names the next tier),
/// eligible card sacrifices (when the tribute burns a card), and whether the player can pay for it right now.
/// </summary>
public sealed record ForgeAscensionOptionSnapshot(
    RunCardId TargetCardId,
    ForgeAscensionTierPriceSnapshot Price,
    IReadOnlyList<RunCardId> EligibleSacrificeCardIds,
    bool CanAscendNow);
