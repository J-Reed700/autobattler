namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>An event's claim to be the blow that killed the commander, in the words the run-end summary shows.</summary>
/// <param name="Summary">The plain sentence that describes the blow.</param>
/// <param name="ReplacesEarlier">
/// Whether the claim stands over one already made. The commander's death does; the damage that left the commander at
/// no HP only stands if nothing claimed the blow first.
/// </param>
internal sealed record KillingBlow(string Summary, bool ReplacesEarlier);
