using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>A floating fractured obsidian pillar with a glowing rune strip, bobbing gently in place.</summary>
internal sealed class Monolith
{
    private const float BaseRadiusX = 8.1f;
    private const float BaseRadiusZ = 5.6f;

    private readonly StandardMaterial3D _runes;
    private readonly float _angleRad;
    private readonly bool _isLeftSide;
    private readonly float _baseY;
    private readonly float _phase;
    private readonly float _speed;

    private Monolith(Node3D node, StandardMaterial3D runes, float angleRad, bool isLeftSide, float baseY, float phase, float speed)
    {
        Node = node;
        _runes = runes;
        _angleRad = angleRad;
        _isLeftSide = isLeftSide;
        _baseY = baseY;
        _phase = phase;
        _speed = speed;
    }

    public Node3D Node { get; }

    /// <summary>Raises the <paramref name="index"/>th pillar on the perimeter ellipse at <paramref name="angleDeg"/>, scaled by (<paramref name="scaleX"/>, <paramref name="scaleZ"/>).</summary>
    public static Monolith Raise(int index, float angleDeg, Material bodyMaterial, float scaleX, float scaleZ)
    {
        float rad = Mathf.DegToRad(angleDeg);
        float x = Mathf.Cos(rad) * BaseRadiusX * scaleX;
        float z = Mathf.Sin(rad) * BaseRadiusZ * scaleZ;
        float baseY = -0.55f + ((index % 3) * 0.25f);
        float height = 2.2f + ((index % 4) * 0.55f);

        var pillar = new Node3D
        {
            Name = $"Monolith_{index}",
            Position = new Vector3(x, baseY, z),
            RotationDegrees = new Vector3((index % 2 == 0 ? 5.0f : -4.0f), -angleDeg - 90.0f, (index % 3 - 1) * 4.5f)
        };

        pillar.AddChild(new MeshInstance3D
        {
            Mesh = new CylinderMesh
            {
                TopRadius = 0.24f,
                BottomRadius = 0.36f,
                Height = height,
                RadialSegments = 6,
                Rings = 1
            },
            MaterialOverride = bodyMaterial
        });

        StandardMaterial3D runes = AddRunes(pillar, height, x < 0.0f ? AstralPalette.PlayerAccent : AstralPalette.FluxViolet);
        return new Monolith(pillar, runes, rad, x < 0.0f, baseY, index * 0.85f, 1.15f + ((index % 3) * 0.2f));
    }

    /// <summary>Repositions the pillar onto an ellipse scaled by (<paramref name="scaleX"/>, <paramref name="scaleZ"/>) for larger arenas.</summary>
    public void Reframe(float scaleX, float scaleZ)
    {
        Vector3 p = Node.Position;
        p.X = Mathf.Cos(_angleRad) * BaseRadiusX * scaleX;
        p.Z = Mathf.Sin(_angleRad) * BaseRadiusZ * scaleZ;
        Node.Position = p;
    }

    public void Bob(float animTime)
    {
        Vector3 p = Node.Position;
        p.Y = _baseY + (Mathf.Sin((animTime * _speed) + _phase) * 0.18f);
        Node.Position = p;
    }

    /// <summary>Lights the runes in <paramref name="left"/> on the player's side of the board, else in <paramref name="right"/>.</summary>
    public void ShowRunes(Color left, Color right)
    {
        Color runeCol = _isLeftSide ? left : right;
        _runes.AlbedoColor = runeCol.Darkened(0.3f);
        _runes.Emission = runeCol;
    }

    private static StandardMaterial3D AddRunes(Node3D pillar, float height, Color runeCol)
    {
        var runeMat = new StandardMaterial3D
        {
            AlbedoColor = runeCol.Darkened(0.3f),
            EmissionEnabled = true,
            Emission = runeCol,
            EmissionEnergyMultiplier = 0.55f
        };
        pillar.AddChild(new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = new Vector3(0.09f, height * 0.62f, 0.05f) },
            MaterialOverride = runeMat,
            Position = new Vector3(0.0f, 0.08f, 0.28f)
        });
        return runeMat;
    }
}
