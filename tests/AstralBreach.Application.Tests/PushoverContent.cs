using System.Text.Json.Nodes;
using AstralBreach.Application.Validation;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

/// <summary>
/// The real content with every fight shrunk to one lone trooper and no doctrine, which the autopilot always wins, so a
/// test that needs a won run (the save sweep, meta progression) reaches one whatever the shipped fights' difficulty is.
/// A boss fight's lone unit is a trooper of the boss class, as a boss encounter must field one; its ability takes an id of
/// its own, since an ability belongs to one unit. What those tests check is saves and unlocks, not how hard the game is.
/// </summary>
internal static class PushoverContent
{
    private const string Trooper = "breach_trooper";
    private const string BossTrooper = "pushover_boss_trooper";
    private const string BossTrooperAbility = "pushover_boss_trooper_ability";

    public static JsonContentCatalog Load()
    {
        string copy = TestHelpers.CopyDataDirectory();
        try
        {
            AddBossTrooper(Path.Combine(copy, "units.json"));
            string path = Path.Combine(copy, "encounters.json");
            JsonArray encounters = JsonNode.Parse(File.ReadAllText(path))!.AsArray();
            foreach (JsonObject encounter in encounters.Select(node => node!.AsObject()))
            {
                encounter.Remove("doctrineId");
                encounter["spawns"] = new JsonArray(new JsonObject
                {
                    ["unitDefId"] = encounter["tier"]!.GetValue<string>() == "Boss" ? BossTrooper : Trooper,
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

    private static void AddBossTrooper(string path)
    {
        JsonArray units = JsonNode.Parse(File.ReadAllText(path))!.AsArray();
        JsonObject boss = units.Select(node => node!.AsObject()).First(unit => unit["id"]!.GetValue<string>() == Trooper)
            .DeepClone().AsObject();
        boss["id"] = BossTrooper;
        boss["unitClass"] = "Boss";
        boss["activeAbility"]!["id"] = BossTrooperAbility;
        units.Add(boss);
        File.WriteAllText(path, units.ToJsonString());
    }
}
