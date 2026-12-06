namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The Domain-owned floor layout of an act's star-chart: its dimensions, boss floor, optional fixed milestone floors
/// (mid-act vault and pre-boss forge), and sector spans.
/// </summary>
public sealed record ActMapLayoutSnapshot(
    int TotalFloors,
    int LanesPerFloor,
    int BossFloor,
    int? VaultFloor,
    int? ForgeFloor,
    IReadOnlyList<MapSectorSpanSnapshot> SectorSpans);
