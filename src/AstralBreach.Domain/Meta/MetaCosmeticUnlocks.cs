using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>Pure query computing deterministic prestige-mastery cosmetics earned by a finished run.</summary>
public static class MetaCosmeticUnlocks
{
    public static ImmutableArray<CosmeticDefId> EarnedFromRun(
        RunHistoryEntry entry,
        IContentDefinitions catalog,
        IReadOnlySet<CosmeticDefId> alreadyOwned)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(alreadyOwned);

        return
        [
            .. catalog.Cosmetics.Values
                .Where(cosmetic =>
                    !alreadyOwned.Contains(cosmetic.Id) &&
                    cosmetic.Acquisition.Unlock.IsEarnedByRun(
                        entry.Outcome.Victory,
                        entry.Identity.BreachDepth,
                        entry.Score.Grade))
                .OrderBy(static cosmetic => cosmetic.Id.Value, StringComparer.Ordinal)
                .Select(static cosmetic => cosmetic.Id)
        ];
    }
}
