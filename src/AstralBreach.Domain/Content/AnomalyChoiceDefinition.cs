namespace AstralBreach.Domain.Content;

public sealed record AnomalyChoiceDefinition(
    string Label,
    string ResultText,
    int SalvageDelta = 0,
    int HpDelta = 0,
    int MaxHpDelta = 0,
    bool GrantRandomRelic = false,
    bool GrantRandomCard = false,
    bool UpgradeRandomCard = false,
    bool RemoveRandomCard = false,
    bool GrantRandomItem = false);
