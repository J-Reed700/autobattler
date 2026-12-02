using System.Collections.Frozen;
using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>The lines bosses taunt the player's crew with as they enter a battle.</summary>
internal static class BossTaunts
{
    /// <summary>The taunts of a boss nobody wrote its own for.</summary>
    public static readonly ImmutableArray<string> Fallback =
    [
        "Target acquired. You picked the wrong sector.",
        "Stand your ground. It will not save you.",
        "Hull breach inbound. Prepare to scatter."
    ];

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
        ]
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    /// <summary>The ids of the bosses with taunts of their own.</summary>
    public static ImmutableArray<string> BossIds => ByBoss.Keys;

    /// <summary>The taunts of the boss <paramref name="bossId"/>: its own, or the fallback taunts when it has none.</summary>
    public static ImmutableArray<string> For(UnitDefId bossId) =>
        ByBoss.TryGetValue(bossId.Value, out ImmutableArray<string> taunts) ? taunts : Fallback;
}
