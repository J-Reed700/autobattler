using System.Collections.Frozen;
using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>The lines bosses shout as they cross an HP threshold into a new combat phase.</summary>
internal static class BossPhaseTaunts
{
    private static readonly FrozenDictionary<(string BossId, int PhaseNumber), ImmutableArray<string>> ByPhase =
        new Dictionary<(string BossId, int PhaseNumber), ImmutableArray<string>>
        {
            [("obsidian_warden", 2)] =
            [
                "Breach Lockdown engaged. Flanking teams, converge now!",
                "You cracked the outer plate. Let's see your backline survive the grid."
            ],
            [("boss_scrapyard_sovereign", 2)] =
            [
                "Limiters blown! Crush the stragglers and drop the reserve chute!",
                "Scrap the formation — overdrive drills straight through the weak!"
            ],
            [("boss_chitin_brood_queen", 2)] =
            [
                "The hive shrieks — swarm the one bleeding the queen!",
                "Brood frenzy! Tear that champion down before the spores settle!"
            ],
            [("forge_colossus", 2)] =
            [
                "CRUCIBLE MELTDOWN! BURN THEM ALL IN THE SLAG!",
                "Armor sloughed, furnace uncapped. Nowhere left to cool down!"
            ],
            [("boss_eclipse_archon", 2)] =
            [
                "Eclipse inverted. Shadows behind your Commander now!",
                "Umbral hunt begins — blink through the line and finish it!"
            ],
            [("boss_kinetic_dreadnought", 2)] =
            [
                "Close-quarters broadside! Scatter their line and break the wounded!",
                "Siege anchors blown. Taking the gunline straight to your teeth!"
            ],
            [("singularity_core", 2)] =
            [
                "Gravity lensing online. Pull the casters out of cover!",
                "Polarity inverted — every conduit drags toward the core."
            ],
            [("singularity_core", 3)] =
            [
                "EVENT HORIZON CRITICAL. TIME SLOWS TO ZERO!",
                "Nothing escapes the well — stasis field at maximum!"
            ],
            [("boss_apex_leviathan", 2)] =
            [
                "Thrusters redlined! Trample whoever is barely standing!",
                "Reserve pack loose — full-burn charge straight through!"
            ],
            [("boss_apex_leviathan", 3)] =
            [
                "APEX RAMPAGE! RAM RIGHT THROUGH TO THEIR COMMANDER!",
                "HULL BREACHING — EVERYTHING IN MY PATH GETS CRUSHED!"
            ],
            [("boss_void_harvester", 2)] =
            [
                "Enough waiting. Cut through the line and harvest the weak!",
                "Blades out of the mist — bleed them together!"
            ],
            [("boss_void_harvester", 3)] =
            [
                "SOUL ECLIPSE! NO MORE ESCAPE — DIE BY THE SCYTHE!",
                "Every drop spills into the rift. Your Commander falls last!"
            ],
            [("boss_sol_maw", 2)] =
            [
                "WINGS WIDE! Scatter their ranks and wake the brood clutch!",
                "Back off my scales! Hatchlings, feast on the scorched!"
            ],
            [("boss_sol_maw", 3)] =
            [
                "SOLAR CATACLYSM! THE ENTIRE BREACH BURNS WITH ME!",
                "No shelter, no shade — turn their Commander to cinder!"
            ],
            [("boss_malakor", 2)] =
            [
                "Phylactery ward raised! Acolytes, seal the altar and break the weak!",
                "Strike my ward all you want — the ritual is already complete."
            ],
            [("boss_malakor", 3)] =
            [
                "MASS NECROMANCY! RISE FROM THE ASH AND DROWN THEIR CASTERS!",
                "Every corpse on this field belongs to the Arch-Lich now!"
            ],
            [("boss_charybdis", 2)] =
            [
                "Undertow rising! Drag their casters down and let the tendrils feast!",
                "The trench splits open — nowhere on this grid stays dry!"
            ],
            [("boss_charybdis", 3)] =
            [
                "ABYSSAL SUBMERGE! I RISE RIGHT BENEATH YOUR FORMATION!",
                "The deep swallows your line whole — sink into the void!"
            ],
            [("boss_ocularis_unseen", 2)] =
            [
                "The outer lid parts! Watchers, burn through their minds!",
                "Your sanity fractures — let the Eldritch Gaze widen!"
            ],
            [("boss_ocularis_unseen", 3)] =
            [
                "ALL-SEEING APOCALYPSE! STARE INTO THE BLIND STAR AND UNRAVEL!",
                "No shadow hides you now — every soul on this plane shatters!"
            ],
            [("boss_yogg_vael", 2)] =
            [
                "The chasm widens! Hounds of the Void, tear into their flank!",
                "Bleed for the Leviathan — my tendrils coil around every lane!"
            ],
            [("boss_yogg_vael", 3)] =
            [
                "DEVOURING RIFT! I DRAG MY MAW STRAIGHT THROUGH YOUR LINE!",
                "THE CHASM CLOSES! NOTHING ESCAPES THE CRAWLING GULLET!"
            ],
            [("boss_khathun_architect", 2)] =
            [
                "Axiom rewritten! Monoliths, lock the planes and seal their casters!",
                "Geometry bends to my decree — your formation no longer aligns!"
            ],
            [("boss_khathun_architect", 3)] =
            [
                "UNMAKING CONVERGENCE! EVERY HEX COLLAPSES INTO ZERO!",
                "Reality unravels at my signal — watch your legion dissolve!"
            ]
        }.ToFrozenDictionary(new PhaseKeyComparer());

    /// <summary>The phase taunt lines of <paramref name="bossId"/> at <paramref name="phaseNumber"/>.</summary>
    /// <exception cref="KeyNotFoundException">No phase taunt is registered for this boss and phase.</exception>
    public static ImmutableArray<string> For(UnitDefId bossId, int phaseNumber) =>
        ByPhase.TryGetValue((bossId.Value, phaseNumber), out ImmutableArray<string> lines)
            ? lines
            : throw new KeyNotFoundException($"'{bossId.Value}' phase {phaseNumber} has no phase taunt lines.");

    private sealed class PhaseKeyComparer : IEqualityComparer<(string BossId, int PhaseNumber)>
    {
        public bool Equals((string BossId, int PhaseNumber) x, (string BossId, int PhaseNumber) y) =>
            x.PhaseNumber == y.PhaseNumber && string.Equals(x.BossId, y.BossId, StringComparison.OrdinalIgnoreCase);

        public int GetHashCode((string BossId, int PhaseNumber) obj) =>
            HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(obj.BossId), obj.PhaseNumber);
    }
}
