namespace AstralBreach.Domain.Content.Promotions;

/// <summary>What a unit's Veteran bonus raises.</summary>
public enum VeteranBonusKind
{
    /// <summary>The thorns damage the unit reflects.</summary>
    Thorns = 0,

    /// <summary>The share of the damage it deals that heals the unit.</summary>
    Leech = 1,

    /// <summary>How many hexes it attacks from.</summary>
    Range = 2,

    /// <summary>The share of an enemy's HP below which its hits execute.</summary>
    ExecuteThreshold = 3,

    /// <summary>The unit's Haste.</summary>
    Haste = 4,

    /// <summary>The unit's Max HP.</summary>
    MaxHp = 5,
}
