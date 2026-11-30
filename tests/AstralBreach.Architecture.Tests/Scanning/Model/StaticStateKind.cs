namespace AstralBreach.Architecture.Tests.Scanning.Model;

internal enum StaticStateKind
{
    /// <summary><c>static</c> field that is neither <c>readonly</c> nor <c>const</c>.</summary>
    MutableField,

    /// <summary><c>static event</c>, field-like or with accessors.</summary>
    Event,

    /// <summary><c>static</c> auto-property with a <c>set</c> accessor: a non-readonly static field in disguise.</summary>
    MutableAutoProperty,

    /// <summary><c>static readonly</c> field whose type is an array or a mutable BCL collection: shared state any caller can change.</summary>
    ReadonlyMutableCollection,
}
