using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>Reads a unit action by its kind.</summary>
internal sealed class ActionJson
{
    private readonly AmountJson _amounts;
    private readonly KindReader<UnitAction> _reader;

    public ActionJson(AmountJson amounts)
    {
        _amounts = amounts;
        _reader = new KindReader<UnitAction>(
            new UnreadAction(),
            [.. PlainKinds(), .. AmountKinds(), .. StackKinds(), .. MovementKinds()]);
    }

    public UnitAction Read(JsonFields? fields) => _reader.Read(fields);

    private static Dictionary<string, Func<JsonFields, UnitAction>> PlainKinds() => new()
    {
        ["blink"] = _ => new BlinkAction(),
        ["cleanse"] = _ => new CleanseAction(),
        ["despawn"] = _ => new DespawnAction(),
        ["fillMana"] = _ => new FillManaAction(),
        ["promote"] = _ => new PromoteAction(),
        ["stripShield"] = _ => new StripShieldAction(),
        ["applyStatus"] = fields => new ApplyStatusAction(fields.Named<StatusType>("status"), fields.Int("stacks", 1)),
        ["drainMana"] = fields => new DrainManaAction(fields.Int("amount", 1)),
        ["grantMana"] = fields => new GrantManaAction(fields.Int("mana", 1)),
        ["buff"] = fields => new BuffAction(ValueJson.Modifier(fields.Object("modifier"))),
        ["execute"] = fields => new ExecuteAction(fields.Number("healthThreshold", 0.0, 1.0))
    };

    private Dictionary<string, Func<JsonFields, UnitAction>> AmountKinds() => new()
    {
        ["damage"] = fields => new DamageAction(fields.Named<DamageType>("damageType"), AmountIn(fields, "amount")),
        ["heal"] = fields => new HealAction(AmountIn(fields, "amount")),
        ["grantShield"] = fields => new GrantShieldAction(AmountIn(fields, "amount")),
        ["buffStat"] = fields => new BuffStatAction(fields.Named<BuffableStat>("stat"), AmountIn(fields, "amount")),
        ["swap"] = fields => new SwapAction(AmountIn(fields, "shield"), fields.Int("attackBonus", 0)),
        ["sacrifice"] = fields => new SacrificeAction(
            fields.Int("commanderHeal", 0),
            fields.Named<DamageType>("burstDamageType"),
            AmountIn(fields, "burstDamage"))
    };

    private static Dictionary<string, Func<JsonFields, UnitAction>> StackKinds() => new()
    {
        ["burstBlight"] = fields =>
            new BurstBlightAction(fields.Int("damagePerStack", 1), fields.Named<DamageType>("damageType")),
        ["detonateBlight"] = fields => new DetonateBlightAction(
            fields.Int("damagePerStack", 1),
            fields.Named<DamageType>("damageType"),
            fields.Int("splashRadius", 0)),
        ["detonatePlasmaBurn"] = fields => new DetonatePlasmaBurnAction(
            fields.Int("damagePerStack", 1),
            fields.Int("conduitPerBonusDamage", 1),
            fields.Named<DamageType>("damageType"),
            fields.Int("splashRadius", 0)),
        ["shieldBash"] = fields => new ShieldBashAction(
            fields.Int("baseDamage", 0),
            fields.Number("shieldRatio", 0.0),
            fields.Named<DamageType>("damageType"))
    };

    private Dictionary<string, Func<JsonFields, UnitAction>> MovementKinds() => new()
    {
        ["pull"] = fields => new PullAction(ValueJson.Point(fields.Object("toward")), fields.Int("distance", 1)),
        ["knockback"] = fields => new KnockbackAction(
            ValueJson.Point(fields.Object("awayFrom")),
            fields.Int("distance", 1),
            AmountIn(fields, "collisionDamage"),
            ValueJson.OptionalDose(fields, "collisionStatus")),
        ["dashAndCleave"] = fields => new DashAndCleaveAction(
            fields.Int("dashDistance", 1),
            fields.Int("cleaveRadius", 1),
            fields.Named<DamageType>("damageType"),
            AmountIn(fields, "damage"),
            fields.Int("knockbackDistance", 1),
            ValueJson.OptionalDose(fields, "collisionStatus")),
        ["siphonMana"] = fields => new SiphonManaAction(
            fields.Int("manaDrained", 1),
            fields.Number("minimumGrant", 0.0),
            fields.Int("recipients", 1),
            ValueJson.Point(fields.Object("recipientsNear"))),
        ["relocate"] = ReadRelocate
    };

    private static RelocateAction ReadRelocate(JsonFields fields)
    {
        RelocateStrategy strategy = fields.Named<RelocateStrategy>("strategy");
        return strategy == RelocateStrategy.TargetHex
            ? new RelocateAction(strategy, ValueJson.Point(fields.Object("destination")))
            : new RelocateAction(strategy);
    }

    private Amount AmountIn(JsonFields fields, string name) =>
        _amounts.Read(fields.Object(name));
}
