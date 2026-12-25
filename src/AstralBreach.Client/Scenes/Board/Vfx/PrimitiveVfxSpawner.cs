using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Client.Scenes.Board.Geometry;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>Spawns the effects built from plain meshes, lights and overlay text: rings, sparks, flashes and callouts.</summary>
internal sealed class PrimitiveVfxSpawner : IPrimitiveVfxStage
{
    // Past this many live sparks, a burst throws no more.
    private const int MaxActiveSparks = 48;

    // How far a spark's diamond reaches along its length and out to the side, from its middle.
    private const float SparkHalfLength = 0.11f;
    private const float SparkHalfWidth = 0.032f;

    private readonly Node3D _layer;
    private readonly LiveVfx _live;

    // Seeded, so the same battle throws the same sparks.
    private const int SparkSeed = 0xA574A1;

    private Random _rng = new(SparkSeed);
    private ArrayMesh? _sparkMesh;
    private TorusMesh? _ringMesh;

    public PrimitiveVfxSpawner(Node3D layer, LiveVfx live)
    {
        _layer = layer;
        _live = live;
    }

    /// <summary>Resets the spark RNG so a new battle starts from the same deterministic sequence.</summary>
    public void ResetRng() => _rng = new Random(SparkSeed);

    public void Ring(RingCue cue)
    {
        _ringMesh ??= RingVfx.CreateMesh();
        _live.Rings.Add(RingVfx.Spawn(_layer, _ringMesh, cue));
    }

    public void Sparks(SparkBurstCue cue)
    {
        _sparkMesh ??= FaceMesh.Create(Bipyramid.Diamond(SparkHalfLength, SparkHalfWidth));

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
