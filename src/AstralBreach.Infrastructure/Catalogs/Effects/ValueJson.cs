using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>Reads the plain values effect parts hold: hex points, status doses and stat modifiers.</summary>
internal static class ValueJson
{
    /// <summary>
    /// A hex point: <c>{ "firstOf": ["TargetHex", ...], "fallback": { "col": 3, "row": 2 } }</c>. The fallback is
    /// optional and, when given, must lie on the battlefield.
    /// </summary>
    public static HexPoint Point(JsonFields? fields)
    {
        if (fields is null)
        {
            return new HexPoint([], null);
        }

        IReadOnlyList<HexAnchor> firstOf = fields.NamedList<HexAnchor>("firstOf");
        HexCoord? fallback = fields.OptionalObject("fallback") is JsonFields cell ? Cell(cell) : null;
        return new HexPoint(firstOf, fallback);
    }

    /// <summary>A status dose the object may leave out: <c>{ "status": "Stasis", "stacks": 1 }</c>.</summary>
    public static StatusDose? OptionalDose(JsonFields fields, string name) =>
        fields.OptionalObject(name) is JsonFields dose
            ? new StatusDose(dose.Named<StatusType>("status"), dose.Int("stacks", 1))
            : null;

    /// <summary>
    /// A stat modifier; each stat is optional, counts as 0 when left out and may not be negative. A modifier that
    /// changes no stat would make its buff do nothing, so at least one stat must be above 0.
    /// </summary>
    public static StatModifier Modifier(JsonFields? fields)
    {
        if (fields is null)
        {
            return new StatModifier();
        }

        var modifier = new StatModifier
        {
            MaxHp = fields.OptionalInt("maxHp", 0),
            Attack = fields.OptionalInt("attack", 0),
            Flux = fields.OptionalInt("flux", 0),
            Armor = fields.OptionalInt("armor", 0),
            Haste = fields.OptionalNumber("haste", 0.0),
            Leech = fields.OptionalNumber("leech", 0.0),
            Range = fields.OptionalInt("range", 0)
        };
        if (!fields.Failed)
        {
            // Only a modifier whose stats all read is judged as a whole, so one bad stat is reported once.
            fields.CheckRange(modifier != new StatModifier());
        }

        return modifier;
    }

    private static HexCoord Cell(JsonFields cell) =>
        HexCoord.FromOffset(
            cell.Int("col", 0, BattlefieldGrid.DefaultColumns - 1),
            cell.Int("row", 0, BattlefieldGrid.DefaultRows - 1));
}
