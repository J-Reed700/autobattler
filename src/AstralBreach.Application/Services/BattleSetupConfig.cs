using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>
/// Everything a battle starts from: the fight and where the run stands, the commander and the deck and relics the
/// player brings, the mode with its pulse length, and the seed every random roll in the battle derives from.
/// </summary>
public sealed record BattleSetupConfig(
    BattleEncounterSetup Encounter,
    BattleCommanderSetup Commander,
    IReadOnlyList<BattleDeckCard> Deck,
    IReadOnlyList<RelicDefId> RelicIds,
    BattleModeKind Mode,
    int PulseDurationTicks,
    ulong Seed);
