using System.Text.Json.Nodes;
using AstralBreach.Application.Validation;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

/// <summary>
/// The real content with every fight shrunk to one lone trooper and no doctrine, which the autopilot always wins, so a
/// test that needs a won run (the save sweep, meta progression) reaches one whatever the shipped fights' difficulty is.
/// What those tests check is saves and unlocks, not how hard the game is.
/// </summary>
internal static class PushoverContent
{
    private const string Trooper = "breach_trooper";

    public static JsonContentCatalog Load()
    {
        string copy = TestHelpers.CopyDataDirectory();
        try
        {
            string path = Path.Combine(copy, "encounters.json");
            JsonArray encounters = JsonNode.Parse(File.ReadAllText(path))!.AsArray();
            foreach (JsonObject encounter in encounters.Select(node => node!.AsObject()))
            {
                encounter.Remove("doctrineId");
                encounter["spawns"] = new JsonArray(new JsonObject
                {
                    ["unitDefId"] = Trooper,
                    ["col"] = 4,
                    ["row"] = 2,
                    ["spawnPulse"] = 1,
                });
            }

            File.WriteAllText(path, encounters.ToJsonString());
            return ContentValidator.CreateDefault().ValidCatalog(JsonContentCatalog.LoadFromDirectory(copy));
        }
        finally
        {
            Directory.Delete(copy, recursive: true);
        }
    }
}
