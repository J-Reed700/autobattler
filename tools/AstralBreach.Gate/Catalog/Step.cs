using System.Collections.Immutable;
using AstralBreach.Gate.Inputs;

namespace AstralBreach.Gate.Catalog;

/// <summary>One check of the gate: what it runs and every input that can change its outcome.</summary>
internal sealed record Step(StepId Id, StepAction Action, ImmutableArray<StepInput> Inputs)
{
    public bool UsesGodot => Action is GodotScript;
}
