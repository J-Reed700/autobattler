namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>How an impact quad bursts. Each value is the number the impact burst shader takes as its burst style.</summary>
internal enum ImpactBurstStyle
{
    Starburst = 0,

    /// <summary>A bioluminescent spore burst.</summary>
    SporeBurst = 1,

    /// <summary>A hex shield ripple.</summary>
    ShieldRipple = 2
}
