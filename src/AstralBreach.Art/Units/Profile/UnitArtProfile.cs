namespace AstralBreach.Art.Units.Profile;

/// <summary>
/// Everything that decides how one unit looks. <paramref name="Scale"/> grows heroes and bosses,
/// <paramref name="Bulk"/> in [0, 1] thickens the frame, and <paramref name="Seed"/> drives the small
/// deterministic variations that keep two units of the same recipe apart.
/// </summary>
public sealed record UnitArtProfile(
    UnitFaction Faction,
    BodyPlan Plan,
    UnitLoadout Loadout,
    StructureKind Structure,
    float Scale,
    float Bulk,
    uint Seed)
{
    public bool IsCommander { get; init; }

    public bool IsBoss { get; init; }

    public FlyerRole Flyer { get; init; }

    public InsectRole Insect { get; init; }
}
