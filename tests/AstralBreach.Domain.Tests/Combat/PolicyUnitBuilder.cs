using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Builds the units policy tests place on a board, from a <see cref="UnitDefinitionBuilder"/> that carries the traits.
/// Policy units are numbered: unit <c>n</c> is definition <c>unit_n</c>, has <see cref="PolicyFlux"/>,
/// <see cref="PolicyArmor"/> and <see cref="PolicyManaRegen"/> in place of the builder defaults, and starts at full
/// health unless <see cref="WithHp"/> says otherwise.
/// </summary>
internal sealed class PolicyUnitBuilder
{
    private const int PolicyFlux = 10;
    private const int PolicyArmor = 0;
    private const double PolicyManaRegen = 5.0;

    private readonly int _id;
    private readonly Faction _faction;
    private readonly UnitDefinitionBuilder _definition;
    private int _startingHp = UnitDefinitionBuilder.DefaultMaxHp;

    public PolicyUnitBuilder(int id, Faction faction)
    {
        _id = id;
        _faction = faction;
        _definition = new UnitDefinitionBuilder()
            .Named(new UnitDefId($"unit_{id}"), $"Unit {id}")
            .WithFlux(PolicyFlux)
            .WithArmor(PolicyArmor)
            .WithManaRegen(PolicyManaRegen);
    }

    public PolicyUnitBuilder Targeting(TargetingPriority targeting)
    {
        _definition.Targeting(targeting);
        return this;
    }

    public PolicyUnitBuilder Moving(MovementArchetype movement)
    {
        _definition.Moving(movement);
        return this;
    }

    public PolicyUnitBuilder OfClass(UnitClass unitClass)
    {
        _definition.OfClass(unitClass);
        return this;
    }

    public PolicyUnitBuilder WithHp(int maxHp, int startingHp)
    {
        _startingHp = startingHp;
        _definition.WithMaxHp(maxHp);
        return this;
    }

    public PolicyUnitBuilder WithRange(int range)
    {
        _definition.WithRange(range);
        return this;
    }

    public PolicyUnitBuilder WithMaxMana(int maxMana)
    {
        _definition.WithMaxMana(maxMana);
        return this;
    }

    public PolicyUnitBuilder WithAttack(int attack)
    {
        _definition.WithAttack(attack);
        return this;
    }

    public PolicyUnitBuilder WithArmor(int armor)
    {
        _definition.WithArmor(armor);
        return this;
    }

    public PolicyUnitBuilder WithAbility(AbilityDefinition ability)
    {
        _definition.WithAbility(ability);
        return this;
    }

    public PolicyUnitBuilder WithFootprint(UnitFootprint footprint)
    {
        _definition.WithFootprint(footprint);
        return this;
    }

    public Unit Build() => new(new UnitId(_id), _definition.Build(), _faction, startingHp: _startingHp);
}
