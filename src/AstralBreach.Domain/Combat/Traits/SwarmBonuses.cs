using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>Swarm: Swarm units hit harder, and fallen allies are replaced by drones up to a cap each pulse.</summary>
internal sealed class SwarmBonuses(TieredBonus<int> attack, TieredBonus<int> deathDronesPerPulse)
{
    public TieredBonus<int> Attack { get; } = attack;

    public TieredBonus<int> DeathDronesPerPulse { get; } = deathDronesPerPulse;

    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            $"+{Amount(attack.Tier1)} ATK & {Amount(deathDronesPerPulse.Tier1)} Drones",
            $"+{Amount(attack.Tier2)} ATK & {Amount(deathDronesPerPulse.Tier2)} Drones"),
        Tier1: $"+{Amount(attack.Tier1)} Swarm ATK & {Amount(deathDronesPerPulse.Tier1)} Drone Respawns/Pulse",
        Tier2: $"+{Amount(attack.Tier2)} Swarm ATK & {Amount(deathDronesPerPulse.Tier2)} Drone Respawns/Pulse");
}
