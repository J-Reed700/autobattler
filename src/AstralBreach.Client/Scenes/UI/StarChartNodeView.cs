using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Pure presentation DTO for a single Act Star-Chart node, decoupling UI widgets from Domain Run types.
/// </summary>
internal sealed class StarChartNodeView
{
    public required MapNodeId Id { get; init; }
    public required int Floor { get; init; }
    public required int Lane { get; init; }
    public required MapNodeType NodeType { get; init; }
    public required SectorModifierRule Sector { get; init; }
    public SectorModifier Modifier => Sector.Modifier;
    public required float JitterX { get; init; }
    public required float JitterY { get; init; }
    public required bool IsVisited { get; init; }
    public required bool IsCurrent { get; init; }
    public required bool IsReachable { get; init; }
    public required bool IsInLiveSubgraph { get; init; }
    public required IReadOnlyList<MapNodeId> NextNodeIds { get; init; }
    public required string Headline { get; init; }
    public required string Detail { get; init; }
    public required string StatusText { get; init; }
    public required Color StatusColor { get; init; }
    public string? BossDisplayName { get; init; }
    public UnitDefId? BossUnitDefId { get; init; }

    /// <summary>The enemy the node's encounter features, with the stage its art shows; null when it features none.</summary>
    public required FeaturedEnemy? Featured { get; init; }

    /// <summary>The act's boss pact on the boss's node; null on every other node.</summary>
    public required BossPactSnapshot? BossPact { get; init; }
    public required IReadOnlyList<UnitDefId> SquadUnitDefIds { get; init; }

    /// <summary>The stage the portrait of <paramref name="unitId"/>, one of the squad, shows: the featured enemy's, or the stage every enemy spawns at.</summary>
    public PromotionStage PortraitStageOf(UnitDefId unitId) =>
        Featured is { } featured && featured.DefId == unitId ? featured.Stage : PromotionStage.Base;
}
