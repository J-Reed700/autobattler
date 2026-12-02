namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>One commander's win rate and remaining HP, both in percent, to be judged against its peers.</summary>
internal readonly record struct PeerResult(double WinPercent, double HpPercent);
