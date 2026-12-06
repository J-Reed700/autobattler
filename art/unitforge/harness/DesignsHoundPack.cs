using System.Numerics;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>The Rift Hound's escalations: an armoured elite burning hotter, and the three-headed champion.</summary>
public static partial class Designs
{
    /// <summary>
    /// Elite and up: the same hound armoured and burning hotter. A spiked iron collar, iron shoulder and haunch barding
    /// trimmed in brass, fire running down the whole spine, and bone spurs at elbow and hock.
    /// </summary>
    private static void HoundBarding(UnitBuild u, bool king)
    {
        float fScale = king ? 1.45f : 1.3f;
        HoundCollar(u, king);
        HoundArmourPlates(u, king);
        for (int k = 0; k < BackFlames.Length; k++)
        {
            float z = 0.12f - (k * 0.085f);
            (float y, float hh) = TorsoAt(z);
            string bone = z > -0.05f ? "spine2" : z > -0.28f ? "spine1" : "pelvis";
            Vector3 at = new(k % 2 == 0 ? 0.015f : -0.015f, y + (hh * (king ? 1.08f : 1f)) - 0.03f, z);
            u.Rigid(bone, Flame(MaterialSlot.Energy, at,
                new Vector3(0, 1f, -0.75f), -Vector3.UnitZ, BackFlames[k] * fScale, 0.034f), Id);
        }
        u.Pair("radius.L", Spike(MaterialSlot.Bone, 0.022f, 0.095f, 5).Moved(Rot(-110)),
            At(0.135f, 0.45f, 0.29f));
        u.Pair("tibia.L", Spike(MaterialSlot.Bone, 0.022f, 0.095f, 5).Moved(Rot(-120)),
            At(0.135f, 0.27f, -0.47f));
    }

    /// <summary>Armoured chest, shoulder and haunch barding plates with brass trim.</summary>
    private static void HoundArmourPlates(UnitBuild u, bool king)
    {
        float g = king ? 1.1f : 1f;
        MaterialSlot trim = king ? MaterialSlot.Trim : MaterialSlot.Armor;
        u.Soft(Shell(MaterialSlot.Armor, [V(0.18f * g, -0.10f), V(0.165f * g, 0.10f)], 0.026f, 165f,
            new(1f, 1.32f), 90f, 14).Moved(Rot(-88f)), At(0, 0.80f, 0.20f), "chest", "spine2");
        u.Soft(Shell(trim, [V(0.186f * g, -0.105f), V(0.182f * g, -0.075f)], 0.02f, 165f,
            new(1f, 1.32f), 90f, 14).Moved(Rot(-88f)), At(0, 0.80f, 0.20f), "chest", "spine2");
        u.Pair("humerus.L", Dome(MaterialSlot.Armor, 0.125f, 0.072f, seg: 12, lip: 0.02f).Moved(Rot(0, 0, -78f)),
            At(0.155f * g, 0.74f, 0.36f));
        u.Pair("humerus.L", Spike(MaterialSlot.Bone, 0.028f, king ? 0.14f : 0.13f, 5)
            .Moved(Rot(-32, 0, king ? -70f : -52f)), At(0.19f * g, 0.80f, 0.36f));
        u.Pair("femur.L", Dome(MaterialSlot.Armor, 0.12f, 0.068f, seg: 12, lip: 0.02f).Moved(Rot(0, 0, -80f)),
            At(0.135f * g, 0.74f, -0.36f));
        if (king)
        {
            u.Pair("femur.L", Spike(MaterialSlot.Bone, 0.026f, 0.145f, 5).Moved(Rot(-130, 0, -45)),
                At(0.175f * g, 0.78f, -0.38f));
        }
    }

    /// <summary>The fire down the spine, shoulder to rump, uneven so it flickers instead of combing.</summary>
    private static float[] BackFlames => [0.14f, 0.21f, 0.12f, 0.24f, 0.15f, 0.20f, 0.11f, 0.17f];

    /// <summary>An iron collar ringing the neck, studded with bone spikes over the top and down both sides.</summary>
    private static void HoundCollar(UnitBuild u, bool king)
    {
        Vector3 axis = Vector3.Normalize(new Vector3(0, 0.06f, 0.1f)), up = Vector3.Cross(axis, Vector3.UnitX);
        Vector3 centre = new(0, 0.95f + (king ? 0.09f : 0f), 0.5f + (king ? 0.06f : 0f));
        Vector3 Ring(float a, float grow) =>
            centre + ((0.134f + grow) * MathF.Cos(a) * Vector3.UnitX) + ((0.152f + grow) * MathF.Sin(a) * up);
        Vector3[] loop = [.. Enumerable.Range(0, 25).Select(k => Ring(MathF.Tau * k / 24, 0))];
        u.Soft(Tube(king ? MaterialSlot.Trim : MaterialSlot.Armor, loop, 0.032f, 6), Id, "neck1", "neck2");
        for (int k = 0; k < 11; k++)
        {
            float a = (-MathF.PI * 0.15f) + (MathF.PI * 1.3f * k / 10);
            if (king && MathF.Abs(a - (MathF.PI * 0.5f)) < 0.5f) continue;
            Vector3 at = Ring(a, 0.02f), out_ = Vector3.Normalize(Ring(a, 1f) - Ring(a, 0f));
            var rot = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, out_));
            u.Soft(Spike(MaterialSlot.Bone, 0.019f, king ? 0.105f : 0.09f, 4).Moved(rot * At(at)),
                Id, "neck1", "neck2");
        }
    }

    /// <summary>How far the champion's middle head stands forward and up so it leads the two flanking heads.</summary>
    private static Vector3 ChampionHeadLift => new(0, 0.34f, 0.04f);

    /// <summary>
    /// Champion: one three-headed hound. The middle head stands high and forward on the body's own neck; the two
    /// flanking heads fan wide and lower on their own necks from the chest, each yawed out and the far one darker.
    /// </summary>
    private static void HoundPack(UnitBuild u)
    {
        var dark = new SurfaceStyle(
            PaletteRamp.Create(Rgb.FromHex("#2c2430"), RampStyle.Material), 0.35f, 12f, false);
        u.Faced(14f).Style(MaterialSlot.Stone, dark);
        var pivot = new Vector3(0, 0.99f, 0.62f);
        (Vector3 Skull, float Yaw, MaterialSlot Hide)[] heads =
        [
            (new(-0.58f, 0.78f, 0.76f), -0.48f, MaterialSlot.Stone),
            (new(0.46f, 0.80f, 0.62f), 0.42f, MaterialSlot.Hide),
        ];
        const float lift = -0.13f, jaw = 0.33f;
        Matrix4x4 hinge = At(0, -0.945f, -0.66f) * Matrix4x4.CreateRotationX(jaw) * At(0, 0.945f, 0.66f);
        foreach (var (skull, yaw, hide) in heads)
        {
            Matrix4x4 place = At(-pivot) * Matrix4x4.CreateRotationX(lift)
                * Matrix4x4.CreateRotationY(yaw) * At(skull);
            var root = new Vector3(skull.X * 0.42f, 0.88f, 0.34f);
            Vector3 back = Vector3.Transform(new Vector3(0, 1.0f, 0.57f), place);
            Vector3[] neck =
            [
                root,
                Vector3.Lerp(root, back, 0.4f) + new Vector3(0, 0.03f, 0),
                Vector3.Lerp(root, back, 0.75f) + new Vector3(0, 0.015f, 0),
                back,
            ];
            u.Soft(Shape.Sweep(hide, neck, [0.125f, 0.105f, 0.095f, 0.088f],
                [0.155f, 0.125f, 0.105f, 0.088f], 12, Vector3.UnitY), Id, "chest", "neck1", "neck2");
            var seat = new Seat("neck2", place);
            u.With(new HoundHead { Seat = seat, JawBone = "neck2", JawPose = hinge, Horns = 1.18f, Hide = hide },
                Faces.Hound() with { Seat = seat });
        }
    }
}
