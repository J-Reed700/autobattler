using AstralBreach.Architecture.Tests.Ratchet;
using AstralBreach.TestSupport;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>
/// The baseline's mode follows its own update variable, by the golden files' rule (pinned by TestSupport's tests of
/// <see cref="GoldenFolder.ModeFrom"/>). Each test sets the variable and puts it back.
/// </summary>
[Collection(nameof(BaselineModeGroup))]
public sealed class BaselineModeTests
{
    [Theory]
    [InlineData(null, GoldenMode.Compare)]
    [InlineData("1", GoldenMode.Update)]
    public void TheUpdateVariableSetsTheMode(string? value, GoldenMode mode)
    {
        string? saved = Environment.GetEnvironmentVariable(BaselineFile.UpdateVariable);
        try
        {
            Environment.SetEnvironmentVariable(BaselineFile.UpdateVariable, value);

            Assert.Equal(mode, BaselineFile.Mode);
        }
        finally
        {
            Environment.SetEnvironmentVariable(BaselineFile.UpdateVariable, saved);
        }
    }
}
