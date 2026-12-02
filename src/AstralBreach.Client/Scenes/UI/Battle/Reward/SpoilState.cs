namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>Where a major spoil stands in the reward.</summary>
internal enum SpoilState
{
    /// <summary>The player can still claim it.</summary>
    Open,

    /// <summary>The player claimed it.</summary>
    Claimed,

    /// <summary>The player gave it up by claiming the other major spoil, which excludes it.</summary>
    Forfeited
}
