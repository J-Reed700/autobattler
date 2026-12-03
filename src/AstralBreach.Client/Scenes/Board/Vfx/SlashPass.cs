namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>Which of a hit's slash arcs is drawn.</summary>
internal enum SlashPass
{
    /// <summary>The arc of the hit itself.</summary>
    Strike,

    /// <summary>The gold arc a critical hit draws across the first, the other way.</summary>
    CriticalEcho
}
