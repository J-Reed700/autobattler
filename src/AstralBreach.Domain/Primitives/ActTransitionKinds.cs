namespace AstralBreach.Domain.Primitives;

/// <summary>What each act transition offers the player, answered once so no screen or rule works it out again.</summary>
public static class ActTransitionKinds
{
    /// <summary>Whether a transition of <paramref name="kind"/> lets the player extract and claim victory instead of going on.</summary>
    public static bool OffersExtraction(ActTransitionKind kind) => kind switch
    {
        ActTransitionKind.Standard => false,
        ActTransitionKind.BreachThreshold or ActTransitionKind.VoidPortal => true,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Undefined act transition kind.")
    };
}
