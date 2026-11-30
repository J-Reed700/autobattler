using System.Collections.Frozen;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// A unit the scenario makes to stand beside the battle's, set apart by what a standee's look reads: its definition
/// id, whose portrait it shows and whose words can pick its rim color, its class, faction, traits, hero flag, tier,
/// shield, statuses and most HP.
/// </summary>
internal sealed record BoardGalleryUnit(string DefId, UnitClass Class, Faction Faction, IReadOnlyList<UnitTrait>? Traits)
{
    public bool IsHero { get; init; }

    public int Tier { get; init; } = 1;

    public int MaxHp { get; init; } = 80;

    public int Shield { get; init; }

    public IReadOnlyDictionary<StatusType, int> Statuses { get; init; } = FrozenDictionary<StatusType, int>.Empty;

    /// <summary>A player champion with no traits, so only the words of <paramref name="defId"/> can pick its rim color.</summary>
    public static BoardGalleryUnit Named(string defId) => new(defId, UnitClass.Champion, Faction.Player, []);
}
