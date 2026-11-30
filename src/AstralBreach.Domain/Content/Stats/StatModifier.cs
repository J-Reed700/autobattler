namespace AstralBreach.Domain.Content.Stats;

/// <summary>
/// Additive changes to a unit's stats; a stat left unset does not change. Both a combat buff from an effect and
/// the bonuses an equipment trigger grants when attached are one of these.
/// </summary>
public sealed record StatModifier
{
    public int MaxHp { get; init; }

    public int Attack { get; init; }

    public int Flux { get; init; }

    public int Armor { get; init; }

    public double Haste { get; init; }

    public double Leech { get; init; }

    public int Range { get; init; }
}
