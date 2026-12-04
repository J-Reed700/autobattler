using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>The dossier's labels: mono readouts and headings, Chakra Petch names, rules, and text whose keywords open the Codex.</summary>
internal static class DossierLabels
{
    /// <summary>An IBM Plex Mono label, left-aligned.</summary>
    public static Label Mono(string text, int fontSize, Color color, bool bold, int letterSpacing)
    {
        var label = new Label
        {
            Text = text,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(label, fontSize, color, bold, letterSpacing);
        return label;
    }

    /// <summary>The eyebrow over a unit's or card's name.</summary>
    public static Label Eyebrow(string text, Color ink) => Mono(text, 9, ink, bold: true, letterSpacing: 1);

    /// <summary>A plain line of telemetry, such as whom a unit targets.</summary>
    public static Label Line(string text) => Mono(text, 10, AstralPalette.TextDim, bold: false, letterSpacing: 0);

    /// <summary>The heading over a section of cards or badges.</summary>
    public static Label SectionHeader(string text) => Mono(text, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);

    /// <summary>A unit's or card's name in Chakra Petch, wrapping to the dossier's width.</summary>
    public static Label Name(string name)
    {
        var label = new Label
        {
            Text = name,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(label, 15, AstralPalette.TextPrimary, bold: false, letterSpacing: 0);
        label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        return label;
    }

    /// <summary>Text whose keywords open their entries in the Codex.</summary>
    public static GlossaryRichText Glossary(string text, int fontSize)
    {
        var rich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        rich.SetGlossaryText(text, fontSize, AstralPalette.TextSecondary);
        return rich;
    }

    /// <summary>A hairline rule between sections.</summary>
    public static ColorRect HairlineRule() => new()
    {
        MouseFilter = Control.MouseFilterEnum.Ignore,
        CustomMinimumSize = new Vector2(0, 1.0f),
        Color = AstralPalette.Hairline
    };
}
