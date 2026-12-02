namespace AstralBreach.Application.Snapshots;

/// <summary>How a won battle offers its major spoils, its relic and its item.</summary>
public enum MajorSpoilsOffer
{
    /// <summary>At most one of them dropped, so there is nothing to choose between.</summary>
    AtMostOne,

    /// <summary>Both dropped and they exclude each other: the player may take only one.</summary>
    EitherOne,

    /// <summary>Both dropped and the player may take both, an apex battle's bonus.</summary>
    Both
}
