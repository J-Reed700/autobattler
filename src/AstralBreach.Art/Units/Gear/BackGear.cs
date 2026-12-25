using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Gear;

/// <summary>Capes, wings, thrusters, banners, spines and reactors, hung from a point between the shoulder blades.</summary>
public static class BackGear
{
    public static void Build(ModelBuilder model, BackKind kind, Vector3 upperBack, float span)
    {
        ArgumentNullException.ThrowIfNull(model);
        var s = new SculptBuilder(model, upperBack, Quaternion.Identity).NewGroup();
        switch (kind)
        {
            case BackKind.Cape: Cape(s, upperBack.Y, span); break;
            case BackKind.Wings: Wings(s, span); break;
            case BackKind.Thrusters: Thrusters(s); break;
            case BackKind.BannerPole: Banner(s); break;
            case BackKind.Spines: Spines(s); break;
            case BackKind.Reactor: Reactor(s); break;
            case BackKind.None: break;
            default: throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported back gear kind.");
        }
    }

    private static void Cape(SculptBuilder s, float topY, float span)
    {
        float length = topY - 0.12f;
        s.TaperedBox(new Vector3(0f, -length * 0.5f, -0.18f), new Vector3(span * 1.25f, length * 0.5f, 0.025f), 0.5f, 0.02f, MaterialSlot.Cloth, Rotations.AboutX(14f))
         .TaperedBox(new Vector3(0f, -length + 0.05f, -0.37f), new Vector3(span * 1.27f, 0.05f, 0.03f), 1f, 0.015f, MaterialSlot.Trim, Rotations.AboutX(14f))
         .TaperedBox(new Vector3(0f, 0.02f, 0.08f), new Vector3(span * 0.75f, 0.07f, 0.16f), 1.1f, 0.05f, MaterialSlot.Cloth)
         .Pair(new SphereShape(0.04f), new Vector3(span * 0.5f, 0.01f, 0.02f), MaterialSlot.Gold);
    }

    private static void Wings(SculptBuilder s, float span)
    {
        for (int i = 0; i < 4; i++)
        {
            float t = i / 3f;
            var local = new Vector3(0.16f + (t * span * 0.55f), (t * 0.28f) - (t * t * 0.3f), -0.1f - (t * 0.05f));
            var feather = new TaperedBoxShape(new Vector3(0.05f, 0.30f - (t * 0.05f), 0.015f), 0.3f, 0.01f);
            s.Pair(feather, local, i == 3 ? MaterialSlot.Energy : MaterialSlot.Plate, Rotations.Euler(-10f, 18f, 35f + (t * 25f)));
        }

        s.Pair(new RoundConeShape(Vector3.Zero, new Vector3(span * 0.55f, 0.32f, -0.08f), 0.045f, 0.02f), new Vector3(0.08f, 0f, -0.08f), MaterialSlot.Trim);
    }

    private static void Thrusters(SculptBuilder s)
    {
        s.RoundBox(new Vector3(0f, -0.1f, -0.2f), new Vector3(0.16f, 0.15f, 0.08f), 0.04f, MaterialSlot.Gunmetal)
         .Pair(new CylinderShape(0.055f, 0.12f, 0.015f), new Vector3(0.12f, -0.22f, -0.27f), MaterialSlot.Armor, Rotations.AboutX(-20f))
         .Pair(new CylinderShape(0.04f, 0.015f, 0.005f), new Vector3(0.12f, -0.345f, -0.225f), MaterialSlot.Energy, Rotations.AboutX(-20f))
         .Pair(new RoundConeShape(Vector3.Zero, new Vector3(0f, -0.14f, -0.04f), 0.035f, 0.004f), new Vector3(0.12f, -0.38f, -0.215f), MaterialSlot.Energy);
    }

    private static void Banner(SculptBuilder s)
    {
        Vector3 pole = new(0.12f, 0f, -0.2f);
        s.Add(new CapsuleShape(new Vector3(0f, -0.3f, 0f), new Vector3(0f, 0.75f, 0f), 0.018f), pole, MaterialSlot.Gunmetal)
         .RoundBox(pole + new Vector3(0.02f, 0.5f, -0.16f), new Vector3(0.012f, 0.22f, 0.16f), 0.008f, MaterialSlot.Cloth, Rotations.AboutY(30f))
         .Add(new OctahedronShape(new Vector3(0.03f, 0.06f, 0.03f)), pole + new Vector3(0f, 0.82f, 0f), MaterialSlot.Energy);
    }

    private static void Spines(SculptBuilder s)
    {
        for (int i = 0; i < 3; i++)
        {
            var spine = new RoundConeShape(Vector3.Zero, new Vector3(0.10f + (i * 0.04f), 0.26f - (i * 0.05f), -0.16f), 0.04f, 0.006f);
            s.Pair(spine, new Vector3(0.08f + (i * 0.05f), -0.02f - (i * 0.12f), -0.12f), MaterialSlot.Bone);
        }
    }

    private static void Reactor(SculptBuilder s)
    {
        s.Cylinder(new Vector3(0f, -0.08f, -0.2f), 0.11f, 0.15f, 0.03f, MaterialSlot.Gunmetal, Rotations.AboutX(90f))
         .Cylinder(new Vector3(0f, -0.08f, -0.2f), 0.07f, 0.155f, 0.01f, MaterialSlot.Energy, Rotations.AboutX(90f))
         .Pair(new CapsuleShape(Vector3.Zero, new Vector3(0f, 0.24f, 0f), 0.025f), new Vector3(0.13f, -0.06f, -0.22f), MaterialSlot.Gunmetal);
    }
}
