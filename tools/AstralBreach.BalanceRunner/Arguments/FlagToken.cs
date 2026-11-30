namespace AstralBreach.BalanceRunner.Arguments;

/// <summary>A flag and the text given for it, with the index of the last argument they were read from.</summary>
internal readonly record struct FlagToken(OptionFlag Flag, string Value, int LastIndex);
