namespace AstralBreach.Application.Rules;

/// <summary>What each combat status does.</summary>
public sealed record StatusFigures(
    PlasmaBurnFigures PlasmaBurn,
    int RiftBleedDamagePerStack,
    StasisFigures Stasis,
    OverloadFigures Overload,
    BlightFigures Blight);
