using Godot;

namespace AstralBreach.Client.Scenes.Board.Lighting;

/// <summary>The three RGB colors the astral sky shader blends its void, nebula and highlights from.</summary>
internal readonly record struct SkyPalette(Vector3 Indigo, Vector3 Violet, Vector3 Cyan);
