using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>Maps each unit's data-driven <see cref="WeaponVfxKind"/> to its visual weapon profile.</summary>
internal static class WeaponVfxProfiles
{
    /// <summary>The visual profile of <paramref name="unit"/>'s weapon.</summary>
    public static WeaponVfxProfile For(UnitSnapshot unit) => Of(unit.Profile.WeaponVfx);

    /// <summary>The visual profile for <paramref name="kind"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="kind"/> is not a defined weapon VFX kind.</exception>
    public static WeaponVfxProfile Of(WeaponVfxKind kind) => kind switch
    {
        WeaponVfxKind.Hardlight => WeaponVfxProfile.Hardlight,
        WeaponVfxKind.Forge => WeaponVfxProfile.Forge,
        WeaponVfxKind.Eclipse => WeaponVfxProfile.Eclipse,
        WeaponVfxKind.Kinetic => WeaponVfxProfile.Kinetic,
        WeaponVfxKind.OssuaryBio => WeaponVfxProfile.OssuaryBio,
        WeaponVfxKind.BlightBio => WeaponVfxProfile.BlightBio,
        WeaponVfxKind.Chrono => WeaponVfxProfile.Chrono,
        WeaponVfxKind.EnemyBeam => WeaponVfxProfile.EnemyBeam,
        WeaponVfxKind.EnemyNeedle => WeaponVfxProfile.EnemyNeedle,
        WeaponVfxKind.BossBeam => WeaponVfxProfile.BossBeam,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown weapon VFX kind.")
    };
}
