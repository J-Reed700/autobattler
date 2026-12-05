using AstralBreach.Client.Scenes.Board.Standees.Motion;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>
/// An aura of motes circling a commander's pedestal in the shape its style names, every other mote in the secondary
/// color and set higher. It turns, and pulses without its unit's phase.
/// </summary>
internal sealed class AuraCosmetic
{
    // How high over the standee's floor the aura circles.
    private const float Height = 0.10f;

    // How many motes circle, and how far out.
    private const int Motes = 6;
    private const float Radius = 0.74f;

    // How fast the aura turns, in degrees a second.
    private const float TurnSpeed = 42.0f;

    // How far the aura pulses, as a share of its width, and how fast, in radians a second.
    private const float Pulse = 0.04f;
    private const float PulseSpeed = 3.2f;

    private readonly Node3D _pivot = new() { Name = "CosmeticAuraPivot", Position = new Vector3(0.0f, Height, 0.0f) };

    /// <summary>Builds an aura of <paramref name="style"/> in <paramref name="paint"/> onto <paramref name="root"/>.</summary>
    public AuraCosmetic(Node3D root, string style, CosmeticPaint paint)
    {
        AuraShape shape = ShapeOf(style);
        root.AddChild(_pivot);
        StandardMaterial3D primary = paint.PrimaryMetal(2.15f);
        StandardMaterial3D secondary = paint.SecondaryMetal(1.95f);
        switch (shape)
        {
            case AuraShape.Shards:
                AddMotes(primary, secondary, Shard);
                break;
            case AuraShape.Orbs:
                AddMotes(primary, secondary, Orb);
                break;
            case AuraShape.BandedOrbs:
                AddMotes(primary, secondary, Orb);
                AddBand(secondary);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(style), shape, "Not an aura shape.");
        }
    }

    /// <summary>The shape an aura of <paramref name="style"/> takes. No aura is drawn in any other style, which throws.</summary>
    public static AuraShape ShapeOf(string style) => style switch
    {
        "frost_orbit" or "hex_shards" => AuraShape.Shards,
        "cinder_ring" or "spore_motes" => AuraShape.Orbs,
        "corona_rings" or "kinetic_bands" => AuraShape.BandedOrbs,
        _ => throw new InvalidOperationException($"No aura is drawn in the style '{style}'."),
    };

    public void Animate(StandeeBeat beat)
    {
        _pivot.RotationDegrees = new Vector3(0.0f, -beat.Spin(TurnSpeed), 0.0f);
        float pulse = 1.0f + (Pulse * Mathf.Sin(beat.Time * PulseSpeed));
        _pivot.Scale = new Vector3(pulse, 1.0f, pulse);
    }

    private static Mesh Shard()
    {
        const float halfHeight = 0.095f;
        const float halfWidth = 0.048f;
        var top = new Vector3(0.0f, halfHeight, 0.0f);
        var bottom = new Vector3(0.0f, -halfHeight, 0.0f);
        Vector3[] ring =
        [
            new Vector3(0.0f, 0.0f, -halfWidth),
            new Vector3(halfWidth, 0.0f, 0.0f),
            new Vector3(0.0f, 0.0f, halfWidth),
            new Vector3(-halfWidth, 0.0f, 0.0f),
        ];

        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        for (int i = 0; i < 4; i++)
        {
            int next = (i + 1) % 4;
            EmitTri(st, top, ring[i], ring[next]);
            EmitTri(st, bottom, ring[next], ring[i]);
        }

        st.GenerateNormals();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, st.CommitToArrays());
        return mesh;
    }

    private static void EmitTri(SurfaceTool st, Vector3 a, Vector3 b, Vector3 c)
    {
        st.AddVertex(a);
        st.AddVertex(b);
        st.AddVertex(c);
    }

    private static Mesh Orb() => new SphereMesh { Radius = 0.055f, RadialSegments = 10, Rings = 6 };

    // Each mote gets a mesh of its own from mesh.
    private void AddMotes(StandardMaterial3D primary, StandardMaterial3D secondary, Func<Mesh> mesh)
    {
        for (int i = 0; i < Motes; i++)
        {
            float angle = (Mathf.Tau * i) / Motes;
            _pivot.AddChild(new MeshInstance3D
            {
                Mesh = mesh(),
                MaterialOverride = (i % 2 == 0) ? primary : secondary,
                Position = new Vector3(Mathf.Cos(angle) * Radius, 0.06f + ((i % 2) * 0.08f), Mathf.Sin(angle) * Radius),
                RotationDegrees = new Vector3(22.0f, Mathf.RadToDeg(angle), 18.0f)
            });
        }
    }

    // The band runs under the circling motes, in the secondary color.
    private void AddBand(StandardMaterial3D secondary) =>
        _pivot.AddChild(new MeshInstance3D
        {
            Mesh = new TorusMesh { InnerRadius = 0.68f, OuterRadius = 0.725f, Rings = 28, RingSegments = 8 },
            MaterialOverride = secondary,
            Position = new Vector3(0.0f, -0.02f, 0.0f)
        });
}
