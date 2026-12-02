# Build waves: who builds which units

Every unit is built by one batch agent in its own sandbox, `.claude/worktrees/unitforge-<batch>/` (a copy of this forge).
The coordinator merges each finished batch here by hand, then updates `GUIDE.md` and `reference/`.

Group units so that each batch reuses one rig and one family of parts. A batch builds 4 or 5 units, in its listed order.

## Wave 1 (running, 30 November)

| Batch | Units (roster id) | Status (from each sandbox's `BATCH.md`) |
|---|---|---|
| aegis | `aegis_bulwark`, `aegis_bulwark_bearer`, `aegis_corruptor`, `arc_sentinel`, `commander_vaelis` | 2 done, 3rd in progress |
| bodies | `hardlight_pylon`, `flux_battery`, `bone_drone`, `nanite_wisp` | pylon and battery done; skitterer and polype in progress |
| chrono | `chrono_warden`, `temporal_executioner`, `phase_stalker`, `chrono_vanguard`, `chrono_rift_weaver` | 2 done, stalker and vanguard in progress |
| forge | `forge_anvil_smith`, `forge_bastion_knight`, `forge_cinder_artificer`, `forge_crucible_engineer`, `enemy_starforged_praetorian` | 2 done, 3rd in progress |

Already built here before the waves:
- `wizard` is the Solar Arcanist (`eclipse_pyromancer`);
- `hound` is the Rift Hound (`rift_hound`).

The `skeleton`, `goblin` and `acolyte` designs are new units, not on the roster yet. Mapping them is an open question for
the owner.

## Merging wave 1

1. **Duplicate parts.** Fold each set into one part with options, then repoint the designs:
   - three `Tabard`s (aegis chest-and-skirt with a hex badge; chrono collar-to-hem with optional plates; forge
     waist-hung with a star);
   - two `Tassets` (aegis and chrono);
   - `Strap` (aegis) with `LimbFrame` (chrono);
   - `HexCanopy` (bodies) against the aegis hex plates;
   - `YouthHead` (aegis) against `HumanHead` (forge), which has hair, beard and age options;
   - the limb plates: `Greaves` and `Gauntlets` (aegis), `ShinGuards` (chrono), `LimbPlate` (forge).
2. **Registry.** Merge the `Designs.All` lines. Drop the probes and studies: `poseprobe`, `probe_smith`, `cs_*`, `hs_*`.
3. **Shared files.**
   - `Token.cs`, from bodies: floaters cast their whole body's shadow. Existing units are unchanged, because they all
     have three or more feet.
   - No batch touched any other shared file.
4. **Check the merge before any fix.** Each merged unit must render byte-identical to its batch's final render. Only
   then fix shared code.
5. **Then the `Shape.Lathe` cap bug** (found by chrono). In the quad loop, the guards on triangles `(A,B,C)` and
   `(A,C,D)` are swapped, and `|| true` hides it. So a profile that starts on the axis loses its bottom cap: `Kit.Cyl`
   has no bottom and `Kit.Ball` has no bottom pole.
   - Fix: keep `(A,B,C)` only when `B != C`, and `(A,C,D)` only when `A != D`.
   - Then re-baseline `reference/` and check the diff.
6. **Lessons.** Fold each batch's `BATCH.md` lessons into `GUIDE.md`.

## After wave 1: make the forge compliant before it moves into `tools/`

The repository's architecture tests (`tests/AstralBreach.Architecture.Tests`) scan `tools/`.

Check it this way:
1. Put the merged forge at `tools/AstralBreach.UnitForge` in a scratch worktree of the repository, never the main
   checkout.
2. Run those tests and fix every new violation.

The rules:
- files of at most 400 lines and one type per file;
- methods of at most 40 lines, complexity of at most 15 and at most 7 parameters;
- no static mutable state. This includes `static readonly` arrays: declare constant tables as `IReadOnlyList<T>`.

Known work:
- **`Program.cs`:** one small command class per live mode (`mesh`, `ladder`, `faces`, `scene`, `zoom`, `bones`,
  `clips`). Delete the dead modes (`plans`, `rules`, `proto`, `frames`, `anim`, `measure`, `swatches`, `stats`, the SDF
  portrait default) and everything only they use, such as `Proto` and its mutable `HairColor`.
- **Multi-type files:** split `Arena.cs`, `MeshProto.cs`, `MeshRaster.cs` and `Rig.cs`.
- **The static `UnitBuild.RigCache`:** make `Designs.Ual` a lazily loaded `ISkeleton`. `new UnitBuild(Ual, …)` keeps
  compiling everywhere, and the string constructor goes.

## Wave 2 and later (proposed; ~89 units left)

Bosses are scale 2.0 and above. Each gets a batch slot to itself, late, once the parts library is large.

| Batch | Units | Rigs and parts to reuse |
|---|---|---|
| reef | `commander_ossuary`, `plague_harvester`, `morthos_ossuary_sovereign`, `void_leech`, `ossuary_blight_ravager`, `ossuary_behemoth`, `chitin_reaver`, `ossuary_brood_mother`, `ossuary_acid_stalker`, `blight_spitter`, `ossuary_spore_carrier` | bodies' Insect, Spider and Float rigs; the hound's `BeastRig`; aegis `CoralGrowth` and `SporeChimneys` |
| eclipse | `commander_selene`, `eclipse_sun_acolyte`, `eclipse_moon_sentinel`, `eclipse_dawn_templar`, `eclipse_ember_chantress`, `eclipse_astral_oracle`, `eclipse_aphelion_archon`, `eclipse_penumbra_stalker`, `eclipse_star_moth` | the wizard's sage head, `Robe`, halos and sunbursts; `BeastRig` for the panther |
| kinetic | `commander_varek`, `kinetic_ram_trooper`, `kinetic_grav_lancer`, `kinetic_impact_warden`, `kinetic_apex_valkyrie`, `enemy_kinetic_breacher`, `kinetic_vector_interceptor`, `kinetic_gravity_anchor`, `kinetic_recoil_gunner`, `kinetic_thruster_drone`, `kinetic_mach9_juggernaut` | the aegis plate set; bodies' `InsectRig` for the skitter |
| void and neutral | `void_assassin`, `void_inquisitor`, `horizon_wraith`, `vex9_rift_phantom`, `neutral_void_ronin`, `breach_trooper`, `plasma_marksman`, `neutral_flux_mechanic` | chrono `DeepCowl` and `CyberArm`; forge `HumanHead` |
| structures A | `mana_relay`, `aether_extractor`, `aegis_overdrive_spire`, `aegis_bastion_relay`, `rift_obelisk`, `chrono_dilation_spire`, `eclipse_lunar_obelisk`, `eclipse_twin_moon_totem`, `eclipse_helios_prism`, `neutral_command_turret`, `neutral_tactician_standard` | bodies' `StructureRig`, `StepPlinth`, `PanelledPrism`, `Faceted` and `ProngCradle` |
| structures B | `forge_world_anvil`, `enemy_scrap_turret`, `forge_anvil_foundry_banner`, `forge_starlight_beacon`, `kinetic_repulsor_pylon`, `kinetic_slipstream_beacon`, `soul_furnace`, `ossuary_mire_totem`, `ossuary_brood_hive` | as structures A |
| aegis II | `railgunner`, `seraphina_solar_vanguard`, `flux_siphon`, `arc_conductor`, `aegis_siege_mortar`, `aegis_paladin_mech`, `aegis_arc_dragoon` | the aegis plate set |
| chrono II | `chronos4_temporal_archon`, `commander_vexia`, `chrono_lancer`, `chrono_sniper`, `chrono_sovereign_valkyrie`, `chrono_paradox_blade`, `chrono_chronarch_weaver` | the chrono clockwork set |
| forge II | `slag_juggernaut`, `neutral_scrap_golem`, `commander_solarius`, `forge_colossus_construct`, `forge_solar_titan`, `forge_sunblade_duelist`, `forge_hyperion_dreadnought`, `neutral_scrap_brawler`, `forge_ember_drone`, `forge_star_cannon` | forge smith set; bodies' `SpiderRig` for the star-lance |
| bosses | `boss_eclipse_archon`, `forge_colossus`, `boss_scrapyard_sovereign`, `boss_apex_leviathan`, `obsidian_warden`, `singularity_core` | everything above |

Batches of more than 5 units run as two passes: the agent finishes the first five, the coordinator merges them, and the
agent continues from the merged forge.
