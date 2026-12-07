using System.Collections.Frozen;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects;

public sealed class WeaponVfxProfilesTests
{
    [Fact]
    public void EveryContentUnitHasAProfile()
    {
        HashSet<UnitDefId> profiled = [.. WeaponVfxProfiles.Units];

        string[] missing = [.. ShippedContent.Catalog.Units.Keys.Where(id => !profiled.Contains(id)).Select(id => id.Value).Order()];

        Assert.True(missing.Length == 0, $"Add a weapon effect profile to {nameof(WeaponVfxProfiles)} for: {string.Join(", ", missing)}");
    }

    [Fact]
    public void EveryProfiledUnitIsInContent()
    {
        IReadOnlyCollection<UnitDefId> content = [.. ShippedContent.Catalog.Units.Keys];

        string[] stale = [.. WeaponVfxProfiles.Units.Where(id => !content.Contains(id)).Select(id => id.Value).Order()];

        Assert.True(stale.Length == 0, $"{nameof(WeaponVfxProfiles)} lists units content no longer has: {string.Join(", ", stale)}");
    }

    [Fact]
    public void EachCommanderFiresItsFactionsWeapon()
    {
        Assert.Equal(WeaponVfxProfile.Hardlight, Of("commander_vaelis"));
        Assert.Equal(WeaponVfxProfile.Forge, Of("commander_solarius"));
        Assert.Equal(WeaponVfxProfile.Eclipse, Of("commander_selene"));
        Assert.Equal(WeaponVfxProfile.Kinetic, Of("commander_varek"));
        Assert.Equal(WeaponVfxProfile.OssuaryBio, Of("commander_ossuary"));
    }

    [Fact]
    public void EnemiesFireBeamsOrNeedlesAndBossesTheirOwnBeam()
    {
        Assert.Equal(WeaponVfxProfile.EnemyBeam, Of("breach_trooper"));
        Assert.Equal(WeaponVfxProfile.EnemyNeedle, Of("rift_hound"));
        Assert.Equal(WeaponVfxProfile.BossBeam, Of("obsidian_warden"));
    }

    [Fact]
    public void TheBoneDroneFiresBlightAndTheChronoWardenFiresChrono()
    {
        Assert.Equal(WeaponVfxProfile.BlightBio, Of("bone_drone"));
        Assert.Equal(WeaponVfxProfile.Chrono, Of("chrono_warden"));
    }

    [Fact]
    public void OnlyBioWeaponsBurstAsSpores()
    {
        Assert.True(WeaponVfxProfile.OssuaryBio.IsBio);
        Assert.True(WeaponVfxProfile.BlightBio.IsBio);
        Assert.False(WeaponVfxProfile.Hardlight.IsBio);
        Assert.False(WeaponVfxProfile.Kinetic.IsBio);
    }

    [Fact]
    public void EveryContentUnitFightsOnOneSide()
    {
        JsonContentCatalog content = ShippedContent.Catalog;
        var sides = new ContentSides(content);

        string[] sideless = [.. content.Units.Keys.Where(unit => !sides.EnemyUnits.Contains(unit) && !sides.PlayerUnits.Contains(unit)).Select(unit => unit.Value).Order()];
        string[] twoSided = [.. sides.EnemyUnits.Intersect(sides.PlayerUnits).Select(unit => unit.Value).Order()];

        Assert.True(sideless.Length == 0, $"No encounter, card, commander or summon fields: {string.Join(", ", sideless)}");
        Assert.True(twoSided.Length == 0, $"{nameof(WeaponVfxProfiles)} assumes one side per unit, but both sides field: {string.Join(", ", twoSided)}");
    }

    [Fact]
    public void UnitsEncountersFieldFireAnEnemyWeaponOrTheirFactionsLook()
    {
        string[] wrong = [.. new ContentSides(ShippedContent.Catalog).EnemyUnits.Where(unit => !FiresAsAnEnemy(unit)).Select(unit => unit.Value).Order()];

        Assert.True(wrong.Length == 0, $"Encounter units with a player weapon: {string.Join(", ", wrong)}");
    }

    [Fact]
    public void UnitsThePlayerFieldsNeverFireAnEnemyWeapon()
    {
        string[] wrong = [.. new ContentSides(ShippedContent.Catalog).PlayerUnits.Where(unit => EnemyWeapons.Contains(Of(unit))).Select(unit => unit.Value).Order()];

        Assert.True(wrong.Length == 0, $"Player units with an enemy weapon: {string.Join(", ", wrong)}");
    }

    [Fact]
    public void AUnitListedTwiceFailsLoudly()
    {
        Assert.Throws<InvalidOperationException>(() => WeaponVfxProfiles.Table(
            (WeaponVfxProfile.Hardlight, ["railgunner"]),
            (WeaponVfxProfile.Forge, ["forge_anvil_smith", "railgunner"])));
    }

    [Fact]
    public void AUnitTheTableDoesNotListFailsLoudly()
    {
        Assert.Throws<KeyNotFoundException>(() => WeaponVfxProfiles.For(TestBattle.Unit(1, Faction.Enemy, new HexCoord(0, 0)).AsDefinition("unit_nobody_defined")));
    }

    private static readonly IReadOnlyList<WeaponVfxProfile> EnemyWeapons = [WeaponVfxProfile.EnemyBeam, WeaponVfxProfile.EnemyNeedle, WeaponVfxProfile.BossBeam];

    // The enemies a faction fields wear its look, as they did when a unit's look came from its traits.
    private static readonly FrozenDictionary<UnitDefId, WeaponVfxProfile> FactionEnemies = new Dictionary<UnitDefId, WeaponVfxProfile>
    {
        [new UnitDefId("boss_apex_leviathan")] = WeaponVfxProfile.Kinetic,
        [new UnitDefId("enemy_kinetic_breacher")] = WeaponVfxProfile.Kinetic,
        [new UnitDefId("boss_eclipse_archon")] = WeaponVfxProfile.Eclipse,
        [new UnitDefId("boss_scrapyard_sovereign")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_scrap_turret")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_starforged_praetorian")] = WeaponVfxProfile.Forge,
        [new UnitDefId("forge_colossus")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_scrap_golem")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_scrap_mender_drone")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_forge_tesla_pylon")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_slag_casting_furnace")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_slag_cinder_drone")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_eclipse_dawn_oracle")] = WeaponVfxProfile.Eclipse,
        [new UnitDefId("enemy_eclipse_penumbra_sentinel")] = WeaponVfxProfile.Eclipse,
        [new UnitDefId("enemy_kinetic_mortar")] = WeaponVfxProfile.Kinetic,
        [new UnitDefId("enemy_kinetic_railgun_sniper")] = WeaponVfxProfile.Kinetic,
        [new UnitDefId("boss_kinetic_dreadnought")] = WeaponVfxProfile.Kinetic,
        [new UnitDefId("enemy_blight_hive_totem")] = WeaponVfxProfile.OssuaryBio,
        [new UnitDefId("enemy_chitin_scuttler")] = WeaponVfxProfile.OssuaryBio,
        [new UnitDefId("boss_chitin_brood_queen")] = WeaponVfxProfile.OssuaryBio,
        [new UnitDefId("enemy_blight_spitter")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("enemy_plague_reaper")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("enemy_chrono_stasis_weaver")] = WeaponVfxProfile.Chrono,
        [new UnitDefId("enemy_chrono_temporal_acolyte")] = WeaponVfxProfile.Chrono,
        [new UnitDefId("enemy_chrono_slip_stalker")] = WeaponVfxProfile.Chrono,
        [new UnitDefId("boss_sol_maw")] = WeaponVfxProfile.Forge,
        [new UnitDefId("mythic_clutch_egg")] = WeaponVfxProfile.Forge,
        [new UnitDefId("mythic_ember_whelp")] = WeaponVfxProfile.Forge,
        [new UnitDefId("mythic_dragonspawn")] = WeaponVfxProfile.Forge,
        [new UnitDefId("mythic_wyrmkin")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_ironclad_bulwark")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_ironclad_welder")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_ironclad_ram")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_ironclad_mortar")] = WeaponVfxProfile.Forge,
        [new UnitDefId("enemy_ironclad_centurion")] = WeaponVfxProfile.Forge,
        [new UnitDefId("boss_malakor")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("mythic_risen_ghoul")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("mythic_ritual_acolyte")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("mythic_blight_cultist")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("mythic_flesh_abomination")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("enemy_blight_acolyte")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("enemy_blight_stalker")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("enemy_blight_censor")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("enemy_blight_harbinger")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("enemy_blight_archon")] = WeaponVfxProfile.BlightBio,
        [new UnitDefId("enemy_vector_skirmisher")] = WeaponVfxProfile.Chrono,
        [new UnitDefId("enemy_vector_blinker")] = WeaponVfxProfile.Chrono,
        [new UnitDefId("enemy_vector_lancer")] = WeaponVfxProfile.Chrono,
        [new UnitDefId("enemy_vector_sniper")] = WeaponVfxProfile.Chrono,
        [new UnitDefId("enemy_vector_executioner")] = WeaponVfxProfile.Chrono,
        [new UnitDefId("enemy_brood_spark")] = WeaponVfxProfile.OssuaryBio,
        [new UnitDefId("enemy_brood_conduit")] = WeaponVfxProfile.OssuaryBio,
        [new UnitDefId("enemy_brood_mantis")] = WeaponVfxProfile.OssuaryBio,
        [new UnitDefId("enemy_brood_matron")] = WeaponVfxProfile.OssuaryBio,
        [new UnitDefId("enemy_brood_overmind")] = WeaponVfxProfile.OssuaryBio,
    }.ToFrozenDictionary();

    private static bool FiresAsAnEnemy(UnitDefId unit) =>
        FactionEnemies.TryGetValue(unit, out WeaponVfxProfile look) ? Of(unit) == look : EnemyWeapons.Contains(Of(unit));

    private static WeaponVfxProfile Of(UnitDefId unit) => WeaponVfxProfiles.Of(unit);

    private static WeaponVfxProfile Of(string unitId) => Of(new UnitDefId(unitId));
}
