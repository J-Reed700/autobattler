using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Battle.Setup;

/// <summary>
/// What a battle runs on besides its content: the board, the player's deck, the bus its rules talk through, the
/// random source, how effects run and how statuses act. The battle owns the grid and the deck from then on.
/// </summary>
public sealed record BattleServices(
    BattlefieldGrid Grid,
    DeckAggregate Deck,
    IDomainEventBus EventBus,
    IRandomNumberGenerator Rng,
    IEffectExecutor EffectExecutor,
    IReadOnlyList<IStatusEffectHandler> StatusHandlers)
{
    public BattlefieldGrid Grid { get; } = Grid ?? throw new ArgumentNullException(nameof(Grid));

    public DeckAggregate Deck { get; } = Deck ?? throw new ArgumentNullException(nameof(Deck));

    public IDomainEventBus EventBus { get; } = EventBus ?? throw new ArgumentNullException(nameof(EventBus));

    public IRandomNumberGenerator Rng { get; } = Rng ?? throw new ArgumentNullException(nameof(Rng));

    public IEffectExecutor EffectExecutor { get; } = EffectExecutor ?? throw new ArgumentNullException(nameof(EffectExecutor));

    public IReadOnlyList<IStatusEffectHandler> StatusHandlers { get; } =
        StatusHandlers ?? throw new ArgumentNullException(nameof(StatusHandlers));
}
