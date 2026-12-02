using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>Makes the dossier's keyword badges, each with the Codex entry it opens.</summary>
internal static class DossierBadges
{
    /// <summary>A badge reading <paramref name="text"/> that opens the entry <paramref name="glossaryId"/>.</summary>
    public static DossierBadgeModel Badge(string text, Color accent, string glossaryId) =>
        new(text, accent, glossaryId, DossierText.CodexTooltip(KeywordGlossary.FindById(glossaryId)));

    /// <summary>A badge for each of <paramref name="traits"/>, in order; none for a unit without traits.</summary>
    public static IReadOnlyList<DossierBadgeModel> Traits(IReadOnlyList<UnitTrait>? traits) => traits is null
        ? []
        : [.. traits.Select(trait => Badge(BadgeText.For(trait), AstralPalette.ForTrait(trait), DossierGlossaryIds.Trait(trait)))];

    /// <summary>
    /// A badge for each status in <paramref name="statuses"/> with stacks left, in the statuses' order; null for a unit
    /// with no statuses at all.
    /// </summary>
    public static IReadOnlyList<DossierBadgeModel>? Statuses(IReadOnlyDictionary<StatusType, int> statuses) => statuses.Count == 0
        ? null
        : [.. statuses.OrderBy(status => status.Key)
            .Where(status => status.Value > 0)
            .Select(status => Badge(
                UnitDossierText.Status(status.Key, status.Value),
                AstralPalette.ForStatus(status.Key),
                DossierGlossaryIds.Status(status.Key)))];

    /// <summary>
    /// A badge for each glossary keyword <paramref name="text"/> names, in order of first mention; null when it names none.
    /// </summary>
    public static IReadOnlyList<DossierBadgeModel>? Keywords(string text)
    {
        IReadOnlyList<(string Keyword, string Explanation)> keywords = KeywordGlossary.ExtractKeywords(text);
        return keywords.Count == 0
            ? null
            : [.. keywords.Select(keyword => KeywordGlossary.FindById(keyword.Keyword))
                .OfType<GlossaryEntry>()
                .Select(entry => Badge(entry.Title.ToUpperInvariant(), entry.Accent, entry.Id))];
    }
}
