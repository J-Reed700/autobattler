using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Projected tactical consequences of playing a unit card on a hovered hex.</summary>
public sealed record CardPlayPreviewSnapshot(
    HexCoord TargetHex,
    bool IsPromotion,
    ImmutableArray<HexCoord> ReachHexes,
    ProjectedActionSnapshot Action,
    ImmutableArray<RedirectedIntentSnapshot> RedirectedEnemies,
    ImmutableArray<SynergyDeltaSnapshot> SynergyDeltas);
