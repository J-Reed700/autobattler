/// <summary>
/// How far a unit is escalated. Each step must read at battle size before any colour does, and each keeps the step below's
/// gear: an elite adds mass and armour to the same silhouette; a champion adds a crowning shape (crown, cape, sunburst,
/// extra heads) and grows again. A crown may replace the helm beneath it, so nothing rises out of the crown.
/// </summary>
public enum Tier
{
    Standard,
    Elite,
    Champion,
}
