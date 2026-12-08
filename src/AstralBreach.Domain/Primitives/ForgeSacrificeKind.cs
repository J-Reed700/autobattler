namespace AstralBreach.Domain.Primitives;

/// <summary>The kind of asset a Forge Ascension tribute destroys on top of its resource price.</summary>
public enum ForgeSacrificeKind
{
    /// <summary>The tribute is paid in Salvage and hull alone.</summary>
    None = 0,

    /// <summary>A card of the run's deck.</summary>
    Card = 1,

    /// <summary>An owned Cybernetic Gear item.</summary>
    Gear = 2,

    /// <summary>An owned relic.</summary>
    Relic = 3
}
