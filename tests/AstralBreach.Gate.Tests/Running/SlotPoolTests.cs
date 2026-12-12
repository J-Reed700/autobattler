using AstralBreach.Gate.Running;

namespace AstralBreach.Gate.Tests.Running;

public sealed class SlotPoolTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("astral-gate-slots.");

    public void Dispose() => _directory.Delete(recursive: true);

    [Fact]
    public async Task AFullPoolWaitsUntilASlotIsFreed()
    {
        var pool = new SlotPool(_directory.FullName, "job", 2);
        Slot first = await pool.AcquireAsync(CancellationToken.None);
        using Slot second = await pool.AcquireAsync(CancellationToken.None);

        Task<Slot> third = pool.AcquireAsync(CancellationToken.None);
        await Task.Delay(TimeSpan.FromMilliseconds(500));
        Assert.False(third.IsCompleted);

        first.Dispose();
        using Slot freed = await third.WaitAsync(TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task PoolsOverTheSameFolderShareTheirSlots()
    {
        using Slot held = await new SlotPool(_directory.FullName, "godot", 1).AcquireAsync(CancellationToken.None);
        using var waiting = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new SlotPool(_directory.FullName, "godot", 1).AcquireAsync(waiting.Token));
    }

    [Fact]
    public async Task ASlotFileNamesItsLastHolder()
    {
        (await new SlotPool(_directory.FullName, "job", 1).AcquireAsync(CancellationToken.None)).Dispose();

        Assert.Equal(
            Environment.ProcessId.ToString(System.Globalization.CultureInfo.InvariantCulture),
            (await File.ReadAllTextAsync(Path.Combine(_directory.FullName, "job-0.lock"))).Trim());
    }
}
