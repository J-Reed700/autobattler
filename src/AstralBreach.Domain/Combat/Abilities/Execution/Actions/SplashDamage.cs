using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// The splash of a detonation: half its damage, at least 1, to each other living enemy within the radius of the
/// centre. Splash hits are not the step's hits, so riders do not see them.
/// </summary>
internal static class SplashDamage
{
    // Splash is the detonation's damage divided by this, so the detonated unit takes the brunt, but it always
    // lands for something.
    private const int SplashDivisor = 2;
    private const int MinimumSplash = 1;

    public static void Around(StepRun run, Unit detonated, HexCoord? center, int radius, int damage, DamageType damageType)
    {
        if (radius < 1 || center is not HexCoord hex)
        {
            return;
        }

        int splash = Math.Max(MinimumSplash, damage / SplashDivisor);
        List<Unit> nearby = UnitQueries.WithinRadius(run.Battle, run.Context.EnemyFaction, hex, radius);
        foreach (Unit victim in nearby.Where(unit => unit.Id != detonated.Id && unit.IsAlive))
        {
            run.Battle.DealDamage(run.Context.SourceId, victim.Id, splash, damageType, isAbilityDamage: true);
        }
    }
}
