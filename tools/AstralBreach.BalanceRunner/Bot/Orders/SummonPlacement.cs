using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that summons units at a hex: the bot aims it where a frontline unit would deploy, and with the deployment
/// zone full at the front column's middle hex. The summons land next to the hex aimed at.
/// </summary>
internal sealed class SummonPlacement(DeployHexChoice deployHexes) : IOrderTactic
{
    private static readonly HexCoord FullZoneAim = HexCoord.FromOffset(2, 2);

    public bool Takes(CardDefinition order) => CardEffects.Has<SummonStep>(order);

    public TargetChoice Choose(OrderPlay play) =>
        TargetChoice.At(deployHexes.FirstOpen(DeployHexChoice.FrontlineColumns) ?? FullZoneAim);
}
