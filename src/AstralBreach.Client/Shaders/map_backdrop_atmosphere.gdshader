shader_type canvas_item;

// Atmospheric vignette + pinpoint celestial star-dust over the painted Act Star-Chart backdrop.
// Keeps the painted nebula atmospheric while ensuring crisp contrast for star-lanes and medallions.
uniform vec4 tint_color : source_color = vec4(0.05, 0.08, 0.14, 1.0);
uniform float center_dim : hint_range(0.0, 0.8) = 0.54;
uniform float edge_dim : hint_range(0.0, 1.0) = 0.88;
uniform float vignette_power : hint_range(0.5, 4.0) = 1.55;

float star_hash(vec2 p) {
	p = fract(p * vec2(123.34, 456.21));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}

void fragment() {
	vec2 centered = UV - vec2(0.5, 0.5);
	float radial = length(vec2(centered.x * 1.12, centered.y * 1.40));
	float vig = pow(clamp(radial * 1.24, 0.0, 1.0), vignette_power);

	float top_rail = smoothstep(0.14, 0.0, UV.y) * 0.26;
	float bottom_rail = smoothstep(0.84, 1.0, UV.y) * 0.30;
	float darkness = clamp(mix(center_dim, edge_dim, vig) + top_rail + bottom_rail, 0.0, 0.92);

	// Sub-pixel pinpoint twinkling stars inside scattered grid cells (zero blocky rectangles).
	vec2 scaled = UV * vec2(128.0, 72.0);
	vec2 cell = floor(scaled);
	vec2 local = fract(scaled) - vec2(0.5);
	float rnd = star_hash(cell);
	float jitter_x = (star_hash(cell + vec2(7.1, 3.3)) - 0.5) * 0.45;
	float jitter_y = (star_hash(cell + vec2(2.7, 9.5)) - 0.5) * 0.45;
	float dist = length(local - vec2(jitter_x, jitter_y));
	float pinpoint = smoothstep(0.14, 0.02, dist);
	float twinkle = 0.45 + 0.55 * sin(TIME * (1.1 + rnd * 2.2) + rnd * 6.2831);
	float dust = step(0.965, rnd) * pinpoint * twinkle * 0.42;

	vec3 base_rgb = mix(vec3(0.022, 0.028, 0.042), tint_color.rgb, 0.32);
	vec3 out_rgb = base_rgb + vec3(0.82, 0.89, 1.0) * dust;
	COLOR = vec4(out_rgb, darkness);
}
