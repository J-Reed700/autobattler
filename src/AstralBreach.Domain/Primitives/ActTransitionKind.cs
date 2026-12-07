namespace AstralBreach.Domain.Primitives;

/// <summary>
/// Which threshold follows an act boss victory: an ordinary advance, the post-Act 3 Breach Threshold, or the post-Act 4
/// Void Portal into the Void Dimension.
/// </summary>
public enum ActTransitionKind
{
    /// <summary>Ordinary transition between campaign acts (Acts 1→2 and 2→3); extraction is not offered.</summary>
    Standard = 0,

    /// <summary>Post-Act 3 Breach Threshold: extract for a Standard victory or descend into Act 4.</summary>
    BreachThreshold = 1,

    /// <summary>Post-Act 4 Void Portal: extract for a Mythic victory or enter the Act 5 Void Dimension.</summary>
    VoidPortal = 2
}
