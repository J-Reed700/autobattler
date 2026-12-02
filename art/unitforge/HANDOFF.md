# Handoff: building new unit tokens

This is for any agent building new units for Astral Breach, whether a Claude subagent or another tool the owner runs.
It is self-contained: read it, then the GUIDE sections it names, then build your batch.

## What you are making
A static 2.5D pixel-art standing token for each unit, in three tiers: standard, elite and champion. Every unit is
authored in C# from primitive shapes and reusable parts on a posable rig, then rendered by our own renderer. That
procedural, hand-authored pipeline is the project's art rule: "they cannot be just AI generated". Never use image
generation, downloaded art or traced images.

## Setup
- The integration tree is `art/unitforge/` in the game repo (`/Users/joshreed/Code/autobattler/art/unitforge/`).
  It is committed; `renders/` and `lib/` are not.
- In a fresh clone, run `scripts/freeze.sh` there once. It builds the game's Art and PixelForge into `lib/art-bin`.
- Make your own copy with `scripts/sandbox.sh <batch name>` from there. It creates
  `.claude/worktrees/unitforge-<batch name>/` (ignored by git) and builds it. Work only in that copy.
- `assets/`, `design/` and `reference/` are links to the integration tree's read-only folders.
- Never touch the main checkout (`/Users/joshreed/Code/autobattler/src`, `data`, `art`), another sandbox, or git.
- Tools: the .NET SDK at `/usr/local/share/dotnet/dotnet` (used by `scripts/build.sh`), zsh and python3. Quote globs
  in zsh.

## Read
1. `GUIDE.md` sections:
   - "Layout" and "Commands";
   - "Making a unit" and "The builder";
   - "Holding things";
   - "Placing props in the stance" and "Writing a part";
   - "Faces at token size";
   - "The quality bar" and "What the checks report";
   - "Code standards".
2. `LESSONS.md`: skim the headings, and read the sections that apply to your units.
3. The finished designs closest to your units:
   - armoured knights: `DesignsBulwark.cs`, `DesignsSentinel.cs`, `DesignsGildedParagon.cs`;
   - lean fighters: `DesignsExecutioner.cs`, `DesignsStalker.cs`;
   - casters and robes: `DesignsWizard.cs`, `DesignsAcolyte.cs`, `DesignsWeaver.cs`;
   - workers and gunners: `DesignsCrucibleEngineer.cs`, `DesignsCinderArtificer.cs`;
   - commanders: `DesignsVaelis.cs`.
4. Each unit's entry in `design/roster_bible.json`, its faction in `design/factions.md`, and `design/tiers.md`.

## Adding a unit
1. Add `harness/Designs<Name>.cs`: a `public static partial class Designs` with `private static UnitBuild <Name>(Tier tier)`.
2. Register it in `Designs.All` in `harness/Designs.cs` under its roster id.
3. Add its spec line to `units.txt`, e.g. `u:<roster id>:Sword_Idle:0.3`. Use `Spell_Simple_Idle_Loop` for casters and
   `Pistol_Aim_Neutral` or `Idle_Loop` for gunners and workers.
4. Reuse parts first (`harness/Parts/`). Add a new part only for a genuinely new shape. Give it a specific name for
   the object it is (`OverUnderRifle`, not `Gun`), make it general enough to reuse, and add `init` options rather
   than copying a part.

## The loop: about 7 seconds a look
- After every edit, run `scripts/look.sh <roster id>` and open `renders/look/<id>/look.png` with Read. It shows the
  three tiers and the board-size token, the upper bodies at 4×, and any face marks at 8×. A magenta dot marks a face
  pixel that failed to draw.
- The text output lists build errors, face pixels that drop or differ between tiers, floating or barely-held items,
  one-pixel stray lines, speckle, figures cut off at the edge, and tiers that only grow bigger.
- Fix every flag, or say in your report why it stands.
- Before finishing, run `scripts/lintall.sh`, about 30 seconds for the roster, and
  `scripts/regress.sh final <start dir>` to prove that no unit outside your batch changed. Run
  `scripts/regress.sh start` once before your first edit to make that start dir.

## What the owner wants (their words)
- **Characters:** heroic, on-theme "legit characters" that read at board size; "straight and symmetrical".
  - Not chibi, not mannequins, not piles of parts.
  - Stand up straight unless the brief is a hunched creature: "why can't they just stand up straight".
  - Legs come from `TokenStance.Square`, already approved: "all models have pretty decent legs now". Don't tune legs.
- **Above the legs:** "more symmetry, no lines bleeding places".
  - Paired parts match left and right.
  - Every held item visibly held: the hand or fist at it, no gap. A shield overlaps the torso's edge with the arm showing.
  - Weapons stay distinct from arms, never "swords for arms".
  - A shirt, tunic or skirt hangs over the legs, never tucked under them.
- **Helmets and masks hide the face:** "they don't need a face if those are helmets or masks".
  - A closed helm shows a visor: a burning white or cyan line, or glowing eyes in a dark slit. No skin, nose or mouth.
  - "The white lines as the eyes looked way better than these glowing dots."
  - Where a bare face looks bad, close the helm over it: "have the whole helmet cover their face other than their eyes".
  - A mask that isn't a face gets no face dots.
- **Head direction is chosen per unit.** `TokenStance.Square(u, headOn: true)` looks straight out; the default turns
  the head three-quarter with the chest.
  - Straight on usually suits a closed helm; either can suit a bare head.
  - A hood and the face inside it point the same way.
  - Don't make one choice for everyone. The owner: "I don't know why you deal in absolutes".
- **Visible upgrades:** "just gets larger, maybe fix up their shield and give them a different weapon when they
  upgrade". Tiers are additive, so never trade a part away.
  - **Elite:** more armour and mass, and a visibly better or different weapon or shield.
  - **Champion:** one crowning shape and a signature weapon.
  - A broken item can be mended up the tiers: broken on standard and elite, whole on champion.
  - The same helm keeps the same eyes on every tier.
- **Battlefield:** draw every unit facing left, toward the enemy; the game mirrors the player's side so it faces right.
  A weapon's point, edge or muzzle leads left. Check the board-size token in look.png.

## Time box
Aim for a solid unit in about 15 looks per unit; that means all three tiers. When look.png shows a clean, heroic,
symmetric figure with visible upgrades and no unexplained flags, the unit is done: move on. If something resists,
keep the best version, note what's wrong, and move on. Finish units in batch order. An honest "needs work" beats a
weak unit called done.

## Code standards
- Files ≤400 lines, methods ≤40 lines, complexity ≤15, ≤7 parameters.
- One type per file, no static mutable state, no dead code or unused options.
- An XML `<summary>` on every type, kept true to what the design draws. C# lines ≤120 chars.
  `python3 scripts/wrapdoc.py FILE...` then `python3 scripts/wrapcode.py FILE...` rewrap long doc comments and code
  lines in place; build after.
- Don't edit house code: TokenStance, FacePass, FaceAlign, UnitBuild, PlacedMark, Mark, Feature, Stamp, Program,
  `scripts/`. In `Designs.cs`, only add your registrations.
- Before editing a part another unit uses (grep `harness/Designs*.cs`), add only an opt-in option whose default
  leaves every other unit unchanged.

## Report
Keep `BATCH.md` in your sandbox root as you go, per unit:
- status;
- files added or changed;
- the final look.png path;
- an honest critique;
- new parts and what else they could serve;
- any edit outside your own files, and why.

The owner's lead merges sandboxes into the integration tree by hand and commits it. Don't merge yourself.

## Batches
Each batch is one sandbox. The ones marked "Claude" are already being built; take any unclaimed batch.

| Batch | Units, in order | Who |
|---|---|---|
| aegis-n1 | aegis_arc_dragoon, railgunner, aegis_siege_mortar | done: owner's notes applied; good for now |
| forge-n1 | forge_sunblade_duelist, slag_juggernaut, commander_solarius | done: owner's notes applied; good for now |
| chrono-n1 | chrono_paradox_blade, chrono_lancer, chrono_sniper | done: owner's notes applied; good for now |
| kinetic-n1 | kinetic_ram_trooper, kinetic_grav_lancer, kinetic_recoil_gunner, enemy_kinetic_breacher, kinetic_impact_warden | done: owner notes applied & merged |
| eclipse-n1 | eclipse_dawn_templar, eclipse_moon_sentinel, eclipse_sun_acolyte, eclipse_ember_chantress | done: owner notes applied & merged |
| void-n1 | breach_trooper, plasma_marksman, void_assassin, void_inquisitor, neutral_flux_mechanic | done: owner notes applied & merged |
| forge-n2 | neutral_scrap_brawler, forge_hyperion_dreadnought, forge_solar_titan | done: owner notes applied & merged |
| aegis-n2 | flux_siphon, arc_conductor, seraphina_solar_vanguard | done: owner notes applied & merged |
| chrono-n2 | commander_vexia, chrono_chronarch_weaver, chrono_sovereign_valkyrie | done: owner notes applied & merged |
| kinetic-n2 | kinetic_vector_interceptor, kinetic_gravity_anchor, commander_varek, kinetic_apex_valkyrie | done: owner notes applied & merged |
| eclipse-n2 | commander_selene, eclipse_aphelion_archon, eclipse_astral_oracle | done: approved & merged |
| void-n2 | neutral_void_ronin, vex9_rift_phantom, horizon_wraith | done: approved & merged |
| ossuary-n1 | commander_ossuary, plague_harvester, void_leech, morthos_ossuary_sovereign | done: owner notes applied & merged |
| mech-n1 | aegis_paladin_mech, neutral_scrap_golem, forge_colossus_construct, kinetic_mach9_juggernaut | Wave 2 (mechs/constructs) |
| archon-n1 | chronos4_temporal_archon, forge_star_cannon, eclipse_penumbra_stalker | Wave 2 (archon/walker/beast) |
| reef-creatures-n1 | ossuary_blight_ravager, chitin_reaver, ossuary_acid_stalker, blight_spitter | Wave 2 (Ossuary creatures) |
| swarms-n1 | forge_ember_drone, eclipse_star_moth, kinetic_thruster_drone, enemy_scrap_turret | Wave 2 (drones/moth/turret) |

Remaining batches after Wave 2 group A (28 units): `reef-creatures-n2` (3), structures/banners (19), and Act bosses (6). They use `BeastRig`, `InsectRig`, `SpiderRig`, `FloatRig`, or `StructureRig` in GUIDE "Rigs and body plans".
