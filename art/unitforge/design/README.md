# Roster art bible: static tokens

A buildable visual brief for all 110 units, made for the rigged-glTF to PixelForge pipeline. Each unit gets one posed still per tier, with no animation.

| File | What it holds |
|---|---|
| `roster_bible.json` | One entry per unit: identity, role, base, scale, hook, silhouette, parts, palette (slot → hex and use), emissive, hero pose, tier2, tier3, elite (the 18 encounter units only), token sizes and canvas, notes |
| `tiers.md` | The rung rules: ★ base; ★★ elite rung (armour and mass); ★★★ champion rung (one crowning shape at ×1.22). Also the Elite, boss, legendary and commander rules, the crown vocabulary and the still count |
| `factions.md` | Per faction: shape language, motifs, palette use, emissive, silhouette families, units grouped by base |

**Counts:**
- 73 player units (20 of them banner structures), 13 legendary heroes, 6 commanders, 12 enemies and 6 bosses.
- 303 stills to render, plus 1 optional boss phase still.

| Faction | humanoid | quadruped | insectoid walker | spider walker | floating radial | structure | Total |
|---|---|---|---|---|---|---|---|
| Aegis | 12 | – | – | 1 | – | 5 | 18 |
| Verdance | 4 | 2 | 2 | 2 | 3 | 3 | 16 |
| Chrono | 12 | – | – | – | – | 2 | 14 |
| Forge | 14 | – | – | 2 | 1 | 4 | 21 |
| Eclipse | 9 | 1 | – | – | 1 | 3 | 14 |
| Kinetic | 9 | 1 | 2 | – | – | 2 | 14 |
| Void | 6 | 1 | – | – | – | 1 | 8 |
| Neutral | 3 | – | – | – | – | 2 | 5 |
| **Total** | **69** | **5** | **4** | **5** | **5** | **22** | **110** |

Humanoids dominate because most of the roster are soldiers. Non-humanoid bases go where the kit allows: beasts, drifters, walker engines and structures.

## The creatures you asked for
- **Hellhounds:**
  - Rift Hound is the real one: a split skull with a rift maw and a barred rib cage. It is enemy-only.
  - Two near fits: Marrow Ravager (a reef hyena) and Penumbra Stalker (a shadow panther).
- **Wizards:**
  - Eclipse: Solar Arcanist (floating grimoire), Solstice Channeler (censer), Solar Chantress (war-fans), Nyx-Sol, Vesper and Selene.
  - Chrono: Slipstream Weaver and Lyra (harp-loom).
  - Reef: Kaelen, a symbiont caster.
  - Enemy casters: Void Inquisitor (black-orb staff) and Arc Conductor (storm crown).
- **Skeletons: nothing fits.**
  - Ossuary was reskinned as a reef, so its "bone" now reads as coral.
  - The closest is the Rift Hound's exposed ribs.
  - A true skeleton would need a new unit. One option is an enemy bone-frame soldier with a rift core, built on the humanoid rig from Bone parts.
- **Goblin-like creatures: nothing fits.**
  - The roster has no small humanoids. The smallest units are swarm critters at 0.55–0.6 scale.
  - The fit would be a new 0.6–0.75 line, for example Scrapyard scavengers: hunched, long-armed, big goggles, salvage dress.
  - Keep heroic proportions, not chibi.

## Open questions
1. **Rung mapping.** Is ★★ = elite rung, ★★★ = champion rung, and enemy Elite = elite rung right?
2. **Escorts.** Should Boss-encounter escorts use the Elite look? The brief says yes, matching the game's elite scaling.
3. **Size.** Fixed pixels per scale (1.0 = 56 px at ★) and the 72/96/128/140 canvases. Or do all tokens share one canvas?
4. **Facing.** Enemies are mirrored. Is the Twin-Phase Archon exempt, and does it get its optional phase still?
5. **Scrapyard palette.** Do the four Scrapyard units get a palette of their own, instead of Forge in salvaged dress?
6. **Energy overrides.** Per-unit glow overrides are used once (the Aegis Corruptor in Blight lime). Allow more?
7. **Verdance palette.** The palette still carries the code key Ossuary. Rename it to match the reef reskin?
8. **Commander tiers.** Only the Field Officer Standard augment can promote a commander. Are their ★★ and ★★★ stills wanted?
9. **Card factions.** Phase Stalker, Chrono Warden and CHRONOS-4 are Aegis cards but Chrono by id and kit. The brief keeps them Chrono.

## Where the brief overrides the art resolver (UnitKeywords.cs)
- **Read as structures, but they are units:** Flux Battery (Core), Flux Siphon (Furnace), Helios Star-Lance (Turret), Gravity Mag-Lancer (Obelisk).
- **Wrong body plan from a keyword:**
  - Field Telemetry Tech becomes a Heavy mech through "mechanic".
  - Reef Matriarch becomes a Flyer through "moth" in "brood_mother".
- **Body plans changed on purpose:**
  - Spore Skitterer and Impulse Skitter: crawlers, not flyers.
  - Venom Anemone: a floating column.
  - Abyssal Siphon: a humanoid lamprey.
  - Abyssal Mantis: a spider walker.
  - Penumbra Stalker and Bram-X: quadrupeds.
  - Scrapyard Sovereign: a spider mount with a rider.
  - Apex Leviathan: an insectoid walker, not a serpent.
- **Faction:**
  - Astral Railgunner (resolver Kinetic), Flux Battery, Mana Relay and Flux Siphon (resolver Chrono), and Aether Extractor (resolver Void) are all Aegis by card.
  - Abyssal Siphon (resolver Void) is Verdance by card and traits.
  - Chrono Beacon (resolver Void) is Chrono by card.
  - Field Telemetry Tech (resolver Chrono) is Neutral by card.
