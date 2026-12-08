using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Presentation;

/// <summary>Inputs for rendering a cosmetic drop or mastery unlock celebration banner.</summary>
public sealed record CosmeticDropShowcaseModel(
    HeroCosmeticDefinition Cosmetic,
    CommanderDefinition Commander,
    HeroCosmeticsSnapshot Owned,
    IContentCatalog Catalog,
    string HeaderLabel);
