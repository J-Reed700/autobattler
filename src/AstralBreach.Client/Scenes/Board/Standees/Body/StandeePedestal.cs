using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Client.Scenes.Board.Standees.Motion;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>
/// The hex pedestal a standee stands on: an obsidian base ringed by a rim glowing in the unit's color, and the golden
/// halo that rings an apex unit's pedestal, pulsing and turning.
/// </summary>
internal sealed class StandeePedestal
{
    // Turned so the hexagonal pedestal lines up with the hex it stands on.
    private const float HexTurn = 30.0f;

    // How much darker the rim's own color is than the glow it gives off.
    private const float RimShade = 0.35f;

    // How far the halo pulses, as a share of its width, how fast in radians a second, and how fast it turns.
    private const float HaloPulse = 0.045f;
    private const float HaloPulseSpeed = 3.8f;
    private const float HaloTurnSpeed = 28.0f;

    private readonly MeshInstance3D _base;
    private readonly MeshInstance3D _rim;
    private readonly MeshInstance3D _contactShadow;
    private readonly StandardMaterial3D _rimMaterial = new()
    {
        AlbedoColor = AstralPalette.PlayerAccent.Darkened(RimShade),
        EmissionEnabled = true,
        Emission = AstralPalette.PlayerAccent,
        EmissionEnergyMultiplier = 1.35f,
        Roughness = 0.3f
    };

    private readonly MeshInstance3D _halo;

    public StandeePedestal(Node3D standee)
    {
        _base = AddBase(standee);
        _rim = AddRim(standee, _rimMaterial);
        _contactShadow = AddContactShadow(standee);
        _halo = AddHalo(standee);
    }

    /// <summary>Makes the base, rim, and contact shadow <paramref name="scale"/> times as wide as built.</summary>
    public void Resize(float scale)
    {
        _base.Scale = new Vector3(scale, 1.0f, scale);
        _rim.Scale = new Vector3(scale, 1.0f, scale);
        _contactShadow.Scale = new Vector3(scale, 1.0f, scale);
    }

    public void Glow(PedestalGlow glow)
    {
        _rimMaterial.AlbedoColor = glow.Color.Darkened(RimShade);
        _rimMaterial.Emission = glow.Color;
        _rimMaterial.EmissionEnergyMultiplier = glow.Energy;
    }

    public void ShowHalo(bool shown) => _halo.Visible = shown;

    /// <summary>Pulses and turns a shown halo to <paramref name="beat"/>, <paramref name="scale"/> times as wide as built.</summary>
    public void TurnHalo(StandeeBeat beat, float scale)
    {
        if (!_halo.Visible)
        {
            return;
        }

        float pulse = 1.0f + (HaloPulse * beat.Wave(HaloPulseSpeed));
        _halo.Scale = new Vector3(scale * pulse, 1.0f, scale * pulse);
        _halo.RotationDegrees = new Vector3(0.0f, beat.Spin(HaloTurnSpeed), 0.0f);
    }

    // The dark metallic obsidian base, a six-sided cylinder.
    private static MeshInstance3D AddBase(Node3D standee)
    {
        var pedestalBase = new MeshInstance3D
        {
            Name = "PedestalBase",
            Mesh = new CylinderMesh { TopRadius = 0.56f, BottomRadius = 0.60f, Height = 0.08f, RadialSegments = 6, Rings = 1 },
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = new Color(0.055f, 0.065f, 0.105f, 1.0f),
                Metallic = 0.78f,
                Roughness = 0.28f
            },
            Position = new Vector3(0.0f, 0.04f, 0.0f),
            RotationDegrees = new Vector3(0.0f, HexTurn, 0.0f)
        };
        standee.AddChild(pedestalBase);
        return pedestalBase;
    }

    // The glowing six-sided rim around the base.
    private static MeshInstance3D AddRim(Node3D standee, StandardMaterial3D material)
    {
        var rim = new MeshInstance3D
        {
            Name = "PedestalRim",
            Mesh = new CylinderMesh { TopRadius = 0.585f, BottomRadius = 0.615f, Height = 0.026f, RadialSegments = 6, Rings = 1 },
            MaterialOverride = material,
            Position = new Vector3(0.0f, 0.02f, 0.0f),
            RotationDegrees = new Vector3(0.0f, HexTurn, 0.0f)
        };
        standee.AddChild(rim);
        return rim;
    }

    // A soft translucent contact shadow under the cutout's boots so it sits firmly on the pedestal.
    private static MeshInstance3D AddContactShadow(Node3D standee)
    {
        var shadow = new MeshInstance3D
        {
            Name = "ContactShadow",
            Mesh = new CylinderMesh { TopRadius = 0.44f, BottomRadius = 0.44f, Height = 0.004f, RadialSegments = 20, Rings = 1 },
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = BoardPalette.StandeeContactShadow,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded
            },
            Position = new Vector3(0.0f, 0.083f, 0.0f)
        };
        standee.AddChild(shadow);
        return shadow;
    }

    // The radiant golden apex halo around the pedestal, hidden until the unit reaches the apex.
    private static MeshInstance3D AddHalo(Node3D standee)
    {
        var halo = new MeshInstance3D
        {
            Name = "ApexHaloRing",
            Mesh = new TorusMesh { InnerRadius = 0.62f, OuterRadius = 0.69f, Rings = 24, RingSegments = 8 },
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = AstralPalette.TierApexGold,
                EmissionEnabled = true,
                Emission = AstralPalette.TierApexGold,
                EmissionEnergyMultiplier = 2.4f,
                Roughness = 0.2f,
                Metallic = 0.5f
            },
            Position = new Vector3(0.0f, 0.045f, 0.0f),
            Visible = false
        };
        standee.AddChild(halo);
        return halo;
    }
}
