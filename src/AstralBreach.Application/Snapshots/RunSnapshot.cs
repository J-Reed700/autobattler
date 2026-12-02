using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Everything a screen needs to show the run at one moment, grouped by what each part describes.</summary>
public sealed record RunSnapshot(
    RunPhase Phase,
    RunSettingsSnapshot Settings,
    RunCommanderSnapshot Commander,
    RunProgressSnapshot Progress,
    ActMapSnapshot Map,
    RunInventorySnapshot Inventory,
    RunPhaseStateSnapshot PhaseState);
