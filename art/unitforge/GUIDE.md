# Unit Forge: how every unit token is built

Unit Forge turns a hand-written C# design into a pixel-art standing token: one posed still per unit and tier
(standard, elite, champion). There is no animation.

**This file is the reuse contract.** Whoever builds the next creature, person or agent, starts here, reuses the parts
below, and adds back what they learn. `LESSONS.md` lists everything that has read wrong at token size so far, by topic.

## The art rule

The owner's rule: art "cannot be just AI generated. There needs to be a procedural aspect … that proves that there is a
human on the loop."

Here, every unit is authored as code:
- primitive shapes (lathe, sweep, tube, extruded slab, ellipsoid);
- parts bound to a posable skeleton;
- hand-placed pixel stamps for faces.

The PixelForge renderer draws every pixel. Never use image generators, downloaded art, traced references or
painted-over renders. The only outside asset is the CC0 Quaternius Universal Animation Library rig, in `assets/` with
its licence.

## Layout

| Path | What |
|---|---|
| `harness/` | The C# tool. Rig, renderer glue, builder (`UnitBuild`, `Kit`, `Shape`) and CLI (`Program.cs`) |
| `harness/Designs*.cs` | One file per unit (`partial class Designs`). The registry is the `All` table in `Designs.cs` |
| `harness/Parts/` | The reusable parts library: heads, face sets, helms, garments, armour, weapons and held props |
| `assets/` | The rig: `AnimationLibrary_Godot_Standard.glb` (CC0) and its licence |
| `design/` | The roster bible: a brief for all 110 units (`roster_bible.json`), rung rules (`tiers.md`) and per-faction shape language (`factions.md`) |
| `scripts/` | `build.sh`, `forge.sh`, `regress.sh`, `showcase.sh`, `board.sh`, `zoom.sh`, `pixgrid.py`, `eyes.py`, `pixdiff.py`, `rep.py` (and `pngread.py`, the PNG reader the Python tools share) |
| `units.txt` | Every unit built so far, as the render spec it stands in. `regress.sh` renders them all |
| `LESSONS.md` | What reads wrong at token size and how it was fixed, from every owner and critic review |
| `reference/` | The approved renders of the four showcase units, for regression checks |
| `lib/art-bin/` | The frozen game Art and PixelForge assemblies the harness builds against. `scripts/freeze.sh` makes them; not versioned |
| `renders/` | Scratch output. Every script writes here; not versioned |

## Commands

Run everything from the forge root. Build after every code edit.

```zsh
scripts/look.sh <id> [<baseline dir>]
scripts/lintall.sh
scripts/build.sh
scripts/forge.sh <name>/ladder.png 150 2 ladder u:<id>:<clip>:<phase>[:<yaw>] ...
scripts/forge.sh <name>/faces.png 150 2 faces -40 u:<id>:<clip>:<phase> u:<id>@elite:... u:<id>@champion:...
scripts/forge.sh <name>/lineup.png 180 2 mesh <columns> <spec> ...
scripts/forge.sh <name>/big.png 600 1 mesh 1 <spec>
scripts/zoom.sh <abs in.png> <abs out.png> <x> <y> <w> <h> [factor]
python3 scripts/pixgrid.py <png> <block> <x0> <y0> <w> <h> [<ox> <oy>]
python3 scripts/eyes.py <ladder.png> <block> <row> <hex>[,<hex>...]
scripts/regress.sh <out dir> [<earlier out dir>]
python3 scripts/pixdiff.py <before.png> <after.png> [<cell>]
scripts/showcase.sh <name>
scripts/board.sh <name>
```

`forge.sh` renders whatever was last built and does not build, so run `scripts/build.sh` before every render after an
edit. Render each unit with the clip and phase its design stands in (its `.Standing(...)`). A spec with another clip
shows a pose the unit never takes.

What each command does:
- **look:** the loop for working on one unit. Run it after every edit; it takes about seven seconds. In one call it
  builds, renders the unit under `renders/look/<id>/`, prints the face check and the lint (see "What the checks
  report"), and composes `renders/look/<id>/look.png`: the ladder at 2× with the board token at 3× beside it, the
  same row in the baseline when given (a `regress.sh` output dir; a relative one is under `renders/`), each tier's
  upper body at 4×, and each tier's face at 8×. On the face row each face stamp's box is drawn in magenta, and a
  magenta dot marks every stamp pixel that fails to land. Read that one image instead of rendering and zooming by
  hand.
- **lintall:** the face check and the lint over every unit in `units.txt`, printing each unit's flags, in about 30
  seconds. Run it beside `regress.sh` after a merge or an edit to a shared part.
- **ladder:** one row per spec. Each row shows standard, elite and champion side by side, sharing one camera and one
  ground line. This is the real token view.
- **faces:** enlarged crops of each face. A negative crop size writes the crops alone.
- **mesh 600:** a big render for diagnosis only. It shows the geometry, for example whether a haft sits inside the fist.
  Judge the look at token size, never here.
- **zoom:** an exact nearest-neighbour crop. Use it to inspect pixels.
- **pixgrid:** prints a render's native pixels as a letter grid with a hex legend, to prove a face, helm or pair of legs
  symmetric pixel by pixel. `block` is the render's magnification: 7 for `faces` crops (cell i starts at
  `ox` = i·282), and the scale argument for ladders and boards.
- **eyes:** counts and maps the pixels holding a helm's or a mask's eye inks in each tier of one ladder row. Every tier
  of the same helm must print the same count and map.
- **regress:** renders every unit in `units.txt` at every tier, eight to a sheet, as ladders and board-size tokens.
  Given an earlier set, it compares each sheet byte for byte and names the cells that changed. Add each new unit to
  the end of `units.txt`.
- **pixdiff:** counts the pixels that differ between two renders and, given the sheet's cell size, which cells changed.
- **showcase:** renders the four showcase units plus the acolyte. Compare the result with `reference/` using `cmp`. A
  pure refactor must come out byte-identical.
- **board:** a battle still at true board size. Copy its placement pattern, `x,z,yaw,reps,lift,size,mirror=spec`, to put
  new units on a board.

A spec has the form `u:<design id>[@elite|@champion]:<clip>:<phase>[:<extra yaw degrees>]`.

## Making a unit

1. Read its brief in `design/roster_bible.json` and its faction in `design/factions.md`. The brief is a starting point,
   not a contract. Readability at token size wins every argument.
2. Add `harness/Designs<Name>.cs` as a `public static partial class Designs` with one
   `private static UnitBuild <Name>(Tier tier)` method. Register it in `Designs.All` under the roster id.
3. Compose the unit from existing parts first. Add a new part only for a genuinely new shape, and draw it so the next
   creature can reuse it (see "Writing a part"). The Hollow Acolyte (`DesignsAcolyte.cs`) uses no new shapes at all;
   aim for that.
4. Tiers are **additive**: each tier keeps everything from the tier below, and each must read as an upgrade from
   shape alone, not just from size. The owner's note on a ladder whose tiers only grew: "just gets larger, maybe fix up
   their shield and give them a different weapon when they upgrade".
   - **Elite:** the same silhouette plus mass and armour (helm, pauldrons, breastplate, collar), and a better weapon or
     shield: a longer blade, a heavier head, a spear for a sword, a bigger or reinforced shield.
   - **Champion:** one crowning shape (crown, halo with sunburst, torn cape, a second weapon, extra heads), a signature
     weapon of its own, and `Scaled(... * tier.Size())`.
   - Never trade a part away for the crowning shape: Vaelis's champion lost one of her three hex plates to a crown,
     and the owner asked "was that intended? seems odd". Make room for the crown instead.
   - What does not change stays exactly as it was: the same helm keeps the same eyes on every tier (faces are drawn
     at the standard's size; see "Faces at token size"). If the helm changes, change more than its eyes.
   - A crown replaces the helm under it. Nothing may poke out of a crown.
   - An enemy unit gets all three tiers too: encounters can field elite versions.

Read `DesignsWizard.cs`, `DesignsSkeleton.cs`, `DesignsGoblin.cs`, `DesignsHound.cs` and `DesignsAcolyte.cs` before
writing your first unit.

### The builder (`UnitBuild`), in the order a design uses it

- **`new UnitBuild(Ual, UnitFaction.X)`**: the standard humanoid rig, 1.81 m with heroic proportions. Beasts use
  `new UnitBuild(new BeastRig(), ...)`.
- **`.Standing(clip, phase)`**: the pose. Useful clips on the humanoid rig:
  - `Sword_Idle` (one-hand weapon);
  - `Spell_Simple_Idle_Loop` (caster);
  - `Idle_Loop`;
  - `Pistol_Idle_Loop`, `Pistol_Aim_Neutral` (guns);
  - `Idle_Torch_Loop`;
  - `Crouch_Idle_Loop`;
  - `Punch_Enter`.
  
  Phase 0.3 is the house default.
- **`.Body([hidden bones], ("M_Main", slot), ("M_Joints", slot))`**: shows the mannequin body in two material slots.
  Hide the `head` bone when a head part replaces it.
- **`.Paint(slot, bones...)`**: repaints the body's own skin around those bones: bare hands out of a sleeve, gloves,
  boots. `Hands.Of("hand.L")` lists one hand's bones, so bare hands are
  `.Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])`. A purple glove on a dark staff vanished at
  token size; bare skin reads.
- **`.Bone(name, thick, length)` / `.Bones(thick, length, names...)`**: per-bone proportion edits.
- **`.Tilt(bone, x, y, z)`**: a standing bend in degrees, in the bone's own axes: hunches, a jutting head. Idle clips
  pitch the head, so counter-tilt it (for example `Tilt("head", -20)`) and check against the bind pose.
- **`.Style(slot, SurfaceStyle)`**: sets a material.
  - Presets: `SurfaceStyle.Matte`, `Satin`, `Metal` and `Glow(Rgb)`.
  - `Kit.Ember(hex)` is for small glows such as eyes and embers.
  - `new SurfaceStyle(PaletteRamp.Create(rgb, RampStyle.Material), spec, power, emissive)` is the custom form.
- **`.Glow(rgb)` / `.Backdropped(rgb)`**: the energy colour and the token backdrop disc.
- **`.Scaled(s)`**: the board size factor; multiply by `tier.Size()`. **`.Faced(deg)`**: an extra turn toward the
  viewer.
- **`TokenStance.Square(u, knees)`**: squares a humanoid's stance for a standing token. It:
  - levels the hips and turns them square to the viewer; the spine above takes the twist, so the chest stays
    three-quarter on. Hips turned with the chest put the near hip nearer the camera and so lower on screen, taking its
    knee down with it, and centre a tabard or skirt hung from the hips off the legs;
  - plants both legs square to the viewer, knees bent toward the camera, so they land as mirror images on screen;
  - raises the unit until no knee bends more than `knees` degrees (30 by default; a crouching design passes a deeper
    bend, such as 50 for the hunched Aegis Corruptor and 90 for the Phase Stalker). A design whose bare legs show
    passes a small bend to stand nearly straight: 5 for the Cinder Artificer's trousers, 12 for the skeleton's bones;
  - turns the head level: by default the way the chest faces, three-quarter on like the body; with `headOn: true`
    square to the viewer, looking straight out. Choose per unit by how it reads. The owner wanted straight on for the
    closed helms of the Aegis Bulwark, Commander Vaelis, Arc Sentinel, Aion Aegis and Gilded Paragon, and for the
    bare-headed Solar Arcanist and Hollow Acolyte, but three-quarter for the Crucible Engineer and Marrow Ravager.
    A hood and the face inside it must point the same way. A head switched to `headOn` takes its face marks back to
    the centre line (x = 0): an offset that placed them on a three-quarter face drops pixels on a straight one. Never
    switch every unit over because of a remark about
    some: "I said that some of the helmets looked better facing to the left and you updated like 90% of them."

  Call it once, after the stance chain (`Standing`, `Tilt`, `Bone`, `Scaled`) and before any `Hands` or `Posing` call
  or `.With(...)`. Parts bake the pose when they attach. This call owns the legs and the head's tilt and turn, so never
  tune those per unit.
- **`.With(parts...)`**: attaches parts in order.
- **Low level:**
  - `u.Rigid(bone, shape, place)` and `u.Pair(leftBone, shape, place)` (mirrored to `.R`);
  - `u.Soft(shape, place, bones...)` (skinned across bones by proximity);
  - `u.Face(...)` (a pixel stamp).

Material slots: `Armor Plate Trim Cloth Gunmetal Bone Hide Energy Crystal Plinth PlinthTrim Stone Gold Lava Wood Skin
Hair Abyss`. The names are only labels: each design sets its own colours per slot, using its brief's palette.

Shapes come from `Kit` (`using static Kit;`):
- `Ball`, `Box`, `Cyl`, `Spike`, `Rod`;
- `Tube(slot, path, radii, sides, flatten)`: limbs, straps, crests, flames;
- `Slab(slot, depth, bevel, outline...)`: blades, axe heads, plates;
- `Shell` and `Dome`: helms, pauldrons;
- `LongBone`, `Flame`;
- placement helpers: `At(x,y,z)`, `Rot(x,y,z)` (degrees), `V(x,y)`.

### Holding things: always `Hands.Grip`

`Hands.Grip(u, hand, aim, roll)` handles every held weapon, staff and tool:
- it closes the hand (`Hands.Curl`): every finger joint bent 75° from the rig's straight rest pose, and the thumb
  wrapped over them the way the animator's sword grip does it;
- it turns the wrist so the haft runs along `aim` (thumb end first), then rolls the fist `roll` degrees about the haft;
- it returns the frame to build the prop in: +Y along the haft, +X toward the knuckles, origin in the middle of the fist.

`Hands.Curl` sets the finger bend outright; it does not add to the clip's. The sword idles already close the sword hand
(about 77° a joint), and an earlier curl stacked another 75° on top. That folded every finger back on itself into a
knot, and the haft ran straight through it: the owner's "the weapon is piercing through their hand".

**Haft thickness:** the mannequin's finger bones run along the backs of the fingers, so a closed fist leaves almost no
hole. The haft does not need to fit a hole; it needs to stay inside the wrapped fingers, whose outer face is about
0.021 m from the fist's centre. Keep a gripped haft's radius at 0.016 m or less (`Sword`, `WarAxe` and `SunStaff` all
use 0.016) and flare or band it only outside the fist.

**Scaled hands:** a prop rides the hand bone, so it takes the hand's proportion edit. Scale a hand as a whole, uniformly,
with its fingers: `.Bones(1.25f, 1.25f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])`. Then the fist and the prop
grow together. Scaling only the hand bone fattens the haft while the fingers stay small, and the haft bursts through
them. That was the goblin's second grip bug. Fingers may be thicker than the palm, never longer:
`Hands.Digits(hand)` lists one hand's finger and thumb bones without the palm, and the goblin uses
`.Bones(1.25f, 1.25f, "hand.L", "hand.R").Bones(1.55f, 1.25f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])`
so its fist closes with no haft showing between the finger rows. Thickness leaves the joints, and so the grip, where
they were.

**Which way the head points:** +X points toward the knuckles. In the sword idles the knuckles of a raised hand point
away from the body, so an axe head drawn toward +X swings out, clear of the face. Use `roll` (or a prop's `Roll`) only
to show a flat side: the goblin champion's second axe uses `Roll = 30`. Do not roll the fist toward the viewer. Rolling
about the wrist moves the whole fist and pushed the goblin's axes into its ears.

**A second weapon: mirror the first arm.** The idles pose only the weapon arm; the other hangs, and a second weapon in
the hanging hand collides with whatever the tier adds there. The champion goblin's off-hand axe ran its back spike into
the spiked pauldron and its haft along the forearm: "two sticks". Leaning it out only widened the token, and the camera
shrank the whole unit (5.6% at aim x 0.55). What worked: `Posing.Mirror(u, ".L", "spine.003", "shoulder", "upper_arm",
"forearm")` poses the off arm as the mirror image of the weapon arm, then the second prop's `Aim` mirrors the first's
(flip x, lean out a little more if armour is close) and `Hands.Grip` closes the fist, the forearm meeting it from inside
in a V with the haft. Call it before the second prop is attached; it replaces that arm's standing bends, and the `faces`
mode's px/m shows whether the fit moved. Arms aimed apart with `Reach.Aim` still need level collarbones: mirror just the
collarbone first (`Posing.Mirror(u, ".R", "spine.003", "shoulder")`), or the clip's raised one lifts that shoulder, as
it pushed the Praetorian's far spaulder into his cheek guard.

`Posing` holds the joint maths under `Hands`: `Local` reads a bone's turn against its parent, `Set` makes the stance
reach a given turn, and `Mirror` copies one side's limb onto the other.

**A weapon is not the outfit:** give hafts and grips their own slot (`WarAxe { Haft = MaterialSlot.Wood }` plus a
`Wood` style). The goblin's axe hafts shared the `Hide` leather of its bracers, and above the fist the wrist and the
haft fused into one fat bar. A lighter wood split them at once.

Never aim a haft on its own. `Sword`, `WarAxe` and `SunStaff` show the pattern. Shields strap to the forearm
(`RoundShield`: `Hands.Curl` plus `Kit.Aimed`). Check every new grip on a `mesh 600` render, zoomed to the fist. The
fingers must wrap in front of the haft, with the haft showing above and below the fist and, at most, in thin lines
between the fingers. If the haft runs over the fingers, it is too thick or the hand is scaled without its fingers.

### Placing props in the stance

Most props ride a bone and are drawn in its bind space, but some must stand true in the stance whatever the pose: a
tower shield upright, a pendulum plumb, a staff's foot on the floor. Two helpers do this.
- **`StanceSpace`** maps between a bone's bind space and the standing pose:
  - `Of(u, bone)` is the bone's bind-to-stance transform, presentation turn included;
  - `Posed` takes a bind-space point into the stance, and `Unposed` takes a stance point, points or placement back;
  - `TurnedToward` turns a held prop about its grip so its flat faces a direction.
- **`LimbFrame`** builds placements from directions seen in the stance:
  - `Facing` sets a board's face and up, for a shield strapped to a forearm;
  - `Along` lays a blade along a direction, its flat turned to the viewer;
  - `Square` stands a pole or mast square in the stance at its own size, so a thickened bone neither skews nor
    stretches it;
  - `ToBind`, `InFrame` and `FromStance` are the conversions under them.

`TokenStance` raises the unit, and the skin it reports includes that lift, so a floor measured in the stance is the real
floor. To reach the floor from a hand, measure down in the stance and carry the floor point back with
`StanceSpace.Unposed`, as `ConduitStaff` does. Dividing heights by a bone's scale goes wrong once the hand is scaled.

For a pose with both arms alike, level the shoulders first (`ChestSquare.Level`), then place each fist from its own
shoulder with `ScreenPlane.Mirrored` and raise it for its depth with `ScreenPlane.Lift`. The stance's X runs
three-quarter on, so points mirrored in the stance sit at different depths and land at different heights on screen: the
near fist about 3 px lower on the ladder. The Phase Stalker, the Chrono Warden and the Slipstream Weaver pose this way.

A shape hung on a turned head that must read as a mirror pair on screen (a halo, antlers, a crest) goes in
`ViewerFrame.On`: a frame square to the camera, centred on a point of the head. Laid out on the head's own axes, a halo
projects off to one side and a pair of antlers sits at two heights. The wizard's `Halo` (`Frontal`) and the acolyte's
`Antlers` use it.

### Writing a part

A part is a `sealed record` implementing `IPart`.
- **Where it sits:** it draws itself where it belongs on the standard rig.
- **What it exposes:** its options as `init` properties (seat or hand, size, material slots, option flags), each with a
  one-line doc.
- **Head-mounted parts** ride a `Seat` (bone plus bind-space move: `Seat.On("head").Resized(pivot, size, shift)`), so
  one drawing fits a bigger skull, a hunched head or a beast's second head.
- **Paired shapes** use `Seat.Pair` or `u.Pair`, so left and right always match.
- **Naming:** name a part for what it is (`TowerShield`, `Greathelm`), not for the unit that first used it, unless it
  really is unique.
- **Search before adding.** The library already holds near-twins: extend one with an option rather than adding a third.
  - One `Gladius`, with an optional `Ridge` down the blade.
  - Two leg-armour styles: `Tassets` (a fauld with lames over the thighs, cuisses and a cloth strip, worn under a
    breastplate) and `BoxTassets` (stacked box plates down each thigh and boxed sabatons).
  - One `Tabard`: from the collar by default, from the waist (`Top = 1f`) when a breastplate goes over it.
  - Shared constants live in `Kit`: `Kit.Id`, and `Kit.Mirror` for a left-side drawing's right twin.

### Weapon & Gear Asset Library (`harness/Parts/`)

Reuse these existing parameterized `IPart` weapons and recolor them via their `MaterialSlot` `init` options instead of writing new meshes from scratch:

| Category | Reusable `IPart` | Key `MaterialSlot` Options (all `init`-customizable) |
|---|---|---|
| **Swords & Blades** | `StarGreatsword`, `WedgeGreatsword`, `ValkyrieSword`, `FlameSword`, `VoidBlade`, `Nodachi`, `TalonBlade`, `LongKnife`, `Sword`, `Gladius` | `Blade` / `Core`, `Edge` / `FlameEdge`, `Guard` / `Fittings`, `Haft` / `Grip`, `Stripe` / `Fuller`, `Sheath`, `Collar` |
| **Thrown / Circular** | `Chakram`, `WarFan` | `Blade`, `Rim`, `Grip`, `ToothMaterial`, `Leaf`, `Ribs`, `Edge`, `Fittings` |
| **Polearms & Scythes** | `DoubleGlaive`, `AegisGlaive`, `ClockScythe`, `HookScythe`, `MagLance`, `NeedleLance`, `CrescentAxe`, `SunriseStandard` | `Shaft` / `Haft`, `Blade`, `Fittings` / `Trim`, `Edge` / `Glow` / `TipGlow`, `Fins`, `Gilt`, `Sun`, `Banner` |
| **Hammers, Mauls & Flails** | `ScrapMaul`, `BreachingMaul`, `FoundryMaul`, `Flail`, `FlangedMace`, `WarAxe`, `Wrench` | `Grip`, `Shaft` / `Haft`, `Head` / `Iron`, `Face`, `Hazard` / `Vent`, `Glow` / `Cracks`, `Guard`, `Crown`, `Collar` |
| **Ranged & Heavy Arms** | `PlasmaRifle`, `AssaultCarbine`, `RecoilCannon`, `BatteringRam`, `HarpoonLauncher`, `TwinRailCannon`, `MortarTube` | `Body` / `Receiver` / `Barrel`, `Grip`, `Accent` / `Drum`, `Trim` / `Brake`, `Shroud` / `HeatSink`, `Glow` / `MuzzleGlow` / `Core` |
| **Shields** | `TowerShield`, `RoundShield`, `KiteShield`, `CrescentShield`, `RamProwShield` | `Board` / `Shield`, `Rim`, `Trim` / `Rays`, `Boss` / `Glow` / `Stripe`, `Backing` |
| **Staves, Focuses & Tools** | `SunStaff`, `NullStaff`, `ChronoHarpStaff`, `CoralCrozier`, `SiphonClaw`, `ConductorRod`, `ArcBridge`, `SolarChalice`, `SunCenser`, `Lantern` | `Shaft` / `Haft`, `Frame` / `Gilt` / `Cup`, `Crescent` / `Prongs` / `Collar`, `Core` / `Sun` / `Glow` / `Light`, `Ring`, `Rays`, `Hose` |

### Symmetry, Grips & Creature Tier Progression (`Symmetry.cs`)

1. **Bilateral Symmetry by Default:** Pauldrons, thruster jets, gyro rings, and bilateral armour MUST be mirror-symmetric on screen unless intentionally asymmetric (such as cobbled-together `neutral_scrap_golem`).
   - **Never use `Seat.On("shoulder.L").Then(At(dx, ...))` with `dx != 0`!** `Seat.Pair` applies `Move` *after* `Kit.Mirror`, so a positive `dx` shifts `.L` outward while shifting `.R` **inward** into the torso/neck! Use `Symmetry.ChestFrame` + `Symmetry.Pair` to mount level, identical shoulder armour and chest cores onto one dead-center viewer-aligned vertical axis, and `Symmetry.MatchedRings` for matched equal-radius gyro or armillary rings.
2. **Gun-Holding Readability:** Contrast sleeves (`Cloth` / `Gunmetal`) against chestplate colour (`Armor`), flare both elbows clearly outside the torso silhouette, and grip distinct vertical pistol grips + foregrips below the barrel with high-contrast fists/gauntlets (`Plate`, following `plasma_marksman`).
3. **Creature Tier Progression:** T2 and T3 must deliver dramatic silhouette, weapon/claw/scythe, armour-barding, crest, and glow growth — never rely on minor tweaks or the repetitive "paste a mini second head on T3" cliché.

## Faces at token size

A human head is about 7 px wide on the board and in a 96-px in-game token, about 10 px on the ladder, and 12–20 px in
the `faces` close-ups. Modelled faces fail at those sizes: PixelForge inks every crease, so a sculpted nose or eye socket
turns into noise. What works:
- **The head.** Build it as one smooth surface (a sweep or ellipsoid), or reuse a head part: `HumanHead`,
  `GoblinHead`, `SageHead`, `SkullHead` or `HoundHead`.
- **The face.** Draw it as one whole-face stamp pinned between the eyes, with
  `Stamp.Mirrored(inks, eyeRow, rows...)`.
  - Each row is written from the left edge to the centre column inclusive, and the right half is that row mirrored,
    so the face is symmetric by construction.
  - Characters:
    - `,` leaves the skin as rendered;
    - `-` is one step darker on the skin's own colour ramp, `=` two steps darker, `+` one step lighter;
    - a letter is an ink from the palette;
    - `.` draws nothing.
  - Shading characters move the skin's own ramp, so the face keeps the head's light and colour.
- **Sizes.** A `FaceMark` carries one stamp per size, picked by pixels per design metre:
  - `Small` below 46 (board tokens, which run from about 28 to 50);
  - `Close` from 90 up (close-ups);
  - otherwise `Near`, or `Far` when the head turns away.

  Draw all three. A unit near 46 can draw `Near` on one tier and `Small` on the next: check every tier on the board.
- **What the stamp may cover.**
  - Name the head's `Skin`: only the skin is shaded, and its crease lines are smoothed away under the stamp.
  - Name its `Hair`: inks may cover it, for a moustache or a mouth parted in a beard.
  - `Reach` sets how deep the face goes: as deep as the nose stands out, never as deep as a hood brim or a raised hand.
- **Cheeks.** A mirrored stamp is padded three columns each side, so the skin round the features is smoothed out to
  the cheeks as well. Give a human face a `Reach` of cheek depth (0.08 m, `FacesForge`'s `CheekDepth`) so that
  smoothing covers the whole face, not just the features.
- **Helms, masks and cowls show eyes and nothing else.** No mouth, nose, breathing holes or grille drawn on a closed
  helm or a mask: the owner asked "were these supposed to be faces? I thought these were masks... they don't need a
  face if those are helmets or masks". A mask must not read as skin either: give it a colour no face has (the Slipstream
  Weaver's is gilded).
  - A burning visor line, such as `Greathelm`'s default Energy slit (the Bulwark's T), suits a closed helm turned
    straight on. The owner preferred it to stamped eye dots on the Aegis knights and the Paragon: "the white lines as
    the eyes looked way better than these glowing dots". It is modelled, so check on look.sh's face row and upper
    bodies that it draws alike on every tier ("the eye size of the helmet change drastically between tiers").
    Otherwise draw the eyes as stamps, which are the same pixels on every tier: model the slit dark and stamp the
    eyes into it (`Greathelm.Glaring`, `FanCrestHelm.Visor`).
  - On a head turned three-quarter on, set a helm's eyes as one asymmetric row (`Stamp.Of`), placed as that view sees
    them: the far eye from a pixel short of the visor's middle, the near eye past it (`Greathelm.Glaring` draws
    `..gG..Gg`). Never mirror them about the centre line there: the far side of a helm has three or four
    pixels from the centre line to its edge, fewer on a small standard. A mirrored pair's far pixels run off the helm
    there, and since a pixel lands only with its twin, the near eye loses them too: the Aegis helms showed fewer eye
    pixels on the standard than on the champion, and none at board size.
  - Give a helm's eye row a `Reach` of 0.12 to 0.14: the far eye sits where the helm turns steeply away from the
    camera, deeper than a face's features. A row that draws its own slit names the helm's metal as its `Skin`
    (`FanCrestHelm.Visor`). Eyes in a hood's hollow name the hollow's material as their `Skin` and reach 0.1, so they
    land in the dark however deep the hood shows it, and never on the cloth (`Faces.Executioner`).
  - Every helm marks the middle of its face with an inkless mirrored mark, first: the render centres on it, so the eye
    row, a keel or a face strip lands on the same pixels on every tier.
  - Prove it with `scripts/eyes.py` on the ladder: every tier must print the same count and map.
- **What the renderer guarantees.**
  - A stamp pixel lands only where its mirror twin lands too, and twins are shaded from the same base tone. A face
    never loses one brow to a hood's edge, or one eye corner to the side the light comes from.
  - The camera shifts by under half a pixel so the face's centre line runs down the middle of a pixel column, so the
    head, helm and beard edges rasterise symmetrically too.
  - A face's stamps are picked at the unit's standard size (`UnitBuild.Rank`, `PlacedMark.Stature`), so an elite and
    a champion draw the same face pixels as the standard, on a bigger head.
- **Where sets live.** Add new sets in a new file, `Parts/Faces<Batch>.cs`, as `public static partial class Faces`.
  The house sets are:
  - `Faces.Human(head, hair)`: a bare human head; it draws a bearded, woman's or man's mouth to suit the head. Use it
    under a brim, a hard hat or between a helm's cheek guards too. At token size its eyes sit a pixel either side of the
    nose, so both land three-quarter on, on every tier;
  - `Faces.Goblin()`, `Faces.Sage()`, `Faces.Skull(...)` (the jaw's gap is its mouth), `Faces.Hound()` and
    `Faces.Skitterer`;
  - for closed helms, masks and cowls: `Faces.Visor`, `Faces.Keel`, `Faces.Welder`, `Faces.Stalker`, `Faces.Weaver`
    and `Faces.Executioner` (two narrow eyes set wide in a cowl's dark hollow).

**The house face, as the owner accepted it:**
- brows a shade darker than the hair;
- dark eyes in shaded sockets, with no eye whites, which read as goggles or a startled stare;
- a lit nose ridge between shaded flanks;
- a mouth drawn for the head:
  - on a beard, a drooping moustache in the beard's colour over a dark, parted mouth. Without the moustache, the nose
    shadow over the mouth reads as a gasp.
  - a woman: rosy lips;
  - a man: a closed mouth over a lit lower lip.
- under a helm's brow: glints in shadowed sockets;
- a goblin: brows angled into a scowl, red eyes with a hot core, a hooked nose, and a snarl with tusks.

Check every face with `pixgrid` at ladder and board size: the left and right halves must match pixel for pixel.

**Every face needs:**
- two readable eyes, or one centred stamp at tiny sizes so the spacing stays symmetric;
- a nose where the creature has one;
- one readable mouth.

**Owner complaints to never repeat:**
- "like 5 eyes";
- "no face";
- "doesn't have a mouth or eyes";
- "missing the nose socket";
- "Idk where the goblin's mouth is";
- "2 dots and a line is pretty sad for a face";
- "the faces are not straight, have a lot of lines that kind of move all over the place and bleed over".

**Keep bright and glowing details away from the head.** Rivets, pipes, earrings and visor dots read as extra eyes at
15 px. Glowing eyes must differ in hue from gold or brass headgear: the goblin's eyes went red because yellow eyes under
a gold crown read as a row of eyes.

**Helmets:** a closed great-helm needs a readable visor slit, either a dark slit or one glowing slit, plus a brow line.
A blank bucket reads as "no face". Every helm, crest and visor is centred on the head's midline and level: "their
helmets are all kinda lopsided".

## Rigs and body plans

- **Humanoids:** `Ual`, the standard rig. Its bones:
  - `hips`, `spine.001`–`.003`, `neck`, `head`;
  - `shoulder`, `upper_arm`, `forearm` and `hand`, each `.L`/`.R`;
  - fingers `f_index|f_middle|f_ring|f_pinky.01`–`.03` and `thumb.01`–`.03`;
  - `thigh`, `shin`, `foot`, `toe`.
  
  Scale or tilt bones for build. A small unit uses about 0.78 scale and stays heroic: no chibi heads.
- **Quadrupeds:** `BeastRig` (procedural), posed `Idle` at phase 0.2 and viewed at yaw −28. Near-frontal views make
  muzzles look like a bull's.
- **New body plans** (spider or insect walkers, floating radials, structures): write a new `ISkeleton` next to
  `BeastRig`. It needs bones with heads and tails, frames, and `Pose` and `Joints` for its clips. A structure can be a
  rig of a few static bones. Keep the same camera, lighting and passes, so every token sits on one board.

## The quality bar

The owner has rejected:
- chibi proportions ("not trying to make a princess cupcake game");
- mannequin-looking units;
- piles of parts that do not read as one creature.

They want "legit characters": heroic and on-theme, readable at board size. Their standing note is "straight and
symmetrical": a standing token stands square, paired parts match left and right, nothing on one side bleeds over the
armour, and a weapon stays distinct from the arm that holds it. After the legs were squared they said "all models have
pretty decent legs now!", then "I think everything above legs and torso needs more work, more symmetry, no lines
bleeding places. Visible upgrades." Of the Phase Stalker: "I don't know what is going on with his torso or arms." Everything else they and the critics have caught is in
`LESSONS.md`, by topic. Read it before you design.

## How to review your own work before anyone sees it

The owner's standing instruction is to iterate until confident, not to show each step. For every unit:
1. After every edit, run `scripts/look.sh <id> <baseline>` and read its one image and its FLAGS. After any edit to a
   shared part, also run `scripts/regress.sh` against the last set and `scripts/lintall.sh`: a change you didn't
   mean to make to another unit shows up there first.
2. Where the page leaves a doubt, crop the hand or joint with `zoom.sh` at 5–8×.
3. Ask:
   - Does it read as the creature in the brief, at board size, from shape alone?
   - Is there exactly one face: eyes, nose and mouth on a bare head, eyes alone in a closed helm, mask or hood?
   - Are the eyes the same pixels on all three tiers? The face check must land the same count for each mark on every
     tier, with nothing dropped; `eyes.py` maps a helm's eye pixels.
   - Is the face stamp mirrored, the helm level, the legs mirror images? Prove it with `pixgrid`.
   - Above the waist: do the arms, shoulders and weapons read cleanly, with no outline running from one part into
     another, the pauldrons matched, and each weapon distinct from the arm holding it?
   - Is every weapon gripped?
   - Does anything float, clip through, or poke out where it shouldn't?
   - Is anything sub-pixel noise?
   - Do the three tiers step up clearly, each keeping the last?
   - Does anything on the unit appear in `LESSONS.md` as a failure?
   - Would the owner say "terrible, not good enough"?
4. Fix and re-render until every answer is clean, then do one more harsh pass.

### What the checks report

`look.sh` and `lintall.sh` end with FLAGS. Fix every flag, or say in your report why it stands.
- **face mark N lands L of its I ink px; dropped at ...:** a face stamp pixel that does not draw. It is hidden by a
  brim or hood, off the head's edge, or lost because its twin across the face's centre is off the head: a symmetric
  stamp draws a pixel only where it and its mirror both land. The 8× face row puts a magenta dot on each one. Narrow
  the stamp, move the mark, or pick a smaller stamp for that size; never leave a feature to come and go.
- **face mark N differs between tiers:** the same face draws different pixels on different tiers. One helm keeps one
  pair of eyes; only a new helm may change them.
- **floats free / hangs on a 1-2px bridge:** a solid piece clear of the body, or joined to it by a pixel or two: a
  shield beside the arm, a weapon head off its haft. A glowing piece (an orb, a hardlight plate) may float by design.
- **isolated pixels in one 12px window:** speckle, six or more pixels unlike all their neighbours: a helm or plate
  that reads as rock. Face stamps are left out.
- **a one-pixel-wide line:** a line with no outline round it, running out of one part into another or off the edge.
- **touches its cell edge:** the figure may be cut off.
- **adds only N% outline:** the elite and champion stand 1.1 and 1.22 times the standard, and this tier adds little
  silhouette beyond that size. An upgrade must show in shape at board size: a crest, a bigger shield, a new weapon,
  plates. A tier that only grows or recolours fails.

## Code standards

These are the repository's enforced standards; the architecture tests scan everything under `tools/`.
- Files ≤ 400 lines, method bodies ≤ 40 lines, cyclomatic complexity ≤ 15, ≤ 7 parameters.
- One type per file.
- No static mutable state. That includes `static readonly` arrays and collections, whose contents can still change:
  return a fresh one from an expression-bodied property (`private static Vector2[] Fall => [...]`). A `static readonly`
  struct (`Vector3`, `Matrix4x4`) is fine.
- No dead code, no unused parameters, no commented-out code, no legacy shims.
- An XML `<summary>` on every type and on any member whose purpose isn't obvious.
- Prefer a new file over editing shared ones. Edit infrastructure (`Rig`, `BeastRig`, `MeshProto`, `MeshRaster`,
  `Arena`, `Shape`, `Token`, `Program`) only when unavoidable, and keep the change minimal.

## Working in batches

New units are built in batches of about five, each in its own sandbox copy of the forge, so batches never edit each
other's files. Each batch keeps a `BATCH.md`: per-unit notes, every edit to a shared file, merge notes, and a "Lessons
for the GUIDE" list. The coordinator merges a batch into the shared forge:
1. a three-way merge of each file against the copy the batch started from, with every conflict resolved by hand;
2. any edits the merge needs (registering the units, house fixes such as `TokenStance.Square`) as a script whose every
   edit must match exactly once, so a rerun or a stale anchor fails loudly;
3. a build, then `scripts/regress.sh` against the renders from before the merge. Every difference must be explained;
4. the batch's lessons folded into `LESSONS.md`, and any new part or helper into this guide.

Known gaps in house code. A batch can't edit it, so work within these and report anything new under "Requests for the
house":
- A closed fist is a 4–6 pixel cluster round any grip at ladder size.
- There is no cupped hand for a round prop (a bomb, an orb, a skull). `LitGrenade` fakes one with an offset tuned to
  this rig and `Hands.Curl(50)`; a `Hands.Cup(u, hand, radius)` returning the palm's centre is wanted.
