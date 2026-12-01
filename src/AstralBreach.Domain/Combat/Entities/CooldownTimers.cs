namespace AstralBreach.Domain.Combat.Entities;

/// <summary>The ticks a unit waits before its next attack, its next move and its skirmisher's next dash.</summary>
internal sealed class CooldownTimers
{
    public double AttackTicks { get; private set; }
    public int MoveTicks { get; private set; }
    public int DashTicks { get; private set; }

    /// <summary>One tick passes: every running timer counts down toward zero and stops there.</summary>
    public void CountDown()
    {
        if (AttackTicks > 0)
        {
            AttackTicks = Math.Max(0.0, AttackTicks - 1.0);
        }

        if (MoveTicks > 0)
        {
            MoveTicks--;
        }

        if (DashTicks > 0)
        {
            DashTicks--;
        }
    }

    public void StartAttack(double ticks)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ticks);
        AttackTicks = ticks;
    }

    public void StartMove(int ticks)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ticks);
        MoveTicks = ticks;
    }

    public void StartDash(int ticks)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ticks);
        DashTicks = ticks;
    }

    /// <summary>Starts the move and attack waits, each only if that timer is not already running.</summary>
    public void StaggerOpening(int moveTicks, double attackTicks)
    {
        if (MoveTicks <= 0)
        {
            StartMove(moveTicks);
        }

        if (AttackTicks <= 0.0)
        {
            StartAttack(attackTicks);
        }
    }
}
