using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>Reads a step rider by its kind.</summary>
internal sealed class RiderJson
{
    private readonly KindReader<StepRider> _reader = new(
        new UnreadRider(),
        new Dictionary<string, Func<JsonFields, StepRider>>
        {
            ["requireX"] = _ => new RequireXRider(),
            ["spendAllEmbers"] = _ => new SpendAllEmbersRider(),
            ["rewardOnKill"] = fields => new RewardOnKillRider(fields.Int("energy", 0), fields.Int("cards", 0)),
            ["shiftPolarityAfter"] = fields => new ShiftPolarityAfterRider(fields.Int("bonusConduit", 0)),
            ["statusOnHit"] = fields =>
                new StatusOnHitRider(fields.Named<StatusType>("status"), fields.Int("stacks", 1))
        });

    public StepRider Read(JsonFields? fields) => _reader.Read(fields);
}
