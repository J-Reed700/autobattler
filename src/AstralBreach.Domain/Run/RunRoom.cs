using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Where the run is: its phase together with the state that phase's screen needs. Each phase is a room type that holds
/// exactly its own state, so a phase without its state, or a state outside its phase, can't be built.
/// </summary>
internal abstract record RunRoom
{
    public abstract RunPhase Phase { get; }
}
