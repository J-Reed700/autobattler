using System.Collections.Frozen;
using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>The lines bosses taunt the player's crew with as they enter a battle.</summary>
internal static class BossTaunts
{
    private static readonly FrozenDictionary<string, ImmutableArray<string>> ByBoss = new Dictionary<string, ImmutableArray<string>>
    {
        ["obsidian_warden"] =
        [
            "Perimeter sealed. Trespassers get ground to dust.",
            "You crossed the gate. You do not cross back.",
            "Armor locked. Come break yourselves on the hull."
        ],
        ["boss_scrapyard_sovereign"] =
        [
            "Welcome to the crusher pit. Wipe your boots on the turrets.",
            "That hull armor you're wearing? Looks like scrap metal to me.",
            "Drop chutes hot. Let's see how you dance around live rotary fire."
        ],
        ["forge_colossus"] =
        [
            "FURNACE OPEN. STEP INTO THE CRUCIBLE.",
            "Small hammers. Loud mouths. Feed the slag pit.",
            "My pistons were built to flatten better crews than yours."
        ],
        ["boss_eclipse_archon"] =
        [
            "Half sun, half razor. Pick whichever side kills you slower.",
            "Your timing's off by half a phase. Step in and burn.",
            "Light blinds. Dusk finishes. Hold still."
        ],
        ["singularity_core"] =
        [
            "Gravity bends inward. So will your line.",
            "Every fleet ends at the event horizon.",
            "Come closer. There is no escape velocity here."
        ],
        ["boss_apex_leviathan"] =
        [
            "Four hundred tons of bad intentions coming down lane two.",
            "Hope you bolted your boots to the floor.",
            "Nothing on this grid survives a full-burn hull ram."
        ],
        ["boss_chitin_brood_queen"] =
        [
            "The hive is waking. Every hatchling smells fresh meat.",
            "Breathe deep. The spore cloud settles in your lungs first.",
            "Kill one scuttler, two more spill out. Feed the brood."
        ],
        ["boss_kinetic_dreadnought"] =
        [
            "All batteries loaded. Brace for a full broadside.",
            "Hold your formation if you want. My shells will scatter it.",
            "Siege locks engaged. Nowhere on this deck is out of range."
        ],
        ["boss_void_harvester"] =
        [
            "Step back all you like. The sweep brings you to me.",
            "Every blade-mark bleeds the rift. Nothing leaves whole.",
            "Friend or foe, every soul that falls feeds the harvest."
        ],
        ["boss_sol_maw"] =
        [
            "A star died to kindle my throat. Step closer and turn to ash.",
            "My scales remember the first furnace. Your armor will melt in seconds.",
            "You descended into the Breach to warm my clutch. Kneel and burn."
        ],
        ["boss_malakor"] =
        [
            "Your dead already answer to my bell. Stand still while I claim the rest.",
            "Flesh is an insult to bone. Let the Ossuary correct you.",
            "Every fallen champion becomes another servant at my altar."
        ],
        ["boss_charybdis"] =
        [
            "The tide pulls inward. Nothing that sinks into the abyss climbs back.",
            "Feel the pressure? Your formation is already cracking beneath the trench.",
            "Swim against the undertow if you like. Every lane feeds the maw."
        ],
        ["boss_ocularis_unseen"] =
        [
            "A thousand dead stars open inside my iris. Look back and unravel.",
            "Your minds are already leaking into the rift. Step forward and forget your names.",
            "No shield blocks a gaze that sees through geometry itself."
        ],
        ["boss_yogg_vael"] =
        [
            "The chasm crawls upward to meet you. Feed the rings of teeth.",
            "Every hex you stand on is already part of my gullet.",
            "Brace your frontline. I will swallow the steel and the souls alike."
        ],
        ["boss_khathun_architect"] =
        [
            "Your angles are crude, Commander. Let me fold this grid inside out.",
            "Every law of this arena was drafted by my hand — and I am erasing it.",
            "Stand where you think you are safe. Distance means nothing in the Void."
        ]
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    /// <summary>The ids of the bosses with taunts of their own.</summary>
    public static ImmutableArray<string> BossIds => ByBoss.Keys;

    /// <summary>The taunts of the boss <paramref name="bossId"/>.</summary>
    /// <exception cref="KeyNotFoundException">The boss has no taunts.</exception>
    public static ImmutableArray<string> For(UnitDefId bossId) =>
        ByBoss.TryGetValue(bossId.Value, out ImmutableArray<string> taunts)
            ? taunts
            : throw new KeyNotFoundException($"'{bossId.Value}' has no taunts as it enters a battle.");
}
