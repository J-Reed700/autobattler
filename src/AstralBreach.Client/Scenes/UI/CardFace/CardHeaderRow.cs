using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The card's header row: its Energy gem, its Star cost pill when it has one, and its type tag.</summary>
internal sealed class CardHeaderRow
{
    private readonly PanelContainer _costBadge;
    private readonly Label _costLabel;
    private readonly PanelContainer _emberCostBadge;
    private readonly Label _emberCostLabel;
    private readonly Label _typeTagLabel;

    /// <summary>Builds the row at the end of <paramref name="parent"/>, with the Star cost pill hidden.</summary>
    public CardHeaderRow(Container parent)
    {
        var headerRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        headerRow.AddThemeConstantOverride("separation", 4);
        parent.AddChild(headerRow);

        _costBadge = CreateBadge(new Vector2(28, 28));
        headerRow.AddChild(_costBadge);
        _costLabel = CreateBadgeLabel(13, AstralPalette.TextOnBrass);
        _costBadge.AddChild(_costLabel);

        _emberCostBadge = CreateBadge(new Vector2(28, 24));
        _emberCostBadge.Visible = false;
        headerRow.AddChild(_emberCostBadge);
        _emberCostLabel = CreateBadgeLabel(11, AstralPalette.ForgeMoltenGold);
        _emberCostBadge.AddChild(_emberCostLabel);

        var headerSpacer = new Control
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        headerRow.AddChild(headerSpacer);

        _typeTagLabel = new Label
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(_typeTagLabel, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        headerRow.AddChild(_typeTagLabel);
    }

    /// <summary>Shows <paramref name="header"/>. A card that costs no Ember hides the pill and leaves it as it was.</summary>
    public void Show(CardHeaderLook header)
    {
        // Circular beveled Energy Gem (28x28)
        CardCostGem cost = header.Cost;
        _costBadge.CustomMinimumSize = cost.MinimumSize;
        _costBadge.AddThemeStyleboxOverride("panel", CardFrameStyler.CreateEnergyGemStyle(cost.HasEnoughEnergy));
        AstralUiKit.StyleMonoLabel(_costLabel, cost.FontSize, cost.Ink, bold: true);
        _costLabel.Text = cost.Text;

        // Optional golden ✹N Ember Cost pill right next to the Energy badge
        _emberCostBadge.Visible = header.EmberCost.HasValue;
        if (header.EmberCost is CardEmberCost emberCost)
        {
            CardEmberCostPill.Show(_emberCostBadge, _emberCostLabel, emberCost);
        }

        // Compact uppercase mono type tag (Armament category WEAPON/PLATING/MODULE with distinct tint)
        _typeTagLabel.Text = header.TypeTag.Text;
        AstralUiKit.StyleMonoLabel(_typeTagLabel, 9, header.TypeTag.Ink, bold: true, letterSpacing: 1);
    }

    private static PanelContainer CreateBadge(Vector2 minimumSize) => new()
    {
        MouseFilter = Control.MouseFilterEnum.Ignore,
        CustomMinimumSize = minimumSize,
        SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
    };

    private static Label CreateBadgeLabel(int fontSize, Color ink)
    {
        var label = new Label
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(label, fontSize, ink, bold: true);
        return label;
    }
}
