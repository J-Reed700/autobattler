import type {
  AnchorInfo,
  PaletteRampDto,
  PfoDocument,
  PfoTierData,
  PfoTierKey,
  ProceduralTweaks,
  RenderTier,
  RgbaLayer,
  RgbaPixel,
  SemanticLayer,
  SemanticOp,
} from "../types/studio";
import { colorDistanceSq, parseHexRgba, toHexRgba } from "./pixelMath";

export function tierToPfoKey(tier: RenderTier): PfoTierKey {
  return tier === "board" ? "board_96" : tier;
}

export function getTierKeysForAsset(assetKind: string): PfoTierKey[] {
  if (assetKind === "backdrop") return ["sky", "far", "near"];
  if (assetKind === "emblem" || assetKind === "card") return ["default"];
  return ["standard", "elite", "champion"];
}

export function parsePhaseFromSpec(spec: string): number {
  const parts = spec.split(":");
  if (parts.length > 3) {
    const parsed = Number.parseFloat(parts[3]);
    if (Number.isFinite(parsed)) {
      return Math.max(0, Math.min(1, parsed));
    }
  }
  return 0.3;
}

export function createDefaultTweaks(): ProceduralTweaks {
  return {
    extraYawDeg: 0,
    posePhase: null,
    lightMood: "Portrait",
    paletteOverrides: {},
  };
}

export function hasModifiedTweaks(tweaks: ProceduralTweaks | undefined | null): boolean {
  if (!tweaks) return false;
  return (
    Math.abs(tweaks.extraYawDeg) > 0.001 ||
    tweaks.posePhase !== null ||
    (tweaks.lightMood || "Portrait") !== "Portrait" ||
    Object.keys(tweaks.paletteOverrides ?? {}).length > 0
  );
}

function createEmptyRgbaLayer(): RgbaLayer {
  return {
    id: "rgba-1",
    name: "RGBA Polish Layer",
    visible: true,
    locked: false,
    opacity: 1.0,
    blendMode: "normal",
    pixels: [],
  };
}

function createEmptySemanticLayer(): SemanticLayer {
  return {
    id: "sem-1",
    name: "Semantic Override",
    stage: "pre_outline",
    visible: true,
    locked: false,
    ops: [],
  };
}

/** Empty layers on a canvas of the size the server rendered; the size is never guessed. */
export function createEmptyTierData(
  width: number,
  height: number,
  anchor?: AnchorInfo
): PfoTierData {
  return {
    canvasSize: [width, height],
    anchor,
    semanticLayers: [createEmptySemanticLayer()],
    rgbaLayers: [createEmptyRgbaLayer()],
  };
}

/** A document with no tiers yet: each tier is added once the server has rendered it and reported its canvas. */
export function createEmptyPfoDocument(
  unitId: string,
  spec: string,
  assetKind = "unitforge"
): PfoDocument {
  return {
    schemaVersion: 1,
    assetKind,
    unitId,
    spec,
    updatedAt: new Date().toISOString(),
    proceduralTweaks: undefined,
    tiers: {},
  };
}

export function normalizePfoDocument(
  doc: PfoDocument | null,
  unitId: string,
  spec: string,
  assetKind = "unitforge"
): PfoDocument {
  if (!doc) {
    return createEmptyPfoDocument(unitId, spec, assetKind);
  }
  const keys = getTierKeysForAsset(assetKind);
  const tiers: Partial<Record<PfoTierKey, PfoTierData>> = { ...doc.tiers };
  for (const key of keys) {
    const existing = tiers[key];
    if (!existing) continue;
    tiers[key] = {
      canvasSize: existing.canvasSize,
      anchor: existing.anchor,
      semanticLayers:
        existing.semanticLayers && existing.semanticLayers.length > 0
          ? existing.semanticLayers.map((l, i) => ({
              ...l,
              id: l.id || `sem-${i + 1}`,
              name: l.name || `Semantic ${i + 1}`,
              stage: l.stage === "post_outline" ? "post_outline" : "pre_outline",
              visible: l.visible ?? true,
              locked: l.locked ?? false,
              ops: [...(l.ops ?? [])],
            }))
          : [createEmptySemanticLayer()],
      rgbaLayers:
        existing.rgbaLayers && existing.rgbaLayers.length > 0
          ? existing.rgbaLayers.map((l, i) => ({
              ...l,
              id: l.id || `rgba-${i + 1}`,
              name: l.name || `RGBA Polish ${i + 1}`,
              visible: l.visible ?? true,
              locked: l.locked ?? false,
              opacity: typeof l.opacity === "number" ? l.opacity : 1.0,
              blendMode: l.blendMode ?? "normal",
              pixels: [...(l.pixels ?? [])],
            }))
          : [createEmptyRgbaLayer()],
    };
  }
  return {
    schemaVersion: doc.schemaVersion || 1,
    assetKind: doc.assetKind || assetKind,
    unitId: doc.unitId || unitId,
    spec: doc.spec || spec,
    updatedAt: doc.updatedAt || new Date().toISOString(),
    proceduralTweaks: doc.proceduralTweaks,
    tiers,
  };
}

export function findTierData(
  doc: PfoDocument,
  tier: PfoTierKey
): PfoTierData | undefined {
  return doc.tiers[tier];
}

export function requireTierData(doc: PfoDocument, tier: PfoTierKey): PfoTierData {
  const data = doc.tiers[tier];
  if (!data) {
    throw new Error(`The document has no '${tier}' tier to edit.`);
  }
  return data;
}

/** The document with an empty `tier` on a `width` by `height` canvas, unchanged when it already has that tier. */
export function withTierData(
  doc: PfoDocument,
  tier: PfoTierKey,
  width: number,
  height: number
): PfoDocument {
  if (doc.tiers[tier]) return doc;
  return {
    ...doc,
    tiers: { ...doc.tiers, [tier]: createEmptyTierData(width, height) },
  };
}

export function clonePfo(doc: PfoDocument): PfoDocument {
  return JSON.parse(JSON.stringify(doc)) as PfoDocument;
}

export function upsertRgbaPixel(
  pixels: RgbaPixel[],
  x: number,
  y: number,
  rgba: string | null
): RgbaPixel[] {
  const next = pixels.filter((p) => !(p.x === x && p.y === y));
  if (rgba !== null) {
    next.push({ x, y, rgba });
  }
  return next;
}

export function upsertSemanticOp(
  ops: SemanticOp[],
  nextOp: SemanticOp | null,
  x: number,
  y: number
): SemanticOp[] {
  const filtered = ops.filter((o) => !(o.x === x && o.y === y));
  if (nextOp !== null) {
    filtered.push(nextOp);
  }
  return filtered;
}

export interface ActiveLayerRef {
  kind: "rgba" | "semantic";
  id: string;
}

export function resolveActiveLayer(
  tierData: PfoTierData,
  ref: ActiveLayerRef
): { kind: "rgba"; layer: RgbaLayer; index: number } | { kind: "semantic"; layer: SemanticLayer; index: number } {
  if (ref.kind === "rgba") {
    const idx = tierData.rgbaLayers.findIndex((l) => l.id === ref.id);
    if (idx >= 0) return { kind: "rgba", layer: tierData.rgbaLayers[idx], index: idx };
    if (tierData.rgbaLayers.length > 0) {
      return { kind: "rgba", layer: tierData.rgbaLayers[0], index: 0 };
    }
  }
  const sIdx = tierData.semanticLayers.findIndex((l) => l.id === ref.id);
  if (sIdx >= 0) return { kind: "semantic", layer: tierData.semanticLayers[sIdx], index: sIdx };
  if (tierData.semanticLayers.length > 0) {
    return { kind: "semantic", layer: tierData.semanticLayers[0], index: 0 };
  }
  const fallback = createEmptyRgbaLayer();
  return { kind: "rgba", layer: fallback, index: 0 };
}

export function nextUniqueLayerId(prefix: string, existingIds: string[]): string {
  const set = new Set(existingIds);
  let i = existingIds.length + 1;
  while (set.has(`${prefix}-${i}`)) i++;
  return `${prefix}-${i}`;
}

export function mergeRgbaLayers(upper: RgbaLayer, lower: RgbaLayer): RgbaLayer {
  const map = new Map<string, string>();
  for (const p of lower.pixels) {
    map.set(`${p.x},${p.y}`, p.rgba);
  }
  const opacity = Math.max(0, Math.min(1, upper.opacity));
  for (const p of upper.pixels) {
    const key = `${p.x},${p.y}`;
    const [sr, sg, sb, saRaw] = parseHexRgba(p.rgba);
    const sa = (saRaw / 255) * opacity;
    if (sa <= 0) continue;
    const baseHex = map.get(key);
    if (!baseHex) {
      map.set(key, toHexRgba(sr, sg, sb, Math.round(sa * 255)));
      continue;
    }
    const [dr, dg, db, daRaw] = parseHexRgba(baseHex);
    const da = daRaw / 255;
    let br = sr;
    let bg = sg;
    let bb = sb;
    if (upper.blendMode === "multiply") {
      br = (dr * sr) / 255;
      bg = (dg * sg) / 255;
      bb = (db * sb) / 255;
    } else if (upper.blendMode === "add") {
      br = Math.min(255, dr + sr);
      bg = Math.min(255, dg + sg);
      bb = Math.min(255, db + sb);
    }
    const outA = sa + da * (1 - sa);
    if (outA <= 0) {
      map.delete(key);
    } else {
      map.set(
        key,
        toHexRgba(
          (br * sa + dr * da * (1 - sa)) / outA,
          (bg * sa + dg * da * (1 - sa)) / outA,
          (bb * sa + db * da * (1 - sa)) / outA,
          outA * 255
        )
      );
    }
  }
  const pixels: RgbaPixel[] = [];
  for (const [k, rgba] of map) {
    const [xStr, yStr] = k.split(",");
    pixels.push({ x: Number(xStr), y: Number(yStr), rgba });
  }
  return { ...lower, pixels };
}

export function mergeSemanticLayers(
  upper: SemanticLayer,
  lower: SemanticLayer
): SemanticLayer {
  const map = new Map<string, SemanticOp>();
  for (const op of lower.ops) {
    map.set(`${op.x},${op.y}`, { ...op });
  }
  for (const op of upper.ops) {
    map.set(`${op.x},${op.y}`, { ...op });
  }
  return { ...lower, ops: Array.from(map.values()) };
}

/**
 * Composites visible RGBA layers over a base RGBA8 buffer in straight alpha
 * so painting on RGBA layers feels instantaneous at 60 FPS.
 * Note: UI shows top-most RGBA layer first in stack (index 0 = top),
 * so composite applies bottom-to-top (reverse index order) or bottom=last.
 */
export function compositeRgbaLayers(
  baseBuffer: Uint8Array,
  width: number,
  height: number,
  rgbaLayers: RgbaLayer[]
): Uint8ClampedArray {
  const out = new Uint8ClampedArray(baseBuffer.length);
  out.set(baseBuffer);

  // Layer list is ordered top-to-bottom in UI; composite bottom-to-top
  for (let li = rgbaLayers.length - 1; li >= 0; li--) {
    const layer = rgbaLayers[li];
    if (!layer.visible || layer.opacity <= 0) continue;
    const layerOpacity = Math.max(0, Math.min(1, layer.opacity));
    for (const px of layer.pixels) {
      if (px.x < 0 || px.y < 0 || px.x >= width || px.y >= height) continue;
      const idx = (px.y * width + px.x) * 4;
      const [sr, sg, sb, saRaw] = parseHexRgba(px.rgba);
      const sa = (saRaw / 255) * layerOpacity;
      if (sa <= 0) continue;

      const dr = out[idx];
      const dg = out[idx + 1];
      const db = out[idx + 2];
      const da = out[idx + 3] / 255;

      let br = sr;
      let bg = sg;
      let bb = sb;
      if (layer.blendMode === "multiply") {
        br = (dr * sr) / 255;
        bg = (dg * sg) / 255;
        bb = (db * sb) / 255;
      } else if (layer.blendMode === "add") {
        br = Math.min(255, dr + sr);
        bg = Math.min(255, dg + sg);
        bb = Math.min(255, db + sb);
      }

      const outA = sa + da * (1 - sa);
      if (outA <= 0) {
        out[idx] = 0;
        out[idx + 1] = 0;
        out[idx + 2] = 0;
        out[idx + 3] = 0;
      } else {
        out[idx] = Math.round((br * sa + dr * da * (1 - sa)) / outA);
        out[idx + 1] = Math.round((bg * sa + dg * da * (1 - sa)) / outA);
        out[idx + 2] = Math.round((bb * sa + db * da * (1 - sa)) / outA);
        out[idx + 3] = Math.round(outA * 255);
      }
    }
  }
  return out;
}

export function findNearestPaletteMatch(
  r: number,
  g: number,
  b: number,
  palette: PaletteRampDto[]
): { material: string; tone: number; hex: string } | null {
  let bestDist = Number.POSITIVE_INFINITY;
  let best: { material: string; tone: number; hex: string } | null = null;
  for (const ramp of palette) {
    for (let t = 0; t < ramp.colors.length; t++) {
      const [cr, cg, cb] = parseHexRgba(ramp.colors[t]);
      const d = colorDistanceSq([r, g, b], [cr, cg, cb]);
      if (d < bestDist) {
        bestDist = d;
        best = { material: ramp.material, tone: t, hex: ramp.colors[t] };
      }
    }
  }
  return best;
}

export function shiftRampColor(
  palette: PaletteRampDto[],
  material: string,
  currentTone: number,
  delta: number
): { tone: number; hex: string } | null {
  const ramp = palette.find(
    (p) => p.material.toLowerCase() === material.toLowerCase()
  );
  if (!ramp || ramp.colors.length === 0) return null;
  const nextTone = Math.max(
    0,
    Math.min(ramp.colors.length - 1, currentTone + delta)
  );
  const [r, g, b] = parseHexRgba(ramp.colors[nextTone]);
  return { tone: nextTone, hex: toHexRgba(r, g, b, 255) };
}
