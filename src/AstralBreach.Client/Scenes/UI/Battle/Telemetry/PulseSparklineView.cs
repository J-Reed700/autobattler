using System.Collections.Immutable;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Telemetry;

/// <summary>
/// Compact pulse-by-pulse bar chart plotting Player Effective Damage, Causal Enabled Impact, and Enemy Damage per
/// clash pulse.
/// </summary>
internal sealed partial class PulseSparklineView : Control
{
    private const float ChartHeight = 46.0f;
    private const float LabelBand = 14.0f;
    private const float TopPad = 4.0f;

    private ImmutableArray<PulseSparklinePoint> _points = [];

    public PulseSparklineView()
    {
        CustomMinimumSize = new Vector2(0.0f, ChartHeight);
        MouseFilter = MouseFilterEnum.Ignore;
    }

    public void ShowPoints(ImmutableArray<PulseSparklinePoint> points)
    {
        _points = points;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_points.IsEmpty || Size.X <= 0.0f)
        {
            return;
        }

        float plotH = MathF.Max(4.0f, Size.Y - LabelBand - TopPad);
        float baseY = TopPad + plotH;
        float slotW = Size.X / _points.Length;
        float barW = MathF.Min(18.0f, MathF.Max(4.0f, (slotW - 8.0f) * 0.45f));

        DrawLine(new Vector2(0.0f, baseY), new Vector2(Size.X, baseY), AstralPalette.Hairline, 1.0f);
        for (int i = 0; i < _points.Length; i++)
        {
            DrawPulseSlot(_points[i], i, slotW, barW, plotH, baseY);
        }
    }

    private void DrawPulseSlot(PulseSparklinePoint point, int index, float slotW, float barW, float plotH, float baseY)
    {
        float cx = (index + 0.5f) * slotW;
        float dmgH = point.PlayerDamageShare * plotH;
        float causalH = point.CausalShare * plotH;
        float enemyH = point.EnemyDamageShare * plotH;

        float playerX = cx - barW - 1.0f;
        if (dmgH > 0.5f)
        {
            DrawRect(new Rect2(playerX, baseY - dmgH, barW, dmgH), AstralPalette.PlayerAccent);
        }

        if (causalH > 0.5f)
        {
            DrawRect(new Rect2(playerX, baseY - dmgH - causalH, barW, causalH), AstralPalette.ShieldCyan);
        }

        if (enemyH > 0.5f)
        {
            DrawRect(new Rect2(cx + 1.0f, baseY - enemyH, barW, enemyH), new Color(AstralPalette.EnemyAccent.R, AstralPalette.EnemyAccent.G, AstralPalette.EnemyAccent.B, 0.72f));
        }

        DrawString(ClientFonts.MonoBoldFont, new Vector2(cx - (slotW * 0.5f), Size.Y - 2.0f), RecountText.PulseAxisLabel(point.PulseNumber), HorizontalAlignment.Center, slotW, 9, AstralPalette.TextDim);
    }
}
