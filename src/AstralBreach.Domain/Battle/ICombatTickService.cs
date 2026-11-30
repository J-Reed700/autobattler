namespace AstralBreach.Domain.Battle;

public interface ICombatTickService
{
    void StepTick(BattleAggregate battle);
}
