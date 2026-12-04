namespace AstralBreach.Domain.Primitives;

/// <summary>What a room did for the run as it was left for the map.</summary>
public enum RoomOutcomeKind
{
    /// <summary>The Reliquary Vault gave an item.</summary>
    VaultGear = 0,

    /// <summary>The Reliquary Vault gave a relic.</summary>
    VaultRelic = 1,

    /// <summary>The Reliquary Vault paid out its Salvage cache and upgraded a deck card.</summary>
    VaultSalvageCache = 2,

    /// <summary>The Armory Relay gave an item.</summary>
    ArmoryGear = 3,

    /// <summary>The Armory Relay gave a card from its draft.</summary>
    ArmoryDraft = 4,

    /// <summary>The Armory Relay copied a deck card.</summary>
    ArmoryReplicate = 5,

    /// <summary>The shrine's choice was made, and its content tells what it did.</summary>
    ShrineChoice = 6
}
