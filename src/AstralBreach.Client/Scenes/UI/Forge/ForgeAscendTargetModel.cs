namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>One Unit card in the deck eligible to ascend its permanent starting deployment tier.</summary>
internal sealed record ForgeAscendTargetModel(
    ForgeCardModel Card,
    string Name,
    string TierJumpBadge,
    int NextTier,
    string CostSummary,
    bool CanAscendNow,
    ForgeAscendTargetOptions Options);
