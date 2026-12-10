using System.Globalization;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Content says exactly what its data does. Where the text promised what the data once set but no rule read, the
/// rule now reads it: a line that reaches as far as its text states, a cleanse of the caster its text names, a shield
/// its text grants. Where the text stated other figures than the data, the text now states the data's: Temper figures,
/// flux-scaled figures and Haste bonuses. And a reward no text offers is gone.
/// </summary>
public sealed class ContentTextPromiseTests
{
    private readonly JsonContentCatalog _content = ShippedContent.Catalog;

    /// <summary>Overcharge Thrust: "Fire a 2-hex Flux line for 16 (+55% Flux) Flux damage + 2 Overload and shield self 16."</summary>
    [Fact]
    public void OverchargeThrustsLineReachesTwoHexes()
    {
        HexLineSelector line = Assert.Single(Ability("ab_aegis_arc_lance").SelectMany(step => step.Flatten()).OfType<HexLineSelector>());

        Assert.Equal(2, line.Reach);
    }

    /// <summary>Flash-Cut Protocol: "Cleanse self, ...".</summary>
    [Fact]
    public void FlashCutProtocolCleansesItsCaster()
    {
        TargetedStep cleanse = Assert.Single(
            Ability("ab_neutral_iaijutsu_blink").OfType<TargetedStep>(),
            step => step.Actions.Any(action => action is CleanseAction));

        Assert.IsType<SelfSelector>(cleanse.Targets);
    }

    /// <summary>
    /// Flash-Cut Protocol: "Cleanse self, execute the target if below 24% HP, and draw 1 card." The text offers nothing
    /// for the kill: the Energy its data once gave for one was the old engine reading the step's range as a refund.
    /// </summary>
    [Fact]
    public void FlashCutProtocolGivesNothingForAKill() =>
        Assert.Empty(Ability("ab_neutral_iaijutsu_blink").SelectMany(step => step.Flatten()).OfType<RewardOnKillRider>());

    /// <summary>Command Guidon: "Each Clash Pulse, grants +2 Attack and +10 Shield to adjacent allies."</summary>
    [Fact]
    public void CommandGuidonShieldsTheAlliesBesideIt()
    {
        TargetedStep step = Assert.Single(_content.GetAugment(new AugmentDefId("innate_banner_tactician")).Reaction!.Effects.OfType<TargetedStep>());

        Assert.Equal(TargetSide.Allies, Assert.IsType<AdjacentSelector>(step.Targets).Side);
        Assert.Contains(new GrantShieldAction(new FlatAmount(10)), step.Actions);
    }

    /// <summary>Every Temper effect's text states its exact Attack, Max HP and Shield bonuses in standard form.</summary>
    [Fact]
    public void EachTemperGivesTheFiguresItsTextStates()
    {
        List<(string Owner, string Text, ForgeConstructStep Step)> tempers =
        [
            .. _content.Cards.Values
                .Where(card => card.Play.OrderEffects is not null)
                .SelectMany(card => card.Play.OrderEffects!.OfType<ForgeConstructStep>().Select(step => (card.Id.Value, card.Description, step))),
            .. _content.Augments.Values
                .Where(augment => augment.Reaction is not null)
                .SelectMany(augment => augment.Reaction!.Effects.OfType<ForgeConstructStep>().Select(step => (augment.Id.Value, augment.Description, step))),
            .. _content.Units.Values
                .Select(unit => unit.Kit.ActiveAbility)
                .OfType<AbilityDefinition>()
                .SelectMany(ability => ability.Effects.OfType<ForgeConstructStep>().Select(step => (ability.Id.Value, ability.Description, step)))
        ];

        Assert.NotEmpty(tempers);
        Assert.All(tempers, entry =>
        {
            string expected = string.Create(
                CultureInfo.InvariantCulture,
                $"(+{entry.Step.AttackBonus} Attack, +{entry.Step.MaxHpBonus} Max HP, +{entry.Step.ShieldBonus} Shield");
            Assert.Contains(expected, entry.Text, StringComparison.Ordinal);
        });
    }

    /// <summary>
    /// A flux-scaled figure reads as its base and its share of the caster's Flux: Starlight Beam's "16 (+40% Flux)"
    /// beam and Sovereign Decree's "10 (+35% Flux)" Shield.
    /// </summary>
    [Theory]
    [InlineData("ab_forge_starlight_beam")]
    [InlineData("ab_solarius_sovereign_decree")]
    public void EachFluxScaledFigureIsStatedAsItsDataScalesIt(string owner)
    {
        FluxScaledAmount[] scaled = [.. StepsOf(owner).SelectMany(step => step.Flatten()).OfType<FluxScaledAmount>().Where(amount => amount.FluxRatio > 0)];

        Assert.NotEmpty(scaled);
        Assert.All(scaled, amount => Assert.Contains(FluxScaledText(amount), TextOf(owner)));
    }

    /// <summary>
    /// Haste is attacks per second and a bonus adds to it, so each augment, the card that attaches it, item and
    /// enchantment states its bonus as the amount it adds, such as "+0.08 Haste".
    /// </summary>
    [Fact]
    public void EveryHasteBonusIsStatedAsTheAmountItAdds()
    {
        List<(string Owner, string Text, double Haste)> hasted = [.. HasteBonuses().Where(bonus => bonus.Haste > 0)];

        Assert.NotEmpty(hasted);
        Assert.All(hasted, bonus => Assert.True(
            bonus.Text.Contains(string.Create(CultureInfo.InvariantCulture, $"+{bonus.Haste:0.00} Haste"), StringComparison.Ordinal),
            $"{bonus.Owner} adds {bonus.Haste} Haste but says: {bonus.Text}"));
    }

    /// <summary>Each augment, card that attaches one, item and enchantment, with its text and the Haste it adds.</summary>
    private IEnumerable<(string Owner, string Text, double Haste)> HasteBonuses() =>
        _content.Augments.Values.Select(augment => (augment.Id.Value, augment.Description, augment.Attachment.StatBonuses.Haste))
            .Concat(_content.Cards.Values
                .Where(card => card.Play.AugmentDefId.HasValue)
                .Select(card => (card.Id.Value, card.Description, _content.Augments[card.Play.AugmentDefId!.Value].Attachment.StatBonuses.Haste)))
            .Concat(_content.Items.Values.Select(item => (item.Id.Value, item.Description, item.StatBonuses.Haste)))
            .Concat(_content.Enchantments.Values.Select(enchantment => (enchantment.Id.Value, enchantment.Description, enchantment.StatBonuses.Haste)));

    /// <summary>
    /// A unit's tier summary states what promotion gives it: the Veteran text its data states names exactly the gains tier 2 adds beyond the flat promotion bonus.
    /// </summary>
    [Fact]
    public void EveryVeteranSummaryStatesWhatTierTwoGives()
    {
        Assert.All(_content.Units.Values, definition =>
        {
            string expected = "★★ Veteran: " + GainsText(VeteranGains(definition));

            Assert.True(
                definition.Promotion.Tier2BonusSummary is null || definition.Promotion.Tier2BonusSummary == expected,
                $"{definition.Id.Value} ({definition.Profile.MovementArchetype}) says \"{definition.Promotion.Tier2BonusSummary}\" but tier 2 gives: {expected}");
        });
    }

    /// <summary>
    /// The Apex text its data states names exactly the ability multiplier and the stats
    /// tier 3 adds, and claims no per-Pulse effect: Apex Surge shows under its own description.
    /// </summary>
    [Fact]
    public void EveryApexSummaryStatesWhatTierThreeGives()
    {
        Assert.All(_content.Units.Values, definition =>
        {
            string expected = "★★★ Apex: " + GainsText(ApexGains(definition));

            Assert.True(
                definition.Promotion.Tier3BonusSummary is null || definition.Promotion.Tier3BonusSummary == expected,
                $"{definition.Id.Value} says \"{definition.Promotion.Tier3BonusSummary}\" but tier 3 gives: {expected}");
        });
    }

    /// <summary>
    /// Apex Surge: "At the start of each Clash Pulse, gain 18 Shield and grant 15 Mana to adjacent allies." Its text
    /// states the figures its data grants; promotion fits it at tier 3.
    /// </summary>
    [Fact]
    public void ApexSurgeStatesTheShieldAndManaItGrants()
    {
        TriggerDefinition surge = _content.GetAugment(new AugmentDefId("tier3_apex_surge"));
        List<TargetedStep> steps = [.. surge.Reaction!.Effects.OfType<TargetedStep>()];
        int shield = Assert.IsType<FluxScaledAmount>(Assert.Single(steps.SelectMany(step => step.Actions).OfType<GrantShieldAction>()).Amount).Base;
        int mana = Assert.Single(steps.SelectMany(step => step.Actions).OfType<GrantManaAction>()).Mana;

        Assert.Equal(
            $"At the start of each Clash Pulse, gain {shield} Shield and grant {mana} Mana to adjacent allies.",
            surge.Description);
    }

    /// <summary>
    /// Content text uses the canonical terms: ★ is reserved for promotion tiers, Armament slots use Plating/Module
    /// rather than Armor/Aura, attacks say "attacks" rather than "executes an attack", and no raw dev labels leak.
    /// </summary>
    [Fact]
    public void ContentTextUsesCanonicalTerminology()
    {
        Assert.All(AllPlayerFacingText(), text =>
        {
            Assert.DoesNotContain("\u2605", text, StringComparison.Ordinal);
            Assert.DoesNotContain("executes an attack", text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Mythic-contender", text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Armor:", text, StringComparison.Ordinal);
            Assert.DoesNotContain("Aura:", text, StringComparison.Ordinal);
        });
    }

    private IEnumerable<string> AllPlayerFacingText() =>
        _content.Cards.Values.SelectMany(card => new[] { card.Name, card.Description })
            .Concat(_content.Augments.Values.SelectMany(augment => new[] { augment.Name, augment.Description }))
            .Concat(_content.Relics.Values.SelectMany(relic => new[] { relic.Name, relic.Description }))
            .Concat(_content.Items.Values.SelectMany(item => new[] { item.Name, item.Description }))
            .Concat(_content.Enchantments.Values.SelectMany(enchantment => new[] { enchantment.Name, enchantment.Description }))
            .Concat(_content.Units.Values.Select(unit => unit.Name))
            .Concat(_content.Units.Values
                .Select(unit => unit.Kit.ActiveAbility)
                .OfType<AbilityDefinition>()
                .SelectMany(ability => new[] { ability.Name, ability.Description }));

    /// <summary>What tier 2 adds to <paramref name="definition"/>'s unit beyond the flat promotion bonus.</summary>
    private static List<string> VeteranGains(UnitDefinition definition)
    {
        UnitStats flat = definition.BaseStats.WithPromotionBonus();
        Unit unit = PromotedUnit(definition with { Promotion = definition.Promotion with { Tier2BonusSummary = null } }, 2);
        return [.. StatGains(flat, unit.Stats), .. ThornsAndExecuteGains(unit)];
    }

    /// <summary>What tier 3 adds to <paramref name="definition"/>'s unit beyond the flat promotion bonus.</summary>
    private static List<string> ApexGains(UnitDefinition definition)
    {
        Unit veteran = PromotedUnit(definition with { Promotion = definition.Promotion with { Tier2BonusSummary = null, Tier3BonusSummary = null } }, 2);
        Unit apex = PromotedUnit(definition with { Promotion = definition.Promotion with { Tier2BonusSummary = null, Tier3BonusSummary = null } }, 3);
        List<string> gains = [];
        if (apex.ApexAbilityMultiplier > 1.0)
        {
            gains.Add(string.Create(CultureInfo.InvariantCulture, $"+{Math.Round((apex.ApexAbilityMultiplier - 1.0) * 100)}% Ability Power"));
        }

        return [.. gains, .. StatGains(veteran.Stats.WithPromotionBonus(), apex.Stats)];
    }

    private static Unit PromotedUnit(UnitDefinition definition, int tier)
    {
        var unit = new Unit(new UnitId(1), definition, Faction.Player);
        while (unit.Tier < tier)
        {
            unit.Promote();
        }

        return unit;
    }

    /// <summary>The stat gains from <paramref name="flat"/> to <paramref name="actual"/>, each worded as the summaries word them.</summary>
    private static IEnumerable<string> StatGains(UnitStats flat, UnitStats actual)
    {
        (string Name, double Gain, string Unit)[] deltas =
        [
            ("Max HP", actual.MaxHp - flat.MaxHp, ""),
            ("Attack", actual.Offense.Attack - flat.Offense.Attack, ""),
            ("Flux", actual.Offense.Flux - flat.Offense.Flux, ""),
            ("Haste", actual.Offense.Haste - flat.Offense.Haste, ""),
            ("Crit Chance", (actual.Offense.CritChance - flat.Offense.CritChance) * 100, "%"),
            ("Armor", actual.Armor - flat.Armor, ""),
            ("Leech", (actual.Leech - flat.Leech) * 100, "%"),
            ("Range", actual.Range - flat.Range, "")
        ];
        return deltas
            .Where(delta => Math.Abs(delta.Gain) > 1e-9)
            .Select(delta => string.Create(CultureInfo.InvariantCulture, $"+{Math.Round(delta.Gain, 2):0.##}{delta.Unit} {delta.Name}"));
    }

    private static IEnumerable<string> ThornsAndExecuteGains(Unit unit)
    {
        if (unit.ThornsDamage > 0)
        {
            yield return $"+{unit.ThornsDamage} Thorns";
        }

        if (unit.ExecuteThresholdPercent > 0.0)
        {
            yield return string.Create(CultureInfo.InvariantCulture, $"+{Math.Round(unit.ExecuteThresholdPercent * 100)}% Execute Threshold");
        }
    }

    /// <summary>The gains as a summary words them: one alone, or a list ending in "&amp;".</summary>
    private static string GainsText(List<string> gains) =>
        gains.Count <= 1 ? string.Concat(gains) : string.Join(", ", gains[..^1]) + " & " + gains[^1];

    private static string FluxScaledText(FluxScaledAmount amount) =>
        string.Create(CultureInfo.InvariantCulture, $"{amount.Base} (+{Math.Round(amount.FluxRatio * 100)}% Flux)");

    private AbilityDefinition AbilityNamed(string abilityId) =>
        _content.Units.Values
            .Select(unit => unit.Kit.ActiveAbility)
            .OfType<AbilityDefinition>()
            .Single(ability => ability.Id == new AbilityDefId(abilityId));

    private IReadOnlyList<EffectStep> Ability(string abilityId) => AbilityNamed(abilityId).Effects;

    /// <summary>The steps of the card, augment or ability named <paramref name="owner"/>.</summary>
    private IReadOnlyList<EffectStep> StepsOf(string owner)
    {
        if (_content.Cards.TryGetValue(new CardDefId(owner), out CardDefinition? card))
        {
            return card.Play.OrderEffects ?? throw new InvalidOperationException($"{owner} is not an order card.");
        }

        return _content.Augments.TryGetValue(new AugmentDefId(owner), out TriggerDefinition? trigger) ? trigger.Reaction?.Effects ?? [] : Ability(owner);
    }

    /// <summary>The text of the card, augment or ability named <paramref name="owner"/>.</summary>
    private string TextOf(string owner)
    {
        if (_content.Cards.TryGetValue(new CardDefId(owner), out CardDefinition? card))
        {
            return card.Description;
        }

        return _content.Augments.TryGetValue(new AugmentDefId(owner), out TriggerDefinition? trigger) ? trigger.Description : AbilityNamed(owner).Description;
    }
}
