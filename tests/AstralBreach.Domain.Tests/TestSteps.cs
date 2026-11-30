using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests;

/// <summary>
/// The effect steps the Domain tests run. Each is shaped like the content effect it is named for, so a test
/// states only the numbers it checks.
/// </summary>
internal static class TestSteps
{
    public static TargetedStep DamageTarget(int damage) =>
        On(new PrimaryTargetSelector(), new DamageAction(DamageType.Flux, Scaled(damage)));

    public static TargetedStep DamageTargetRefundingKill(int damage) =>
        new(
            new PrimaryTargetSelector(),
            [new DamageAction(DamageType.Flux, Scaled(damage))],
            [new RewardOnKillRider(Energy: 1, Cards: 1)]);

    public static TargetedStep DamageEnemiesAroundSource(int damage, int radius) =>
        On(
            new WithinRadiusSelector(TargetSide.Enemies, SourceThenTarget, radius),
            new DamageAction(DamageType.Flux, Scaled(damage)));

    public static TargetedStep DamageAllEnemiesPerBlightStack(int damage, int bonusPerStack) =>
        On(
            new AllSelector(TargetSide.Enemies),
            new DamageAction(
                DamageType.Flux,
                new PlusPerTargetStatusAmount(Scaled(damage), StatusType.Blight, bonusPerStack)));

    public static TargetedStep DamageAllEnemiesPerX(int perX, double fluxRatio, int plasmaBurn) =>
        new(
            new AllSelector(TargetSide.Enemies),
            [new DamageAction(DamageType.Flux, new PerXAmount(perX, fluxRatio))],
            [new RequireXRider(), new StatusOnHitRider(StatusType.PlasmaBurn, plasmaBurn)]);

    public static TargetedStep StripShieldsAndDamageAllEnemies(int damage, StatusType status, int stacks) =>
        new(
            new AllSelector(TargetSide.Enemies),
            [new StripShieldAction(), new DamageAction(DamageType.Flux, Scaled(damage))],
            [new StatusOnHitRider(status, stacks)]);

    /// <summary>Damage plus a bonus per Conduit to every enemy, then a polarity shift.</summary>
    public static TargetedStep ConduitSurge(int damage, int bonusPerConduit) =>
        new(
            new AllSelector(TargetSide.Enemies),
            [new DamageAction(DamageType.Flux, new PlusPerConduitAmount(Scaled(damage), bonusPerConduit))],
            [new ShiftPolarityAfterRider(BonusConduit: 0)]);

    /// <summary>
    /// In Solar, damage plus Conduit and Plasma Burn to an enemy; in Umbral, shield plus Conduit and mana to an ally.
    /// </summary>
    public static PolarityStep EclipseStrike(int amount, int plasmaBurn, int mana)
    {
        var plusConduit = new PlusPerConduitAmount(Scaled(amount), BonusPerConduit: 1);
        var solar = new TargetedStep(
            new TargetOrLowestHealthSelector(TargetSide.Enemies),
            [new DamageAction(DamageType.Flux, plusConduit)],
            [new StatusOnHitRider(StatusType.PlasmaBurn, plasmaBurn)]);
        TargetedStep umbral = On(
            new TargetOrLowestHealthSelector(TargetSide.Allies),
            new GrantShieldAction(plusConduit),
            new GrantManaAction(mana));
        return new PolarityStep(solar, umbral);
    }

    public static TargetedStep DetonateTargetBlight(int damagePerStack, int splashRadius) =>
        On(new PrimaryTargetSelector(), new DetonateBlightAction(damagePerStack, DamageType.Flux, splashRadius));

    public static TargetedStep BurstAllEnemiesBlight(int damagePerStack) =>
        On(new AllSelector(TargetSide.Enemies), new BurstBlightAction(damagePerStack, DamageType.Flux));

    public static TargetedStep DetonateMostBurnedEnemy(int damagePerStack, int conduitPerBonusDamage, int splashRadius) =>
        On(
            new TargetOrMostStacksSelector(TargetSide.Enemies, StatusType.PlasmaBurn),
            new DetonatePlasmaBurnAction(damagePerStack, conduitPerBonusDamage, DamageType.Flux, splashRadius));

    public static TargetedStep ShieldBashTarget(int baseDamage, double shieldRatio) =>
        On(new PrimaryTargetSelector(), new ShieldBashAction(baseDamage, shieldRatio, DamageType.Kinetic));

    /// <summary>Knocks the target away from the caster, then hits it for half the collision damage (at least 6).</summary>
    public static TargetedStep KnockTargetBack(int collisionDamage, int distance)
    {
        var awayFrom = new HexPoint([HexAnchor.SourceHex, HexAnchor.Commander], HexCoord.FromOffset(0, 2));
        return On(
            new PrimaryTargetSelector(),
            new KnockbackAction(awayFrom, distance, Scaled(collisionDamage), CollisionStatus: null),
            new DamageAction(DamageType.Kinetic, new HalfAmount(Scaled(collisionDamage), AtLeast: 6)));
    }

    public static TargetedStep PullEnemiesToCenter(int damage, int distance)
    {
        var center = new HexPoint(
            [HexAnchor.TargetHex, HexAnchor.SourceHex, HexAnchor.Commander],
            HexCoord.FromOffset(3, 2));
        return On(
            new NearestFirstSelector(TargetSide.Enemies, center),
            new PullAction(center, distance),
            new DamageAction(DamageType.Kinetic, Scaled(damage)));
    }

    public static TargetedStep SacrificeTargetAlly(int commanderHeal, int burstDamage, int blight) =>
        new(
            new TargetNonCommanderAllySelector(),
            [new SacrificeAction(commanderHeal, DamageType.Flux, Scaled(burstDamage))],
            [new StatusOnHitRider(StatusType.Blight, blight)]);

    public static TargetedStep SwapWithAlly(int shield, int attackBonus) =>
        On(new TargetAllyOrSelfSelector(), new SwapAction(Scaled(shield), attackBonus));

    public static TargetedStep ShieldSelf(int shield) =>
        On(new SelfSelector(), new GrantShieldAction(Scaled(shield)));

    public static TargetedStep ShieldAlliesAroundSource(int shield, int radius) =>
        On(new WithinRadiusSelector(TargetSide.Allies, SourceThenTarget, radius), new GrantShieldAction(Scaled(shield)));

    public static TargetedStep ShieldAlliesAroundTargetHex(int shield, int radius) =>
        On(
            new WithinRadiusSelector(
                TargetSide.Allies,
                new HexPoint([HexAnchor.TargetHex, HexAnchor.PrimaryTarget], null),
                radius),
            new GrantShieldAction(Scaled(shield)));

    public static TargetedStep ShieldAllAlliesPerForge(int shield, int bonusPerForge) =>
        On(
            new AllSelector(TargetSide.Allies),
            new GrantShieldAction(new PlusPerForgeAmount(Scaled(shield), bonusPerForge)));

    public static TargetedStep ManaToAdjacentAllies(int mana) =>
        On(new AdjacentSelector(TargetSide.Allies, SourceThenTarget), new GrantManaAction(mana));

    public static TargetedStep AttackToAllAllies(int attack) =>
        On(new AllSelector(TargetSide.Allies), new BuffStatAction(BuffableStat.Attack, Scaled(attack)));

    public static TargetedStep BuffAllAllies(StatModifier modifier) =>
        On(new AllSelector(TargetSide.Allies), new BuffAction(modifier));

    public static TargetedStep HasteManaAndShieldAllAllies(double haste, int mana, int shield) =>
        On(
            new AllSelector(TargetSide.Allies),
            new BuffAction(new StatModifier { Haste = haste }),
            new GrantManaAction(mana),
            new GrantShieldAction(new FlatAmount(shield)));

    public static TargetedStep BuffAndShieldTargetAlly(StatModifier modifier, int shield) =>
        On(new TargetAllyOrSelfSelector(), new BuffAction(modifier), new GrantShieldAction(new FlatAmount(shield)));

    public static TargetedStep PromoteTargetAlly(int shield) =>
        On(new TargetNonCommanderAllySelector(), new PromoteAction(), new GrantShieldAction(new FlatAmount(shield)));

    public static TargetedStep FillTargetAllyMana(int flux) =>
        On(new TargetAllyOrSelfSelector(), new FillManaAction(), new BuffAction(new StatModifier { Flux = flux }));

    public static TargetedStep CleanseAndFortifyAllies(int heal, int shield) =>
        On(
            new AllSelector(TargetSide.Allies),
            new CleanseAction(),
            new HealAction(Scaled(heal)),
            new GrantShieldAction(new FlatAmount(shield)));

    public static SummonStep SummonNearSource(UnitDefId unit, int count) => new(unit, count, SourceThenTarget);

    private static HexPoint SourceThenTarget => new([HexAnchor.SourceHex, HexAnchor.TargetHex], null);

    private static TargetedStep On(TargetSelector targets, params UnitAction[] actions) => new(targets, actions, []);

    private static FluxScaledAmount Scaled(int amount) => new(amount, 0.0);
}
