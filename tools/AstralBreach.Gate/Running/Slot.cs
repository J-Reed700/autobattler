namespace AstralBreach.Gate.Running;

/// <summary>A held slot: the open, exclusively locked slot file. Disposing it frees the slot.</summary>
internal sealed class Slot(FileStream file) : IDisposable
{
    public void Dispose() => file.Dispose();
}
