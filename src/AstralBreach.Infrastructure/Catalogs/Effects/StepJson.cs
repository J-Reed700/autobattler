using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>Reads an effect step by its kind, with the selector, actions and riders a targeted step holds.</summary>
internal sealed class StepJson
{
    private readonly SelectorJson _selectors = new();
    private readonly ActionJson _actions = new(new AmountJson());
    private readonly RiderJson _riders = new();
    private readonly KindReader<EffectStep> _reader;

    public StepJson()
    {
        _reader = new KindReader<EffectStep>(new UnreadStep(), [.. PlayerKinds(), .. BoardKinds()]);
    }

    public EffectStep Read(JsonFields? fields) => _reader.Read(fields);

    private static Dictionary<string, Func<JsonFields, EffectStep>> PlayerKinds() => new()
    {
        ["bankEnergy"] = fields => new BankEnergyStep(fields.Int("energy", 1)),
        ["drawCards"] = fields => new DrawCardsStep(fields.Int("cards", 1)),
        ["grantEnergy"] = fields => new GrantEnergyStep(fields.Int("energy", 1)),
        ["gainEmbers"] = fields => new GainEmbersStep(fields.Int("embers", 1)),
        ["gainConduit"] = fields => new GainConduitStep(fields.Int("conduit", 1)),
        ["shiftPolarity"] = fields => new ShiftPolarityStep(fields.Int("bonusConduit", 0)),
        ["payCommanderHealth"] = fields => new PayCommanderHealthStep(fields.Int("health", 1))
    };

    private Dictionary<string, Func<JsonFields, EffectStep>> BoardKinds() => new()
    {
        ["targeted"] = fields => new TargetedStep(
            _selectors.Read(fields.Object("targets")),
            [.. fields.Objects("actions", 1).Select(_actions.Read)],
            [.. fields.OptionalObjects("riders").Select(_riders.Read)]),
        ["polarity"] = fields => new PolarityStep(Read(fields.Object("solar")), Read(fields.Object("umbral"))),
        ["summon"] = fields => new SummonStep(
            fields.UnitId("unit"),
            fields.Int("count", 1),
            ValueJson.Point(fields.Object("at"))),
        ["forgeConstruct"] = fields => new ForgeConstructStep(
            fields.UnitId("construct"),
            fields.Int("attackBonus", 0),
            fields.Int("maxHpBonus", 0),
            fields.Int("shieldBonus", 0))
    };
}
