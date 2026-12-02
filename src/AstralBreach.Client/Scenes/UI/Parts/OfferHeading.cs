using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// The lines an offer's card opens with: a top row holding the offer's emblem, its kind as an eyebrow and a badge,
/// then the offer's name.
/// </summary>
public static class OfferHeading
{
    /// <summary>
    /// Adds the top row to <paramref name="content"/>: <paramref name="emblem"/> framed in <paramref name="accent"/>,
    /// <paramref name="eyebrow"/>, and <paramref name="badge"/> in <paramref name="accent"/>.
    /// </summary>
    public static void AddTopRow(VBoxContainer content, Texture2D? emblem, string eyebrow, string badge, Color accent)
    {
        HBoxContainer topRow = AddRow(content);
        topRow.AddChild(CardBannerBuilder.CreateEmblemBadge(emblem, accent, 34f));
        AddEyebrowAndBadge(topRow, eyebrow, badge, accent);
    }

    /// <summary>
    /// Adds a top row with no emblem to <paramref name="content"/>: <paramref name="eyebrow"/>, and
    /// <paramref name="badge"/> in <paramref name="accent"/>.
    /// </summary>
    public static void AddTopRowWithoutEmblem(VBoxContainer content, string eyebrow, string badge, Color accent) =>
        AddEyebrowAndBadge(AddRow(content), eyebrow, badge, accent);

    /// <summary>Adds the offer's <paramref name="name"/> to <paramref name="content"/>.</summary>
    public static void AddName(VBoxContainer content, string name)
    {
        ArgumentNullException.ThrowIfNull(content);
        var nameLbl = new Label
        {
            Text = name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 18, AstralPalette.TextPrimary, bold: true);
        content.AddChild(nameLbl);
    }

    private static HBoxContainer AddRow(VBoxContainer content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 8);
        content.AddChild(topRow);
        return topRow;
    }

    private static void AddEyebrowAndBadge(HBoxContainer topRow, string eyebrow, string badge, Color accent)
    {
        var eyebrowLbl = new Label
        {
            Text = eyebrow,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(eyebrowLbl, AstralPalette.TextDim, 10);
        topRow.AddChild(eyebrowLbl);

        topRow.AddChild(AstralUiKit.CreateBadge(badge, accent, 9));
    }
}
