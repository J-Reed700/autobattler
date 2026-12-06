using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Camera;

/// <summary>
/// The board camera's purely visual motion: an idle sway, a shake that heavy hits add to, and a punch (a brief
/// dolly-in with a FOV kick) on big moments. Shake and punch decay each frame the board plays.
/// </summary>
internal sealed class CameraMotion
{
    public const float BaseFov = 38.0f;

    public static readonly Vector3 BasePosition = new(0.0f, 9.6f, 8.8f);
    public static readonly Vector3 LookTarget = new(0.0f, -0.3f, 0.35f);

    private Vector3 _basePosition = BasePosition;
    private float _shakeIntensity;
    private float _punch;

    /// <summary>Frames the resting camera distance for <paramref name="board"/>'s dimensions (1x on 7x6, pulled back on 9x7 Colossal).</summary>
    public void FrameFor(BattleBoardSnapshot board)
    {
        ArgumentNullException.ThrowIfNull(board);
        float colScale = (float)board.Columns / BattleFactory.Board.Columns;
        float rowScale = (float)board.Rows / BattleFactory.Board.Rows;
        float scale = MathF.Max(1.0f, MathF.Max(colScale, rowScale));
        _basePosition = LookTarget + ((BasePosition - LookTarget) * scale);
    }

    /// <summary>Applies a brief, purely visual camera dolly-in, FOV kick, and micro-shake on heavy impacts.</summary>
    public void Punch(float intensity)
    {
        float clamped = Mathf.Clamp(intensity, 0.0f, 1.0f);
        if (clamped <= 0.001f)
        {
            return;
        }

        _punch = Mathf.Clamp(_punch + clamped, 0.0f, 1.0f);
        AddShake(clamped * 0.42f);
    }

    public void AddShake(float amount)
    {
        _shakeIntensity = Mathf.Clamp(_shakeIntensity + amount, 0.0f, 1.0f);
    }

    /// <summary>Stops any shake and punch at once, as a battle starting afresh does.</summary>
    public void Settle()
    {
        _shakeIntensity = 0.0f;
        _punch = 0.0f;
    }

    /// <summary>Lets the shake and punch die down by a frame of <paramref name="dt"/> seconds.</summary>
    public void Decay(float dt)
    {
        _shakeIntensity = Mathf.Max(0.0f, _shakeIntensity - (dt * 3.8f));
        _punch = Mathf.Max(0.0f, _punch - (dt * 4.8f));
    }

    /// <summary>The camera's pose at <paramref name="animTime"/> seconds into the board's life.</summary>
    public CameraPose PoseAt(float animTime)
    {
        Vector3 sway = new(
            Mathf.Sin(animTime * 0.45f) * 0.055f,
            Mathf.Cos(animTime * 0.35f) * 0.035f,
            0.0f);

        Vector3 shake = Vector3.Zero;
        if (_shakeIntensity > 0.001f)
        {
            float mag = _shakeIntensity * 0.16f;
            shake = new Vector3(
                Mathf.Sin(animTime * 52.0f) * mag,
                Mathf.Cos(animTime * 61.0f) * mag * 0.7f,
                Mathf.Sin(animTime * 43.0f) * mag * 0.5f);
        }

        float punchEase = _punch * _punch;
        Vector3 lookDir = (LookTarget - _basePosition).Normalized();
        Vector3 punchOffset = lookDir * (punchEase * 0.48f);
        return new CameraPose(_basePosition + sway + shake + punchOffset, BaseFov - (punchEase * 1.65f));
    }
}
