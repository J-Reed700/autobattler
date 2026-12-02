namespace AstralBreach.Domain.Run.Picking;

/// <summary>What a card reward asks of its picks.</summary>
/// <param name="Count">How many distinct cards to offer.</param>
/// <param name="EliteOdds">Whether each rarity is rolled at elite odds.</param>
/// <param name="HeroicFirst">Whether the first card is heroic whenever a heroic candidate exists.</param>
/// <param name="TracksPity">Whether each pick moves the rare pity: only a battle's own reward does.</param>
internal sealed record RewardCardDraw(int Count, bool EliteOdds, bool HeroicFirst, bool TracksPity);
