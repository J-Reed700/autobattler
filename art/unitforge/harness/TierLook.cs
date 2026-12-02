/// <summary>How each <see cref="Tier"/> stands on the board.</summary>
public static class TierLook
{
    /// <summary>Relative size on the board, so a champion towers over its pack.</summary>
    public static float Size(this Tier tier) => tier switch
    {
        Tier.Elite => 1.1f,
        Tier.Champion => 1.22f,
        _ => 1f,
    };
}
