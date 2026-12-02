using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// What the battle reads of a card to judge where it may be played: its type and target rule, the unit it deploys,
/// whether it carries an augment to attach, and whether its order sacrifices the ally it targets.
/// </summary>
public sealed record CardTargeting(
    CardType CardType,
    CardTargetRule TargetRule,
    UnitDefId? DeployUnitDefId,
    bool CarriesAugment,
    bool SacrificesTarget);
