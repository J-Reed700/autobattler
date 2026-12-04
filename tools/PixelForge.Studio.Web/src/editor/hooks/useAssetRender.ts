import { useCallback, useEffect, useRef, useState } from "react";
import { studioApi } from "../../api/client";
import type {
  AssetKind,
  BackdropTierId,
  ChannelId,
  OnionSkinSource,
  PfoDocument,
  PfoTierKey,
  ProceduralTweaks,
  RenderResponse,
  TierId,
} from "../../types/studio";
import { decodeToneGrid } from "../../utils/pixelMath";
import { clonePfo } from "../../utils/pfoHelpers";
import type { TierPreviewBuffer } from "../inspector/MiniPixelCanvas";

interface UseAssetRenderArgs {
  unitId: string;
  activeKind: AssetKind;
  spec: string;
  tier: TierId;
  backdropLayer: BackdropTierId;
  channel: ChannelId;
  onionSource: OnionSkinSource;
  pfoDoc: PfoDocument | null;
  tweaks: ProceduralTweaks;
  reloadSeq: number;
  overrideLoadError: string | null;
  onPaletteReady?: (firstMaterial: string, firstHex: string) => void;
}

export function buildServerDraft(
  doc: PfoDocument | null,
  activeKind: AssetKind,
  backdropLayer: BackdropTierId
): PfoDocument | undefined {
  if (!doc) return undefined;
  const draft = clonePfo(doc);
  if (activeKind === "unitforge") {
    // Keep board_96 rgbaLayers so the live 96px board preview reflects polish edits;
    // strip unit tiers because PixelCanvas composites rgbaLayers live on top.
    for (const k of ["standard", "elite", "champion"] as const) {
      if (draft.tiers[k]) {
        draft.tiers[k]!.rgbaLayers = [];
      }
    }
    return draft;
  }
  if (activeKind === "backdrop") {
    if (backdropLayer !== "composite" && draft.tiers[backdropLayer]) {
      draft.tiers[backdropLayer]!.rgbaLayers = [];
    }
    return draft;
  }
  if (draft.tiers.default) {
    draft.tiers.default.rgbaLayers = [];
  }
  return draft;
}

export function useAssetRender({
  unitId,
  activeKind,
  spec,
  tier,
  backdropLayer,
  channel,
  onionSource,
  pfoDoc,
  tweaks,
  reloadSeq,
  overrideLoadError,
  onPaletteReady,
}: UseAssetRenderArgs) {
  const [renderData, setRenderData] = useState<RenderResponse | null>(null);
  const [finalBaseBytes, setFinalBaseBytes] = useState<Uint8Array | null>(null);
  const [overlayChannelBytes, setOverlayChannelBytes] =
    useState<Uint8Array | null>(null);
  const [boardBytes, setBoardBytes] = useState<Uint8Array | null>(null);
  const [tierPreviews, setTierPreviews] = useState<
    Partial<Record<TierId, TierPreviewBuffer>>
  >({});
  const [onionBytes, setOnionBytes] = useState<Uint8Array | null>(null);
  const [toneGrid, setToneGrid] = useState<Uint8Array | null>(null);
  const [renderError, setRenderError] = useState<string | null>(null);
  const [rendering, setRendering] = useState(false);

  const reqCounter = useRef(0);
  const pfoRef = useRef(pfoDoc);
  pfoRef.current = pfoDoc;
  const tweaksRef = useRef(tweaks);
  tweaksRef.current = tweaks;
  const onPaletteReadyRef = useRef(onPaletteReady);
  onPaletteReadyRef.current = onPaletteReady;

  const semanticSignature = pfoDoc
    ? JSON.stringify({
        t: pfoDoc.tiers[
          activeKind === "unitforge"
            ? tier
            : activeKind === "backdrop"
              ? backdropLayer
              : ("default" as PfoTierKey)
        ]?.semanticLayers,
        b: pfoDoc.tiers.board_96?.rgbaLayers,
      })
    : "";

  const tweaksSignature = JSON.stringify(tweaks);

  const runRender = useCallback(async () => {
    if (!unitId || overrideLoadError) return;
    const reqId = ++reqCounter.current;
    setRendering(true);
    setRenderError(null);

    try {
      const renderTier =
        activeKind === "unitforge"
          ? tier
          : activeKind === "backdrop"
            ? backdropLayer
            : ("default" as const);

      const draft = buildServerDraft(pfoRef.current, activeKind, backdropLayer);
      const res = await studioApi.renderFrame({
        assetKind: activeKind,
        unitId,
        spec: spec || undefined,
        tier: renderTier,
        includeBoard: activeKind === "unitforge",
        proceduralTweaks:
          activeKind === "unitforge" ? tweaksRef.current : undefined,
        overrideDraft: draft,
      });
      if (reqCounter.current !== reqId) return;

      const mainChannel = res.channels.includes("final") ? "final" : res.channels[0] ?? "final";
      const mainBuf = await studioApi.fetchChannelBytes(res.frameId, mainChannel);
      if (reqCounter.current !== reqId) return;

      let overlayBuf: Uint8Array | null = null;
      if (channel !== "final" && res.channels.includes(channel)) {
        const fetched = await studioApi.fetchChannelBytes(res.frameId, channel);
        if (reqCounter.current !== reqId) return;
        overlayBuf = fetched.bytes;
      }

      let nextBoardBytes: Uint8Array | null = null;
      if (res.boardFrameId) {
        const boardFetched = await studioApi.fetchChannelBytes(
          res.boardFrameId,
          "final"
        );
        if (reqCounter.current !== reqId) return;
        nextBoardBytes = boardFetched.bytes;
      }

      setRenderData(res);
      setFinalBaseBytes(mainBuf.bytes);
      setOverlayChannelBytes(overlayBuf);
      setBoardBytes(nextBoardBytes);
      setToneGrid(decodeToneGrid(res.toneGridBase64, res.width, res.height));

      if (res.palette.length > 0 && res.palette[0].colors.length > 0) {
        const mat = res.palette[0].material;
        const hex = res.palette[0].colors[Math.min(3, res.palette[0].colors.length - 1)];
        onPaletteReadyRef.current?.(mat, hex);
      }

      if (activeKind === "unitforge") {
        const nextPreviews: Partial<Record<TierId, TierPreviewBuffer>> = {
          [tier]: { bytes: mainBuf.bytes, width: res.width, height: res.height },
        };
        const otherTiers = (["standard", "elite", "champion"] as TierId[]).filter(
          (t) => t !== tier
        );
        await Promise.all(
          otherTiers.map(async (otherTier) => {
            try {
              const tRes = await studioApi.renderFrame({
                assetKind: "unitforge",
                unitId,
                spec: spec || undefined,
                tier: otherTier,
                includeBoard: false,
                proceduralTweaks: tweaksRef.current,
                overrideDraft: draft,
              });
              if (reqCounter.current !== reqId) return;
              const tBuf = await studioApi.fetchChannelBytes(tRes.frameId, "final");
              if (reqCounter.current !== reqId) return;
              nextPreviews[otherTier] = {
                bytes: tBuf.bytes,
                width: tRes.width,
                height: tRes.height,
              };
            } catch {
              // ignore non-critical thumbnail error
            }
          })
        );
        if (reqCounter.current === reqId) {
          setTierPreviews(nextPreviews);
        }
      } else {
        setTierPreviews({});
      }

      if (activeKind === "unitforge" && onionSource !== "none") {
        try {
          if (onionSource === "base") {
            const baseBuf = await studioApi.fetchChannelBytes(res.frameId, "base");
            if (reqCounter.current === reqId) setOnionBytes(baseBuf.bytes);
          } else {
            const oRes = await studioApi.renderFrame({
              assetKind: "unitforge",
              unitId,
              spec: spec || undefined,
              tier: onionSource,
              includeBoard: false,
              proceduralTweaks: tweaksRef.current,
              overrideDraft: draft,
            });
            if (reqCounter.current !== reqId) return;
            const oBuf = await studioApi.fetchChannelBytes(oRes.frameId, "final");
            if (reqCounter.current === reqId) setOnionBytes(oBuf.bytes);
          }
        } catch {
          if (reqCounter.current === reqId) setOnionBytes(null);
        }
      } else {
        setOnionBytes(null);
      }
    } catch (err) {
      if (reqCounter.current !== reqId) return;
      setRenderError(err instanceof Error ? err.message : String(err));
    } finally {
      if (reqCounter.current === reqId) {
        setRendering(false);
      }
    }
  }, [
    unitId,
    activeKind,
    spec,
    tier,
    backdropLayer,
    channel,
    onionSource,
    overrideLoadError,
  ]);

  useEffect(() => {
    const timer = window.setTimeout(() => {
      void runRender();
    }, 60);
    return () => window.clearTimeout(timer);
  }, [runRender, semanticSignature, tweaksSignature, reloadSeq]);

  return {
    renderData,
    finalBaseBytes,
    overlayChannelBytes,
    boardBytes,
    tierPreviews,
    onionBytes,
    toneGrid,
    renderError,
    rendering,
    triggerRender: runRender,
  };
}
