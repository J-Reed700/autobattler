using System.Collections.Immutable;
using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// The serializer's null checks stop at members, so a run save can hold a null list element. The repository
/// reports it as corrupt rather than handing the run a deck, shop or map with a hole in it.
/// </summary>
public sealed class RunSaveNullEntryTests : IDisposable
{
    private const string SaveFileName = "run_save.json";

    private static readonly ImmutableArray<string> ShopOfferLists = ["cards", "relics", "items"];

    private readonly TempSaveDirectory _directory = new();

    public void Dispose() => _directory.Dispose();

    [Theory]
    [InlineData("run.deck")]
    [InlineData("run.activeShop.cards")]
    [InlineData("run.activeShop.relics")]
    [InlineData("run.activeShop.items")]
    [InlineData("map.nodes")]
    public void NullEntryInARunSaveListIsCorrupt(string listPath)
    {
        JsonNode root = SaveWithAShopOfferingEverything();
        JsonNode list = listPath.Split('.').Aggregate(root, static (node, member) => node[member]!);
        list.AsArray().Insert(0, null);
        string path = _directory.PathFor(SaveFileName);
        File.WriteAllText(path, root.ToJsonString());

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Corrupt, result.Status);
        Assert.Contains("null entry", result.Diagnostic, StringComparison.Ordinal);
    }

    /// <summary>A generated save with an open Void Market offering cards, relics and items.</summary>
    private static JsonObject SaveWithAShopOfferingEverything() =>
        GeneratedSaveSet.OfKind(SaveFileKind.Run)
            .Select(static save => save.Root())
            .First(static root => root["run"]!["activeShop"] is JsonObject shop
                && ShopOfferLists.All(list => shop[list]!.AsArray().Count > 0));
}
