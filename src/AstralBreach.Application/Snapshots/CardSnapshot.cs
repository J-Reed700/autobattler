using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>A card in the player's hand: what it is, what it costs, what it puts into play and how the run modified it.</summary>
public sealed record CardSnapshot(
    CardInstanceId InstanceId,
    CardDefId DefId,
    bool IsFractured,
    CardProfileSnapshot Profile,
    CardCostSnapshot Cost,
    CardPayloadSnapshot Payload,
    CardLoadoutSnapshot Loadout);
