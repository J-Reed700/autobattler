using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A card in the run's deck: its content, whether it is a hero as <see cref="CardDefinition.IsHero"/> judges it, what it
/// costs to play now, what the forge can do to it, how the run has built it up, and the full effective stats its unit
/// deploys with (null for cards that do not deploy a unit).
/// </summary>
public sealed record RunCardSnapshot(
    RunCardId RunCardId,
    CardDefinition Definition,
    bool IsHero,
    EnergyCostSnapshot Cost,
    RunCardForgeSnapshot Forge,
    RunCardLoadoutSnapshot Loadout,
    UnitStats? DeployedStats);
