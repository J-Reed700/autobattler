using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>Save-file shape of one finished run in the meta profile's history (<see cref="RunHistoryEntry"/>).</summary>
internal sealed class RunHistoryEntryDto
{
    public required RunId RunId { get; init; }
    public required ulong Seed { get; init; }
    public required CommanderDefId CommanderId { get; init; }
    public required BattleModeKind Mode { get; init; }
    public required int BreachDepth { get; init; }
    public required bool Victory { get; init; }
    public required int ActReached { get; init; }
    public required int BattlesWon { get; init; }
    public required int ElitesDefeated { get; init; }
    public required int FloorsCleared { get; init; }
    public required int RemainingHp { get; init; }
    public required int MaxHp { get; init; }
    public required int FinalSalvage { get; init; }
    public required int DeckSize { get; init; }
    public required int UpgradedCards { get; init; }
    public required int EnchantedCards { get; init; }
    public required int EquippedGearCount { get; init; }
    public required IReadOnlyList<RelicDefId> RelicIds { get; init; }
    public required IReadOnlyList<CardDefId> DeckCardIds { get; init; }
    public required RunScoreBreakdownDto Score { get; init; }
    public required DateTimeOffset CompletedAtUtc { get; init; }
    public required IReadOnlyList<CosmeticDefId> MasteryUnlockedCosmeticIds { get; init; }

    public static RunHistoryEntryDto FromDomain(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new RunHistoryEntryDto
        {
            RunId = entry.Identity.RunId,
            Seed = entry.Identity.Seed,
            CommanderId = entry.Identity.CommanderId,
            Mode = entry.Identity.Mode,
            BreachDepth = entry.Identity.BreachDepth,
            Victory = entry.Outcome.Victory,
            ActReached = entry.Outcome.ActReached,
            BattlesWon = entry.Outcome.BattlesWon,
            ElitesDefeated = entry.Outcome.ElitesDefeated,
            FloorsCleared = entry.Outcome.FloorsCleared,
            RemainingHp = entry.Performance.RemainingHp,
            MaxHp = entry.Performance.MaxHp,
            FinalSalvage = entry.Performance.FinalSalvage,
            DeckSize = entry.Performance.DeckSize,
            UpgradedCards = entry.Performance.UpgradedCards,
            EnchantedCards = entry.Performance.EnchantedCards,
            EquippedGearCount = entry.Performance.EquippedGearCount,
            RelicIds = entry.Build.RelicIds,
            DeckCardIds = entry.Build.DeckCardIds,
            Score = RunScoreBreakdownDto.FromDomain(entry.Score),
            CompletedAtUtc = entry.CompletedAtUtc,
            MasteryUnlockedCosmeticIds = entry.MasteryUnlocks.CosmeticIds
        };
    }

    public RunHistoryEntry ToDomain() => new(
        new RunIdentity(RunId, Seed, CommanderId, Mode, BreachDepth),
        new RunOutcome(Victory, ActReached, BattlesWon, ElitesDefeated, FloorsCleared),
        new RunPerformance(RemainingHp, MaxHp, FinalSalvage, DeckSize, UpgradedCards, EnchantedCards, EquippedGearCount),
        new RunBuildSummary(RelicIds, DeckCardIds),
        Score.ToDomain(),
        CompletedAtUtc,
        new RunMasteryUnlocks([.. MasteryUnlockedCosmeticIds]));
}
