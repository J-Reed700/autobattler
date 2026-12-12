namespace AstralBreach.Gate.Running;

/// <summary>Slots taken one after another, always in the order given, and freed together.</summary>
internal sealed class HeldSlots : IDisposable
{
    private readonly List<Slot> _held = [];

    private HeldSlots()
    {
    }

    public static async Task<HeldSlots> AcquireAsync(IEnumerable<SlotPool> pools, CancellationToken cancellation)
    {
        var slots = new HeldSlots();
        try
        {
            foreach (SlotPool pool in pools)
            {
                slots._held.Add(await pool.AcquireAsync(cancellation).ConfigureAwait(false));
            }
        }
        catch
        {
            slots.Dispose();
            throw;
        }

        return slots;
    }

    public void Dispose()
    {
        for (int index = _held.Count - 1; index >= 0; index--)
        {
            _held[index].Dispose();
        }

        _held.Clear();
    }
}
