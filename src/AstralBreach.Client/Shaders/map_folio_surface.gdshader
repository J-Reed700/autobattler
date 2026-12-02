shader_type canvas_item;

// Procedural deckled-edge expedition atlas parchment with organic foxing, laid paper grain,
// subtle tri-fold creases, perimeter aging, faint celestial coordinate grid, and cast shadow.
uniform vec4 paper_light : source_color = vec4(0.84, 0.77, 0.62, 1.0);
uniform vec4 paper_dark : source_color = vec4(0.67, 0.57, 0.41, 1.0);
uniform vec4 edge_tint : source_color = vec4(0.16, 0.14, 0.12, 1.0);
uniform vec4 ink_color : source_color = vec4(0.18, 0.14, 0.11, 1.0);
uniform float seed_offset : hint_range(0.0, 100.0) = 1.0;

float hash21(vec2 p) {
	p = fract(p * vec2(127.1, 311.7));
	p += dot(p, p + 34.23);
	return fract(p.x * p.y);
}

float value_noise(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	vec2 u = f * f * (3.0 - 2.0 * f);
	float a = hash21(i);
	float b = hash21(i + vec2(1.0, 0.0));
	float c = hash21(i + vec2(0.0, 1.0));
	float d = hash21(i + vec2(1.0, 1.0));
	return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float fbm(vec2 p) {
	float v = 0.0;
	float amp = 0.5;
	for (int i = 0; i < 4; i++) {
		v += amp * value_noise(p);
		p *= 2.07;
		amp *= 0.5;
	}
	return v;
}

float deckled_sdf(vec2 uv) {
	vec2 margin = vec2(0.018, 0.024);
	float edge_n = (value_noise(vec2(uv.y * 42.0 + seed_offset, uv.x * 19.0)) - 0.5) * 0.0042;
	float fine_n = (value_noise(vec2(uv.x * 86.0, uv.y * 74.0 + seed_offset * 3.1)) - 0.5) * 0.0022;
	vec2 d = max(margin - uv, uv - (vec2(1.0) - margin));
	return max(d.x, d.y) + edge_n + fine_n;
}

void fragment() {
	float sd = deckled_sdf(UV);
	float shadow_sd = deckled_sdf(UV - vec2(0.003, 0.009));
	float aa = max(fwidth(sd), 0.0018);

	float sheet_mask = 1.0 - smoothstep(-aa, aa, sd);
	float shadow_alpha = (1.0 - smoothstep(-0.004, 0.016, shadow_sd)) * (1.0 - sheet_mask) * 0.62;

	// Paper mottling, tea-stain foxing, and laid-paper fiber texture.
	vec2 scaled = UV * vec2(10.5, 6.6) + vec2(seed_offset * 0.73, seed_offset * 1.19);
	float mottle = fbm(scaled);
	float blotch = fbm(scaled * 0.45 + vec2(4.2, 8.7));
	float laid = (sin(UV.y * 560.0) * 0.5 + 0.5) * 0.028 + (value_noise(UV * vec2(260.0, 170.0)) - 0.5) * 0.045;

	vec3 base_paper = mix(paper_dark.rgb, paper_light.rgb, clamp(mottle * 0.78 + blotch * 0.28, 0.0, 1.0));
	base_paper += vec3(laid, laid * 0.92, laid * 0.80);

	// Subtle tri-fold atlas creases along UV.x = 0.333 and 0.667.
	float fold_l = exp(-pow((UV.x - 0.333) * 190.0, 2.0));
	float fold_r = exp(-pow((UV.x - 0.667) * 190.0, 2.0));
	float crease_sign_l = sign(UV.x - 0.333);
	float crease_sign_r = sign(UV.x - 0.667);
	base_paper += (fold_l * crease_sign_l + fold_r * crease_sign_r) * 0.026;
	base_paper -= (fold_l + fold_r) * 0.022;

	// Warm perimeter tea-stain & deckled burnt-sepia edge darkening.
	vec2 c = (UV - vec2(0.5)) * 2.0;
	float radial = clamp(length(vec2(c.x * 0.92, c.y * 1.06)), 0.0, 1.25);
	float tea_stain = smoothstep(0.42, 1.05, radial) * 0.36;
	base_paper = mix(base_paper, paper_dark.rgb * 0.76, tea_stain);

	float edge_burn = 1.0 - smoothstep(0.0, 0.022, -sd);
	base_paper = mix(base_paper, edge_tint.rgb, edge_burn * 0.52);

	// Faint cartographic meridian & parallel grid across the calm center.
	vec2 grid_uv = fract(UV * vec2(12.0, 8.0));
	float gx = 1.0 - smoothstep(0.0, 0.016, min(grid_uv.x, 1.0 - grid_uv.x));
	float gy = 1.0 - smoothstep(0.0, 0.016, min(grid_uv.y, 1.0 - grid_uv.y));
	float grid_line = max(gx, gy) * (1.0 - smoothstep(0.80, 1.04, radial));
	base_paper = mix(base_paper, ink_color.rgb, grid_line * 0.048);

	vec3 final_rgb = mix(vec3(0.02, 0.02, 0.03), base_paper, sheet_mask);
	float final_alpha = clamp(max(sheet_mask, shadow_alpha), 0.0, 1.0);
	COLOR = vec4(final_rgb, final_alpha);
}
