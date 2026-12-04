namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>How deep a picked Breach Depth reads on the title's stepper.</summary>
internal enum BreachDepthTier
{
    /// <summary>The shallowest depth, the standard breach.</summary>
    Surface,

    /// <summary>A depth between the shallowest and the deepest.</summary>
    Breached,

    /// <summary>The deepest depth.</summary>
    Deepest,
}
