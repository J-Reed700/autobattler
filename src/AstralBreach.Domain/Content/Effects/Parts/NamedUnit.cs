using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Parts;

/// <summary>A unit definition a part names, with the field that names it, such as <c>Unit</c>.</summary>
public readonly record struct NamedUnit(string Name, UnitDefId Unit);
