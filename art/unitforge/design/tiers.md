# Tier escalation for static tokens

Every unit is one posed still per tier. Nothing animates. Each rung has to read on a token about 70 px tall, so every change is a solid shape you can see in silhouette, never a glow, aura or particle.

> **Assumption to confirm.** The confirmed rule names two rungs, elite and champion. This brief maps them like this:
> - ★★ Veteran = the elite rung.
> - ★★★ Apex = the champion rung.
> - An enemy's Elite variant = the elite rung.
> - Bosses have their own presentation and never promote.

## 1. Size, canvas and readability

**Size.** A 1.0-scale unit fills a 56 px box at ★. The box is the unit's longest axis with every part included. `scale` in the bible is relative to a 1.0 humanoid, and every base at 1.0 fills about the same box. The fixed pixels-per-scale is a proposal (see README).

| Scale | ★ px | ★★ px (×1.10) | ★★★ body px (×1.22) | ★★★ with crown, max | Canvas |
|---|---|---|---|---|---|
| 0.55 | 31 | 34 | 38 | 49 | 72 |
| 0.65 | 36 | 40 | 44 | 58 | 72 |
| 0.8 | 45 | 49 | 55 | 71 | 96 |
| 0.95 | 53 | 59 | 65 | 84 | 96 |
| 1.0 | 56 | 62 | 68 | 89 | 96 |
| 1.15 | 64 | 71 | 79 | 102 | 128 |
| 1.3 | 73 | 80 | 89 | 115 | 128 |
| 1.5 | 84 | 92 | 102 | 133 | 140 |
| 2.0–2.4 (bosses) | 112–134 | – | – | – | 140 |

**Canvas.**
- Square canvases of 72, 96, 128 or 140 px. Each unit's canvas is in `token.canvasPx`:
  - player units: the smallest one that holds the ★★★ still with its crown, plus a 4 px margin;
  - enemies: the smallest one that holds the Elite still, plus 4 px;
  - bosses: 140 px.
- All tiers of one unit share a canvas, so the size step shows when they sit side by side.
- Feet sit on a fixed baseline 4 px above the bottom edge, centred. Floating units hover their stated height above that line.

**Readability floor.**
- No feature smaller than 3 px.
- Emissive strips at least 2 px wide.
- The hook reaches at least 15% of H beyond the body outline.
- Squint test: fill the still solid black at 1×. You should still be able to name the unit within its faction.

**Facing.**
- Three-quarter front, turned toward screen right. The client mirrors enemy tokens.
- One-sided props swap hands when mirrored, which is fine.
- The Twin-Phase Archon's split body is the one exception (see §6).

## 2. ★ Tier 1
The base model in its hero pose, exactly as the bible entry describes it: `silhouette`, `parts`, `palette`, `emissive`, `pose`.

## 3. ★★ Veteran: the elite rung
- Same silhouette, same pose, same props.
- ×1.10 size, plus 15% more girth on the torso, limbs, shields and shells.
- One added armour layer on the parts named in `tier2.adds`:
  - plates, scutes, shell or riveted sheet in Armor or Plate;
  - organic units use Bone, Hide or coral crust.
- Nothing new sticks out more than 5% of the outline. Spike, horn and prop counts stay the same.
- No new glow zones.
- Test: set ★ and ★★ side by side at 1×. ★★ should look heavier while keeping the same outline family.

## 4. ★★★ Apex: the champion rung
- ×1.22 of ★, keeping every ★★ part.
- Adds exactly one crowning shape from the vocabulary below. It rises at least 0.2H above the head or top. For extra heads, the new head is at least 0.2H tall.
- The crown is solid geometry that goes through the normal outline and cel passes. Emissive appears only as an edge or inlay on it.
- Never auras, ground rings, motes, sparkles or glow-only cues. At 70 px they become noise and fight the outline.
- A unit that already wears a crown enlarges or converts it instead of stacking a second one:
  - Vaelis's crest becomes a hex crown.
  - Selene and Vesper are already cloaked, so they take the faction corona.
  - Nyx-Sol's discs fill the space above her head, so she goes wide with a cloak instead.
- Tier 4 and up reuse the ★★★ still. Only the Sovereign Colossus gets there, through Forge.

### Crown vocabulary

| Crown | Shape | Faction styles | Units |
|---|---|---|---|
| finial | a crowning spire, lamp or ornament on the top of a structure | every banner structure | 22 |
| war banner | a faction standard on a back pole or prop | Aegis hex banner, Chrono hourglass pennant, Forge star-standard, Kinetic chevron pennant, Breach Legion pennant, Kuro's sashimono | 17 |
| crest | a swept fin, plume or spike row from the helm or back | Kinetic vector fin; Chrono three-hand crest; Forge flame plume; scrap rebar mohawk | 15 |
| extra heads | a second head of at least 0.2H on a neck or stalk | organic beasts and drifters (Verdance, Eclipse beasts, Rift Hound, Aegis Corruptor) | 14 |
| halo | an open arc or ring standing behind or above the head | Aegis hardlight hex-shard arc; Chrono clock-hand halo | 10 |
| cloak and crown | a crown plus a floor-length cloak, read as one regal shape | commanders and most legendary heroes | 9 |
| corona | a black disc with a ray ring behind the head | Eclipse | 7 |
| horn crown | inverted horns that sweep down, then up | Void | 4 |
| star crown | a ring of four-point stars | Forge | 4 |
| coral crown | branching coral or fungal spires | Verdance | 2 |

Each unit's crown and its exact description are in `tier3.crown` and `tier3.adds`.

## 5. Enemy Elite variant
- Built from the elite rung, using the unit's `elite.adds`.
- Applies to non-boss enemies in Elite encounters and to escorts in Boss encounters, because the game's elite scaling covers both.
- The client draws the enemy base rim (EnemyAccent #C85360) on every enemy token. Nothing in the still itself marks it as an enemy, so an Elite still is built exactly like a player ★★.
- Enemies never promote. Their champion specs stay in the bible in case a unit becomes deployable, but are not drawn.
- 9 enemies need a base still and an Elite still.
- Automated Scrap Turret, Kinetic Breacher and Starforged Praetorian only appear in Elite and Boss encounters, so they need the Elite still only.

## 6. Bosses
- A unique model at 2.0–2.4 scale on a 140 px canvas, with the BossAccent #AC6081 base rim. Bosses never promote and have no Elite variant.
- A boss may combine bases:
  - the Scrapyard Sovereign is a spider mount with a humanoid rider;
  - the Singularity Core is a structure with a floating radial core.
- Summons are separate tokens: the Breach Trooper, Rift Hound and Scrap Turret.
- The Twin-Phase Archon may get an optional second still with its glow halves swapped for the phase shift.
  - Mirroring the token also swaps its solar side.
  - So the client should either not mirror it or use the phase still.

## 7. Legendary heroes (13)
- The signature part (`signaturePart`) is present from ★.
- Scale is 1.1–1.2. The titans are larger: Hyperion at 1.45 and Bram-X at 1.4.
- Each gets a bespoke crown at ★★★.

## 8. Commanders (6)
- Crown, cape and command element are present from ★. Scale is 1.15.
- In code, the promote orders skip commanders. Only the Field Officer Standard augment card can promote one, so their ★★ and ★★★ stills come last.

## 9. Still count

| Group | Units | Stills each | Stills |
|---|---|---|---|
| Player units (incl. banner structures) | 73 | ★, ★★, ★★★ | 219 |
| Legendary heroes | 13 | ★, ★★, ★★★ | 39 |
| Commanders | 6 | ★, ★★, ★★★ | 18 |
| Enemies seen in Skirmish and Elite/Boss fights | 9 | base, elite | 18 |
| Enemies seen only in Elite/Boss fights | 3 | elite | 3 |
| Bosses | 6 | boss | 6 (+1 optional phase still) |
| **Total** | **110** | | **303** |
