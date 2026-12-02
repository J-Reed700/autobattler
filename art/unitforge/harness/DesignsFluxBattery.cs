using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Flux Battery: an Aegis walking capacitor. An upright gunmetal drum ringed by three white bands, with thin dim cyan
/// seams between them under a domed cobalt lid, rides high on four stilt legs that spring from its sides, the front
/// pair splayed wide and the back pair tucked in. A sensor lens looks out of the middle band, and two brass-wound
/// Tesla horns with steel knobs fork up from the lid with a frozen bolt of lightning between them: the brightest thing
/// on the token, so the eye lands there first. Elite widens the drum, swells its caps into gold-rimmed cowl rings and
/// plates the knees; champion raises a white lightning-rod spire between the horns, edged with a gold ridge and
/// encircled by a glowing ring, and the bolt leaps from each horn to the spire's tip.
/// </summary>
public static partial class Designs
{
    private static UnitBuild FluxBattery(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float radius = elite ? 0.33f : 0.29f, front = Faceted.Viewer;
        var legs = new LegPlan([front + 62f, front - 62f, front + 140f, front - 140f],
            Hip: V(radius - 0.01f, 0.97f), Knee: V(0.54f, 1.04f), Ankle: V(0.64f, 0.1f), Toe: V(0.68f, 0f));
        var bolt = new RampStyle(Steps: 6, ShadowDrop: 0.02f, HighlightLift: 0.5f, HueShiftDegrees: 14f,
            ChromaScale: 1.25f);
        var seam = new RampStyle(Steps: 6, ShadowDrop: 0.2f, HighlightLift: 0.04f, HueShiftDegrees: 10f,
            ChromaScale: 1.2f);
        var u = new UnitBuild(new SpiderRig(legs, 0.56f, 1.38f), UnitFaction.Aegis)
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#d8a948"))
            .Style(MaterialSlot.Energy,
                new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#5ff2ff"), bolt), 0f, 1f, true))
            .Style(MaterialSlot.Crystal,
                new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#19c9dc"), seam), 0f, 1f, true))
            .Scaled(tier.Size());
        u.With(
            new CapacitorDrum
            {
                From = 0.56f, To = 1.38f, Radius = radius, Seam = 0.048f, Core = MaterialSlot.Crystal,
                Flare = elite ? 0.07f : 0.02f, Rim = elite ? MaterialSlot.Trim : null,
            },
            new SensorLens
            {
                Centre = (Faceted.Normal(1, front, 0) * (radius + 0.014f)) + new Vector3(0, 0.97f, 0),
                Radius = 0.062f,
            },
            new StiltLegs
            {
                Thigh = 0.055f, Greave = elite ? 0.105f : 0.09f, Joint = 0.07f,
                KneePlate = elite ? MaterialSlot.Trim : null,
            });
        var horns = new TeslaHorns { Root = V(radius - 0.12f, 1.37f), Length = 0.62f, Splay = 28f, Bolt = 0.035f };
        if (tier != Tier.Champion)
        {
            u.With(horns);
            return u;
        }
        var rod = new EmitterCrystal
        {
            Bone = "top", Sides = 6, Facing = front + 30f, From = 1.33f, Height = 0.88f, Radius = 0.14f,
            Girdle = 0.08f, Slot = MaterialSlot.Plate, Ridge = MaterialSlot.Trim, Socket = MaterialSlot.Trim,
        };
        u.With(rod, horns with { Via = new Vector3(0, rod.From + rod.Height, 0), ArcRise = 0.10f });
        u.Rigid("top", Torus.Of(MaterialSlot.Energy, 0.17f, 0.022f, 16, 6),
            At(0f, rod.From + (rod.Height * 0.72f), 0f));
        return u;
    }
}
