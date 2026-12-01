namespace AstralBreach.Domain.Content;

/// <summary>How a breach depth changes what a run starts with.</summary>
/// <param name="SalvageDelta">The change to the Salvage the run starts with.</param>
/// <param name="CommanderMaxHpDelta">The change to the commander's max HP the run starts with.</param>
public sealed record BreachStartModifiers(int SalvageDelta, int CommanderMaxHpDelta);
