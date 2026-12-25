using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Pure presentation DTO for a single Act Star-Chart node, decoupling UI widgets from Domain Run types.
/// </summary>
internal sealed record StarChartNodeView(
    StarChartNodePlacement Placement,
    StarChartNodeRoute Route,
    StarChartNodeCopy Copy,
    StarChartNodeEncounter Encounter)
{
    public MapNodeId Id => Placement.Id;
    public int Floor => Placement.Floor;
    public int Lane => Placement.Lane;
    public MapNodeType NodeType => Encounter.NodeType;
    public SectorModifierRule Sector => Encounter.Sector;
    public SectorModifier Modifier => Encounter.Sector.Modifier;
    public float JitterX => Placement.JitterX;
    public float JitterY => Placement.JitterY;
    public bool IsVisited => Route.IsVisited;
    public bool IsCurrent => Route.IsCurrent;
    public bool IsReachable => Route.IsReachable;
    public bool IsInLiveSubgraph => Route.IsInLiveSubgraph;
    public IReadOnlyList<MapNodeId> NextNodeIds => Route.NextNodeIds;
    public string Headline => Copy.Headline;
    public string Detail => Copy.Detail;
    public string StatusText => Copy.StatusText;
    public Color StatusColor => Copy.StatusColor;
    public string? BossDisplayName => Encounter.BossDisplayName;
    public UnitDefId? BossUnitDefId => Encounter.BossUnitDefId;

    /// <summary>The enemy the node's encounter features, with the stage its art shows; null when it features none.</summary>
    public FeaturedEnemy? Featured => Encounter.Featured;

    /// <summary>The act's boss pact on the boss's node; null on every other node.</summary>
    public BossPactSnapshot? BossPact => Encounter.BossPact;
    public IReadOnlyList<UnitDefId> SquadUnitDefIds => Encounter.SquadUnitDefIds;

    /// <summary>The stage the portrait of <paramref name="unitId"/>, one of the squad, shows: the featured enemy's, or the stage every enemy spawns at.</summary>
    public PromotionStage PortraitStageOf(UnitDefId unitId) =>
        Featured is { } featured && featured.DefId == unitId ? featured.Stage : PromotionStage.Base;
}
