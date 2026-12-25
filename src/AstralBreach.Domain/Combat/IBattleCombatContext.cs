namespace AstralBreach.Domain.Combat;

/// <summary>
/// What ability effects and trigger rules may ask of a battle, and have it do.
/// </summary>
public interface IBattleCombatContext : IBattleCombatView, IEffectCombatSink
{
}
