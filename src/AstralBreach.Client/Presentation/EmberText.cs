using System.Globalization;

namespace AstralBreach.Client.Presentation;

/// <summary>Single owner of the Ember resource glyph (U+2739 in AstralSymbols.ttf) and its player-facing labels.</summary>
public static class EmberText
{
    /// <summary>The monochrome flame glyph bundled in AstralSymbols.ttf.</summary>
    public const string Glyph = "✹";

    /// <summary>The cue on a hand card when the player has enough Energy but not enough Ember.</summary>
    public const string Need = $"NEED {Glyph}";

    /// <summary>An Ember cost pill on a card, e.g. "✹2".</summary>
    public static string Cost(int embers) => string.Create(CultureInfo.InvariantCulture, $"{Glyph}{embers}");

    /// <summary>An Ember grant tag on a card footer, e.g. "+✹1".</summary>
    public static string Granted(int embers) => string.Create(CultureInfo.InvariantCulture, $"+{Glyph}{embers}");

    /// <summary>The battle HUD pill text for <paramref name="embers"/>, e.g. "✹ 0 EMBERS" or "✹ 1 EMBER".</summary>
    public static string Pill(int embers) => string.Create(CultureInfo.InvariantCulture, $"{Glyph} {embers} {Unit(embers).ToUpperInvariant()}");

    /// <summary>The card dossier badge for a card granting <paramref name="embers"/>, e.g. "+✹1 EMBER" or "+✹2 EMBERS".</summary>
    public static string GrantedBadge(int embers) => string.Create(CultureInfo.InvariantCulture, $"{Granted(embers)} {Unit(embers).ToUpperInvariant()}");

    /// <summary>Singular "Ember" or plural "Embers" for <paramref name="count"/>.</summary>
    public static string Unit(int count) => count == 1 ? "Ember" : "Embers";
}
