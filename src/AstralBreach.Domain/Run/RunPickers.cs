using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>The pickers a run draws its offers with, set up from where the run stands.</summary>
internal static class RunPickers
{
    /// <summary>Picks cards for the run's act and commander, weighed by the run's offer history.</summary>
    public static CardOfferPicker CardOffers(RunState state, DeterministicRng rng) =>
        new(state.Setup.Faction, state.ActNumber, state.Offers, rng);

    /// <summary>Picks relics the run doesn't own yet, leaning to the commander's faction.</summary>
    public static UnownedRelicPicker UnownedRelics(RunState state, RunContent content) =>
        new(content.RelicPool, state.Loadout.Relics, state.Setup.Faction);
}
