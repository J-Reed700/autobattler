using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// The runs the characterization plays. The battle autopilot loses most runs early, so the seeds were picked for how
/// far their runs get: one run per commander that reaches the third act, two that win, then a run per commander at a
/// deeper Breach Depth (walking depths 1 to 5) and one in each commander's realtime blitz. Between them they cover both
/// modes, every Breach Depth and every kind of cosmetic ownership. The last runs play thin content, so the fallbacks
/// for short and empty pools are recorded too: two scarce runs whose first shop rerolls before buying, a bare run that
/// reaches a shop with its deck at the minimum size and one that reaches the second act.
/// </summary>
internal static class CharacterizedRuns
{
    public static ImmutableArray<CharacterizedRun> All { get; } =
    [
        Far("kaelen", 0x1D),
        Far("selene", 0x1D),
        Far("solarius", 0x0D),
        Far("vaelis", 0x0E),
        Far("varek", 0x1D),
        Far("vexia", 0x1D),
        Far("solarius", 0x1B),
        Deep("kaelen", 0xC4A2_0003UL, 1, 40),
        Deep("selene", 0xC4A2_0004UL, 2, 41),
        Deep("solarius", 0xC4A2_0005UL, 3, 42),
        Deep("vaelis", 0xC4A2_0006UL, 4, 43),
        Deep("varek", 0xC4A2_0007UL, 5, 44),
        Deep("vexia", 0xC4A2_0008UL, 1, 45),
        Blitz("kaelen", 0xC4A2_0004UL, 50),
        Blitz("selene", 0xC4A2_0005UL, 51),
        Blitz("solarius", 0xC4A2_0006UL, 52),
        Blitz("vaelis", 0xC4A2_0007UL, 53),
        Blitz("varek", 0xC4A2_0008UL, 54),
        Blitz("vexia", 0xC4A2_0009UL, 55),
        Scarce("solarius", 0xC4A2_2001UL, 62),
        Scarce("varek", 0xC4A2_2002UL, 61),
        Bare("selene", 0x0B),
        Bare("solarius", 0x1A),
    ];

    // Far runs were found by scanning seeds from 0xC4A21000 with the scan's index as the rotation.
    private static CharacterizedRun Far(string commander, int index) => new(
        new CommanderDefId(commander), BattleModeKind.TacticalClash, 0xC4A2_1000UL + (ulong)index, 0, CosmeticOwnership.EveryOther, index,
        ContentShape.Full);

    private static CharacterizedRun Deep(string commander, ulong seed, int breachDepth, int rotation) => new(
        new CommanderDefId(commander), BattleModeKind.TacticalClash, seed, breachDepth, CosmeticOwnership.All, rotation, ContentShape.Full);

    private static CharacterizedRun Blitz(string commander, ulong seed, int rotation) => new(
        new CommanderDefId(commander), BattleModeKind.RealtimeBlitz, seed, 0, CosmeticOwnership.None, rotation, ContentShape.Full);

    private static CharacterizedRun Scarce(string commander, ulong seed, int rotation) => new(
        new CommanderDefId(commander), BattleModeKind.TacticalClash, seed, 0, CosmeticOwnership.None, rotation, ContentShape.Scarce);

    // Bare runs were found by scanning seeds from 0xC4A23000 with the scan's index as the rotation.
    private static CharacterizedRun Bare(string commander, int index) => new(
        new CommanderDefId(commander), BattleModeKind.TacticalClash, 0xC4A2_3000UL + (ulong)index, 0, CosmeticOwnership.None, index,
        ContentShape.Bare);
}
