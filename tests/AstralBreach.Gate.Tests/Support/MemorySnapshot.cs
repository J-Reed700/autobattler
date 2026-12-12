using System.Collections.Frozen;
using System.Security.Cryptography;
using System.Text;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Tests.Support;

/// <summary>A repository state held in memory, its blob ids hashed from the text, for tests that need no git.</summary>
internal sealed class MemorySnapshot : RepositorySnapshot
{
    private readonly FrozenDictionary<string, string> _texts;

    private MemorySnapshot(FrozenDictionary<string, string> texts)
        : base(new SnapshotIndex(texts.Select(file => KeyValuePair.Create(file.Key, ContentId(file.Value)))))
    {
        _texts = texts;
    }

    public static MemorySnapshot Of(params (string Path, string Text)[] files) =>
        new(files.ToFrozenDictionary(file => file.Path, file => file.Text, StringComparer.Ordinal));

    public override string ReadText(string path) => _texts[path];

    /// <summary>Stands in for git's blob id: any hash that differs when the text does will do.</summary>
    private static string ContentId(string text) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
}
