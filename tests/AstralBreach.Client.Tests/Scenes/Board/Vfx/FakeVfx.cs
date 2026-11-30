using System.Globalization;
using AstralBreach.Client.Scenes.Board.Vfx;

namespace AstralBreach.Client.Tests.Scenes.Board.Vfx;

/// <summary>An effect that lasts <c>lifetime</c> seconds and writes each thing done to it in a shared log.</summary>
internal sealed class FakeVfx : IBoardVfx
{
    private readonly string _name;
    private readonly List<string> _log;
    private float _lifetime;

    public FakeVfx(string name, float lifetime, List<string> log)
    {
        _name = name;
        _lifetime = lifetime;
        _log = log;
    }

    public bool IsFinished => _lifetime <= 0.0f;

    public void Advance(float dt)
    {
        _lifetime -= dt;
        _log.Add(string.Create(CultureInfo.InvariantCulture, $"{_name} aged {dt}"));
    }

    public void Free() => _log.Add($"{_name} freed");
}
