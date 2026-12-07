namespace AstralBreach.Art.Units.Profile;

/// <summary>
/// The vocabulary that maps unit ids to looks. Unit ids in this game are descriptive ("chrono_sniper",
/// "ossuary_brood_hive"), so the words themselves pick the body, the gear and the faction dress.
/// Order matters: earlier, more specific keywords win.
/// </summary>
internal static class UnitKeywords
{
    public static KeywordTable<UnitFaction> Factions { get; } = new(
    [
        ("aegis", UnitFaction.Aegis), ("vaelis", UnitFaction.Aegis), ("hardlight", UnitFaction.Aegis), ("seraphina", UnitFaction.Aegis),
        ("arc", UnitFaction.Aegis), ("ossuary", UnitFaction.Ossuary), ("morthos", UnitFaction.Ossuary), ("bone", UnitFaction.Ossuary),
        ("blight", UnitFaction.Ossuary), ("chitin", UnitFaction.Ossuary), ("plague", UnitFaction.Ossuary), ("nanite", UnitFaction.Ossuary),
        ("soul", UnitFaction.Ossuary), ("chrono", UnitFaction.Chrono), ("vexia", UnitFaction.Chrono), ("temporal", UnitFaction.Chrono),
        ("phase", UnitFaction.Chrono), ("mana_relay", UnitFaction.Chrono), ("flux", UnitFaction.Chrono), ("forge", UnitFaction.Forge),
        ("solarius", UnitFaction.Forge), ("slag", UnitFaction.Forge), ("scrap", UnitFaction.Forge), ("scrapyard", UnitFaction.Forge), ("starforged", UnitFaction.Forge), ("eclipse", UnitFaction.Eclipse),
        ("selene", UnitFaction.Eclipse), ("kinetic", UnitFaction.Kinetic), ("varek", UnitFaction.Kinetic), ("railgun", UnitFaction.Kinetic), ("railgunner", UnitFaction.Kinetic),
        ("breacher", UnitFaction.Kinetic), ("apex", UnitFaction.Kinetic), ("void", UnitFaction.Void), ("obsidian", UnitFaction.Void),
        ("singularity", UnitFaction.Void), ("horizon", UnitFaction.Void), ("rift", UnitFaction.Void), ("vex9", UnitFaction.Void),
        ("corruptor", UnitFaction.Void), ("aether", UnitFaction.Void),
        ("sol", UnitFaction.Forge), ("clutch", UnitFaction.Forge), ("ember", UnitFaction.Forge), ("dragonspawn", UnitFaction.Forge), ("wyrmkin", UnitFaction.Forge),
        ("malakor", UnitFaction.Ossuary), ("ghoul", UnitFaction.Ossuary), ("ritual", UnitFaction.Ossuary), ("abomination", UnitFaction.Ossuary),
        ("charybdis", UnitFaction.Void), ("abyssal", UnitFaction.Void), ("tide", UnitFaction.Void), ("deep", UnitFaction.Void),
        ("ironclad", UnitFaction.Forge), ("vector", UnitFaction.Chrono), ("brood", UnitFaction.Ossuary), ("null", UnitFaction.Void),
        ("bastion", UnitFaction.Aegis), ("medic", UnitFaction.Aegis), ("sapper", UnitFaction.Forge), ("sergeant", UnitFaction.Kinetic),
        ("adept", UnitFaction.Chrono), ("ballista", UnitFaction.Forge), ("paragon", UnitFaction.Aegis),
        ("nether", UnitFaction.Void), ("ocularis", UnitFaction.Void), ("yogg", UnitFaction.Void), ("khathun", UnitFaction.Void),
    ]);

    public static KeywordTable<StructureKind> Structures { get; } = new(
    [
        ("singularity_core", StructureKind.Core), ("battery", StructureKind.Core), ("turret", StructureKind.Turret), ("star_cannon", StructureKind.Turret),
        ("furnace", StructureKind.Furnace), ("extractor", StructureKind.Furnace), ("siphon", StructureKind.Furnace), ("world_anvil", StructureKind.Anvil),
        ("banner", StructureKind.Banner), ("standard", StructureKind.Banner), ("hive", StructureKind.Hive), ("totem", StructureKind.Totem),
        ("prism", StructureKind.Prism), ("obelisk", StructureKind.Obelisk), ("spire", StructureKind.Obelisk), ("anchor", StructureKind.Obelisk),
        ("beacon", StructureKind.Prism), ("pylon", StructureKind.Pylon), ("relay", StructureKind.Pylon),
    ]);

    public static KeywordTable<BodyPlan> Plans { get; } = new(
    [
        ("behemoth", BodyPlan.Beast), ("leviathan", BodyPlan.Serpent), ("leech", BodyPlan.Serpent), ("drone", BodyPlan.Flyer), ("wisp", BodyPlan.Flyer),
        ("moth", BodyPlan.Flyer), ("spore_carrier", BodyPlan.Flyer), ("chitin", BodyPlan.Insectoid), ("brood_mother", BodyPlan.Insectoid),
        ("spitter", BodyPlan.Insectoid), ("hound", BodyPlan.Beast), ("acid_stalker", BodyPlan.Beast), ("ravager", BodyPlan.Beast),
        ("juggernaut", BodyPlan.Heavy), ("golem", BodyPlan.Heavy), ("colossus", BodyPlan.Heavy),
        ("titan", BodyPlan.Heavy), ("dreadnought", BodyPlan.Heavy), ("mech", BodyPlan.Heavy), ("mortar", BodyPlan.Heavy),
        ("bulwark", BodyPlan.Armoured), ("sovereign", BodyPlan.Armoured), ("obsidian_warden", BodyPlan.Armoured), ("chrono_warden", BodyPlan.Armoured),
        ("brawler", BodyPlan.Armoured), ("impact_warden", BodyPlan.Armoured), ("praetorian", BodyPlan.Armoured),
        ("ballista", BodyPlan.Heavy), ("tyrant", BodyPlan.Heavy), ("centurion", BodyPlan.Heavy), ("harbinger", BodyPlan.Heavy),
        ("overmind", BodyPlan.Heavy), ("mantis", BodyPlan.Insectoid), ("matron", BodyPlan.Insectoid), ("spark", BodyPlan.Flyer),
        ("sergeant", BodyPlan.Armoured), ("paragon", BodyPlan.Armoured), ("aeon", BodyPlan.Armoured), ("orbital", BodyPlan.Armoured),
        ("ram", BodyPlan.Armoured), ("null_warden", BodyPlan.Armoured),
        ("hulker", BodyPlan.Heavy), ("architect", BodyPlan.Armoured), ("yogg", BodyPlan.Beast), ("ocularis", BodyPlan.Flyer),
    ]);

    public static KeywordTable<WeaponKind> Weapons { get; } = new(
    [
        ("vaelis", WeaponKind.Sword), ("commander_ossuary", WeaponKind.Scythe), ("vexia", WeaponKind.Staff), ("solarius", WeaponKind.Hammer),
        ("selene", WeaponKind.Lance), ("varek", WeaponKind.Greatsword), ("railgun", WeaponKind.Railgun), ("railgunner", WeaponKind.Railgun), ("grav_lancer", WeaponKind.Lance), ("sniper", WeaponKind.Railgun), ("marksman", WeaponKind.Rifle),
        ("recoil_gunner", WeaponKind.Rifle), ("rift_hound", WeaponKind.Claws), ("mortar", WeaponKind.ShoulderCannon), ("cannon", WeaponKind.ShoulderCannon),
        ("dreadnought", WeaponKind.ShoulderCannon), ("trooper", WeaponKind.Carbine), ("breacher", WeaponKind.Carbine), ("interceptor", WeaponKind.Carbine),
        ("executioner", WeaponKind.Greatsword), ("sunblade", WeaponKind.Greatsword), ("lancer", WeaponKind.Lance), ("lance", WeaponKind.Lance),
        ("valkyrie", WeaponKind.Lance), ("dragoon", WeaponKind.Lance), ("vanguard", WeaponKind.Lance), ("blade", WeaponKind.Sword),
        ("duelist", WeaponKind.Sword), ("ronin", WeaponKind.Sword), ("templar", WeaponKind.Sword), ("knight", WeaponKind.Sword),
        ("paladin", WeaponKind.Sword), ("assassin", WeaponKind.TwinBlades), ("stalker", WeaponKind.TwinBlades), ("phantom", WeaponKind.TwinBlades),
        ("wraith", WeaponKind.TwinBlades), ("harvester", WeaponKind.Scythe), ("reaper", WeaponKind.Scythe), ("smith", WeaponKind.Hammer),
        ("artificer", WeaponKind.Hammer), ("engineer", WeaponKind.Hammer), ("mechanic", WeaponKind.Hammer), ("brawler", WeaponKind.Gauntlets),
        ("impact", WeaponKind.Gauntlets), ("ram", WeaponKind.Gauntlets), ("golem", WeaponKind.Gauntlets), ("juggernaut", WeaponKind.Gauntlets),
        ("colossus", WeaponKind.Gauntlets), ("titan", WeaponKind.Hammer), ("sovereign", WeaponKind.Gauntlets), ("bulwark", WeaponKind.Gauntlets),
        ("warden", WeaponKind.Gauntlets), ("praetorian", WeaponKind.Lance), ("oracle", WeaponKind.Staff), ("weaver", WeaponKind.Staff),
        ("acolyte", WeaponKind.Staff), ("chantress", WeaponKind.Staff), ("pyromancer", WeaponKind.Staff), ("archon", WeaponKind.Staff),
        ("inquisitor", WeaponKind.Staff), ("tactician", WeaponKind.Staff), ("corruptor", WeaponKind.Staff), ("conductor", WeaponKind.Staff),
        ("sentinel", WeaponKind.Staff), ("harvest", WeaponKind.Scythe), ("mech", WeaponKind.Sword),
        ("medic", WeaponKind.Staff), ("sapper", WeaponKind.Hammer), ("sergeant", WeaponKind.Sword), ("adept", WeaponKind.Staff),
        ("ballista", WeaponKind.ShoulderCannon), ("paragon", WeaponKind.Greatsword), ("cleric", WeaponKind.Staff), ("alchemist", WeaponKind.Staff),
        ("tyrant", WeaponKind.Greatsword), ("seraph", WeaponKind.Staff), ("welder", WeaponKind.Hammer), ("centurion", WeaponKind.Greatsword),
        ("censor", WeaponKind.Staff), ("harbinger", WeaponKind.Scythe), ("blinker", WeaponKind.TwinBlades), ("conduit", WeaponKind.Staff),
        ("mantis", WeaponKind.Claws), ("overmind", WeaponKind.Staff), ("zealot", WeaponKind.TwinBlades), ("reaver", WeaponKind.Scythe),
        ("watcher", WeaponKind.Staff), ("hulker", WeaponKind.Gauntlets), ("architect", WeaponKind.Staff),
    ]);

    public static KeywordTable<OffHandKind> OffHands { get; } = new(
    [
        ("vaelis", OffHandKind.EnergyBarrier), ("vexia", OffHandKind.Orb), ("bulwark_bearer", OffHandKind.Shield), ("bastion", OffHandKind.Shield), ("templar", OffHandKind.Shield), ("paladin", OffHandKind.Shield),
        ("knight", OffHandKind.Shield), ("praetorian", OffHandKind.Shield), ("moon_sentinel", OffHandKind.Shield), ("arc_sentinel", OffHandKind.EnergyBarrier),
        ("aegis_bulwark", OffHandKind.EnergyBarrier), ("chrono_warden", OffHandKind.EnergyBarrier), ("oracle", OffHandKind.Orb), ("weaver", OffHandKind.Orb),
        ("pyromancer", OffHandKind.Orb), ("chantress", OffHandKind.Orb),
        ("medic", OffHandKind.Orb), ("sergeant", OffHandKind.Shield), ("adept", OffHandKind.Orb), ("paragon", OffHandKind.EnergyBarrier),
        ("cleric", OffHandKind.Orb), ("alchemist", OffHandKind.Orb), ("seraph", OffHandKind.Orb), ("centurion", OffHandKind.Shield),
        ("censor", OffHandKind.Orb), ("conduit", OffHandKind.Orb), ("null_warden", OffHandKind.Shield),
    ]);

    public static KeywordTable<HeadKind> Heads { get; } = new(
    [
        ("commander", HeadKind.Crowned), ("sovereign", HeadKind.Crowned), ("archon", HeadKind.Haloed), ("ossuary", HeadKind.Skull),
        ("bone", HeadKind.Skull), ("plague", HeadKind.Skull), ("morthos", HeadKind.Skull), ("void", HeadKind.Hood),
        ("phantom", HeadKind.Hood), ("wraith", HeadKind.Hood), ("assassin", HeadKind.Hood), ("stalker", HeadKind.Hood),
        ("ronin", HeadKind.Hood), ("weaver", HeadKind.Hood), ("eclipse", HeadKind.Haloed), ("solar", HeadKind.Haloed),
        ("oracle", HeadKind.Haloed), ("golem", HeadKind.Monoeye), ("scrap", HeadKind.Monoeye), ("sniper", HeadKind.Monoeye),
        ("marksman", HeadKind.Monoeye), ("aegis", HeadKind.Crested), ("seraphina", HeadKind.Crested), ("forge", HeadKind.Horned), ("starforged", HeadKind.Horned),
        ("kinetic", HeadKind.Visor), ("chrono", HeadKind.Visor),
        ("medic", HeadKind.Visor), ("sapper", HeadKind.Monoeye), ("paragon", HeadKind.Haloed), ("cleric", HeadKind.Haloed),
        ("solaris", HeadKind.Haloed), ("alchemist", HeadKind.Hood), ("tyrant", HeadKind.Crowned), ("aeon", HeadKind.Visor),
        ("penumbra", HeadKind.Hood), ("seraph", HeadKind.Haloed), ("welder", HeadKind.Monoeye), ("centurion", HeadKind.Crested),
        ("censor", HeadKind.Hood), ("harbinger", HeadKind.Skull), ("blinker", HeadKind.Visor), ("overmind", HeadKind.Haloed),
        ("zealot", HeadKind.Hood), ("reaver", HeadKind.Hood),
        ("ocularis", HeadKind.Monoeye), ("watcher", HeadKind.Monoeye), ("architect", HeadKind.Haloed),
    ]);

    public static KeywordTable<BackKind> Backs { get; } = new(
    [
        ("commander", BackKind.Cape), ("valkyrie", BackKind.Wings), ("seraphina", BackKind.Wings), ("archon", BackKind.Wings),
        ("thruster", BackKind.Thrusters), ("interceptor", BackKind.Thrusters), ("kinetic", BackKind.Thrusters), ("dragoon", BackKind.Thrusters),
        ("tactician", BackKind.BannerPole), ("templar", BackKind.Cape), ("ronin", BackKind.Cape), ("inquisitor", BackKind.Cape),
        ("ossuary", BackKind.Spines), ("plague", BackKind.Spines), ("forge", BackKind.Reactor), ("starforged", BackKind.Reactor), ("mech", BackKind.Reactor),
        ("juggernaut", BackKind.Reactor), ("sovereign", BackKind.Cape), ("knight", BackKind.Cape),
        ("sapper", BackKind.Reactor), ("sergeant", BackKind.BannerPole), ("paragon", BackKind.Wings), ("tyrant", BackKind.Spines),
        ("aeon", BackKind.Cape), ("starfire", BackKind.Reactor), ("seraph", BackKind.Wings), ("orbital", BackKind.Thrusters),
        ("welder", BackKind.Reactor), ("centurion", BackKind.Cape), ("harbinger", BackKind.Wings), ("blinker", BackKind.Thrusters),
    ]);

    public static KeywordTable<FlyerRole> FlyerRoles { get; } = new(
    [
        ("moth", FlyerRole.Moth), ("wisp", FlyerRole.Wisp), ("spore", FlyerRole.Sac), ("spark", FlyerRole.Wisp),
    ]);

    public static KeywordTable<InsectRole> InsectRoles { get; } = new(
    [
        ("reaver", InsectRole.Reaver), ("spitter", InsectRole.Spitter), ("brood", InsectRole.Brood),
        ("mantis", InsectRole.Reaver), ("matron", InsectRole.Brood),
    ]);
}
