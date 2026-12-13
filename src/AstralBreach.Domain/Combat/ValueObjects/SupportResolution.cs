namespace AstralBreach.Domain.Combat.ValueObjects;

/// <summary>Exact causal decomposition of a heal or shield grant: applied value, overheal, and Blight reduction denied.</summary>
/// <param name="Applied">Effective HP healed or Shield added.</param>
/// <param name="Overheal">Effective healing wasted above the target's Max HP (always zero for shields).</param>
/// <param name="BlightDenied">Raw healing or shielding prevented by the target's Blight status (-35%).</param>
public readonly record struct SupportResolution(int Applied, int Overheal, int BlightDenied);
