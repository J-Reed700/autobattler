using AstralBreach.Domain.Battle.Augments;
using AstralBreach.Domain.Battle.Deployment;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>
/// The player's constructs. Forging builds a construct beside the commander when none of its kind is alive;
/// otherwise it reforges the oldest living one, making it stronger, and every second reforging promotes it.
/// </summary>
internal sealed class ForgeConstructs(
    UnitCatalog units,
    BattleRoster roster,
    PlayerDeployZone zone,
    UnitSpawner spawner,
    UnitEffects effects,
    PlayerSynergies synergies,
    UnitPromotions promotions)
{
    public const int ReforgesPerPromotion = 2;

    /// <summary>
    /// Builds or reforges a construct of <paramref name="constructDefId"/>, shielding it by <paramref name="shieldBonus"/>
    /// and the Forge synergy's armament in <paramref name="commanderId"/>'s name. Null when it cannot be built.
    /// </summary>
    public Unit? Forge(UnitDefId constructDefId, int attackBonus, int hpBonus, int shieldBonus, UnitId commanderId)
    {
        Unit? existing = roster.GetAlive(Faction.Player)
            .Where(unit => unit.Definition.Id == constructDefId)
            .OrderBy(unit => unit.Id)
            .FirstOrDefault();
        int shield = Math.Max(0, shieldBonus) + TraitSynergyService.GetForgeArmamentShield(synergies.Active);
        if (existing is null)
        {
            return Build(constructDefId, shield, commanderId);
        }

        effects.BuffStats(existing.Id, new StatModifier { Attack = Math.Max(0, attackBonus), MaxHp = Math.Max(0, hpBonus) });
        effects.GrantShield(commanderId, existing.Id, shield);
        existing.RecordForge();
        if (existing.ForgeCount % ReforgesPerPromotion == 0)
        {
            promotions.Promote(existing.Id);
        }

        return existing;
    }

    /// <summary>
    /// Builds the construct on the open deploy hex nearest the commander, or nearest the commander's starting hex once
    /// the commander has fallen; with the deploy zone full, on the nearest open hex anywhere; with the board full,
    /// the forging fizzles.
    /// </summary>
    private Unit? Build(UnitDefId constructDefId, int shield, UnitId commanderId)
    {
        UnitDefinition definition = units.Get(constructDefId);
        HexCoord anchor = roster.PositionOf(commanderId) ?? zone.CommanderStart;
        HexCoord? hex = zone.FindNearestOpen(anchor) ?? roster.Grid.FindNearestOpenHex(anchor);
        if (!hex.HasValue)
        {
            return null;
        }

        Unit built = spawner.TrySpawn(UnitArrival.Fresh(definition, Faction.Player, hex.Value))
            ?? throw new InvalidOperationException($"Construct '{constructDefId}' was refused the open hex {hex.Value}.");
        effects.GrantShield(commanderId, built.Id, shield);
        return built;
    }
}
