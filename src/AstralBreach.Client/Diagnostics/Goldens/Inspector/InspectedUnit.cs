using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>A unit the inspector shows, with its definition, the label of its checkpoint and the badges then clicked.</summary>
internal sealed record InspectedUnit(string Label, UnitSnapshot Unit, UnitDefinition Definition, IReadOnlyList<string> Clicks);
