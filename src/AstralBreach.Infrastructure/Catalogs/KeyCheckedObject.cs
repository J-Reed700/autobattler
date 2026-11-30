using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>
/// An object in a content file, an entry or one an entry holds, as the serializer reads it. The keys it does not
/// have are collected rather than stopping the read, so <see cref="EntryFields"/> reports each as a problem beside
/// the rest of the content's. A misspelled key would otherwise load as if left out; as it is, the key it was meant
/// to be is reported missing beside it, and a missing effect list stays an undefined JsonElement for that reason.
/// </summary>
internal abstract class KeyCheckedObject
{
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? UnknownKeys { get; init; }
}
