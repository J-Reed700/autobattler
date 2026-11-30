namespace AstralBreach.TestSupport;

/// <summary>
/// Whether a check compares with its checked-in expectation or rewrites it: a golden file (see
/// <see cref="GoldenFolder.AssertMatches"/>), or the architecture tests' baseline. Both read it from their update
/// variable through <see cref="GoldenFolder.ModeFrom"/>, so they share one rule for which values update.
/// </summary>
public enum GoldenMode
{
    /// <summary>Fail on any difference from the golden, writing the generated text beside it.</summary>
    Compare,

    /// <summary>Rewrite the golden with the generated text.</summary>
    Update,
}
