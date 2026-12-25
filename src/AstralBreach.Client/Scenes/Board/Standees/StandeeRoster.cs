using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees;

/// <summary>
/// The standee of each unit on the board, kept in step with the latest snapshot. A standee the snapshot removes goes
/// to <see cref="RemovedUnits"/> where it stood, unless the board was reset.
/// </summary>
internal sealed class StandeeRoster
{
    private readonly ArtLibrary _art;
    private readonly Node3D _layer;
    private readonly RemovedUnits _removed;
    private readonly Func<BoardSpace> _currentSpace;
    private readonly Dictionary<UnitId, UnitStandee3D> _standees = [];
    private UnitId? _commander;

    public StandeeRoster(ArtLibrary art, Node3D layer, RemovedUnits removed, Func<BoardSpace> currentSpace)
    {
        _art = art;
        _layer = layer;
        _removed = removed;
        _currentSpace = currentSpace;
    }

    /// <summary>The units with a standee, in no set order.</summary>
    public IEnumerable<BoardUnit> Units => _standees.Select(pair => UnitOf(pair.Key, pair.Value));

    /// <summary>The player commander standee's equipped Aura/Frame consecration color, or null when unequipped.</summary>
    public Color? CommanderConsecrationColor => CommanderStandee()?.ConsecrationColor;

    /// <summary>
    /// Adds a standee for each new unit, moves each standee to its unit's hex (at once when <paramref name="instant"/>;
    /// a new standee starts there), and removes the standees of units that are gone.
    /// </summary>
    public void Sync(
        BattleSnapshot snapshot,
        bool instant,
        IReadOnlyList<HeroCosmeticDefinition> commanderCosmetics,
        ActiveCosmeticSetSnapshot? commanderSet)
    {
        _commander = snapshot.Commander.UnitId;
        var aliveIds = new HashSet<UnitId>();
        foreach (UnitSnapshot unit in snapshot.Battlefield.Units)
        {
            aliveIds.Add(unit.Id);
            UnitStandee3D standee = _standees.TryGetValue(unit.Id, out UnitStandee3D? existing) ? existing : AddStandee(unit.Id);
            standee.SyncState(unit, _currentSpace().FloorOf(unit.Position), instant);
            if (unit.Id == _commander)
            {
                standee.ApplyHeroCosmetics(commanderCosmetics);
                standee.ApplySetResonance(commanderSet);
            }
        }

        RemoveAllBut(aliveIds, instant);
        SyncArmyFrameEcho();
    }

    /// <summary>Updates the 3D Hero Cosmetic trophies rendered on the player's Commander standee and allied echo.</summary>
    public void ApplyCommanderCosmetics(IReadOnlyList<HeroCosmeticDefinition> cosmetics)
    {
        if (CommanderStandee() is { } commander)
        {
            commander.ApplyHeroCosmetics(cosmetics);
        }

        SyncArmyFrameEcho();
    }

    /// <summary>Updates active cosmetic set resonance visuals on the player's Commander standee.</summary>
    public void ApplyCommanderSetResonance(ActiveCosmeticSetSnapshot? activeSet)
    {
        if (CommanderStandee() is { } commander)
        {
            commander.ApplySetResonance(activeSet);
        }
    }

    private UnitStandee3D? CommanderStandee() =>
        _commander is { } id && _standees.TryGetValue(id, out UnitStandee3D? standee) ? standee : null;

    private void SyncArmyFrameEcho()
    {
        CommanderFrameEcho? echo = CommanderStandee()?.EquippedFrameEcho;
        foreach (UnitStandee3D standee in _standees.Values)
        {
            if (standee.Snapshot is { } unit && unit.Id != _commander)
            {
                standee.ApplyCommanderFrameEcho(unit.Faction == Faction.Player ? echo : null);
            }
        }
    }

    /// <summary>Lifts <paramref name="pickedUp"/>'s standee, hovering it over <paramref name="dragPreview"/>, and drops every other.</summary>
    public void ShowPickup(UnitId? pickedUp, Vector3? dragPreview)
    {
        foreach ((UnitId id, UnitStandee3D standee) in _standees)
        {
            bool picked = pickedUp.HasValue && pickedUp.Value == id;
            standee.SetPickedUp(picked, picked ? dragPreview : null);
        }
    }

    /// <summary>The standee of <paramref name="id"/>.</summary>
    /// <exception cref="KeyNotFoundException">The unit has no standee.</exception>
    public UnitStandee3D StandeeOf(UnitId id) =>
        _standees.TryGetValue(id, out UnitStandee3D? standee) ? standee : throw new KeyNotFoundException($"Unit {id.Value} has no standee.");

    public bool TryGetUnit(UnitId id, out BoardUnit unit)
    {
        if (_standees.TryGetValue(id, out UnitStandee3D? standee))
        {
            unit = UnitOf(id, standee);
            return true;
        }

        unit = default;
        return false;
    }

    /// <summary>
    /// The standees whose squared distance from <paramref name="epicenter"/> is at most <paramref name="reachSquared"/>,
    /// but <paramref name="excluded"/>'s.
    /// </summary>
    public IEnumerable<UnitStandee3D> Around(Vector3 epicenter, float reachSquared, UnitId excluded) =>
        _standees
            .Where(pair => pair.Key != excluded && pair.Value.Position.DistanceSquaredTo(epicenter) <= reachSquared)
            .Select(pair => pair.Value);

    /// <summary>Removes every standee immediately without recording deaths.</summary>
    public void Clear()
    {
        foreach (UnitStandee3D standee in _standees.Values)
        {
            _layer.RemoveChild(standee);
            standee.QueueFree();
        }

        _standees.Clear();
    }

    // Sync shows each standee its unit's snapshot as it adds it, so a standee without one is a broken roster.
    private static BoardUnit UnitOf(UnitId id, UnitStandee3D standee) =>
        new(id, standee.Position, standee.Snapshot ?? throw new InvalidOperationException($"Unit {id.Value}'s standee has shown no snapshot."));

    private UnitStandee3D AddStandee(UnitId id)
    {
        var standee = new UnitStandee3D(_art) { Name = $"Standee_{id.Value}" };
        _layer.AddChild(standee);
        _standees[id] = standee;
        return standee;
    }

    private void RemoveAllBut(HashSet<UnitId> aliveIds, bool instant)
    {
        var deadIds = _standees.Keys.Where(id => !aliveIds.Contains(id)).ToList();
        foreach (UnitId deadId in deadIds)
        {
            UnitStandee3D deadStandee = _standees[deadId];
            if (!instant)
            {
                UnitFootprint footprint = deadStandee.Snapshot?.Footprint
                    ?? throw new InvalidOperationException($"Unit {deadId.Value}'s standee has shown no snapshot.");
                _removed.Remember(deadId, new RemovedUnit(deadStandee.IsLarge || deadStandee.IsHero, deadStandee.Position, footprint));
            }

            deadStandee.QueueFree();
            _standees.Remove(deadId);
        }
    }
}
