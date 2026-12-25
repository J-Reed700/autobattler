using System.Numerics;
using PixelForge.Sdf;

namespace PixelForge.Celestial;

/// <summary>
/// Celestial bodies as SDF models about a unit sphere at the origin. Modelling them in 3D rather than painting
/// discs is what gives a planet its terminator and lets a ring or an accretion disk pass in front of the body
/// on one side and behind it on the other.
/// </summary>
public static class CelestialModels
{
    public static SdfModel Build(CelestialKind kind)
    {
        var model = new ModelBuilder();
        switch (kind)
        {
            case CelestialKind.BlackHole: BlackHole(model); break;
            case CelestialKind.BurningStar: BurningStar(model); break;
            case CelestialKind.Eclipse: Eclipse(model); break;
            case CelestialKind.TwinMoons: TwinMoons(model); break;
            case CelestialKind.Rift: Rift(model); break;
            case CelestialKind.RingedPlanet: RingedPlanet(model); break;
            default: throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported celestial kind.");
        }

        return model.Build();
    }

    /// <summary>A banded gas giant with a tilted double ring and a small moon.</summary>
    private static void RingedPlanet(ModelBuilder model)
    {
        model.Add(new SphereShape(1f), Vector3.Zero, MaterialSlot.Cloth);
        foreach (float latitude in new[] { -0.42f, 0.18f, 0.5f })
        {
            float radius = MathF.Sqrt(1f - (latitude * latitude));
            model.Add(new TorusShape(radius, 0.05f), new Vector3(0f, latitude, 0f), MaterialSlot.Armor, 0.04f);
        }

        Quaternion tilt = Rotations.Euler(16f, 0f, -18f);
        model.Add(new TorusShape(1.55f, 0.05f), Vector3.Zero, tilt, MaterialSlot.Plate)
             .Add(new TorusShape(1.78f, 0.03f), Vector3.Zero, tilt, MaterialSlot.Trim)
             .Add(new SphereShape(0.16f), new Vector3(1.85f, 0.95f, 0.4f), MaterialSlot.Stone);
    }

    /// <summary>
    /// An event horizon wrapped in a flat accretion disk, plus a photon ring facing the viewer: the
    /// lensed halo that makes a black hole read as one.
    /// </summary>
    private static void BlackHole(ModelBuilder model)
    {
        model.Add(new SphereShape(0.85f), Vector3.Zero, MaterialSlot.Abyss)
             .Add(new TorusShape(0.98f, 0.035f), new Vector3(0f, 0f, -0.2f), Rotations.AboutX(90f), MaterialSlot.Energy);
        Quaternion disk = Rotations.Euler(10f, 0f, -9f);
        float[] radii = [1.22f, 1.44f, 1.66f, 1.9f];
        for (int i = 0; i < radii.Length; i++)
        {
            MaterialSlot band = i % 2 == 0 ? MaterialSlot.Energy : MaterialSlot.Lava;
            model.Add(new TorusShape(radii[i], 0.07f - (i * 0.012f)), Vector3.Zero, disk, band);
        }
    }

    /// <summary>A symmetrical radiant sun ringed by an energy halo and eight evenly spaced solar flare cones.</summary>
    private static void BurningStar(ModelBuilder model)
    {
        model.Add(new SphereShape(1f), Vector3.Zero, MaterialSlot.Lava)
             .Add(new TorusShape(1.18f, 0.042f), Vector3.Zero, Rotations.AboutX(90f), MaterialSlot.Energy);
        for (int i = 0; i < 8; i++)
        {
            float angle = i * 45f * (MathF.PI / 180f);
            var direction = new Vector3(MathF.Cos(angle), MathF.Sin(angle), 0f);
            float tip = i % 2 == 0 ? 1.38f : 1.26f;
            model.Add(new RoundConeShape(direction * 0.96f, direction * tip, 0.08f, 0.015f), Vector3.Zero, MaterialSlot.Lava);
        }
    }

    /// <summary>A black moon in front of a blazing corona whose streamers radiate behind it.</summary>
    private static void Eclipse(ModelBuilder model)
    {
        model.Add(new SphereShape(1f), new Vector3(0f, 0f, 0.4f), MaterialSlot.Abyss)
             .Add(new TorusShape(1.04f, 0.07f), Vector3.Zero, Rotations.AboutX(90f), MaterialSlot.Energy);
        for (int i = 0; i < 8; i++)
        {
            float angle = (i * 45f + 22.5f) * (MathF.PI / 180f);
            var direction = new Vector3(MathF.Cos(angle), MathF.Sin(angle), 0f);
            float length = i % 2 == 0 ? 1.75f : 1.4f;
            model.Add(new RoundConeShape(direction * 1.02f, direction * length, 0.07f, 0.01f), new Vector3(0f, 0f, -0.3f), MaterialSlot.Energy);
        }
    }

    /// <summary>A cratered moon with a smaller companion tucked low beside it.</summary>
    private static void TwinMoons(ModelBuilder model)
    {
        model.Add(new SphereShape(1f), Vector3.Zero, MaterialSlot.Bone);
        Vector3[] craters = [new(-0.35f, 0.4f, 0.85f), new(0.3f, -0.2f, 0.93f), new(-0.1f, -0.55f, 0.83f), new(0.55f, 0.45f, 0.7f)];
        float[] sizes = [0.2f, 0.14f, 0.1f, 0.09f];
        for (int i = 0; i < craters.Length; i++)
        {
            model.Carve(new SphereShape(sizes[i]), craters[i], Quaternion.Identity, 0.04f);
        }

        model.Add(new SphereShape(0.42f), new Vector3(1.55f, -0.75f, 0.6f), MaterialSlot.Stone);
    }

    /// <summary>A jagged vertical tear of light with crystal shards caught in its pull.</summary>
    private static void Rift(ModelBuilder model)
    {
        Vector3[] spine =
        [
            new(0.05f, 1.7f, 0f), new(-0.18f, 1.05f, 0f), new(0.14f, 0.45f, 0f), new(-0.1f, -0.2f, 0f),
            new(0.2f, -0.85f, 0f), new(-0.04f, -1.45f, 0f), new(0.08f, -1.85f, 0f),
        ];
        for (int i = 0; i < spine.Length - 1; i++)
        {
            float girth = 0.05f + (0.11f * (1f - MathF.Abs((i - 2.5f) / 3f)));
            model.Add(new CapsuleShape(spine[i], spine[i + 1], girth), Vector3.Zero, MaterialSlot.Energy, 0.06f);
        }

        Vector3[] shards = [new(-0.8f, 0.9f, 0.2f), new(0.75f, 0.35f, 0.1f), new(-0.6f, -0.7f, 0.3f), new(0.9f, -1.2f, 0f), new(0.55f, 1.35f, -0.2f)];
        for (int i = 0; i < shards.Length; i++)
        {
            float size = 0.09f + (0.03f * (i % 3));
            model.Add(new OctahedronShape(new Vector3(size, size * 1.8f, size)), shards[i], Rotations.Euler(0f, i * 40f, (i * 37f) - 60f), MaterialSlot.Crystal);
        }
    }
}
