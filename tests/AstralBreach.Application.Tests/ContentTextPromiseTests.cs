using System.Globalization;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Content says exactly what its data does. Where the text promised what the data once set but no rule read, the
/// rule now reads it: a line that reaches as far as its text states, a cleanse of the caster its text names, a shield
/// its text grants. Where the text stated other figures than the data, the text now states the data's: forge figures,
/// flux-scaled figures and Haste bonuses. And a reward no text offers is gone.
/// </summary>
public sealed class ContentTextPromiseTests
{
    private readonly JsonContentCatalog _content = TestHelpers.LoadRealCatalog();

    /// <summary>Overcharge Thrust: "Fire a 2-hex Flux line for 16 damage + 2 Overload and shield self 16."</summary>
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
        TargetedStep step = Assert.Single(_content.GetAugment(new AugmentDefId("innate_banner_tactician")).Effects.OfType<TargetedStep>());

        Assert.Equal(TargetSide.Allies, Assert.IsType<AdjacentSelector>(step.Targets).Side);
        Assert.Contains(new GrantShieldAction(new FlatAmount(10)), step.Actions);
    }

    /// <summary>A forge's text gives its Attack, Max HP and Shield, in that order, as <paramref name="figures"/>.</summary>
    [Theory]
    [InlineData("aug_arm_forge_beacon_core", "(+4/+10/+10)", 4, 10, 10)]
    [InlineData("innate_banner_forge_foundry", "(+3/+8/+8)", 3, 8, 8)]
    [InlineData("relic_molten_tongs", "(+4/+12/+12)", 4, 12, 12)]
    [InlineData("card_stoke_the_forge", "(+2 Attack, +4 Max HP, +8 Shield;", 2, 4, 8)]
    [InlineData("card_hammer_of_dawn", "(+2 Attack, +4 Max HP, +8 Shield)", 2, 4, 8)]
    [InlineData("card_forge_molten_quench", "(+5 ATK / +14 HP / +18 Shield)", 5, 14, 18)]
    [InlineData("ab_forge_cinder_triage", "(+3/+8/+8)", 3, 8, 8)]
    [InlineData("ab_forge_rivet_shield", "(+2/+10/+10)", 2, 10, 10)]
    [InlineData("ab_forge_hyperion_verdict", "(+6/+16/+16)", 6, 16, 16)]
    [InlineData("ab_solarius_sovereign_decree", "(+2 Attack, +4 HP, 10 Shield)", 2, 4, 10)]
    public void EachForgeGivesTheFiguresItsTextStates(string owner, string figures, int attack, int maxHp, int shield)
    {
        ForgeConstructStep forge = Assert.Single(StepsOf(owner).OfType<ForgeConstructStep>());

        Assert.Equal((attack, maxHp, shield), (forge.AttackBonus, forge.MaxHpBonus, forge.ShieldBonus));
        Assert.Contains(figures, TextOf(owner));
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
        _content.Augments.Values.Select(augment => (augment.Id.Value, augment.Description, augment.BonusHaste))
            .Concat(_content.Cards.Values
                .Where(card => card.AugmentDefId.HasValue)
                .Select(card => (card.Id.Value, card.Description, _content.Augments[card.AugmentDefId!.Value].BonusHaste)))
            .Concat(_content.Items.Values.Select(item => (item.Id.Value, item.Description, item.BonusHaste)))
            .Concat(_content.Enchantments.Values.Select(enchantment => (enchantment.Id.Value, enchantment.Description, enchantment.BonusHaste)));

    private static string FluxScaledText(FluxScaledAmount amount) =>
        string.Create(CultureInfo.InvariantCulture, $"{amount.Base} (+{Math.Round(amount.FluxRatio * 100)}% Flux)");

    private AbilityDefinition AbilityNamed(string abilityId) =>
        _content.Units.Values
            .Select(unit => unit.ActiveAbility)
            .OfType<AbilityDefinition>()
            .Single(ability => ability.Id == new AbilityDefId(abilityId));

    private IReadOnlyList<EffectStep> Ability(string abilityId) => AbilityNamed(abilityId).Effects;

    /// <summary>The steps of the card, augment or ability named <paramref name="owner"/>.</summary>
    private IReadOnlyList<EffectStep> StepsOf(string owner)
    {
        if (_content.Cards.TryGetValue(new CardDefId(owner), out CardDefinition? card))
        {
            return card.OrderEffects ?? throw new InvalidOperationException($"{owner} is not an order card.");
        }

        return _content.Augments.TryGetValue(new AugmentDefId(owner), out TriggerDefinition? trigger) ? trigger.Effects : Ability(owner);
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
