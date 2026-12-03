namespace AstralBreach.Application.Rules;

/// <summary>The figures of the Breach Depth rules the glossary words.</summary>
/// <param name="MinDepth">The shallowest depth a run is played at.</param>
/// <param name="MaxDepth">The deepest depth a run is played at.</param>
/// <param name="WavePulseReduction">How many Clash Pulses sooner the deepest depth brings reinforcement waves.</param>
/// <param name="MarketPriceMultiplier">What the deepest depth multiplies the Void Market's prices by.</param>
/// <param name="EliteBossDepth">The depth at which Elites and Bosses grow stronger.</param>
/// <param name="EliteBossHpMultiplier">What that depth multiplies an Elite's or Boss's HP by.</param>
/// <param name="EliteBossCooldownMultiplier">What that depth multiplies an Elite's or Boss's attack cooldowns by.</param>
public sealed record BreachFigures(
    int MinDepth,
    int MaxDepth,
    int WavePulseReduction,
    double MarketPriceMultiplier,
    int EliteBossDepth,
    double EliteBossHpMultiplier,
    double EliteBossCooldownMultiplier);
