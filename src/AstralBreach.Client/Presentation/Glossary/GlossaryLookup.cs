using System.Collections.Frozen;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>Finds a glossary entry by the id, title or alias a caller knows it by.</summary>
public static class GlossaryLookup
{
    /// <summary>The names the game's text uses for an entry besides its id and title, each with the id it stands for.</summary>
    public static readonly FrozenDictionary<string, string> Aliases = new Dictionary<string, string>
    {
        ["Freeze"] = "freeze",
        ["Frozen"] = "freeze",
        ["Fractured"] = "fracture",
        ["True"] = "true_damage",
        ["BankedEnergy"] = "banked_energy",
        ["CommandPhase"] = "command_phase",
        ["X Cost"] = "x_cost",
        ["XCost"] = "x_cost",
        ["Aegis"] = "trait_aegis",
        ["Swarm"] = "trait_swarm",
        ["Chrono"] = "trait_chrono",
        ["Reaper"] = "trait_reaper",
        ["Forge"] = "trait_forge",
        ["Eclipse"] = "trait_eclipse",
        ["Critical"] = "crit",
        ["Crit Chance"] = "crit",
        ["Crit Damage"] = "crit",
        ["BreachDepth"] = "breach_depth",
        ["VoidMarket"] = "void_market",
        ["Void Markets"] = "void_market",
        ["Elites"] = "elite",
        ["Bosses"] = "boss",
        ["Embers"] = "ember",
        ["Tempers"] = "temper",
        ["Exhausts"] = "exhaust",
        ["Doctrines"] = "doctrine",
        ["PolarityShift"] = "polarity_shift",
        ["HexShift"] = "hex_shift",
        ["Armaments"] = "armament",
        ["Weapons"] = "weapon",
        ["Modules"] = "module",
        ["Ascend"] = "ascension",
        ["PlasmaBurn"] = "plasma_burn",
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    private static readonly FrozenDictionary<string, GlossaryEntry> ByName = IndexByName();

    /// <summary>The entry named <paramref name="name"/> by id, title or alias, in any case.</summary>
    /// <exception cref="ArgumentException"><paramref name="name"/> is blank.</exception>
    /// <exception cref="KeyNotFoundException">The glossary has no entry of that name.</exception>
    public static GlossaryEntry Get(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return ByName.TryGetValue(name.Trim(), out GlossaryEntry? entry)
            ? entry
            : throw new KeyNotFoundException($"The glossary has no entry named '{name.Trim()}'.");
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
            if (!byName.TryGetValue(id, out GlossaryEntry? target))
            {
                throw new InvalidOperationException($"The glossary alias '{alias}' names '{id}', which is no entry.");
            }

            // An id or title beats an alias, so an alias never hides an entry's own name.
            byName.TryAdd(alias, target);
        }

        return byName.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
    }
}
