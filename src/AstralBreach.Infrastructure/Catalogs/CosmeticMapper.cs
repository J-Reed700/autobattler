using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Maps cosmetics.json to the catalog's hero cosmetics.</summary>
internal static class CosmeticMapper
{
    private const string Section = nameof(IContentDefinitions.Cosmetics);
    private static readonly HexColor DefaultColor = HexColor.Parse("#000000");

    public static Dictionary<CosmeticDefId, HeroCosmeticDefinition> Map(ContentLoad load) =>
        load.Entries<CosmeticDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields))
            .ToDictionary(cosmetic => cosmetic.Id);

    private static HeroCosmeticDefinition ToDefinition(CosmeticDto cosmetic, EntryFields fields) => new(
        Id: new CosmeticDefId(cosmetic.Id),
        Name: fields.StatedText(nameof(cosmetic.Name), cosmetic.Name),
        Description: fields.StatedText(nameof(cosmetic.Description), cosmetic.Description),
        Slot: fields.Stated(nameof(cosmetic.Slot), cosmetic.Slot),
        Rarity: fields.Stated(nameof(cosmetic.Rarity), cosmetic.Rarity),
        Look: new CosmeticLook(
            Style: fields.Stated(nameof(cosmetic.Style), cosmetic.Style),
            PrimaryColor: ParseColor(fields, nameof(cosmetic.PrimaryColorHex), cosmetic.PrimaryColorHex),
            SecondaryColor: ParseColor(fields, nameof(cosmetic.SecondaryColorHex), cosmetic.SecondaryColorHex)),
        Acquisition: new CosmeticAcquisition(
            SetId: fields.Stated(nameof(cosmetic.SetId), cosmetic.SetId),
            Unlock: fields.StatedObject(nameof(cosmetic.Unlock), cosmetic.Unlock, MapUnlock, CosmeticUnlockRule.EliteAndBoss)));

    private static HexColor ParseColor(EntryFields fields, string field, string? raw)
    {
        string text = fields.NonBlankText(field, raw);
        if (string.IsNullOrWhiteSpace(raw))
        {
            return DefaultColor;
        }

        if (!HexColor.TryParse(text, out HexColor parsed))
        {
            fields.ReportAt(field, ContentProblemKind.InvalidHexColor, text);
            return DefaultColor;
        }

        return parsed;
    }

    private static CosmeticUnlockRule MapUnlock(UnlockDto unlock, EntryFields fields)
    {
        if (!fields.TryStated(nameof(unlock.Kind), unlock.Kind, out CosmeticUnlockKind kind))
        {
            return CosmeticUnlockRule.EliteAndBoss;
        }

        return kind switch
        {
            CosmeticUnlockKind.EliteAndBossDrop => MapBattleDrop(unlock, fields, CosmeticUnlockRule.EliteAndBoss),
            CosmeticUnlockKind.ApexOrBossDrop => MapBattleDrop(unlock, fields, CosmeticUnlockRule.ApexOrBoss),
            CosmeticUnlockKind.ActBossDrop => MapBattleDrop(unlock, fields, CosmeticUnlockRule.ActBoss),
            CosmeticUnlockKind.BreachDepthVictory => MapBreachDepthUnlock(unlock, fields),
            CosmeticUnlockKind.RunGradeAchieved => MapRunGradeUnlock(unlock, fields),
            _ => throw new ArgumentOutOfRangeException(nameof(unlock), kind, "Unknown cosmetic unlock kind.")
        };
    }

    private static CosmeticUnlockRule MapBattleDrop(UnlockDto unlock, EntryFields fields, CosmeticUnlockRule rule)
    {
        RejectBreachDepth(unlock, fields);
        RejectGrade(unlock, fields);
        return rule;
    }

    private static CosmeticUnlockRule MapBreachDepthUnlock(UnlockDto unlock, EntryFields fields)
    {
        RejectGrade(unlock, fields);
        if (!fields.TryStated(nameof(unlock.RequiredBreachDepth), unlock.RequiredBreachDepth, out int depth))
        {
            return CosmeticUnlockRule.ForBreachDepthVictory(BreachDepthModifiers.MinBreachDepth);
        }

        if (!BreachDepthModifiers.IsBreachDepth(depth))
        {
            fields.ReportAt(
                nameof(unlock.RequiredBreachDepth),
                ContentProblemKind.ValueOutOfRange,
                depth.ToString(CultureInfo.InvariantCulture));
            return CosmeticUnlockRule.ForBreachDepthVictory(BreachDepthModifiers.MinBreachDepth);
        }

        return CosmeticUnlockRule.ForBreachDepthVictory(depth);
    }

    private static CosmeticUnlockRule MapRunGradeUnlock(UnlockDto unlock, EntryFields fields)
    {
        RejectBreachDepth(unlock, fields);
        if (!fields.TryStated(nameof(unlock.RequiredGrade), unlock.RequiredGrade, out RunGrade grade))
        {
            return CosmeticUnlockRule.ForRunGrade(RunGrade.S);
        }

        if (!RunGrades.IsDefined(grade))
        {
            fields.ReportAt(nameof(unlock.RequiredGrade), ContentProblemKind.ValueOutOfRange, grade.ToString());
            return CosmeticUnlockRule.ForRunGrade(RunGrade.S);
        }

        return CosmeticUnlockRule.ForRunGrade(grade);
    }

    private static void RejectBreachDepth(UnlockDto unlock, EntryFields fields)
    {
        if (unlock.RequiredBreachDepth is not null)
        {
            fields.ReportAt(nameof(unlock.RequiredBreachDepth), ContentProblemKind.UnknownField, "requiredBreachDepth");
        }
    }

    private static void RejectGrade(UnlockDto unlock, EntryFields fields)
    {
        if (unlock.RequiredGrade is not null)
        {
            fields.ReportAt(nameof(unlock.RequiredGrade), ContentProblemKind.UnknownField, "requiredGrade");
        }
    }

    private sealed class CosmeticDto : ContentEntry
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public CosmeticSlot? Slot { get; init; }
        public CosmeticRarity? Rarity { get; init; }
        public CosmeticStyle? Style { get; init; }
        public string? PrimaryColorHex { get; init; }
        public string? SecondaryColorHex { get; init; }
        public CosmeticSetId? SetId { get; init; }
        public UnlockDto? Unlock { get; init; }
    }

    private sealed class UnlockDto : KeyCheckedObject
    {
        public CosmeticUnlockKind? Kind { get; init; }
        public int? RequiredBreachDepth { get; init; }
        public RunGrade? RequiredGrade { get; init; }
    }
}
