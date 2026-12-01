using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>
/// The meta profiles whose saves are generated, built only through <see cref="MetaProfile"/>'s own operations so each is
/// a state the game can reach: a new profile, one run, a run lost in its first fight, a victory shallower than the
/// commander's best, and a long-played profile with a full run history, unlocked cosmetics and cosmetics equipped on
/// several commanders.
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
            ("oneRun", MetaProfile.Empty.RecordRun(HistoryEntry(0, commanders))),
            ("firstFightLoss", MetaProfile.Empty.RecordRun(
                HistoryEntry(0, commanders) with { Outcome = new RunOutcome(Victory: false, ActReached: 1, BattlesWon: 0, ElitesDefeated: 0) })),
            ("shallowerVictory", MetaProfile.Empty
                .RecordRun(AtBreachDepth(HistoryEntry(0, commanders), 4))
                .RecordRun(AtBreachDepth(HistoryEntry(commanders.Length, commanders), 2))),
            ("fullHistory", Equip(Unlock(FullHistory(commanders), catalog), commanders, catalog))
        ];
    }

    /// <summary>Records one more run than the history keeps, so the oldest has been dropped.</summary>
    private static MetaProfile FullHistory(CommanderDefinition[] commanders)
    {
        MetaProfile profile = MetaProfile.Empty;
        for (int i = 0; i <= MetaProfile.MaxRecentRuns; i++)
        {
            profile = profile.RecordRun(HistoryEntry(i, commanders));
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
            // Each commander takes a different cosmetic per slot, and later commanders fill fewer slots.
            foreach (IGrouping<CosmeticSlot, HeroCosmeticDefinition> slot in cosmetics.GroupBy(static d => d.Slot).Skip(c))
            {
                HeroCosmeticDefinition[] options = [.. slot];
                profile = profile.EquipCosmetic(commanders[c].Id, options[c % options.Length]);
            }
        }

        return profile;
    }

    private static RunHistoryEntry AtBreachDepth(RunHistoryEntry entry, int breachDepth) =>
        entry with { Identity = entry.Identity with { BreachDepth = breachDepth } };

    private static RunHistoryEntry HistoryEntry(int index, CommanderDefinition[] commanders)
    {
        CommanderDefinition commander = commanders[index % commanders.Length];
        ulong seed = 0xF1C5_0000UL + (ulong)index;
        bool victory = index % 3 == 0;
        // One entry carries a non-UTC offset so the round trip covers how offsets are written.
        TimeSpan offset = index == 1 ? TimeSpan.FromHours(2) : TimeSpan.Zero;
        return new RunHistoryEntry(
            new RunIdentity(
                RunId: RunIds.For(seed, commander.Id, TestHelpers.RunStamp),
                Seed: seed,
                CommanderId: commander.Id,
                Mode: index % 2 == 0 ? BattleModeKind.TacticalClash : BattleModeKind.RealtimeBlitz,
                BreachDepth: index % 6),
            CommanderName: commander.Name,
            new RunOutcome(
                Victory: victory,
                ActReached: victory ? RunActs.Total : 1 + (index % 2),
                BattlesWon: 3 + index,
                ElitesDefeated: index % 4),
            new DateTimeOffset(FirstRunCompletedAt.DateTime.AddHours(index * 7), offset));
    }
}
