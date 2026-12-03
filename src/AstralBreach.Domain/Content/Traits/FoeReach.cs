namespace AstralBreach.Domain.Content.Traits;

/// <summary>Which of the other side's living units a synergy that strikes at them reaches.</summary>
public enum FoeReach
{
    /// <summary>Every foe, in arrival order.</summary>
    EveryFoe = 0,

    /// <summary>The foes other than their commander that stand in the board's middle columns, where the lines meet.</summary>
    FrontlineFoes = 1,

    /// <summary>The foe other than their commander that arrived first; their commander once none other is left.</summary>
    FirstFoe = 2,
}
