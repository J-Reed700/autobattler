namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>The live effects of one kind, oldest first.</summary>
internal sealed class ActiveVfx<T>
    where T : IBoardVfx
{
    private readonly List<T> _items = [];

    public int Count => _items.Count;

    public IReadOnlyList<T> Items => _items;

    public void Add(T vfx) => _items.Add(vfx);

    /// <summary>Frees the oldest effect to make room for a new one.</summary>
    public void EvictOldest()
    {
        _items[0].Free();
        _items.RemoveAt(0);
    }

    /// <summary>Ages every effect by <paramref name="dt"/> seconds, freeing those it ends, newest first.</summary>
    public void Advance(float dt)
    {
        for (int i = _items.Count - 1; i >= 0; i--)
        {
            T vfx = _items[i];
            vfx.Advance(dt);
            if (vfx.IsFinished)
            {
                vfx.Free();
                _items.RemoveAt(i);
            }
        }
    }

    public void Clear()
    {
        foreach (T vfx in _items)
        {
            vfx.Free();
        }

        _items.Clear();
    }
}
