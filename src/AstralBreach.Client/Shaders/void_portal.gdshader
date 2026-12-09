shader_type canvas_item;

// Swirling Lovecraftian dimensional rift vortex for the Act 4 -> Act 5 Void Portal transition:
// domain-warped black-violet event horizon, electric magenta & ultraviolet energy tendrils,
// luminous cyan-amethyst singularity ring, and gravitational starlight lensing.
uniform float intensity : hint_range(0.0, 2.0) = 1.0;
uniform float speed : hint_range(0.1, 3.0) = 0.85;
uniform vec3 color_abyss : source_color = vec3(0.02, 0.008, 0.06);
uniform vec3 color_ultraviolet : source_color = vec3(0.46, 0.10, 0.88);
uniform vec3 color_magenta : source_color = vec3(0.94, 0.16, 0.80);
uniform vec3 color_singularity : source_color = vec3(0.32, 0.92, 1.00);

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
	mat2 rot = mat2(vec2(0.80, -0.60), vec2(0.60, 0.80));
	for (int i = 0; i < 4; i++) {
		v += amp * value_noise(p);
		p = rot * p * 2.08 + vec2(3.7, 1.9);
		amp *= 0.5;
	}
	return v;
}

void fragment() {
	float t = TIME * speed;
	// Elliptical coordinates centered on the portal rift banner.
	vec2 p = (UV - vec2(0.5)) * vec2(2.6, 2.0);
	float r = length(p);
	float angle = atan(p.y, p.x);

	// Gravitational swirl pulls angles tighter near the event horizon.
	float swirl = angle + (2.35 / (r + 0.34)) - t * 1.15;
	vec2 polar_uv = vec2(cos(swirl), sin(swirl)) * (r * 2.2);

	// Two-stage domain-warped eldritch nebula tendrils.
	float warp_a = fbm(polar_uv + vec2(t * 0.45, -t * 0.32));
	float warp_b = fbm(polar_uv * 1.65 + vec2(warp_a * 2.4 - t * 0.6, warp_a * 1.8 + t * 0.38));

	// Spiral filaments radiating outward from the singularity rim.
	float spiral_arms = pow(0.5 + 0.5 * sin(swirl * 5.0 + warp_a * 6.2 - r * 7.5), 2.4);
	float tendrils = smoothstep(0.28, 0.90, warp_b * 0.72 + spiral_arms * 0.52);

	// Event horizon core and luminous cyan-amethyst accretion ring.
	float horizon_core = 1.0 - smoothstep(0.14, 0.36, r + (warp_a - 0.5) * 0.09);
	float ring_dist = abs(r - (0.36 + (warp_b - 0.5) * 0.05));
	float singularity_ring = exp(-pow(ring_dist * 14.0, 2.0)) * (0.85 + 0.30 * sin(t * 3.2 + angle * 3.0));
	float outer_halo = exp(-pow(max(r - 0.38, 0.0) * 1.85, 2.0));

	// Subtle gravitationally warped starfield along the outer rim.
	vec2 lens_uv = UV + normalize(p + vec2(0.0001)) * (0.045 / (r + 0.25));
	float star_cell = hash21(floor(lens_uv * vec2(140.0, 52.0)));
	float star = smoothstep(0.992, 0.999, star_cell) * smoothstep(0.32, 0.75, r) * (0.65 + 0.35 * sin(t * 2.6 + star_cell * 40.0));

	vec3 col = color_abyss;
	col = mix(col, color_ultraviolet, tendrils * outer_halo * 0.95);
	col += color_magenta * (spiral_arms * warp_b * outer_halo * 0.92);
	col += mix(color_magenta, color_singularity, 0.62) * singularity_ring * 1.35;
	col += vec3(0.84, 0.92, 1.0) * star * 0.90;

	// Pitch-black eldritch void swallows the very center.
	col = mix(col, color_abyss * 0.35, horizon_core * 0.94);

	// Smooth vignette into the surrounding transition frame.
	float edge_fade = (1.0 - smoothstep(0.82, 1.35, length((UV - vec2(0.5)) * vec2(2.05, 2.05))));
	float alpha = clamp((outer_halo * 0.85 + horizon_core * 0.95 + singularity_ring * 0.7 + 0.25) * edge_fade, 0.0, 1.0);
	COLOR = vec4(col * intensity, alpha);
}
