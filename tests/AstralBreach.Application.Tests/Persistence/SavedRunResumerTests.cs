using System.Collections.Immutable;
using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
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

    /// <summary>
    /// One case per place a run save holds a card's upgrade level. Each sets the first such level in a save's run and
    /// says whether the save held one.
    /// </summary>
    private static readonly ImmutableArray<UpgradeLevelCase> UpgradeLevelHolders =
    [
        new("deck card", static (run, level) => SetFirst(run["deck"], cards => cards[0]!["upgradeLevel"] = level)),
        new("reward card", static (run, level) => SetFirst(run["pendingReward"]?["cardUpgradeLevels"], levels => levels[0] = level)),
        new("shop card", static (run, level) => SetFirst(run["activeShop"]?["cards"], offers => offers[0]!["upgradeLevel"] = level)),
        new("armory card", static (run, level) =>
        {
            if (run["activeArmory"] is not JsonObject armory)
            {
                return false;
            }

            armory["requisitionUpgradeLevel"] = level;
            return true;
        })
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
        MapNodeId firstNode = original.GetSnapshot().Map.Route.ReachableNodeIds[0];
        Assert.Equal(RunOperationError.None, original.SelectMapNode(firstNode).Error);

        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(
            _catalog,
            new BattleFactory(_catalog),
            _repository,
            new ThrowingMapGenerator());

        Assert.True(resumed.IsLoaded, resumed.Diagnostic);
        MapAssertions.Equal(original.GetSnapshot().Map, resumed.Value.GetSnapshot().Map);
        Assert.Equal(firstNode, resumed.Value.GetSnapshot().Map.Route.CurrentNodeId);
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
        StartRun();
        TestHelpers.SaveEditedRun(_repository, m => m with { CommanderId = new CommanderDefId("commander_removed_from_content") });

        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Incompatible);

        Assert.Contains("commander_removed_from_content", diagnostic, StringComparison.Ordinal);
    }

    [Fact]
    public void MapFromAnotherActIsCorrupt()
    {
        StartRun();
        TestHelpers.SaveEditedRun(_repository, m => m with { ActNumber = m.ActNumber + 1 });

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

    [Fact]
    public void AnActTransitionSaveWithoutItsPendingTransitionIsCorrupt()
    {
        JsonObject root = GeneratedSaveSet.OfKind(SaveFileKind.Run)
            .Select(static save => save.Root())
            .First(static run => run["run"]!["phase"]!.GetValue<string>() == "actTransition");
        File.WriteAllText(_savePath, root.ToJsonString());
        AssertInspectAndResumeAgree(SaveLoadStatus.Loaded);

        root["run"]!["pendingActTransition"] = null;
        File.WriteAllText(_savePath, root.ToJsonString());

        Assert.Equal(SaveLoadStatus.Loaded, _repository.Load().Status);
        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Corrupt);
        Assert.Contains("pending transition", diagnostic, StringComparison.Ordinal);
    }

    public static TheoryData<string, int> UpgradeLevelOutOfRangeCases()
    {
        var cases = new TheoryData<string, int>();
        foreach (UpgradeLevelCase holder in UpgradeLevelHolders)
        {
            cases.Add(holder.Name, -1);
            cases.Add(holder.Name, CardInstance.UpgradedLevel + 1);
        }

        return cases;
    }

    [Theory]
    [MemberData(nameof(UpgradeLevelOutOfRangeCases))]
    public void ACardAtAnUpgradeLevelTheCardRulesDoNotHaveIsCorrupt(string holderName, int level)
    {
        UpgradeLevelCase holder = UpgradeLevelHolders.Single(c => c.Name == holderName);
        (GeneratedSave save, JsonObject edited) = GeneratedSaveSet.OfKind(SaveFileKind.Run)
            .Select(static save => (save, edited: save.Root()))
            .First(pair => holder.TrySet(pair.edited["run"]!.AsObject(), level));
        File.WriteAllText(_savePath, save.Json);
        AssertInspectAndResumeAgree(SaveLoadStatus.Loaded);

        File.WriteAllText(_savePath, edited.ToJsonString());

        Assert.Equal(SaveLoadStatus.Loaded, _repository.Load().Status);
        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Corrupt);
        Assert.Contains($"at upgrade level {level};", diagnostic, StringComparison.Ordinal);
    }

    public static TheoryData<string> MissingReferenceCases() => new(MissingReferenceMutations.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(MissingReferenceCases))]
    public void MissingReferenceAnywhereInTheMementoIsIncompatible(string caseName)
    {
        StartRun();
        TestHelpers.SaveEditedRun(_repository, MissingReferenceMutations.Single(c => c.Name == caseName).Mutate);

        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Incompatible);

        Assert.Contains(MissingId, diagnostic, StringComparison.Ordinal);
    }

    [Fact]
    public void RemovedCardInRecentOffersDoesNotBlockResume()
    {
        StartRun();
        TestHelpers.SaveEditedRun(_repository, m => m with { RecentlyOfferedCardIds = [new CardDefId(MissingId)] });

        AssertInspectAndResumeAgree(SaveLoadStatus.Loaded);
    }

    private RunSession StartRun() => RunSession.StartNewRun(
        new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: Seed, BreachDepth: 0),
        _catalog,
        new BattleFactory(_catalog),
        _repository);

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

    private static bool SetFirst(JsonNode? array, Action<JsonArray> set)
    {
        if (array is not JsonArray { Count: > 0 } elements)
        {
            return false;
        }

        set(elements);
        return true;
    }

    private sealed record MissingReferenceCase(string Name, Func<RunMemento, RunMemento> Mutate);

    private sealed record UpgradeLevelCase(string Name, Func<JsonObject, int, bool> TrySet);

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
