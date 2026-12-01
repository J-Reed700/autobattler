using AstralBreach.Domain.Content;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A card in the run's deck: its content, what it costs to play now, what the forge can do to it, and how the run has
/// built it up.
/// </summary>
public sealed record RunCardSnapshot(
    int RunCardId,
    CardDefinition Definition,
    EnergyCostSnapshot Cost,
    RunCardForgeSnapshot Forge,
    RunCardLoadoutSnapshot Loadout);
