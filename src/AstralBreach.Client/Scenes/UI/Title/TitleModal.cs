using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// A modal over the title: a full-screen overlay holding a scrim and a centered card, whose column starts with the
/// modal's header and its CLOSE button. It starts closed.
/// </summary>
internal sealed class TitleModal
{
    private readonly Control _overlay;

    /// <summary>Builds the modal, closed, over <paramref name="title"/>, headed <paramref name="eyebrow"/> and <paramref name="heading"/>.</summary>
    public TitleModal(Control title, TitleModalLook look, string eyebrow, string heading)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(look);
        _overlay = new Control
        {
            Name = look.Name,
            Visible = false,
            MouseFilter = Control.MouseFilterEnum.Stop,
            ZIndex = look.ZIndex
        };
        _overlay.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        title.AddChild(_overlay);

        _overlay.AddChild(CreateScrim());
        PanelContainer card = AddCard(_overlay, look);
        Column = AddColumn(card, look);
        AddHeader(Column, eyebrow, heading, look.Accent, Close);
    }

    /// <summary>The card's column, under the header, for the modal's body.</summary>
    public VBoxContainer Column { get; }

    /// <summary>Whether the modal is open over the title.</summary>
    public bool IsOpen => _overlay.Visible;

    /// <summary>
    /// Opens the modal over the title and takes the keyboard from any control under it, such as the seed field the player
    /// typed in, so Escape reaches the title, which closes the modal.
    /// </summary>
    public void Open()
    {
        _overlay.GetViewport().GuiReleaseFocus();
        _overlay.Visible = true;
    }

    /// <summary>Closes the modal.</summary>
    public void Close() => _overlay.Visible = false;

    private static ColorRect CreateScrim()
    {
        var scrim = new ColorRect
        {
            Color = TitlePalette.ModalScrim,
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        scrim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        return scrim;
    }

    private static PanelContainer AddCard(Control overlay, TitleModalLook look)
    {
        var centerMargin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        centerMargin.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        centerMargin.AddThemeConstantOverride("margin_left", 40);
        centerMargin.AddThemeConstantOverride("margin_right", 40);
        centerMargin.AddThemeConstantOverride("margin_top", 32);
        centerMargin.AddThemeConstantOverride("margin_bottom", 32);
        overlay.AddChild(centerMargin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        centerMargin.AddChild(center);

        var modalCard = new PanelContainer
        {
            CustomMinimumSize = new Vector2(920.0f, look.CardHeight),
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        modalCard.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceBase,
                look.Border,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 20));
        center.AddChild(modalCard);
        return modalCard;
    }

    private static VBoxContainer AddColumn(PanelContainer card, TitleModalLook look)
    {
        var modalRoot = new VBoxContainer();
        modalRoot.AddThemeConstantOverride("separation", 0);
        card.AddChild(modalRoot);

        modalRoot.AddChild(AstralUiKit.CreateAccentStrip(look.Accent, 2.0f));

        var modalMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        modalMargin.AddThemeConstantOverride("margin_left", 24);
        modalMargin.AddThemeConstantOverride("margin_right", 24);
        modalMargin.AddThemeConstantOverride("margin_top", 18);
        modalMargin.AddThemeConstantOverride("margin_bottom", 20);
        modalRoot.AddChild(modalMargin);

        var modalCol = new VBoxContainer();
        modalCol.AddThemeConstantOverride("separation", look.Separation);
        modalMargin.AddChild(modalCol);
        return modalCol;
    }

    private static void AddHeader(VBoxContainer column, string eyebrow, string heading, Color accent, Action close)
    {
        var headerRow = new HBoxContainer();
        headerRow.AddThemeConstantOverride("separation", 12);
        column.AddChild(headerRow);

        VBoxContainer headerTitleBox = AstralUiKit.CreateSectionHeader(eyebrow, heading, accent);
        headerTitleBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        headerRow.AddChild(headerTitleBox);

        Button closeBtn = AstralUiKit.CreateGhostButton("CLOSE", minHeight: 34, fontSize: 11);
        closeBtn.CustomMinimumSize = new Vector2(92.0f, 34.0f);
        closeBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        closeBtn.Pressed += close;
        headerRow.AddChild(closeBtn);
    }
}
