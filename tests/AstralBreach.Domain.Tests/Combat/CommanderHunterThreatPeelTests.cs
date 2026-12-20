using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// A Commander Hunter peeled by threat turns on the enemy that threatens it most, never on a Commander, and every other
/// enemy stays in the running wherever it stands in the list, before a Commander or after one.
/// </summary>
public sealed class CommanderHunterThreatPeelTests
{
    private const double Peel = ThreatTuning.CommanderHunterPeelThreshold;

    private static readonly HexCoord HunterHex = HexCoord.FromOffset(3, 2);

    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    /// <summary>The hunter's pick among foes standing in this order, each seeded with its threat; every foe is in reach.</summary>
    private static UnitId? PeelTarget(params (Unit Foe, double Threat)[] foes)
    {
        Unit hunter = NewUnit(99, Faction.Enemy).Targeting(TargetingPriority.CommanderHunter).WithRange(6).Build();
        var threat = new ThreatTable();
        var enemies = new List<PositionedUnit>(foes.Length);
        for (int i = 0; i < foes.Length; i++)
        {
            threat.SeedSquadThreat([hunter], foes[i].Foe.Id, foes[i].Threat);
            enemies.Add(new PositionedUnit(foes[i].Foe, HexCoord.FromOffset(0, i)));
        }

        var context = new TargetingContext(new PositionedUnit(hunter, HunterHex), enemies, [], threat);
        return ThreatTargetEvaluator.TrySelectByThreat(context, enemies)?.Target.Unit.Id;
    }

    private static Unit Commander(int id) => NewUnit(id, Faction.Player).OfClass(UnitClass.Commander).Build();

    private static Unit Soldier(int id) => NewUnit(id, Faction.Player).Build();

    [Fact]
    public void AnEnemyListedBeforeTheCommanderIsStillChosenWhenItThreatensMost()
    {
        Unit before = Soldier(1);

        Assert.Equal(before.Id, PeelTarget((before, Peel + 20), (Commander(2), Peel + 100), (Soldier(3), Peel + 10)));
    }

    [Fact]
    public void AnEnemyListedAfterTheCommanderIsStillChosenWhenItThreatensMost()
    {
        Unit after = Soldier(3);

        Assert.Equal(after.Id, PeelTarget((Soldier(1), Peel + 10), (Commander(2), Peel + 100), (after, Peel + 20)));
    }

    [Fact]
    public void TheCommanderIsNeverThePeelTargetHoweverMuchItThreatens()
    {
        Assert.Null(PeelTarget((Soldier(1), Peel - 1), (Commander(2), Peel + 100)));
        Assert.Null(PeelTarget((Commander(2), Peel + 100)));
    }

    [Fact]
    public void WithNoCommanderAmongThemEveryEnemyIsInTheRunning()
    {
        Unit last = Soldier(3);

        Assert.Equal(last.Id, PeelTarget((Soldier(1), Peel + 10), (Soldier(2), Peel + 5), (last, Peel + 20)));
    }
}
