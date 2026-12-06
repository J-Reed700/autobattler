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
// Mirrors the sprite left to right: unit art faces left, and the player's units face right, toward the enemy.
uniform bool mirrored = false;

float sampleAlpha(vec2 uv) {
	if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) {
		return 0.0;
	}
	return texture(portrait_tex, uv).a;
}

vec4 sampleTex(vec2 uv) {
	if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) {
		return vec4(0.0);
	}
	return texture(portrait_tex, uv);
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

void fragment() {
	vec2 p_uv = (UV - 0.5) / 0.96 + 0.5;
	if (mirrored) {
		p_uv.x = 1.0 - p_uv.x;
	}

	vec2 texel = 1.0 / vec2(textureSize(portrait_tex, 0));
	vec4 tex = sampleTex(p_uv);

	float near_a = maxNeighborAlpha(p_uv, texel * 1.8);
	float outer_a = maxNeighborAlpha(p_uv, texel * 3.0);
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
			vec3 gold_col = vec3(1.0, 0.84, 0.32);
			base_col = mix(base_col, gold_col, clamp(foil_active * (shimmer * 0.42 + inner_edge * 0.22), 0.0, 0.55));
		}

		out_rgb = mix(base_col, hit_flash_color * 1.45, hit_flash);
		out_alpha = clamp(tex.a * 1.15, 0.0, 1.0);
	} else {
		float ink_mask = smoothstep(0.18, 0.55, near_a);
		float halo_mask = smoothstep(0.16, 0.60, outer_a) * (1.0 - ink_mask);

		vec3 ink_col = vec3(0.025, 0.035, 0.06);
		vec3 halo_col = rim_color.rgb;
		float halo_alpha = 0.36;

		if (shield_amount > 0.001) {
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
