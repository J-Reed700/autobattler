using System.Text.Json.Nodes;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>A variant that addresses nothing would pass its test row for the wrong reason, so it must throw.</summary>
public sealed class JsonTreeVariantsTests
{
    private static readonly JsonObject Sample = JsonNode.Parse("""{ "a/b~c": { "list": [1] } }""")!.AsObject();

    [Fact]
    public void EveryVariantOfAFileAppliesToIt()
    {
        IReadOnlyList<JsonTreeVariant> variants = JsonTreeVariants.All(Sample);

        Assert.Contains(variants, static v => v.Name == "missing:/a~1b~0c");
        Assert.Contains(variants, static v => v.Shape == "negative:/a~1b~0c/list/[]");
        Assert.All(variants, static v => Assert.NotEqual(Sample.ToJsonString(), JsonTreeVariants.Apply(Sample, v.Name).ToJsonString()));
    }

    [Theory]
    [InlineData("missing:/absent")]
    [InlineData("null:/absent")]
    [InlineData("nullElement:/absent")]
    [InlineData("negative:/a~1b~0c/list/1")]
    [InlineData("missing:/absent/list")]
    public void VariantAddressingNoNodeThrows(string variant) =>
        Assert.Throws<InvalidOperationException>(() => JsonTreeVariants.Apply(Sample, variant));
}
