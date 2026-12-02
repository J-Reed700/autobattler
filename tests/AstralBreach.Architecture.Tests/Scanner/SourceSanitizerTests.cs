using AstralBreach.Architecture.Tests.Scanning;

namespace AstralBreach.Architecture.Tests.Scanner;

public sealed class SourceSanitizerTests
{
    [Fact]
    public void PreservesLengthAndLineBreaks()
    {
        const string source = "int a = 1; // { if\n/* } \n while */ string s = \"{ if }\";\n";
        string sanitized = SourceSanitizer.Sanitize(source);
        Assert.Equal(source.Length, sanitized.Length);
        Assert.Equal(source.Count(c => c == '\n'), sanitized.Count(c => c == '\n'));
    }

    [Fact]
    public void RemovesCommentsIncludingBracesAndKeywords()
    {
        string sanitized = SourceSanitizer.Sanitize("a // { if (x) }\nb /* } while { */ c /// <summary>{</summary>\n");
        Assert.DoesNotContain("{", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("}", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("if", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("while", sanitized, StringComparison.Ordinal);
        Assert.Contains("c", sanitized, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("var s = \"{ if (a && b) } \\\" }\";")]
    [InlineData("var s = @\"{ \"\" if } \"\" \";")]
    [InlineData("var s = \"\"\"\n  { \"quoted\" if } \"\"\n  \"\"\";")]
    [InlineData("var s = \"\"\"\"{ \"\"\" if }\"\"\"\";")]
    [InlineData("var c = '{'; var d = '\\''; var e = '\"'; var f = '}';")]
    [InlineData("var s = \"a\"u8;")]
    public void LiteralsLoseBracesKeywordsAndOperators(string source)
    {
        string sanitized = SourceSanitizer.Sanitize(source);
        Assert.DoesNotContain("{", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("}", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("if", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("&&", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("\"", sanitized, StringComparison.Ordinal);
        Assert.Equal(source.Length, sanitized.Length);
    }

    [Fact]
    public void InterpolationHolesKeepCodeAsParenthesesAndDropFormatSpecifiers()
    {
        string sanitized = SourceSanitizer.Sanitize("var s = $\"{{lit}} {(a ? b : c)} {d:N2} {e,5} {f(\"}\")}\";");
        Assert.Contains("((a ? b : c))", sanitized, StringComparison.Ordinal);
        Assert.Contains("(d   )", sanitized, StringComparison.Ordinal);
        Assert.Contains("(e,5)", sanitized, StringComparison.Ordinal);
        Assert.Contains("(f(000))", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("lit", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("{", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("N2", sanitized, StringComparison.Ordinal);
    }

    [Fact]
    public void VerbatimInterpolatedAndRawInterpolatedHolesKeepCode()
    {
        string verbatim = SourceSanitizer.Sanitize("var s = $@\"{x ?? y} \"\"{{\";");
        Assert.Contains("(x ?? y)", verbatim, StringComparison.Ordinal);

        string raw = SourceSanitizer.Sanitize("var s = $$\"\"\"\n { literal } {{a && b}}\n \"\"\";");
        Assert.Contains("a && b", raw, StringComparison.Ordinal);
        Assert.DoesNotContain("literal", raw, StringComparison.Ordinal);
        Assert.DoesNotContain("{", raw, StringComparison.Ordinal);
    }

    [Fact]
    public void BlanksPreprocessorLinesButNotCodeAroundThem()
    {
        string sanitized = SourceSanitizer.Sanitize("#region Things {\nint a;\n  #if DEBUG\nint b;\n#endif\n");
        Assert.DoesNotContain("region", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("DEBUG", sanitized, StringComparison.Ordinal);
        Assert.DoesNotContain("{", sanitized, StringComparison.Ordinal);
        Assert.Contains("int a;", sanitized, StringComparison.Ordinal);
        Assert.Contains("int b;", sanitized, StringComparison.Ordinal);
    }

    [Fact]
    public void MultiLineLiteralsStillOccupyTheirLines()
    {
        string sanitized = SourceSanitizer.Sanitize("var s = @\"line1\nline2\nline3\";");
        string[] lines = sanitized.Split('\n');
        Assert.All(lines, l => Assert.False(string.IsNullOrWhiteSpace(l)));
    }

    [Fact]
    public void VerbatimIdentifiersAreNotStrings()
    {
        string sanitized = SourceSanitizer.Sanitize("var @class = @if + 1; var s = \"x\";");
        Assert.Contains("@class = @if + 1;", sanitized, StringComparison.Ordinal);
    }
}
