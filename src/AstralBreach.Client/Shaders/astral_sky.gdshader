shader_type spatial;
render_mode unshaded, cull_disabled;

uniform float drift_speed : hint_range(0.0, 0.5) = 0.025;
uniform float nebula_intensity : hint_range(0.0, 2.0) = 0.90;
uniform float star_density : hint_range(0.0, 2.0) = 1.0;
uniform float uv_scale : hint_range(0.5, 16.0) = 3.8;
uniform vec3 palette_indigo : source_color = vec3(0.055, 0.075, 0.195);
uniform vec3 palette_violet : source_color = vec3(0.240, 0.105, 0.420);
uniform vec3 palette_cyan : source_color = vec3(0.095, 0.440, 0.660);

float hash21(vec2 p) {
	p = fract(p * vec2(127.1, 311.7));
	p += dot(p, p + 34.45);
	return fract(p.x * p.y);
}

vec2 hash22(vec2 p) {
	vec3 a = fract(p.xyx * vec3(123.34, 234.34, 345.65));
	a += dot(a, a + 34.45);
	return fract(vec2(a.x * a.y, a.y * a.z));
}

float valueNoise(vec2 p) {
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
	float value = 0.0;
	float amp = 0.5;
	mat2 rot = mat2(vec2(0.80, -0.60), vec2(0.60, 0.80));
	for (int i = 0; i < 4; i++) {
		value += amp * valueNoise(p);
		p = rot * p * 2.04 + vec2(17.3, 9.2);
		amp *= 0.5;
	}
	return value;
}

vec3 starLayer(vec2 p, float scale, float threshold, float t) {
	vec2 gp = p * scale;
	vec2 cell = floor(gp);
	vec2 local = fract(gp) - 0.5;
	vec2 rnd = hash22(cell);

	float spawn = smoothstep(threshold, 1.0, rnd.x);
	vec2 offset = (rnd - 0.5) * 0.65;
	float dist = length(local - offset);
	float size = mix(0.035, 0.095, fract(rnd.y * 13.7));
	float core = smoothstep(size, 0.0, dist);
	float halo = smoothstep(size * 3.2, 0.0, dist) * 0.35;

	float twinkle = 0.55 + 0.45 * sin(t * (1.8 + rnd.y * 3.2) + rnd.x * 62.83);
	vec3 tint = mix(vec3(0.75, 0.88, 1.0), vec3(0.62, 0.46, 1.0), step(0.65, rnd.y));
	tint = mix(tint, vec3(0.28, 0.92, 1.0), step(0.86, rnd.y));

	return tint * (core + halo) * spawn * twinkle;
}

void fragment() {
	float t = TIME * drift_speed;
	vec2 p = (UV - 0.5) * uv_scale;

	// Domain-warped FBM for slow-moving astral nebula currents & rift veins.
	vec2 warp_q = vec2(
		fbm(p + vec2(t * 0.7, -t * 0.4)),
		fbm(p + vec2(-t * 0.5, t * 0.6) + vec2(5.2, 1.3))
	);
	vec2 warp_r = vec2(
		fbm(p + 2.2 * warp_q + vec2(1.7, 9.2) + t * 0.35),
		fbm(p + 2.2 * warp_q + vec2(8.3, 2.8) - t * 0.30)
	);

	float cloud = fbm(p + 1.8 * warp_r);
	float vein_src = fbm(p * 1.45 + 2.4 * warp_r - vec2(t * 0.25, 0.0));
	float rift_vein = pow(clamp(1.0 - abs(vein_src * 2.0 - 1.0), 0.0, 1.0), 3.4);

	// Act-themeable cosmic void palette (defaults to Act 1: deep indigo -> astral violet -> cyan rift).
	vec3 void_base = vec3(0.020, 0.025, 0.052);
	vec3 nebula_col = mix(void_base, palette_indigo, smoothstep(0.20, 0.72, cloud));
	nebula_col = mix(nebula_col, palette_violet, smoothstep(0.42, 0.88, warp_r.x) * 0.68);
	nebula_col += palette_cyan * rift_vein * (0.48 + 0.35 * warp_q.y);
	nebula_col = mix(void_base, nebula_col, nebula_intensity);

	// Soft abyss vignette toward plane edges.
	float edge_dist = length(UV - 0.5) * 1.414;
	float abyss_fade = 1.0 - smoothstep(0.45, 1.05, edge_dist) * 0.55;
	nebula_col *= abyss_fade;

	// Multi-depth twinkling starfield.
	float star_thresh_far = clamp(0.84 - 0.12 * (star_density - 1.0), 0.55, 0.96);
	float star_thresh_near = clamp(0.91 - 0.08 * (star_density - 1.0), 0.68, 0.98);
	vec3 stars = vec3(0.0);
	if (star_density > 0.001) {
		stars += starLayer(UV + vec2(t * 0.015, t * 0.008), 26.0, star_thresh_far, TIME) * 0.65;
		stars += starLayer(UV + vec2(-t * 0.022, t * 0.012), 13.0, star_thresh_near, TIME) * 1.10;
		stars *= clamp(star_density, 0.0, 1.6) * abyss_fade;
	}

	ALBEDO = nebula_col + stars;
}
