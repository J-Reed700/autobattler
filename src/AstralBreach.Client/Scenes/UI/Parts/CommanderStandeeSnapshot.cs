using System.Collections.Frozen;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>Builds a preview <see cref="UnitSnapshot"/> for rendering a Commander standee inside the Wardrobe 3D stage.</summary>
internal static class CommanderStandeeSnapshot
{
    public static UnitSnapshot For(CommanderDefinition commander, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(catalog);
        UnitDefinition unit = catalog.GetUnit(commander.UnitDefId);
        UnitStats stats = unit.BaseStats;
        return new UnitSnapshot(
            new UnitId(1),
            Faction.Player,
            new HexCoord(0, 0),
            new UnitProfileSnapshot(
                commander.UnitDefId,
                commander.Name,
                UnitClass.Commander,
                unit.Profile.MovementArchetype,
                unit.Profile.TargetingPriority,
                unit.Profile.Traits,
                IsLegendaryHero: true),
            new UnitConditionSnapshot(stats.MaxHp, Shield: 0, Mana: 0.0, IsFrozen: false, FrozenDictionary<StatusType, int>.Empty, CanReposition: false),
            new UnitStatsSnapshot(
                stats.MaxHp,
                stats.Mana.Max,
                stats.Offense.Attack,
                stats.Offense.Flux,
                stats.Armor,
                ThornsDamage: 0,
                new UnitStrikeSnapshot(stats.Range, stats.Offense.Haste)),
            new UnitLoadoutSnapshot(
                Tier: 1,
                UnlockedTierBonuses.None,
                new UnitTierBaselineSnapshot(stats.Offense.Attack, stats.Offense.Flux, stats.Armor, stats.Range, stats.Offense.Haste),
                AttachedAugments: [],
                EquippedItemIds: []));
    }
}
