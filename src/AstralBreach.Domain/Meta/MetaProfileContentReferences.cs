using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// Every commander, relic, card and cosmetic a restored profile refers to, checked against the content in one place.
/// A profile saved before content was removed would otherwise show records and builds the game can no longer draw.
/// </summary>
internal static class MetaProfileContentReferences
{
    /// <exception cref="UnknownContentException">A reference doesn't resolve; the message names every one that doesn't.</exception>
    public static void Check(
        CareerProgress career,
        ImmutableArray<RunHistoryEntry> recordedRuns,
        ImmutableArray<CosmeticDefId> unlockedCosmeticIds,
        ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander,
        IContentDefinitions content)
    {
        IEnumerable<string> missing =
        [
            .. Missing(content.Commanders, career.Commanders.Keys, "commander with lifetime records"),
            .. Missing(content.Commanders, MilestoneCommanders(career.Records), "commander in career milestones"),
            .. Missing(content.Commanders, recordedRuns.Select(static entry => entry.Identity.CommanderId), "commander in the run history"),
            .. Missing(content.Commanders, equippedCosmeticsByCommander.Keys, "commander wearing cosmetics"),
            .. Missing(content.Relics, recordedRuns.SelectMany(static entry => entry.Build.RelicIds), "relic in run build"),
            .. Missing(content.Cards, recordedRuns.SelectMany(static entry => entry.Build.DeckCardIds), "card in run deck"),
            .. Missing(content.Cosmetics, unlockedCosmeticIds, "unlocked cosmetic"),
            .. Missing(content.Cosmetics, recordedRuns.SelectMany(static entry => entry.MasteryUnlocks.CosmeticIds), "cosmetic unlocked by a run"),
            .. Missing(content.Cosmetics, equippedCosmeticsByCommander.Values.SelectMany(static slots => slots.Values), "worn cosmetic")
        ];
        string[] problems = [.. missing.Distinct(StringComparer.Ordinal)];
        if (problems.Length > 0)
        {
            throw new UnknownContentException($"Profile refers to content that no longer exists: {string.Join("; ", problems)}.");
        }
    }

    private static IEnumerable<CommanderDefId> MilestoneCommanders(CareerRecords records)
    {
        CareerMilestone?[] milestones =
        [
            records.HighestScore,
            records.DeepestVictory,
            records.MostElites,
            records.CleanestVictory,
            records.LeanestVictory,
            records.BiggestRelicHoard,
            records.HighestSalvage
        ];
        foreach (CareerMilestone? milestone in milestones)
        {
            if (milestone is not null)
            {
                yield return milestone.CommanderId;
            }
        }
    }

    private static IEnumerable<string> Missing<TId, TDefinition>(IReadOnlyDictionary<TId, TDefinition> definitions, IEnumerable<TId> ids, string role)
        where TId : struct =>
        ids.Where(id => !definitions.ContainsKey(id)).Select(id => $"{role} {id}");
}
