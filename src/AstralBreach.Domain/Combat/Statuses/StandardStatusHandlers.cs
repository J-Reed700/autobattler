namespace AstralBreach.Domain.Combat.Statuses;

/// <summary>Creates the standard set of combat status handlers, one per <see cref="Primitives.StatusType"/>.</summary>
public static class StandardStatusHandlers
{
    public static IReadOnlyList<IStatusEffectHandler> Create() =>
    [
        new PlasmaBurnHandler(),
        new RiftBleedHandler(),
        new StasisHandler(),
        new OverloadHandler(),
        new BlightHandler()
    ];
}
