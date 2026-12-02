using AstralBreach.Application.Ports;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// The tactic chains for the order target rules the bot plays, each in the order the bot tries its tactics: an order
/// with several of the effects goes to the first tactic that takes it.
/// </summary>
internal static class OrderTactics
{
    public static TacticChain Untargeted(IContentCatalog catalog) =>
        new([new StarfallVolley(), new EveryEnemyStrike(), new PolarityShift(catalog), new PlayUntargeted()]);

    public static TacticChain AgainstEnemies(UnitBaseStats baseStats) =>
        new([
            new BlightDetonation(), new PlasmaBurnDetonation(), new KnockbackStrike(),
            new GravityPull(baseStats), new WeakestEnemy(),
        ]);

    public static TacticChain ForAllies(UnitBaseStats baseStats)
    {
        var buff = new AllyBuff(baseStats);
        return new([
            new AllySacrifice(), new ChampionPromotion(baseStats), new CommanderSwap(), new DashStrike(),
            new HealOrCleanse(buff), buff,
        ]);
    }

    public static TacticChain OnAnyUnit() => new([new EclipseStrike(), new WeakestEnemy()]);

    public static TacticChain OnHexes(DeployHexChoice deployHexes) =>
        new([new SummonPlacement(deployHexes), new OrbitalImpact(), new EnemyArea(), new AllyArea()]);

    public static TacticChain CommanderEscapes() => new([new CommanderEscape()]);
}
