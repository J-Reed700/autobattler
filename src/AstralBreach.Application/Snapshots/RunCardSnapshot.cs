using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A card in the run's deck: its content, whether it is a hero as <see cref="CardDefinition.IsHero"/> judges it, what it
/// costs to play now, what the forge can do to it, and how the run has built it up.
/// </summary>
public sealed record RunCardSnapshot(
    RunCardId RunCardId,
    CardDefinition Definition,
    bool IsHero,
    EnergyCostSnapshot Cost,
    RunCardForgeSnapshot Forge,
    RunCardLoadoutSnapshot Loadout);
