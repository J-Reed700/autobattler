using AstralBreach.Domain.Battle;

namespace AstralBreach.Application.Services;

/// <summary>
/// The Energy a Tactical Clash's Command Phases grant before relics, banked Energy and units' bonuses, for the screens
/// that tell the player what the mode plays like.
/// </summary>
public static class CommandPhaseEnergy
{
    /// <summary>The Energy of the opening Command Phase, before the first Clash Pulse.</summary>
    public const int Opening = BattleAggregate.OpeningCommandEnergy;

    /// <summary>The Energy of each Command Phase after a Clash Pulse.</summary>
    public const int AfterPulse = BattleAggregate.BaseCommandEnergy;
}
