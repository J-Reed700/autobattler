using System.Collections.Frozen;
using System.Reflection;
using System.Text.Json;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence;

public sealed class StronglyTypedIdSerializationTests
{
    private const int SampleIntValue = 42;
    private const string SampleStringValue = "sample_id";

    private static readonly JsonSerializerOptions Options = SaveJsonOptions.Create();

    private static readonly StronglyTypedIdConverterFactory Factory = new();

    /// <summary>Primitives value types that are deliberately not IDs and serialize as JSON objects.</summary>
    private static readonly FrozenSet<Type> NotIds = new[] { typeof(HexCoord), typeof(HexColor) }.ToFrozenSet();

    public static TheoryData<Type> IdTypes() => new(DiscoverIdTypes());

    [Fact]
    public void DiscoveryFindsBothIntAndStringIds()
    {
        // Guards the theory below against silently running on an empty set.
        List<Type> discovered = DiscoverIdTypes();
        Assert.Contains(typeof(MapNodeId), discovered);
        Assert.Contains(typeof(CosmeticDefId), discovered);
    }

    [Fact]
    public void EveryPrimitiveValueTypeIsAnIdOrAllowlisted()
    {
        string[] unclassified =
        [
            .. DiscoverPrimitiveValueTypes()
                .Where(static t => !Factory.CanConvert(t) && !NotIds.Contains(t))
                .Select(static t => t.Name),
        ];
        Assert.True(
            unclassified.Length == 0,
            $"Primitives value types that {nameof(StronglyTypedIdConverterFactory)} does not treat as IDs: {string.Join(", ", unclassified)}. " +
            $"Give each an ID's shape (a struct named *Id with a public int or string Value) or add it to {nameof(NotIds)}.");
    }

    [Fact]
    public void NotIdsAllowlistHasNoStaleEntries()
    {
        List<Type> primitives = DiscoverPrimitiveValueTypes();
        Assert.All(NotIds, t =>
        {
            Assert.True(primitives.Contains(t), $"{t.Name} is not a Primitives value type; remove it from {nameof(NotIds)}.");
            Assert.False(Factory.CanConvert(t), $"{t.Name} is an ID; remove it from {nameof(NotIds)}.");
        });
    }

    [Theory]
    [MemberData(nameof(IdTypes))]
    public void IdRoundTripsAsPlainJsonValue(Type idType)
    {
        ConstructorInfo constructor = Assert.Single(idType.GetConstructors(), static c => c.GetParameters().Length == 1);
        Type valueType = constructor.GetParameters()[0].ParameterType;
        object sample = valueType == typeof(int) ? SampleIntValue : SampleStringValue;
        object id = constructor.Invoke([sample]);

        string json = JsonSerializer.Serialize(id, idType, Options);

        using JsonDocument document = JsonDocument.Parse(json);
        JsonValueKind expectedKind = valueType == typeof(int) ? JsonValueKind.Number : JsonValueKind.String;
        Assert.Equal(expectedKind, document.RootElement.ValueKind);
        Assert.Equal(sample.ToString(), document.RootElement.ToString());
        Assert.Equal(id, JsonSerializer.Deserialize(json, idType, Options));
    }

    [Fact]
    public void RejectsWrongTokenTypeForId()
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<MapNodeId>("\"node\"", Options));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<CardDefId>("7", Options));
    }

    /// <summary>
    /// Every public non-enum value type in the Primitives namespace. Each must either be an ID, as
    /// <see cref="StronglyTypedIdConverterFactory"/> itself decides, and round-trip as a plain JSON value, or be
    /// listed in <see cref="NotIds"/>. So a new ID can't ship without save support, even if it is misnamed.
    /// </summary>
    private static List<Type> DiscoverPrimitiveValueTypes() =>
        typeof(UnitId).Assembly.GetTypes()
            .Where(static t => t.IsPublic && t.IsValueType && !t.IsEnum)
            .Where(static t => t.Namespace == typeof(UnitId).Namespace)
            .OrderBy(static t => t.Name, StringComparer.Ordinal)
            .ToList();

    /// <summary>The Primitives value types the save converter accepts as IDs.</summary>
    private static List<Type> DiscoverIdTypes() => [.. DiscoverPrimitiveValueTypes().Where(Factory.CanConvert)];
}
