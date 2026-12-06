using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>Checks the effects content runs: that the executor has a rule for each part, and that no ability or order misuses them.</summary>
internal sealed class EffectChecks
{
    private readonly ContentProblemLog _log;
    private readonly IContentCatalog _catalog;
    private readonly ReferenceChecks _references;
    private readonly IReadOnlySet<Type> _supportedEffectKinds;

    public EffectChecks(ContentProblemLog log, IContentCatalog catalog, ReferenceChecks references, IReadOnlySet<Type> supportedEffectKinds)
    {
        _log = log;
        _catalog = catalog;
        _references = references;
        _supportedEffectKinds = supportedEffectKinds;
    }

    /// <summary>Checks every part of the steps, naming each problem by the path of the part and the field at fault.</summary>
    public void Effects(string location, IReadOnlyList<EffectStep> steps)
    {
        foreach ((string at, EffectPart part) in steps.SelectMany((step, i) => step.FlattenAt($"{location}[{i}]")))
        {
            if (!_supportedEffectKinds.Contains(part.GetType()))
            {
                _log.Report(ContentProblemKind.UnsupportedEffectKind, at, part.GetType().Name);
            }

            foreach ((string field, UnitDefId unit) in part.UnitsNamed)
            {
                _references.Reference($"{at}.{field}", unit, _catalog.Units);
            }
        }
    }

    /// <summary>A unit's active ability must not refill a whole mana pool for free, which recasts without end; each such action is reported.</summary>
    public void NoManaLoop(string location, UnitDefinition unit)
    {
        foreach ((string at, string kind) in UnitManaLoops.In(unit, location))
        {
            _log.Report(ContentProblemKind.UnitManaLoop, at, kind);
        }
    }

    /// <summary>An alternate ability of <paramref name="unit"/> (such as a boss phase ability) must not refill a whole mana pool for free.</summary>
    public void NoManaLoop(string location, UnitDefinition unit, AbilityDefinition ability)
    {
        foreach ((string at, string kind) in UnitManaLoops.InAbility(unit.BaseStats.Mana.Max, ability, location))
        {
            _log.Report(ContentProblemKind.UnitManaLoop, at, kind);
        }
    }

    /// <summary>
    /// An order card is played for its order effects and no other card type runs them, so an order card must
    /// have them and any other card must not.
    /// </summary>
    public void OrderEffects(string location, CardDefinition card)
    {
        bool isOrder = card.Play.CardType == CardType.Order;
        if (isOrder && card.Play.OrderEffects is null)
        {
            _log.Report(ContentProblemKind.MissingEffectField, location, string.Empty);
        }
        else if (!isOrder && card.Play.OrderEffects is not null)
        {
            _log.Report(ContentProblemKind.OrderEffectsOnNonOrderCard, location, card.Play.CardType.ToString());
        }

        Effects(location, card.Play.OrderEffects ?? []);
    }
}
