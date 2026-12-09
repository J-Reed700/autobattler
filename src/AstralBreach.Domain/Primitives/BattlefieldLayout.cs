namespace AstralBreach.Domain.Primitives;

/// <summary>
/// The battlefield board size and starting-zone layout an encounter is fought on.
/// </summary>
public enum BattlefieldLayout
{
    /// <summary>Standard 7-column by 6-row arena with player deploy columns 0..2.</summary>
    Standard7x6 = 0,

    /// <summary>Colossal 9-column by 7-row arena with player deploy columns 0..3.</summary>
    Colossal9x7 = 1,

    /// <summary>Leviathan 11-column by 8-row Void Dimension arena with player deploy columns 0..4.</summary>
    Leviathan11x8 = 2
}
