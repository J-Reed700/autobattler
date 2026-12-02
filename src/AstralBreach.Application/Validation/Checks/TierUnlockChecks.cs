using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>Checks the augments that unlock the tiers of a unit's promotion.</summary>
internal sealed class TierUnlockChecks
{
    private const string ApexUnlockName = "apex";

    private readonly ContentProblemLog _log;

    public TierUnlockChecks(ContentProblemLog log)
    {
        _log = log;
    }

    /// <summary>
    /// Each movement archetype has one tier 2 unlock and there is one tier 3 unlock, which a promotion fits when its
    /// unit's definition names none of its own. A duplicate is reported at each unlock that repeats one. An unlock
    /// whose archetype or tier the loader could not read takes no part, and leaves the lack of one it might have
    /// been unreported, since which it was is unknown.
    /// </summary>
    public void OneEach(IEnumerable<TriggerDefinition> augments)
    {
        string section = _log.Section(nameof(IContentCatalog.Augments));
        List<(string At, TierUnlock Unlock)> unlocks = [.. augments
            .OrderBy(augment => augment.Id.Value, StringComparer.Ordinal)
            .Where(augment => augment.Attachment.Unlock is not null)
            .Select(augment => (At: $"{_log.Owner(nameof(IContentCatalog.Augments), augment.Id.Value)}.Unlocks", Unlock: augment.Attachment.Unlock!))
            .Where(entry => !_log.LoaderFoundMissingOrUnreadable($"{entry.At}.Archetype"))];
        bool unreadable = _log.LoaderReportedAny(loaded => IsUnreadableUnlock(loaded, section));

        foreach (MovementArchetype archetype in Enum.GetValues<MovementArchetype>())
        {
            ExactlyOne(section, archetype.ToString(), ".Archetype", unreadable,
                [.. unlocks.Where(entry => entry.Unlock is ArchetypeUnlock named && named.Archetype == archetype).Select(entry => entry.At)]);
        }

        ExactlyOne(section, ApexUnlockName, ".Tier", unreadable,
            [.. unlocks.Where(entry => entry.Unlock is ApexUnlock).Select(entry => entry.At)]);
    }

    // The tier, or the archetype of a tier 2 unlock, was left out, blank or out of range. A stray archetype on the
    // apex unlock leaves it fully known.
    private static bool IsUnreadableUnlock(ContentProblem loaded, string section) =>
        loaded.Location.StartsWith(section, StringComparison.Ordinal)
        && (loaded.Location.EndsWith(".Unlocks.Tier", StringComparison.Ordinal)
            || (loaded.Location.EndsWith(".Unlocks.Archetype", StringComparison.Ordinal) && loaded.Kind != ContentProblemKind.UnknownField));

    private void ExactlyOne(string section, string name, string field, bool unreadable, IReadOnlyList<string> holders)
    {
        if (holders.Count == 0)
        {
            if (!unreadable)
            {
                _log.Report(ContentProblemKind.MissingTierUnlock, section, name);
            }

            return;
        }

        if (holders.Count > 1)
        {
            foreach (string holder in holders)
            {
                _log.Report(ContentProblemKind.DuplicateTierUnlock, $"{holder}{field}", name);
            }
        }
    }
}
