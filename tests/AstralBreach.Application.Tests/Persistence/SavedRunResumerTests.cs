using System.Collections.Immutable;
using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence;

public sealed class SavedRunResumerTests : IDisposable
{
    private const ulong Seed = 4242UL;
    private const string MissingId = "content_removed_in_patch";

    /// <summary>One case per kind of content reference a memento can hold, each pointing at removed content.</summary>
    private static readonly ImmutableArray<MissingReferenceCase> MissingReferenceMutations =
    [
        new("relic", static m => m with { Relics = [.. m.Relics, new RelicDefId(MissingId)] }),
        new("stash item", static m => m with { ItemStash = [new ItemDefId(MissingId)] }),
        new("commander item", static m => m with { CommanderEquippedItemIds = [new ItemDefId(MissingId)] }),
        new("deck enchantment", static m => m with { Deck = [m.Deck[0] with { EnchantmentId = new EnchantmentDefId(MissingId) }, .. m.Deck.Skip(1)] }),
        new("deck card item", static m => m with { Deck = [m.Deck[0] with { EquippedItemIds = [new ItemDefId(MissingId)] }, .. m.Deck.Skip(1)] }),
        new("active event", static m => m with { ActiveEventId = new AnomalyEventDefId(MissingId) }),
        new("victory cosmetic", static m => m with { VictoryCosmeticReward = new CosmeticDefId(MissingId) }),
        new("reward card", static m => m with { PendingReward = new BattleRewardState(10, [new CardDefId(MissingId)], null, false, false) }),
        new("shop item", static m => m with { ActiveShop = new ShopState([], [], 60, false, [new ShopItemOffer(0, new ItemDefId(MissingId), 10, false)]) }),
        new("act transition relic", static m => m with { PendingActTransition = new ActTransitionState(1, 2, 0, 0, 0, [new RelicDefId(MissingId)]) }),
        new("vault relic", static m => m with { ActiveVault = new VaultCacheState(null, new RelicDefId(MissingId), 0) }),
        new("armory card", static m => m with { ActiveArmory = new ArmoryRelayState([], [new CardDefId(MissingId)]) })
    ];

    private readonly TempSaveDirectory _directory = new();
    private readonly JsonContentCatalog _catalog = TestHelpers.LoadRealCatalog();
    private readonly string _savePath;
    private readonly JsonRunRepository _repository;

    public SavedRunResumerTests()
    {
        _savePath = _directory.PathFor("run_save.json");
        _repository = new JsonRunRepository(_savePath);
    }

    public void Dispose() => _directory.Dispose();

    [Fact]
    public void ResumeUsesThePersistedMapAndNeverRegenerates()
    {
        RunSession original = StartRun();
        MapNodeId firstNode = original.GetSnapshot().ReachableNodeIds[0];
        Assert.True(original.SelectMapNode(firstNode).Success);

        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(
            _catalog,
            new BattleFactory(_catalog),
            _repository,
            new ThrowingMapGenerator());

        Assert.True(resumed.IsLoaded, resumed.Diagnostic);
        MapAssertions.Equal(original.Run.Map, resumed.Value.Run.Map);
        Assert.Equal(firstNode, resumed.Value.Run.CurrentNodeId);
    }

    [Fact]
    public void FreshSaveIsResumable()
    {
        StartRun();

        AssertInspectAndResumeAgree(SaveLoadStatus.Loaded);
    }

    [Fact]
    public void MissingSaveIsNotFound()
    {
        AssertInspectAndResumeAgree(SaveLoadStatus.NotFound);
    }

    [Fact]
    public void UnknownCommanderIsIncompatible()
    {
        RunSession session = StartRun();
        RunMemento ghost = session.Run.ToMemento() with { CommanderId = new CommanderDefId("commander_removed_from_content") };
        _repository.Save(new SavedRun(ghost, session.Run.Map));

        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Incompatible);

        Assert.Contains("commander_removed_from_content", diagnostic, StringComparison.Ordinal);
    }

    [Fact]
    public void MapFromAnotherActIsCorrupt()
    {
        RunSession session = StartRun();
        RunMemento laterAct = session.Run.ToMemento() with { ActNumber = session.Run.ActNumber + 1 };
        _repository.Save(new SavedRun(laterAct, session.Run.Map));

        AssertInspectAndResumeAgree(SaveLoadStatus.Corrupt);
    }

    [Fact]
    public void HandEditedSaveWithRemovedCardAndEncounterIsIncompatibleAndNamesBoth()
    {
        StartRun();
        JsonNode root = JsonNode.Parse(File.ReadAllText(_savePath))!;
        root["run"]!["deck"]![0]!["cardDefId"] = "card_removed_in_patch";
        JsonNode encounterNode = root["map"]!["nodes"]!.AsArray().First(static n => n!["encounterId"] is not null)!;
        encounterNode["encounterId"] = "enc_removed_in_patch";
        File.WriteAllText(_savePath, root.ToJsonString());

        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Incompatible);

        Assert.Contains("card_removed_in_patch", diagnostic, StringComparison.Ordinal);
        Assert.Contains("enc_removed_in_patch", diagnostic, StringComparison.Ordinal);
    }

    [Fact]
    public void NullDeckEntryIsCorrupt()
    {
        StartRun();
        JsonNode root = JsonNode.Parse(File.ReadAllText(_savePath))!;
        root["run"]!["deck"]![0] = null;
        File.WriteAllText(_savePath, root.ToJsonString());

        AssertInspectAndResumeAgree(SaveLoadStatus.Corrupt);
    }

    public static TheoryData<string> MissingReferenceCases() => new(MissingReferenceMutations.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(MissingReferenceCases))]
    public void MissingReferenceAnywhereInTheMementoIsIncompatible(string caseName)
    {
        RunSession session = StartRun();
        RunMemento drifted = MissingReferenceMutations.Single(c => c.Name == caseName).Mutate(session.Run.ToMemento());
        _repository.Save(new SavedRun(drifted, session.Run.Map));

        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Incompatible);

        Assert.Contains(MissingId, diagnostic, StringComparison.Ordinal);
    }

    [Fact]
    public void RemovedCardInRecentOffersDoesNotBlockResume()
    {
        RunSession session = StartRun();
        RunMemento memento = session.Run.ToMemento() with { RecentlyOfferedCardIds = [new CardDefId(MissingId)] };
        _repository.Save(new SavedRun(memento, session.Run.Map));

        AssertInspectAndResumeAgree(SaveLoadStatus.Loaded);
    }

    private RunSession StartRun() => RunSession.StartNewRun(
        new CommanderDefId("vaelis"),
        BattleModeKind.TacticalClash,
        Seed,
        _catalog,
        new BattleFactory(_catalog),
        repository: _repository);

    /// <summary>
    /// The title screen enables Continue from Inspect and the click goes through Resume, so they must never disagree.
    /// </summary>
    /// <returns>The shared diagnostic.</returns>
    private string? AssertInspectAndResumeAgree(SaveLoadStatus expected)
    {
        SaveLoadResult<ResumableRun> inspection = SavedRunResumer.Inspect(_catalog, _repository);
        SaveLoadResult<RunSession> resume = SavedRunResumer.Resume(_catalog, new BattleFactory(_catalog), _repository);

        Assert.Equal(expected, inspection.Status);
        Assert.Equal(expected, resume.Status);
        Assert.Equal(inspection.Diagnostic, resume.Diagnostic);
        Assert.Equal(expected == SaveLoadStatus.Loaded, resume.Value is not null);
        return resume.Diagnostic;
    }

    private sealed record MissingReferenceCase(string Name, Func<RunMemento, RunMemento> Mutate);

    private sealed class ThrowingMapGenerator : IActMapGenerator
    {
        public ActMap Generate(
            int actNumber,
            ulong seed,
            IReadOnlyList<EncounterDefinition> encounters,
            IReadOnlyList<AnomalyEventDefinition> events) =>
            throw new InvalidOperationException("Resuming a saved run must not regenerate its map.");
    }
}
