using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

/// <summary>
/// Units the dossier is shown for, built from the board's test unit: a railgunner champion at tier 1 named "Test Unit",
/// with 20 of its 20 HP, 5 Attack, no Flux, Armor, shield, mana, statuses or traits, a range of 1 and 1.0 Haste, all of
/// which its tier gives it, and carrying nothing. A test states what it changes from it.
/// </summary>
internal static class DossierUnits
{
    /// <summary>The player's unit.</summary>
    public static UnitSnapshot Ally => TestBattle.Unit(1, Faction.Player, new HexCoord(0, 0));

    /// <summary>An enemy's unit.</summary>
    public static UnitSnapshot Hostile => TestBattle.Unit(2, Faction.Enemy, new HexCoord(0, 1));

    /// <summary><paramref name="unit"/> at <paramref name="tier"/>, with the summary every promotion unlocks.</summary>
    public static UnitSnapshot AtTier(this UnitSnapshot unit, int tier) =>
        unit with
        {
            Loadout = unit.Loadout with
            {
                Tier = tier,
                UnlockedTierBonuses = tier >= 2 ? new UnlockedTierBonuses(VeteranBonus.For(MovementArchetype.Skirmisher), Apex: null) : UnlockedTierBonuses.None,
                ShownPromotion = PromotionTiers.StageOf(tier)
            }
        };

    /// <summary><paramref name="unit"/> as a legendary hero.</summary>
    public static UnitSnapshot AsLegendaryHero(this UnitSnapshot unit) =>
        unit with { Profile = unit.Profile with { IsLegendaryHero = true } };

    /// <summary><paramref name="unit"/> moving as <paramref name="archetype"/>.</summary>
    public static UnitSnapshot Moving(this UnitSnapshot unit, MovementArchetype archetype) =>
        unit with { Profile = unit.Profile with { Behavior = unit.Profile.Behavior with { MovementArchetype = archetype } } };

    /// <summary><paramref name="unit"/> casting an ability named <paramref name="name"/>.</summary>
    public static UnitSnapshot Casting(this UnitSnapshot unit, string name, string description) => unit with
    {
        Profile = unit.Profile with
        {
            Behavior = unit.Profile.Behavior with { ActiveAbility = new AbilityDefinition(new AbilityDefId("ab_test"), name, description, []) }
        }
    };

    /// <summary><paramref name="unit"/> with <paramref name="traits"/>.</summary>
    public static UnitSnapshot WithTraits(this UnitSnapshot unit, params UnitTrait[] traits) =>
        unit with { Profile = unit.Profile with { Traits = traits } };

    /// <summary><paramref name="unit"/> at <paramref name="currentHp"/> of its <paramref name="maxHp"/> HP.</summary>
    public static UnitSnapshot AtHp(this UnitSnapshot unit, int currentHp, int maxHp) => unit with
    {
        Condition = unit.Condition with { CurrentHp = currentHp },
        Stats = unit.Stats with { MaxHp = maxHp }
    };

    /// <summary><paramref name="unit"/> behind <paramref name="shield"/> Shield.</summary>
    public static UnitSnapshot Shielded(this UnitSnapshot unit, int shield) =>
        unit with { Condition = unit.Condition with { Shield = shield } };

    /// <summary><paramref name="unit"/> with <paramref name="mana"/> of its <paramref name="maxMana"/> mana filled.</summary>
    public static UnitSnapshot WithMana(this UnitSnapshot unit, double mana, int maxMana) => unit with
    {
        Condition = unit.Condition with { Mana = mana },
        Stats = unit.Stats with { MaxMana = maxMana }
    };

    /// <summary><paramref name="unit"/> while frozen.</summary>
    public static UnitSnapshot Frozen(this UnitSnapshot unit) =>
        unit with { Condition = unit.Condition with { IsFrozen = true } };

    /// <summary><paramref name="unit"/> under <paramref name="statuses"/>.</summary>
    public static UnitSnapshot Under(this UnitSnapshot unit, IReadOnlyDictionary<StatusType, int> statuses) =>
        unit with { Condition = unit.Condition with { Statuses = statuses } };

    /// <summary><paramref name="unit"/> whose thorns deal <paramref name="damage"/>.</summary>
    public static UnitSnapshot WithThorns(this UnitSnapshot unit, int damage) =>
        unit with { Stats = unit.Stats with { ThornsDamage = damage } };

    /// <summary><paramref name="unit"/> with <paramref name="attack"/> Attack, <paramref name="flux"/> Flux and <paramref name="armor"/> Armor.</summary>
    public static UnitSnapshot Striking(this UnitSnapshot unit, int attack, int flux, int armor) =>
        unit with { Stats = unit.Stats with { Attack = attack, Flux = flux, Armor = armor } };

    /// <summary><paramref name="unit"/> striking from <paramref name="range"/> hexes away at <paramref name="haste"/> Haste.</summary>
    public static UnitSnapshot Reaching(this UnitSnapshot unit, int range, double haste) =>
        unit with { Stats = unit.Stats with { Strike = new UnitStrikeSnapshot(range, haste) } };

    /// <summary><paramref name="unit"/>, whose tier gives it <paramref name="baseline"/>.</summary>
    public static UnitSnapshot WithTierBaseline(this UnitSnapshot unit, UnitTierBaselineSnapshot baseline) =>
        unit with { Loadout = unit.Loadout with { TierBaseline = baseline } };

    /// <summary><paramref name="unit"/> with the augments <paramref name="augmentIds"/> attached.</summary>
    public static UnitSnapshot Armed(this UnitSnapshot unit, params string[] augmentIds) =>
        unit with { Loadout = unit.Loadout with { AttachedAugments = [.. augmentIds.Select(id => new AugmentDefId(id))] } };

    /// <summary><paramref name="unit"/> with the items <paramref name="itemIds"/> equipped.</summary>
    public static UnitSnapshot Equipped(this UnitSnapshot unit, params string[] itemIds) =>
        unit with { Loadout = unit.Loadout with { EquippedItemIds = [.. itemIds.Select(id => new ItemDefId(id))] } };
}
