namespace AstralBreach.Domain.Primitives;

/// <summary>
/// The tier of victory a run achieved, distinguishing campaign extraction, Mythic Breach extraction, and clearing the
/// Act 5 Void Dimension.
/// </summary>
public enum RunVictoryTier
{
    /// <summary>The run has not ended in victory.</summary>
    None = 0,

    /// <summary>Extracted after conquering Act 3.</summary>
    Standard = 1,

    /// <summary>Extracted after conquering the Act 4 Mythic Breach.</summary>
    Mythic = 2,

    /// <summary>Conquered the Act 5 Void Dimension.</summary>
    VoidAscendant = 3
}
