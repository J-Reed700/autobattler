using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// The enchant tab's page: the deck's Unit and Banner cards beside the Forge Enchantments, one of each to pick, over
/// its confirm bar.
/// </summary>
internal sealed class ForgeEnchantPage
{
    private readonly ArtLibrary _art;
    private readonly Action<RunCardId> _pickCard;
    private readonly Action<EnchantmentDefId> _pickEnchantment;
    private readonly VBoxContainer _cards;
    private readonly VBoxContainer _enchantments;
    private readonly ForgePicks<RunCardId> _cardPicks = new();
    private readonly ForgePicks<EnchantmentDefId> _enchantmentPicks = new();
    private readonly ForgeConfirmBar _confirm;

    /// <summary>
    /// Builds the page into <paramref name="workspace"/> as the enchant tab's. A card's SELECT calls
    /// <paramref name="pickCard"/> with its run card id, an enchantment's calls <paramref name="pickEnchantment"/>, and
    /// APPLY ENCHANTMENT calls <paramref name="apply"/>.
    /// </summary>
    public ForgeEnchantPage(ArtLibrary art, 
        Control workspace,
        SegmentedTabs<ForgeTab> tabs,
        Action<RunCardId> pickCard,
        Action<EnchantmentDefId> pickEnchantment,
        Action apply)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(workspace);
        ArgumentNullException.ThrowIfNull(tabs);
        ArgumentNullException.ThrowIfNull(pickCard);
        ArgumentNullException.ThrowIfNull(pickEnchantment);
        _pickCard = pickCard;
        _pickEnchantment = pickEnchantment;
        var col = new VBoxContainer();
        col.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        col.AddThemeConstantOverride("separation", 12);
        workspace.AddChild(col);
        tabs.AddPage(ForgeTab.Enchant, col);

        var splitRow = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        splitRow.AddThemeConstantOverride("separation", 20);
        col.AddChild(splitRow);

        // Step 1: Pick Unit/Banner card
        _cards = AddList(splitRow, "STEP 1: PICK A UNIT OR BANNER CARD");

        // Step 2: Pick Enchantment
        _enchantments = AddList(splitRow, "STEP 2: PICK A FOUNDRY ENCHANTMENT");

        _confirm = new ForgeConfirmBar(col, ForgeSelectionText.EnchantWaiting, "APPLY ENCHANTMENT", apply);
    }

    /// <summary>Lists <paramref name="cards"/> and <paramref name="enchantments"/>, none of them picked yet.</summary>
    public void Show(IReadOnlyList<ForgeEnchantCardModel> cards, IReadOnlyList<ForgeEnchantmentModel> enchantments)
    {
        ArgumentNullException.ThrowIfNull(cards);
        ArgumentNullException.ThrowIfNull(enchantments);
        NodeChildren.Clear(_cards);
        NodeChildren.Clear(_enchantments);
        _cardPicks.Clear();
        _enchantmentPicks.Clear();

        if (cards.Count == 0)
        {
            var empty = new Label { Text = "No Unit or Banner cards in deck." };
            AstralUiKit.StyleBodyLabel(empty, 13, AstralPalette.TextMuted);
            _cards.AddChild(empty);
        }

        foreach (ForgeEnchantCardModel card in cards)
        {
            (PanelContainer panel, Button select) = ForgeEnchantCardRow.Build(_art, card, _pickCard);
            _cards.AddChild(panel);
            _cardPicks.Add(card.Card.RunCardId, panel, select);
        }

        foreach (ForgeEnchantmentModel enchantment in enchantments)
        {
            (PanelContainer panel, Button select) = ForgeEnchantmentRow.Build(enchantment, _pickEnchantment);
            _enchantments.AddChild(panel);
            _enchantmentPicks.Add(enchantment.Id, panel, select);
        }
    }

    /// <summary>Restyles both lists for the picks in <paramref name="selection"/>.</summary>
    public void ShowPicks(ForgeSelection selection, ForgeConfirmModel confirm)
    {
        ArgumentNullException.ThrowIfNull(selection);
        _cardPicks.Show(key => key == selection.EnchantCard);
        _enchantmentPicks.Show(key => key == selection.Enchantment);
        _confirm.Show(confirm);
    }

    private static VBoxContainer AddList(HBoxContainer splitRow, string step)
    {
        var side = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        side.AddThemeConstantOverride("separation", 8);
        splitRow.AddChild(side);

        var stepLbl = new Label { Text = step };
        AstralUiKit.StyleEyebrowLabel(stepLbl, AstralPalette.TextSecondary, 10);
        side.AddChild(stepLbl);

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        side.AddChild(scroll);

        var list = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        list.AddThemeConstantOverride("separation", 8);
        scroll.AddChild(list);
        return list;
    }
}
