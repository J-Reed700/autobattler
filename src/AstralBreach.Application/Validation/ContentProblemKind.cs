namespace AstralBreach.Application.Validation;

public enum ContentProblemKind
{
    /// <summary>An effect names a key that no effect handler executes.</summary>
    UnknownEffectKey = 0,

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

    /// <summary>A list holds fewer entries than the rules that use it need (e.g. a starter deck smaller than a run's least deck).</summary>
    TooFewEntries = 7
}
