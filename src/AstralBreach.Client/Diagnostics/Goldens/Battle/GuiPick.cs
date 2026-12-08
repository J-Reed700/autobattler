using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// Finds where a press reaches a control, the way Godot's viewport finds the control under the pointer: through each
/// item's children from the last, z index aside, past hidden and top-level items, into a clipping control only where
/// it holds the point, down to the deepest control that does not ignore the mouse. The battle golden aims with it,
/// because the hand fans its cards over each other and a card can lie under one added after it.
/// </summary>
internal static class GuiPick
{
    /// <summary>A point in the window where a press under <paramref name="root"/> reaches <paramref name="target"/>.</summary>
    /// <exception cref="InvalidOperationException">Something covers every point tried, or it lies outside the window.</exception>
    public static Vector2 PointOn(CanvasItem root, Control target)
    {
        Transform2D toWindow = target.GetGlobalTransform();
        Rect2 window = root.GetViewportRect();
        foreach (Vector2 fraction in Tries())
        {
            Vector2 point = toWindow * (target.Size * fraction);
            if (window.HasPoint(point) && Reaches(At(root, point), target))
            {
                return point;
            }
        }

        Vector2 center = toWindow * (target.Size * 0.5f);
        Control? blocker = At(root, center);
        throw new InvalidOperationException(
            $"No point of {target.GetPath()} (rect {target.GetGlobalRect()}, window {window}) takes a press; center hits {blocker?.GetPath()}.");
    }

    /// <summary>
    /// A point in the window where a press under <paramref name="root"/> lands on <paramref name="target"/> itself, not
    /// on a child of it: over its own text, which ignores the pointer, or between its children.
    /// </summary>
    /// <exception cref="InvalidOperationException">No point tried lands on the target itself.</exception>
    public static Vector2 PointOnItself(CanvasItem root, Control target)
    {
        Transform2D toWindow = target.GetGlobalTransform();
        Rect2 window = root.GetViewportRect();
        foreach (Vector2 fraction in Tries())
        {
            Vector2 point = toWindow * (target.Size * fraction);
            if (window.HasPoint(point) && At(root, point) == target)
            {
                return point;
            }
        }

        throw new InvalidOperationException($"No point of {target.GetPath()} in the window lands on it rather than a child.");
    }

    /// <summary>Whether a press that lands on <paramref name="hit"/> lands on <paramref name="target"/> or inside it.</summary>
    public static bool Reaches(Control? hit, Control target) => hit is not null && (hit == target || target.IsAncestorOf(hit));

    /// <summary>The control under <paramref name="root"/> that a press at <paramref name="point"/> lands on, if any.</summary>
    public static Control? At(CanvasItem root, Vector2 point)
    {
        if (!root.Visible)
        {
            return null;
        }

        var control = root as Control;
        if (control is not { ClipContents: true } || Holds(control, point))
        {
            for (int i = root.GetChildCount() - 1; i >= 0; i--)
            {
                if (root.GetChild(i) is CanvasItem { TopLevel: false } child && At(child, point) is { } hit)
                {
                    return hit;
                }
            }
        }

        return control is not null && control.MouseFilter != Control.MouseFilterEnum.Ignore && Holds(control, point)
            ? control
            : null;
    }

    // Where on a control to try, as fractions of its size: the middle first, then out towards the edges.
    private static IEnumerable<Vector2> Tries()
    {
        yield return new Vector2(0.5f, 0.5f);
        foreach (float reach in (float[])[0.2f, 0.38f])
        {
            yield return new Vector2(0.5f, 0.5f - reach);
            yield return new Vector2(0.5f - reach, 0.5f);
            yield return new Vector2(0.5f + reach, 0.5f);
            yield return new Vector2(0.5f, 0.5f + reach);
        }
    }

    private static bool Holds(Control control, Vector2 point) =>
        new Rect2(Vector2.Zero, control.Size).HasPoint(control.GetGlobalTransform().AffineInverse() * point);
}
