using System.Collections.Frozen;
using AstralBreach.Art.Units.Profile;

namespace AstralBreach.Art.Tests;

/// <summary>Every unit in the game data picks up a faction look from its id, so a typo cannot silently fall back to neutral.</summary>
public sealed class UnitKeywordCoverageTests
{
    /// <summary>Units that are deliberately factionless. Anything else without a faction keyword is a typo.</summary>
    private static readonly FrozenSet<string> FactionlessUnits = new[]
    {
        "breach_trooper",
        "plasma_marksman",
        "neutral_command_turret",
        "neutral_tactician_standard",
        "enemy_swarm_mite",
    }.ToFrozenSet(StringComparer.Ordinal);

    public static TheoryData<string> UnitIds() => UnitPortraitTests.UnitIds();

    [Theory]
    [MemberData(nameof(UnitIds))]
    public void EveryUnitIdMatchesAFactionKeywordOrIsListedAsFactionless(string unitId)
    {
        bool matched = UnitProfileResolver.Resolve(unitId).Faction != UnitFaction.Neutral;
        Assert.Equal(!FactionlessUnits.Contains(unitId), matched);
    }

    [Fact]
    public void EveryKeywordRuleWinsForAtLeastOneShippedUnit()
    {
        string[] unitIds = [.. UnitIds().Cast<object[]>().Select(row => ((string)row[0]).Trim().ToLowerInvariant())];
        AssertEveryRowWins(nameof(UnitKeywords.Factions), UnitKeywords.Factions, unitIds);
        AssertEveryRowWins(nameof(UnitKeywords.Structures), UnitKeywords.Structures, unitIds);
        AssertEveryRowWins(nameof(UnitKeywords.Plans), UnitKeywords.Plans, unitIds);
        AssertEveryRowWins(nameof(UnitKeywords.Weapons), UnitKeywords.Weapons, unitIds);
        AssertEveryRowWins(nameof(UnitKeywords.OffHands), UnitKeywords.OffHands, unitIds);
        AssertEveryRowWins(nameof(UnitKeywords.Heads), UnitKeywords.Heads, unitIds);
        AssertEveryRowWins(nameof(UnitKeywords.Backs), UnitKeywords.Backs, unitIds);
        AssertEveryRowWins(nameof(UnitKeywords.FlyerRoles), UnitKeywords.FlyerRoles, unitIds);
        AssertEveryRowWins(nameof(UnitKeywords.InsectRoles), UnitKeywords.InsectRoles, unitIds);
    }

    [Fact]
    public void SpecificUnitOverridesBeatGenericPrefixes()
    {
        Assert.Equal(InsectRole.Reaver, UnitProfileResolver.Resolve("enemy_brood_mantis").Insect);
        Assert.Equal(OffHandKind.Orb, UnitProfileResolver.Resolve("aegis_bastion_cleric").Loadout.OffHand);
        Assert.Equal(HeadKind.Haloed, UnitProfileResolver.Resolve("aegis_bastion_cleric").Loadout.Head);
        Assert.Equal(HeadKind.Crested, UnitProfileResolver.Resolve("seraphina_solar_vanguard").Loadout.Head);
        Assert.Equal(HeadKind.Crowned, UnitProfileResolver.Resolve("ossuary_plague_tyrant").Loadout.Head);
        Assert.Equal(HeadKind.Hood, UnitProfileResolver.Resolve("ossuary_rot_alchemist").Loadout.Head);
        Assert.Equal(HeadKind.Hood, UnitProfileResolver.Resolve("eclipse_penumbra_stalker").Loadout.Head);
        Assert.Equal(UnitFaction.Void, UnitProfileResolver.Resolve("aegis_corruptor").Faction);
    }

    private static void AssertEveryRowWins<T>(string name, KeywordTable<T> table, string[] unitIds)
        where T : struct
    {
        var winners = new HashSet<int>();
        foreach (string id in unitIds)
        {
            if (table.MatchIndex(id) is int index)
            {
                winners.Add(index);
            }
        }

        var dead = Enumerable.Range(0, table.Count).Where(i => !winners.Contains(i)).Select(table.KeywordAt).ToList();
        Assert.True(dead.Count == 0, $"{name} has unreachable/shadowed keywords: {string.Join(", ", dead)}");
    }
}
