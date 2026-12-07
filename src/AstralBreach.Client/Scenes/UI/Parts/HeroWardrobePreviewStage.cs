using AstralBreach.Application.Ports;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// Live 3D SubViewport Commander Standee turntable with dedicated studio lighting, dark astral plinth,
/// gentle sway/drag orbit, hover try-on badge, and clean disposal on exit.
/// </summary>
internal sealed partial class HeroWardrobePreviewStage : Control
{
    private readonly IContentCatalog _catalog;
    private readonly SubViewport _viewport;
    private readonly Node3D _turntable;
    private readonly UnitStandee3D _standee;
    private readonly PanelContainer _previewTagPanel;
    private readonly Label _previewTagLabel;
    private CommanderDefId? _commanderId;
    private float _orbitPhase;
    private float _userYaw;
    private bool _dragging;

    public HeroWardrobePreviewStage(ArtLibrary art, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(catalog);
        _catalog = catalog;
        CustomMinimumSize = new Vector2(268.0f, 232.0f);
        SizeFlagsHorizontal = SizeFlags.ExpandFill;
        SizeFlagsVertical = SizeFlags.ExpandFill;
        MouseFilter = MouseFilterEnum.Stop;

        (_viewport, _turntable, _standee) = BuildViewport(this, art);
        (_previewTagPanel, _previewTagLabel) = BuildPreviewBadge(this);
    }

    public void SetCommander(CommanderDefinition commander, CommanderCosmeticLook look)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(look);
        if (_commanderId != commander.Id)
        {
            _commanderId = commander.Id;
            _standee.SyncState(CommanderStandeeSnapshot.For(commander, _catalog), Vector3.Zero, instant: true);
        }

        _standee.ApplyHeroCosmetics(look.EquippedList());
        _standee.ApplySetResonance(look.ActiveSet);
    }

    public void ShowCosmetics(CommanderCosmeticLook look, HeroCosmeticDefinition? hovered, bool unlocked)
    {
        ArgumentNullException.ThrowIfNull(look);
        _standee.ApplyHeroCosmetics(look.EquippedList());
        _standee.ApplySetResonance(look.ActiveSet);
        _previewTagPanel.Visible = hovered is not null;
        if (hovered is not null)
        {
            _previewTagLabel.Text = CosmeticText.PreviewTag(hovered, unlocked);
            Color tint = unlocked ? AstralPalette.PlayerAccent : AstralPalette.AccentBrass;
            _previewTagLabel.AddThemeColorOverride("font_color", tint);
            _previewTagPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(tint, cornerRadius: 2));
        }
    }

    public void SetActive(bool active)
    {
        if (GodotObject.IsInstanceValid(_viewport))
        {
            _viewport.RenderTargetUpdateMode = active ? SubViewport.UpdateMode.WhenVisible : SubViewport.UpdateMode.Disabled;
        }
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree())
        {
            return;
        }

        if (!_dragging)
        {
            _orbitPhase += (float)delta * 0.72f;
        }

        _turntable.Rotation = new Vector3(0.0f, _userYaw + Mathf.Sin(_orbitPhase) * 0.32f, 0.0f);
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
        {
            _dragging = mb.Pressed;
            AcceptEvent();
        }
        else if (@event is InputEventMouseMotion mm && _dragging)
        {
            _userYaw += mm.Relative.X * 0.014f;
            AcceptEvent();
        }
    }

    public override void _ExitTree()
    {
        if (GodotObject.IsInstanceValid(_viewport))
        {
            _viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
            _viewport.QueueFree();
        }
    }

    private static (SubViewport Viewport, Node3D Turntable, UnitStandee3D Standee) BuildViewport(Control host, ArtLibrary art)
    {
        var container = new SubViewportContainer
        {
            Stretch = true,
            MouseFilter = MouseFilterEnum.Ignore
        };
        container.SetAnchorsPreset(LayoutPreset.FullRect);
        host.AddChild(container);

        var viewport = new SubViewport
        {
            OwnWorld3D = true,
            TransparentBg = false,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled
        };
        container.AddChild(viewport);
        PopulateStageWorld(viewport);

        var turntable = new Node3D { Name = "WardrobeTurntable" };
        viewport.AddChild(turntable);
        var standee = new UnitStandee3D(art) { Name = "WardrobeStandee" };
        turntable.AddChild(standee);
        return (viewport, turntable, standee);
    }

    private static void PopulateStageWorld(SubViewport viewport)
    {
        var env = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = new Color(0.040f, 0.046f, 0.064f, 1.0f),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = new Color(0.58f, 0.65f, 0.80f, 1.0f),
            AmbientLightEnergy = 0.68f,
            TonemapMode = Godot.Environment.ToneMapper.Aces,
            GlowEnabled = true,
            GlowIntensity = 0.28f,
            GlowBloom = 0.04f,
            GlowHdrThreshold = 1.25f
        };
        viewport.AddChild(new WorldEnvironment { Environment = env });
        viewport.AddChild(new DirectionalLight3D
        {
            RotationDegrees = new Vector3(-34.0f, 28.0f, 0.0f),
            LightEnergy = 1.25f,
            ShadowEnabled = false
        });
        viewport.AddChild(new OmniLight3D
        {
            Position = new Vector3(-1.8f, 1.6f, -1.6f),
            LightColor = AstralPalette.PlayerAccent,
            LightEnergy = 1.45f,
            OmniRange = 6.0f
        });
        viewport.AddChild(new Camera3D
        {
            Position = new Vector3(0.0f, 1.18f, 4.35f),
            RotationDegrees = new Vector3(-5.0f, 0.0f, 0.0f),
            Fov = 38.0f,
            Current = true
        });
        AddPlinth(viewport);
    }

    private static void AddPlinth(SubViewport viewport)
    {
        var plinthMat = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.08f, 0.09f, 0.13f, 1.0f),
            Metallic = 0.65f,
            Roughness = 0.34f
        };
        viewport.AddChild(new MeshInstance3D
        {
            Position = new Vector3(0.0f, -0.07f, 0.0f),
            Mesh = new CylinderMesh { TopRadius = 0.92f, BottomRadius = 1.06f, Height = 0.14f, RadialSegments = 24 },
            MaterialOverride = plinthMat
        });
    }

    private static (PanelContainer Panel, Label Text) BuildPreviewBadge(Control host)
    {
        var panel = new PanelContainer
        {
            Visible = false,
            MouseFilter = MouseFilterEnum.Ignore,
            Position = new Vector2(8.0f, 8.0f)
        };
        panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.AccentBrass, cornerRadius: 2));
        host.AddChild(panel);

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 7);
        margin.AddThemeConstantOverride("margin_right", 7);
        margin.AddThemeConstantOverride("margin_top", 3);
        margin.AddThemeConstantOverride("margin_bottom", 3);
        panel.AddChild(margin);

        var label = new Label { MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(label, 9, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        margin.AddChild(label);
        return (panel, label);
    }
}
