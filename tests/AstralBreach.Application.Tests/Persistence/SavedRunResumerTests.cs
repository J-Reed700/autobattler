using System.Collections.Immutable;
using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.Persistence;

public sealed class SavedRunResumerTests : IDisposable
{
    private const ulong Seed = 4242UL;
    private const string MissingId = "content_removed_in_patch";

    /// <summary>
    /// One case per kind of content reference a run save can hold. Each points the first such reference in a save at
    /// removed content, keeping the rest of the state one the run can reach, and says whether the save held one.
    /// </summary>
    private static readonly ImmutableArray<SaveEditCase> MissingReferenceEdits =
    [
        new("relic", static root => Append(Run(root)["relics"], MissingId)),
        new("stash item", static root => Append(Run(root)["itemStash"], MissingId)),
        new("commander item", static root => SetMember(Run(root), "commanderEquippedItemIds", new JsonArray(MissingId))),
        new("deck enchantment", static root => SetFirst(Run(root)["deck"], cards => cards[0]!["enchantmentId"] = MissingId)),
        new("deck card item", static root => SetFirst(Run(root)["deck"], cards => cards[0]!["equippedItemIds"] = new JsonArray(MissingId))),
        new("active event", SetShrineEvent),
        new("reward card choice", static root => SetFirst(Run(root)["pendingReward"]?["cardChoices"], choices => choices[0] = MissingId)),
        new("shop item", static root => SetFirst(Run(root)["activeShop"]?["items"], offers => offers[0]!["itemDefId"] = MissingId)),
        new("act transition relic choice", SetUnclaimedTransitionRelic),
        new("vault relic", static root => SetMember(Run(root)["activeVault"], "offeredRelicId", MissingId)),
        new("armory card", static root => SetFirst(Run(root)["activeArmory"]?["requisitionCards"], cards => cards[0] = MissingId))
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
        new("armory card", static (run, level) => SetMember(run["activeArmory"], "requisitionUpgradeLevel", level))
    ];

    private readonly TempSaveDirectory _directory = new();
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;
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
            TestHelpers.NewPlayer(_catalog),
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
        var removed = new CommanderDefId("commander_removed_from_content");
        StartRun();
        TestHelpers.SaveEditedRun(_repository, m => m with { Identity = m.Identity with { CommanderId = removed, RunId = RunIds.For(m.Identity.Seed, removed, TestHelpers.RunStamp) } });

        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Incompatible);

        Assert.Contains("commander_removed_from_content", diagnostic, StringComparison.Ordinal);
    }

    [Fact]
    public void MapFromAnotherActIsCorrupt()
    {
        StartRun();
        TestHelpers.SaveEditedRun(_repository, m => m with { Position = m.Position with { ActNumber = m.Position.ActNumber + 1 } });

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
    public void MapWithDanglingEdgeIsCorrupt()
    {
        StartRun();
        JsonNode root = JsonNode.Parse(File.ReadAllText(_savePath))!;
        root["map"]!["nodes"]![0]!["nextNodeIds"] = new JsonArray(JsonValue.Create(int.MaxValue));
        File.WriteAllText(_savePath, root.ToJsonString());

        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Corrupt);

        Assert.Contains($"references missing child {new MapNodeId(int.MaxValue)}.", diagnostic, StringComparison.Ordinal);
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
        JsonObject root = FirstRunSaveInPhase("actTransition");
        root["run"]!["pendingActTransition"] = null;
        File.WriteAllText(_savePath, root.ToJsonString());

        Assert.Equal(SaveLoadStatus.Loaded, _repository.Load().Status);
        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Corrupt);
        Assert.Contains("pending transition", diagnostic, StringComparison.Ordinal);
    }

    /// <summary>
    /// Starting a battle needs the run's current node. Inspect once passed this save and the Continue click then threw.
    /// </summary>
    [Fact]
    public void AnInBattleSaveOnNoMapNodeIsCorrupt()
    {
        JsonObject root = FirstRunSaveInPhase("inBattle");
        root["run"]!["currentNodeId"] = null;
        File.WriteAllText(_savePath, root.ToJsonString());

        Assert.Equal(SaveLoadStatus.Loaded, _repository.Load().Status);
        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Corrupt);
        Assert.Contains("current node", diagnostic, StringComparison.Ordinal);
    }

    /// <summary>
    /// Starting a battle needs the current node's encounter. Inspect once passed this save and the Continue click then
    /// threw.
    /// </summary>
    [Fact]
    public void AnInBattleSaveOnANodeWithNoEncounterIsCorrupt()
    {
        JsonObject root = FirstRunSaveInPhase("inBattle");
        CurrentNode(root)["encounterId"] = null;
        File.WriteAllText(_savePath, root.ToJsonString());

        Assert.Equal(SaveLoadStatus.Loaded, _repository.Load().Status);
        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Corrupt);
        Assert.Contains("has no encounter", diagnostic, StringComparison.Ordinal);
    }

    public static TheoryData<string, int> UpgradeLevelOutOfRangeCases()
    {
        var cases = new TheoryData<string, int>();
        foreach (UpgradeLevelCase holder in UpgradeLevelHolders)
        {
            cases.Add(holder.Name, -1);
            cases.Add(holder.Name, CardUpgradeLevel.Upgraded + 1);
        }

        return cases;
    }

    [Theory]
    [MemberData(nameof(UpgradeLevelOutOfRangeCases))]
    public void ACardAtAnUpgradeLevelTheCardRulesDoNotHaveIsCorrupt(string holderName, int level)
    {
        UpgradeLevelCase holder = UpgradeLevelHolders.Single(c => c.Name == holderName);
        WriteFirstRunSaveEdited(root => holder.TrySet(Run(root), level));

        Assert.Equal(SaveLoadStatus.Loaded, _repository.Load().Status);
        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Corrupt);
        Assert.Contains($"at upgrade level {level};", diagnostic, StringComparison.Ordinal);
    }

    public static TheoryData<string> MissingReferenceCases() => new(MissingReferenceEdits.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(MissingReferenceCases))]
    public void MissingReferenceAnywhereInTheSaveIsIncompatible(string caseName)
    {
        WriteFirstRunSaveEdited(MissingReferenceEdits.Single(c => c.Name == caseName).TryEdit);

        string? diagnostic = AssertInspectAndResumeAgree(SaveLoadStatus.Incompatible);

        Assert.Contains(MissingId, diagnostic, StringComparison.Ordinal);
    }

    [Fact]
    public void RemovedCardInRecentOffersDoesNotBlockResume()
    {
        StartRun();
        TestHelpers.SaveEditedRun(_repository, m => m with { Offers = m.Offers with { RecentlyOffered = [new CardDefId(MissingId)] } });

        AssertInspectAndResumeAgree(SaveLoadStatus.Loaded);
    }

    private static JsonObject Run(JsonObject root) => root["run"]!.AsObject();

    private static JsonObject FirstRunSaveInPhase(string phase) =>
        GeneratedSaveSet.OfKind(SaveFileKind.Run)
            .Select(static save => save.Root())
            .First(root => Run(root)["phase"]!.GetValue<string>() == phase);

    private static JsonObject CurrentNode(JsonObject root)
    {
        int currentNodeId = Run(root)["currentNodeId"]!.GetValue<int>();
        return root["map"]!["nodes"]!.AsArray().Single(node => node!["id"]!.GetValue<int>() == currentNodeId)!.AsObject();
    }

    /// <summary>A shrine's active event is the event on its node, so both point at the removed event.</summary>
    private static bool SetShrineEvent(JsonObject root)
    {
        if (Run(root)["phase"]!.GetValue<string>() != "anomalyShrine")
        {
            return false;
        }

        Run(root)["activeEventId"] = MissingId;
        CurrentNode(root)["eventId"] = MissingId;
        return true;
    }

    /// <summary>A transition's claimed relic is one of its choices, so the edit takes a choice that wasn't claimed.</summary>
    private static bool SetUnclaimedTransitionRelic(JsonObject root)
    {
        if (Run(root)["pendingActTransition"] is not JsonObject transition)
        {
            return false;
        }

        string? claimed = transition["claimedRelicId"]?.GetValue<string>();
        JsonArray choices = transition["relicChoices"]!.AsArray();
        int unclaimed = choices.Select(choice => choice!.GetValue<string>()).ToList().FindIndex(choice => choice != claimed);
        if (unclaimed < 0)
        {
            return false;
        }

        choices[unclaimed] = MissingId;
        return true;
    }

    private static bool Append(JsonNode? array, string value)
    {
        array!.AsArray().Add(value);
        return true;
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

    private static bool SetMember(JsonNode? owner, string member, JsonNode value)
    {
        if (owner is not JsonObject state)
        {
            return false;
        }

        state[member] = value;
        return true;
    }

    private RunSession StartRun() => TestHelpers.StartRun(
        new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: Seed, BreachDepth: 0),
        _catalog,
        new BattleFactory(_catalog),
        _repository);

    /// <summary>
    /// Writes the first generated run save <paramref name="tryEdit"/> applies to, edited, after checking the save
    /// resumes unedited, so the edit alone decides the outcome.
    /// </summary>
    private void WriteFirstRunSaveEdited(Func<JsonObject, bool> tryEdit)
    {
        (GeneratedSave save, JsonObject edited) = GeneratedSaveSet.OfKind(SaveFileKind.Run)
            .Select(static save => (save, edited: save.Root()))
            .First(pair => tryEdit(pair.edited));
        File.WriteAllText(_savePath, save.Json);
        AssertInspectAndResumeAgree(SaveLoadStatus.Loaded);

        File.WriteAllText(_savePath, edited.ToJsonString());
    }

    /// <summary>
    /// The title screen enables Continue from Inspect and the click goes through Resume, so they must never disagree.
    /// </summary>
    /// <returns>The shared diagnostic.</returns>
    private string? AssertInspectAndResumeAgree(SaveLoadStatus expected)
    {
        SaveLoadResult<ResumableRun> inspection = RunSaveRestore.Inspect(_catalog, _savePath);
        SaveLoadResult<RunSession> resume = RunSaveRestore.Resume(_catalog, _savePath);

        Assert.Equal(expected, inspection.Status);
        Assert.Equal(expected, resume.Status);
        Assert.Equal(inspection.Diagnostic, resume.Diagnostic);
        Assert.Equal(expected == SaveLoadStatus.Loaded, resume.Value is not null);
        return resume.Diagnostic;
    }

    private sealed record SaveEditCase(string Name, Func<JsonObject, bool> TryEdit);

    private sealed record UpgradeLevelCase(string Name, Func<JsonObject, int, bool> TrySet);

    private sealed class ThrowingMapGenerator : IActMapGenerator
    {
        public ActMap Generate(
            int actNumber,
            ulong seed,
            IReadOnlyList<EncounterDefinition> encounters,
            IReadOnlyList<AnomalyEventDefinition> events,
            IReadOnlyDictionary<UnitDefId, UnitDefinition> units) =>
            throw new InvalidOperationException("Resuming a saved run must not regenerate its map.");
    }
}
