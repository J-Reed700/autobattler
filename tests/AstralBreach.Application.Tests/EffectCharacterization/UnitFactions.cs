using AstralBreach.Application.Ports;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// The sides a unit fights on in content: the enemy's when an encounter spawns it, the player's when a card
/// deploys it, when it is a commander, or when no encounter spawns it (a summon).
/// </summary>
internal sealed class UnitFactions
{
    private readonly IContentCatalog _content;
    private readonly HashSet<UnitDefId> _spawnedByEncounters;
    private readonly HashSet<UnitDefId> _deployedByCards;

    public UnitFactions(IContentCatalog content)
    {
        _content = content ?? throw new ArgumentNullException(nameof(content));
        _spawnedByEncounters = content.Encounters.Values.SelectMany(e => e.Spawns).Select(s => s.UnitDefId).ToHashSet();
        _deployedByCards = content.Cards.Values.Select(c => c.Play.DeployUnitDefId).OfType<UnitDefId>().ToHashSet();
    }

    public IReadOnlyList<Faction> For(UnitDefId unit)
    {
        bool enemy = _spawnedByEncounters.Contains(unit);
        bool player = !enemy || _deployedByCards.Contains(unit) || _content.GetUnit(unit).Profile.UnitClass == UnitClass.Commander;
        var factions = new List<Faction>(2);
        if (player)
        {
            factions.Add(Faction.Player);
        }

        if (enemy)
        {
            factions.Add(Faction.Enemy);
        }

        return factions;
    }
}
