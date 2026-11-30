using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner;

/// <summary>A battle for the bot to play: the fight, the commander, the deck and relics it brings, the mode and the seed.</summary>
internal sealed record BattleRunRequest(
    BattleEncounterSetup Encounter,
    BattleCommanderSetup Commander,
    IReadOnlyList<BattleDeckCard> Deck,
    IReadOnlyList<RelicDefId> RelicIds,
    BattleModeKind Mode,
    ulong Seed)
{
    /// <summary>The battle this request describes.</summary>
    public BattleSetupConfig ToBattleSetup() =>
        new(
            Encounter: Encounter,
            Commander: Commander,
            Deck: Deck,
            RelicIds: RelicIds,
            Mode: Mode,
            PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
            Seed: Seed);
}
