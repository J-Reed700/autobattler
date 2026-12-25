using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>Reads an amount by its kind; no number in an amount may be negative.</summary>
internal sealed class AmountJson
{
    private readonly KindReader<Amount> _reader;

    public AmountJson()
    {
        _reader = new KindReader<Amount>(new UnreadAmount(), new Dictionary<string, Func<JsonFields, Amount>>
        {
            ["flat"] = fields => new FlatAmount(fields.Int("value", 0)),
            ["fluxScaled"] = fields => new FluxScaledAmount(fields.Int("base", 0), fields.Number("fluxRatio", 0.0)),
            ["perX"] = fields => new PerXAmount(fields.Int("perX", 0), fields.Number("fluxRatio", 0.0)),
            ["half"] = fields => new HalfAmount(Read(fields.Object("of")), fields.Int("atLeast", 0)),
            ["plusPerConduit"] = fields =>
                new PlusPerConduitAmount(Read(fields.Object("base")), fields.Int("bonusPerConduit", 0)),
            ["plusPerEmber"] = fields =>
                new PlusPerEmberAmount(Read(fields.Object("base")), fields.Int("bonusPerEmber", 0)),
            ["plusPerForge"] = fields =>
                new PlusPerForgeAmount(Read(fields.Object("base")), fields.Int("bonusPerForge", 0)),
            ["plusPerTargetStatus"] = fields => new PlusPerTargetStatusAmount(
                Read(fields.Object("base")),
                fields.Named<StatusType>("status"),
                fields.Int("bonusPerStack", 0))
        });
    }

    public Amount Read(JsonFields? fields) => _reader.Read(fields);
}
