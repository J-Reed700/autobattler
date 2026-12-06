using System.Collections.Frozen;
using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using UnitForge.Harness;
using static Kit;

/// <summary>Human-authored unit designs: each reads like its brief and is built only from kit parts on the shared rig.</summary>
public static partial class Designs
{
    private static readonly Lazy<ISkeleton> UalSkeleton = new(
        () => new Rig(HarnessPaths.ResolveRigPath("../assets/AnimationLibrary_Godot_Standard.glb")));

    /// <summary>The shared humanoid skeleton, loaded once on first use.</summary>
    public static ISkeleton Ual => UalSkeleton.Value;

    private static readonly FrozenDictionary<string, Func<Tier, UnitBuild>> All =
        new Dictionary<string, Func<Tier, UnitBuild>>(StringComparer.OrdinalIgnoreCase)
        {
        ["probe"] = _ => Probe(),
        ["skeleton"] = MarrowRavager,
        ["eclipse_pyromancer"] = SolarArcanist,
        ["goblin"] = ScrapGoblin,
        ["rift_hound"] = RiftHound,
        ["acolyte"] = HollowAcolyte,
        ["forge_anvil_smith"] = StarlightArtificer,
        ["forge_bastion_knight"] = GildedParagon,
        ["forge_cinder_artificer"] = CinderArtificer,
        ["forge_crucible_engineer"] = CrucibleEngineer,
        ["forge_sunblade_duelist"] = SunbladeDuelist,
        ["slag_juggernaut"] = SlagJuggernaut,
        ["commander_solarius"] = Solarius,
        ["enemy_starforged_praetorian"] = StarforgedPraetorian,
        ["chrono_warden"] = ChronoWarden,
        ["chrono_paradox_blade"] = ParadoxDuelist,
        ["chrono_lancer"] = ChronoLancer,
        ["chrono_sniper"] = ParadoxMarksman,
        ["temporal_executioner"] = TemporalExecutioner,
        ["phase_stalker"] = PhaseStalker,
        ["chrono_vanguard"] = ChronoVanguard,
        ["chrono_rift_weaver"] = SlipstreamWeaver,
        ["aegis_bulwark"] = AegisBulwark,
        ["aegis_bulwark_bearer"] = ShieldBearerInitiate,
        ["aegis_corruptor"] = AegisCorruptor,
        ["arc_sentinel"] = ArcSentinel,
        ["aegis_arc_dragoon"] = ArcDragoon,
        ["railgunner"] = Railgunner,
        ["aegis_siege_mortar"] = SiegeMortar,
        ["commander_vaelis"] = CommanderVaelis,
        ["hardlight_pylon"] = HardlightPylon,
        ["flux_battery"] = FluxBattery,
        ["bone_drone"] = SporeSkitterer,
        ["nanite_wisp"] = LuminescentPolype,
        ["commander_selene"] = Selene,
        ["eclipse_aphelion_archon"] = AphelionArchon,
        ["eclipse_astral_oracle"] = AstralOracle,
        ["neutral_void_ronin"] = VoidRonin,
        ["vex9_rift_phantom"] = Vex9RiftPhantom,
        ["horizon_wraith"] = HorizonWraith,
        ["eclipse_dawn_templar"] = EclipseDawnTemplar,
        ["eclipse_moon_sentinel"] = EclipseMoonSentinel,
        ["eclipse_ember_chantress"] = EclipseEmberChantress,
        ["breach_trooper"] = BreachTrooper,
        ["void_inquisitor"] = VoidInquisitor,
        ["void_leech"] = VoidLeech,
        ["morthos_ossuary_sovereign"] = MorthosOssuarySovereign,
        ["seraphina_solar_vanguard"] = SeraphinaSolarVanguard,
        ["kinetic_grav_lancer"] = GravSkirmisher,
        ["kinetic_gravity_anchor"] = GravityAnchor,
        ["commander_vexia"] = CommanderVexia,
        ["chrono_sovereign_valkyrie"] = SovereignValkyrie,
        ["eclipse_sun_acolyte"] = EclipseSunAcolyte,
        ["plasma_marksman"] = PlasmaMarksman,
        ["void_assassin"] = VoidAssassin,
        ["neutral_flux_mechanic"] = FluxMechanic,
        ["commander_ossuary"] = CommanderOssuary,
        ["plague_harvester"] = PlagueHarvester,
        ["flux_siphon"] = FluxSiphon,
        ["arc_conductor"] = ArcConductor,
        ["neutral_scrap_brawler"] = ScrapyardBrawler,
        ["forge_hyperion_dreadnought"] = HyperionDreadnought,
        ["forge_solar_titan"] = SolarTitan,
        ["kinetic_ram_trooper"] = VectorBreacher,
        ["kinetic_recoil_gunner"] = RecoilGunner,
        ["enemy_kinetic_breacher"] = KineticBreacher,
        ["kinetic_impact_warden"] = SiegeJuggernaut,
        ["kinetic_vector_interceptor"] = VectorInterceptor,
        ["commander_varek"] = CommanderVarek,
        ["kinetic_apex_valkyrie"] = ApexValkyrie,
        ["chrono_chronarch_weaver"] = ChronarchWeaver,
        ["neutral_scrap_golem"] = ScrapJuggernaut,
        ["kinetic_mach9_juggernaut"] = BramXMach9Juggernaut,
        ["chronos4_temporal_archon"] = Chronos4,
        ["eclipse_penumbra_stalker"] = PenumbraStalker,
        ["eclipse_star_moth"] = CoronaWisp,
        ["kinetic_thruster_drone"] = ImpulseSkitter,
        ["enemy_scrap_turret"] = ScrapTurret,
        ["aegis_paladin_mech"] = BastionStrider,
        ["forge_colossus_construct"] = SovereignColossus,
        ["chitin_reaver"] = ChitinReaver,
        ["ossuary_acid_stalker"] = OssuaryAcidStalker,
        ["ossuary_brood_mother"] = ReefMatriarch,
        ["ossuary_spore_carrier"] = SporeSacCarrier,
        ["mana_relay"] = ManaRelay,
        ["aegis_overdrive_spire"] = AegisOverdriveSpire,
        ["ossuary_mire_totem"] = VenomTotem,
        ["neutral_command_turret"] = GaussTurret,
        ["forge_star_cannon"] = StarCannon,
        ["forge_ember_drone"] = CrucibleDrone,
        ["ossuary_blight_ravager"] = OssuaryBlightRavager,
        ["blight_spitter"] = BlightSpitter,
        ["ossuary_behemoth"] = CoralLeviathan,
        ["soul_furnace"] = SoulFurnace,
        ["aether_extractor"] = AetherExtractor,
        ["rift_obelisk"] = RiftObelisk,
        ["forge_world_anvil"] = AstralFoundry,
        ["eclipse_lunar_obelisk"] = EclipseSundial,
        ["forge_anvil_foundry_banner"] = FoundryBellowsBanner,
        ["forge_starlight_beacon"] = StarlightBeacon,
        ["eclipse_twin_moon_totem"] = TwinMoonTotem,
        ["eclipse_helios_prism"] = HeliosPrism,
        ["kinetic_repulsor_pylon"] = RepulsorPylon,
        ["chrono_dilation_spire"] = DilationSpire,
        ["ossuary_brood_hive"] = BroodHive,
        ["singularity_core"] = SingularityCore,
        ["boss_eclipse_archon"] = EclipseArchon,
        ["kinetic_slipstream_beacon"] = SlipstreamBeacon,
        ["aegis_bastion_relay"] = BastionRelay,
        ["neutral_tactician_standard"] = TacticianStandard,
        ["obsidian_warden"] = ObsidianWarden,
        ["forge_colossus"] = ForgeColossus,
        ["boss_scrapyard_sovereign"] = ScrapyardSovereign,
        ["boss_chitin_brood_queen"] = BossChitinBroodQueen,
        ["boss_kinetic_dreadnought"] = BossKineticDreadnought,
        ["boss_void_harvester"] = BossVoidHarvester,
        ["enemy_chitin_scuttler"] = ChitinScuttler,
        ["enemy_swarm_mite"] = SwarmMite,
        ["enemy_scrap_mender_drone"] = ScrapMenderDrone,
        ["enemy_slag_cinder_drone"] = SlagCinderDrone,
        ["enemy_horizon_void_wisp"] = HorizonVoidWisp,
        ["enemy_forge_tesla_pylon"] = ForgeTeslaPylon,
        ["enemy_horizon_gravity_obelisk"] = HorizonGravityObelisk,
        ["enemy_slag_casting_furnace"] = SlagCastingFurnace,
        ["enemy_blight_hive_totem"] = BlightHiveTotem,
        ["enemy_singularity_bulwark"] = SingularityBulwark,
        ["enemy_plague_reaper"] = PlagueReaper,
        ["enemy_rift_ravager"] = RiftRavager,
        ["enemy_blight_spitter"] = EnemyBlightSpitter,
        ["enemy_kinetic_mortar"] = EnemyKineticMortar,
        ["enemy_aegis_bastion_knight"] = AegisBastionKnight,
        ["enemy_hardlight_arc_sentinel"] = HardlightArcSentinel,
        ["enemy_kinetic_railgun_sniper"] = KineticRailgunSniper,
        ["enemy_eclipse_dawn_oracle"] = EclipseDawnOracle,
        ["enemy_chrono_stasis_weaver"] = EnemyChronoStasisWeaver,
        ["enemy_chrono_slip_stalker"] = EnemyChronoSlipStalker,
        ["enemy_chrono_temporal_acolyte"] = EnemyChronoTemporalAcolyte,
        ["enemy_horizon_rift_weaver"] = EnemyHorizonRiftWeaver,
        ["boss_apex_leviathan"] = ApexLeviathan,
        ["enemy_scrap_golem"] = EnemyScrapGolem,
        ["enemy_rift_phantom"] = EnemyRiftPhantom,
        ["enemy_eclipse_penumbra_sentinel"] = EclipsePenumbraSentinel,
        ["boss_sol_maw"] = BossSolMaw,
        ["boss_malakor"] = BossMalakor,
        ["boss_charybdis"] = BossCharybdis,
        ["mythic_clutch_egg"] = MythicClutchEgg,
        ["mythic_ember_whelp"] = MythicEmberWhelp,
        ["mythic_dragonspawn"] = MythicDragonspawn,
        ["mythic_wyrmkin"] = MythicWyrmkin,
        ["mythic_risen_ghoul"] = MythicRisenGhoul,
        ["mythic_ritual_acolyte"] = MythicRitualAcolyte,
        ["mythic_blight_cultist"] = MythicBlightCultist,
        ["mythic_flesh_abomination"] = MythicFleshAbomination,
        ["mythic_abyssal_tendril"] = MythicAbyssalTendril,
        ["mythic_tide_spawn"] = MythicTideSpawn,
        ["mythic_deep_caller"] = MythicDeepCaller,
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    /// <summary>A design by name, optionally escalated ("rift_hound", "rift_hound@elite", "rift_hound@champion").</summary>
    public static UnitBuild Get(string name)
    {
        string[] p = name.Split('@');
        Tier tier = p.Length > 1 ? Enum.Parse<Tier>(p[1], ignoreCase: true) : Tier.Standard;
        return All[p[0]](tier).Ranked(tier);
    }

    private static UnitBuild Probe()
    {
        var u = new UnitBuild(Ual, UnitFaction.Aegis).Body(("M_Main", MaterialSlot.Cloth), ("M_Joints",
            MaterialSlot.Gunmetal));
        u.Rigid("hand.R", Rod(MaterialSlot.Energy, 0.5f),
            Matrix4x4.CreateRotationX(MathF.PI / 2) * u.Rig.Place("hand.R", 0.5f, new(0, 0, 0)));
        u.Rigid("hand.R", Rod(MaterialSlot.Trim, 0.3f), Matrix4x4.CreateRotationZ(MathF.PI / 2) * u.Rig.Place("hand.R",
            0.5f, new(0, 0, 0)));
        return u;
    }
}
