namespace AstralBreach.Domain.Primitives;

/// <summary>The faction a card, relic or commander belongs to; <see cref="Neutral"/> fits every commander's run.</summary>
public enum FactionTag
{
    Neutral = 0,
    Aegis = 1,
    Ossuary = 2,
    Chrono = 3,
    Forge = 4,
    Eclipse = 5,
    Kinetic = 6
}
