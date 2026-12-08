shader_type canvas_item;

// Dual-tone shader medallion badge rendering primary + secondary cosmetic colors,
// slot-specific geometric motif (0=Crown, 1=Aura, 2=Frame, 3=Mantle), style variant (0..5),
// and Rare/Mythic holographic sheen.
uniform vec4 primary_color : source_color = vec4(0.824, 0.651, 0.353, 1.0);
uniform vec4 secondary_color : source_color = vec4(0.435, 0.675, 0.812, 1.0);
uniform int slot_kind : hint_range(0, 3) = 0;
uniform int style_variant : hint_range(0, 5) = 0;
uniform float rarity_boost : hint_range(0.0, 1.0) = 0.0;
uniform float is_locked : hint_range(0.0, 1.0) = 0.0;
uniform float is_worn : hint_range(0.0, 1.0) = 0.0;

float sd_octagon(vec2 p, float r) {
	const vec3 k = vec3(-0.9238795325, 0.3826834323, 0.4142135623);
	p = abs(p);
	p -= 2.0 * min(dot(vec2(k.x, k.y), p), 0.0) * vec2(k.x, k.y);
	p -= 2.0 * min(dot(vec2(-k.x, k.y), p), 0.0) * vec2(-k.x, k.y);
	p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
	return length(p) * sign(p.y);
}

float sd_box(vec2 p, vec2 b) {
	vec2 d = abs(p) - b;
	return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float sd_segment(vec2 p, vec2 a, vec2 b) {
	vec2 pa = p - a;
	vec2 ba = b - a;
	float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
	return length(pa - ba * h);
}

float crown_motif(vec2 p, float v) {
	float base_bar = sd_box(p - vec2(0.0, 0.24), vec2(0.36 + v * 0.02, 0.07));
	float center_spire = sd_segment(p, vec2(0.0, 0.20), vec2(0.0, -0.36 - v * 0.02)) - 0.055;
	float splay = 0.24 + v * 0.025;
	float left_spire = sd_segment(p, vec2(-0.26, 0.20), vec2(-splay, -0.22)) - 0.048;
	float right_spire = sd_segment(p, vec2(0.26, 0.20), vec2(splay, -0.22)) - 0.048;
	float jewel = length(p - vec2(0.0, -0.38)) - 0.065;
	return min(min(base_bar, center_spire), min(min(left_spire, right_spire), jewel));
}

float aura_motif(vec2 p, float v) {
	float r1 = abs(length(p) - (0.34 + v * 0.012)) - 0.045;
	float r2 = abs(length(p) - 0.17) - 0.036;
	float rot = v * 0.5236;
	vec2 rp = vec2(p.x * cos(rot) - p.y * sin(rot), p.x * sin(rot) + p.y * cos(rot));
	float pip_top = length(abs(rp) - vec2(0.0, 0.36)) - 0.065;
	float pip_side = length(abs(rp) - vec2(0.36, 0.0)) - 0.055;
	return min(min(r1, r2), min(pip_top, pip_side));
}

float frame_motif(vec2 p, float v) {
	float outer = abs(sd_box(p, vec2(0.35, 0.35))) - 0.05;
	float angle = 0.7854 + v * 0.08;
	vec2 dp = vec2(p.x * cos(angle) - p.y * sin(angle), p.x * sin(angle) + p.y * cos(angle));
	float inner = abs(sd_box(dp, vec2(0.20, 0.20))) - 0.04;
	float corner = length(abs(p) - vec2(0.34, 0.34)) - 0.055;
	return min(min(outer, inner), corner);
}

float mantle_motif(vec2 p, float v) {
	float flare = 0.34 + v * 0.025;
	float lw_outer = sd_segment(p, vec2(-0.06, 0.22), vec2(-flare, -0.26)) - 0.055;
	float rw_outer = sd_segment(p, vec2(0.06, 0.22), vec2(flare, -0.26)) - 0.055;
	float lw_inner = sd_segment(p, vec2(-0.08, 0.04), vec2(-flare * 0.72, -0.32)) - 0.042;
	float rw_inner = sd_segment(p, vec2(0.08, 0.04), vec2(flare * 0.72, -0.32)) - 0.042;
	float clasp = length(p - vec2(0.0, 0.20)) - 0.085;
	return min(min(min(lw_outer, rw_outer), min(lw_inner, rw_inner)), clasp);
}

void fragment() {
	vec2 p = (UV - vec2(0.5)) * 2.0;
	float sd = sd_octagon(p, 0.88);
	float aa = max(fwidth(sd), 0.015);
	float mask = 1.0 - smoothstep(-aa, aa, sd);

	float tone_split = clamp((p.x * 0.55 - p.y * 0.55) * 0.5 + 0.5, 0.0, 1.0);
	vec3 dual_tone = mix(primary_color.rgb, secondary_color.rgb, tone_split);

	float bevel = clamp((-p.x * 0.65 - p.y * 0.75) * 0.5 + 0.5, 0.0, 1.0);
	vec3 rim_rgb = mix(dual_tone * 0.72, mix(dual_tone, vec3(1.0, 0.96, 0.88), 0.38), bevel);
	vec3 bg_rgb = mix(vec3(0.042, 0.048, 0.066), dual_tone * 0.14, 0.45);

	float rim_inner = 1.0 - smoothstep(-aa, aa, sd + 0.13);
	float rim_band = clamp(mask - rim_inner, 0.0, 1.0);
	vec3 rgb = mix(bg_rgb, rim_rgb, rim_band);

	float v = float(style_variant);
	float motif_sd = 1.0;
	if (slot_kind == 0) {
		motif_sd = crown_motif(p, v);
	} else if (slot_kind == 1) {
		motif_sd = aura_motif(p, v);
	} else if (slot_kind == 2) {
		motif_sd = frame_motif(p, v);
	} else {
		motif_sd = mantle_motif(p, v);
	}

	float motif_alpha = 1.0 - smoothstep(-aa, aa, motif_sd);
	vec3 motif_col = mix(secondary_color.rgb, primary_color.rgb, clamp(0.5 - p.y * 0.6, 0.0, 1.0));
	motif_col = mix(motif_col, vec3(1.0, 0.97, 0.90), 0.18 + rarity_boost * 0.18);
	rgb = mix(rgb, motif_col, motif_alpha);

	// Rare & Mythic animated specular sheen.
	float sweep_pos = fract(TIME * 0.38) * 3.0 - 1.5;
	float sweep_band = exp(-pow((p.x + p.y - sweep_pos) * 3.2, 2.0));
	rgb += mix(primary_color.rgb, vec3(1.0), 0.55) * sweep_band * rarity_boost * 0.38;

	// Worn inner highlight halo.
	float worn_ring = clamp((1.0 - smoothstep(-aa, aa, sd + 0.16)) - (1.0 - smoothstep(-aa, aa, sd + 0.22)), 0.0, 1.0);
	rgb = mix(rgb, vec3(0.95, 0.84, 0.56), worn_ring * is_worn * 0.72);

	// Locked desaturation while keeping dual-tone preview legible.
	float luma = dot(rgb, vec3(0.299, 0.587, 0.114));
	rgb = mix(rgb, mix(vec3(luma * 0.72), rgb * 0.65, 0.40), is_locked);

	COLOR = vec4(rgb, mask * COLOR.a);
}
