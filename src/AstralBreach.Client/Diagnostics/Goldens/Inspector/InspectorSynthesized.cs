using System.Collections.ObjectModel;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>
/// The states no seeded battle reaches, each a battle's unit with one field changed: Overload and a spent status,
/// and a unit with no traits. Overload is spent by the very hit that brings it, so a battle never shows it.
/// </summary>
internal sealed class InspectorSynthesized
{
    private readonly IReadOnlyList<InspectedUnit> _real;

    /// <param name="real">The battles' units, which the synthesized states change.</param>
    public InspectorSynthesized(IReadOnlyList<InspectedUnit> real)
    {
        _real = real;
    }

    /// <summary>Each state in the order the scene shows them.</summary>
    public IEnumerable<InspectedUnit> All() => Conditions();

    private IEnumerable<InspectedUnit> Conditions()
    {
        InspectedUnit trooper = _real.First(u => u.Unit.Condition.Statuses.Count == 4);
        var statuses = new Dictionary<StatusType, int>(trooper.Unit.Condition.Statuses)
        {
            [StatusType.Overload] = 2,
        };

        // A spent status leaves the unit's statuses, as the Domain's StatusContainer removes it.
        statuses.Remove(StatusType.Blight);
        UnitSnapshot overloaded = trooper.Unit with { Condition = trooper.Unit.Condition with { Statuses = new ReadOnlyDictionary<StatusType, int>(statuses) } };
        yield return Synthesized(trooper, "the trooper with Overload added and its Blight spent", overloaded, trooper.Definition, "OVL 2");
        yield return Synthesized(trooper, "the trooper with an empty list of traits", WithTraits(trooper.Unit, []), trooper.Definition);
    }

    private static InspectedUnit Synthesized(InspectedUnit real, string label, UnitSnapshot unit, UnitDefinition definition, params string[] clicks) =>
        real with { Label = $"synthesized: {label}", Unit = unit, Definition = definition, Clicks = clicks };

    private static UnitSnapshot WithTraits(UnitSnapshot unit, IReadOnlyList<UnitTrait> traits) =>
        unit with { Profile = unit.Profile with { Traits = traits } };
}
