using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Post-shading and post-edge pixel cleanup passes for UnitForge sprites: restrains noisy rims/glints on matte
/// surfaces, guards clean surfaces from false crease ink without removing dark metallic definition, and absorbs
/// isolated 1-2px surface speckles and grazing bleeds.
/// </summary>
public static class SurfaceCleanupPass
{
    private static readonly (int Dx, int Dy)[] N4 = [(1, 0), (-1, 0), (0, 1), (0, -1)];
    private static readonly (int Dx, int Dy)[] N8 = [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, 1), (1, -1), (-1, -1)];
    private static readonly (int Dx, int Dy)[] Pairs = [(1, 0), (0, 1)];

    private static bool IsMetallic(MaterialSlot m) =>
        m is MaterialSlot.Trim or MaterialSlot.Gold or MaterialSlot.Plate or MaterialSlot.Armor or MaterialSlot.Gunmetal;

    private static bool IsMatte(MaterialSlot m) =>
        m is MaterialSlot.Cloth or MaterialSlot.Hide or MaterialSlot.Wood or MaterialSlot.Bone
            or MaterialSlot.Skin or MaterialSlot.Hair or MaterialSlot.Abyss or MaterialSlot.Plinth or MaterialSlot.Stone;

    private static bool IsLitSurface(ToneKind kind) =>
        kind is ToneKind.Surface or ToneKind.Glint or ToneKind.Rim;

    /// <summary>Strips isolated glints, gunmetal glint bars, matte rims, and noisy interior depth-jump rims.</summary>
    public static void RestrainNoisyRimAndGlint(GBuffer buffer, ToneMap tones, float pixelWorldSize)
    {
        ToneMap src = tones.Clone();
        for (int y = 0; y < tones.Height; y++)
        {
            for (int x = 0; x < tones.Width; x++)
            {
                ToneTexel t = src[x, y];
                if (t.Kind == ToneKind.Glint && ShouldStripGlint(src, x, y, t))
                {
                    tones[x, y] = t with { Kind = ToneKind.Surface };
                }
                else if (t.Kind == ToneKind.Rim && ShouldStripRim(buffer, x, y, t, pixelWorldSize))
                {
                    tones[x, y] = t with { Kind = ToneKind.Surface };
                }
            }
        }
    }

    /// <summary>Restores false interior crease ink on bare skin, matte cloth/hair, and flat bright metal inlays.</summary>
    public static void ProtectCleanSurfacesPostEdge(GBuffer buffer, ToneMap tones, ToneMap preEdge, float pixelWorldSize)
    {
        for (int y = 1; y < tones.Height - 1; y++)
        {
            for (int x = 1; x < tones.Width - 1; x++)
            {
                if (tones[x, y].Kind != ToneKind.InnerLine) continue;
                ToneTexel pre = preEdge[x, y];
                if (!IsLitSurface(pre.Kind) || (IsMetallic(pre.Material) && pre.Tone <= 1)) continue;
                if (ShouldRestoreCleanSurface(buffer, x, y, pre, pixelWorldSize))
                {
                    tones[x, y] = pre with { Kind = ToneKind.Surface };
                }
            }
        }
    }

    /// <summary>Closes skin pinholes, removes 1px inner-line pepper, and absorbs isolated 1-2px grazing bleeds.</summary>
    public static void CleanArtifactsAndPinholes(GBuffer buffer, ToneMap tones, ToneMap preEdge, ScenePalette palette, float pixelWorldSize)
    {
        CleanSkinPinholesAndSpecks(buffer, tones);
        CleanIsolatedInnerLinePepper(buffer, tones, preEdge, pixelWorldSize);
        AbsorbIsolatedBleedsAndSpecks(buffer, tones, palette, pixelWorldSize);
        AbsorbCoplanarTwoPixelBleeds(buffer, tones, palette, pixelWorldSize);
        SmoothIsolatedToneSpecks(tones, palette);
    }

    private static bool ShouldStripGlint(ToneMap src, int x, int y, ToneTexel t)
    {
        if (t.Material == MaterialSlot.Gunmetal) return true;
        foreach ((int dx, int dy) in N8)
        {
            if (src.At(x + dx, y + dy).Kind == ToneKind.Glint) return false;
        }
        return true;
    }

    private static bool ShouldStripRim(GBuffer buffer, int x, int y, ToneTexel t, float pixelWorldSize)
    {
        if (IsMatte(t.Material)) return true;
        GBufferTexel g = buffer[x, y];
        bool interior = true, jump = false;
        foreach ((int dx, int dy) in N4)
        {
            int nx = x + dx, ny = y + dy;
            if (nx < 0 || ny < 0 || nx >= buffer.Width || ny >= buffer.Height || !buffer[nx, ny].Hit)
            {
                interior = false;
                break;
            }
            if (MathF.Abs(buffer[nx, ny].Depth - g.Depth) > pixelWorldSize * 2.2f) jump = true;
        }
        return interior && jump;
    }

    private static bool ShouldRestoreCleanSurface(GBuffer buffer, int x, int y, ToneTexel pre, float pixelWorldSize)
    {
        GBufferTexel g = buffer[x, y];
        if (!g.Hit) return false;
        bool sameGroupAll = true;
        foreach ((int dx, int dy) in N4)
        {
            GBufferTexel nb = buffer[x + dx, y + dy];
            if (!nb.Hit || nb.Material != g.Material || nb.GroupId != g.GroupId) sameGroupAll = false;
        }
        bool foregroundSeam = false, closerNonSkinSeam = false;
        foreach ((int dx, int dy) in N8)
        {
            GBufferTexel nb = buffer[x + dx, y + dy];
            if (!nb.Hit || MathF.Abs(nb.Depth - g.Depth) > pixelWorldSize * 1.4f) foregroundSeam = true;
            if (nb.Hit && nb.Material != MaterialSlot.Skin && g.Depth - nb.Depth > pixelWorldSize * 0.9f) closerNonSkinSeam = true;
        }
        return pre.Material == MaterialSlot.Skin ? !closerNonSkinSeam
            : pre.Material is MaterialSlot.Cloth or MaterialSlot.Hair ? !foregroundSeam && pre.Tone >= 1
            : !foregroundSeam && sameGroupAll && pre.Tone >= 2 && MathF.Abs(g.Normal.Z) > 0.85f;
    }

    private static void CleanSkinPinholesAndSpecks(GBuffer buffer, ToneMap tones)
    {
        for (int y = 1; y < tones.Height - 1; y++)
        {
            for (int x = 1; x < tones.Width - 1; x++)
            {
                ToneTexel t = tones[x, y];
                if (!buffer[x, y].Hit || t.Kind is ToneKind.Empty or ToneKind.Outline)
                {
                    if (TryAverageSkinNeighbours(tones, x, y, minTone: 0, minCount: 6, out int avg))
                    {
                        tones[x, y] = new ToneTexel(ToneKind.Surface, MaterialSlot.Skin, avg);
                    }
                }
                else if (t.Material == MaterialSlot.Skin && t.Kind == ToneKind.Surface && t.Tone == 0
                    && TryAverageSkinNeighbours(tones, x, y, minTone: 1, minCount: 5, out int avg))
                {
                    tones[x, y] = t with { Tone = avg };
                }
            }
        }
    }

    private static bool TryAverageSkinNeighbours(ToneMap tones, int x, int y, int minTone, int minCount, out int avg)
    {
        int count = 0, sum = 0;
        foreach ((int dx, int dy) in N8)
        {
            ToneTexel nt = tones[x + dx, y + dy];
            if (nt.Material == MaterialSlot.Skin && IsLitSurface(nt.Kind) && nt.Tone >= minTone)
            {
                count++;
                sum += nt.Tone;
            }
        }
        avg = count >= minCount ? (int)MathF.Round((float)sum / count) : 0;
        return count >= minCount;
    }

    private static void CleanIsolatedInnerLinePepper(GBuffer buffer, ToneMap tones, ToneMap preEdge, float pixelWorldSize)
    {
        ToneMap snap = tones.Clone();
        for (int y = 1; y < tones.Height - 1; y++)
        {
            for (int x = 1; x < tones.Width - 1; x++)
            {
                if (snap[x, y].Kind != ToneKind.InnerLine) continue;
                ToneTexel pre = preEdge[x, y];
                GBufferTexel g = buffer[x, y];
                if (!g.Hit || !IsLitSurface(pre.Kind)) continue;
                if (IsIsolatedInnerLine(buffer, snap, x, y, pre.Material, g.Depth, pixelWorldSize))
                {
                    tones[x, y] = pre with { Kind = ToneKind.Surface };
                }
            }
        }
    }

    private static bool IsIsolatedInnerLine(GBuffer buffer, ToneMap snap, int x, int y, MaterialSlot mat, float depth, float pixelWorldSize)
    {
        int lineN = 0, sameSurf = 0;
        float maxDiff = 0f;
        foreach ((int dx, int dy) in N8)
        {
            ToneTexel nt = snap[x + dx, y + dy];
            if (nt.Kind is ToneKind.InnerLine or ToneKind.Outline) lineN++;
            if (IsLitSurface(nt.Kind) && nt.Material == mat)
            {
                sameSurf++;
                maxDiff = MathF.Max(maxDiff, MathF.Abs(buffer[x + dx, y + dy].Depth - depth));
            }
        }
        return lineN == 0 && sameSurf >= 7 && maxDiff < pixelWorldSize * 1.4f;
    }

    private static void AbsorbIsolatedBleedsAndSpecks(GBuffer buffer, ToneMap tones, ScenePalette palette, float pixelWorldSize)
    {
        ToneMap snap = tones.Clone();
        for (int y = 1; y < tones.Height - 1; y++)
        {
            for (int x = 1; x < tones.Width - 1; x++)
            {
                ToneTexel t = snap[x, y];
                if (!IsLitSurface(t.Kind) || t.Material is MaterialSlot.Skin or MaterialSlot.Abyss || palette[t.Material].Emissive) continue;
                tones[x, y] = EvaluateSinglePixelClean(buffer, snap, x, y, t, pixelWorldSize);
            }
        }
    }

    private static ToneTexel EvaluateSinglePixelClean(GBuffer buffer, ToneMap snap, int x, int y, ToneTexel t, float pixelWorldSize)
    {
        GBufferTexel g = buffer[x, y];
        int same = 0, bestCount = 0, sameMat = 0, sameDiff = 0, diffSum = 0;
        MaterialSlot bestMat = t.Material;
        int bestTone = t.Tone;
        foreach ((int dx, int dy) in N8)
        {
            GBufferTexel ng = buffer[x + dx, y + dy];
            ToneTexel nt = snap[x + dx, y + dy];
            if (ng.Hit && ng.Material == g.Material && ng.GroupId == g.GroupId) same++;
            if (!IsLitSurface(nt.Kind)) continue;
            if (nt.Material == t.Material)
            {
                sameMat++;
                if (nt.Tone != t.Tone) { sameDiff++; diffSum += nt.Tone; }
            }
            else if (ng.Hit && MathF.Abs(ng.Depth - g.Depth) < pixelWorldSize * 1.8f)
            {
                int cnt = CountNeighbourMaterial(snap, x, y, nt.Material);
                if (cnt > bestCount) { bestCount = cnt; bestMat = nt.Material; bestTone = nt.Tone; }
            }
        }
        if (same <= 1 && bestCount >= 6) return new ToneTexel(ToneKind.Surface, bestMat, bestTone);
        if (t.Kind == ToneKind.Surface && sameMat >= 6 && sameDiff >= 6)
        {
            return t with { Tone = (int)MathF.Round((float)diffSum / sameDiff) };
        }
        return t;
    }

    private static int CountNeighbourMaterial(ToneMap snap, int x, int y, MaterialSlot mat)
    {
        int cnt = 0;
        foreach ((int ex, int ey) in N8)
        {
            ToneTexel et = snap[x + ex, y + ey];
            if (IsLitSurface(et.Kind) && et.Material == mat) cnt++;
        }
        return cnt;
    }

    private static void AbsorbCoplanarTwoPixelBleeds(GBuffer buffer, ToneMap tones, ScenePalette palette, float pixelWorldSize)
    {
        ToneMap snap = tones.Clone();
        for (int y = 1; y < tones.Height - 2; y++)
        {
            for (int x = 1; x < tones.Width - 2; x++)
            {
                ToneTexel t0 = snap[x, y];
                GBufferTexel g0 = buffer[x, y];
                if (!g0.Hit || !IsLitSurface(t0.Kind) || t0.Material is MaterialSlot.Skin or MaterialSlot.Abyss || palette[t0.Material].Emissive) continue;
                foreach ((int px, int py) in Pairs)
                {
                    TryAbsorbPair(buffer, snap, tones, x, y, px, py, g0, pixelWorldSize);
                }
            }
        }
    }

    private static void TryAbsorbPair(GBuffer buffer, ToneMap snap, ToneMap tones, int x, int y, int px, int py, GBufferTexel g0, float pixelWorldSize)
    {
        int nx = x + px, ny = y + py;
        GBufferTexel g1 = buffer[nx, ny];
        if (!g1.Hit || !IsLitSurface(snap[nx, ny].Kind) || g1.Material != g0.Material || g1.GroupId != g0.GroupId) return;
        MaterialSlot cand = MaterialSlot.None;
        int matchCount = 0, toneSum = 0;
        for (int oy = -1; oy <= 1 + py; oy++)
        {
            for (int ox = -1; ox <= 1 + px; ox++)
            {
                int qx = x + ox, qy = y + oy;
                if ((qx == x && qy == y) || (qx == nx && qy == ny)) continue;
                if (qx < 0 || qy < 0 || qx >= tones.Width || qy >= tones.Height) return;
                GBufferTexel qg = buffer[qx, qy];
                if (qg.Hit && qg.Material == g0.Material && qg.GroupId == g0.GroupId) return;
                ToneTexel qt = snap[qx, qy];
                if (!IsLitSurface(qt.Kind) || !qg.Hit || MathF.Abs(qg.Depth - g0.Depth) >= pixelWorldSize * 1.8f) continue;
                if (cand == MaterialSlot.None) cand = qt.Material;
                if (qt.Material == cand) { matchCount++; toneSum += qt.Tone; }
            }
        }
        if (cand == MaterialSlot.None || matchCount < 9) return;
        var replacement = new ToneTexel(ToneKind.Surface, cand, (int)MathF.Round((float)toneSum / matchCount));
        tones[x, y] = replacement;
        tones[nx, ny] = replacement;
    }

    private static void SmoothIsolatedToneSpecks(ToneMap tones, ScenePalette palette)
    {
        ToneMap snap = tones.Clone();
        for (int y = 1; y < tones.Height - 1; y++)
        {
            for (int x = 1; x < tones.Width - 1; x++)
            {
                ToneTexel t = snap[x, y];
                if (t.Kind != ToneKind.Surface || t.Material is MaterialSlot.Skin or MaterialSlot.Abyss || palette[t.Material].Emissive) continue;
                int sameExact = 0, sameMat = 0, toneSum = 0;
                foreach ((int dx, int dy) in N8)
                {
                    ToneTexel nt = snap[x + dx, y + dy];
                    if (nt.Kind == ToneKind.Surface && nt.Material == t.Material)
                    {
                        sameMat++;
                        toneSum += nt.Tone;
                        if (nt.Tone == t.Tone) sameExact++;
                    }
                }
                if (sameExact == 0 && sameMat >= 5)
                {
                    tones[x, y] = t with { Tone = (int)MathF.Round((float)toneSum / sameMat) };
                }
            }
        }
    }
}
