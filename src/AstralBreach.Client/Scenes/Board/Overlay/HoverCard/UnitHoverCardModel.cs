using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay.HoverCard;

/// <summary>What the floating mid-clash hover card draws for a unit: header, subtitle, accent, live lines, target hex and range.</summary>
internal sealed record UnitHoverCardModel(
    string Header,
    string Subtitle,
    Color Accent,
    ImmutableArray<UnitHoverCardLine> Lines,
    HexCoord? TargetHex,
    int AttackRange);
