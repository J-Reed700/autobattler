using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Deals its items in a shuffled order, each once, and shuffles them all again when they are spent, so repeats stay
/// rare. It shuffles once when made.
/// </summary>
internal sealed class ShuffledBag<T>
{
    private readonly List<T> _source;
    private readonly DeterministicRng _rng;
    private readonly List<T> _bag = [];
    private int _cursor;

    public ShuffledBag(IEnumerable<T> items, DeterministicRng rng)
    {
        _source = [.. items];
        _rng = rng;
        Refill();
    }

    public int Count => _source.Count;

    public T Next()
    {
        if (_source.Count == 0)
        {
            throw new InvalidOperationException("Cannot draw from an empty bag.");
        }

        if (_cursor >= _bag.Count)
        {
            Refill();
        }

        return _bag[_cursor++];
    }

    private void Refill()
    {
        _bag.Clear();
        _bag.AddRange(_source);
        _rng.Shuffle(_bag);
        _cursor = 0;
    }
}
