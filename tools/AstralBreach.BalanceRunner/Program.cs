using AstralBreach.Application.Validation;
using AstralBreach.BalanceRunner.Arguments;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.BalanceRunner;

internal static class Program
{
    public static int Main(string[] args)
    {
        ParseResult<BalanceRunOptions> parsed = BalanceArgumentParser.Parse(args);
        if (parsed.Error is not null)
        {
            Console.Error.WriteLine(parsed.Error);
            Console.Error.WriteLine(UsageText.Line);
            return 1;
        }

        JsonContentCatalog catalog = JsonContentCatalog.LoadFromDirectory(DataDirectoryLocator.Locate());
        ContentValidator.CreateDefault().Validate(catalog).ThrowIfInvalid();

        BalanceSuites.Execute(catalog, parsed.Value);
        return 0;
    }
}
