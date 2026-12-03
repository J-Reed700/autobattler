using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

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
    ForgeRestSnapshot ForgeRest)
{
    /// <summary>Whether the commander has a slot left for another item, by the run's limit.</summary>
    public bool HasFreeItemSlot => RunLoadout.HasFreeItemSlot(EquippedItemIds.Count);
}
