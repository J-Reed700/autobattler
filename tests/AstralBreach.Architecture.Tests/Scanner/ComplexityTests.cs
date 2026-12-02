using static AstralBreach.Architecture.Tests.Scanner.ParserTestHelpers;

namespace AstralBreach.Architecture.Tests.Scanner;

public sealed class ComplexityTests
{
    [Theory]
    [InlineData("return;", 1)]
    [InlineData("if (a) { } else if (b) { } else { }", 3)]
    [InlineData("for (int i = 0; i < n; i++) { } foreach (var x in xs) { } while (a) { }", 4)]
    [InlineData("do { x++; } while (x < 3);", 2)]
    [InlineData("do x++; while (x < 3);", 2)]
    [InlineData("try { } catch (A) { } catch (B) when (f) { } finally { }", 4)]
    [InlineData("var r = a && b || c;", 3)]
    [InlineData("var r = a ?? b; c ??= d;", 3)]
    [InlineData("var r = a ? b : c;", 2)]
    [InlineData("var r = a ? b ? 1 : 2 : 3;", 3)]
    [InlineData("switch (x) { case 1: case 2: break; case int n when n > 3: break; default: break; }", 5)]
    [InlineData("if (@if) { }", 2)]
    public void CountsBranchPoints(string body, int expected) => Assert.Equal(expected, ComplexityOf(body));

    [Theory]
    [InlineData("int? a = null; string? s = t?.Name; var z = arr?[0];", 1)]
    [InlineData("int? a = c ? 1 : 2;", 2)]
    [InlineData("var x = (int?)y; var l = new List<int?>(); Foo(default(int?), b);", 1)]
    [InlineData("Func<int?, int> f = (int? v) => 1;", 1)]
    public void NullableAnnotationsAndNullConditionalsAreNotBranches(string body, int expected) =>
        Assert.Equal(expected, ComplexityOf(body));

    [Fact]
    public void SwitchExpressionCountsArmsExceptTheDiscard()
    {
        const string body = "var r = x switch { 1 => \"a\", 2 when y => \"b\", Dictionary<int, int> d => \"c\", _ => \"d\" };";
        // arms: 1, 2 (+ when), Dictionary<int, int> d -> 3 arms + 1 guard; the discard is not counted.
        Assert.Equal(1 + 3 + 1, ComplexityOf(body));
    }

    [Fact]
    public void LiteralsAndCommentsNeverCount()
    {
        const string body = "var s = \"if (a && b) { } ? : ??\"; // if while for\n var c = '?'; /* && || */ var r = $\"{(a ? 1 : 2)}\";";
        Assert.Equal(2, ComplexityOf(body));
    }

    [Fact]
    public void LambdasCountTowardTheEnclosingMethod()
    {
        Assert.Equal(3, ComplexityOf("list.Where(x => x > 0 && x < 5).Select(x => x ?? 0);"));
    }

    [Fact]
    public void LocalFunctionBranchesAreMeasuredSeparately()
    {
        var file = Parse("""
            class C
            {
                void M(int a)
                {
                    if (a > 0) { }
                    int Local(int b) { if (b > 0) { return b; } return b > 1 ? 1 : 2; }
                    static bool Pred(int c) => c > 0 && c < 9;
                }
            }
            """);
        Assert.Equal(2, file.Body("C.M(1)").Complexity);
        Assert.Equal(3, file.Body("C.M(1)/Local(1)").Complexity);
        Assert.Equal(2, file.Body("C.M(1)/Pred(1)").Complexity);
    }
}
