using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>Resolved equipped cosmetics and resonant faction set for one Commander.</summary>
public sealed record CommanderCosmeticLook(
    HeroCosmeticDefinition? Crown,
    HeroCosmeticDefinition? Aura,
    HeroCosmeticDefinition? Frame,
    HeroCosmeticDefinition? Mantle,
    ActiveCosmeticSetSnapshot? ActiveSet)
{
    public static CommanderCosmeticLook Empty { get; } = new(null, null, null, null, null);

    public bool HasAny => Crown is not null || Aura is not null || Frame is not null || Mantle is not null;

    public static CommanderCosmeticLook From(HeroCosmeticsSnapshot cosmetics, CommanderDefId commanderId, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        ArgumentNullException.ThrowIfNull(catalog);
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped = cosmetics.EquippedFor(commanderId);
        return new CommanderCosmeticLook(
            Resolve(equipped, CosmeticSlot.Crown, catalog),
            Resolve(equipped, CosmeticSlot.Aura, catalog),
            Resolve(equipped, CosmeticSlot.Frame, catalog),
            Resolve(equipped, CosmeticSlot.Mantle, catalog),
            cosmetics.ActiveSetFor(commanderId));
    }

    public CommanderCosmeticLook WithPreview(HeroCosmeticDefinition candidate, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(catalog);
        CommanderCosmeticLook next = candidate.Slot switch
        {
            CosmeticSlot.Crown => this with { Crown = candidate },
            CosmeticSlot.Aura => this with { Aura = candidate },
            CosmeticSlot.Frame => this with { Frame = candidate },
            CosmeticSlot.Mantle => this with { Mantle = candidate },
            _ => throw new ArgumentOutOfRangeException(nameof(candidate), candidate.Slot, "Unknown cosmetic slot.")
        };
        return next with { ActiveSet = EvaluateActiveSet(next, catalog) };
    }

    public IReadOnlyList<HeroCosmeticDefinition> EquippedList()
    {
        List<HeroCosmeticDefinition> list = [];
        AddIfPresent(list, Crown);
        AddIfPresent(list, Aura);
        AddIfPresent(list, Frame);
        AddIfPresent(list, Mantle);
        return list;
    }

    private static HeroCosmeticDefinition? Resolve(
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped,
        CosmeticSlot slot,
        IContentCatalog catalog) =>
        equipped.TryGetValue(slot, out CosmeticDefId id) ? catalog.GetCosmetic(id) : null;

    private static ActiveCosmeticSetSnapshot? EvaluateActiveSet(CommanderCosmeticLook look, IContentCatalog catalog)
    {
        Dictionary<CosmeticSlot, CosmeticDefId> equipped = [];
        AddSlot(equipped, CosmeticSlot.Crown, look.Crown);
        AddSlot(equipped, CosmeticSlot.Aura, look.Aura);
        AddSlot(equipped, CosmeticSlot.Frame, look.Frame);
        AddSlot(equipped, CosmeticSlot.Mantle, look.Mantle);
        return CosmeticSetRules.Evaluate(equipped, catalog) is { } active
            ? new ActiveCosmeticSetSnapshot(active.SetId, active.EquippedCount, active.TotalPieces, active.HasResonance, active.IsComplete)
            : null;
    }

    private static void AddSlot(Dictionary<CosmeticSlot, CosmeticDefId> map, CosmeticSlot slot, HeroCosmeticDefinition? cosmetic)
    {
        if (cosmetic is not null)
        {
            map[slot] = cosmetic.Id;
        }
    }

    private static void AddIfPresent(List<HeroCosmeticDefinition> list, HeroCosmeticDefinition? cosmetic)
    {
        if (cosmetic is not null)
        {
            list.Add(cosmetic);
        }
    }
}
