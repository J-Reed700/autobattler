using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Domain.Events;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Juice;

/// <summary>Plans the juice of batches of battle events as the battle screen does, on the game's real content.</summary>
internal sealed class Juices
{
    private readonly EventJuices _juices = new();
    private readonly IContentCatalog _catalog = ShippedContent.Catalog;

    /// <summary>The plan for <paramref name="events"/>, which left the battle as <paramref name="battle"/>, early in a pulse with no kills yet.</summary>
    public JuicePlan Plan(BattleSnapshot battle, params IDomainEvent[] events) => Plan(battle, KillStreak.None, events);

    /// <summary>The plan for <paramref name="events"/>, which left the battle as <paramref name="battle"/>, carrying <paramref name="streak"/> on.</summary>
    public JuicePlan Plan(BattleSnapshot battle, KillStreak streak, params IDomainEvent[] events) => _juices.Plan(events, battle, _catalog, streak);

    /// <summary>An empty batch of events that left the battle as <paramref name="battle"/>, to note moments in by hand.</summary>
    public JuiceBatch Batch(BattleSnapshot battle) => new(battle, _catalog, KillStreak.None);
}
