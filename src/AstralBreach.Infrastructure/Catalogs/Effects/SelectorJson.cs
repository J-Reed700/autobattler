using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>Reads a target selector by its kind.</summary>
internal sealed class SelectorJson
{
    private readonly KindReader<TargetSelector> _reader = new(
        new UnreadSelector(),
        new Dictionary<string, Func<JsonFields, TargetSelector>>
        {
            ["self"] = _ => new SelfSelector(),
            ["commander"] = _ => new CommanderSelector(),
            ["primaryTarget"] = _ => new PrimaryTargetSelector(),
            ["primaryTargetOrCommander"] = _ => new PrimaryTargetOrCommanderSelector(),
            ["targetAllyOrSelf"] = _ => new TargetAllyOrSelfSelector(),
            ["targetNonCommanderAlly"] = _ => new TargetNonCommanderAllySelector(),
            ["all"] = fields => new AllSelector(Side(fields)),
            ["hexLine"] = fields => new HexLineSelector(Side(fields), Reach(fields)),
            ["lowestHealth"] = fields => new LowestHealthSelector(Side(fields)),
            ["lowestHealthRatio"] = fields => new LowestHealthRatioSelector(Side(fields)),
            ["targetOrLowestHealth"] = fields => new TargetOrLowestHealthSelector(Side(fields)),
            ["targetOrMostStacks"] = fields =>
                new TargetOrMostStacksSelector(Side(fields), fields.Named<StatusType>("status")),
            ["adjacent"] = fields => new AdjacentSelector(Side(fields), Center(fields)),
            ["nearestFirst"] = fields => new NearestFirstSelector(Side(fields), Center(fields)),
            ["withinRadius"] = fields =>
                new WithinRadiusSelector(Side(fields), Center(fields), fields.Int("radius", 1))
        });

    public TargetSelector Read(JsonFields? fields) => _reader.Read(fields);

    private static TargetSide Side(JsonFields fields) => fields.Named<TargetSide>("side");

    /// <summary>How many hexes from the source a line runs at most, when the line names it.</summary>
    private static int? Reach(JsonFields fields) => fields.Has("reach") ? fields.Int("reach", 1) : null;

    private static HexPoint Center(JsonFields fields) => ValueJson.Point(fields.Object("center"));
}
