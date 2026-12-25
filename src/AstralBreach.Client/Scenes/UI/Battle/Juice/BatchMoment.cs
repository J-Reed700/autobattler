namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>Something a batch of battle events did that the screen answers with a sound or a bark.</summary>
internal enum BatchMoment
{
    Attack,
    Crit,
    BigPlayerHit,
    Damage,
    ShieldBreak,
    Death,
    HeroDeploy,
    EnemyWave,
    StatusProc,
    Promote,
    CommanderDamaged,
    Cast,
    ShieldGain,
    BossPhaseShift,
    KnockbackCollision
}
