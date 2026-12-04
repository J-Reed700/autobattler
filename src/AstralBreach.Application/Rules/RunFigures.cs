namespace AstralBreach.Application.Rules;

/// <summary>The figures of a run's shape the glossary words.</summary>
/// <param name="FirstAct">The act a run begins in.</param>
/// <param name="LastAct">The act whose boss ends a run.</param>
/// <param name="Breach">The Breach Depth rules.</param>
public sealed record RunFigures(int FirstAct, int LastAct, BreachFigures Breach);
