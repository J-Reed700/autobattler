# Lessons: what reads wrong at token size

Every entry here came out of an owner review or an Opus critic pass on a real unit. Read this file before designing a
unit, and again before showing one. When you learn something new, add it under the right heading as the failure and
its fix, in a line or two.

## Standing square

- A standing token stands square: level hips, mirrored legs, a level head looking out. `TokenStance.Square` does all
  three, so never tune legs or head per unit. The owner: "Champion has one knee bleeding over the armor… They should
  both match."
- Pose one arm and mirror it (`Posing.Mirror`) rather than posing both. In the three-quarter view the arms read as
  mirror images only when both wrists sit near the frontal plane.
- When the arms are posed apart, mirror the collarbones before aiming either arm (`Posing.Mirror(u, ".R", "spine.003",
  "shoulder")`). An arm swings from its collarbone as the clip left it, and the clip's raised one lifted the
  Praetorian's far spaulder into his cheek guard. Even mirrored, the far shoulder sits deeper and so higher on screen,
  beside the cheek guard: give a shoulder cap a different material from the helm (the Praetorian's veterans wear
  gunmetal caps under a grey galea), or the two greys merge with no outline between them.
- Pose limbs by direction (`Limbs.Aim`, `Limbs.Reach`), not by Euler tilts: the clip's own bend makes one tilt mean
  different things on each arm.
- A forearm pointing at the camera hides its own fist. Hang the upper arm so the fist shows beside the body.
- `Sword_Idle` crouches: the helm top sits near 1.63 m and the visor near 1.45 m in world space. Place shield tops and
  anything else measured against the body by posed heights, not bind heights.
- A bind-space offset on a hunched or tilted bone turns into a vertical offset in the stance. Place a cluster (the
  Corruptor's chimney roots) from one seat in the stance with `LimbFrame.Square`.
- Legs planted square to the hips bend both knees toward screen-left in the three-quarter view: out of the far leg and
  into the near one. Bare legs read as knock-kneed, and a knee cup hangs off the far shin while the near one sits on
  its inner half. `TokenStance.Square` plants the legs square to the viewer instead, knees bent toward the camera, so
  both legs and anything seated on a shin's front land as mirror images on screen. Bare or thin legs still look best
  nearly straight: the Cinder's trousers stand at `knees: 5`, the skeleton's bones at `knees: 12`.
- Hips turned with the chest stand the near hip nearer the camera, and the pitched camera draws nearer things lower:
  the near knee lands 2–3 px under the far one, and a tabard hung from the hips centres off the legs, over one knee
  and clear of the other (the Warden, Vaelis, the goblin's knee straps). `TokenStance.Square` turns the hips square
  to the viewer and lets the spine take the twist, so the knees share a row and a tabard hangs between the legs.
- To tell the legs apart in a render, paint one bone a bright slot (`.Paint(Lava, "thigh.L")`). The unit's left is the
  near leg, on screen-right.
- A head turned square to the viewer over a three-quarter chest stares out of the token, and a helm's crest and visor
  read flat. The owner preferred the head three-quarter on, like the body: "I like the angle of where their helmet was
  facing before." `TokenStance.Square` turns the head the way the chest faces.
- After the legs were squared the owner said "all models have pretty decent legs now!" and turned to the upper body:
  "everything above legs and torso needs more work, more symmetry, no lines bleeding places." Of the Phase Stalker,
  arms spread wide with knives hanging off them over a lumpy cloak: "I don't know what is going on with his torso or
  arms."
- Stance X runs three-quarter on, so squared shoulders sit at different depths. Fists mirrored about the chest's
  midline point one forearm at the camera and the other away, and the near fist lands about 3 px lower on the ladder.
  Mirror each fist from its own shoulder in the picture plane and raise it for its depth (`ScreenPlane`).
- Narrow a broad shoulder line by shortening the clavicle bones (`.Bones(1f, 0.6f, "shoulder.L", "shoulder.R")`): the
  arms follow, and the cuirass and mantle need a matching `Width`.
- Fists held at the belly want the elbow bent back and out with the forearm forward. With a near-straight arm the bend
  hides behind the body or flares like hands on hips, and a blade in the fist lies over the arm.
- A clip's hunch lives in its spine bones, and `TokenStance.Square` keeps the clip's upper body. Straighten it with
  negative `Tilt` on `spine.001` to `spine.003` and `neck` (Phase Stalker: -10/-14/-14/-12). Swapping clips is no fix on
  this rig: `Sword_Idle` lunges and `Idle_Loop` crouches.

## Faces

The house face and the owner's face complaints are in the guide's "Faces at token size". In addition:
- Bright details near the head read as extra eyes at 15 px: rivets, pipes, earrings, visor dots.
- Glowing eyes must differ in hue from gold or brass headgear. Yellow eyes under a gold crown read as a row of eyes, so
  the goblin's went red.
- An emissive face turned to the viewer renders at the top of its ramp, near white. For a coloured glow on a broad face,
  restyle a spare slot with a darker base colour (`Glow(#066f80)` gives the Aegis cyan).
- Glints in a human's eyes under a helm's brow read as glowing eyes. A human under an open helm takes the house face
  (`Faces.Human`); the brim covers its brows.
- Three-quarter on, the far side of a head is two or three pixels wide inside its outline. Eyes set two pixels either
  side of the nose put the far eye on the outline, or on a helm's cheek guard, and the near eye goes with its twin. All
  four bare human faces lost their eyes on the standard this way: the Initiate's read as "two dots and a line" (the
  inner ends of its brows over a mouth), while the bigger elite and champion kept theirs, and the faces sheets, framed
  at a larger scale, showed both eyes on every tier. `Faces.Human` now sets them a pixel out. Count a bare face's eyes
  on the ladder itself with `scripts/eyes.py`, not only on the faces sheet.
- Paired eye marks drift a pixel between tiers and can touch. A skull's two sockets, each a dark ring round a two-pixel
  glow, met three-quarter on as a dark band with a light in each end, and read as spectacles. One mirrored stamp with a
  bone column between the sockets reads as a skull and matches on every tier; a mirrored face stamp also lets
  `FaceAlign` centre the head on a pixel column, which re-rasterises the whole token by a sub-pixel shift, so expect
  every pixel of that unit to move in a regress. Under a hood, only a pixel of the skull's far side shows: an ember on
  each socket's inner pixel lands, one two pixels out takes its twin with it.
- A dark three-pixel mouth between white moustache pixels read as a grimace with teeth. Under a full moustache, show
  one pixel of mouth or none.
- A bare neck under a hidden head shows the ring where the neck meets the head, in the joints' material, as a blotch
  under the chin. Paint both bones skin: `.Paint(Skin, "neck", "head")`. Under a mask, paint the neck the cowl's cloth:
  the Weaver's gunmetal neck joint showed as a smear at the mask's lower corner.
- A single round glow in a chest reads as a third eye, all the more because an emissive facing the viewer peaks near
  white like an iris highlight. Make a body glow tall and narrow, on a darker emissive ramp.
- A monocle makes a face one-eyed. A glowing lens renders white-hot as one giant eye, and even an empty gilt ring round
  one eye outweighs the other eye at board size. Leave it off and draw both eyes as one mirrored stamp.
- Draw a whole face as one mark on the head's centre line. A mouth stamped as a mark of its own rounds to its pixel
  apart from the eyes and can land a pixel off-centre: the Weaver's did.
- Face stamps are picked from each token's own fitted scale, and many units sit near the 46 px/m line: on the board the
  skeleton's standard draws its `Near` stamp while its elite and champion draw `Small`. A small change to the framing
  flips the band, so make both stamps read near the line, and check every tier on the board: the regress board sheet
  shows only the standard.
- A mouth drawn over a skull's jaw gap reads as a scream. At board size stamp only the sockets, an ember in each and the
  nose notch, as one mirrored mark, and let the mesh's own gap be the mouth.
- A face stamp can't shade the neck: the face pass inks only pixels within the mark's `Reach` of its depth, so a jaw
  shadow stamped under a man's chin came out dotted or as one pixel. Part the chin from the neck with something worn
  there (the Praetorian's scarf, `Lorica.Scarf`).
- A mask or a closed helm shows eyes and nothing else. Mouths and breathing holes drawn on the Warden's visor and the
  Stalker's and Weaver's masks made the owner ask "were these supposed to be faces? … they don't need a face if those
  are helmets or masks".
- A mask in a skin tone reads as a face. The Weaver's champagne mask read as tan skin; even gold, two eyes in a plain
  oval stay close to a face.
- Eyes modelled in a helm, as glowing slits or glint balls, round to a different size on each tier: "it's the same
  helmet… the eye size of the helmet change drastically between tiers". Stamp them. Stamps are picked at the standard's
  scale on every tier, so a champion's eyes are the standard's pixels on a bigger helm.
- With the head three-quarter on, a level slit modelled across a helm steps a row lower on the near side, and eyes
  pinned in it land a row apart. Draw the slit and both eyes as one row of pixels (`FanCrestHelm.Visor`).
- A mirrored stamp wider than the far side of a turned head shows nothing at all: a pixel lands only with its twin, so
  when the far eye runs off the hood's hollow the near one goes too. The Temporal Assassin's eyes vanished this way.
  Name the hollow's material as the mark's `Skin` and reach 0.1 deep, or narrow the stamp.
- Even a narrow mirrored pair loses pixels on a small helm. The Aegis greathelms' mirrored `gG..` eyes showed none on
  the Bulwark's standard and two on its elite and champion, and two, two and four on the Sentinel's: the far glow ran
  off the helm and took its twin with it. The owner: "it's the same helmet". One asymmetric row, set as the
  three-quarter view sees it, lands the same four pixels on every tier (`Greathelm.Glaring`). A glance at the ladder
  missed it; `scripts/eyes.py` counts them.
- A visor slit glowing right across reads as one bar, a single eye, at every size: the Stalker's at token size, the
  Cinder's welder slot. Part it on the centre line with a dark pixel, a core pixel in each half (`Faces.Stalker`). Draw
  a mask's visor as a stamp, not as boxes: the Cinder's slit box sat a pixel off its glass. `Faces.Welder` draws the
  glass and both lenses as one mirrored stamp on the mask's flat front.
- A gilt line down a helm's face between two eye pixels reads as "two dots and a line"; a gilt rim or a dark curve
  under a helm reads as a jaw or a grin; a grille or any dark opening below the eye slit reads as a mouth.
- A mirrored mask stamp pinned on a hood's centre line loses its far half. Pin it on the mask's visible centre, toward
  the far side three-quarter on, and put three dark pixels between the eyes: two eyes a pixel apart read as one bar.

## Helms, hoods and crowns

- A closed great-helm needs a readable visor slit, either dark or one glowing slit, plus a brow line. A blank bucket
  reads as "no face".
- Centre every helm, crest and visor on the head's midline, level. The owner: "their helmets are all kinda lopsided".
- A dome helm reads as a ball. For a visor to read at 1×, it needs about a quarter of the helm's height at mid-height.
- A helm in the same value as the skin reads as a bald head. The Praetorian's bronze galea did; grey steel fixed it.
- A thin gilt rim round a face opening reads as a Π. Keep one broad brow band.
- A hood needs a brow band and matte cloth, or it reads as a helmet.
- A closed hood with eye holes and a tall point reads as a hate-group hood. A deep cowl open over a dark hollow, its
  point swept back and down, reads as an assassin.
- A cowl tail rising behind the head reads as a cone. Droop it down the back.
- A crown replaces the helm under it, and nothing pokes out of a crown. A skin-coloured band under a crown reads as a
  bare forehead strip: gild it to match (the Cinder champion's mask brace).
- A crown floating above a helm fights any hover element at twelve o'clock. Give the crown that place.
- Stars on posts over a low circlet leave an opening under each pair of neighbours. The dark head seen through the
  openings reads as a second set of brows. Set the points into the circlet's top edge and sink them so the band hides
  their lower halves (`StarCrown`).
- A ledge along the top of a trim band outlines as dark nubs at the helm's far side and as two dots over the face.
  Lean the band's top back to the plate (the Paragon's `FanCrestHelm` brow band).
- A body `M_Main` in the tabard's cloth colour shows at the neck between helm and pauldrons, as a smear beside the
  helm. Under plate, make the body a dark mail colour.
- A champion halo needs clear sky: a crest or tall weapon head beside it turns it into clutter. Beside a raised weapon
  or a tall shield, drop the halo's side bars, shrink it and raise it.
- A closed helm needs a face mark even when it draws no features: without one the render frames on the unit's topmost
  point and the visor lands off centre. `Greathelm` carries an inert centred mark for this.
- A visor band standing proud of the helm and swept wider than about 135° pokes past the helm's outline at the sides.
  The Sentinel's reads at 110°.
- A helm in the colour of the pauldron beside it, sunk between the shoulders, merges with it into one lump. Give the
  helm its own value: the Corruptor's is iron on cobalt plate. Where the helm must match the pauldrons, hem its rim
  dark (`Greathelm.Hem`): the Sentinel's white rim ran into his white pauldrons and sank the helm.
- A small row of crown stars on a mask reads as a scribble; one big star reads.
- A `HexHalo` turned along its rays draws each side hex at an odd angle, which breaks into a ragged blob at token size.
  Stand the hexes upright for a row of plates.
- The faces and the board fit each token on its own, so anything above the head shrinks the champion's body. Ring a
  crowning shape round the helm, low and tight, instead of stacking it over the plume.
- Clock hands reaching out from behind a head read as horns beside a crest; a ring marked at the quarters reads as a
  clock halo on its own.
- A halo, antlers or any pair set behind or beside a three-quarter-turned head projects off to one side, or its two
  halves sit at different heights. Lay it out in a frame square to the camera (`ViewerFrame`), centred on the head.
- A closed helm the colour of the chest plate runs into it on a tier with a raised collar. Set the collar in a dark
  metal (`DialCuirass.Collar`) rather than drawing a dark bar under the helm, which reads as a moustache.
- A plate bucket (`Greathelm { Dome = 0.2f-0.3f, Ridge = false, Tee = false }`) closes an open helm's face as a
  faceplate: the Shield-Bearer and the Praetorian. `VisorSweep` trims the ends of a visor slit.
- A dome in a metal style speckles into grey noise at token size and reads as a rock. Give a large helm surface a satin
  steel.
- A ring of small spikes seen from above blobs into a scribble. A few broad shapes read: a crown of five clock hands,
  or one crescent with a bead.

## Tiers

- Tiers that only grow read as no upgrade. Of the Aegis ladder: "just gets larger, maybe fix up their shield and give
  them a different weapon when they upgrade." Change the weapon or the shield, or both, at each tier, and check the
  ladder at 1× that each step shows from shape alone.
- Never trade a part away for the champion's crown. Vaelis's champion swapped the middle of her three hex plates for a
  fan crown: "loses one of the orbs for a helmet in the upgrade, was that intended? seems odd."
- An enemy still needs three distinct tiers. The Corruptor's champion drew its elite, so two of its three tokens were
  the same.
- A tier step reads at 1× when the outline changes: a bell on the cannon's muzzles, an hourglass sledge, a poll on a
  wrench, more lames, a second blade on an axe, a staff's crescent closed into a ring. A change of size or metal alone
  does not.
- Small accents in a contrasting metal scattered over a large dark shape (gold hub caps on a crane) read as specks,
  not as an upgrade. Spend the tier step on the held item's outline instead.

## Weapons and held props

- A weapon must read as one at a glance. The owner asked of a ladle "I don't know what it's equipping" and of a
  lance with a gap in its shaft "one of his hands is holding the broken hilt". Use a known silhouette (maul, glaive,
  rifle with stock and grips) and one continuous shaft through every fist.
- A gun reads as a gun from its stock, pistol grip, fore-grip and a muzzle leading left, with both arms visible on it.
  Build the barrel frame from the rear fist and close the front fist on it with `ForegripPost`.
- To bow a blade the other way, flip its shape in the fist frame (`CrescentSabre.EdgeOut`); rolling the fist turns
  the wrist and the whole weapon with it.
- Changing a held weapon's reach moves the framing, so face marks can shift a pixel. If they drop after an aim
  change, nudge the aim until they land.
- A weapon stays distinct from the arm that holds it. The owner: "looks like it has swords for arms". Blades laid
  along forearms read that way; hang reversed knives down from the fists, clear of the forearm and the body, in a value
  well apart from the sleeves. Mark where each arm ends: the Stalker's short knives (0.32 m) hang from teal gauntlets
  behind a gold guard and pommel.
- Give blades a bright satin steel (the Paragon and Praetorian style their `Bone` slot `Satin #c4c0b8`), so they read
  lighter than gunmetal, bronze or leather arms.
- A gripped haft and a glove of similar value merge. Give the gauntlets a contrasting slot and the haft its own slot
  (`Wood`).
- A dark fist at the end of a dark arm is lost against the floor. Give the hand a contrasting slot.
- Turn a blade's flat to the viewer with the wrist roll (`LongKnife.Face`, a prop's `Facing`). A blade seen edge-on
  disappears, and a flat close to edge-on shows shadow-acne stripes.
- A glowing line along a blade's edge breaks into chunks at board size and fuses with any glow behind it. A plain pale
  slab is outlined on both sides.
- Gold edges make a blade fan read as a crown; pale or cobalt edges read as ice or spiky hair.
- A crescent hung from a crook under a crossbar reads as a ship's anchor. Bind the blade along the shaft.
- A 0.016 m shaft is about one board pixel and flips value with the rim light. Thicken it outside the fist only.
- Long props shrink the unit, because the camera fits everything in. Keep props within about 0.2 m of the head top: a
  2.7 m staff shrank the wizard's face to 8 px. Every degree a weapon leans outward widens the token too.
- A four-flanged mace head reads as a fork, or hanging down as a spade, and flanges in one plane read as a shovel.
  Six or eight flanges, rolled half a step, read as a mace.
- A weapon worn over the forearm makes the arm the weapon. A held gun needs a bare grip and a visible fist in front of
  the wrist.
- A prop held in a fist and seen edge-on collapses into a line: tongs read as a stick. Turn it about the grip so its
  flat faces the viewer (`StanceSpace.TurnedToward`).
- A ball set on top of a closed fist reads as resting on the wrist. Open the curl and set it into the palm, away from
  the viewer, so the fingers cross its front.
- An arm levelled straight out at shoulder height reads as stiff. One hanging from the shoulder with the forearm
  forward reads as held, though the bend is soft at 1×.
- Dark iron props vanish against the board's dark edge; a held haft wants a mid-grey steel.
- A hardlight head on a hardlight haft reads as a light-sabre; keep the haft steel (`LongHammer.Shaft`).
- `Hands.Grip` swings the hand the shortest way from where the forearm left it, so a small change to the forearm can
  flip a fist from hanging below the wrist to standing beside it. Check both fists after moving an arm.
- A prop in the body's own colour reads as part of the body (an axe as a shield); give weapons steel.
- A shield-sized hourglass beside the arm dwarfs the hand; a small one held by its waist reads as carried.
- A round pot with a chimney worn on the back reads as a hooded figure standing behind the wearer. A box with a lid, a
  glowing grate and a chimney reads as a furnace pack. A base plate in another colour under it reads as a wedge: keep
  the base dark and spend the tier's colour on the lid.
- Rivets, hub caps and rams on a back-mounted crane read as specks, and a bare post with a hook reads as a gallows.
  Plain bars, a diagonal brace, one pulley wheel and a chain read as a jib crane.
- A beige or dark weapon head reads as a sack or a wedge. Restyle the head's slot to steel and light its edge with a
  paler steel; sink a haft that crosses a flat blade behind it (`GearPolearm.HaftSink`).

- Weapons step up in shape by tier, not in size: a mace, a flail, then a greataxe; a short sword, a broadsword, then a
  hardlight blade; a mace, a warhammer, then a hardlight hammer (Aegis, 2026-12-01). The same weapon scaled up reads
  as a unit that "just gets larger".

## Shields

- The camera sits at the unit's front-left, so its left is the near, trailing side. Off-hand props that should face the
  enemy, such as tower shields, belong on the right hand.
- A shield needs the off-hand fingers curled.
- A shield raised to the face, gripped at its centre, cuts into the helm with its inner rim. Slide it outboard of the
  grip.
- A slab behind a board, as big as the board, peeks out along the far side as a stripe at an angle. Tuck it inside the
  board's edges.
- Any round centre in a hex rim reads as a nut. A plain hex with a contrasting rim reads as a shield.
- Pointy-topped hex tiles seen at an angle ink their side walls as dashed dark columns. Chamfer the tile fully.
- Hover plates flat to the camera read as UI badges. Lean each back about 30° (`HexHalo.Lean`) so each shows its own
  value and thickness, and keep a gap between them and any staff.
- A rim whose outer wall lies in the board's own plane fights it for the same pixels and draws as a dashed line. Let
  the rim overhang the board's edge by a few millimetres.
- A board strapped with `LimbFrame.Facing` on a thickened forearm takes the bone's girth edit as a stretch: the
  Initiate's elite hex buckler came out wider than tall. Strap boards with `LimbFrame.Square`.
- A board strapped on a forearm must face square to it; a forearm pointing at the enemy runs straight through a board
  facing the enemy. Grip the board at the wrist, or lay the forearm across behind it.

- A shield on the far arm hides that arm behind the torso three-quarter on, and reads as floating beside the body. A
  shield standing on the ground reads as unheld. Hold it so it overlaps the torso's edge with the arm or fist showing
  at it (Initiate, Corruptor, 2026-12-01).

## Armour and trim

- Pauldrons seated on a raised arm's bone swing up with it and read as a claw. Seat them on the shoulder bone.
- Paired parts (pauldrons, knee plates, greaves) match left and right. A greave closes all the way round the leg: an
  open-back greave shows the dark calf behind a bent knee, which was the Paragon's "knee bleeding over the armor".
- A trim line on every lame, hoop or band reads as stripes at board size. Edge only the lowest lame; give a cuirass one
  gilt band at the waist plus the collar.
- Rims, flanges and lames on pauldrons read as straps, beads or parallel lines. Small repeated details (hour ticks on a
  ring, rivets along a bar, a vial on each arm of a strap) break into speckle. Use one bigger motif, or leave the piece
  bare.
- `Kit.Shell` grows inward from its profile. An edge or second layer built at the plate's own radius z-fights it and
  draws as dots: offset it from the plate's profile (0.005 m for a trim, 0.016 m for a layer).
- A tabard hung from the collar covers a breastplate. Worn under one, it hangs from the waist (`Tabard { Top = 1f }`).
- A front panel hanging over the knee plates hides more of the far plate than the near one, so the knees stop
  matching. Cut the hem above the plates (`Tabard.Hem` 0.6 on the Warden, 0.7 on the Paragon).
- A bare thigh shows through a tabard's open side: as a dark strip down the near leg and as a stub under the hem on
  the far one. Plate both thighs (`.Paint(Armor, "thigh.L", "thigh.R")`).
- `UnitBuild.Paint` repaints only triangles wholly owned by the listed bones. The seam where two separately painted
  parts meet keeps the body material: the Smith had a red ring round each ankle under his red shirt. Paint the joining
  bones together first (legs and feet), then repaint the inner part.
- A deeper breastplate (`Plan.Y` 0.9) stops a raised arm's coarse shadow map leaving blotches on the chest.
- A sigil on a twisted torso foreshortens into a squiggle: the Warden's chest dial read as a bat. Put sigils where they
  face the camera, or drop them.
- Plates sunk into a thick tube vanish into it.
- A flat plate lying along a shoulder shows the near-level house camera only its edge, and reads at token size as a
  stick with the spike on its end (the goblin boss's). A dome reads from any angle: `SpikedPauldrons` sets its spikes on
  `DomePauldrons` crowns.
- A lorica's collar stands wide of a bare neck, and the dark joint ring where the rig's neck meets its chest shows in
  the gap as a jagged patch under the chin. Fill the gap with a scarf (`Lorica.Scarf`); it also gives the chin a darker
  ground to stand off.
- Ribs and cages read only when each bar is thinner than its gap, with a dark cavity behind.
- Two parallel upright cracks beside a ring read as "10". One diagonal crack reads as damage.
- A gold knee cup on the near knee, while the far knee is hidden behind a shield, reads as one knee missing its plate.
  Where one of a pair is hidden, give the pair the plate's own colour.
- A closed dome on a shoulder reads as a ball at token size, however flat; stacked lames (a segmentata) read as plate
  from any side. A flatter dome lets a thickened arm poke through it.
- A pauldron that rides `upper_arm` climbs into the helm when that arm rises; seat it on `shoulder.*` (the clavicle),
  which stays put.
- Mirror the upper-arm angles before posing the forearms: the pauldrons then match for free, and a near arm raised or
  thrust forward shows its pauldron's lames edge-on as stripes.
- A breastplate keel is one-sided from the three-quarter camera and reads as a stray seam; leave plain plate plain.
- A dark backing or lining in the armour colour merges into the pauldron behind it; give it gunmetal.
- On plate where every edge draws a dark outline, a coloured trim slot turns those edges into deliberate trim.
- Straps and sashes over a breastplate sink inside it unless they stand off it (`CrossedStraps.Standoff`), and they
  need a girth of about 1.5 to read at 1×. Where two straps cross a broad belt they read as a bow-tie.

## Cloth

- Capes and robes need folds or a torn hem to read as cloth.
- A ribbon that narrows to a point reads as a tentacle: keep an even band with a notched tail. A mirrored ribbon needs a
  mirrored twist (`Twist * side`), or one shows its flat and the other hangs edge-on. A streamer in the robe's colour
  fuses with the sleeve it leaves, so give it its own lighter slot. Seams or trim along a ribbon's edge break up.
- A ribbon twisted far along its length turns edge-on at its bends. It breaks into two pieces and leaves a lone tail
  pixel that reads as a sparkle. Keep the twist small (`Ribbon.Twist` 20°).
- A cloak's side tongues long enough to pass the knees stream back past the legs, and the three-quarter view shows them
  edge-on as a thin stick from the crotch. Keep side tongues short (0.4 of the length).
- Banners on small units read as "a flag sticking out of his head".
- A vest shell or straps laid over a hunched torso sink in and out of the skin and break into blotches. Leave such a
  chest bare.
- A fold tube centred on a robe's surface meets it square, and the edge pass inks that seam in broken dashes that read
  as speckle. Sink folds about half their radius into the cloth (`Robe`'s `Sink`) so they shade as ridges.
- Thin gilt bands break into specks on folds at board size; make girdles broad.
- A closed mantle over a breastplate turns the chest into a dark mass. An open shawl (`DeepCowl.MantleSweep` about 225°)
  lets the plate read.
- A ribbon whose width runs vertical collapses into fragments at its tail: set its `Across` to the screen's horizontal.
  Ends curled back read as worm heads; flick them out to points or a swallowtail.

## Glows, fire and effects

- One shared warm rim light (`#d9cfc2`) lights every unit. A unit's own coloured rim reads as a selection highlight.
- Fire must be dense and uneven: tapered, curling ribbons of uneven heights. Isolated licks read as candles; equal
  heights read as a comb.
- Aura motes and floating sparkles read as noise.
- Emissive ghosts take no inner lines: keep their ramp short and their highlight lift low.
- Glowing surfaces cast no ground shadow, so a ghost standing apart from the figure leaves the ground under it lit.
  Before that rule, the Stalker's afterimage stretched one dark shadow across the whole disc.
- A slim bell waist over a glowing mouth reads as a lamp. A full shoulder flaring to a lip reads as a bell.
- A solid gear behind a dial pokes through its face as a wedge. Use separate teeth.
- A pale dial on the body is the brightest thing on the token and pulls the eye off the face. Give its face the body's
  own slot and let the gilt rim and dark needles draw it (the Executioner's waist dial).
- An afterimage beside the figure reads as a second creature, and the board fits the unit small to make room for it.
  The Phase Stalker's was dropped.
- A hardlight face in the backdrop's teal vanishes into the token disc. Use a pale cyan, emissive with a low highlight
  lift, so it reads flat and bright without a hot spot.
- Hovering hardlight plates need a glowing rim to read as projected; a white rim makes them tiles.

## Creatures and growths

- Multi-headed creatures: copies of one head stepped in a diagonal read as a pile of dogs, a staircase of heads with no
  necks. Turn the body further toward the viewer, put the middle head forward on a lifted neck, and drop the flanking
  heads lower and back, angled out, all from one chest. Keep every jaw clear of the legs.
- Quadrupeds stand on `BeastRig` at yaw −28. Near-frontal views make muzzles look like a bull's.
- Pale coral against pale plate vanishes, and thick coral beside a fist reads as fingers. Grow thin antler limbs from a
  dark crust root against the background. A crust patch on a flat face shows ring artifacts; tuck it above and behind
  the edge.

## Silhouette and the faction

- Silhouette first: the unit must read from its shape alone at 56–80 px. Then check value contrast, and only then
  colour.
- Anything under about one pixel at board size turns to noise.
- One silhouette family across a faction (staff plus a free arm held out) makes its units read alike. Vary the free
  arm: held level out to the side it reads as the Sentinel's cannon arm; a forward palm thrust keeps a caster distinct.
- Anything hung behind the body shifts sideways under the three-quarter camera by its depth × sin 26.6° (0.15 m back
  moves it 0.067 m). Centre a fan on the head with an X offset, and check it on the board, not in bind space.
- An arch on straight posts reads as a doorway; a ring whose feet turn in behind the shoulders reads as a wheel.

## Measuring and checking

- The board mirrors the player army's sprites, so "forward" in the unmirrored render is screen-left. Check composition
  on the board, not only in the mesh view.
- `forge.sh <out> <size> <scale> stats u:<id>` prints world-space heights per material slot. Use it to compare tiers or
  versions: renders frame themselves, so they can't be compared pixel for pixel.
- Measure collisions at the unit's true roster scale: the Corruptor's coral cleared its shield at scale 1.3 and touched
  it at 1.25.
- Critics contradict each other between rounds. Keep a log of every ask and settle contradictions on the board crop.
- A known renderer bug: when a profile starts on the axis, `Shape.Lathe` keeps a degenerate cap triangle instead of the
  good one, so `Kit.Cyl` has no bottom cap and `Kit.Ball` no bottom pole. Until it is fixed, extrude a round outline
  with `Kit.Slab` for a disc seen face-on.
- When `build.sh` fails, `forge.sh` still renders the previous DLL. After every edit, grep the build output for
  "error" and check the DLL's timestamp.
- The Mac filesystem ignores case: renders named `exb_gdd.png` and `exb_Gdd.png` overwrite each other.
- Check eye pixels per tier on the ladder, the board and the faces sheet: each frames the tiers differently, and the
  board-size line (46 px per design metre) can fall between tiers. A unit near the line wants one stamp at both sizes.
- Run `scripts/look.sh <unit> <baseline>` after every edit: build, render, face check, lint and one composed page in
  about seven seconds. Its face check names every face-stamp pixel that fails to land, and the page's 8× face row
  dots them. The smith's moustache ends dropped on his standard and elite only, which no eye check had caught
  (2026-12-01).
