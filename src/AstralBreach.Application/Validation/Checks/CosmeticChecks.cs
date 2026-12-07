using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>
/// Checks hero cosmetics: each style belongs to its cosmetic's slot, every faction set has one piece per slot, and
/// every battle trophy drop tier has at least one eligible cosmetic.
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

        foreach (HeroCosmeticDefinition cosmetic in cosmetics)
        {
            CheckEntry(cosmetic);
        }

        CheckSets(section, cosmetics);
        CheckDropPools(section, cosmetics);
    }

    private void CheckEntry(HeroCosmeticDefinition cosmetic)
    {
        string at = _log.Owner(nameof(_catalog.Cosmetics), cosmetic.Id.Value);
        string styleAt = $"{at}.Style";
        string slotAt = $"{at}.Slot";
        if (!_log.LoaderFoundMissingOrUnreadable(styleAt)
            && !_log.LoaderFoundMissingOrUnreadable(slotAt)
            && CosmeticStyles.SlotOf(cosmetic.Look.Style) != cosmetic.Slot)
        {
            _log.Report(ContentProblemKind.CosmeticStyleSlotMismatch, styleAt, cosmetic.Look.Style.ToString());
        }
    }

    private void CheckSets(string section, HeroCosmeticDefinition[] cosmetics)
    {
        bool unreadable = _log.LoaderReportedAny(loaded => IsUnreadableSetOrSlot(loaded, section));
        if (unreadable)
        {
            return;
        }

        int slotCount = Enum.GetValues<CosmeticSlot>().Length;
        foreach (CosmeticSetId setId in Enum.GetValues<CosmeticSetId>())
        {
            HeroCosmeticDefinition[] members = [.. cosmetics.Where(c => c.Acquisition.SetId == setId)];
            int distinctSlots = members.Select(static c => c.Slot).Distinct().Count();
            if (members.Length != CosmeticSetRules.PiecesPerSet || distinctSlots != slotCount)
            {
                _log.Report(ContentProblemKind.InvalidCosmeticSet, section, setId.ToString());
            }
        }
    }

    private void CheckDropPools(string section, HeroCosmeticDefinition[] cosmetics)
    {
        bool unreadable = _log.LoaderReportedAny(loaded =>
            loaded.Location.StartsWith(section, StringComparison.Ordinal)
            && loaded.Location.Contains(".Unlock", StringComparison.Ordinal)
            && loaded.Kind != ContentProblemKind.UnknownField);
        if (unreadable)
        {
            return;
        }

        foreach (CosmeticUnlockKind kind in Enum.GetValues<CosmeticUnlockKind>())
        {
            bool isBattleDrop = kind is CosmeticUnlockKind.EliteAndBossDrop
                or CosmeticUnlockKind.ApexOrBossDrop
                or CosmeticUnlockKind.ActBossDrop;
            if (isBattleDrop && !cosmetics.Any(c => c.Acquisition.Unlock.Kind == kind))
            {
                _log.Report(ContentProblemKind.EmptyCosmeticDropPool, section, kind.ToString());
            }
        }
    }

    private static bool IsUnreadableSetOrSlot(ContentProblem loaded, string section) =>
        loaded.Location.StartsWith(section, StringComparison.Ordinal)
        && (loaded.Location.EndsWith(".SetId", StringComparison.Ordinal)
            || loaded.Location.EndsWith(".Slot", StringComparison.Ordinal))
        && loaded.Kind != ContentProblemKind.UnknownField;
}
