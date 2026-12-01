namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>How a header count is colored.</summary>
internal enum SummaryTone
{
    /// <summary>The deck's size, in the primary text color.</summary>
    Primary,

    /// <summary>A count of one card type, in the secondary text color.</summary>
    Secondary,

    /// <summary>A holding the run has some of, lit in brass.</summary>
    Stocked,

    /// <summary>A holding the run has none of, muted.</summary>
    Empty
}
