using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>User interaction callbacks wired from <see cref="ForgeAscendPage"/> back into <see cref="LiveForgeCamp"/>.</summary>
internal sealed record ForgeAscendCallbacks(
    Action<ForgeAscensionTributeKind> PickTribute,
    Action<RunCardId> PickTarget,
    Action<ForgeAscendSacrificeKey> PickSacrifice,
    Action Apply);
