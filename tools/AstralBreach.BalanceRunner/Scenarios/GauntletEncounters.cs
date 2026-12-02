using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Scenarios;

/// <summary>The fixed set of encounters the unit and card suites fight: a skirmish, an elite and a boss from each of the acts the gauntlet fights.</summary>
internal static class GauntletEncounters
{
    private static readonly ImmutableArray<EncounterDefId> CuratedIds =
    [
        new("enc_01_skirmish"),
        new("enc_elite_iron_phalanx"),
        new("enc_03_obsidian_warden"),
        new("enc_act2_slag_foundry"),
        new("enc_act2_elite_crucible_guard"),
        new("enc_act2_boss_forge_colossus")
    ];

    /// <summary>The gauntlet as <paramref name="catalog"/> defines it, in fight order; an encounter the catalog lacks throws.</summary>
    public static ImmutableArray<EncounterDefinition> Resolve(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return [.. CuratedIds.Select(catalog.GetEncounter)];
    }
}
