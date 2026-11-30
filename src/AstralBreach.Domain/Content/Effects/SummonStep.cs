using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// Summons Count units of Unit for the acting faction on the open hexes nearest At.
/// </summary>
public sealed record SummonStep(UnitDefId Unit, int Count, HexPoint At) : EffectStep
{
    public override IEnumerable<NamedUnit> UnitsNamed => [new(nameof(Unit), Unit)];
}
