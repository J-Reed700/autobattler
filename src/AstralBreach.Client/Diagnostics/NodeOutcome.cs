namespace AstralBreach.Client.Diagnostics;

/// <summary>Where the client ended up after the driver resolved one map node.</summary>
public enum NodeOutcome
{
    BackOnMap,
    NextAct,
    RunEnded
}
