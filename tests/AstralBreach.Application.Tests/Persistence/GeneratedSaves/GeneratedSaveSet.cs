using System.Collections.Immutable;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>
/// The saves this build writes for a spread of reachable states: run saves recorded from autopiloted runs and
/// meta saves of built profiles. Generated once per test run and shared, because recording the runs is the
/// slow part.
/// </summary>
internal static class GeneratedSaveSet
{
    private const string MetaFileName = "meta.json";

    /// <summary>
    /// A run that reaches act 3 before its defeat, an early defeat in the other mode, a run on a raised Breach Depth,
    /// and a run that seeks out apex elites. Seeds and rotation offsets are the golden master's for the same commanders.
    /// </summary>
    public static readonly ImmutableArray<RecordedRun> Runs =
    [
        new(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, 0x5EED1001UL, BreachDepth: 0, RotationOffset: 6, SeeksApexElites: false),
        new(new CommanderDefId("kaelen"), BattleModeKind.RealtimeBlitz, 0x5EED2002UL, BreachDepth: 0, RotationOffset: 1, SeeksApexElites: false),
        new(new CommanderDefId("varek"), BattleModeKind.TacticalClash, 0x5EED1001UL, BreachDepth: 3, RotationOffset: 8, SeeksApexElites: false),
        new(new CommanderDefId("solarius"), BattleModeKind.TacticalClash, 0x5EED1001UL, BreachDepth: 0, RotationOffset: 4, SeeksApexElites: true)
    ];

    private static readonly Lazy<JsonContentCatalog> LoadedCatalog = new(TestHelpers.LoadRealCatalog);

    private static readonly Lazy<IReadOnlyList<GeneratedSave>> Saves = new(Generate);

    /// <summary>The game's content, which the saves are generated with and load against.</summary>
    public static JsonContentCatalog Catalog => LoadedCatalog.Value;

    public static IReadOnlyList<GeneratedSave> All => Saves.Value;

    public static IEnumerable<GeneratedSave> OfKind(SaveFileKind kind) => All.Where(save => save.Kind == kind);

    /// <exception cref="InvalidOperationException">No generated save has that name.</exception>
    public static GeneratedSave Named(string name) => All.Single(save => save.Name == name);

    private static List<GeneratedSave> Generate()
    {
        JsonContentCatalog catalog = Catalog;
        using var scratch = new TempSaveDirectory();
        var recorder = new RunSaveRecorder(scratch);
        foreach (RecordedRun run in Runs)
        {
            recorder.Record(run, catalog);
        }

        var saves = new List<GeneratedSave>(recorder.Saves);
        string metaPath = scratch.PathFor(MetaFileName);
        foreach ((string name, MetaProfile profile) in GeneratedMetaProfiles.Build(catalog))
        {
            new JsonMetaRepository(metaPath).Save(profile);
            saves.Add(new GeneratedSave($"meta_{name}", SaveFileKind.Meta, File.ReadAllText(metaPath)));
        }

        return saves;
    }
}
