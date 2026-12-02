using System.Numerics;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>The Rift Hound's escalations: an armoured elite burning hotter, and the three-headed champion.</summary>
public static partial class Designs
{
    /// <summary>
    /// Elite and up: the same hound armoured and burning hotter. A spiked iron collar, fire running down the whole spine,
    /// and bone spurs at elbow and hock; the elite's own head also grows longer horns (see <see cref="RiftHound"/>).
    /// </summary>
    private static void HoundBarding(UnitBuild u)
    {
        HoundCollar(u);
        for (int k = 0; k < BackFlames.Length; k++)
        {
            float z = 0.12f - (k * 0.085f);
            (float y, float hh) = TorsoAt(z);
            string bone = z > -0.05f ? "spine2" : z > -0.28f ? "spine1" : "pelvis";
            u.Rigid(bone, Flame(MaterialSlot.Energy, new Vector3((k % 2 == 0 ? 0.015f : -0.015f), y + hh - 0.03f, z), new Vector3(0, 1f, -0.75f), -Vector3.UnitZ, BackFlames[k], 0.032f), Id);
        }
        u.Pair("radius.L", Spike(MaterialSlot.Bone, 0.018f, 0.07f, 5).Moved(Rot(-110)), At(0.135f, 0.45f, 0.29f));
        u.Pair("tibia.L", Spike(MaterialSlot.Bone, 0.018f, 0.07f, 5).Moved(Rot(-120)), At(0.135f, 0.27f, -0.47f));
    }

    /// <summary>The fire down the spine, shoulder to rump, uneven so it flickers instead of combing.</summary>
    private static float[] BackFlames => [0.12f, 0.18f, 0.1f, 0.21f, 0.13f, 0.17f, 0.09f, 0.14f];

    /// <summary>An iron collar ringing the neck, studded with bone spikes over the top and down both sides.</summary>
    private static void HoundCollar(UnitBuild u)
    {
        Vector3 axis = Vector3.Normalize(new Vector3(0, 0.06f, 0.1f)), up = Vector3.Cross(axis, Vector3.UnitX), centre = new(0, 0.95f, 0.5f);
        Vector3 Ring(float a, float grow) => centre + ((0.128f + grow) * MathF.Cos(a) * Vector3.UnitX) + ((0.145f + grow) * MathF.Sin(a) * up);
        u.Soft(Tube(MaterialSlot.Armor, Enumerable.Range(0, 25).Select(k => Ring(MathF.Tau * k / 24, 0)).ToArray(), 0.026f, 6), Id, "neck1", "neck2");
        for (int k = 0; k < 11; k++)
        {
            float a = (-MathF.PI * 0.15f) + (MathF.PI * 1.3f * k / 10);
            Vector3 at = Ring(a, 0.018f), out_ = Vector3.Normalize(Ring(a, 1f) - Ring(a, 0f));
            u.Soft(Spike(MaterialSlot.Bone, 0.016f, 0.075f, 4).Moved(Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, out_)) * At(at)), Id, "neck1", "neck2");
        }
    }

    /// <summary>How far the champion's middle head stands forward of and above the standard's, so it leads the two flanking heads.</summary>
    private static Vector3 ChampionHeadLift => new(0, 0.08f, 0.07f);

    /// <summary>
    /// Champion: one three-headed hound. The middle head stands forward and highest on the body's own neck; the two flanking
    /// heads sit lower and back on their own necks fanned from the broad chest, each yawed out and the far one a shade darker.
    /// The champion stands turned 34 degrees toward the viewer so the three heads spread across the picture instead of
    /// stacking in a diagonal.
    /// </summary>
    private static void HoundPack(UnitBuild u)
    {
        u.Faced(34f).Style(MaterialSlot.Stone, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#2c2430"), RampStyle.Material), 0.35f, 12f, false));
        var pivot = new Vector3(0, 0.99f, 0.62f);
        (Vector3 Skull, float Yaw, MaterialSlot Hide)[] heads = [(new(-0.31f, 0.93f, 0.46f), -0.55f, MaterialSlot.Stone), (new(0.29f, 0.97f, 0.46f), 0.5f, MaterialSlot.Hide)];
        // The idle clip lifts the first head's snout and opens its jaw by these, so the extra heads copy them to match it.
        const float lift = -0.13f, jaw = 0.33f;
        Matrix4x4 hinge = At(0, -0.945f, -0.66f) * Matrix4x4.CreateRotationX(jaw) * At(0, 0.945f, 0.66f);
        foreach (var (skull, yaw, hide) in heads)
        {
            Matrix4x4 place = At(-pivot) * Matrix4x4.CreateRotationX(lift) * Matrix4x4.CreateRotationY(yaw) * At(skull);
            var root = new Vector3(skull.X * 0.4f, 0.88f, 0.34f);
            Vector3 back = Vector3.Transform(new Vector3(0, 1.0f, 0.57f), place);
            Vector3[] neck = [root, Vector3.Lerp(root, back, 0.4f) + new Vector3(0, 0.03f, 0), Vector3.Lerp(root, back, 0.75f) + new Vector3(0, 0.015f, 0), back];
            u.Soft(Shape.Sweep(hide, neck, [0.12f, 0.1f, 0.09f, 0.085f], [0.15f, 0.12f, 0.1f, 0.085f], 12, Vector3.UnitY), Id, "chest", "neck1", "neck2");
            var seat = new Seat("neck2", place);
            u.With(new HoundHead { Seat = seat, JawBone = "neck2", JawPose = hinge, Horns = EliteHorns, Hide = hide }, Faces.Hound() with { Seat = seat });
        }
    }
}
