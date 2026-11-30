using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner;

internal sealed record BattleRunRequest(
    BattleEncounterSetup Encounter,
    UnitDefId CommanderUnitId,
    int CommanderStartingHp,
    int? CommanderMaxHpOverride,
    IReadOnlyList<BattleDeckCard> Deck,
    IReadOnlyList<RelicDefId> RelicIds,
    IReadOnlyList<ItemDefId> CommanderEquippedItemIds,
    BattleModeKind Mode,
    ulong Seed)
{
    /// <summary>The battle this request describes.</summary>
    public BattleSetupConfig ToBattleSetup() =>
        new(
            Encounter: Encounter,
            Commander: new BattleCommanderSetup(CommanderUnitId, CommanderStartingHp, CommanderMaxHpOverride, CommanderEquippedItemIds),
            Deck: Deck,
            RelicIds: RelicIds,
            Mode: Mode,
            PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
            Seed: Seed);
}
