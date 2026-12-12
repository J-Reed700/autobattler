shader_type spatial;
render_mode unshaded, cull_disabled, depth_prepass_alpha;

uniform sampler2D portrait_tex : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
uniform vec4 rim_color : source_color = vec4(0.18, 0.85, 0.98, 1.0);
uniform vec4 inner_glow_color : source_color = vec4(0.18, 0.85, 0.98, 0.4);
uniform float hit_flash : hint_range(0.0, 1.0) = 0.0;
uniform vec3 hit_flash_color : source_color = vec3(1.0, 1.0, 1.0);
uniform float frozen_amount : hint_range(0.0, 1.0) = 0.0;
uniform float blight_amount : hint_range(0.0, 1.0) = 0.0;
uniform float burn_amount : hint_range(0.0, 1.0) = 0.0;
uniform float bleed_amount : hint_range(0.0, 1.0) = 0.0;
uniform float overload_amount : hint_range(0.0, 1.0) = 0.0;
uniform float tier_glow : hint_range(0.0, 1.0) = 0.0;
uniform float shield_amount : hint_range(0.0, 1.0) = 0.0;
uniform float is_commander : hint_range(0.0, 1.0) = 0.0;
uniform int frame_style = 0;
uniform vec4 frame_primary : source_color = vec4(1.0, 0.84, 0.32, 1.0);
uniform vec4 frame_secondary : source_color = vec4(1.0, 0.95, 0.72, 1.0);
uniform float set_resonance : hint_range(0.0, 1.0) = 0.0;
// Mirrors the sprite left to right: unit art faces left, and the player's units face right, toward the enemy.
uniform bool mirrored = false;

// 1 inside the portrait, 0 past its edge. Reads past the edge are masked rather than skipped: a texture read that some
// pixels of a 2x2 block skip has no defined mip level, and the GPU then picked a coarse one, whose edge texels had soaked
// up the art and drew stray lines down the side of the standee.
float insidePortrait(vec2 uv) {
	vec2 inside = step(vec2(0.0), uv) * step(uv, vec2(1.0));
	return inside.x * inside.y;
}

float sampleAlpha(vec2 uv) {
	return texture(portrait_tex, uv).a * insidePortrait(uv);
}

vec4 sampleTex(vec2 uv) {
	return texture(portrait_tex, uv) * insidePortrait(uv);
}

float maxNeighborAlpha(vec2 uv, vec2 radius) {
	float m = 0.0;
	m = max(m, sampleAlpha(uv + vec2( radius.x,  0.0)));
	m = max(m, sampleAlpha(uv + vec2(-radius.x,  0.0)));
	m = max(m, sampleAlpha(uv + vec2( 0.0,  radius.y)));
	m = max(m, sampleAlpha(uv + vec2( 0.0, -radius.y)));
	vec2 diag = radius * 0.70710678;
	m = max(m, sampleAlpha(uv + vec2( diag.x,  diag.y)));
	m = max(m, sampleAlpha(uv + vec2(-diag.x,  diag.y)));
	m = max(m, sampleAlpha(uv + vec2( diag.x, -diag.y)));
	m = max(m, sampleAlpha(uv + vec2(-diag.x, -diag.y)));
	return m;
}

float minNeighborAlpha(vec2 uv, vec2 radius) {
	float m = 1.0;
	m = min(m, sampleAlpha(uv + vec2( radius.x,  0.0)));
	m = min(m, sampleAlpha(uv + vec2(-radius.x,  0.0)));
	m = min(m, sampleAlpha(uv + vec2( 0.0,  radius.y)));
	m = min(m, sampleAlpha(uv + vec2( 0.0, -radius.y)));
	vec2 diag = radius * 0.70710678;
	m = min(m, sampleAlpha(uv + vec2( diag.x,  diag.y)));
	m = min(m, sampleAlpha(uv + vec2(-diag.x,  diag.y)));
	m = min(m, sampleAlpha(uv + vec2( diag.x, -diag.y)));
	m = min(m, sampleAlpha(uv + vec2(-diag.x, -diag.y)));
	return m;
}

float hash21(vec2 p) {
	p = fract(p * vec2(123.34, 456.21));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}

vec3 frameStyleColor(int style, vec2 uv, vec2 centered) {
	if (style == 1) {
		// BrassBevel: brushed metallic sweep between primary and secondary.
		float sweep = 0.5 + 0.5 * sin((uv.x * 0.9 + uv.y * 1.1) * 7.0 - TIME * 2.2);
		float top_lit = smoothstep(0.95, 0.05, uv.y) * 0.35;
		return mix(frame_primary.rgb, frame_secondary.rgb, clamp(sweep * 0.72 + top_lit, 0.0, 1.0));
	} else if (style == 2) {
		// PrismFoil: animated iridescent foil wave across primary, secondary, and spectral prism.
		float phase = uv.x * 7.5 + uv.y * 5.5 - TIME * 2.8;
		vec3 prism = 0.55 + 0.45 * cos(vec3(0.0, 2.094395, 4.18879) + phase);
		float t = 0.5 + 0.5 * sin(phase);
		vec3 base = mix(frame_primary.rgb, frame_secondary.rgb, t);
		return mix(base, prism, 0.42);
	} else if (style == 3) {
		// MoltenRim: surging upward forge heat veins and glowing ember core.
		float wave = 0.5 + 0.5 * sin(uv.y * 15.0 - TIME * 4.5 + sin(uv.x * 11.0) * 1.6);
		return mix(frame_primary.rgb, frame_secondary.rgb, pow(wave, 1.4));
	} else if (style == 4) {
		// LunarRim: twin-phase solstice sweep around the frame perimeter.
		float ang = atan(centered.y, centered.x);
		float phase = 0.5 + 0.5 * cos(ang * 2.0 - TIME * 1.8);
		return mix(frame_primary.rgb, frame_secondary.rgb, phase);
	} else if (style == 5) {
		// HazardRim: crisp scrolling 45-degree track stripes.
		float band = fract((uv.x + uv.y) * 8.5 - TIME * 1.6);
		float stripe = smoothstep(0.44, 0.52, band) * (1.0 - smoothstep(0.88, 0.96, band));
		return mix(frame_primary.rgb, frame_secondary.rgb, stripe);
	} else {
		// JadeRim: clockwork radial notches with a rotating chronometer sweep.
		float ang = atan(centered.y, centered.x);
		float notch = step(0.0, sin(ang * 12.0));
		float hand = pow(max(0.0, cos(ang - TIME * 2.4)), 6.0);
		return mix(frame_primary.rgb, frame_secondary.rgb, clamp(notch * 0.45 + hand * 0.85, 0.0, 1.0));
	}
}

void fragment() {
	vec2 p_uv = (UV - 0.5) / 0.96 + 0.5;
	if (mirrored) {
		p_uv.x = 1.0 - p_uv.x;
	}

	vec2 texel = 1.0 / vec2(textureSize(portrait_tex, 0));
	vec4 tex = sampleTex(p_uv);

	float near_a = maxNeighborAlpha(p_uv, texel * 1.8);
	float frame_reach = frame_style > 0 ? mix(3.8, 5.0, set_resonance) : 3.0;
	float outer_a = maxNeighborAlpha(p_uv, texel * frame_reach);
	float shield_outer_a = (frame_style > 0 && shield_amount > 0.001)
		? maxNeighborAlpha(p_uv, texel * (frame_reach + 1.5))
		: 0.0;
	float inner_edge = clamp(1.0 - minNeighborAlpha(p_uv, texel * 2.6), 0.0, 1.0);

	float foil_active = max(tier_glow, is_commander > 0.5 ? 0.75 : 0.0);
	vec2 centered = UV - 0.5;

	vec3 out_rgb = vec3(0.0);
	float out_alpha = 0.0;

	if (tex.a > 0.25) {
		// Keep true pixel-art colors with subtle top-lit grounding toward the feet.
		vec3 base_col = tex.rgb * mix(0.88, 1.05, 1.0 - UV.y);

		// Subtle faction contour catch-light along the inner edge of the silhouette.
		base_col = mix(base_col, rim_color.rgb, inner_edge * inner_glow_color.a * 0.22);

		if (frozen_amount > 0.001) {
			vec3 frost_col = vec3(0.56, 0.88, 1.0);
			float frost_mix = frozen_amount * (0.28 + 0.42 * inner_edge);
			base_col = mix(base_col, frost_col, clamp(frost_mix, 0.0, 0.78));
		}

		if (blight_amount > 0.001) {
			float pulse = 0.75 + 0.25 * sin(TIME * 4.2 + UV.y * 8.0);
			vec3 venom_col = vec3(0.24, 0.94, 0.34);
			base_col = mix(base_col, venom_col, clamp(blight_amount * inner_edge * pulse * 0.72, 0.0, 0.75));
		}

		if (burn_amount > 0.001) {
			float wave = 0.65 + 0.35 * sin(TIME * 10.0 - UV.y * 16.0);
			vec3 ember_col = mix(vec3(1.0, 0.42, 0.10), vec3(1.0, 0.82, 0.28), wave);
			float b_mix = burn_amount * (0.25 + 0.65 * inner_edge) * wave;
			base_col = mix(base_col, ember_col, clamp(b_mix, 0.0, 0.78));
		}

		if (bleed_amount > 0.001) {
			float pulse = 0.68 + 0.32 * pow(max(0.0, sin(TIME * 5.2)), 2.0);
			vec3 bleed_col = vec3(0.96, 0.16, 0.30);
			base_col = mix(base_col, bleed_col, clamp(bleed_amount * inner_edge * pulse * 0.75, 0.0, 0.78));
		}

		if (overload_amount > 0.001) {
			float crackle = 0.5 + 0.5 * sin(TIME * 22.0 + UV.y * 28.0 + hash21(floor(UV * 24.0)) * 6.28);
			vec3 over_col = mix(vec3(0.76, 0.38, 1.0), vec3(0.36, 0.94, 1.0), crackle);
			base_col = mix(base_col, over_col, clamp(overload_amount * (0.20 + 0.65 * inner_edge), 0.0, 0.82));
		}

		if (shield_amount > 0.001) {
			float wave = 0.78 + 0.22 * sin(TIME * 5.0 - atan(centered.y, centered.x) * 4.0);
			vec3 shield_col = vec3(0.24, 0.92, 1.0);
			base_col = mix(base_col, shield_col, clamp(shield_amount * inner_edge * wave * 0.82, 0.0, 0.86));
		}

		if (foil_active > 0.001) {
			float luma = dot(tex.rgb, vec3(0.299, 0.587, 0.114));
			float diag = (UV.x * 1.25 + UV.y * 0.95) * 8.5 - TIME * 2.4;
			float shimmer = pow(max(0.0, sin(diag)), 6.0) * smoothstep(0.42, 0.88, luma);
			vec3 foil_col = frame_style > 0 ? frameStyleColor(frame_style, UV, centered) : vec3(1.0, 0.84, 0.32);
			float edge_w = frame_style > 0 ? 0.28 : 0.22;
			float max_w = frame_style > 0 ? 0.58 : 0.55;
			base_col = mix(base_col, foil_col, clamp(foil_active * (shimmer * 0.42 + inner_edge * edge_w), 0.0, max_w));
		}

		out_rgb = mix(base_col, hit_flash_color * 1.45, hit_flash);
		out_alpha = clamp(tex.a * 1.15, 0.0, 1.0);
	} else {
		float ink_mask = smoothstep(0.18, 0.55, near_a);
		float halo_mask = smoothstep(0.16, 0.60, outer_a) * (1.0 - ink_mask);

		vec3 ink_col = vec3(0.025, 0.035, 0.06);
		vec3 halo_col = rim_color.rgb;
		float halo_alpha = 0.36;

		if (frame_style > 0) {
			float res_hdr = 1.42 + 0.38 * set_resonance;
			halo_col = frameStyleColor(frame_style, UV, centered) * res_hdr;
			halo_alpha = max(halo_alpha, 0.84);
			if (overload_amount > 0.001) {
				halo_col = mix(halo_col, vec3(0.76, 0.42, 1.0) * 1.35, 0.45 * overload_amount);
			}
			if (shield_amount > 0.001) {
				float outer_shield_ring = smoothstep(0.12, 0.48, shield_outer_a) * (1.0 - smoothstep(0.32, 0.72, outer_a));
				halo_mask = max(halo_mask, outer_shield_ring * (1.0 - ink_mask));
				halo_col = mix(halo_col, vec3(0.24, 0.92, 1.0) * 1.45, clamp(outer_shield_ring * 1.35 * shield_amount, 0.0, 0.95));
				halo_alpha = max(halo_alpha, 0.86 * shield_amount);
			}
		} else if (shield_amount > 0.001) {
			halo_col = mix(halo_col, vec3(0.24, 0.92, 1.0), 0.78);
			halo_alpha = max(halo_alpha, 0.72 * shield_amount);
		} else if (overload_amount > 0.001) {
			halo_col = vec3(0.76, 0.42, 1.0);
			halo_alpha = max(halo_alpha, 0.75 * overload_amount);
		} else if (foil_active > 0.001) {
			halo_col = mix(halo_col, vec3(1.0, 0.82, 0.30), 0.55);
			halo_alpha = max(halo_alpha, 0.62);
		}

		float total_a = max(ink_mask * 0.94, halo_mask * halo_alpha);
		vec3 border_col = mix(halo_col, ink_col, clamp(ink_mask * 1.3, 0.0, 1.0));
		out_rgb = mix(border_col, hit_flash_color * 1.35, hit_flash);
		out_alpha = total_a < 0.02 ? 0.0 : total_a;
	}

	ALBEDO = out_rgb;
	ALPHA = out_alpha;
}
