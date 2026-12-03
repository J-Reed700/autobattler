using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Crucible Drone (`forge_ember_drone`): a hovering Forge drone whose inverted cast-iron crucible bowl with gold trim
/// hovers high enough to expose a blazing molten Lava core and slag drips beneath its rim, framed by three heavy
/// symmetric gunmetal tong-claws dangling cleanly below and four bronze heat vanes around its flanks. Elite swells the
/// hull, adds a stepped iron-and-gold armour collar, broader bronze vanes and forged claw guards; Champion crowns the
/// crucible with a bold upright gold four-point star set into a collared socket on top.
/// </summary>
public static partial class Designs
{
    private static UnitBuild CrucibleDrone(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        const float hover = 0.72f;
        float height = elite ? 0.48f : 0.44f, radius = elite ? 0.34f : 0.3f, apex = hover + height;
        var u = CrucibleStyles(new UnitBuild(new FloatRig(hover, apex, apex + 0.46f), UnitFaction.Forge)
            .Standing("Idle", 0f))
            .Scaled(0.6f * tier.Size())
            .Tilt("body", Faceted.TowardViewer(8f));
        u.With(
            new CrucibleBowl
            {
                Base = hover, Height = height, Radius = radius,
                VaneReach = elite ? 0.22f : 0.17f, VaneHeight = elite ? 0.33f : 0.26f,
                VaneThick = elite ? 0.060f : 0.052f, CoreRadius = elite ? 0.175f : 0.155f,
                Armour = elite ? MaterialSlot.Plate : null,
                ApexCap = tier < Tier.Champion,
            },
            new TongClaws
            {
                Root = hover + 0.04f, Radius = radius * 0.78f, Reach = hover - 0.24f,
                Thickness = elite ? 0.056f : 0.048f, Guards = elite,
            });
        if (tier == Tier.Champion) CrucibleCrown(u, apex);
        return u;
    }

    private static UnitBuild CrucibleStyles(UnitBuild u) => u
        .Style(MaterialSlot.Plate, TwoTone.Of("#6e6864", 0.08f, 0.06f))
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#8a5a3c")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
        .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
        .Style(MaterialSlot.Gunmetal, TwoTone.Of("#4a4548", 0.06f, 0.06f))
        .Style(MaterialSlot.Lava, Ember("#ff7a1a"))
        .Style(MaterialSlot.Energy, Ember("#ff8a2a"))
        .Glow(Rgb.FromHex("#ff8a2a"))
        .Backdropped(Rgb.FromHex("#2a140c"));

    private static void CrucibleCrown(UnitBuild u, float apex)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "crown", new Vector3(0f, apex, 0f));
        u.Rigid("crown", Cyl(MaterialSlot.Gold, 0.105f, 0.08f, 12, 0.012f), At(0f, 0.02f, 0f) * frame);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Gold, 0.26f, 0.058f, 0.32f), At(0f, 0.21f, 0f) * frame);
        u.Rigid("crown", Stars.FourPoint(MaterialSlot.Lava, 0.12f, 0.064f, 0.34f), At(0f, 0.21f, 0.006f) * frame);
    }
}
