namespace AstralBreach.Domain.Content;

/// <summary>The rules a breach depth adds, one per depth after the standard breach, in depth order.</summary>
public enum BreachDepthRuleKind
{
    /// <summary>Every enemy has more Max HP (<see cref="BreachEnemyModifiers.HpMultiplier"/>).</summary>
    ReinforcedVanguard,

    /// <summary>Every enemy's Attack and Flux are higher (<see cref="BreachEnemyModifiers.DamageMultiplier"/>).</summary>
    HardenedOrdnance,

    /// <summary>The Void Market costs more and the run starts with less Salvage.</summary>
    VolatileEconomy,

    /// <summary>Reinforcement waves arrive sooner (<see cref="BreachEnemyModifiers.WavePulseReduction"/>).</summary>
    AcceleratedWaves,

    /// <summary>Elites and bosses are tougher and quicker, and the Commander starts with less Max HP.</summary>
    AstralSingularity
}
