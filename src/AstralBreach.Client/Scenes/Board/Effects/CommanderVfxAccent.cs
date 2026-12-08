using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>The player commander's equipped cosmetic colors echoed into deploy, attack, cast and death VFX.</summary>
internal readonly record struct CommanderVfxAccent(Color Primary, Color Secondary);
