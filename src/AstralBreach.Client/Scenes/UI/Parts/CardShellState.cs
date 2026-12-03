namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>Whether a card shell holds something to take.</summary>
internal enum CardShellState
{
    /// <summary>It does; the shell is raised.</summary>
    Open,

    /// <summary>It holds nothing; the shell is sunk, greyed and flat.</summary>
    Closed
}
