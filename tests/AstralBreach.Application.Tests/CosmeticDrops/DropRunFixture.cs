using System.Collections.Immutable;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.CosmeticDrops;

/// <summary>
/// The drop tests' runs, played once for the test class on the real content. Each run is a new player's, whose profile
/// collects every fight's drop through <see cref="BattleCompleter"/>.
/// </summary>
public sealed class DropRunFixture
{
    /// <summary>Wins all three acts, and every kind of fight on the way.</summary>
    internal static readonly DropRun CampaignVictory = new(new CommanderDefId("solarius"), BattleModeKind.TacticalClash, 0x5EED102EUL, RotationOffset: 2);

    /// <summary>
    /// Campaign victory covering every fight kind plus runs by different commanders on different seeds and in both
    /// modes, so every kind of fight is won and some are lost.
    /// </summary>
    private static readonly ImmutableArray<DropRun> Runs =
    [
        CampaignVictory,
        new(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, 0x5EED1001UL, RotationOffset: 4),
        new(new CommanderDefId("vexia"), BattleModeKind.RealtimeBlitz, 0x5EED2002UL, RotationOffset: 3),
        new(new CommanderDefId("kaelen"), BattleModeKind.RealtimeBlitz, 0x5EED1001UL, RotationOffset: 1)
    ];

    public DropRunFixture()
    {
        Catalog = ShippedContent.Catalog;
        var fights = new List<FightDrop>();
        foreach (DropRun run in Runs)
        {
            var recorder = new FightDropRecorder(MetaProgression.Load(new InMemoryMetaRepository(), Catalog).Progression);
            run.Play(Catalog, new InMemoryRunRepository(), recorder.Complete, static _ => false);
            fights.AddRange(recorder.Fights);
        }

        Fights = fights;
    }

    internal JsonContentCatalog Catalog { get; }

    internal IReadOnlyList<FightDrop> Fights { get; }
}
