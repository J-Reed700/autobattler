using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// A node of a map being generated. Its place and stray are fixed when it is placed; each pass after that fills in
/// what it decides.
/// </summary>
internal sealed class MapDraftNode(MapNodeId id, int floor, int lane, float jitterX, float jitterY)
{
    private readonly List<MapDraftNode> _parents = [];
    private readonly List<MapDraftNode> _children = [];

    public MapNodeId Id { get; } = id;

    public int Floor { get; } = floor;

    public int Lane { get; } = lane;

    public float JitterX { get; } = jitterX;

    public float JitterY { get; } = jitterY;

    /// <summary>The node's type, or null while the type pass has not reached it.</summary>
    public MapNodeType? Type { get; private set; }

    public MapNodeType AssignedType => Type ?? throw new InvalidOperationException($"Map node {Id} on floor {Floor} has no type yet.");

    /// <summary>The paths through this node, as of its last <see cref="UpdatePacing"/>.</summary>
    public PathTally Pacing { get; private set; }

    public SectorModifier Modifier { get; private set; }

    public EncounterDefId? EncounterId { get; private set; }

    public AnomalyEventDefId? EventId { get; private set; }

    public IReadOnlyList<MapDraftNode> Parents => _parents;

    public IReadOnlyList<MapDraftNode> Children => _children;

    /// <summary>The paths that reach this node, before it counts: its parents' paths together.</summary>
    public PathTally PathsIn => _parents.Count == 0
        ? default
        : _parents.Skip(1).Aggregate(_parents[0].Pacing, static (paths, parent) => paths.Or(parent.Pacing));

    public void LinkTo(MapDraftNode child)
    {
        _children.Add(child);
        child._parents.Add(this);
    }

    public void Assign(MapNodeType type) => Type = type;

    /// <summary>Parents are read as they stand, so a pass updates the nodes of a floor after those of the floor before it.</summary>
    public void UpdatePacing() => Pacing = PathsIn.Counting(AssignedType);

    public void Mark(SectorModifier modifier) => Modifier = modifier;

    public void AssignEncounter(EncounterDefId? encounterId) => EncounterId = encounterId;

    public void AssignEvent(AnomalyEventDefId? eventId) => EventId = eventId;

    public bool HasParentOfType(MapNodeType type) => _parents.Any(parent => parent.Type == type);

    public bool HasChildOfType(MapNodeType type) => _children.Any(child => child.Type == type);

    /// <summary>
    /// Whether making this node a <paramref name="specialType"/> would leave a parent offering only that type, every
    /// other child of it already being one. A parent on the floor before the pre-boss forges is not judged, as
    /// <see cref="SiblingBranchDiversityRule"/> does not judge it.
    /// </summary>
    public bool WouldMirrorSiblings(MapNodeType specialType) =>
        _parents.Any(parent => parent._children.Count >= 2
            && parent.Floor < ActMapLayout.PreBossForgeFloor - 1
            && parent._children.All(sibling => ReferenceEquals(sibling, this) || sibling.Type == specialType));
}
