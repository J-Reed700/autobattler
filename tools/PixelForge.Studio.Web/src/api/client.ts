import type {
  AlignOverrideRequest,
  AssetSummary,
  ChannelId,
  ExportBundleResponse,
  HarnessRebuildResponse,
  PfoDocument,
  RenderRequest,
  RenderResponse,
  ReviewBatchDetail,
  ReviewBatchSummary,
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

export const studioApi = {
  listAssets(): Promise<AssetSummary[]> {
    return jsonRequest<AssetSummary[]>("/api/assets");
  },

  renderFrame(req: RenderRequest): Promise<RenderResponse> {
    return jsonRequest<RenderResponse>("/api/render", {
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

  pngExportUrl(frameId: string, scale = 1, channel: ChannelId = "final", download = true): string {
    const clamped = Math.max(1, Math.min(8, Math.round(scale)));
    return `/api/render/${encodeURIComponent(frameId)}/png?scale=${clamped}&channel=${encodeURIComponent(channel)}&download=${download ? 1 : 0}`;
  },

  async getOverride(unitId: string): Promise<PfoDocument | null> {
    const res = await fetch(`/api/overrides/${encodeURIComponent(unitId)}`);
    if (res.status === 404 || res.status === 204) return null;
    if (!res.ok) {
      const text = await res.text().catch(() => "");
      throw new Error(text || `Failed to load override (${res.status})`);
    }
    const text = await res.text();
    if (!text.trim()) return null;
    return JSON.parse(text) as PfoDocument;
  },

  saveOverride(unitId: string, doc: PfoDocument): Promise<PfoDocument> {
    return jsonRequest<PfoDocument>(
      `/api/overrides/${encodeURIComponent(unitId)}`,
      {
        method: "PUT",
        body: JSON.stringify(doc),
      }
    );
  },

  alignOverride(unitId: string, req: AlignOverrideRequest): Promise<PfoDocument> {
    return jsonRequest<PfoDocument>(
      `/api/overrides/${encodeURIComponent(unitId)}/align`,
      {
        method: "POST",
        body: JSON.stringify(req),
      }
    );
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
