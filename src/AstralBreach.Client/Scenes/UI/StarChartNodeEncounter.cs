using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>Encounter, sector modifier, boss, and squad metadata for a star-chart node.</summary>
internal sealed record StarChartNodeEncounter(
    MapNodeType NodeType,
    SectorModifierRule Sector,
    string? BossDisplayName,
    UnitDefId? BossUnitDefId,
    FeaturedEnemy? Featured,
    BossPactSnapshot? BossPact,
    IReadOnlyList<UnitDefId> SquadUnitDefIds);
