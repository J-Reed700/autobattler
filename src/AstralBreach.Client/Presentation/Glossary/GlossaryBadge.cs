using Godot;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>How a glossary entry's card announces it: the line under its title, and the color it is drawn in.</summary>
/// <param name="Meta">The line under the title.</param>
/// <param name="Accent">The color of the card's edge and title.</param>
internal sealed record GlossaryBadge(string Meta, Color Accent);
