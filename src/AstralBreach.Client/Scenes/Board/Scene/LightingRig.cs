using AstralBreach.Client.Scenes.Board.Lighting;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>The board's lights: a shadow-casting starlight key from above, and a rim light over each side's half.</summary>
internal sealed class LightingRig
{
    private readonly DirectionalLight3D _key;
    private readonly OmniLight3D _playerRim;
    private readonly OmniLight3D _enemyRim;

    private LightingRig(DirectionalLight3D key, OmniLight3D playerRim, OmniLight3D enemyRim)
    {
        _key = key;
        _playerRim = playerRim;
        _enemyRim = enemyRim;
    }

    /// <summary>Adds the lights to <paramref name="viewport"/>, lit as <paramref name="theme"/> says.</summary>
    public static LightingRig AddTo(SubViewport viewport, ActTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        var key = new DirectionalLight3D
        {
            Name = "StarlightKey",
            LightColor = theme.KeyLight,
            LightEnergy = PolarityLighting.BaseKeyEnergy,
            ShadowEnabled = true
        };
        viewport.AddChild(key);
        key.LookAtFromPosition(new Vector3(-7.0f, 12.0f, 6.0f), Vector3.Zero, Vector3.Up);

        var playerRim = new OmniLight3D
        {
            Name = "PlayerCyanRim",
            Position = new Vector3(-5.5f, 5.0f, 1.8f),
            LightColor = theme.PlayerRim,
            LightEnergy = 1.05f,
            OmniRange = 14.0f
        };
        viewport.AddChild(playerRim);

        var enemyRim = new OmniLight3D
        {
            Name = "EnemyCrimsonRim",
            Position = new Vector3(5.5f, 5.0f, -1.0f),
            LightColor = theme.EnemyRim,
            LightEnergy = 1.05f,
            OmniRange = 14.0f
        };
        viewport.AddChild(enemyRim);
        return new LightingRig(key, playerRim, enemyRim);
    }

    /// <summary>Lights the key and the player's rim as <paramref name="lighting"/> stands now.</summary>
    public void Show(PolarityLighting lighting)
    {
        _key.LightColor = lighting.KeyColor;
        _key.LightEnergy = lighting.KeyEnergy;
        _playerRim.LightColor = lighting.PlayerRimColor;
    }

    public void ShowEnemyRim(Color color) => _enemyRim.LightColor = color;
}
