using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.CardFace;
using AstralBreach.Domain.Content;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Military-grade tactical dossier card widget with 2px top category strip, sharp geometric Energy badge and inset
/// portrait frame. Hover and selection change its look; the hand that holds it moves and scales it.
/// </summary>
public partial class CardWidget : PanelContainer
{
    private readonly ArtLibrary _art;

    public CardWidget(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public const float CardWidth = 160.0f;
    public const float CardHeight = 226.0f;
    private const float DragStartDistance = 8.0f;

    private CardFaceParts? _parts;

    private CardSnapshot? _card;
    private HeroicCardCosmetic _heroicCosmetic = HeroicCardCosmetic.None;
    private bool _isSelected;
    private bool _isHovered;
    private bool _isPressed;
    private bool _isDragging;
    private Vector2 _pressOrigin;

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
    public event Action<CardSnapshot>? CardDragStarted;
    public event Action<Vector2>? CardDragMoved;
    public event Action<CardSnapshot, Vector2>? CardDragEnded;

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

    public override void _ExitTree()
    {
        MouseEntered -= OnMouseEntered;
        MouseExited -= OnMouseExited;
    }

    /// <summary>Shows <paramref name="card"/>, payable or not as its snapshot says, and whether it is selected.</summary>
    public void SetCard(CardSnapshot card, bool isSelected)
    {
        ArgumentNullException.ThrowIfNull(card);
        _card = card;
        _isSelected = isSelected;
        RefreshVisuals();
    }

    /// <summary>Applies optional Commander Frame cosmetic and active set resonance styling to Heroic cards.</summary>
    public void SetCommanderCosmetics(HeroCosmeticDefinition? frame, ActiveCosmeticSetSnapshot? activeSet)
    {
        _heroicCosmetic = new HeroicCardCosmetic(frame, activeSet);
        if (_card?.Profile.IsHero == true)
        {
            RefreshVisuals();
        }
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (_card is null)
        {
            return;
        }

        if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } mb)
        {
            HandleLeftMouse(mb, _card);
        }
        else if (@event is InputEventMouseMotion motion && _isPressed)
        {
            HandleDragMotion(motion, _card);
        }
    }

    private void HandleLeftMouse(InputEventMouseButton mb, CardSnapshot card)
    {
        if (mb.Pressed)
        {
            _isPressed = true;
            _isDragging = false;
            _pressOrigin = mb.Position;
            CardSelected?.Invoke(card);
            AcceptEvent();
        }
        else if (_isPressed)
        {
            bool wasDragging = _isDragging;
            _isPressed = false;
            _isDragging = false;
            if (wasDragging)
            {
                CardDragEnded?.Invoke(card, GetGlobalMousePosition());
                AcceptEvent();
            }
        }
    }

    private void HandleDragMotion(InputEventMouseMotion motion, CardSnapshot card)
    {
        if (!_isDragging && motion.Position.DistanceTo(_pressOrigin) >= DragStartDistance)
        {
            _isDragging = true;
            CardDragStarted?.Invoke(card);
        }

        if (_isDragging)
        {
            CardDragMoved?.Invoke(GetGlobalMousePosition());
            AcceptEvent();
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
        margin.AddThemeConstantOverride("margin_left", 8); margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_top", 5); margin.AddThemeConstantOverride("margin_bottom", 5);
        outerVBox.AddChild(margin);

        var rootVBox = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        rootVBox.AddThemeConstantOverride("separation", 4);
        margin.AddChild(rootVBox);

        var header = new CardHeaderRow(rootVBox);
        var body = new CardBodyStack(_art, rootVBox);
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
        _parts.TopStrip.Color = CardFrameStyler.ResolveHeroicStripColor(frame.Strip, frame.IsAffordable, frame.IsHero, _heroicCosmetic);
        AddThemeStyleboxOverride("panel", CardFrameStyler.CreateCardShellStyle(frame.TypeColor, _isSelected, _isHovered, frame.IsAffordable, frame.IsHero, _heroicCosmetic));
        _parts.Header.Show(look.Header);
        _parts.Body.Show(_card, frame, look.Body, _heroicCosmetic);
        _parts.Footer.Show(look.Footer);
        Modulate = frame.Modulate;
    }
}
