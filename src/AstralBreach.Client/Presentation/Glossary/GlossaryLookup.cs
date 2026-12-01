using System.Collections.Frozen;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>Finds a glossary entry by the id, title or alias a caller knows it by.</summary>
public static class GlossaryLookup
{
    // Names the game's text uses for an entry besides its id and title.
    private static readonly FrozenDictionary<string, string> Aliases = new Dictionary<string, string>
    {
        ["Freeze"] = "freeze",
        ["Frozen"] = "freeze",
        ["Fractured"] = "fracture",
        ["True"] = "true_damage",
        ["BankedEnergy"] = "banked_energy",
        ["X Cost"] = "x_cost",
        ["XCost"] = "x_cost",
        ["Aegis"] = "trait_aegis",
        ["Swarm"] = "trait_swarm",
        ["Chrono"] = "trait_chrono",
        ["Reaper"] = "trait_reaper",
        ["Critical"] = "crit",
        ["Crit Chance"] = "crit",
        ["Crit Damage"] = "crit",
        ["BreachDepth"] = "breach_depth",
        ["VoidMarket"] = "void_market",
        ["Void Markets"] = "void_market",
        ["Elites"] = "elite",
        ["Bosses"] = "boss",
        ["Star"] = "stars",
        ["Forge Trait"] = "trait_forge",
        ["Eclipse Trait"] = "trait_eclipse",
        ["Armaments"] = "armament",
        ["Weapons"] = "weapon",
        ["Auras"] = "aura",
        ["Ascend"] = "ascension",
        ["PlasmaBurn"] = "plasma_burn",
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    private static readonly FrozenDictionary<string, GlossaryEntry> ByName = IndexByName();

    /// <summary>The entry named <paramref name="name"/> by id, title or alias, in any case; null when it names none.</summary>
    public static GlossaryEntry? FindById(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        return ByName.GetValueOrDefault(name.Trim());
    }

    // An id or title beats an alias, so an alias never hides an entry's own name.
    private static FrozenDictionary<string, GlossaryEntry> IndexByName()
    {
        var byName = new Dictionary<string, GlossaryEntry>(StringComparer.OrdinalIgnoreCase);
        foreach (GlossaryEntry entry in GlossaryCatalog.Entries)
        {
            byName[entry.Id] = entry;
            byName[entry.Title] = entry;
        }

        foreach ((string alias, string id) in Aliases)
        {
            if (byName.TryGetValue(id, out GlossaryEntry? target))
            {
                byName.TryAdd(alias, target);
            }
        }

        return byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
    }
}
