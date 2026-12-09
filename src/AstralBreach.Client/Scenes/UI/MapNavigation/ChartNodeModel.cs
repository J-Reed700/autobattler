using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>A node of the star chart: its medallion and its dossier.</summary>
/// <param name="Node">The map's node: its type, place, lanes and sector.</param>
/// <param name="Standing">Where the node stands on the commander's route.</param>
/// <param name="Preview">What the dossier previews of the node.</param>
/// <param name="Status">The dossier's status line, which picks its color.</param>
/// <param name="StatusText">The dossier's status line, e.g. "ENTER SECTOR →".</param>
/// <param name="Squad">The units the node's encounter fields, and its boss.</param>
/// <param name="BossPact">The act's boss pact on the boss's node; null on every other node.</param>
internal sealed record ChartNodeModel(
    MapNodeSnapshot Node,
    ChartNodeStanding Standing,
    SectorPreview Preview,
    ChartNodeStatus Status,
    string StatusText,
    SquadPreview Squad,
    BossPactSnapshot? BossPact);
