using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Serialization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>
/// The content files: which file each catalog section is read from, so a problem can name the file to fix, and how
/// a file's entries are read.
/// </summary>
internal static class ContentFiles
{
    public const string Augments = "augments.json";
    public const string Units = "units.json";
    public const string Cards = "cards.json";
    public const string Relics = "relics.json";
    public const string Encounters = "encounters.json";
    public const string Commanders = "commanders.json";
    public const string Enchantments = "enchantments.json";
    public const string Events = "events.json";
    public const string Items = "items.json";
    public const string Cosmetics = "cosmetics.json";
    public const string Doctrines = "doctrines.json";

    /// <summary>Each file by the <see cref="IContentDefinitions"/> section it fills.</summary>
    public static readonly FrozenDictionary<string, string> BySection = new Dictionary<string, string>
    {
        [nameof(IContentDefinitions.Augments)] = Augments,
        [nameof(IContentDefinitions.Units)] = Units,
        [nameof(IContentDefinitions.Cards)] = Cards,
        [nameof(IContentDefinitions.Relics)] = Relics,
        [nameof(IContentDefinitions.Encounters)] = Encounters,
        [nameof(IContentDefinitions.Commanders)] = Commanders,
        [nameof(IContentDefinitions.Enchantments)] = Enchantments,
        [nameof(IContentDefinitions.AnomalyEvents)] = Events,
        [nameof(IContentDefinitions.Items)] = Items,
        [nameof(IContentDefinitions.Cosmetics)] = Cosmetics,
        [nameof(IContentDefinitions.Doctrines)] = Doctrines
    }.ToFrozenDictionary(StringComparer.Ordinal);

    // Keys match only as the files spell them, in camelCase, so a key in another case is unknown rather than read as
    // if spelled right. Every content object collects its unknown keys as extension data (KeyCheckedObject), for its
    // mapper to report; Disallow is the guard for an object that forgets to, whose unknown key then stops the read
    // rather than loading as the default of the key it was meant to be. A repeated key would otherwise load as its
    // last value, silently dropping the first, so it stops the read; the effect lists keep their repeats, through
    // EffectJsonConverter, so their reader can report each at its field.
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        RespectNullableAnnotations = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        AllowDuplicateProperties = false,
        Converters = { new StrictEnumConverterFactory(namingPolicy: null) }
    };

    /// <summary>The location of the definition <paramref name="id"/> in <paramref name="section"/>, naming its file.</summary>
    public static string Owner(string section, string id) => ContentLocation.Of(BySection[section], section, id);

    /// <summary>The entries of the JSON array in <paramref name="path"/>, after checking their IDs.</summary>
    /// <exception cref="FileNotFoundException">The file is missing.</exception>
    /// <exception cref="InvalidDataException">
    /// The file is not a JSON array of entries; an entry repeats a key outside its effect lists; a value is of a type
    /// its key does not take, or names a value its enum does not have; or an entry's ID is left out, blank or
    /// repeated. The message names the file and the JSON path.
    /// </exception>
    public static List<T> ReadList<T>(string path)
        where T : ContentEntry
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Missing content file: {path}", path);
        }

        List<T?> dtos = Deserialize<T>(path, File.ReadAllText(path))
            ?? throw new InvalidDataException($"Failed to deserialize JSON array in {path}.");

        var entries = new List<T>(dtos.Count);
        for (int i = 0; i < dtos.Count; i++)
        {
            entries.Add(dtos[i] ?? throw new InvalidDataException($"Null entry in content file {path} at $[{i}]."));
        }

        ContentFileIds.Check(path, entries.ConvertAll(dto => dto.Id));
        return entries;
    }

    // The serializer's exception carries the JSON path and the line, counted from 0, as properties. Only some of its
    // messages repeat them (a repeated or a left-out ID's do not), and none names the file, which the author needs
    // first.
    private static List<T?>? Deserialize<T>(string path, string json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<T?>>(json, JsonOptions);
        }
        catch (JsonException error)
        {
            throw new InvalidDataException($"Cannot read content file {path}{Where(error)}: {error.Message}", error);
        }
    }

    // The path, and the line counted from 1 as editors count it; each is left out when the serializer does not know it.
    private static string Where(JsonException error) =>
        (error.Path is null ? string.Empty : $" at {error.Path}") +
        (error.LineNumber is long line ? $", line {line + 1}" : string.Empty);
}
