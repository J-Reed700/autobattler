using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle.Synergies;

/// <summary>
/// The synergies that shield or strengthen a side's own units, each read from that side's table: a squad of two
/// reaches a trait's first tier, a squad of four its second. Each test fields the squad on one side, then checks a unit
/// of that side and a unit of the other, which the squad's synergy must not touch.
/// </summary>
public sealed class SideShieldSynergyTests
{
    private const int RawShield = 20;

    [Theory]
    [InlineData(Faction.Player, 25)] // 20 x 1.25
    [InlineData(Faction.Enemy, 24)] // 20 x 1.20
    public void AegisScalesTheShieldsOfItsOwnSideOnly(Faction side, int scaled)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(side, UnitTrait.Aegis, 2).Build();

        Assert.Equal(scaled, squads.Battle.GrantedShield(null, squads.Squad(side)[0].Id, RawShield));
        Assert.Equal(scaled, squads.Battle.GrantedShield(null, squads.Plain(side).Id, RawShield));
        Assert.Equal(RawShield, squads.Battle.GrantedShield(null, squads.Plain(side.Opposing()).Id, RawShield));
    }

    [Theory]
    [InlineData(Faction.Player, 19)] // 12 x 1.60
    [InlineData(Faction.Enemy, 11)] // 8 x 1.40
    public void AegisAtTierTwoShieldsItsOwnSideAsAPulseOpens(Faction side, int teamShield)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(side, UnitTrait.Aegis, 4).Build();
        Dictionary<Unit, int> before = ShieldsOf(squads.Battle);

        squads.BeginPulse();

        Assert.All(squads.Battle.GetAliveUnits(side), unit => Assert.Equal(before[unit] + teamShield, unit.Shield));
        Assert.All(squads.Battle.GetAliveUnits(side.Opposing()), unit => Assert.Equal(before[unit], unit.Shield));
    }

    /// <summary>The enemy's Forge has no Stars to give: it shields its Forge units as a pulse opens instead.</summary>
    [Fact]
    public void TheEnemysForgeShieldsItsForgeUnitsAsAPulseOpensAndBringsNoStars()
    {
        FieldedSquads squads = new SquadBattle().WithSquad(Faction.Enemy, UnitTrait.Forge, 2).Build();
        Dictionary<Unit, int> before = ShieldsOf(squads.Battle);
        int stars = squads.Battle.Embers;

        squads.BeginPulse();

        Assert.All(squads.EnemySquad, forge => Assert.Equal(before[forge] + 5, forge.Shield));
        Assert.Equal(before[squads.PlainEnemy], squads.PlainEnemy.Shield);
        Assert.Equal(stars, squads.Battle.Embers);
    }

    [Fact]
    public void ThePlayersForgeBringsAStarAsAPulseOpensAndShieldsNoForgeUnit()
    {
        FieldedSquads squads = new SquadBattle().WithSquad(Faction.Player, UnitTrait.Forge, 2).Build();
        int stars = squads.Battle.Embers;

        squads.BeginPulse();

        Assert.Equal(stars + 1, squads.Battle.Embers);
        Assert.All(squads.PlayerSquad, forge => Assert.Equal(0, forge.Shield));
    }

    [Theory]
    [InlineData(Faction.Player, 6)]
    [InlineData(Faction.Enemy, 5)]
    public void KineticShieldsAndSharpensAShiftedUnitOfItsOwnSideOnly(Faction side, int shield)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(side, UnitTrait.Kinetic, 2).Build();
        Unit kinetic = squads.Squad(side)[0];
        Unit foe = squads.Plain(side.Opposing());
        (int kineticShield, int kineticAttack) = (kinetic.Shield, kinetic.EffectiveAttack);
        (int foeShield, int foeAttack) = (foe.Shield, foe.EffectiveAttack);

        Shift(squads.Battle, kinetic);
        Shift(squads.Battle, foe);

        Assert.Equal(kineticShield + shield, kinetic.Shield);
        Assert.Equal(kineticAttack + 1, kinetic.EffectiveAttack);
        Assert.Equal(foeShield, foe.Shield);
        Assert.Equal(foeAttack, foe.EffectiveAttack);
    }

    /// <summary>The enemy's Forge shields no armament, and neither side's Forge shields the other's.</summary>
    [Theory]
    [InlineData(Faction.Player, Faction.Player, 8)]
    [InlineData(Faction.Player, Faction.Enemy, 0)]
    [InlineData(Faction.Enemy, Faction.Enemy, 0)]
    [InlineData(Faction.Enemy, Faction.Player, 0)]
    public void ForgeShieldsAnArmamentFittedToAUnitOfItsOwnSide(Faction forgeSide, Faction fittedSide, int armament)
    {
        AugmentDefId plate = new("aug_net_plate");
        var squad = new SquadBattle().WithSquad(forgeSide, UnitTrait.Forge, 2);
        squad.Builder.WithAugment(plate, new TriggerDefinition(plate, "Net Plate", "", null, new TriggerAttachment()));
        FieldedSquads squads = squad.Build();
        Unit fitted = squads.Plain(fittedSide);
        int before = fitted.Shield;

        Assert.True(squads.Battle.TryAttachAugment(fitted.Id, plate));

        Assert.Equal(before + armament, fitted.Shield);
    }

    /// <summary>A construct is the player's, so only the player's Forge shields it.</summary>
    [Theory]
    [InlineData(Faction.Player, 8)]
    [InlineData(Faction.Enemy, 0)]
    public void OnlyThePlayersForgeShieldsAForgedConstruct(Faction forgeSide, int armament)
    {
        UnitDefId constructId = new("unit_net_construct");
        var squad = new SquadBattle().WithSquad(forgeSide, UnitTrait.Forge, 2);
        squad.Builder.WithUnit(new UnitDefinitionBuilder().Named(constructId, "Net Construct").Build());
        FieldedSquads squads = squad.Build();

        squads.Battle.ForgeConstruct(constructId, attackBonus: 0, hpBonus: 0, shieldBonus: 0);

        Unit construct = Assert.Single(squads.Battle.GetAliveUnits(Faction.Player), unit => unit.Definition.Id == constructId);
        Assert.Equal(armament, construct.Shield);
    }

    [Theory]
    [InlineData(Faction.Player, 4, 12)]
    [InlineData(Faction.Enemy, 2, 6)]
    public void EclipseShieldsItsOwnSideAsTheTideTurnsUmbral(Faction side, int squadSize, int shield)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(side, UnitTrait.Eclipse, squadSize).Build();
        Dictionary<Unit, int> before = ShieldsOf(squads.Battle);

        squads.Battle.ShiftPolarity(0);

        Assert.Equal(BattlePolarity.Umbral, squads.Battle.Polarity);
        Assert.All(squads.Battle.GetAliveUnits(side), unit => Assert.Equal(before[unit] + shield, unit.Shield));
        Assert.All(squads.Battle.GetAliveUnits(side.Opposing()), unit => Assert.Equal(before[unit], unit.Shield));
    }

    private static Dictionary<Unit, int> ShieldsOf(BattleAggregate battle) =>
        battle.GetAliveUnits().ToDictionary(unit => unit, unit => unit.Shield);

    /// <summary>Reports <paramref name="unit"/> forced onto a neighbouring hex, as an ability would push it.</summary>
    private static void Shift(BattleAggregate battle, Unit unit)
    {
        HexCoord from = battle.Grid.GetUnitPosition(unit.Id)!.Value;
        HexCoord to = battle.Grid.GetValidNeighbors(from).First();
        battle.NotifyUnitShifted(unit.Id, from, to, wasForced: true);
    }
}
