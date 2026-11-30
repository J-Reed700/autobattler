using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record EffectSpec(
    string EffectKey,
    int Amount = 0,
    double FluxScaling = 0.0,
    int Radius = 0,
    int Range = 0,
    StatusType? Status = null,
    int StatusStacks = 0,
    DamageType DamageType = DamageType.Flux,
    UnitDefId? SummonUnitDefId = null,
    AugmentDefId? AugmentDefId = null);
