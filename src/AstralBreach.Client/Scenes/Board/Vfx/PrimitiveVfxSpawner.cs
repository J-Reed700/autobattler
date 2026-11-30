using AstralBreach.Client.Scenes.Board.Effects.Cues;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>Spawns the effects built from plain meshes, lights and overlay text: rings, sparks, flashes and callouts.</summary>
internal sealed class PrimitiveVfxSpawner : IPrimitiveVfxStage
{
    // Past this many live sparks, a burst throws no more.
    private const int MaxActiveSparks = 48;

    private readonly Node3D _layer;
    private readonly LiveVfx _live;

    // Seeded, so the same battle throws the same sparks.
    private readonly Random _rng = new(0xA574A1);
    private BoxMesh? _sparkMesh;

    public PrimitiveVfxSpawner(Node3D layer, LiveVfx live)
    {
        _layer = layer;
        _live = live;
    }

    public void Ring(RingCue cue) => _live.Rings.Add(RingVfx.Spawn(_layer, cue));

    public void Sparks(SparkBurstCue cue)
    {
        _sparkMesh ??= new BoxMesh { Size = new Vector3(0.085f, 0.085f, 0.085f) };

        for (int i = 0; i < cue.Count; i++)
        {
            if (_live.Sparks.Count >= MaxActiveSparks)
            {
                break;
            }

            _live.Sparks.Add(SparkVfx.Throw(_layer, _sparkMesh, _rng, cue));
        }
    }

    public void Flash(FlashCue cue) => _live.Flashes.Add(FlashVfx.Spawn(_layer, cue));

    public void FloatingText(FloatingTextCue cue) => _live.Texts.Add(new FloatingTextVfx(cue));
}
