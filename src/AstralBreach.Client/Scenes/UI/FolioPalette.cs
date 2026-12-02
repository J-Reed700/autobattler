using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>The colors of an act's folio.</summary>
/// <param name="PaperLight">The folio's lighter paper.</param>
/// <param name="PaperDark">The folio's darker paper.</param>
/// <param name="EdgeTint">The tint of the folio's edge.</param>
/// <param name="Ink">The folio's ink.</param>
internal sealed record FolioPalette(Color PaperLight, Color PaperDark, Color EdgeTint, Color Ink);
