using AstralBreach.Art.Units.Profile;
using PixelForge.Celestial;

namespace AstralBreach.Art.Backdrops;

/// <summary>
/// Everything that distinguishes one backdrop from another: the scene, whose colours it borrows, the body in
/// its sky, and the seed that lays out its nebula and stars.
/// </summary>
public sealed record VistaRecipe(BackdropKind Kind, UnitFaction Look, CelestialPlacement Celestial, uint Seed);
