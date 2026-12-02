using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// Every commander and cosmetic a restored profile refers to, checked against the content in one place, as a run's are
/// in <see cref="Run.RunContentReferences"/>. A profile saved before content was removed would otherwise show records
/// and cosmetics the game can no longer draw.
/// </summary>
internal static class MetaProfileContentReferences
{
    /// <exception cref="UnknownContentException">A reference doesn't resolve; the message names every one that doesn't.</exception>
    public static void Check(MetaProfile profile, IContentDefinitions content)
    {
        IEnumerable<string> missing =
        [
            .. Missing(content.Commanders, profile.HighestDepthByCommander.Keys, "commander with a depth cleared"),
            .. Missing(content.Commanders, profile.RecentRuns.Select(static entry => entry.Identity.CommanderId), "commander in the run history"),
            .. Missing(content.Commanders, profile.EquippedCosmeticsByCommander.Keys, "commander wearing cosmetics"),
            .. Missing(content.Cosmetics, profile.UnlockedCosmeticIds, "unlocked cosmetic"),
            .. Missing(content.Cosmetics, profile.EquippedCosmeticsByCommander.Values.SelectMany(static slots => slots.Values), "worn cosmetic")
        ];
        string[] problems = [.. missing.Distinct(StringComparer.Ordinal)];
        if (problems.Length > 0)
        {
            throw new UnknownContentException($"Profile refers to content that no longer exists: {string.Join("; ", problems)}.");
        }
    }

    private static IEnumerable<string> Missing<TId, TDefinition>(IReadOnlyDictionary<TId, TDefinition> definitions, IEnumerable<TId> ids, string role)
        where TId : struct =>
        ids.Where(id => !definitions.ContainsKey(id)).Select(id => $"{role} {id}");
}
