using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay.HoverCard;

/// <summary>One styled line of live combat telemetry inside the floating unit hover card.</summary>
/// <param name="Text">The formatted readout text.</param>
/// <param name="Color">The line's foreground color.</param>
internal sealed record UnitHoverCardLine(string Text, Color Color);
