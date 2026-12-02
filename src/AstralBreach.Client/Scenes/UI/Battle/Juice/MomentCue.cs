namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>A center-screen moment callout: its headline and its accent.</summary>
internal sealed record MomentCue(string Headline, BattleTone Tone)
{
    /// <summary>The callout of a boss in the fight, whether it stands on the field as the battle opens or arrives later.</summary>
    public static MomentCue BossContact => new("BOSS CONTACT", BattleTone.EnemyAccent);
}
