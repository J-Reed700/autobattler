using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>
/// A deployment: a legendary hero of the player's, toasted by name, or an enemy wave arriving after the battle began,
/// which may bring a boss.
/// </summary>
internal sealed class UnitDeployedJuice : EventJuice<UnitDeployedEvent>
{
    public override void Note(UnitDeployedEvent ev, JuiceBatch batch)
    {
        if (ev.Faction == Faction.Player && batch.Catalog.GetUnit(ev.UnitDefId) is { Profile.IsLegendaryHero: true } hero)
        {
            batch.Mark(BatchMoment.HeroDeploy);
            batch.Toast($"HERO DEPLOYED: {hero.Name}");
        }
        else if (ev.Faction == Faction.Enemy && ev.Tick > 0)
        {
            batch.Mark(BatchMoment.EnemyWave);
            UnitDefinition enemy = batch.Catalog.GetUnit(ev.UnitDefId);
            if (enemy.Profile.UnitClass == UnitClass.Boss)
            {
                batch.BossArrived(new BossArrival(ev.UnitDefId, enemy.Name, batch.VisualStageOf(ev.UnitId)));
            }
        }
    }
}
