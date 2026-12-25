using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Gear;

/// <summary>Helmets, hoods and skulls. Every head is centred on <c>center</c>, facing +Z.</summary>
public static class HeadBuilder
{
    public static void Build(ModelBuilder model, HeadKind kind, Vector3 center, Vector3 radii, uint seed, EyeDetail eyes)
    {
        ArgumentNullException.ThrowIfNull(model);
        switch (kind)
        {
            case HeadKind.Hood: Hood(model, center, radii, eyes); break;
            case HeadKind.Skull: Skull(model, center, radii, eyes); break;
            case HeadKind.Monoeye: Monoeye(model, center, radii); break;
            case HeadKind.Visor:
            case HeadKind.Crested:
            case HeadKind.Horned:
            case HeadKind.Haloed:
            case HeadKind.Crowned:
                Helm(model, kind, center, radii, seed, eyes);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported head kind.");
        }
    }

    private static void Helm(ModelBuilder model, HeadKind kind, Vector3 center, Vector3 radii, uint seed, EyeDetail eyes)
    {
        var s = new SculptBuilder(model, center, Quaternion.Identity).NewGroup();
        s.Ellipsoid(Vector3.Zero, radii, MaterialSlot.Armor)
         .RoundBox(new Vector3(0f, -radii.Y * 0.38f, radii.Z * 0.72f), new Vector3(radii.X * 0.78f, radii.Y * 0.42f, 0.05f), 0.03f, MaterialSlot.Plate)
         .RoundBox(new Vector3(0f, radii.Y * 0.62f, 0f), new Vector3(0.018f, radii.Y * 0.7f, radii.Z * 0.55f), 0.012f, MaterialSlot.Trim);
        Visor(s, radii, (seed >> 3) % 3u, eyes);
        HelmCrown(s, model, kind, center, radii);
    }

    /// <summary>Three visor cuts: a full bar, a T-slit, or twin eye lenses (or a recessed slit when stamped in 2D).</summary>
    private static void Visor(SculptBuilder s, Vector3 radii, uint style, EyeDetail eyes)
    {
        Vector3 face = new(0f, 0.01f, radii.Z * 0.9f);
        if (eyes == EyeDetail.RecessedForStamp)
        {
            s.RoundBox(face, new Vector3(radii.X * 0.70f, 0.024f, 0.028f), 0.01f, MaterialSlot.Abyss);
            return;
        }

        if (eyes != EyeDetail.Sculpted3D)
        {
            throw new ArgumentOutOfRangeException(nameof(eyes), eyes, "Unsupported eye detail.");
        }

        if (style == 0)
        {
            s.RoundBox(face, new Vector3(radii.X * 0.72f, 0.022f, 0.03f), 0.012f, MaterialSlot.Energy);
        }
        else if (style == 1)
        {
            s.RoundBox(face, new Vector3(radii.X * 0.6f, 0.018f, 0.03f), 0.01f, MaterialSlot.Energy)
             .RoundBox(face - new Vector3(0f, radii.Y * 0.3f, 0f), new Vector3(0.016f, radii.Y * 0.35f, 0.03f), 0.008f, MaterialSlot.Energy);
        }
        else
        {
            s.Pair(new EllipsoidShape(new Vector3(0.032f, 0.022f, 0.02f)), face + new Vector3(radii.X * 0.38f, 0f, 0f), MaterialSlot.Energy, Rotations.AboutZ(-15f));
        }
    }

    private static void HelmCrown(SculptBuilder s, ModelBuilder model, HeadKind kind, Vector3 center, Vector3 radii)
    {
        switch (kind)
        {
            case HeadKind.Crested:
                s.TaperedBox(new Vector3(0f, radii.Y + 0.06f, -0.03f), new Vector3(0.022f, 0.12f, radii.Z * 0.95f), 0.4f, 0.012f, MaterialSlot.Trim, Rotations.AboutX(-22f));
                break;
            case HeadKind.Horned:
                s.Pair(new RoundConeShape(Vector3.Zero, new Vector3(0.10f, 0.20f, -0.06f), 0.04f, 0.008f), new Vector3(radii.X * 0.75f, radii.Y * 0.35f, 0f), MaterialSlot.Bone);
                break;
            case HeadKind.Haloed:
                s.Torus(new Vector3(0f, 0.06f, -radii.Z * 1.2f), radii.X * 1.7f, 0.018f, MaterialSlot.Energy, Rotations.AboutX(80f));
                break;
            case HeadKind.Crowned:
                Crown(model, center + new Vector3(0f, radii.Y * 0.8f, 0f), radii.X * 0.85f);
                break;
            case HeadKind.Visor:
                s.Pair(new RoundBoxShape(new Vector3(0.02f, 0.06f, 0.05f), 0.015f), new Vector3(radii.X * 0.95f, 0f, -0.01f), MaterialSlot.Trim);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported helm crown kind.");
        }
    }

    private static void Crown(ModelBuilder model, Vector3 baseCenter, float radius)
    {
        model.Add(new CylinderShape(radius, 0.035f, 0.01f), baseCenter, MaterialSlot.Gold);
        for (int i = 0; i < 5; i++)
        {
            float angle = ((i - 2) * 0.55f) + (MathF.PI * 0.5f);
            var spike = new Vector3(MathF.Cos(angle) * radius * 0.9f, 0.02f, MathF.Sin(angle) * radius * 0.9f);
            float height = i == 2 ? 0.15f : 0.09f;
            model.Add(new RoundConeShape(Vector3.Zero, new Vector3(0f, height, 0f), 0.03f, 0.006f), baseCenter + spike, MaterialSlot.Gold);
        }

        model.Add(new OctahedronShape(new Vector3(0.025f, 0.04f, 0.02f)), baseCenter + new Vector3(0f, 0.04f, radius * 0.98f), MaterialSlot.Energy);
    }

    private static void Hood(ModelBuilder model, Vector3 center, Vector3 radii, EyeDetail eyes)
    {
        var s = new SculptBuilder(model, center, Quaternion.Identity).NewGroup();
        s.Scoped(Vector3.Zero, Quaternion.Identity, g =>
        {
            g.Ellipsoid(new Vector3(0f, 0.02f, -0.02f), radii * 1.25f, MaterialSlot.Cloth)
             .BezierTube(new Vector3(0f, radii.Y * 0.6f, -0.05f), new Vector3(0f, radii.Y * 0.85f, -0.14f), new Vector3(0f, radii.Y * 0.7f, -0.22f), 0.08f, 0.018f, MaterialSlot.Cloth, 0.03f)
             .Carve(new EllipsoidShape(radii * new Vector3(0.75f, 0.85f, 0.7f)), new Vector3(0f, -0.02f, radii.Z), null, 0.02f);
        });
        s.Ellipsoid(new Vector3(0f, -0.02f, -0.02f), radii * 0.82f, MaterialSlot.Gunmetal);
        if (eyes == EyeDetail.Sculpted3D)
        {
            s.Pair(new SphereShape(0.024f), new Vector3(radii.X * 0.35f, 0f, radii.Z * 0.62f), MaterialSlot.Energy);
        }
    }

    private static void Skull(ModelBuilder model, Vector3 center, Vector3 radii, EyeDetail eyes)
    {
        var s = new SculptBuilder(model, center, Quaternion.Identity).NewGroup();
        s.Scoped(Vector3.Zero, Quaternion.Identity, g =>
        {
            g.Ellipsoid(new Vector3(0f, 0.02f, 0f), radii * new Vector3(1.0f, 1.05f, 1.08f), MaterialSlot.Bone)
             .RoundBox(new Vector3(0f, -radii.Y * 0.85f, radii.Z * 0.35f), new Vector3(radii.X * 0.62f, 0.05f, radii.Z * 0.55f), 0.03f, MaterialSlot.Bone, null, 0.02f)
             .Carve(new SphereShape(0.045f), new Vector3(radii.X * 0.42f, -0.005f, radii.Z * 0.92f), null, 0.01f)
             .Carve(new SphereShape(0.045f), new Vector3(-radii.X * 0.42f, -0.005f, radii.Z * 0.92f), null, 0.01f);
        });
        if (eyes == EyeDetail.Sculpted3D)
        {
            s.Pair(new SphereShape(0.02f), new Vector3(radii.X * 0.4f, -0.005f, radii.Z * 0.78f), MaterialSlot.Energy);
        }

        s.Pair(new QuadraticBezierShape(Vector3.Zero, new Vector3(0.03f, 0.09f, -0.06f), new Vector3(0.05f, 0.16f, -0.12f), 0.035f, 0.006f), new Vector3(radii.X * 0.6f, radii.Y * 0.5f, -0.04f), MaterialSlot.Bone);
    }

    /// <summary>Sloped tactical recon helmet: curved dome, angled jaw guard, recessed visor bar and offset optic.</summary>
    private static void Monoeye(ModelBuilder model, Vector3 center, Vector3 radii)
    {
        new SculptBuilder(model, center, Quaternion.Identity)
            .Ellipsoid(Vector3.Zero, radii * new Vector3(0.95f, 0.92f, 1.05f), MaterialSlot.Armor)
            .TaperedBox(new Vector3(0f, -radii.Y * 0.42f, radii.Z * 0.62f), new Vector3(radii.X * 0.72f, radii.Y * 0.34f, radii.Z * 0.38f), 0.72f, 0.025f, MaterialSlot.Plate, Rotations.AboutX(8f))
            .BevelBox(new Vector3(0f, 0.01f, radii.Z * 0.74f), new Vector3(radii.X * 0.72f, radii.Y * 0.20f, 0.045f), 0.015f, MaterialSlot.Gunmetal)
            .Cylinder(new Vector3(radii.X * 0.24f, 0.01f, radii.Z * 0.92f), radii.X * 0.24f, 0.025f, 0.006f, MaterialSlot.Trim, Rotations.AboutX(90f))
            .Sphere(new Vector3(radii.X * 0.24f, 0.01f, radii.Z * 0.95f), radii.X * 0.16f, MaterialSlot.Energy)
            .BevelBox(new Vector3(-radii.X * 0.88f, radii.Y * 0.18f, -0.02f), new Vector3(0.025f, radii.Y * 0.55f, radii.Z * 0.35f), 0.008f, MaterialSlot.Trim, Rotations.AboutX(-14f))
            .Sphere(new Vector3(-radii.X * 0.88f, radii.Y * 0.78f, -0.06f), 0.024f, MaterialSlot.Energy);
    }
}
