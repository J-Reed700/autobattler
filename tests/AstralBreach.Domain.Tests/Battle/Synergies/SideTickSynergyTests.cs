using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle.Synergies;

/// <summary>
/// The synergies the combat tick reads, each from the table of the acting unit's side: Flux quickens mana, Chrono
/// attacks, Swarm and Forge sharpen attacks, and a side's Blight burns the other side's blighted units. In each test a
/// unit of the squad's side and a unit of the other side act in the same tick, and only the first gains.
/// </summary>
public sealed class SideTickSynergyTests
{
    private const double ManaPerTick = 10.0 / BattleAggregate.TicksPerSecond;
    private const int Attack = 20;

    private readonly CombatTickService _ticks =
        new(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor());

    [Theory]
    [InlineData(Faction.Player, 1.30)]
    [InlineData(Faction.Enemy, 1.25)]
    public void FluxQuickensTheManaRegenOfItsOwnSideOnly(Faction side, double multiplier)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(side, UnitTrait.Flux, 2).Build();
        squads.BeginPulse();
        Unit flux = squads.Squad(side)[0];
        Unit foe = squads.Plain(side.Opposing());
        (double fluxMana, double foeMana) = (flux.Mana, foe.Mana);

        _ticks.StepTick(squads.Battle);

        Assert.Equal(ManaPerTick * multiplier, flux.Mana - fluxMana, precision: 9);
        Assert.Equal(ManaPerTick, foe.Mana - foeMana, precision: 9);
    }

    [Theory]
    [InlineData(Faction.Player, 1.15)]
    [InlineData(Faction.Enemy, 1.12)]
    public void ChronoQuickensTheAttacksOfItsOwnSideOnly(Faction side, double haste)
    {
        (FieldedSquads squads, Unit chrono, Unit foe) = Duel(side, UnitTrait.Chrono, squadSize: 2);

        _ticks.StepTick(squads.Battle);

        Assert.Equal(BattleAggregate.TicksPerSecond / haste, chrono.AttackCooldownTicks, precision: 9);
        Assert.Equal(BattleAggregate.TicksPerSecond, foe.AttackCooldownTicks, precision: 9);
    }

    /// <summary>The foe is a Swarm unit too, alone on its side, so its side has no Swarm synergy to sharpen it.</summary>
    [Theory]
    [InlineData(Faction.Player, 4)]
    [InlineData(Faction.Enemy, 3)]
    public void SwarmSharpensTheAttacksOfItsOwnSidesSwarmUnitsOnly(Faction side, int bonus)
    {
        (FieldedSquads squads, Unit swarm, Unit foe) = Duel(side, UnitTrait.Swarm, squadSize: 2, foeTrait: UnitTrait.Swarm);
        RecordingEventListener events = RecordingEventListener.AttachTo(squads.Battle.EventBus);

        _ticks.StepTick(squads.Battle);

        Assert.Equal(Attack + bonus, DamageDealtBy(events, swarm));
        Assert.Equal(Attack, DamageDealtBy(events, foe));
    }

    /// <summary>At its second tier the enemy's Forge sharpens every enemy unit from tier 1; the player's only from tier 2.</summary>
    [Theory]
    [InlineData(Faction.Enemy, 22)] // 20 x 1.12 = 22.4
    [InlineData(Faction.Player, Attack)]
    public void ForgeSharpensTheAttacksOfItsOwnSidesUnitsFromTheSidesUnitTier(Faction side, int damage)
    {
        (FieldedSquads squads, Unit forge, Unit foe) = Duel(side, UnitTrait.Forge, squadSize: 4);
        RecordingEventListener events = RecordingEventListener.AttachTo(squads.Battle.EventBus);

        _ticks.StepTick(squads.Battle);

        Assert.Equal(damage, DamageDealtBy(events, forge));
        Assert.Equal(Attack, DamageDealtBy(events, foe));
    }

    /// <summary>
    /// A unit of each side carries two Blight stacks. Once a second the side with the synergy burns the other side's
    /// unit, 3 a stack, which sheds one; its own unit burns not at all.
    /// </summary>
    [Theory]
    [InlineData(Faction.Player)]
    [InlineData(Faction.Enemy)]
    public void BlightBurnsTheBlightedUnitsOfTheOtherSideOnly(Faction side)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(side, UnitTrait.Blight, 2).Build();
        squads.BeginPulse();
        Unit blighted = squads.Squad(side)[0];
        Unit foe = squads.Plain(side.Opposing());
        squads.Battle.ApplyStatus(null, blighted.Id, StatusType.Blight, 2);
        squads.Battle.ApplyStatus(null, foe.Id, StatusType.Blight, 2);
        squads.HoldAllBut();

        do
        {
            _ticks.StepTick(squads.Battle);
        }
        while (squads.Battle.CurrentTick % BattleAggregate.TicksPerSecond != 0);

        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp - 6, foe.CurrentHp);
        Assert.Equal(1, foe.Statuses.GetStacks(StatusType.Blight));
        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp, blighted.CurrentHp);
        Assert.Equal(2, blighted.Statuses.GetStacks(StatusType.Blight));
    }

    /// <summary>
    /// A pulse into a battle where <paramref name="side"/> fields a squad of <paramref name="squadSize"/>
    /// <paramref name="trait"/> units and the other side one unit, of <paramref name="foeTrait"/> when given, else its
    /// plain unit. The squad's first unit stands beside that foe, and the two of them, and no one else, attack this tick.
    /// </summary>
    private static (FieldedSquads Squads, Unit Unit, Unit Foe) Duel(Faction side, UnitTrait trait, int squadSize, UnitTrait? foeTrait = null)
    {
        var squad = new SquadBattle().WithSquad(side, trait, squadSize);
        if (foeTrait is UnitTrait lone)
        {
            squad.WithSquad(side.Opposing(), lone, size: 1);
        }

        FieldedSquads squads = squad.Build();
        Unit unit = squads.Squad(side)[0];
        Unit foe = foeTrait is null ? squads.Plain(side.Opposing()) : squads.Squad(side.Opposing())[0];
        squads.Beside(unit, foe);
        squads.BeginPulse();
        squads.HoldAllBut(unit, foe);
        return (squads, unit, foe);
    }

    private static int DamageDealtBy(RecordingEventListener events, Unit attacker) =>
        events.Events.OfType<AttackExecutedEvent>().Single(attack => attack.AttackerId == attacker.Id).Damage;
}
