using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The run's commander: who they are, the hull HP they carry between battles, the gear they wear, and what a forge rest
/// would repair.
/// </summary>
public sealed record RunCommanderSnapshot(
    CommanderDefinition Definition,
    int CurrentHp,
    int MaxHp,
    IReadOnlyList<ItemDefId> EquippedItemIds,
    ForgeRestSnapshot ForgeRest);
