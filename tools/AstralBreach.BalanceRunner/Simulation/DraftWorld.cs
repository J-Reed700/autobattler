using System.Collections.Frozen;
using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>What a drafted run can meet and win: the encounters of each campaign slot and the relic pools of its rewards.</summary>
internal sealed class DraftWorld
{
    private readonly FrozenDictionary<(int Act, EncounterTier Tier), ImmutableArray<EncounterDefinition>> _encountersBySlot;

    private DraftWorld(
        FrozenDictionary<(int Act, EncounterTier Tier), ImmutableArray<EncounterDefinition>> encountersBySlot,
        RewardRelicPools rewardRelics)
    {
        _encountersBySlot = encountersBySlot;
        RewardRelics = rewardRelics;
    }

    /// <summary>The boss and rare relics, each ordered by id.</summary>
    public RewardRelicPools RewardRelics { get; }

    /// <summary>The world <paramref name="catalog"/> defines.</summary>
    public static DraftWorld Create(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        FrozenDictionary<(int Act, EncounterTier Tier), ImmutableArray<EncounterDefinition>> encountersBySlot = catalog.Encounters.Values
            .GroupBy(e => (e.ActNumber, e.Tier))
            .ToFrozenDictionary(
                g => g.Key,
                g => g.OrderBy(e => e.Id.Value, StringComparer.Ordinal).ToImmutableArray());

        return new DraftWorld(
            encountersBySlot,
            new RewardRelicPools(
                DraftPools.RelicsOf(catalog, RelicRarity.Boss),
                DraftPools.RelicsOf(catalog, RelicRarity.Rare)));
    }

    /// <summary>The encounters a run can draw for <paramref name="fight"/>, ordered by id; a slot without any throws.</summary>
    public ImmutableArray<EncounterDefinition> EncountersFor(CampaignFight fight) =>
        _encountersBySlot.TryGetValue((fight.Act, fight.Tier), out ImmutableArray<EncounterDefinition> encounters) && !encounters.IsEmpty
            ? encounters
            : throw new KeyNotFoundException($"The content has no {fight.Tier} encounter for act {fight.Act}, which the draft campaign fights.");
}
