namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>What an act theme restyles around the board: its lights, its sky, and the monoliths' runes.</summary>
internal sealed record BoardBackdrop(LightingRig Lights, SkyBackdrop Sky, PerimeterMonoliths Monoliths);
