namespace AstralBreach.Domain.Combat.Policies;

public interface IMovementPolicy
{
    MovementDecision DecideMove(MovementSituation situation);
}
