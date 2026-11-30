using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>A card offered to the player, the upgrade level it comes with, and the Energy it would cost to play.</summary>
public sealed record OfferedCardSnapshot(CardDefId CardDefId, int UpgradeLevel, EnergyCostSnapshot Cost);
