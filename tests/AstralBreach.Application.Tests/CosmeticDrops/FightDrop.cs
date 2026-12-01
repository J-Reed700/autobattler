using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.CosmeticDrops;

/// <summary>
/// One completed fight: its kind, whether it was won, the cosmetics the run showed once it completed, and the cosmetics
/// completing it unlocked.
/// </summary>
internal sealed record FightDrop(FightKind Kind, bool Won, IReadOnlyList<CosmeticDefId> Shown, IReadOnlyList<CosmeticDefId> Unlocked)
{
    public override string ToString() =>
        $"{(Won ? "won" : "lost")} {Kind}: shown [{string.Join(", ", Shown)}], unlocked [{string.Join(", ", Unlocked)}]";
}
