using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>Fights one encounter once per seed with a unit card in the deck, and sums the telemetry of the units that fought.</summary>
internal sealed class UnitTrialRunner(IContentCatalog catalog)
{
    // The first two are the multiplier and the increment of a 64-bit linear congruential generator, which mix the trial
    // seed and the card into the deck seed. The act step is a small odd constant that keeps one act's decks apart from another's.
    private const ulong SeedMultiplier = 6364136223846793005UL;
    private const ulong CardHashMultiplier = 1442695040888963407UL;
    private const ulong ActStep = 37UL;

    /// <summary>The telemetry of the trials of <paramref name="conditions"/>, summed in seed order.</summary>
    public UnitTelemetryLedger Run(
        UnitAuditEntry entry,
        ProgressionProfile baseProfile,
        EncounterDefinition encounter,
        TrialConditions conditions)
    {
        // Seeded from the card's id with a hash that is the same in every process, so a trial replays exactly.
        ulong cardHash = StableHash.Of(entry.Card.Id.Value);

        var battles = ParallelTrials.Run(
            conditions.Trials,
            seed =>
            {
                ulong deckSeed = unchecked(
                    (seed * SeedMultiplier) +
                    (cardHash * CardHashMultiplier) +
                    ((ulong)encounter.ActNumber * ActStep));

                List<BattleDeckCard> deck = UnitAuditDeck.Build(baseProfile.Deck, entry.Card.Id, entry.DraftPool, new DeterministicRng(deckSeed));
                BattleRunRequest request = (baseProfile with { Deck = deck }).RequestFor(
                    TrialEncounters.AtTierFloor(encounter, conditions.Depth),
                    entry.Commander.UnitDefId,
                    conditions.Mode,
                    seed);

                return BotBattleRunner.Run(catalog, request).Telemetry.UnitTelemetry;
            });

        return UnitTelemetryLedger.OfBattles(battles);
    }
}
