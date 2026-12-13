using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Builds a unit definition for Domain tests. Everything a test does not set keeps the named default below, so a test
/// reads as the traits it cares about: a melee Vanguard Champion that targets the nearest enemy.
/// </summary>
internal sealed class UnitDefinitionBuilder
{
    private const string DefaultId = "test_unit";
    private const string DefaultName = "Test Unit";
    public const int DefaultMaxHp = 100;
    private const int DefaultAttack = 20;
    private const int DefaultFlux = 30;
    private const double DefaultHaste = 1.0;
    private const int DefaultArmor = 5;
    private const int DefaultMaxMana = 100;
    private const double DefaultManaRegen = 10.0;
    private const double DefaultCritChance = 0.0;
    private const double DefaultCritMultiplier = 1.5;
    private const double DefaultLeech = 0.0;
    private const int DefaultRange = 1;
    private const int DefaultMoveTicks = 10;

    private UnitDefId _id = new(DefaultId);
    private string _name = DefaultName;
    private UnitClass _unitClass = UnitClass.Champion;
    private MovementArchetype _movement = MovementArchetype.Vanguard;
    private TargetingPriority _targeting = TargetingPriority.Nearest;
    private UnitStats _stats = new(
        MaxHp: DefaultMaxHp,
        Offense: new UnitOffense(
            Attack: DefaultAttack,
            Flux: DefaultFlux,
            Haste: DefaultHaste,
            CritChance: DefaultCritChance,
            CritMultiplier: DefaultCritMultiplier),
        Armor: DefaultArmor,
        Mana: new UnitMana(Max: DefaultMaxMana, Regen: DefaultManaRegen),
        Leech: DefaultLeech,
        Range: DefaultRange,
        MoveTicks: DefaultMoveTicks);

    private AbilityDefinition? _ability;
    private IReadOnlyList<UnitTrait>? _traits;
    private IReadOnlyList<TriggerDefinition> _innateTriggers = [];
    private AugmentDefId? _tier2Unlock;
    private Faction? _swarmSummonFor;

    public UnitDefinitionBuilder Named(UnitDefId id, string name)
    {
        _id = id;
        _name = name;
        return this;
    }

    public UnitDefinitionBuilder OfClass(UnitClass unitClass)
    {
        _unitClass = unitClass;
        return this;
    }

    public UnitDefinitionBuilder Moving(MovementArchetype movement)
    {
        _movement = movement;
        return this;
    }

    public UnitDefinitionBuilder Targeting(TargetingPriority targeting)
    {
        _targeting = targeting;
        return this;
    }

    public UnitDefinitionBuilder WithRange(int range)
    {
        _stats = _stats with { Range = range };
        return this;
    }

    public UnitDefinitionBuilder WithMaxHp(int maxHp)
    {
        _stats = _stats with { MaxHp = maxHp };
        return this;
    }

    public UnitDefinitionBuilder WithAttack(int attack)
    {
        _stats = _stats with { Offense = _stats.Offense with { Attack = attack } };
        return this;
    }

    public UnitDefinitionBuilder WithFlux(int flux)
    {
        _stats = _stats with { Offense = _stats.Offense with { Flux = flux } };
        return this;
    }

    public UnitDefinitionBuilder WithHaste(double haste)
    {
        _stats = _stats with { Offense = _stats.Offense with { Haste = haste } };
        return this;
    }

    public UnitDefinitionBuilder WithCrit(double critChance, double critMultiplier)
    {
        _stats = _stats with { Offense = _stats.Offense with { CritChance = critChance, CritMultiplier = critMultiplier } };
        return this;
    }

    public UnitDefinitionBuilder WithArmor(int armor)
    {
        _stats = _stats with { Armor = armor };
        return this;
    }

    public UnitDefinitionBuilder WithMaxMana(int maxMana)
    {
        _stats = _stats with { Mana = _stats.Mana with { Max = maxMana } };
        return this;
    }

    public UnitDefinitionBuilder WithManaRegen(double manaRegen)
    {
        _stats = _stats with { Mana = _stats.Mana with { Regen = manaRegen } };
        return this;
    }

    public UnitDefinitionBuilder WithAbility(AbilityDefinition ability)
    {
        _ability = ability;
        return this;
    }

    public UnitDefinitionBuilder WithTraits(params UnitTrait[] traits)
    {
        _traits = traits;
        return this;
    }

    public UnitDefinitionBuilder WithInnateTriggers(params TriggerDefinition[] triggers)
    {
        _innateTriggers = triggers;
        return this;
    }

    public UnitDefinitionBuilder UnlockingAtTier2(AugmentDefId augment)
    {
        _tier2Unlock = augment;
        return this;
    }

    /// <summary>Makes the unit the one <paramref name="side"/>'s Swarm synergy summons.</summary>
    public UnitDefinitionBuilder SummonedBySwarmOf(Faction side)
    {
        _swarmSummonFor = side;
        return this;
    }

    public UnitDefinition Build() => new(
        _id,
        _name,
        new UnitProfile(_unitClass, _movement, _targeting, [.. _traits ?? []], SwarmSummonFor: _swarmSummonFor, Footprint: UnitFootprint.Single),
        _stats,
        Reforming: false,
        new UnitKit(_innateTriggers, _ability),
        new UnitPromotionPath(Tier2UnlockTriggerId: _tier2Unlock));
}
