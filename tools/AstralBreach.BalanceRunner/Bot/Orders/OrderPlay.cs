using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>An order card the bot is deciding on: the card in hand, its definition and the board it would be played on.</summary>
internal sealed record OrderPlay(CardSnapshot Card, CardDefinition Order, BoardView View);
