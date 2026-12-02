namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>Every effect playing on the board, by kind, aged together each frame.</summary>
internal sealed class LiveVfx
{
    public ActiveVfx<ShaderVfx> Strikes { get; } = new();

    public ActiveVfx<RingVfx> Rings { get; } = new();

    public ActiveVfx<SparkVfx> Sparks { get; } = new();

    public ActiveVfx<FlashVfx> Flashes { get; } = new();

    public ActiveVfx<FloatingTextVfx> Texts { get; } = new();

    public void Advance(float dt)
    {
        Strikes.Advance(dt);
        Rings.Advance(dt);
        Sparks.Advance(dt);
        Flashes.Advance(dt);
        Texts.Advance(dt);
    }

    public void Clear()
    {
        Strikes.Clear();
        Rings.Clear();
        Sparks.Clear();
        Flashes.Clear();
        Texts.Clear();
    }
}
