using System.Globalization;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>What a card's or an offer's badge prints for its type, rarity, armament slot, or upgrade level.</summary>
public static class BadgeText
{
    /// <summary>The badge for <paramref name="value"/>: its name in capitals, e.g. "UNIT" or "RARE".</summary>
    public static string For<TValue>(TValue value)
        where TValue : struct, Enum => Enum.IsDefined(value)
            ? value.ToString().ToUpperInvariant()
            : throw new ArgumentOutOfRangeException(nameof(value), value, $"Undefined {typeof(TValue).Name} value.");

    /// <summary>The player-facing badge for an armament <paramref name="slot"/>: Weapon, Plating, Module, or Augment.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="slot"/> is not a defined armament slot.</exception>
    public static string ForArmamentSlot(ArmamentSlot slot) => slot switch
    {
        ArmamentSlot.Augment => "AUGMENT",
        ArmamentSlot.Weapon => "WEAPON",
        ArmamentSlot.Plating => "PLATING",
        ArmamentSlot.Module => "MODULE",
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "Not an armament slot.")
    };

    /// <summary>The badge for a card's rarity, e.g. "RARE"; null for a Starter card, which shows none.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="rarity"/> is not a defined rarity.</exception>
    public static string? ForCardRarity(CardRarity rarity) => rarity switch
    {
        CardRarity.Starter => null,
        CardRarity.Common or CardRarity.Rare or CardRarity.Heroic => For(rarity),
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Not a card rarity.")
    };

    /// <summary>The badge of a card offered already upgraded, e.g. "+1 UPGRADED".</summary>
    public static string ForUpgrade(int upgradeLevel) => string.Create(CultureInfo.InvariantCulture, $"+{upgradeLevel} UPGRADED");
}
