import type {
  AnchorInfo,
  PaletteRampDto,
  PfoDocument,
  PfoTierData,
  PfoTierKey,
  RgbaLayer,
  RgbaPixel,
  SemanticLayer,
  SemanticOp,
  TierId,
} from "../types/studio";
import { colorDistanceSq, parseHexRgba, toHexRgba } from "./pixelMath";

export function tierToPfoKey(tier: TierId | "board"): PfoTierKey {
  return tier === "board" ? "board_96" : tier;
}

export function createEmptyTierData(width = 150, height = 150, anchor?: AnchorInfo): PfoTierData {
  return {
    canvasSize: [width, height],
    anchor,
    semanticLayers: [
      {
        id: "sem-1",
        name: "Semantic Override",
        stage: "pre_outline",
        visible: true,
        locked: false,
        ops: [],
      },
    ],
    rgbaLayers: [
      {
        id: "rgba-1",
        name: "RGBA Polish Layer",
        visible: true,
        locked: false,
        opacity: 1.0,
        blendMode: "normal",
        pixels: [],
      },
    ],
  };
}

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
    proceduralTweaks: {
      extraYawDeg: 0,
      posePhase: 0.3,
      lightMood: "Portrait",
    },
    tiers: {
      standard: createEmptyTierData(150, 150),
      elite: createEmptyTierData(150, 150),
      champion: createEmptyTierData(150, 150),
    },
  };
}

export function normalizePfoDocument(
  doc: PfoDocument | null,
  unitId: string,
  spec: string,
  assetKind = "unitforge"
): PfoDocument {
  if (!doc) return createEmptyPfoDocument(unitId, spec, assetKind);
  const tiers: Partial<Record<PfoTierKey, PfoTierData>> = { ...doc.tiers };
  for (const key of ["standard", "elite", "champion"] as const) {
    const existing = tiers[key];
    if (!existing) {
      tiers[key] = createEmptyTierData(150, 150);
    } else {
      tiers[key] = {
        canvasSize: existing.canvasSize ?? [150, 150],
        anchor: existing.anchor,
        semanticLayers:
          existing.semanticLayers && existing.semanticLayers.length > 0
            ? existing.semanticLayers.map((l, i) => ({
                ...l,
                id: l.id || `sem-${i + 1}`,
                name: l.name || "Semantic Override",
                stage: l.stage === "post_outline" ? "post_outline" : "pre_outline",
                visible: l.visible ?? true,
                locked: l.locked ?? false,
                ops: [...(l.ops ?? [])],
              }))
            : createEmptyTierData().semanticLayers,
        rgbaLayers:
          existing.rgbaLayers && existing.rgbaLayers.length > 0
            ? existing.rgbaLayers.map((l, i) => ({
                ...l,
                id: l.id || `rgba-${i + 1}`,
                name: l.name || "RGBA Polish Layer",
                visible: l.visible ?? true,
                locked: l.locked ?? false,
                opacity: typeof l.opacity === "number" ? l.opacity : 1.0,
                blendMode: l.blendMode ?? "normal",
                pixels: [...(l.pixels ?? [])],
              }))
            : createEmptyTierData().rgbaLayers,
      };
    }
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

export function getTierData(doc: PfoDocument, tier: TierId): PfoTierData {
  return doc.tiers[tier] ?? createEmptyTierData(150, 150);
}

export function clonePfo(doc: PfoDocument): PfoDocument {
  return JSON.parse(JSON.stringify(doc)) as PfoDocument;
}

export function upsertRgbaPixel(pixels: RgbaPixel[], x: number, y: number, rgba: string | null): RgbaPixel[] {
  const next = pixels.filter((p) => !(p.x === x && p.y === y));
  if (rgba !== null) {
    next.push({ x, y, rgba });
  }
  return next;
}

export function upsertSemanticOp(ops: SemanticOp[], nextOp: SemanticOp | null, x: number, y: number): SemanticOp[] {
  const filtered = ops.filter((o) => !(o.x === x && o.y === y));
  if (nextOp !== null) {
    filtered.push(nextOp);
  }
  return filtered;
}

/**
 * Composites visible RGBA layers over a base RGBA8 buffer in straight alpha
 * so painting on RGBA layers feels instantaneous at 60 FPS.
 */
export function compositeRgbaLayers(
  baseBuffer: Uint8Array,
  width: number,
  height: number,
  rgbaLayers: RgbaLayer[]
): Uint8ClampedArray {
  const out = new Uint8ClampedArray(baseBuffer.length);
  out.set(baseBuffer);

  for (const layer of rgbaLayers) {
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
  const ramp = palette.find((p) => p.material.toLowerCase() === material.toLowerCase());
  if (!ramp || ramp.colors.length === 0) return null;
  const nextTone = Math.max(0, Math.min(ramp.colors.length - 1, currentTone + delta));
  const [r, g, b] = parseHexRgba(ramp.colors[nextTone]);
  return { tone: nextTone, hex: toHexRgba(r, g, b, 255) };
}

export function countOverrides(doc: PfoDocument | null, tier: TierId): { sem: number; rgba: number } {
  if (!doc) return { sem: 0, rgba: 0 };
  const t = doc.tiers[tier];
  if (!t) return { sem: 0, rgba: 0 };
  const sem = t.semanticLayers.reduce((acc, l) => acc + l.ops.length, 0);
  const rgba = t.rgbaLayers.reduce((acc, l) => acc + l.pixels.length, 0);
  return { sem, rgba };
}

export function hasAnyOverrides(doc: PfoDocument | null): boolean {
  if (!doc) return false;
  return Object.values(doc.tiers).some(
    (t) =>
      !!t &&
      (t.semanticLayers.some((l) => l.ops.length > 0) || t.rgbaLayers.some((l) => l.pixels.length > 0))
  );
}

export function ensurePrimaryLayers(tierData: PfoTierData): { sem: SemanticLayer; rgba: RgbaLayer } {
  const sem = tierData.semanticLayers[0] ?? {
    id: "sem-1",
    name: "Semantic Override",
    stage: "pre_outline" as const,
    visible: true,
    locked: false,
    ops: [],
  };
  const rgba = tierData.rgbaLayers[0] ?? {
    id: "rgba-1",
    name: "RGBA Polish Layer",
    visible: true,
    locked: false,
    opacity: 1,
    blendMode: "normal" as const,
    pixels: [],
  };
  return { sem, rgba };
}
