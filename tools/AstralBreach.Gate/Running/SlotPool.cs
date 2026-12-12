using System.Globalization;
using System.Text;

namespace AstralBreach.Gate.Running;

/// <summary>
/// A limit on how many holders run at once, shared by every process that opens the same folder. A slot is a file
/// held open with <see cref="FileShare.None"/>, which .NET takes as an exclusive lock on the file; the kernel drops
/// the lock when its process dies, so a crashed or killed gate never strands a slot. The file holds the holder's
/// process id for whoever looks at a full pool.
/// </summary>
internal sealed class SlotPool(string directory, string name, int capacity)
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(200);

    public async Task<Slot> AcquireAsync(CancellationToken cancellation)
    {
        Directory.CreateDirectory(directory);
        while (true)
        {
            for (int index = 0; index < capacity; index++)
            {
                if (TryOpen(Path.Combine(directory, $"{name}-{index}.lock"), out FileStream? file))
                {
                    return new Slot(file);
                }
            }

            await Task.Delay(RetryDelay, cancellation).ConfigureAwait(false);
        }
    }

    private static bool TryOpen(string path, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out FileStream? file)
    {
        try
        {
            file = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        }
        catch (IOException)
        {
            // Another holder has it.
            file = null;
            return false;
        }

        file.SetLength(0);
        file.Write(Encoding.ASCII.GetBytes(Environment.ProcessId.ToString(CultureInfo.InvariantCulture) + "\n"));
        file.Flush();
        return true;
    }
}
