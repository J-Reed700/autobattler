using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// Fitness tests for "a bad save is reported, never thrown" (ARCHITECTURE.md §2). Every kind of structural and value
/// damage <see cref="JsonTreeVariants"/> knows, on every generic path of the generated saves, must load to a result
/// without throwing; a damaged file that loads must save without throwing to a file that loads too, because a save the
/// game accepts must never turn into one it rejects (and, for the meta profile, is replaced by a fresh one, losing all
/// progress) on the next save. Past the repositories, the run's restore decides, so the title screen's Inspect and its
/// Continue button's Resume must agree; a value no build writes must be reported as damage; and whatever loads must
/// show.
/// </summary>
public sealed class DamagedSaveTests : IDisposable
{
    private const string VariantFileName = "variant.json";
    private const string ResavedFileName = "resaved.json";
    private const string ReloadedFileName = "reloaded.json";

    private const string NegativeDamage = "negative:";

    /// <summary>Every member of a run save holding a card's upgrade level.</summary>
    private static readonly ImmutableArray<string> UpgradeLevelMembers =
    [
        "/run/deck/[]/upgradeLevel",
        "/run/pendingReward/cardUpgradeLevels/[]",
        "/run/activeShop/cards/[]/upgradeLevel",
        "/run/activeArmory/requisitionUpgradeLevel"
    ];

    private readonly TempSaveDirectory _directory = new();
    private readonly string _variantPath;

    public DamagedSaveTests()
    {
        _variantPath = _directory.PathFor(VariantFileName);
    }

    public void Dispose() => _directory.Dispose();

    /// <summary>
    /// One variant per file kind and damage shape: the same damage on every element of a list, or in every
    /// save, exercises the same reader code, and keeping them all would take ten times as long.
    /// </summary>
    public static TheoryData<string, string> Variants()
    {
        var data = new TheoryData<string, string>();
        var seen = new HashSet<(SaveFileKind Kind, string Shape)>();
        foreach (GeneratedSave save in GeneratedSaveSet.All)
        {
            foreach (JsonTreeVariant variant in JsonTreeVariants.All(save.Root()))
            {
                if (seen.Add((save.Kind, variant.Shape)))
                {
                    data.Add(save.Name, variant.Name);
                }
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Variants))]
    public void DamagedSaveIsReportedAndWhatLoadsResavesLoadably(string saveName, string variant)
    {
        GeneratedSave save = GeneratedSaveSet.Named(saveName);
        string resaved = _directory.PathFor(ResavedFileName);
        File.WriteAllText(_variantPath, JsonTreeVariants.Apply(save.Root(), variant).ToJsonString());

        // Resave loads and saves only what loaded; a throw from either fails the row.
        SaveLoadStatus status = SaveRoundTrip.Resave(save.Kind, _variantPath, resaved, GeneratedSaveSet.Catalog);

        if (status == SaveLoadStatus.Loaded)
        {
            Assert.Equal(SaveLoadStatus.Loaded, SaveRoundTrip.Resave(save.Kind, resaved, _directory.PathFor(ReloadedFileName), GeneratedSaveSet.Catalog));
        }
    }

    /// <summary>
    /// The title screen enables Continue from Inspect and the click goes through Resume, so on every damaged run save,
    /// one variant per save and damage shape, they report the same; a run that resumes builds its snapshot.
    /// </summary>
    [Fact]
    public void InspectAndResumeAgreeOnEveryDamagedRunSave()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        IReadOnlyList<string> failures = CheckEachVariant(SaveFileKind.Run, static _ => true, () =>
        {
            SaveLoadResult<ResumableRun> inspection = RunSaveRestore.Inspect(catalog, _variantPath);
            SaveLoadResult<RunSession> resume = RunSaveRestore.Resume(catalog, _variantPath);
            if (inspection.Status != resume.Status || inspection.Diagnostic != resume.Diagnostic)
            {
                return $"Inspect is {inspection.Status} ({inspection.Diagnostic}) but Resume is {resume.Status} ({resume.Diagnostic})";
            }

            return resume.IsLoaded ? Failed(() => resume.Value.GetSnapshot()) : null;
        });

        AssertNone(failures);
    }

    /// <summary>The title screen shows the profile it loads, so every damaged meta save that loads builds its snapshot.</summary>
    [Fact]
    public void EveryDamagedMetaSaveThatLoadsBuildsItsSnapshot()
    {
        IReadOnlyList<string> failures = CheckEachVariant(
            SaveFileKind.Meta,
            static _ => true,
            () => Failed(() => MetaProgression.Load(new JsonMetaRepository(_variantPath), GeneratedSaveSet.Catalog).Progression.GetSnapshot()));

        AssertNone(failures);
    }

    /// <summary>
    /// A value no build writes where it lands is damage, so the load, which for a run is its restore, reports Corrupt;
    /// only <see cref="LegalValueDamage"/> lists the exceptions, and an entry nothing matches any more is stale. The card
    /// rules throw on an upgrade level they don't have, so damage to every member holding one must have been refused.
    /// </summary>
    [Fact]
    public void ValueDamageIsCorruptUnlessTheValueIsLegalWhereItLands()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        var matched = new HashSet<string>(StringComparer.Ordinal);
        var corrupt = new HashSet<string>(StringComparer.Ordinal);

        IReadOnlyList<string> failures = [.. Enum.GetValues<SaveFileKind>().SelectMany(kind => CheckEachVariant(
            kind,
            static variant => variant.ReplacesValue,
            variant =>
            {
                (SaveLoadStatus status, string? diagnostic) = Load(kind, catalog);
                if (status == SaveLoadStatus.Corrupt)
                {
                    corrupt.Add(variant.Shape);
                    return null;
                }

                if (LegalValueDamage.ByShape.TryGetValue(variant.Shape, out (SaveLoadStatus Status, string Reason) legal) && legal.Status == status)
                {
                    matched.Add(variant.Shape);
                    return null;
                }

                return $"{status} ({diagnostic})";
            }))];

        AssertNone(failures);
        Assert.Empty(LegalValueDamage.ByShape.Keys.Except(matched));
        Assert.All(UpgradeLevelMembers, member => Assert.Contains(NegativeDamage + member, corrupt));
    }

    /// <summary>Lists every failure in the message; Assert.Empty shows only the first few.</summary>
    private static void AssertNone(IReadOnlyList<string> failures) =>
        Assert.True(failures.Count == 0, $"{failures.Count} failures:{Environment.NewLine}{string.Join(Environment.NewLine, failures)}");

    private static string? Failed(Action build) => Record.Exception(build) is { } thrown ? $"throws {thrown}" : null;

    private List<string> CheckEachVariant(SaveFileKind kind, Func<JsonTreeVariant, bool> include, Func<string?> check) =>
        CheckEachVariant(kind, include, _ => check());

    /// <summary>
    /// Writes each included variant of each <paramref name="kind"/> save, one per save and damage shape, to the variant
    /// file and runs <paramref name="check"/> on it, which returns what went wrong or null.
    /// </summary>
    /// <returns>Every failure, named by save and variant, so one run lists them all.</returns>
    private List<string> CheckEachVariant(
        SaveFileKind kind, Func<JsonTreeVariant, bool> include, Func<JsonTreeVariant, string?> check)
    {
        var failures = new List<string>();
        foreach (GeneratedSave save in GeneratedSaveSet.OfKind(kind))
        {
            foreach (JsonTreeVariant variant in save.VariantsOnePerShape().Where(include))
            {
                File.WriteAllText(_variantPath, JsonTreeVariants.Apply(save.Root(), variant.Name).ToJsonString());
                string? failure = null;
                Exception? thrown = Record.Exception(() => failure = check(variant));
                if ((thrown is null ? failure : $"throws {thrown}") is { } reported)
                {
                    failures.Add($"{save.Name} {variant.Name}: {reported}");
                }
            }
        }

        return failures;
    }

    private (SaveLoadStatus Status, string? Diagnostic) Load(SaveFileKind kind, JsonContentCatalog catalog)
    {
        if (kind == SaveFileKind.Run)
        {
            SaveLoadResult<ResumableRun> inspection = RunSaveRestore.Inspect(catalog, _variantPath);
            return (inspection.Status, inspection.Diagnostic);
        }

        MetaProgressionLoad meta = MetaProgression.Load(new JsonMetaRepository(_variantPath), catalog);
        return (meta.SaveStatus, meta.Diagnostic);
    }
}
