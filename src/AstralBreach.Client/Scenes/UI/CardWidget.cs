using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.CardFace;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Military-grade tactical dossier card widget with 2px top category strip,
/// sharp geometric Energy badge, inset portrait frame, and smooth hover/selection interpolation.
/// </summary>
public partial class CardWidget : PanelContainer
{
    public const float CardWidth = 152.0f;
    public const float CardHeight = 212.0f;

    private CardFaceParts? _parts;

    private CardSnapshot? _card;
    private bool _isSelected;
    private bool _isHovered;

    private float _currentScale = 1.0f;
    private float _appliedLiftY;

    public CardSnapshot? Card => _card;

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value)
            {
                return;
            }

            _isSelected = value;
            RefreshVisuals();
        }
    }

    public bool IsHovered
    {
        get => _isHovered;
        set
        {
            if (_isHovered == value)
            {
                return;
            }

            _isHovered = value;
            RefreshVisuals();
        }
    }

    public event Action<CardSnapshot>? CardSelected;
    public event Action<CardSnapshot, bool>? CardHoverChanged;

    public override void _Ready()
    {
        BuildUiIfNeeded();
        MouseFilter = MouseFilterEnum.Stop;
        CustomMinimumSize = new Vector2(CardWidth, CardHeight);
        Size = new Vector2(CardWidth, CardHeight);
        PivotOffset = new Vector2(CardWidth * 0.5f, CardHeight * 0.5f);

        MouseEntered += OnMouseEntered;
        MouseExited += OnMouseExited;

        RefreshVisuals();
    }

    /// <summary>Shows <paramref name="card"/>, payable or not as its snapshot says, and whether it is selected.</summary>
    public void SetCard(CardSnapshot card, bool isSelected)
    {
        ArgumentNullException.ThrowIfNull(card);
        _card = card;
        _isSelected = isSelected;
        RefreshVisuals();
    }

    public override void _Process(double delta)
    {
        float blend = CardFaceMotion.Blend(delta);
        StepScale(blend);
        StepLift(blend);
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb &&
            mb.Pressed &&
            mb.ButtonIndex == MouseButton.Left &&
            _card is not null)
        {
            CardSelected?.Invoke(_card);
            AcceptEvent();
        }
    }

    private void StepScale(float blend)
    {
        float targetScale = CardFaceMotion.TargetScale(_isSelected, _isHovered);
        if (_currentScale != targetScale)
        {
            _currentScale = CardFaceMotion.ScaleToward(_currentScale, targetScale, blend);
            Scale = new Vector2(_currentScale, _currentScale);
        }
    }

    private void StepLift(float blend)
    {
        // CardHandView manages full arc + lift positioning when acting as parent.
        // Standalone CardWidgets apply a smooth delta Y lift directly.
        if (GetParent() is not CardHandView)
        {
            float targetLift = CardFaceMotion.TargetLift(_isSelected, _isHovered);
            float nextLift = CardFaceMotion.LiftToward(_appliedLiftY, targetLift, blend);

            if (nextLift != _appliedLiftY)
            {
                float deltaY = nextLift - _appliedLiftY;
                _appliedLiftY = nextLift;
                Position = new Vector2(Position.X, Position.Y + deltaY);
            }
        }
        else if (_appliedLiftY != 0.0f)
        {
            _appliedLiftY = 0.0f;
        }
    }

    private void OnMouseEntered()
    {
        _isHovered = true;
        RefreshVisuals();
        if (_card is not null)
        {
            CardHoverChanged?.Invoke(_card, true);
        }
    }

    private void OnMouseExited()
    {
        _isHovered = false;
        RefreshVisuals();
        if (_card is not null)
        {
            CardHoverChanged?.Invoke(_card, false);
        }
    }

    private void BuildUiIfNeeded()
    {
        if (_parts is not null)
        {
            return;
        }

        var outerVBox = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        outerVBox.AddThemeConstantOverride("separation", 0);
        AddChild(outerVBox);

        ColorRect topStrip = AstralUiKit.CreateAccentStrip(AstralPalette.Hairline, thickness: 2.0f);
        outerVBox.AddChild(topStrip);

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        margin.AddThemeConstantOverride("margin_left", 9); margin.AddThemeConstantOverride("margin_right", 9);
        margin.AddThemeConstantOverride("margin_top", 6); margin.AddThemeConstantOverride("margin_bottom", 7);
        outerVBox.AddChild(margin);

        var rootVBox = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        rootVBox.AddThemeConstantOverride("separation", 5);
        margin.AddChild(rootVBox);

        var header = new CardHeaderRow(rootVBox);
        var body = new CardBodyStack(rootVBox);
        var footer = new CardFooterRow(rootVBox);
        _parts = new CardFaceParts(topStrip, header, body, footer);
    }

    private void RefreshVisuals()
    {
        if (_parts is null || _card is null)
        {
            return;
        }

        CardFaceLook look = CardFaceMapper.Map(_card, _isSelected, _isHovered);
        CardFrameLook frame = look.Frame;
        _parts.TopStrip.Color = frame.Strip;
        AddThemeStyleboxOverride("panel", CardFrameStyler.CreateCardShellStyle(frame.TypeColor, _isSelected, _isHovered, frame.IsAffordable, frame.IsHero));
        _parts.Header.Show(look.Header);
        _parts.Body.Show(_card, frame, look.Body);
        _parts.Footer.Show(look.Footer);
        Modulate = frame.Modulate;
    }
}
