using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Maps cosmetics.json to the catalog's hero cosmetics.</summary>
internal static class CosmeticMapper
{
    private const string Section = nameof(IContentDefinitions.Cosmetics);
    // What a cosmetic whose unlock cannot be read is given, so the load goes on to report every other problem.
    private static readonly CosmeticUnlockRule Placeholder = new BattleTrophyUnlock(TrophyTier.EliteAndBoss);
    private static readonly HexColor DefaultColor = HexColor.Parse("#000000");

    public static Dictionary<CosmeticDefId, HeroCosmeticDefinition> Map(ContentLoad load) =>
        load.Entries<CosmeticDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields))
            .ToDictionary(cosmetic => cosmetic.Id);

    private static HeroCosmeticDefinition ToDefinition(CosmeticDto cosmetic, EntryFields fields) => new(
        Id: new CosmeticDefId(cosmetic.Id),
        Name: fields.StatedText(nameof(cosmetic.Name), cosmetic.Name),
        Description: fields.StatedText(nameof(cosmetic.Description), cosmetic.Description),
        Rarity: fields.Stated(nameof(cosmetic.Rarity), cosmetic.Rarity),
        Look: new CosmeticLook(
            Style: fields.Stated(nameof(cosmetic.Style), cosmetic.Style),
            PrimaryColor: ParseColor(fields, nameof(cosmetic.PrimaryColorHex), cosmetic.PrimaryColorHex),
            SecondaryColor: ParseColor(fields, nameof(cosmetic.SecondaryColorHex), cosmetic.SecondaryColorHex)),
        Acquisition: new CosmeticAcquisition(
            SetId: fields.Stated(nameof(cosmetic.SetId), cosmetic.SetId),
            Unlock: fields.StatedObject(nameof(cosmetic.Unlock), cosmetic.Unlock, MapUnlock, Placeholder)));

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
        if (!fields.TryStated(nameof(unlock.Kind), unlock.Kind, out UnlockKind kind))
        {
            return Placeholder;
        }

        return kind switch
        {
            UnlockKind.EliteAndBossDrop => MapBattleDrop(unlock, fields, kind, TrophyTier.EliteAndBoss),
            UnlockKind.ApexOrBossDrop => MapBattleDrop(unlock, fields, kind, TrophyTier.ApexOrBoss),
            UnlockKind.ActBossDrop => MapBattleDrop(unlock, fields, kind, TrophyTier.ActBoss),
            UnlockKind.BreachDepthVictory => MapBreachDepthUnlock(unlock, fields),
            UnlockKind.RunGradeAchieved => MapRunGradeUnlock(unlock, fields),
            _ => throw new ArgumentOutOfRangeException(nameof(unlock), kind, "Unknown cosmetic unlock kind.")
        };
    }

    private static BattleTrophyUnlock MapBattleDrop(UnlockDto unlock, EntryFields fields, UnlockKind kind, TrophyTier tier)
    {
        RejectBreachDepth(unlock, fields, kind);
        RejectGrade(unlock, fields, kind);
        return new BattleTrophyUnlock(tier);
    }

    private static BreachDepthVictoryUnlock MapBreachDepthUnlock(UnlockDto unlock, EntryFields fields)
    {
        RejectGrade(unlock, fields, UnlockKind.BreachDepthVictory);
        if (!fields.TryStated(nameof(unlock.RequiredBreachDepth), unlock.RequiredBreachDepth, out int depth))
        {
            return new BreachDepthVictoryUnlock(BreachDepthModifiers.MinBreachDepth);
        }

        if (!BreachDepthModifiers.IsBreachDepth(depth))
        {
            fields.ReportAt(
                nameof(unlock.RequiredBreachDepth),
                ContentProblemKind.ValueOutOfRange,
                depth.ToString(CultureInfo.InvariantCulture));
            return new BreachDepthVictoryUnlock(BreachDepthModifiers.MinBreachDepth);
        }

        return new BreachDepthVictoryUnlock(depth);
    }

    private static RunGradeUnlock MapRunGradeUnlock(UnlockDto unlock, EntryFields fields)
    {
        RejectBreachDepth(unlock, fields, UnlockKind.RunGradeAchieved);
        if (!fields.TryStated(nameof(unlock.RequiredGrade), unlock.RequiredGrade, out RunGrade grade))
        {
            return new RunGradeUnlock(RunGrade.S);
        }

        if (!RunGrades.IsDefined(grade))
        {
            fields.ReportAt(nameof(unlock.RequiredGrade), ContentProblemKind.ValueOutOfRange, grade.ToString());
            return new RunGradeUnlock(RunGrade.S);
        }

        return new RunGradeUnlock(grade);
    }

    private static void RejectBreachDepth(UnlockDto unlock, EntryFields fields, UnlockKind kind)
    {
        if (unlock.RequiredBreachDepth is not null)
        {
            fields.ReportAt(nameof(unlock.RequiredBreachDepth), ContentProblemKind.MisplacedUnlockRequirement, kind.ToString());
        }
    }

    private static void RejectGrade(UnlockDto unlock, EntryFields fields, UnlockKind kind)
    {
        if (unlock.RequiredGrade is not null)
        {
            fields.ReportAt(nameof(unlock.RequiredGrade), ContentProblemKind.MisplacedUnlockRequirement, kind.ToString());
        }
    }

    private sealed class CosmeticDto : ContentEntry
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public CosmeticRarity? Rarity { get; init; }
        public CosmeticStyle? Style { get; init; }
        public string? PrimaryColorHex { get; init; }
        public string? SecondaryColorHex { get; init; }
        public CosmeticSetId? SetId { get; init; }
        public UnlockDto? Unlock { get; init; }
    }

    private sealed class UnlockDto : KeyCheckedObject
    {
        public UnlockKind? Kind { get; init; }
        public int? RequiredBreachDepth { get; init; }
        public RunGrade? RequiredGrade { get; init; }
    }

    /// <summary>The kinds of unlock cosmetics.json names; each maps to one <see cref="CosmeticUnlockRule"/>.</summary>
    private enum UnlockKind
    {
        EliteAndBossDrop,
        ApexOrBossDrop,
        ActBossDrop,
        BreachDepthVictory,
        RunGradeAchieved
    }
}
