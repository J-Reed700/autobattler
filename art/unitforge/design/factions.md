# Factions

Faction identity comes from three things: shape language, palette and emissive colour. Every unit has one silhouette hook, and no two units in a faction share one.

Palette slots map to the FactionLook colours. The derived slots are:
- Hide = Cloth→Armor 40%.
- Crystal = Energy→Plate 25%.
- Stone = Backdrop→Plate 50%.
- Fixed colours: Gold #e0b040, Lava #ff7a1a, Wood #7a4c2e.

Contents:
- Aegis: the hardlight Bastion (18)
- Abyssal Verdance: the reef symbionts (palette key Ossuary) (16)
- Chrono: the clockwork wardens (14)
- Forge: the star-forgers (plus the Scrapyard) (21)
- Eclipse: the solar-umbral channelers (14)
- Kinetic: momentum troopers and siege machines (14)
- Void: rift stalkers and null clergy (8)
- Neutral: the Breach Legion (5)

## Aegis: the hardlight Bastion (18)

Hardlight paladins, Flux engineers and their relay structures.

- **Shape language:** Hexagons and tall rectangles: upright, symmetrical, clean bevels. Shields are slabs and plates float in hex shards.
- **Motifs:** Hex plates, hardlight shards, Tesla horns, lightning-rod masts, dishes and pylons, gold edging on white plate.
- **Palette use:** Armor steel-blue #5f86b0 plate; Plate white #c9d3dc shields and faces; Trim gold #d8a948 edging; Cloth navy #2e4a7a tabards and capes; Gunmetal #4a5262 machinery.
- **Emissive:** Cyan #5ff2ff: hardlight, capacitors, visor slits. The Aegis Corruptor overrides it with corruption lime #9cff4a.
- **Silhouette families:** emitter structures (5); conduit casters (4); shieldbearers (2); long guns (2); walker engines (1); fallen knights (1); winged paladins (1); mechs (1); lancers (1).

| Base | Unit | Hook | Scale | ★★★ crown |
|---|---|---|---|---|
| humanoid | Aegis Bulwark `aegis_bulwark` | tower shield taller than the body | 1.3 | halo |
| humanoid | Aegis Corruptor (enemy) `aegis_corruptor` | spore chimneys erupting from one shoulder | 1.25 | extra heads (not drawn) |
| humanoid | Arc Conductor (enemy) `arc_conductor` | storm crown of lightning-rod spikes | 1.0 | halo (not drawn) |
| humanoid | Arc Sentinel `arc_sentinel` | forked lightning-rod mast on the back | 1.0 | war banner |
| humanoid | Arc-Lance Dragoon `aegis_arc_dragoon` | arc-lance 1.6H + jump-jet pack | 1.05 | war banner |
| humanoid | Astral Railgunner `railgunner` | rail cannon 1.4× its height | 1.0 | war banner |
| humanoid | Bastion Strider `aegis_paladin_mech` | knuckle-walking mech with cockpit dome | 1.5 | crest |
| humanoid | Commander Vaelis (commander) `commander_vaelis` | 3 hex shield plates floating around the shoulders | 1.15 | cloak and crown |
| humanoid | Flux Siphon `flux_siphon` | tall glass siphon tank + hose claw | 0.95 | halo |
| humanoid | Seraphina, Solar Vanguard (legendary) `seraphina_solar_vanguard` | hardlight blade-wings | 1.2 | halo |
| humanoid | Shield-Bearer Initiate `aegis_bulwark_bearer` | projected hardlight hex buckler | 0.92 | halo |
| humanoid | Solar Mortar `aegis_siege_mortar` | skyward mortar tube over the shoulder | 1.25 | war banner |
| spider walker | Flux Battery `flux_battery` | walking capacitor drum with Tesla horns | 0.95 | finial |
| structure | Aether Extractor `aether_extractor` | drill derrick + glass aether tank | 1.0 | finial |
| structure | Bastion Relay `aegis_bastion_relay` | fan of three shield slabs + telemetry mast | 1.0 | finial |
| structure | Hardlight Pylon `hardlight_pylon` | floating hex shield canopy | 1.1 | finial |
| structure | Ion Amplifier `aegis_overdrive_spire` | stacked coil spire with a forked crown | 1.15 | finial |
| structure | Mana Relay `mana_relay` | tilted parabolic dish | 1.0 | finial |

## Abyssal Verdance: the reef symbionts (palette key Ossuary) (16)

The old Ossuary set reskinned as an abyssal reef: in this palette, bone reads as bleached coral.

- **Shape language:** Branching, radial and asymmetric. Tentacles, coral branches and shells; beasts with too many mouths.
- **Motifs:** Coral, anemone tentacles, lamprey discs, moray jaws, barnacle chimneys, egg sacs, bioluminescent spots.
- **Palette use:** Plate bleached coral #d8ccb0; Armor shell taupe #8a7f72; Trim mauve #9b6b8e anemone tissue; Cloth plum #4a3552 membranes; Bone #e6dcc0; Skin pale green #a9b394.
- **Emissive:** Lime #9cff4a bioluminescence: spots, lures, sacs.
- **Silhouette families:** drifters (3); reef structures (3); symbiont casters (2); mantids (2); reef beasts (2); skitterers (1); fungal hulks (1); drainers (1); brood beasts (1).

| Base | Unit | Hook | Scale | ★★★ crown |
|---|---|---|---|---|
| humanoid | Abyssal Siphon `void_leech` | lamprey disc face + whip proboscis arms | 1.05 | extra heads |
| humanoid | Kaelen, The Reef Symbiont (commander) `commander_ossuary` | living anemone tentacle mantle | 1.15 | coral crown |
| humanoid | Mycelial Harvester `plague_harvester` | shelf-fungus cap hood + dragging hook-scythe | 1.35 | coral crown |
| humanoid | Thalassa, Reef Sovereign (legendary) `morthos_ossuary_sovereign` | branching coral crown + floor-length tendril veil | 1.2 | cloak and crown |
| quadruped | Coral Leviathan `ossuary_behemoth` | branching coral reef on its back | 1.5 | extra heads |
| quadruped | Marrow Ravager `ossuary_blight_ravager` | moray head with a second jaw thrust from its throat | 1.1 | extra heads |
| insectoid walker | Mantis Ripper `chitin_reaver` | twin scythe forelimbs longer than the body | 1.05 | extra heads |
| insectoid walker | Spore Skitterer `bone_drone` | glowing spore sac on a flat crawling shell | 0.55 | extra heads |
| spider walker | Abyssal Mantis `ossuary_acid_stalker` | low mantis shrimp with folded hammer clubs | 0.9 | extra heads |
| spider walker | Reef Matriarch `ossuary_brood_mother` | cradle of glowing egg sacs on a crab body | 1.3 | extra heads |
| floating radial | Luminescent Polype `nanite_wisp` | tall ribbed lantern bell with long trailing threads | 0.65 | extra heads |
| floating radial | Spore-Sac Carrier `ossuary_spore_carrier` | horizontal crested gas float over a curtain of stingers | 0.85 | extra heads |
| floating radial | Venom Anemone `blight_spitter` | column crowned by upward venom tentacles | 0.95 | extra heads |
| structure | Abyssal Brood Hive `ossuary_brood_hive` | cluster of barnacle tube chimneys | 1.2 | finial |
| structure | Spore Bloom Spire `soul_furnace` | twisted spire studded with spore pods | 1.1 | finial |
| structure | Venom Totem `ossuary_mire_totem` | stack of carved shell masks | 1.1 | finial |

## Chrono: the clockwork wardens (14)

Time-knights, weavers and executioners in teal, champagne and brass.

- **Shape language:** Circles and dials, pendulums, hourglasses, long thin needles. Tall, elegant figures in tailcoats and half-capes.
- **Motifs:** Clock hands, gear rings, hourglasses, bells, pendulum blades, armillary rings.
- **Palette use:** Armor teal #3f8a86; Plate champagne #d2c49a dial faces; Trim gold #e0b452 rims; Cloth deep teal #1f4a52; Gunmetal #3c4a50.
- **Emissive:** Mint #5fffd0: dial ticks, hourglass sand, light strings.
- **Silhouette families:** reapers (4); time knights (2); clockwork structures (2); weavers (2); automata (1); lancers (1); long guns (1); duelists (1).

| Base | Unit | Hook | Scale | ★★★ crown |
|---|---|---|---|---|
| humanoid | Aion Aegis `chrono_vanguard` | bronze tolling bell hung on its back | 1.35 | halo |
| humanoid | CHRONOS-4, Time Architect (legendary) `chronos4_temporal_archon` | open armillary torso + four arms | 1.2 | halo |
| humanoid | Chrono Lancer `chrono_lancer` | needle beam-lance with floating gear rings | 0.95 | halo |
| humanoid | Chrono Warden `chrono_warden` | hourglass tower shield | 1.1 | war banner |
| humanoid | Lyra, Chronarch Weaver (legendary) `chrono_chronarch_weaver` | harp-loom of light strings floating at her side | 1.15 | halo |
| humanoid | NYX-0, Chrono Valkyrie (legendary) `chrono_sovereign_valkyrie` | radial fan of clock-hand vanes | 1.2 | cloak and crown |
| humanoid | Paradox Duelist `chrono_paradox_blade` | twin rapiers in high-low guard + half-cape | 1.0 | crest |
| humanoid | Paradox Marksman `chrono_sniper` | over-under paradox rifle with an hourglass scope | 1.0 | war banner |
| humanoid | Phase Stalker `phase_stalker` | tattered phase-cloak + reversed forearm blades | 0.95 | crest |
| humanoid | Slipstream Weaver `chrono_rift_weaver` | streaming slipstream ribbons | 1.0 | halo |
| humanoid | Temporal Assassin `temporal_executioner` | guillotine cleaver as tall as its body | 0.95 | crest |
| humanoid | Vexia, The Chrono-Weaver (commander) `commander_vexia` | clock-hand war-scythe 1.4H | 1.15 | cloak and crown |
| structure | Chrono Beacon `rift_obelisk` | open-frame obelisk with a hanging pendulum blade | 1.15 | finial |
| structure | Dilation Spire `chrono_dilation_spire` | stacked clock-dial discs | 1.2 | finial |

## Forge: the star-forgers (plus the Scrapyard) (21)

Smiths, gilded knights and colossi. The Scrapyard units share the palette in salvaged dress.

- **Shape language:** Heavy, squat and blocky: anvils, hammers, four-point stars, riveted plates, furnace mouths.
- **Motifs:** Four-point stars, anvils, crucibles, bellows, smokestacks, rivets, molten seams.
- **Palette use:** Armor bronze #8a5a3c; Plate blackened iron #6a6460; Trim gold #f0b440; Cloth oxblood #7a2e1e; Gunmetal #3e3a3a; Gold #e0b040 gilding.
- **Emissive:** Forge orange #ff8a2a for stars and eyes; Lava #ff7a1a for molten metal.
- **Silhouette families:** scrap (4); smiths (4); colossi (3); star knights (3); forge structures (3); foundry brutes (1); drones (1); walker engines (1); duelists (1).
- **Note:** Scrapyard sub-group (Scrap Juggernaut, Scrapyard Brawler, Automated Scrap Turret, Scrapyard Sovereign): rust-bronze salvage plates, hazard stripes (gold alternating with ink #0c0a14), tarp and rebar. A palette of its own is an open question.

| Base | Unit | Hook | Scale | ★★★ crown |
|---|---|---|---|---|
| humanoid | Aurelion, The Starforged (legendary) `forge_solar_titan` | sunburst ray-crest + star-cut greatsword | 1.2 | cloak and crown |
| humanoid | Cinder Artificer `forge_cinder_artificer` | twin pepperbox salvo gauntlets | 0.95 | war banner |
| humanoid | Crucible Engineer `forge_crucible_engineer` | back crane arm holding an anvil overhead | 1.2 | star crown |
| humanoid | Forge Colossus (boss) `forge_colossus` | crucible-furnace chest + smokestack crown | 2.2 | none (boss) |
| humanoid | Gilded Paragon `forge_bastion_knight` | 8-point star-shaped shield | 1.15 | war banner |
| humanoid | Hyperion, Star-Titan (legendary) `forge_hyperion_dreadnought` | meteor flail | 1.45 | cloak and crown |
| humanoid | Scrap Juggernaut `neutral_scrap_golem` | bulldozer-blade arm | 1.4 | war banner |
| humanoid | Scrapyard Brawler `neutral_scrap_brawler` | oversized hydraulic piston fist | 1.05 | crest |
| humanoid | Slag Juggernaut (enemy) `slag_juggernaut` | foundry ladle polearm brimming with molten metal | 1.35 | war banner (not drawn) |
| humanoid | Solarius, The Astral Forgemaster (commander) `commander_solarius` | star-inlaid forge hammer 1.2H | 1.15 | cloak and crown |
| humanoid | Sovereign Colossus `forge_colossus_construct` | star core blazing behind a radial chest grille | 1.5 | star crown |
| humanoid | Starforged Praetorian (enemy) `enemy_starforged_praetorian` | curved scutum + transverse crest | 1.15 | war banner (not drawn) |
| humanoid | Starlight Artificer `forge_anvil_smith` | furnace backpack with a flue curving over the head | 0.95 | star crown |
| humanoid | Sunblade Duelist `forge_sunblade_duelist` | crescent sun-sabre | 1.0 | crest |
| spider walker | Helios Star-Lance `forge_star_cannon` | walking telescope cannon | 1.2 | war banner |
| spider walker | Scrapyard Sovereign (boss) `boss_scrapyard_sovereign` | junk spider mount ridden by a scrap king | 2.0 | none (boss) |
| floating radial | Crucible Drone `forge_ember_drone` | hovering crucible with dangling tong claws | 0.6 | star crown |
| structure | Astral Foundry `forge_world_anvil` | giant anvil under a hovering star | 1.2 | finial |
| structure | Automated Scrap Turret (enemy) `enemy_scrap_turret` | junk rotary gun on a rusted tripod | 0.75 | finial (not drawn) |
| structure | Foundry Bellows Banner `forge_anvil_foundry_banner` | giant accordion bellows on a furnace | 1.2 | finial |
| structure | Starlight Conduit `forge_starlight_beacon` | lighthouse with a four-point star lens | 1.3 | finial |

## Eclipse: the solar-umbral channelers (14)

Robed channelers and their knights, each carrying both a sun glow and a moon glow.

- **Shape language:** Discs, crescents and rays. Tall, slender robed figures; radial fans; split gold-and-violet halves.
- **Motifs:** Sun discs, black moons, crescents, coronas, censers, war-fans, sundials, prisms.
- **Palette use:** Armor violet #5e4a8e; Plate ivory #e8d8b0; Trim gold #f0c050; Cloth deep purple #3a1e5a; Gold for solar parts; ink #0c0a14 for black moons.
- **Emissive:** Two glows on every unit: Solar uses Lava #ff7a1a, Umbral uses Energy violet #d47aff.
- **Silhouette families:** channelers (7); eclipse structures (3); eclipse knights (2); wisps (1); umbral beasts (1).

| Base | Unit | Hook | Scale | ★★★ crown |
|---|---|---|---|---|
| humanoid | Dawn Templar `eclipse_dawn_templar` | sunrise-topped standard polearm | 1.2 | corona |
| humanoid | Nyx-Sol, The Twin Eclipse (legendary) `eclipse_astral_oracle` | sun and black-moon discs hovering above the head | 1.2 | cloak and crown |
| humanoid | Selene, The Eclipse Weaver (commander) `commander_selene` | crescent staff cradling a sun disc | 1.15 | corona |
| humanoid | Solar Arcanist `eclipse_pyromancer` | floating open grimoire with burning pages | 1.0 | corona |
| humanoid | Solar Chantress `eclipse_ember_chantress` | twin burning war-fans | 0.95 | corona |
| humanoid | Solstice Channeler `eclipse_sun_acolyte` | sun censer swung on a long chain | 0.95 | corona |
| humanoid | Twin-Phase Archon (boss) `boss_eclipse_archon` | split solar/umbral body + giant eclipse ring | 2.2 | none (boss) |
| humanoid | Umbral Warden `eclipse_moon_sentinel` | crescent-moon tower shield | 1.25 | corona |
| humanoid | Vesper, Aphelion Archon (legendary) `eclipse_aphelion_archon` | twin-crescent horned headdress + spread night cloak | 1.2 | corona |
| quadruped | Penumbra Stalker `eclipse_penumbra_stalker` | crescent blade-fins along the spine + whip tail | 1.0 | extra heads |
| floating radial | Corona Wisp `eclipse_star_moth` | four ragged moth wings around a burning core | 0.65 | extra heads |
| structure | Eclipse Sundial `eclipse_lunar_obelisk` | giant sundial gnomon blade | 1.1 | finial |
| structure | Solstice Prism `eclipse_helios_prism` | floating prism in a gold tripod cradle | 1.1 | finial |
| structure | Twin-Moon Totem `eclipse_twin_moon_totem` | menhir pierced by a crescent window | 1.15 | finial |

## Kinetic: momentum troopers and siege machines (14)

Dash-and-collide troopers, magnets and rams.

- **Shape language:** Wedges and chevrons pointing forward, swept-back fins, thruster bells, pistons. Poses lean into the charge.
- **Motifs:** Chevrons, thrusters, rams, magnets, muzzle brakes, racing stripes in Trim.
- **Palette use:** Armor crimson #a8423e; Plate steel #c8ccd4; Trim orange #ee9a3a stripes; Cloth slate #3a3c48; Gunmetal #484c58.
- **Emissive:** Orange-red #ff6a3a: thruster nozzles, visor slits, chevron lights.
- **Silhouette families:** juggernauts (3); vanguards (2); breachers (2); skirmishers (2); kinetic structures (2); skitters (1); hull beasts (1); gunners (1).

| Base | Unit | Hook | Scale | ★★★ crown |
|---|---|---|---|---|
| humanoid | Grav-Skirmisher `kinetic_grav_lancer` | grav-harpoon launcher with a coiled glowing tether | 0.95 | crest |
| humanoid | Gravity Mag-Lancer `kinetic_gravity_anchor` | giant horseshoe electromagnet arching over the head | 1.25 | crest |
| humanoid | Kinetic Breacher (enemy) `enemy_kinetic_breacher` | two-handed hydraulic battering ram | 1.1 | crest (not drawn) |
| humanoid | Korr-9, The Meteoric (legendary) `kinetic_apex_valkyrie` | four ablative re-entry petals fanned like an opened drop pod | 1.2 | crest |
| humanoid | Recoil Gunner `kinetic_recoil_gunner` | stubby hand-cannon with a giant stacked muzzle brake | 1.0 | war banner |
| humanoid | Siege Juggernaut `kinetic_impact_warden` | shockwave ring generator floating round the torso | 1.35 | crest |
| humanoid | Varek, The Kinetic Vanguard (commander) `commander_varek` | rocket-boosted wedge greatsword | 1.15 | cloak and crown |
| humanoid | Vector Breacher `kinetic_ram_trooper` | wedge ram-prow shield bolted to the leading shoulder | 1.0 | crest |
| humanoid | Vector Interceptor `kinetic_vector_interceptor` | swept delta-wing jet pack with twin afterburners | 1.0 | crest |
| quadruped | Bram-X, Mach-9 Juggernaut (legendary) `kinetic_mach9_juggernaut` | pile-driver horn on a rhino siege-mech | 1.4 | crest |
| insectoid walker | Apex Leviathan (boss) `boss_apex_leviathan` | ship-prow hull-splitter ram | 2.3 | none (boss) |
| insectoid walker | Impulse Skitter `kinetic_thruster_drone` | jet beetle with an oversized rear thruster | 0.55 | crest |
| structure | Repulsor Pylon `kinetic_repulsor_pylon` | three hovering chevron plates stacked over an emitter | 1.0 | finial |
| structure | Slipstream Beacon `kinetic_slipstream_beacon` | striped windsock on a lattice mast | 1.2 | finial |

## Void: rift stalkers and null clergy (8)

Assassins, wraiths and casters of the rift, plus the obsidian and singularity bosses.

- **Shape language:** Inverted and hollow: down-turned crescents, rings with nothing inside, split skulls, faceted black glass. Thin, spiky, faces hidden.
- **Motifs:** Rift tears, black orbs, hollow rings, shards, inverted horns, ribbons.
- **Palette use:** Armor dusk violet #5c4870; Plate lavender grey #8a7a9c; Trim crimson #d0405e; Cloth near-black #2a1e36; Bone #b8a8c8; Skin #b9a6c9; ink #0c0a14 for voids.
- **Emissive:** Hot magenta #ff3a8a.
- **Silhouette families:** rift stalkers (4); obsidian constructs (1); rift beasts (1); null clergy (1); rift structures (1).

| Base | Unit | Hook | Scale | ★★★ crown |
|---|---|---|---|---|
| humanoid | Horizon Wraith (enemy) `horizon_wraith` | legless body ending in a black event-horizon ring | 1.15 | horn crown (not drawn) |
| humanoid | Kuro, Astral Ronin (legendary) `neutral_void_ronin` | wide conical kasa hat + iaido draw | 1.1 | war banner |
| humanoid | Obsidian Warden (boss) `obsidian_warden` | monolithic edict slab + single beam eye | 2.1 | none (boss) |
| humanoid | VEX-9, Neon Phantom (legendary) `vex9_rift_phantom` | twin neon chakrams | 1.1 | horn crown |
| humanoid | Void Assassin (enemy) `void_assassin` | reverse-grip twin kamas with trailing ribbons | 0.95 | horn crown (not drawn) |
| humanoid | Void Inquisitor (enemy) `void_inquisitor` | staff topped by a black orb in a down-turned crescent | 1.1 | horn crown (not drawn) |
| quadruped | Rift Hound (enemy) `rift_hound` | skull split open around a vertical rift maw | 0.8 | extra heads (not drawn) |
| structure | Singularity Core (boss) `singularity_core` | black-hole sphere in gyroscope rings and an accretion disk | 2.4 | none (boss) |

## Neutral: the Breach Legion (5)

Frontier soldiers and their field kit.

- **Shape language:** Boxy, utilitarian military: respirator helmets, ponchos, antennas, pouches, planted tripods.
- **Motifs:** Filter cans, monoeye lenses, antennas, pennants, guidons, sandbags.
- **Palette use:** Armor steel grey #6e7480; Plate khaki #b0aca0; Trim brass #d0a048; Cloth slate #4a5060; Gunmetal #40444c.
- **Emissive:** Pale blue #7ac8ff.
- **Silhouette families:** legionaries (3); legion structures (2).

| Base | Unit | Hook | Scale | ★★★ crown |
|---|---|---|---|---|
| humanoid | Breach Trooper (enemy) `breach_trooper` | piston breaching maul | 1.0 | war banner (not drawn) |
| humanoid | Field Telemetry Tech `neutral_flux_mechanic` | shoulder-perched repair drone + whip antenna | 0.95 | war banner |
| humanoid | Plasma Marksman (enemy) `plasma_marksman` | monoeye helmet + plasma rifle with a heat-sink ring | 1.0 | war banner (not drawn) |
| structure | Gauss Turret `neutral_command_turret` | twin gauss rails on a domed turret | 1.0 | finial |
| structure | Tactician's Guidon `neutral_tactician_standard` | swallow-tailed guidon over a holo-map drum | 1.2 | finial |
