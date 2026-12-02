using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>What the act map's header bar shows, left to right.</summary>
/// <param name="Act">The act the run is in.</param>
/// <param name="Commander">The commander's badge.</param>
/// <param name="Telemetry">The hull, Salvage, floor and breach readouts.</param>
/// <param name="Relics">A chip per relic the run holds, in the order it holds them.</param>
/// <param name="Buttons">The mode and deck buttons.</param>
internal sealed record HudModel(
    ActHeaderModel Act,
    CommanderBadgeModel Commander,
    TelemetryModel Telemetry,
    IReadOnlyList<RelicChipReading> Relics,
    CommandButtonsModel Buttons);
