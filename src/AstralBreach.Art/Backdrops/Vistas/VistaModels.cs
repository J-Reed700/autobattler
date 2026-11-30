using PixelForge.Scenery;

namespace AstralBreach.Art.Backdrops.Vistas;

/// <summary>Picks the scene for a backdrop kind.</summary>
public static class VistaModels
{
    public static VistaScene Build(BackdropKind kind) => kind switch
    {
        BackdropKind.Citadel => CitadelVista.Build(),
        BackdropKind.Breach => BreachVista.Build(),
        BackdropKind.ForgeSpire => ForgeVista.Spire(),
        BackdropKind.ForgeCamp => ForgeVista.Camp(),
        BackdropKind.Singularity => SingularityVista.Build(),
        BackdropKind.Market => MarketVista.Build(),
        BackdropKind.Shrine => ShrineVista.Build(),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "No vista is defined for this backdrop kind."),
    };
}
