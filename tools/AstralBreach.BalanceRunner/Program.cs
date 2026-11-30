using System.Globalization;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.BalanceRunner;

internal static class Program
{
    public static int Main(string[] args)
    {
        if (!TryParseArgs(args, out BalanceRunOptions options, out string? error))
        {
            Console.Error.WriteLine(error);
            Console.Error.WriteLine(
                "Usage: AstralBreach.BalanceRunner [--suite encounters|units|cards|drafts|all] [--trials N] [--mode tactical|blitz|both] [--act 1|2|3|all] [--depth N]");
            return 1;
        }

        string dataDir = ResolveDataDirectory();
        JsonContentCatalog catalog = JsonContentCatalog.LoadFromDirectory(dataDir);
        ContentValidator.CreateDefault().Validate(catalog).ThrowIfInvalid();

        BalanceSuites.Execute(catalog, options);
        return 0;
    }

    private static string ResolveDataDirectory()
    {
        string[] roots = [Directory.GetCurrentDirectory(), AppContext.BaseDirectory];
        foreach (string root in roots)
        {
            var dir = new DirectoryInfo(root);
            while (dir is not null)
            {
                string candidate = Path.Combine(dir.FullName, "data");
                if (File.Exists(Path.Combine(candidate, "units.json")))
                {
                    return candidate;
                }

                dir = dir.Parent;
            }
        }

        throw new DirectoryNotFoundException(
            $"Could not locate 'data/units.json' walking up from '{Directory.GetCurrentDirectory()}' or '{AppContext.BaseDirectory}'.");
    }

    private static bool TryParseArgs(
        string[] args,
        out BalanceRunOptions options,
        out string? error)
    {
        string suiteArg = "encounters";
        int trials = 20;
        string modeArg = "tactical";
        string actArg = "all";
        int depth = 0;

        options = new BalanceRunOptions(BalanceSuiteKind.Encounters, trials, [], null, depth);
        error = null;

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            if (TryReadOptionValue(args, ref i, arg, "--suite", out string? suiteVal, out error))
            {
                suiteArg = suiteVal!;
            }
            else if (error is not null)
            {
                return false;
            }
            else if (TryReadOptionValue(args, ref i, arg, "--trials", out string? trialsVal, out error))
            {
                if (!int.TryParse(trialsVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out trials) || trials <= 0)
                {
                    error = "Invalid value for --trials. Expected a positive integer.";
                    return false;
                }
            }
            else if (error is not null)
            {
                return false;
            }
            else if (TryReadOptionValue(args, ref i, arg, "--mode", out string? modeVal, out error))
            {
                modeArg = modeVal!;
            }
            else if (error is not null)
            {
                return false;
            }
            else if (TryReadOptionValue(args, ref i, arg, "--act", out string? actVal, out error))
            {
                actArg = actVal!;
            }
            else if (error is not null)
            {
                return false;
            }
            else if (TryReadOptionValue(args, ref i, arg, "--depth", out string? depthVal, out error))
            {
                if (!int.TryParse(depthVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedDepth))
                {
                    error = "Invalid value for --depth. Expected an integer.";
                    return false;
                }

                depth = Math.Clamp(parsedDepth, 0, 5);
            }
            else if (error is not null)
            {
                return false;
            }
            else
            {
                error = $"Unknown argument '{arg}'.";
                return false;
            }
        }

        BalanceSuiteKind suite;
        switch (suiteArg.ToLowerInvariant())
        {
            case "encounters":
                suite = BalanceSuiteKind.Encounters;
                break;
            case "units":
                suite = BalanceSuiteKind.Units;
                break;
            case "cards":
                suite = BalanceSuiteKind.Cards;
                break;
            case "drafts":
                suite = BalanceSuiteKind.Drafts;
                break;
            case "all":
                suite = BalanceSuiteKind.All;
                break;
            default:
                error = $"Invalid suite '{suiteArg}'. Expected encounters, units, cards, drafts, or all.";
                return false;
        }

        List<BattleModeKind> modes = [];
        switch (modeArg.ToLowerInvariant())
        {
            case "tactical":
                modes.Add(BattleModeKind.TacticalClash);
                break;
            case "blitz":
                modes.Add(BattleModeKind.RealtimeBlitz);
                break;
            case "both":
                modes.Add(BattleModeKind.TacticalClash);
                modes.Add(BattleModeKind.RealtimeBlitz);
                break;
            default:
                error = $"Invalid mode '{modeArg}'. Expected tactical, blitz, or both.";
                return false;
        }

        int? actFilter;
        switch (actArg.ToLowerInvariant())
        {
            case "all":
                actFilter = null;
                break;
            case "1":
                actFilter = 1;
                break;
            case "2":
                actFilter = 2;
                break;
            case "3":
                actFilter = 3;
                break;
            default:
                error = $"Invalid act '{actArg}'. Expected 1, 2, 3, or all.";
                return false;
        }

        options = new BalanceRunOptions(suite, trials, modes, actFilter, depth);
        return true;
    }

    private static bool TryReadOptionValue(
        string[] args,
        ref int index,
        string arg,
        string optionName,
        out string? value,
        out string? error)
    {
        error = null;
        if (string.Equals(arg, optionName, StringComparison.OrdinalIgnoreCase))
        {
            if (index + 1 >= args.Length)
            {
                error = $"Missing value for {optionName}.";
                value = null;
                return false;
            }

            value = args[++index];
            return true;
        }

        string prefix = $"{optionName}=";
        if (arg.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            value = arg[prefix.Length..];
            return true;
        }

        value = null;
        return false;
    }
}
