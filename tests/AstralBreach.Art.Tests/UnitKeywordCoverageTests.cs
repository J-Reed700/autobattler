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
}
