namespace AstralBreach.Application.Rules;

/// <summary>The figures of a run's shape the glossary words.</summary>
/// <param name="FirstAct">The act a run begins in.</param>
/// <param name="LastAct">The final act of a run (the Mythic Breach; Act 3's boss also allows extracting for a standard victory).</param>
/// <param name="Breach">The Breach Depth rules.</param>
public sealed record RunFigures(int FirstAct, int LastAct, BreachFigures Breach);
