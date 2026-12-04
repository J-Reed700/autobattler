using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>What the log makes of one type of battle event.</summary>
internal interface ICombatLogFormatter
{
    /// <summary>The exact type of event this formatter writes.</summary>
    Type EventType { get; }

    /// <summary>What the log makes of <paramref name="ev"/>, an event of <see cref="EventType"/>.</summary>
    LoggedEvent Format(IDomainEvent ev, ICombatLogNames names);
}
