namespace AstralBreach.Domain.Primitives;

/// <summary>Why a run cannot take an anomaly shrine's choice right now.</summary>
public enum ShrineChoiceRefusal
{
    /// <summary>The choice costs more Salvage than the run holds.</summary>
    InsufficientSalvage = 0,

    /// <summary>The choice only upgrades a random card, and every card in the deck is already upgraded.</summary>
    CardAlreadyUpgraded = 1
}
