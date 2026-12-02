using AstralBreach.Application.Ports;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>Finds each trigger's <see cref="TriggerHome"/> from the content that references it.</summary>
internal sealed class TriggerHomes
{
    private readonly Dictionary<AugmentDefId, RelicDefId> _relics = [];
    private readonly Dictionary<AugmentDefId, UnitDefId> _innates = [];
    private readonly HashSet<AugmentDefId> _items;
    private readonly HashSet<AugmentDefId> _doctrines;
    private readonly UnitFactions _factions;

    public TriggerHomes(IContentCatalog content, UnitFactions factions)
    {
        ArgumentNullException.ThrowIfNull(content);
        _factions = factions ?? throw new ArgumentNullException(nameof(factions));

        // A trigger carried by several relics or units lives with the first of them.
        foreach ((AugmentDefId trigger, RelicDefId relic) in TriggerSeam.RelicTriggers(content))
        {
            _relics.TryAdd(trigger, relic);
        }

        foreach ((AugmentDefId trigger, UnitDefId unit) in TriggerSeam.InnateTriggers(content))
        {
            _innates.TryAdd(trigger, unit);
        }

        _items = TriggerSeam.ItemTriggers(content).ToHashSet();
        _doctrines = TriggerSeam.DoctrineTriggers(content).ToHashSet();
    }

    public TriggerHome For(AugmentDefId trigger)
    {
        if (_relics.TryGetValue(trigger, out RelicDefId relic))
        {
            return new TriggerHome(relic, null, OnCommander: false, Faction.Player);
        }

        if (_innates.TryGetValue(trigger, out UnitDefId unit))
        {
            return new TriggerHome(null, unit, OnCommander: false, _factions.For(unit)[0]);
        }

        return _doctrines.Contains(trigger)
            ? new TriggerHome(null, null, OnCommander: false, Faction.Enemy)
            : new TriggerHome(null, null, OnCommander: _items.Contains(trigger), Faction.Player);
    }
}
