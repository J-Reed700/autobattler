using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>
/// The anomaly shrine's built scene: its backdrop, and the dossier holding the header, the anomaly's narrative and its
/// choice cards. It shows what the shrine's state holds, and reports the choice the player makes.
/// </summary>
internal sealed class LiveAnomalyShrine
{
    private readonly AnomalyShrineState _state;
    private readonly Action<int> _choose;
    private readonly ShrineHeader _header;
    private readonly GlossaryRichText _narrative;
    private readonly VBoxContainer _choicesCol;

    /// <summary>Builds the shrine's scene into <paramref name="shrine"/>, reporting a choice to <paramref name="choose"/>.</summary>
    public LiveAnomalyShrine(ArtLibrary art, Control shrine, AnomalyShrineState state, Action<int> choose)
    {
        ArgumentNullException.ThrowIfNull(shrine);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(choose);
        _state = state;
        _choose = choose;
        AddBackdrop(art, shrine);

        VBoxContainer rootCol = ShrineDossier.Create(shrine);
        _header = new ShrineHeader(art, rootCol);
        rootCol.AddChild(new HSeparator());
        _narrative = AddNarrative(rootCol);
        _choicesCol = AddChoices(rootCol);
    }

    /// <summary>Shows what the state holds.</summary>
    public void Show()
    {
        AnomalyShrineModel shrine = _state.Shown;
        _header.Show(shrine.Readout, shrine.Title);
        _narrative.SetGlossaryText(shrine.Description, fontSize: 15, baseColor: AstralPalette.TextPrimary);

        NodeChildren.Clear(_choicesCol);
        foreach (ShrineChoiceModel choice in shrine.Choices)
        {
            _choicesCol.AddChild(ShrineChoiceCard.Build(choice, _choose));
        }
    }

    private static void AddBackdrop(ArtLibrary art, Control shrine)
    {
        shrine.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        shrine.MouseFilter = Control.MouseFilterEnum.Stop;

        Control backdrop = AstralUiKit.CreateBackdropLayer(
            art,
            "bg_anomaly_shrine",
            AstralPalette.VoidBg,
            scrimAlpha: 0.44f);
        shrine.AddChild(backdrop);
    }

    // Matte Inset Narrative Tray
    private static GlossaryRichText AddNarrative(VBoxContainer rootCol)
    {
        var descPanel = new PanelContainer();
        descPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 3));
        rootCol.AddChild(descPanel);

        var descMargin = new MarginContainer();
        descMargin.AddThemeConstantOverride("margin_left", 20);
        descMargin.AddThemeConstantOverride("margin_right", 20);
        descMargin.AddThemeConstantOverride("margin_top", 18);
        descMargin.AddThemeConstantOverride("margin_bottom", 18);
        descPanel.AddChild(descMargin);

        var narrative = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        descMargin.AddChild(narrative);
        return narrative;
    }

    // Choices
    private static VBoxContainer AddChoices(VBoxContainer rootCol)
    {
        var choicesHdr = new Label { Text = "CHOOSE YOUR RESPONSE" };
        AstralUiKit.StyleEyebrowLabel(choicesHdr, AstralPalette.TextDim, 10);
        rootCol.AddChild(choicesHdr);

        var choicesCol = new VBoxContainer();
        choicesCol.AddThemeConstantOverride("separation", 10);
        rootCol.AddChild(choicesCol);
        return choicesCol;
    }
}
