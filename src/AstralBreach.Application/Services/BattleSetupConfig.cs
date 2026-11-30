using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

public sealed record BattleSetupConfig(
    EncounterDefId EncounterId,
    UnitDefId CommanderUnitId,
    int CommanderCurrentHp,
    IReadOnlyList<CardDefId> DeckCardIds,
    ulong Seed,
    BattleModeKind Mode = BattleModeKind.TacticalClash,
    IReadOnlyList<RelicDefId>? RelicIds = null,
    int PulseDurationTicks = BattleAggregate.DefaultPulseDurationTicks,
    IReadOnlyList<RunCardEntry>? RunDeckCards = null,
    int? CommanderMaxHpOverride = null,
    IReadOnlyList<ItemDefId>? CommanderEquippedItemIds = null,
    int BreachDepth = 0,
    int ActNumber = 1,
    int FloorIndex = 0,
    SectorModifier SectorModifier = SectorModifier.None);
