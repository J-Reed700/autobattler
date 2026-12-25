using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects;

public sealed class WeaponVfxProfilesTests
{
    [Fact]
    public void EveryContentUnitStatesAValidWeaponVfxKind()
    {
        string[] missing = [.. ShippedContent.Catalog.Units.Values
            .Where(static u => u.Profile.WeaponVfx is null || !Enum.IsDefined(u.Profile.WeaponVfx.Value))
            .Select(static u => u.Id.Value)
            .Order(StringComparer.Ordinal)];

        Assert.True(missing.Length == 0, $"Units missing valid weaponVfx: {string.Join(", ", missing)}");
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
    public void EveryWeaponVfxKindMapsToAProfileAndUndefinedThrows()
    {
        foreach (WeaponVfxKind kind in Enum.GetValues<WeaponVfxKind>())
        {
            _ = WeaponVfxProfiles.Of(kind);
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => WeaponVfxProfiles.Of((WeaponVfxKind)999));
    }

    [Fact]
    public void UnitsThePlayerFieldsNeverFireAnEnemyWeapon()
    {
        WeaponVfxProfile[] enemyWeapons = [WeaponVfxProfile.EnemyBeam, WeaponVfxProfile.EnemyNeedle, WeaponVfxProfile.BossBeam];
        string[] wrong = [.. new ContentSides(ShippedContent.Catalog).PlayerUnits
            .Where(unit => enemyWeapons.Contains(Of(unit)))
            .Select(static unit => unit.Value)
            .Order(StringComparer.Ordinal)];

        Assert.True(wrong.Length == 0, $"Player units with an enemy weapon: {string.Join(", ", wrong)}");
    }

    private static WeaponVfxProfile Of(UnitDefId unit)
    {
        UnitDefinition definition = ShippedContent.Catalog.GetUnit(unit);
        return WeaponVfxProfiles.Of(definition.Profile.WeaponVfx!.Value);
    }

    private static WeaponVfxProfile Of(string unitId) => Of(new UnitDefId(unitId));
}
