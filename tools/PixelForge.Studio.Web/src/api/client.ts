import type {
  AlignOverrideRequest,
  AnimRenderRequest,
  AnimRenderResponse,
  AssetSummary,
  ChannelId,
  ExportBundleResponse,
  ExportSpritesRequest,
  ExportSpritesResponse,
  GodotExportRequest,
  GodotExportResponse,
  HarnessRebuildResponse,
  PartSummary,
  PfoDocument,
  RenderRequest,
  RenderResponse,
  ReviewBatchDetail,
  ReviewBatchSummary,
  StudioMetadataResponse,
  UnitReviewState,
} from "../types/studio";

async function jsonRequest<T>(url: string, init?: RequestInit): Promise<T> {
  const res = await fetch(url, {
    ...init,
    headers: {
      "Content-Type": "application/json",
      ...(init?.headers ?? {}),
    },
  });
  if (!res.ok) {
    const text = await res.text().catch(() => "");
    throw new Error(text || `HTTP ${res.status} ${res.statusText}`);
  }
  return (await res.json()) as T;
}

function overrideUrl(unitId: string, assetKind?: string): string {
  const base = `/api/overrides/${encodeURIComponent(unitId)}`;
  if (assetKind && assetKind !== "unitforge") {
    return `${base}?assetKind=${encodeURIComponent(assetKind)}`;
  }
  return base;
}

export const studioApi = {
  getMetadata(): Promise<StudioMetadataResponse> {
    return jsonRequest<StudioMetadataResponse>("/api/metadata");
  },

  listAssets(): Promise<AssetSummary[]> {
    return jsonRequest<AssetSummary[]>("/api/assets");
  },

  listParts(): Promise<PartSummary[]> {
    return jsonRequest<PartSummary[]>("/api/parts");
  },

  renderFrame(req: RenderRequest): Promise<RenderResponse> {
    return jsonRequest<RenderResponse>("/api/render", {
      method: "POST",
      body: JSON.stringify(req),
    });
  },

  renderAnim(req: AnimRenderRequest): Promise<AnimRenderResponse> {
    return jsonRequest<AnimRenderResponse>("/api/render/anim", {
      method: "POST",
      body: JSON.stringify(req),
    });
  },

  exportSprites(req: ExportSpritesRequest): Promise<ExportSpritesResponse> {
    return jsonRequest<ExportSpritesResponse>("/api/export/sprites", {
      method: "POST",
      body: JSON.stringify(req),
    });
  },

  exportGodot(req: GodotExportRequest): Promise<GodotExportResponse> {
    return jsonRequest<GodotExportResponse>("/api/export/godot", {
      method: "POST",
      body: JSON.stringify(req),
    });
  },

  async fetchChannelBytes(
    frameId: string,
    channel: ChannelId
  ): Promise<{ bytes: Uint8Array; width: number; height: number }> {
    const res = await fetch(
      `/api/render/${encodeURIComponent(frameId)}/${encodeURIComponent(channel)}`
    );
    if (!res.ok) {
      throw new Error(`Channel '${channel}' failed (${res.status})`);
    }
    const width = Number(res.headers.get("X-Image-Width") || 0);
    const height = Number(res.headers.get("X-Image-Height") || 0);
    const buf = await res.arrayBuffer();
    return {
      bytes: new Uint8Array(buf),
      width,
      height,
    };
  },

  pngExportUrl(
    frameId: string,
    scale = 1,
    channel: ChannelId = "final",
    download = true
  ): string {
    const clamped = Math.max(1, Math.min(8, Math.round(scale)));
    return `/api/render/${encodeURIComponent(frameId)}/png?scale=${clamped}&channel=${encodeURIComponent(channel)}&download=${download ? "true" : "false"}`;
  },

  async getOverride(unitId: string, assetKind?: string): Promise<PfoDocument | null> {
    const res = await fetch(overrideUrl(unitId, assetKind));
    if (res.status === 404 || res.status === 204) return null;
    if (!res.ok) {
      const text = await res.text().catch(() => "");
      throw new Error(text || `Failed to load override (${res.status})`);
    }
    const text = await res.text();
    if (!text.trim()) return null;
    return JSON.parse(text) as PfoDocument;
  },

  saveOverride(
    unitId: string,
    doc: PfoDocument,
    assetKind?: string
  ): Promise<PfoDocument> {
    return jsonRequest<PfoDocument>(overrideUrl(unitId, assetKind ?? doc.assetKind), {
      method: "PUT",
      body: JSON.stringify(doc),
    });
  },

  alignOverride(
    unitId: string,
    req: AlignOverrideRequest,
    assetKind?: string
  ): Promise<PfoDocument> {
    const base = `/api/overrides/${encodeURIComponent(unitId)}/align`;
    const url =
      assetKind && assetKind !== "unitforge"
        ? `${base}?assetKind=${encodeURIComponent(assetKind)}`
        : base;
    return jsonRequest<PfoDocument>(url, {
      method: "POST",
      body: JSON.stringify(req),
    });
  },

  rebuildHarness(): Promise<HarnessRebuildResponse> {
    return jsonRequest<HarnessRebuildResponse>("/api/harness/rebuild", {
      method: "POST",
      body: "{}",
    });
  },

  listReviews(): Promise<ReviewBatchSummary[]> {
    return jsonRequest<ReviewBatchSummary[]>("/api/reviews");
  },

  getReviewBatch(batchId: string): Promise<ReviewBatchDetail> {
    return jsonRequest<ReviewBatchDetail>(
      `/api/reviews/${encodeURIComponent(batchId)}`
    );
  },

  reviewFileUrl(batchId: string, relPath: string): string {
    const clean = relPath.replace(/^\/+/, "");
    return `/api/reviews/${encodeURIComponent(batchId)}/files/${clean}`;
  },

  saveUnitReview(
    batchId: string,
    unitId: string,
    state: UnitReviewState
  ): Promise<UnitReviewState> {
    return jsonRequest<UnitReviewState>(
      `/api/reviews/${encodeURIComponent(batchId)}/units/${encodeURIComponent(unitId)}`,
      {
        method: "PUT",
        body: JSON.stringify(state),
      }
    );
  },

  exportReviewBatch(batchId: string): Promise<ExportBundleResponse> {
    return jsonRequest<ExportBundleResponse>(
      `/api/reviews/${encodeURIComponent(batchId)}/export`,
      {
        method: "POST",
        body: "{}",
      }
    );
  },
};
