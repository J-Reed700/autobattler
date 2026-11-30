using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>
/// The members of a save format that may be null, read from the envelope's DTO types and named the way
/// <see cref="SaveCoverage"/> names JSON paths (<c>run.pendingReward.relicReward</c>, <c>run.deck[].enchantmentId</c>).
/// A nullable member is where a mapper can drop a value and still round-trip every save that leaves it null.
/// </summary>
internal static class NullableSaveMembers
{
    private const string PersistenceNamespace = "AstralBreach.Infrastructure.Persistence";

    private static readonly NullabilityInfoContext Nullability = new();

    /// <summary>The paths for the envelope of <paramref name="kind"/>.</summary>
    public static IReadOnlyList<string> Of(SaveFileKind kind)
    {
        string envelopeName = kind switch
        {
            SaveFileKind.Run => "RunSaveEnvelope",
            SaveFileKind.Meta => "MetaSaveEnvelope",
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown save file kind.")
        };
        // The envelopes are internal to Infrastructure, so they are found by name; a rename fails here loudly.
        Type envelope = typeof(JsonRunRepository).Assembly.GetType($"{PersistenceNamespace}.{envelopeName}", throwOnError: true)!;
        var paths = new List<string>();
        Walk(envelope, prefix: string.Empty, paths);
        return paths;
    }

    private static void Walk(Type owner, string prefix, List<string> paths)
    {
        foreach (PropertyInfo property in owner.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            string path = prefix + JsonName(property);
            if (Nullable.GetUnderlyingType(property.PropertyType) is not null
                || Nullability.Create(property).ReadState == NullabilityState.Nullable)
            {
                paths.Add(path);
            }

            Type? element = ElementType(property.PropertyType);
            if (element is not null && IsDto(element))
            {
                Walk(element, path + "[].", paths);
            }
            else if (IsDto(property.PropertyType))
            {
                Walk(property.PropertyType, path + ".", paths);
            }
        }
    }

    private static string JsonName(PropertyInfo property) =>
        property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? JsonNamingPolicy.CamelCase.ConvertName(property.Name);

    private static Type? ElementType(Type type) =>
        type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IReadOnlyList<>) ? type.GetGenericArguments()[0] : null;

    private static bool IsDto(Type type) =>
        type.IsClass && type.Namespace is { } ns && ns.StartsWith(PersistenceNamespace, StringComparison.Ordinal);
}
