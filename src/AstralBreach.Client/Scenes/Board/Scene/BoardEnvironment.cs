using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>The board world's environment: a deep void backdrop, cool ambient light, bloom, and a faint fog.</summary>
internal static class BoardEnvironment
{
    public static void AddTo(SubViewport viewport)
    {
        var env = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = BoardPalette.VoidBackground,
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = BoardPalette.AmbientLight,
            AmbientLightEnergy = 0.65f,
            TonemapMode = Godot.Environment.ToneMapper.Aces,
            GlowEnabled = true,
            GlowIntensity = 0.45f,
            GlowBloom = 0.08f,
            GlowHdrThreshold = 1.15f,
            FogEnabled = true,
            FogLightColor = BoardPalette.Fog,
            FogDensity = 0.018f
        };
        viewport.AddChild(new WorldEnvironment { Name = "WorldEnv", Environment = env });
    }
}
