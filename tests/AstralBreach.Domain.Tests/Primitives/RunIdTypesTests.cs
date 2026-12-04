using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Primitives;

public sealed class RunIdTypesTests
{
    [Fact]
    public void ARunCardIdCountsUpFromTheFirstAndNeverBelowIt()
    {
        Assert.Equal(1, RunCardId.First.Value);
        Assert.Equal(2, RunCardId.First.Next().Value);
        Assert.Throws<InvalidIdException>(() => new RunCardId(0));
        Assert.Throws<InvalidIdException>(() => new RunCardId(-1));
    }

    [Fact]
    public void RunCardIdsAreOrderedByTheirNumberAndPrintAsIt()
    {
        Assert.True(RunCardId.First < RunCardId.First.Next());
        Assert.True(new RunCardId(7) >= new RunCardId(7));
        Assert.Equal("7", new RunCardId(7).ToString());
    }

    [Fact]
    public void ARunIdIsRefusedBlankAndPrintsAsItsValue()
    {
        Assert.Throws<InvalidIdException>(() => new RunId(" "));
        Assert.Equal("run-1", new RunId("run-1").ToString());
        Assert.Equal(new RunId("run-1"), new RunId("run-1"));
    }
}
