using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>
/// The meta profiles whose saves are generated, built only through <see cref="MetaProfile"/>'s own operations.
/// </summary>
internal static class GeneratedMetaProfiles
{
    private const int CommandersWithCosmetics = 3;
    private static readonly DateTimeOffset FirstRunCompletedAt = new(2026, 10, 1, 18, 30, 0, TimeSpan.Zero);

    public static IReadOnlyList<(string Name, MetaProfile Profile)> Build(JsonContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        CommanderDefinition[] commanders = [.. catalog.Commanders.Values.OrderBy(static c => c.Id.Value, StringComparer.Ordinal)];
        return
        [
            ("empty", MetaProfile.Empty),
            ("oneRun", MetaProfile.Empty.RecordRun(HistoryEntry(0, commanders), catalog)),
            ("firstFightLoss", MetaProfile.Empty.RecordRun(
                RunHistoryEntry.Create(
                    HistoryEntry(0, commanders).Identity,
                    new RunOutcome(Victory: false, ActReached: 1, BattlesWon: 0, ElitesDefeated: 0, FloorsCleared: 0),
                    HistoryEntry(0, commanders).Performance with { RemainingHp = 0 },
                    HistoryEntry(0, commanders).Build,
                    HistoryEntry(0, commanders).CompletedAtUtc),
                catalog)),
            ("shallowerVictory", MetaProfile.Empty
                .RecordRun(AtBreachDepth(HistoryEntry(0, commanders), 4), catalog)
                .RecordRun(AtBreachDepth(HistoryEntry(commanders.Length, commanders), 2), catalog)),
            ("fullHistory", Equip(Unlock(FullHistory(commanders, catalog), catalog), commanders, catalog))
        ];
    }

    private static MetaProfile FullHistory(CommanderDefinition[] commanders, JsonContentCatalog catalog)
    {
        MetaProfile profile = MetaProfile.Empty;
        for (int i = 0; i <= MetaProfile.MaxRecentRuns; i++)
        {
            profile = profile.RecordRun(HistoryEntry(i, commanders), catalog);
        }

        return profile;
    }

    private static MetaProfile Unlock(MetaProfile profile, JsonContentCatalog catalog) =>
        catalog.Cosmetics.Keys
            .OrderBy(static id => id.Value, StringComparer.Ordinal)
            .Aggregate(profile, static (current, id) => current.UnlockCosmetic(id));

    private static MetaProfile Equip(MetaProfile profile, CommanderDefinition[] commanders, JsonContentCatalog catalog)
    {
        HeroCosmeticDefinition[] cosmetics = [.. catalog.Cosmetics.Values.OrderBy(static c => c.Id.Value, StringComparer.Ordinal)];
        for (int c = 0; c < CommandersWithCosmetics; c++)
        {
            foreach (IGrouping<CosmeticSlot, HeroCosmeticDefinition> slot in cosmetics.GroupBy(static d => d.Slot).Skip(c))
            {
                HeroCosmeticDefinition[] options = [.. slot];
                profile = profile.EquipCosmetic(commanders[c].Id, options[c % options.Length]);
            }
        }

        return profile;
    }

    private static RunHistoryEntry AtBreachDepth(RunHistoryEntry entry, int breachDepth) =>
        RunHistoryEntry.Create(
            entry.Identity with { BreachDepth = breachDepth },
            entry.Outcome,
            entry.Performance,
            entry.Build,
            entry.CompletedAtUtc);

    private static RunHistoryEntry HistoryEntry(int index, CommanderDefinition[] commanders)
    {
        CommanderDefinition commander = commanders[index % commanders.Length];
        ulong seed = 0xF1C5_0000UL + (ulong)index;
        bool victory = index % 3 == 0;
        TimeSpan offset = index == 1 ? TimeSpan.FromHours(2) : TimeSpan.Zero;
        int battles = 3 + index;
        return RunHistoryEntry.Create(
            new RunIdentity(
                RunId: RunIds.For(seed, commander.Id, TestHelpers.RunStamp),
                Seed: seed,
                CommanderId: commander.Id,
                Mode: index % 2 == 0 ? BattleModeKind.TacticalClash : BattleModeKind.RealtimeBlitz,
                BreachDepth: index % 6),
            new RunOutcome(
                Victory: victory,
                ActReached: victory ? RunActs.Total : 1 + (index % 2),
                BattlesWon: battles,
                ElitesDefeated: index % 4,
                FloorsCleared: battles + 2),
            new RunPerformance(
                RemainingHp: victory ? 60 : 0,
                MaxHp: 75,
                FinalSalvage: 80 + (index * 5),
                DeckSize: commander.StartingKit.DeckCardIds.Count,
                UpgradedCards: index % 4,
                EnchantedCards: index % 2,
                EquippedGearCount: index % 3),
            new RunBuildSummary(
                [commander.StartingKit.RelicId],
                commander.StartingKit.DeckCardIds),
            new DateTimeOffset(FirstRunCompletedAt.DateTime.AddHours(index * 7), offset));
    }
}
