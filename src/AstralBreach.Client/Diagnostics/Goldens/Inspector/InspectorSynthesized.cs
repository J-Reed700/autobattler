using System.Collections.ObjectModel;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>
/// The states no seeded battle reaches, each a battle's unit with one field changed: a promoted unit with no summary
/// unlocked, definitions that describe only one tier, Overload and a spent status, and a unit with no traits. A
/// promotion always unlocks a summary, no definition describes only one tier, and Overload is spent by the very hit
/// that brings it, so a battle never shows them.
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
    public IEnumerable<InspectedUnit> All()
    {
        InspectedUnit first = Interceptor(1);
        InspectedUnit veteran = Interceptor(2);
        InspectedUnit apex = Interceptor(3);
        yield return WithoutSummary(veteran, "the tier 2 interceptor with no summary unlocked", veteran.Definition);
        yield return WithoutSummary(apex, "the tier 3 interceptor with no summary unlocked", apex.Definition);
        yield return WithoutSummary(apex, "a tier 3 unit with no summary unlocked, described only at tier 2", OnlyTier2(apex.Definition));
        yield return WithoutSummary(veteran, "a tier 2 unit with no summary unlocked, described only at tier 3", OnlyTier3(veteran.Definition));
        InspectedUnit drone = _real.First(u => u.Unit.Profile.DefId.Value == "bone_drone" && u.Unit.Loadout.Tier == 2);
        yield return WithoutSummary(drone, "the tier 2 bone drone with no summary unlocked", drone.Definition);
        yield return Synthesized(first, "a tier 1 unit described only at tier 2", first.Unit, OnlyTier2(first.Definition));
        yield return Synthesized(first, "a tier 1 unit described only at tier 3", first.Unit, OnlyTier3(first.Definition));
        foreach (InspectedUnit unit in Conditions())
        {
            yield return unit;
        }
    }

    private IEnumerable<InspectedUnit> Conditions()
    {
        InspectedUnit trooper = _real.First(u => u.Unit.Condition.Statuses.Count == 4);
        var statuses = new Dictionary<StatusType, int>(trooper.Unit.Condition.Statuses)
        {
            [StatusType.Overload] = 2,
            [StatusType.Blight] = 0,
        };
        UnitSnapshot overloaded = trooper.Unit with { Condition = trooper.Unit.Condition with { Statuses = new ReadOnlyDictionary<StatusType, int>(statuses) } };
        yield return Synthesized(trooper, "the trooper with Overload added and its Blight spent", overloaded, trooper.Definition, "OVL 2");
        yield return Synthesized(trooper, "the trooper with no traits", WithTraits(trooper.Unit, null), trooper.Definition);
        yield return Synthesized(trooper, "the trooper with an empty list of traits", WithTraits(trooper.Unit, []), trooper.Definition);
    }

    private InspectedUnit Interceptor(int tier) =>
        _real.First(u => u.Unit.Profile.DefId.Value == "kinetic_vector_interceptor" && u.Unit.Loadout.Tier == tier);

    private static InspectedUnit WithoutSummary(InspectedUnit real, string label, UnitDefinition definition) =>
        Synthesized(real, label, real.Unit with { Loadout = real.Unit.Loadout with { UnlockedTierSummary = null } }, definition);

    private static InspectedUnit Synthesized(InspectedUnit real, string label, UnitSnapshot unit, UnitDefinition definition, params string[] clicks) =>
        real with { Label = $"synthesized: {label}", Unit = unit, Definition = definition, Clicks = clicks };

    private static UnitDefinition OnlyTier2(UnitDefinition definition) =>
        definition with { Promotion = definition.Promotion with { Tier3BonusSummary = null } };

    private static UnitDefinition OnlyTier3(UnitDefinition definition) =>
        definition with { Promotion = definition.Promotion with { Tier2BonusSummary = null } };

    private static UnitSnapshot WithTraits(UnitSnapshot unit, IReadOnlyList<UnitTrait>? traits) =>
        unit with { Profile = unit.Profile with { Traits = traits } };
}
