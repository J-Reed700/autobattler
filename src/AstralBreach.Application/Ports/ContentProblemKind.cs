namespace AstralBreach.Application.Ports;

public enum ContentProblemKind
{
    /// <summary>An effect holds a kind of part that the effect executor has no rule for.</summary>
    UnsupportedEffectKind = 0,

    /// <summary>A trigger listens for an event kind that no domain event declares.</summary>
    UnknownEventKind = 1,

    /// <summary>A trigger has effects but no event kind, so the effects can never fire.</summary>
    MissingEventKind = 2,

    /// <summary>An ID reference points at a definition that is not in the catalog.</summary>
    DanglingReference = 3,

    /// <summary>A definition lacks a reference its type requires (e.g. a Unit card without a unit).</summary>
    MissingReference = 4,

    /// <summary>A catalog entry is stored under a key that differs from its definition's own ID.</summary>
    KeyMismatch = 5,

    /// <summary>A card prints a negative Energy or Star cost, which the cost floor in play would otherwise hide.</summary>
    NegativeCost = 6,

    /// <summary>
    /// A list holds fewer entries than the rules that use it need (e.g. a starter deck smaller than a run's least
    /// deck, or an ability with no effect steps).
    /// </summary>
    TooFewEntries = 7,

    /// <summary>An effect part in the content files names a kind the loader does not know.</summary>
    UnknownEffectKind = 8,

    /// <summary>An effect part, or a unit, ability, card or augment, has a field it does not have.</summary>
    UnknownField = 9,

    /// <summary>
    /// An effect part lacks a field its kind requires, or a definition that holds effects lacks its effect list;
    /// an order card without order effects is one.
    /// </summary>
    MissingEffectField = 10,

    /// <summary>An effect field in the content files holds the wrong type of value, or a name its type does not have.</summary>
    WrongEffectFieldType = 11,

    /// <summary>An effect field in the content files holds a value outside the range its kind allows.</summary>
    EffectValueOutOfRange = 12,

    /// <summary>An effect part in the content files names one field twice, so which value counts is unclear.</summary>
    DuplicateEffectField = 13,

    /// <summary>A card that is not an order card has order effects, which only an order card runs; the value is its card type.</summary>
    OrderEffectsOnNonOrderCard = 14
}
