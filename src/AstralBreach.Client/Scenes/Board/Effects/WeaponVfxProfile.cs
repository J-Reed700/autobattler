using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>How a unit's attacks and abilities look: their color, whether they fly as darts or stretch as beams, and
/// how their impacts burst.</summary>
internal readonly record struct WeaponVfxProfile(Color PrimaryColor, bool UsesDirectionalBolt, ImpactBurstStyle ImpactBurstStyle)
{
    /// <summary>The steel-blue hardlight beam most player units fire.</summary>
    public static readonly WeaponVfxProfile Hardlight = new(AstralPalette.PlayerAccent, UsesDirectionalBolt: false, ImpactBurstStyle.Starburst);

    public static readonly WeaponVfxProfile Forge = new(AstralPalette.ForgeMoltenGold, UsesDirectionalBolt: false, ImpactBurstStyle.Starburst);

    public static readonly WeaponVfxProfile Eclipse = new(AstralPalette.EclipseViolet, UsesDirectionalBolt: false, ImpactBurstStyle.Starburst);

    public static readonly WeaponVfxProfile Kinetic = new(AstralPalette.KineticCrimson, UsesDirectionalBolt: true, ImpactBurstStyle.Starburst);

    public static readonly WeaponVfxProfile OssuaryBio = new(AstralPalette.ReefOrchid, UsesDirectionalBolt: true, ImpactBurstStyle.SporeBurst);

    public static readonly WeaponVfxProfile BlightBio = new(BoardPalette.BioLime, UsesDirectionalBolt: true, ImpactBurstStyle.SporeBurst);

    public static readonly WeaponVfxProfile Chrono = new(AstralPalette.ChronoEmerald, UsesDirectionalBolt: false, ImpactBurstStyle.Starburst);

    public static readonly WeaponVfxProfile EnemyBeam = new(AstralPalette.EnemyAccent, UsesDirectionalBolt: false, ImpactBurstStyle.Starburst);

    /// <summary>The needle bolts of enemy swarms and hunters.</summary>
    public static readonly WeaponVfxProfile EnemyNeedle = new(AstralPalette.EnemyAccent, UsesDirectionalBolt: true, ImpactBurstStyle.Starburst);

    public static readonly WeaponVfxProfile BossBeam = new(AstralPalette.BossAccent, UsesDirectionalBolt: false, ImpactBurstStyle.Starburst);

    /// <summary>Whether impacts burst as bioluminescent spores, which also tints the damage they deal.</summary>
    public bool IsBio => ImpactBurstStyle == ImpactBurstStyle.SporeBurst;
}
