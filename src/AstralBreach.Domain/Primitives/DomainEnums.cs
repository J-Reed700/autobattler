namespace AstralBreach.Domain.Primitives;

public enum Faction
{
    Player = 0,
    Enemy = 1
}

public enum CardType
{
    Unit = 0,
    Order = 1,
    Augment = 2,
    Banner = 3
}

public enum CardTargetRule
{
    None = 0,
    DeployOrPromoteHex = 1,
    EmptyDeployHex = 2,
    AnyAlly = 3,
    AnyEnemy = 4,
    AnyUnit = 5,
    AnyHex = 6,
    OpenHexForCommander = 7
}

public enum CardRarity
{
    Starter = 0,
    Common = 1,
    Rare = 2,
    Heroic = 3
}

public enum ItemRarity
{
    Common = 0,
    Rare = 1,
    Mythic = 2
}

public enum CosmeticSlot
{
    Crown = 0,
    Aura = 1,
    Frame = 2,
    Mantle = 3
}

public enum CosmeticRarity
{
    Uncommon = 0,
    Rare = 1,
    Mythic = 2
}

public enum UnitTrait
{
    Aegis = 0,
    Flux = 1,
    Swarm = 2,
    Blight = 3,
    Chrono = 4,
    Reaper = 5,
    Forge = 6,
    Eclipse = 7,
    Kinetic = 8
}

public enum BattlePolarity
{
    Solar = 0,
    Umbral = 1
}

public enum RelicRarity
{
    Starter = 0,
    Common = 1,
    Rare = 2,
    Boss = 3
}

public enum EncounterTier
{
    Skirmish = 0,
    Elite = 1,
    Boss = 2
}

public enum UnitClass
{
    Commander = 0,
    Champion = 1,
    Swarm = 2,
    Banner = 3,
    Boss = 4
}

public enum MovementArchetype
{
    Vanguard = 0,
    PhaseStalker = 1,
    Skirmisher = 2,
    Bulwark = 3,
    Anchor = 4,
    Swarm = 5
}

public enum TargetingPriority
{
    Nearest = 0,
    LowestHp = 1,
    Furthest = 2,
    HighestMana = 3,
    CommanderHunter = 4
}

public enum StatusType
{
    PlasmaBurn = 0,
    RiftBleed = 1,
    Stasis = 2,
    Overload = 3,
    Blight = 4
}

public enum DamageType
{
    Kinetic = 0,
    Flux = 1,
    True = 2
}

public enum BattlePhase
{
    Command = 0,
    ClashPulse = 1,
    Ended = 2
}

public enum BattleOutcome
{
    InProgress = 0,
    Victory = 1,
    Defeat = 2
}

public enum TriggerPriority
{
    Innate = 0,
    Augment = 1,
    Status = 2,
    Relic = 3,
    Global = 4
}

public enum MapNodeType
{
    Skirmish = 0,
    Elite = 1,
    ForgeCamp = 2,
    VoidMarket = 3,
    AnomalyShrine = 4,
    Boss = 5,
    TreasureVault = 6,
    ArmoryRelay = 7
}

public enum SectorModifier
{
    None = 0,
    Overclocked = 1,
    IonStorm = 2,
    ReinforcedPerimeter = 3,
    FluxSurge = 4,
    BountySignal = 5,
    GravityWell = 6
}

public enum RunPhase
{
    MapNavigation = 0,
    InBattle = 1,
    BattleReward = 2,
    ForgeCamp = 3,
    VoidMarket = 4,
    AnomalyShrine = 5,
    Victory = 6,
    Defeat = 7,
    ActTransition = 8,
    TreasureVault = 9,
    ArmoryRelay = 10
}
