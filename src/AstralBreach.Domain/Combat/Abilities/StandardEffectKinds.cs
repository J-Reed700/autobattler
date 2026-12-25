using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Abilities.Execution.Actions;
using AstralBreach.Domain.Combat.Abilities.Execution.Amounts;
using AstralBreach.Domain.Combat.Abilities.Execution.Riders;
using AstralBreach.Domain.Combat.Abilities.Execution.Steps;
using AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

namespace AstralBreach.Domain.Combat.Abilities;

/// <summary>The rule for every kind of effect part in the content model. A new kind of part adds its rule here.</summary>
internal static class StandardEffectKinds
{
    public static EffectKinds Create() => new(Steps(), Selectors(), Actions(), Amounts(), Riders());

    private static IStepRunner[] Steps() =>
    [
        new TargetedStepRunner(),
        new PolarityStepRunner(),
        new BankEnergyStepRunner(),
        new DrawCardsStepRunner(),
        new GrantEnergyStepRunner(),
        new GainEmbersStepRunner(),
        new GainConduitStepRunner(),
        new PayCommanderHealthStepRunner(),
        new ShiftPolarityStepRunner(),
        new ForgeConstructStepRunner(),
        new SummonStepRunner(),
    ];

    private static ITargetChooser[] Selectors() =>
    [
        new AdjacentChooser(),
        new AllChooser(),
        new CommanderChooser(),
        new HexLineChooser(),
        new LowestHealthChooser(),
        new LowestHealthRatioChooser(),
        new NearestFirstChooser(),
        new PrimaryTargetChooser(),
        new PrimaryTargetOrCommanderChooser(),
        new SelfChooser(),
        new TargetAllyOrSelfChooser(),
        new TargetNonCommanderAllyChooser(),
        new TargetOrLowestHealthChooser(),
        new TargetOrMostStacksChooser(),
        new WithinRadiusChooser(),
    ];

    private static IActionRunner[] Actions() =>
    [
        new ApplyStatusRunner(),
        new BlinkRunner(),
        new BuffRunner(),
        new BuffStatRunner(),
        new BurstBlightRunner(),
        new CleanseRunner(),
        new DamageRunner(),
        new DashAndCleaveRunner(),
        new DespawnRunner(),
        new DetonateBlightRunner(),
        new DetonatePlasmaBurnRunner(),
        new DrainManaRunner(),
        new ExecuteRunner(),
        new FillManaRunner(),
        new GrantManaRunner(),
        new GrantShieldRunner(),
        new HealRunner(),
        new KnockbackRunner(),
        new PromoteRunner(),
        new PullRunner(),
        new RelocateRunner(),
        new SacrificeRunner(),
        new ShieldBashRunner(),
        new SiphonManaRunner(),
        new StripShieldRunner(),
        new SwapRunner(),
    ];

    private static IAmountRule[] Amounts() =>
    [
        new FlatAmountRule(),
        new FluxScaledAmountRule(),
        new HalfAmountRule(),
        new PerXAmountRule(),
        new PlusPerConduitAmountRule(),
        new PlusPerForgeAmountRule(),
        new PlusPerEmberAmountRule(),
        new PlusPerTargetStatusAmountRule(),
    ];

    private static IRiderRule[] Riders() =>
    [
        new RequireXRule(),
        new RewardOnKillRule(),
        new ShiftPolarityAfterRule(),
        new SpendAllEmbersRule(),
        new StatusOnHitRule(),
    ];
}
