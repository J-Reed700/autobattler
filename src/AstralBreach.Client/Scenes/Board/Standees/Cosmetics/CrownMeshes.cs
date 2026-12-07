using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>Builds the six dual-tone 3D crown silhouettes into a crown's spinning pivot.</summary>
internal static class CrownMeshes
{
    public static (Node3D? InnerOrbit, Node3D? OuterOrbit) Build(
        Node3D spinPivot,
        CosmeticStyle style,
        StandardMaterial3D primary,
        StandardMaterial3D secondary)
    {
        switch (style)
        {
            case CosmeticStyle.HaloTorus:
                AddHaloTorus(spinPivot, primary, secondary);
                return (null, null);
            case CosmeticStyle.TriSpire:
                AddTriSpire(spinPivot, primary, secondary);
                return (null, null);
            case CosmeticStyle.EmberCrest:
                AddEmberCrest(spinPivot, primary, secondary);
                return (null, null);
            case CosmeticStyle.CrescentHorns:
                AddCrescentHorns(spinPivot, primary, secondary);
                return (null, null);
            case CosmeticStyle.LaurelArc:
                AddLaurelArc(spinPivot, primary, secondary);
                return (null, null);
            case CosmeticStyle.OrbitDiadem:
                return AddOrbitDiadem(spinPivot, primary, secondary);
            case CosmeticStyle.HexShards or CosmeticStyle.CinderRing or CosmeticStyle.FrostOrbit
                or CosmeticStyle.SporeMotes or CosmeticStyle.CoronaRings or CosmeticStyle.KineticBands
                or CosmeticStyle.BrassBevel or CosmeticStyle.PrismFoil or CosmeticStyle.MoltenRim
                or CosmeticStyle.LunarRim or CosmeticStyle.HazardRim or CosmeticStyle.JadeRim
                or CosmeticStyle.WingPinions or CosmeticStyle.ClockBlades or CosmeticStyle.AnvilShoulders
                or CosmeticStyle.BoneSpines or CosmeticStyle.MoonArcs or CosmeticStyle.JetFins:
                throw new InvalidOperationException($"No crown is drawn in the style '{style}'.");
            default:
                throw new ArgumentOutOfRangeException(nameof(style), style, "Not a cosmetic style.");
        }
    }

    private static void AddHaloTorus(Node3D pivot, StandardMaterial3D primary, StandardMaterial3D secondary)
    {
        pivot.AddChild(new MeshInstance3D
        {
            Mesh = new TorusMesh { InnerRadius = 0.19f, OuterRadius = 0.24f, Rings = 24, RingSegments = 8 },
            MaterialOverride = primary,
            RotationDegrees = new Vector3(14.0f, 0.0f, 10.0f)
        });
        for (int i = 0; i < 4; i++)
        {
            float angle = i * Mathf.Pi * 0.5f;
            pivot.AddChild(new MeshInstance3D
            {
                Mesh = new BoxMesh { Size = new Vector3(0.055f, 0.048f, 0.06f) },
                MaterialOverride = secondary,
                Position = new Vector3(Mathf.Cos(angle) * 0.215f, Mathf.Sin(angle) * 0.038f, Mathf.Sin(angle) * 0.215f),
                RotationDegrees = new Vector3(14.0f, -Mathf.RadToDeg(angle), 10.0f)
            });
        }
    }

    private static void AddTriSpire(Node3D pivot, StandardMaterial3D primary, StandardMaterial3D secondary)
    {
        pivot.AddChild(new MeshInstance3D
        {
            Mesh = new TorusMesh { InnerRadius = 0.15f, OuterRadius = 0.175f, Rings = 20, RingSegments = 6 },
            MaterialOverride = secondary,
            Position = new Vector3(0.0f, -0.04f, 0.0f)
        });
        for (int i = 0; i < 3; i++)
        {
            float angle = Mathf.DegToRad((i - 1) * 32.0f);
            pivot.AddChild(new MeshInstance3D
            {
                Mesh = new PrismMesh { Size = new Vector3(i == 1 ? 0.12f : 0.095f, i == 1 ? 0.34f : 0.23f, 0.08f) },
                MaterialOverride = i == 1 ? primary : secondary,
                Position = new Vector3(Mathf.Sin(angle) * 0.19f, i == 1 ? 0.07f : 0.01f, Mathf.Cos(angle) * 0.04f),
                RotationDegrees = new Vector3(0.0f, 0.0f, (1 - i) * 18.0f)
            });
        }
    }

    private static void AddEmberCrest(Node3D pivot, StandardMaterial3D primary, StandardMaterial3D secondary)
    {
        pivot.AddChild(new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = new Vector3(0.28f, 0.068f, 0.085f) },
            MaterialOverride = primary,
            Position = new Vector3(0.0f, -0.03f, 0.0f)
        });
        ArrayMesh tall = FaceMesh.Create(Bipyramid.Diamond(0.15f, 0.045f));
        ArrayMesh side = FaceMesh.Create(Bipyramid.Diamond(0.11f, 0.038f));
        for (int i = 0; i < 5; i++)
        {
            int offset = i - 2;
            pivot.AddChild(new MeshInstance3D
            {
                Mesh = offset == 0 ? tall : side,
                MaterialOverride = i % 2 == 0 ? primary : secondary,
                Position = new Vector3(offset * 0.075f, 0.08f - (Mathf.Abs(offset) * 0.022f), 0.0f),
                RotationDegrees = new Vector3(0.0f, 0.0f, -offset * 19.0f)
            });
        }
    }

    private static void AddCrescentHorns(Node3D pivot, StandardMaterial3D primary, StandardMaterial3D secondary)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            pivot.AddChild(new MeshInstance3D
            {
                Mesh = new CylinderMesh { TopRadius = 0.032f, BottomRadius = 0.056f, Height = 0.18f, RadialSegments = 8 },
                MaterialOverride = primary,
                Position = new Vector3(side * 0.14f, 0.0f, 0.0f),
                RotationDegrees = new Vector3(0.0f, 0.0f, -side * 42.0f)
            });
            pivot.AddChild(new MeshInstance3D
            {
                Mesh = new CylinderMesh { TopRadius = 0.010f, BottomRadius = 0.032f, Height = 0.18f, RadialSegments = 8 },
                MaterialOverride = primary,
                Position = new Vector3(side * 0.19f, 0.13f, 0.0f),
                RotationDegrees = new Vector3(0.0f, 0.0f, side * 18.0f)
            });
        }

        pivot.AddChild(new MeshInstance3D
        {
            Mesh = new SphereMesh { Radius = 0.068f, Height = 0.136f, RadialSegments = 12, Rings = 6 },
            MaterialOverride = secondary,
            Position = new Vector3(0.0f, 0.11f, 0.0f)
        });
        pivot.AddChild(new MeshInstance3D
        {
            Mesh = new TorusMesh { InnerRadius = 0.095f, OuterRadius = 0.112f, Rings = 18, RingSegments = 6 },
            MaterialOverride = secondary,
            Position = new Vector3(0.0f, 0.11f, 0.0f),
            RotationDegrees = new Vector3(24.0f, 0.0f, 16.0f)
        });
    }

    private static void AddLaurelArc(Node3D pivot, StandardMaterial3D primary, StandardMaterial3D secondary)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 4; i++)
            {
                float t = i / 3.0f;
                pivot.AddChild(new MeshInstance3D
                {
                    Mesh = new BoxMesh { Size = new Vector3(0.095f, 0.034f, 0.022f) },
                    MaterialOverride = i % 2 == 0 ? primary : secondary,
                    Position = new Vector3(side * Mathf.Lerp(0.22f, 0.08f, t), -0.02f + (t * 0.16f), 0.0f),
                    RotationDegrees = new Vector3(0.0f, side * 14.0f, side * (52.0f - (i * 9.0f)))
                });
            }
        }

        pivot.AddChild(new MeshInstance3D
        {
            Mesh = FaceMesh.Create(Bipyramid.Diamond(0.068f, 0.046f)),
            MaterialOverride = secondary,
            Position = new Vector3(0.0f, 0.17f, 0.01f)
        });
    }

    private static (Node3D Inner, Node3D Outer) AddOrbitDiadem(Node3D pivot, StandardMaterial3D primary, StandardMaterial3D secondary)
    {
        var inner = new Node3D { Name = "CrownInnerOrbit", RotationDegrees = new Vector3(24.0f, 0.0f, 16.0f) };
        inner.AddChild(new MeshInstance3D
        {
            Mesh = new TorusMesh { InnerRadius = 0.155f, OuterRadius = 0.190f, Rings = 22, RingSegments = 8 },
            MaterialOverride = primary
        });
        pivot.AddChild(inner);

        var outer = new Node3D { Name = "CrownOuterOrbit", RotationDegrees = new Vector3(-26.0f, 0.0f, -18.0f) };
        outer.AddChild(new MeshInstance3D
        {
            Mesh = new TorusMesh { InnerRadius = 0.215f, OuterRadius = 0.250f, Rings = 24, RingSegments = 8 },
            MaterialOverride = secondary
        });
        pivot.AddChild(outer);

        pivot.AddChild(new MeshInstance3D
        {
            Mesh = FaceMesh.Create(Bipyramid.Diamond(0.105f, 0.062f)),
            MaterialOverride = primary
        });
        return (inner, outer);
    }
}
