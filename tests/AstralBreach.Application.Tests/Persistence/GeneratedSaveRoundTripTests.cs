using System.Text;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// Every state this build saves must load and save back to the same bytes, so the DTO mapping loses and
/// invents nothing. <see cref="GeneratedSaveCoverageTests"/> checks the states cover the whole format.
/// </summary>
public sealed class GeneratedSaveRoundTripTests : IDisposable
{
    private const string SaveFileName = "save.json";
    private const string ResavedFileName = "resaved.json";

    private readonly TempSaveDirectory _directory = new();

    public void Dispose() => _directory.Dispose();

    public static TheoryData<string> Saves() => new(GeneratedSaveSet.All.Select(static save => save.Name));

    [Theory]
    [MemberData(nameof(Saves))]
    public void SaveLoadsAndResavesToTheSameBytes(string name)
    {
        GeneratedSave save = GeneratedSaveSet.Named(name);
        string path = _directory.PathFor(SaveFileName);
        string resaved = _directory.PathFor(ResavedFileName);
        File.WriteAllText(path, save.Json);

        Assert.Equal(SaveLoadStatus.Loaded, SaveRoundTrip.Resave(save.Kind, path, resaved, GeneratedSaveSet.Catalog));

        byte[] expected = File.ReadAllBytes(path);
        byte[] actual = File.ReadAllBytes(resaved);
        // Compare as text first for a readable diff, then as bytes because the contract is the exact file.
        Assert.Equal(Encoding.UTF8.GetString(expected), Encoding.UTF8.GetString(actual));
        Assert.Equal(expected, actual);
    }
}
