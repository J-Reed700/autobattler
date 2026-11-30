using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.BalanceRunner;

internal sealed record BattleRunRequest(
    EncounterDefinition Encounter,
    UnitDefId CommanderUnitId,
    int CommanderStartingHp,
    int? CommanderMaxHpOverride,
    IReadOnlyList<RunCardEntry> RunDeckCards,
    IReadOnlyList<RelicDefId> RelicIds,
    IReadOnlyList<ItemDefId> CommanderEquippedItemIds,
    BattleModeKind Mode,
    int BreachDepth,
    ulong Seed,
    int? FloorIndexOverride = null);
