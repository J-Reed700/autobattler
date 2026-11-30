using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// Runs Solar while the battle's polarity is Solar and Umbral otherwise.
/// </summary>
public sealed record PolarityStep(EffectStep Solar, EffectStep Umbral) : EffectStep
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Solar), Solar), new(nameof(Umbral), Umbral)];
}
