using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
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

    private const float HoverScale = 1.07f;
    private const float SelectedScale = 1.10f;
    private const float HoverLiftY = -12.0f;
    private const float SelectedLiftY = -20.0f;
    private const float InterpSpeed = 14.0f;

    private static readonly Color UnaffordableBadgeBg = new(0.227f, 0.094f, 0.118f, 1.0f); // #3A181E

    private ColorRect? _topStrip;
    private PanelContainer? _costBadge;
    private Label? _costLabel;
    private PanelContainer? _starCostBadge;
    private Label? _starCostLabel;
    private Label? _typeTagLabel;
    private Label? _nameLabel;
    private PanelContainer? _portraitFrame;
    private TextureRect? _portraitRect;
    private Label? _enchantBadge;
    private ColorRect? _divider;
    private RichTextLabel? _descriptionLabel;
    private Label? _footerLabel;
    private PanelContainer? _starsGrantedBadge;
    private Label? _starsGrantedLabel;

    private CardSnapshot? _card;
    private bool _isSelected;
    private bool _isHovered;
    private bool _uiBuilt;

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
        float dt = (float)delta;
        float t = Mathf.Clamp(dt * InterpSpeed, 0.0f, 1.0f);

        float targetScale = _isSelected
            ? SelectedScale
            : _isHovered
                ? HoverScale
                : 1.0f;

        if (Mathf.Abs(_currentScale - targetScale) > 0.001f)
        {
            _currentScale = Mathf.Lerp(_currentScale, targetScale, t);
            Scale = new Vector2(_currentScale, _currentScale);
        }
        else if (_currentScale != targetScale)
        {
            _currentScale = targetScale;
            Scale = new Vector2(_currentScale, _currentScale);
        }

        // CardHandView manages full arc + lift positioning when acting as parent.
        // Standalone CardWidgets apply a smooth delta Y lift directly.
        if (GetParent() is not CardHandView)
        {
            float targetLift = _isSelected
                ? SelectedLiftY
                : _isHovered
                    ? HoverLiftY
                    : 0.0f;

            float nextLift = Mathf.Abs(_appliedLiftY - targetLift) > 0.1f
                ? Mathf.Lerp(_appliedLiftY, targetLift, t)
                : targetLift;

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
        if (_uiBuilt)
        {
            return;
        }

        _uiBuilt = true;

        var outerVBox = new VBoxContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        outerVBox.AddThemeConstantOverride("separation", 0);
        AddChild(outerVBox);

        _topStrip = AstralUiKit.CreateAccentStrip(AstralPalette.Hairline, thickness: 2.0f);
        outerVBox.AddChild(_topStrip);

        var margin = new MarginContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 9);
        margin.AddThemeConstantOverride("margin_right", 9);
        margin.AddThemeConstantOverride("margin_top", 6);
        margin.AddThemeConstantOverride("margin_bottom", 7);
        outerVBox.AddChild(margin);

        var rootVBox = new VBoxContainer
        {
            MouseFilter = MouseFilterEnum.Ignore
        };
        rootVBox.AddThemeConstantOverride("separation", 5);
        margin.AddChild(rootVBox);

        // Header row: Sharp 2px geometric Energy badge + optional ★ Star cost pill (top-left) + compact mono CardType tag (top-right)
        var headerRow = new HBoxContainer
        {
            MouseFilter = MouseFilterEnum.Ignore
        };
        headerRow.AddThemeConstantOverride("separation", 4);
        rootVBox.AddChild(headerRow);

        _costBadge = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(24, 24),
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        headerRow.AddChild(_costBadge);

        _costLabel = new Label
        {
            MouseFilter = MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(_costLabel, 13, AstralPalette.TextOnBrass, bold: true);
        _costBadge.AddChild(_costLabel);

        _starCostBadge = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(28, 24),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            Visible = false
        };
        headerRow.AddChild(_starCostBadge);

        _starCostLabel = new Label
        {
            MouseFilter = MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(_starCostLabel, 11, AstralPalette.ForgeMoltenGold, bold: true);
        _starCostBadge.AddChild(_starCostLabel);

        var headerSpacer = new Control
        {
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        headerRow.AddChild(headerSpacer);

        _typeTagLabel = new Label
        {
            MouseFilter = MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(_typeTagLabel, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        headerRow.AddChild(_typeTagLabel);

        // Card Name (Chakra Petch SemiBold 12px)
        _nameLabel = new Label
        {
            MouseFilter = MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Left,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            CustomMinimumSize = new Vector2(0, 20)
        };
        AstralUiKit.StyleDisplayLabel(_nameLabel, 12, AstralPalette.TextPrimary, bold: false, letterSpacing: 0);
        rootVBox.AddChild(_nameLabel);

        // Inset portrait window with crisp 1px hairline border
        _portraitFrame = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            Visible = false
        };
        StyleBoxFlat portraitStyle = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        portraitStyle.ContentMarginLeft = 1.0f;
        portraitStyle.ContentMarginRight = 1.0f;
        portraitStyle.ContentMarginTop = 1.0f;
        portraitStyle.ContentMarginBottom = 1.0f;
        _portraitFrame.AddThemeStyleboxOverride("panel", portraitStyle);
        rootVBox.AddChild(_portraitFrame);

        _portraitRect = new TextureRect
        {
            MouseFilter = MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(0, 46),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
        };
        _portraitFrame.AddChild(_portraitRect);

        // Optional Forge Enchantment & Equipped Gear micro-line
        _enchantBadge = new Label
        {
            MouseFilter = MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Left,
            ClipText = true,
            TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
            Visible = false
        };
        AstralUiKit.StyleMonoLabel(_enchantBadge, 9, AstralPalette.AccentBrass, bold: false);
        rootVBox.AddChild(_enchantBadge);

        // Clean 1px architectural divider
        _divider = new ColorRect
        {
            MouseFilter = MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(0, 1.0f),
            Color = AstralPalette.Hairline
        };
        rootVBox.AddChild(_divider);

        // Description (Barlow 11px, keyword-highlighted BBCode, MouseFilter=Ignore)
        _descriptionLabel = new RichTextLabel
        {
            BbcodeEnabled = true,
            ScrollActive = false,
            FitContent = false,
            ClipContents = true,
            SelectionEnabled = false,
            MetaUnderlined = false,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        if (ArtRegistry.BodyFont is not null)
        {
            _descriptionLabel.AddThemeFontOverride("normal_font", ArtRegistry.BodyFont);
            _descriptionLabel.AddThemeFontOverride("italics_font", ArtRegistry.BodyFont);
        }
        if (ArtRegistry.BodySemiBoldFont is not null)
        {
            _descriptionLabel.AddThemeFontOverride("bold_font", ArtRegistry.BodySemiBoldFont);
            _descriptionLabel.AddThemeFontOverride("bold_italics_font", ArtRegistry.BodySemiBoldFont);
        }
        _descriptionLabel.AddThemeFontSizeOverride("normal_font_size", 11);
        _descriptionLabel.AddThemeFontSizeOverride("bold_font_size", 11);
        _descriptionLabel.AddThemeFontSizeOverride("italics_font_size", 11);
        _descriptionLabel.AddThemeFontSizeOverride("bold_italics_font_size", 11);
        _descriptionLabel.AddThemeColorOverride("default_color", AstralPalette.TextSecondary);
        rootVBox.AddChild(_descriptionLabel);

        // Subtle mono footer cue + optional compact +★N Stars Granted tag
        var footerRow = new HBoxContainer
        {
            MouseFilter = MouseFilterEnum.Ignore
        };
        footerRow.AddThemeConstantOverride("separation", 4);
        rootVBox.AddChild(footerRow);

        _footerLabel = new Label
        {
            MouseFilter = MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            ClipText = true,
            TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        AstralUiKit.StyleMonoLabel(_footerLabel, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        footerRow.AddChild(_footerLabel);

        _starsGrantedBadge = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            Visible = false
        };
        StyleBoxFlat starsGrantedStyle = AstralUiKit.MakePillStyle(AstralPalette.ForgeMoltenGold, 0.22f, 2);
        starsGrantedStyle.ContentMarginLeft = 4.0f;
        starsGrantedStyle.ContentMarginRight = 4.0f;
        starsGrantedStyle.ContentMarginTop = 1.0f;
        starsGrantedStyle.ContentMarginBottom = 1.0f;
        _starsGrantedBadge.AddThemeStyleboxOverride("panel", starsGrantedStyle);
        footerRow.AddChild(_starsGrantedBadge);

        _starsGrantedLabel = new Label
        {
            MouseFilter = MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(_starsGrantedLabel, 9, AstralPalette.ForgeMoltenGold, bold: true);
        _starsGrantedBadge.AddChild(_starsGrantedLabel);
    }

    private void RefreshVisuals()
    {
        if (!_uiBuilt || _card is null)
        {
            return;
        }

        bool hasArmamentCategory = _card.Profile.CardType == CardType.Augment &&
                                   !string.IsNullOrWhiteSpace(_card.Payload.AugmentSlotCategory);
        Color typeColor = AstralPalette.ForCardType(_card.Profile.CardType, _card.Payload.AugmentSlotCategory);
        bool isHero = _card.Payload.IsLegendaryHero || _card.Profile.Rarity == CardRarity.Heroic;

        if (_topStrip is not null)
        {
            _topStrip.Color = _card.Cost.IsAffordable
                ? typeColor
                : typeColor.Darkened(0.45f);
        }

        Color bodyBg = _isSelected
            ? AstralPalette.SurfaceElevated
            : _card.Cost.IsAffordable
                ? (_isHovered ? AstralPalette.SurfaceElevated : AstralPalette.SurfaceBase)
                : AstralPalette.SurfaceInset;

        Color borderColor = _isSelected
            ? AstralPalette.AccentBrass
            : _isHovered
                ? AstralPalette.HairlineStrong
                : AstralPalette.Hairline;

        int shadowSize = _isSelected ? 14 : _isHovered ? 10 : 6;
        StyleBoxFlat panelStyle = AstralUiKit.MakeTacticalPanel(
            bodyBg,
            borderColor,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: shadowSize);
        panelStyle.ContentMarginLeft = 1.0f;
        panelStyle.ContentMarginRight = 1.0f;
        panelStyle.ContentMarginTop = 1.0f;
        panelStyle.ContentMarginBottom = 1.0f;
        AddThemeStyleboxOverride("panel", panelStyle);

        // Sharp 2px geometric Energy Cost badge (24x24)
        if (_costBadge is not null && _costLabel is not null)
        {
            bool wideXCost = _card.Cost.IsXCost && _card.Loadout.UpgradeLevel > 0;
            _costBadge.CustomMinimumSize = wideXCost ? new Vector2(34, 24) : new Vector2(24, 24);

            Color badgeBg = _card.Cost.HasEnoughEnergy ? AstralPalette.AccentBrass : UnaffordableBadgeBg;
            Color badgeText = _card.Cost.HasEnoughEnergy ? AstralPalette.TextOnBrass : AstralPalette.EnemyAccent;

            StyleBoxFlat badgeStyle = AstralUiKit.MakeTacticalPanel(
                badgeBg,
                badgeBg,
                cornerRadius: 2,
                borderWidth: 0,
                shadowSize: 0);
            badgeStyle.ContentMarginLeft = 2.0f;
            badgeStyle.ContentMarginRight = 2.0f;
            badgeStyle.ContentMarginTop = 0.0f;
            badgeStyle.ContentMarginBottom = 0.0f;
            _costBadge.AddThemeStyleboxOverride("panel", badgeStyle);

            AstralUiKit.StyleMonoLabel(_costLabel, wideXCost ? 11 : 13, badgeText, bold: true);
            _costLabel.Text = _card.Cost.IsXCost
                ? (_card.Loadout.UpgradeLevel > 0 ? $"X+{_card.Loadout.UpgradeLevel}" : "X")
                : _card.Cost.EffectiveCost.ToString();
        }

        // Optional golden ★N Star Cost pill right next to the Energy badge
        if (_starCostBadge is not null && _starCostLabel is not null)
        {
            bool hasStarCost = _card.Cost.StarCost > 0;
            _starCostBadge.Visible = hasStarCost;
            if (hasStarCost)
            {
                Color starAccent = _card.Cost.HasEnoughStars ? AstralPalette.ForgeMoltenGold : AstralPalette.EnemyAccent;
                StyleBoxFlat starStyle = AstralUiKit.MakeTacticalPanel(
                    _card.Cost.HasEnoughStars ? new Color(0.18f, 0.13f, 0.04f, 0.96f) : UnaffordableBadgeBg,
                    starAccent,
                    cornerRadius: 2,
                    borderWidth: 1,
                    shadowSize: 0);
                starStyle.ContentMarginLeft = 4.0f;
                starStyle.ContentMarginRight = 4.0f;
                starStyle.ContentMarginTop = 0.0f;
                starStyle.ContentMarginBottom = 0.0f;
                _starCostBadge.AddThemeStyleboxOverride("panel", starStyle);

                AstralUiKit.StyleMonoLabel(_starCostLabel, 11, starAccent, bold: true);
                _starCostLabel.Text = $"★{_card.Cost.StarCost}";
            }
        }

        // Compact uppercase mono type tag (Armament category WEAPON/ARMOR/AURA with distinct tint)
        if (_typeTagLabel is not null)
        {
            string baseTag = hasArmamentCategory
                ? _card.Payload.AugmentSlotCategory!.Trim().ToUpperInvariant()
                : FormatCardTypeTag(_card.Profile.CardType);
            _typeTagLabel.Text = isHero ? $"{baseTag} · HERO" : baseTag;
            Color tagColor = isHero
                ? AstralPalette.AccentBrass.Lerp(AstralPalette.TextSecondary, 0.25f)
                : hasArmamentCategory
                    ? typeColor.Lerp(AstralPalette.TextPrimary, 0.20f)
                    : typeColor.Lerp(AstralPalette.TextSecondary, 0.38f);
            AstralUiKit.StyleMonoLabel(_typeTagLabel, 9, tagColor, bold: true, letterSpacing: 1);
        }

        if (_nameLabel is not null)
        {
            _nameLabel.Text = _card.Loadout.UpgradeLevel > 0 ? $"{_card.Profile.Name} +{_card.Loadout.UpgradeLevel}" : _card.Profile.Name;
            AstralUiKit.StyleDisplayLabel(_nameLabel, 12, AstralPalette.TextPrimary, bold: false, letterSpacing: 0);
        }

        if (_portraitFrame is not null && _portraitRect is not null)
        {
            Texture2D? tex = _card.Payload.DeployUnitDefId.HasValue
                ? ArtRegistry.GetUnitPortrait(_card.Payload.DeployUnitDefId.Value)
                : null;
            _portraitRect.Texture = tex;
            _portraitFrame.Visible = tex is not null;
        }

        if (_enchantBadge is not null)
        {
            bool hasEnchant = !string.IsNullOrWhiteSpace(_card.Loadout.EnchantmentName);
            int gearCount = _card.Loadout.EquippedItemIds.Count;
            bool hasGear = gearCount > 0;
            _enchantBadge.Visible = hasEnchant || hasGear;
            if (hasGear && hasEnchant)
            {
                _enchantBadge.Text = $"GEAR ×{gearCount} · {_card.Loadout.EnchantmentName}".ToUpperInvariant();
                _enchantBadge.AddThemeColorOverride("font_color", AstralPalette.AccentBrass);
            }
            else if (hasGear)
            {
                _enchantBadge.Text = $"GEAR ×{gearCount}";
                _enchantBadge.AddThemeColorOverride("font_color", AstralPalette.ShieldCyan);
            }
            else if (hasEnchant)
            {
                _enchantBadge.Text = _card.Loadout.EnchantmentName!.ToUpperInvariant();
                _enchantBadge.AddThemeColorOverride("font_color", AstralPalette.FluxViolet);
            }
        }

        if (_divider is not null)
        {
            _divider.Color = AstralPalette.Hairline;
        }

        if (_descriptionLabel is not null)
        {
            _descriptionLabel.AddThemeColorOverride(
                "default_color",
                _card.Cost.IsAffordable ? AstralPalette.TextSecondary : AstralPalette.TextDim);
            _descriptionLabel.Text = KeywordGlossary.ToClickableBbCode(_card.Profile.Description);
        }

        if (_footerLabel is not null)
        {
            if (_card.IsFractured)
            {
                _footerLabel.Text = "FRACTURES";
                _footerLabel.AddThemeColorOverride("font_color", AstralPalette.EnemyAccent);
            }
            else if (!_card.Cost.IsAffordable)
            {
                _footerLabel.Text = !_card.Cost.HasEnoughEnergy ? "NO ENERGY" : "NEED ★";
                _footerLabel.AddThemeColorOverride("font_color", AstralPalette.EnemyAccent);
            }
            else if (_card.Payload.IsLegendaryHero)
            {
                _footerLabel.Text = "HERO · ONCE";
                _footerLabel.AddThemeColorOverride("font_color", AstralPalette.AccentBrass);
            }
            else if (_card.Profile.CardType == CardType.Unit && _card.Payload.IsReforming)
            {
                _footerLabel.Text = "REFORMING";
                _footerLabel.AddThemeColorOverride("font_color", AstralPalette.HpGreen);
            }
            else if (_card.Profile.CardType == CardType.Unit)
            {
                _footerLabel.Text = "PROMOTE / DEPLOY";
                _footerLabel.AddThemeColorOverride("font_color", AstralPalette.TextDim);
            }
            else if (_card.Profile.CardType == CardType.Banner)
            {
                _footerLabel.Text = "BANNER · ONCE";
                _footerLabel.AddThemeColorOverride("font_color", AstralPalette.TextDim);
            }
            else
            {
                _footerLabel.Text = FormatTargetRuleHint(_card.Profile.TargetRule);
                _footerLabel.AddThemeColorOverride("font_color", AstralPalette.TextDim);
            }
        }

        if (_starsGrantedBadge is not null && _starsGrantedLabel is not null)
        {
            bool grantsStars = _card.Payload.StarsGranted > 0;
            _starsGrantedBadge.Visible = grantsStars;
            if (grantsStars)
            {
                _starsGrantedLabel.Text = $"+★{_card.Payload.StarsGranted}";
            }
        }

        Modulate = _card.Cost.IsAffordable
            ? Colors.White
            : new Color(0.76f, 0.78f, 0.84f, 0.90f);
    }

    private static string FormatCardTypeTag(CardType type) => type switch
    {
        CardType.Unit => "UNIT",
        CardType.Order => "ORDER",
        CardType.Augment => "AUGMENT",
        CardType.Banner => "BANNER",
        _ => type.ToString().ToUpperInvariant()
    };

    private static string FormatTargetRuleHint(CardTargetRule rule) => rule switch
    {
        CardTargetRule.DeployOrPromoteHex => "DEPLOY / PROMOTE",
        CardTargetRule.EmptyDeployHex => "DEPLOY HEX",
        CardTargetRule.AnyAlly => "TARGET ALLY",
        CardTargetRule.AnyEnemy => "TARGET ENEMY",
        CardTargetRule.AnyUnit => "TARGET UNIT",
        CardTargetRule.AnyHex => "TARGET HEX",
        CardTargetRule.OpenHexForCommander => "MOVE COMMANDER",
        _ => "INSTANT"
    };
}
