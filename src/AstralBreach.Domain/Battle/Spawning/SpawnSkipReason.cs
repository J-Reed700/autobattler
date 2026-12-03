namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>Why an enemy that was due never arrived.</summary>
public enum SpawnSkipReason
{
    /// <summary>Every hex of the board was taken, so there was nowhere to put it.</summary>
    NoOpenHex,
}
