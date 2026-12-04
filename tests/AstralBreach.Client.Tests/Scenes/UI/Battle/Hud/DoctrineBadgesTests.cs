using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class DoctrineBadgesTests
{
    private static readonly UnitSnapshot Bearer = LogUnitsLike(7, "Warden Prime");

    [Fact]
    public void AnEncounterWithoutADoctrineHasNoBadge() => Assert.Null(DoctrineBadges.Of(TestBattle.With()));

    [Fact]
    public void ADoctrineInForceIsTaggedInTheEnemysAccentAndNamesItsBearer()
    {
        var doctrine = new DoctrineSnapshot("Iron Creed", "Allies take less damage.", Bearer.Id, IsInForce: true);

        EncounterBadge? badge = DoctrineBadges.Of(WithDoctrine(doctrine, Bearer));

        Assert.Equal(
            new EncounterBadge(
                "DOCTRINE · IRON CREED",
                BattleTone.EnemyAccent,
                0.16f,
                "Iron Creed\nAllies take less damage.\nBorne by Warden Prime. Kill it to break the doctrine."),
            badge);
    }

    [Fact]
    public void ADoctrineWhoseBearerHasFallenIsBrokenAndDim()
    {
        var doctrine = new DoctrineSnapshot("Iron Creed", "Allies take less damage.", Bearer.Id, IsInForce: false);

        EncounterBadge badge = DoctrineBadges.Of(WithDoctrine(doctrine)) ?? throw new InvalidOperationException("No badge.");

        Assert.Equal("IRON CREED · BROKEN", badge.Text);
        Assert.Equal(BattleTone.TextDim, badge.Tone);
        Assert.EndsWith("Its bearer has fallen: the doctrine is broken.", badge.Tooltip, StringComparison.Ordinal);
    }

    [Fact]
    public void ADoctrineWhoseBearerHasNotArrivedSaysSo()
    {
        var doctrine = new DoctrineSnapshot("Iron Creed", "Allies take less damage.", BearerUnitId: null, IsInForce: false);

        Assert.EndsWith("Its bearer has not arrived.", DoctrineBadges.Of(WithDoctrine(doctrine))!.Tooltip, StringComparison.Ordinal);
    }

    private static UnitSnapshot LogUnitsLike(int id, string name)
    {
        UnitSnapshot unit = TestBattle.Unit(id, Faction.Enemy, new HexCoord(5, 0));
        return unit with { Profile = unit.Profile with { Name = name } };
    }

    private static BattleSnapshot WithDoctrine(DoctrineSnapshot doctrine, params UnitSnapshot[] units)
    {
        BattleSnapshot battle = TestBattle.With(units);
        return battle with { Encounter = battle.Encounter with { Doctrine = doctrine } };
    }
}
