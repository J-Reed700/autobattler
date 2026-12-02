using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog;

/// <summary>The units the log tests name: the player's commander and railgunner, and an enemy hound.</summary>
internal static class LogUnits
{
    public static readonly UnitSighting Commander = new(new UnitId(1), "Commander Vaelis", Faction.Player);
    public static readonly UnitSighting Railgunner = new(new UnitId(2), "Astral Railgunner", Faction.Player);
    public static readonly UnitSighting Hound = new(new UnitId(3), "Rift Hound", Faction.Enemy);

    /// <summary>A roster that has seen <see cref="Battle"/> and has no content to name anything else by.</summary>
    public static CombatLogRoster Roster()
    {
        var roster = new CombatLogRoster();
        roster.Index(Battle());
        return roster;
    }

    /// <summary>A roster that has seen <see cref="Battle"/> and names the rest from the game's content.</summary>
    public static CombatLogRoster RosterWithContent()
    {
        var roster = new CombatLogRoster();
        roster.Reset(TestContent.LoadCatalog());
        roster.Index(Battle());
        return roster;
    }

    /// <summary>A battle with the three units on the field, each under the name it has here, the commander in the Commander class.</summary>
    public static BattleSnapshot Battle() => TestBattle.With(
        OnField(Commander, new HexCoord(0, 0)).AsClass(UnitClass.Commander),
        OnField(Railgunner, new HexCoord(1, 0)),
        OnField(Hound, new HexCoord(5, 0)));

    /// <summary><paramref name="unit"/> on the field at <paramref name="position"/>, under its name and on its side.</summary>
    public static UnitSnapshot OnField(UnitSighting unit, HexCoord position)
    {
        UnitSnapshot snapshot = TestBattle.Unit(unit.Id.Value, unit.Faction, position);
        return snapshot with { Profile = snapshot.Profile with { Name = unit.Name } };
    }
}
