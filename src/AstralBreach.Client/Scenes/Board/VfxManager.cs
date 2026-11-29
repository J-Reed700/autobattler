using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// Lightweight procedural VFX & floating combat text renderer driven purely by Domain Events.
/// </summary>
public sealed partial class VfxManager : Node2D
{
    private sealed class BeamEffect
    {
        public Vector2 From;
        public Vector2 To;
        public Color Color;
        public float Width;
        public float Lifetime;
        public float MaxLifetime;
    }

    private sealed class RingEffect
    {
        public Vector2 Center;
        public Color Color;
        public float StartRadius;
        public float EndRadius;
        public float Lifetime;
        public float MaxLifetime;
    }

    private sealed class FloatingText
    {
        public Vector2 Position;
        public string Text = string.Empty;
        public Color Color;
        public int FontSize;
        public float Lifetime;
        public float MaxLifetime;
    }

    private readonly List<BeamEffect> _beams = [];
    private readonly List<RingEffect> _rings = [];
    private readonly List<FloatingText> _texts = [];

    public void SpawnBeam(Vector2 from, Vector2 to, Color color, float width = 4.0f, float duration = 0.28f)
    {
        _beams.Add(new BeamEffect
        {
            From = from,
            To = to,
            Color = color,
            Width = width,
            Lifetime = duration,
            MaxLifetime = duration
        });
        QueueRedraw();
    }

    public void SpawnRing(Vector2 center, Color color, float startRadius = 10.0f, float endRadius = 56.0f, float duration = 0.35f)
    {
        _rings.Add(new RingEffect
        {
            Center = center,
            Color = color,
            StartRadius = startRadius,
            EndRadius = endRadius,
            Lifetime = duration,
            MaxLifetime = duration
        });
        QueueRedraw();
    }

    public void SpawnFloatingText(Vector2 pos, string text, Color color, int fontSize = 15, float duration = 0.85f)
    {
        _texts.Add(new FloatingText
        {
            Position = pos + new Vector2(0, -18),
            Text = text,
            Color = color,
            FontSize = fontSize,
            Lifetime = duration,
            MaxLifetime = duration
        });
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        if (_beams.Count == 0 && _rings.Count == 0 && _texts.Count == 0)
        {
            return;
        }

        float dt = (float)delta;
        for (int i = _beams.Count - 1; i >= 0; i--)
        {
            _beams[i].Lifetime -= dt;
            if (_beams[i].Lifetime <= 0.0f)
            {
                _beams.RemoveAt(i);
            }
        }

        for (int i = _rings.Count - 1; i >= 0; i--)
        {
            _rings[i].Lifetime -= dt;
            if (_rings[i].Lifetime <= 0.0f)
            {
                _rings.RemoveAt(i);
            }
        }

        for (int i = _texts.Count - 1; i >= 0; i--)
        {
            _texts[i].Lifetime -= dt;
            _texts[i].Position += new Vector2(0, -34.0f * dt);
            if (_texts[i].Lifetime <= 0.0f)
            {
                _texts.RemoveAt(i);
            }
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        foreach (BeamEffect beam in _beams)
        {
            float alpha = Mathf.Clamp(beam.Lifetime / beam.MaxLifetime, 0.0f, 1.0f);
            Color glow = new(beam.Color.R, beam.Color.G, beam.Color.B, alpha * 0.35f);
            Color core = new(beam.Color.R, beam.Color.G, beam.Color.B, alpha);
            DrawLine(beam.From, beam.To, glow, beam.Width * 2.6f, true);
            DrawLine(beam.From, beam.To, core, beam.Width, true);
        }

        foreach (RingEffect ring in _rings)
        {
            float t = 1.0f - Mathf.Clamp(ring.Lifetime / ring.MaxLifetime, 0.0f, 1.0f);
            float r = Mathf.Lerp(ring.StartRadius, ring.EndRadius, t);
            Color col = new(ring.Color.R, ring.Color.G, ring.Color.B, (1.0f - t) * 0.9f);
            DrawArc(ring.Center, r, 0, Mathf.Tau, 32, col, 3.0f * (1.0f - t * 0.5f), true);
        }

        Font font = ThemeDB.FallbackFont;
        foreach (FloatingText ft in _texts)
        {
            float alpha = Mathf.Clamp(ft.Lifetime / ft.MaxLifetime, 0.0f, 1.0f);
            Color shadow = new(0, 0, 0, alpha * 0.85f);
            Color col = new(ft.Color.R, ft.Color.G, ft.Color.B, alpha);
            DrawString(font, ft.Position + new Vector2(1, 1), ft.Text, HorizontalAlignment.Center, -1, ft.FontSize, shadow);
            DrawString(font, ft.Position, ft.Text, HorizontalAlignment.Center, -1, ft.FontSize, col);
        }
    }
}
