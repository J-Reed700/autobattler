using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// Stands units the scenario made on a battle's open hexes, in the board's hex order, so the board shows units the
/// battle never fields. Units given the same first id stand where the last ones did and keep their standees.
/// </summary>
internal sealed class BoardGallery
{
    private const int CurrentHp = 60;
    private const int MaxMana = 40;
    private const double Mana = 20.0;
    private const int Attack = 10;
    private const int Range = 1;
    private const double Haste = 1.0;

    private readonly BattleSnapshot _battle;
    private readonly List<HexCoord> _open;

    public BoardGallery(BattleSession session)
    {
        _battle = session.GetSnapshot();
        _open = [.. session.Board.Hexes.Where(hex => BoardHexes.IsEmpty(_battle, hex))];
    }

    /// <summary>The battle with <paramref name="units"/> on its first open hexes, their ids counted up from <paramref name="firstId"/>, and the battle's own commander still its commander.</summary>
    /// <exception cref="InvalidOperationException">The battle has too few open hexes, so the scenario lost its way.</exception>
    public BattleSnapshot With(int firstId, IReadOnlyList<BoardGalleryUnit> units) => Stand(firstId, units).Battle;

    /// <summary>
    /// The battle with <paramref name="units"/> stood as <see cref="With"/> does, the one at <paramref name="commanderIndex"/>
    /// the player's commander. A battle fields one commander, so it replaces the battle's own.
    /// </summary>
    /// <exception cref="InvalidOperationException">The battle has too few open hexes, or the unit at the index is not a player's commander.</exception>
    public BattleSnapshot WithCommander(int firstId, IReadOnlyList<BoardGalleryUnit> units, int commanderIndex)
    {
        (BattleSnapshot battle, List<UnitSnapshot> made) = Stand(firstId, units);
        UnitSnapshot commander = made[commanderIndex];
        return commander is { Faction: Faction.Player, Profile.UnitClass: UnitClass.Commander }
            ? battle with { Commander = battle.Commander with { UnitId = commander.Id } }
            : throw new InvalidOperationException($"Gallery unit {commanderIndex} is not a player's commander, so it cannot lead the battle.");
    }

    private (BattleSnapshot Battle, List<UnitSnapshot> Made) Stand(int firstId, IReadOnlyList<BoardGalleryUnit> units)
    {
        if (units.Count > _open.Count)
        {
            throw new InvalidOperationException($"The board has {_open.Count} open hexes for {units.Count} gallery units.");
        }

        List<UnitSnapshot> made = [.. units.Select((unit, i) => Snapshot(new UnitId(firstId + i), _open[i], unit))];
        return (_battle with { Battlefield = _battle.Battlefield with { Units = [.. _battle.Battlefield.Units, .. made] } }, made);
    }

    private static UnitSnapshot Snapshot(UnitId id, HexCoord hex, BoardGalleryUnit unit) =>
        new(
            id,
            unit.Faction,
            hex,
            new UnitProfileSnapshot(new UnitDefId(unit.DefId), unit.DefId, unit.Class, new UnitBehaviorSnapshot(MovementArchetype.Vanguard, TargetingPriority.Nearest, ActiveAbility: null), unit.Traits, unit.IsHero, new UnitLookSnapshot(UnitFootprint.Single, WeaponVfxKind.Hardlight)),
            new UnitConditionSnapshot(CurrentHp, unit.Shield, Mana, IsFrozen: false, unit.Statuses, CanReposition: false, BossPhase: null),
            new UnitStatsSnapshot(unit.MaxHp, MaxMana, Attack, Flux: Attack, Armor: 0, ThornsDamage: 0, new UnitStrikeSnapshot(Range, Haste)),
            new UnitLoadoutSnapshot(
                unit.Tier,
                UnlockedTierBonuses: UnlockedTierBonuses.None,
                new UnitTierBaselineSnapshot(Attack, Flux: Attack, Armor: 0, Range, Haste),
                AttachedAugments: [],
                EquippedItemIds: [],
                ShownPromotion: PromotionTiers.StageOf(unit.Tier)));
}
