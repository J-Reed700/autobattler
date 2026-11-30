namespace AstralBreach.Domain.Primitives;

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
