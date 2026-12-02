using AstralBreach.Application.Ports;
using AstralBreach.Domain.Combat.Abilities;

namespace AstralBreach.Application.Validation;

/// <summary>
/// Checks a loaded catalog before anything runs on it: the source loaded cleanly, the effect executor has a rule
/// for every kind of effect part, every trigger that listens for an event is scoped only by what the event is
/// about, the tier unlocks a promotion needs are there once each, every ID reference resolves, and every list
/// holds what its owner needs to work. A definition that holds another definition rather than its ID, such as a
/// unit's innate triggers, had that reference resolved by the loader, which reports one that names nothing.
/// Doctrine triggers stay with doctrines: each encounter's doctrine has its one bearer, and nothing the player can
/// be given names a doctrine trigger. Each side has exactly one Swarm summon. All problems come back in one report
/// so a single failed start lists everything that needs fixing.
/// </summary>
public sealed class ContentValidator
{
    private readonly IReadOnlySet<Type> _supportedEffectKinds;

    public ContentValidator(IReadOnlySet<Type> supportedEffectKinds)
    {
        _supportedEffectKinds = supportedEffectKinds ?? throw new ArgumentNullException(nameof(supportedEffectKinds));
    }

    /// <summary>Validates against the effect executor every battle is built with.</summary>
    public static ContentValidator CreateDefault() => new(new EffectExecutor().SupportedKinds);

    /// <summary>
    /// The catalog a load produced, once it validates clean. It is the one way to a loaded catalog, so nothing
    /// runs on content with a problem.
    /// </summary>
    /// <exception cref="ContentValidationException">The content has problems; the message lists every one.</exception>
    public TCatalog ValidCatalog<TCatalog>(LoadedContent<TCatalog> content)
        where TCatalog : IContentCatalog
    {
        Validate(content).ThrowIfInvalid();
        return content.Catalog;
    }

    /// <summary>Validates what a load produced: its problems come first, then the checks on its catalog.</summary>
    public ContentValidationReport Validate<TCatalog>(LoadedContent<TCatalog> content)
        where TCatalog : IContentCatalog
    {
        ArgumentNullException.ThrowIfNull(content);

        return new ContentValidationRun(content.Catalog, content.Sources, content.Problems, _supportedEffectKinds).Execute();
    }
}
