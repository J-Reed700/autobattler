namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>What a node's dossier says of it: that the commander can enter it, stands there, cleared it, or can't reach it.</summary>
internal enum ChartNodeStatus
{
    /// <summary>The commander can enter it next.</summary>
    Enterable,

    /// <summary>The commander stands there.</summary>
    Current,

    /// <summary>The commander has been there.</summary>
    Cleared,

    /// <summary>The commander can't enter it next.</summary>
    Locked,
}
