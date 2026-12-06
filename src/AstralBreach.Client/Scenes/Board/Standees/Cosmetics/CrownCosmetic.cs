using AstralBreach.Client.Scenes.Board.Standees.Motion;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>A crown floating over a commander's card, bobbing and turning, in the shape its style names.</summary>
internal sealed class CrownCosmetic
{
    // Where over the standee the crown floats before it bobs: this high, and this far back.
    private const float Height = 1.88f;
    private const float Back = -0.36f;

    // How far the crown bobs and how fast, in radians a second.
    private const float BobHeight = 0.032f;
    private const float BobSpeed = 3.1f;

    // How fast the crown turns, in degrees a second.
    private const float TurnSpeed = 34.0f;

    private readonly Node3D _pivot = new() { Name = "CosmeticCrownPivot", Position = new Vector3(0.0f, Height, Back) };

    /// <summary>Builds a crown of <paramref name="style"/> in <paramref name="paint"/> onto <paramref name="root"/>.</summary>
    public CrownCosmetic(Node3D root, string style, CosmeticPaint paint)
    {
        CrownShape shape = ShapeOf(style);
        root.AddChild(_pivot);
        StandardMaterial3D primary = paint.PrimaryMetal(1.15f);
        StandardMaterial3D secondary = paint.SecondaryMetal(0.95f);
        switch (shape)
        {
            case CrownShape.Spires:
                AddSpires(primary, secondary);
                break;
            case CrownShape.Horns:
                AddHorns(primary, secondary);
                break;
            case CrownShape.Orbits:
                AddOrbits(primary, secondary);
                break;
            case CrownShape.Halo:
                AddHalo(primary);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(style), shape, "Not a crown shape.");
        }
    }

    /// <summary>The shape a crown of <paramref name="style"/> takes. No crown is drawn in any other style, which throws.</summary>
    public static CrownShape ShapeOf(string style) => style switch
    {
        "tri_spire" or "ember_crest" => CrownShape.Spires,
        "crescent_horns" or "laurel_arc" => CrownShape.Horns,
        "orbit_diadem" => CrownShape.Orbits,
        "halo_torus" => CrownShape.Halo,
        _ => throw new InvalidOperationException($"No crown is drawn in the style '{style}'."),
    };

    public void Animate(StandeeBeat beat)
    {
        _pivot.Position = new Vector3(0.0f, Height + (BobHeight * beat.Wave(BobSpeed)), Back);
        _pivot.RotationDegrees = new Vector3(0.0f, beat.Spin(TurnSpeed), 0.0f);
    }

    // The tall middle spire is in the primary color and the two leaning out beside it in the secondary.
    private void AddSpires(StandardMaterial3D primary, StandardMaterial3D secondary)
    {
        for (int i = 0; i < 3; i++)
        {
            float angle = Mathf.DegToRad((i - 1) * 32.0f);
            _pivot.AddChild(new MeshInstance3D
            {
                Mesh = new PrismMesh { Size = new Vector3(0.11f, i == 1 ? 0.28f : 0.21f, 0.08f) },
                MaterialOverride = i == 1 ? primary : secondary,
                Position = new Vector3(Mathf.Sin(angle) * 0.18f, i == 1 ? 0.06f : 0.0f, Mathf.Cos(angle) * 0.05f),
                RotationDegrees = new Vector3(0.0f, 0.0f, (1 - i) * 16.0f)
            });
        }
    }

    // The horns are in the primary color and the bead between them in the secondary.
    private void AddHorns(StandardMaterial3D primary, StandardMaterial3D secondary)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            _pivot.AddChild(new MeshInstance3D
            {
                Mesh = new CylinderMesh { TopRadius = 0.015f, BottomRadius = 0.055f, Height = 0.28f, RadialSegments = 8 },
                MaterialOverride = primary,
                Position = new Vector3(side * 0.20f, 0.05f, 0.0f),
                RotationDegrees = new Vector3(0.0f, 0.0f, -side * 34.0f)
            });
        }

        _pivot.AddChild(new MeshInstance3D
        {
            Mesh = new SphereMesh { Radius = 0.065f, RadialSegments = 12, Rings = 6 },
            MaterialOverride = secondary,
            Position = new Vector3(0.0f, 0.08f, 0.0f)
        });
    }

    // The inner ring is in the primary color and the outer in the secondary.
    private void AddOrbits(StandardMaterial3D primary, StandardMaterial3D secondary)
    {
        for (int r = 0; r < 2; r++)
        {
            _pivot.AddChild(new MeshInstance3D
            {
                Mesh = new TorusMesh { InnerRadius = 0.16f + (r * 0.05f), OuterRadius = 0.195f + (r * 0.05f), Rings = 20, RingSegments = 8 },
                MaterialOverride = r == 0 ? primary : secondary,
                RotationDegrees = new Vector3(r == 0 ? 18.0f : -22.0f, 0.0f, r == 0 ? 12.0f : -14.0f)
            });
        }
    }

    private void AddHalo(StandardMaterial3D primary) =>
        _pivot.AddChild(new MeshInstance3D
        {
            Mesh = new TorusMesh { InnerRadius = 0.18f, OuterRadius = 0.225f, Rings = 20, RingSegments = 8 },
            MaterialOverride = primary,
            RotationDegrees = new Vector3(12.0f, 0.0f, 0.0f)
        });
}
