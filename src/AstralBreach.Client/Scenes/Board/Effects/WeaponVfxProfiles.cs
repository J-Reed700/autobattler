using System.Collections.Frozen;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>
/// The weapon effect profile of every unit in content, by exact unit id. The table lists each unit on purpose, so a
/// new unit has to choose how its attacks look: a client test fails while a content unit is missing from it.
/// </summary>
/// <remarks>
/// A profile assumes the side the unit fights on in content today, which never changes during a battle: units that
/// encounters field fire the enemy beams and needles, or their faction's look, and units the player fields (cards,
/// commanders and what they summon) fire hardlight or their faction's look, never an enemy weapon. A unit that came to
/// fight for the other side would keep the look of its side in content; the client tests check every unit's side.
/// </remarks>
internal static class WeaponVfxProfiles
{
    private static readonly FrozenDictionary<UnitDefId, WeaponVfxProfile> ByUnit = Table(
        (WeaponVfxProfile.Hardlight,
        [
            "commander_vaelis",
            "aegis_bulwark",
            "flux_battery",
            "railgunner",
            "phase_stalker",
            "hardlight_pylon",
            "mana_relay",
            "arc_sentinel",
            "aether_extractor",
            "flux_siphon",
            "aegis_siege_mortar",
            "aegis_paladin_mech",
            "aegis_overdrive_spire",
            "neutral_scrap_golem",
            "neutral_command_turret",
            "aegis_bulwark_bearer",
            "aegis_arc_dragoon",
            "aegis_bastion_relay",
            "neutral_scrap_brawler",
            "neutral_flux_mechanic",
            "neutral_void_ronin",
            "neutral_tactician_standard",
            "neutral_bastion_sentinel",
            "neutral_field_medic",
            "neutral_shred_sapper",
            "neutral_drill_sergeant",
            "neutral_mana_siphon_adept",
            "neutral_siege_ballista",
            "neutral_aether_duelist",
            "neutral_astral_paragon",
            "aegis_bastion_cleric",
            "aegis_solaris_colossus"
        ]),
        (WeaponVfxProfile.Forge,
        [
            "forge_colossus",
            "commander_solarius",
            "forge_colossus_construct",
            "forge_anvil_smith",
            "forge_ember_drone",
            "forge_bastion_knight",
            "forge_star_cannon",
            "forge_world_anvil",
            "forge_solar_titan",
            "enemy_scrap_turret",
            "enemy_starforged_praetorian",
            "boss_scrapyard_sovereign",
            "forge_sunblade_duelist",
            "forge_cinder_artificer",
            "forge_crucible_engineer",
            "forge_hyperion_dreadnought",
            "forge_anvil_foundry_banner",
            "forge_starlight_beacon",
            "enemy_scrap_golem",
            "enemy_scrap_mender_drone",
            "enemy_forge_tesla_pylon",
            "enemy_slag_casting_furnace",
            "enemy_slag_cinder_drone",
            "forge_slag_artificer",
            "forge_starfire_behemoth",
            "boss_sol_maw",
            "mythic_clutch_egg",
            "mythic_ember_whelp",
            "mythic_dragonspawn",
            "mythic_wyrmkin",
            "enemy_ironclad_bulwark",
            "enemy_ironclad_welder",
            "enemy_ironclad_ram",
            "enemy_ironclad_mortar",
            "enemy_ironclad_centurion"
        ]),
        (WeaponVfxProfile.Eclipse,
        [
            "seraphina_solar_vanguard",
            "commander_selene",
            "eclipse_sun_acolyte",
            "eclipse_moon_sentinel",
            "eclipse_star_moth",
            "eclipse_pyromancer",
            "eclipse_lunar_obelisk",
            "eclipse_astral_oracle",
            "boss_eclipse_archon",
            "eclipse_penumbra_stalker",
            "eclipse_dawn_templar",
            "eclipse_ember_chantress",
            "eclipse_aphelion_archon",
            "eclipse_twin_moon_totem",
            "eclipse_helios_prism",
            "enemy_eclipse_dawn_oracle",
            "enemy_eclipse_penumbra_sentinel",
            "eclipse_penumbra_lancer",
            "eclipse_celestial_seraph"
        ]),
        (WeaponVfxProfile.Kinetic,
        [
            "commander_varek",
            "kinetic_ram_trooper",
            "kinetic_grav_lancer",
            "kinetic_impact_warden",
            "kinetic_thruster_drone",
            "kinetic_apex_valkyrie",
            "enemy_kinetic_breacher",
            "boss_apex_leviathan",
            "kinetic_vector_interceptor",
            "kinetic_gravity_anchor",
            "kinetic_recoil_gunner",
            "kinetic_mach9_juggernaut",
            "kinetic_repulsor_pylon",
            "kinetic_slipstream_beacon",
            "enemy_kinetic_mortar",
            "enemy_kinetic_railgun_sniper",
            "boss_kinetic_dreadnought",
            "kinetic_shock_lancer",
            "kinetic_orbital_vanguard"
        ]),
        (WeaponVfxProfile.OssuaryBio,
        [
            "commander_ossuary",
            "chitin_reaver",
            "ossuary_behemoth",
            "soul_furnace",
            "morthos_ossuary_sovereign",
            "ossuary_brood_mother",
            "ossuary_acid_stalker",
            "ossuary_mire_totem",
            "ossuary_spore_carrier",
            "ossuary_blight_ravager",
            "ossuary_brood_hive",
            "enemy_blight_hive_totem",
            "enemy_chitin_scuttler",
            "boss_chitin_brood_queen",
            "ossuary_rot_alchemist",
            "ossuary_plague_tyrant",
            "enemy_brood_spark",
            "enemy_brood_conduit",
            "enemy_brood_mantis",
            "enemy_brood_matron",
            "enemy_brood_overmind"
        ]),
        (WeaponVfxProfile.BlightBio,
        [
            "bone_drone",
            "plague_harvester",
            "blight_spitter",
            "nanite_wisp",
            "void_leech",
            "enemy_blight_spitter",
            "enemy_plague_reaper",
            "boss_malakor",
            "mythic_risen_ghoul",
            "mythic_ritual_acolyte",
            "mythic_blight_cultist",
            "mythic_flesh_abomination",
            "enemy_blight_acolyte",
            "enemy_blight_stalker",
            "enemy_blight_censor",
            "enemy_blight_harbinger",
            "enemy_blight_archon"
        ]),
        (WeaponVfxProfile.Chrono,
        [
            "chrono_warden",
            "vex9_rift_phantom",
            "chronos4_temporal_archon",
            "commander_vexia",
            "temporal_executioner",
            "chrono_lancer",
            "rift_obelisk",
            "chrono_sniper",
            "chrono_vanguard",
            "chrono_rift_weaver",
            "chrono_sovereign_valkyrie",
            "chrono_paradox_blade",
            "chrono_chronarch_weaver",
            "chrono_dilation_spire",
            "enemy_chrono_stasis_weaver",
            "enemy_chrono_temporal_acolyte",
            "enemy_chrono_slip_stalker",
            "chrono_rift_warden",
            "chrono_aeon_sentinel",
            "enemy_vector_skirmisher",
            "enemy_vector_blinker",
            "enemy_vector_lancer",
            "enemy_vector_sniper",
            "enemy_vector_executioner"
        ]),
        (WeaponVfxProfile.EnemyBeam,
        [
            "breach_trooper",
            "plasma_marksman",
            "void_assassin",
            "aegis_corruptor",
            "void_inquisitor",
            "slag_juggernaut",
            "arc_conductor",
            "enemy_aegis_bastion_knight",
            "enemy_hardlight_arc_sentinel",
            "enemy_singularity_bulwark",
            "enemy_horizon_gravity_obelisk",
            "enemy_horizon_rift_weaver",
            "mythic_deep_caller",
            "enemy_null_warden",
            "enemy_null_siphon",
            "enemy_null_inquisitor",
            "nether_eye_watcher",
            "nether_rift_acolyte",
            "nether_shard_sentinel"
        ]),
        (WeaponVfxProfile.EnemyNeedle,
        [
            "rift_hound",
            "horizon_wraith",
            "enemy_swarm_mite",
            "enemy_rift_phantom",
            "enemy_rift_ravager",
            "enemy_horizon_void_wisp",
            "mythic_abyssal_tendril",
            "mythic_tide_spawn",
            "enemy_null_zealot",
            "enemy_null_reaver",
            "nether_void_stalker",
            "nether_maw_hound",
            "nether_abyssal_hulker"
        ]),
        (WeaponVfxProfile.BossBeam,
        [
            "obsidian_warden",
            "singularity_core",
            "boss_void_harvester",
            "boss_charybdis",
            "boss_ocularis_unseen",
            "boss_yogg_vael",
            "boss_khathun_architect"
        ])
    );

    /// <summary>The table's keys: every unit it lists, which the client tests compare with content.</summary>
    public static IEnumerable<UnitDefId> Units => ByUnit.Keys;

    /// <summary>The profile of <paramref name="unit"/>'s weapon.</summary>
    /// <exception cref="KeyNotFoundException">The table doesn't list the unit's definition.</exception>
    public static WeaponVfxProfile For(UnitSnapshot unit) => Of(unit.Profile.DefId);

    /// <exception cref="KeyNotFoundException">The table doesn't list <paramref name="unit"/>.</exception>
    public static WeaponVfxProfile Of(UnitDefId unit) =>
        ByUnit.TryGetValue(unit, out WeaponVfxProfile profile)
            ? profile
            : throw new KeyNotFoundException($"Unit '{unit.Value}' has no weapon effect profile; add it to {nameof(WeaponVfxProfiles)}.");

    /// <summary>A table giving each unit in each of <paramref name="groups"/> its group's profile.</summary>
    /// <exception cref="InvalidOperationException">A unit is listed twice.</exception>
    public static FrozenDictionary<UnitDefId, WeaponVfxProfile> Table(params (WeaponVfxProfile Profile, string[] Units)[] groups)
    {
        var table = new Dictionary<UnitDefId, WeaponVfxProfile>();
        foreach ((WeaponVfxProfile profile, string[] units) in groups)
        {
            foreach (string unit in units)
            {
                if (!table.TryAdd(new UnitDefId(unit), profile))
                {
                    throw new InvalidOperationException($"Unit '{unit}' is listed twice in the weapon effect profiles.");
                }
            }
        }

        return table.ToFrozenDictionary();
    }
}
