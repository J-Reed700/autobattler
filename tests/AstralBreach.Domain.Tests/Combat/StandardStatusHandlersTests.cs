using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class StandardStatusHandlersTests
{
    [Fact]
    public void CreateCoversEveryStatusTypeExactlyOnce()
    {
        IReadOnlyList<IStatusEffectHandler> handlers = StandardStatusHandlers.Create();
        StatusType[] expected = Enum.GetValues<StatusType>();

        Assert.Equal(expected.Length, handlers.Count);
        Assert.Equal(expected.OrderBy(s => s), handlers.Select(h => h.Status).OrderBy(s => s));
    }
}
