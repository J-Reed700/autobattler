import { useCallback, useEffect, useState } from "react";
import { studioApi } from "../../api/client";
import type { TierId } from "../../types/studio";
import type { AnimFrameCache } from "../AnimScrubberBar";

interface UseAnimationReelArgs {
  unitId: string;
  spec: string;
  tier: TierId;
  activeKind: string;
  onToast: (kind: "success" | "error" | "info", text: string) => void;
}

export function useAnimationReel({
  unitId,
  spec,
  tier,
  activeKind,
  onToast,
}: UseAnimationReelArgs) {
  const [animOpen, setAnimOpen] = useState(false);
  const [clip, setClip] = useState("Idle");
  const [availableClips, setAvailableClips] = useState<string[]>([
    "Idle",
    "Walk",
    "Attack",
    "Hurt",
    "Death",
  ]);
  const [frameCount, setFrameCount] = useState(8);
  const [fps, setFps] = useState(8);
  const [playing, setPlaying] = useState(false);
  const [loading, setLoading] = useState(false);
  const [animCache, setAnimCache] = useState<AnimFrameCache | null>(null);
  const [activeFrameIdx, setActiveFrameIdx] = useState(0);

  const stopAnim = useCallback(() => {
    setPlaying(false);
    setAnimCache(null);
    setActiveFrameIdx(0);
  }, []);

  useEffect(() => {
    stopAnim();
  }, [unitId, tier, activeKind, stopAnim]);

  useEffect(() => {
    if (!playing || !animCache || animCache.bytesList.length === 0) return;
    const intervalMs = Math.max(40, Math.round(1000 / Math.max(1, fps)));
    const timer = window.setInterval(() => {
      setActiveFrameIdx((i) => (i + 1) % animCache.bytesList.length);
    }, intervalMs);
    return () => window.clearInterval(timer);
  }, [playing, animCache, fps]);

  const handleLoadAndPlayAnim = useCallback(async () => {
    if (activeKind !== "unitforge" || !unitId) return;
    setLoading(true);
    setPlaying(false);
    try {
      const res = await studioApi.renderAnim({
        unitId,
        spec: spec || undefined,
        tier,
        clip,
        frames: frameCount,
      });
      if (res.availableClips?.length) {
        setAvailableClips(res.availableClips);
      }
      const frames = await Promise.all(
        res.frameIds.map((fid) => studioApi.fetchChannelBytes(fid, "final"))
      );
      setAnimCache({
        clip: res.clip,
        phases: res.phases,
        bytesList: frames.map((f) => f.bytes),
        width: res.width,
        height: res.height,
      });
      setActiveFrameIdx(0);
      setPlaying(true);
      setAnimOpen(true);
      if (res.warning) {
        onToast("info", res.warning);
      }
    } catch (err) {
      onToast(
        "error",
        err instanceof Error ? err.message : "Failed to render animation"
      );
    } finally {
      setLoading(false);
    }
  }, [activeKind, unitId, spec, tier, clip, frameCount, onToast]);

  const activeAnimBytes =
    animCache && animCache.bytesList.length > 0
      ? animCache.bytesList[activeFrameIdx % animCache.bytesList.length]
      : null;

  return {
    animOpen,
    setAnimOpen,
    clip,
    setClip,
    availableClips,
    frameCount,
    setFrameCount,
    fps,
    setFps,
    playing,
    setPlaying,
    loading,
    animCache,
    activeFrameIdx,
    setActiveFrameIdx,
    activeAnimBytes,
    handleLoadAndPlayAnim,
    stopAnim,
  };
}
