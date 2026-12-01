using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.ActTransition;

/// <summary>
/// Act transition states the seeded run can't reach quickly, each made from the transition's real snapshot by changing
/// only what the state needs.
/// </summary>
internal static class TransitionSnapshots
{
    private const int SecondAct = 2;
    private const int ThirdAct = 3;
    private const int DeeperBreach = 2;

    // A quarter of the hull: below the share that turns the readiness strip's hull red.
    private const int LowHullDivisor = 4;

    // A round hull and exactly the share of it, 35%, at which the readiness strip's hull turns red.
    private const int RoundHull = 100;
    private const int RedLineHp = 35;

    /// <summary>The transition the snapshot holds.</summary>
    /// <exception cref="InvalidOperationException">The snapshot holds none.</exception>
    public static ActTransitionSnapshot Pending(RunSnapshot transition) =>
        transition.PhaseState.PendingActTransition ?? throw new InvalidOperationException("The snapshot has no act transition to change.");

    /// <summary>The second act cleared instead of the first, at a deeper Breach, with the third act ahead.</summary>
    public static RunSnapshot SecondActCleared(RunSnapshot transition) => With(
        transition with
        {
            Settings = transition.Settings with { BreachDepth = DeeperBreach },
            Progress = transition.Progress with { ActNumber = SecondAct },
        },
        Pending(transition) with { CompletedActNumber = SecondAct, NextActNumber = ThirdAct });

    /// <summary>The act granting no Salvage and no max HP, with the commander's hull down to a quarter.</summary>
    public static RunSnapshot ScantAwards(RunSnapshot transition) => With(
        transition with { Commander = transition.Commander with { CurrentHp = transition.Commander.MaxHp / LowHullDivisor } },
        Pending(transition) with { Awards = Pending(transition).Awards with { SalvageAwarded = 0, MaxHpBonus = 0 } });

    /// <summary>The commander's hull at exactly the share of a round hull that turns the readiness strip's hull red.</summary>
    public static RunSnapshot HullAtRedLine(RunSnapshot transition) =>
        transition with { Commander = transition.Commander with { CurrentHp = RedLineHp, MaxHp = RoundHull } };

    /// <summary>The boss's relics with <paramref name="relic"/> offered ahead of them.</summary>
    public static RunSnapshot OfferingFirst(RunSnapshot transition, RelicDefId relic) =>
        With(transition, Pending(transition) with { RelicChoices = [relic, .. Pending(transition).RelicChoices] });

    /// <summary>The transition with no relic on offer.</summary>
    public static RunSnapshot NoRelics(RunSnapshot transition) => With(transition, Pending(transition) with { RelicChoices = [] });

    /// <summary>The transition with no trophy dropped.</summary>
    public static RunSnapshot NoTrophy(RunSnapshot transition) => With(transition, Pending(transition) with { CosmeticReward = null });

    private static RunSnapshot With(RunSnapshot transition, ActTransitionSnapshot pending) =>
        transition with { PhaseState = transition.PhaseState with { PendingActTransition = pending } };
}
