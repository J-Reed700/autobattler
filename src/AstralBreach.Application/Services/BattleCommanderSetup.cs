using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>
/// The player's commander as it enters the battle: its unit, its current HP, the Max HP the run has given it
/// (null when the unit's own Max HP applies) and the items it has equipped.
/// </summary>
public sealed record BattleCommanderSetup(
    UnitDefId UnitId,
    int CurrentHp,
    int? MaxHpOverride,
    IReadOnlyList<ItemDefId> EquippedItemIds);
