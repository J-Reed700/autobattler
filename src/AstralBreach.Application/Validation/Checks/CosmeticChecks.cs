using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>
/// Checks hero cosmetics: every faction set has one piece per slot, and every battle trophy drop tier has at least one
/// cosmetic.
/// </summary>
internal sealed class CosmeticChecks
{
    private readonly ContentProblemLog _log;
    private readonly IContentCatalog _catalog;

    public CosmeticChecks(ContentProblemLog log, IContentCatalog catalog)
    {
        _log = log;
        _catalog = catalog;
    }

    public void CheckAll()
    {
        string section = _log.Section(nameof(_catalog.Cosmetics));
        HeroCosmeticDefinition[] cosmetics = [.. _catalog.Cosmetics.Values.OrderBy(static c => c.Id.Value, StringComparer.Ordinal)];

        CheckSets(section, cosmetics);
        CheckDropPools(section, cosmetics);
    }

    private void CheckSets(string section, HeroCosmeticDefinition[] cosmetics)
    {
        bool unreadable = _log.LoaderReportedAny(loaded => IsUnreadableSetOrStyle(loaded, section));
        if (unreadable)
        {
            return;
        }

        foreach (CosmeticSetId setId in Enum.GetValues<CosmeticSetId>())
        {
            HeroCosmeticDefinition[] members = [.. cosmetics.Where(c => c.Acquisition.SetId == setId)];
            int distinctSlots = members.Select(static c => c.Slot).Distinct().Count();
            if (members.Length != CosmeticSetRules.PiecesPerSet || distinctSlots != CosmeticSetRules.PiecesPerSet)
            {
                _log.Report(ContentProblemKind.InvalidCosmeticSet, section, setId.ToString());
            }
        }
    }

    private void CheckDropPools(string section, HeroCosmeticDefinition[] cosmetics)
    {
        bool unreadable = _log.LoaderReportedAny(loaded => IsUnreadableUnlockKind(loaded, section));
        if (unreadable)
        {
            return;
        }

        foreach (TrophyTier tier in Enum.GetValues<TrophyTier>())
        {
            if (!cosmetics.Any(c => c.Acquisition.Unlock is BattleTrophyUnlock trophy && trophy.Tier == tier))
            {
                _log.Report(ContentProblemKind.EmptyCosmeticDropPool, section, tier.ToString());
            }
        }
    }

    private static bool IsUnreadableUnlockKind(ContentProblem loaded, string section) =>
        loaded.Location.StartsWith(section, StringComparison.Ordinal)
        && (loaded.Location.EndsWith(".Unlock", StringComparison.Ordinal)
            || loaded.Location.EndsWith(".Unlock.Kind", StringComparison.Ordinal))
        && loaded.Kind != ContentProblemKind.UnknownField;

    private static bool IsUnreadableSetOrStyle(ContentProblem loaded, string section) =>
        loaded.Location.StartsWith(section, StringComparison.Ordinal)
        && (loaded.Location.EndsWith(".SetId", StringComparison.Ordinal)
            || loaded.Location.EndsWith(".Style", StringComparison.Ordinal))
        && loaded.Kind != ContentProblemKind.UnknownField;
}
