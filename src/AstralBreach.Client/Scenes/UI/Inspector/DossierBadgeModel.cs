using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A clickable keyword badge, which opens its glossary entry in the Codex.</summary>
/// <param name="Text">What the badge reads.</param>
/// <param name="Accent">The badge's tint.</param>
/// <param name="GlossaryId">The glossary entry the badge opens.</param>
/// <param name="Tooltip">The badge's tooltip, naming the entry it opens.</param>
internal sealed record DossierBadgeModel(string Text, Color Accent, string GlossaryId, string Tooltip);
