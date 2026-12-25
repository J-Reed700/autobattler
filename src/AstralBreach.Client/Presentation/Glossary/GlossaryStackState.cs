namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>
/// Pure C# stack state manager for multi-depth clickable keyword tooltips
/// with cycle guard and depth cap.
/// </summary>
public sealed class GlossaryStackState
{
    public const int MaxDepth = 6;

    public sealed record GlossaryFrame(string KeywordId, long OpenedAtMs);

    private readonly List<GlossaryFrame> _frames = [];

    public IReadOnlyList<GlossaryFrame> Frames => _frames;

    public GlossaryFrame? Top => _frames.Count > 0 ? _frames[^1] : null;

    public bool IsEmpty => _frames.Count == 0;

    /// <summary>
    /// Pushes a keyword frame onto the stack.
    /// If already present, pops down to that frame (cycle guard).
    /// If already at <see cref="MaxDepth"/>, replaces the top frame.
    /// </summary>
    /// <exception cref="ArgumentException">The id is blank.</exception>
    public void Push(string keywordId, long nowMs)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(keywordId);

        string normalized = keywordId.Trim().ToLowerInvariant();

        // Cycle guard: unwind back to existing occurrence instead of duplicating.
        for (int i = 0; i < _frames.Count; i++)
        {
            if (string.Equals(_frames[i].KeywordId, normalized, StringComparison.OrdinalIgnoreCase))
            {
                PopTo(i);
                return;
            }
        }

        var frame = new GlossaryFrame(normalized, nowMs);

        if (_frames.Count >= MaxDepth)
        {
            _frames[^1] = frame;
            return;
        }

        _frames.Add(frame);
    }

    /// <summary>
    /// Removes the top frame from the stack (no-op if empty).
    /// </summary>
    public void Pop()
    {
        if (_frames.Count > 0)
        {
            _frames.RemoveAt(_frames.Count - 1);
        }
    }

    /// <summary>
    /// Truncates the stack to indices <c>0..index</c> inclusive.
    /// </summary>
    public void PopTo(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _frames.Count);
        if (index == _frames.Count - 1)
        {
            return;
        }

        int removeStart = index + 1;
        _frames.RemoveRange(removeStart, _frames.Count - removeStart);
    }

    /// <summary>
    /// Clears all frames from the stack.
    /// </summary>
    public void Reset()
    {
        _frames.Clear();
    }
}
