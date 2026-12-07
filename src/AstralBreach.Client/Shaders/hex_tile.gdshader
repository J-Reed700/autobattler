shader_type spatial;

uniform vec4 base_color : source_color = vec4(0.06, 0.08, 0.14, 1.0);
uniform vec4 edge_color : source_color = vec4(0.18, 0.45, 0.65, 1.0);
uniform vec4 highlight_color : source_color = vec4(0.18, 0.85, 0.98, 1.0);
uniform float highlight_strength : hint_range(0.0, 1.0) = 0.0;
uniform float hover_strength : hint_range(0.0, 1.0) = 0.0;
uniform float breach_strength : hint_range(0.0, 1.0) = 0.0;
uniform vec4 commander_consecrate_color : source_color = vec4(0.18, 0.85, 0.98, 1.0);
uniform float commander_consecrate_strength : hint_range(0.0, 1.0) = 0.0;

varying float v_top_mask;

float sdHexagon(vec2 p, float r) {
	// Pointy-top hexagon signed distance field (r = circumradius).
	const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
	float inradius = r * 0.866025404;
	p = abs(p.yx);
	p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
	p -= vec2(clamp(p.x, -k.z * inradius, k.z * inradius), inradius);
	return length(p) * sign(p.y);
}

float hash21(vec2 p) {
	p = fract(p * vec2(234.34, 435.345));
	p += dot(p, p + 34.23);
	return fract(p.x * p.y);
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

void vertex() {
	v_top_mask = smoothstep(0.35, 0.75, NORMAL.y);
}

void fragment() {
	vec2 centered = UV - 0.5;
	float radial = clamp(length(centered) * 2.0, 0.0, 1.0);
	float hex_d = sdHexagon(centered, 0.485);

	// Subtle obsidian slate micro-grain.
	float micro = valueNoise(UV * 42.0) * 0.65 + valueNoise(UV * 110.0) * 0.35;
	float obsidian_sheen = mix(0.88, 1.12, micro);

	// Carved hex rim & inner rune bevel groove.
	float outer_border = smoothstep(-0.045, -0.004, hex_d);
	float inner_groove = smoothstep(0.016, 0.0, abs(hex_d + 0.075));
	float radial_vignette = mix(1.08, 0.78, smoothstep(0.15, 0.95, radial));

	vec3 slate_col = base_color.rgb * obsidian_sheen * radial_vignette;
	slate_col = mix(slate_col, slate_col * 0.65, inner_groove * 0.75);

	// Side extrusion face stays dark carved obsidian with subtle top-lip highlight.
	vec3 side_col = base_color.rgb * 0.55 * obsidian_sheen;
	vec3 tile_albedo = mix(side_col, slate_col, v_top_mask);
	tile_albedo = mix(tile_albedo, edge_color.rgb, outer_border * 0.55 * v_top_mask);

	// Consecrated Player Commander hex subtle inner rune + outer edge pulse.
	float consecrate_mask = 0.0;
	if (commander_consecrate_strength > 0.001) {
		float consecrate_wave = 0.72 + 0.28 * sin(TIME * 2.8);
		float consecrate_ring = smoothstep(0.024, 0.004, abs(hex_d + 0.14));
		float consecrate_edge = outer_border * 0.78;
		consecrate_mask = max(consecrate_ring, consecrate_edge) * commander_consecrate_strength * consecrate_wave * v_top_mask;
		tile_albedo = mix(tile_albedo, commander_consecrate_color.rgb, clamp(consecrate_mask * 0.45, 0.0, 0.72));
	}

	// Animated highlight pulse (valid deploy / target / promote).
	float hl_pulse = 0.80 + 0.20 * sin(TIME * 3.6);
	float hl_active = highlight_strength * hl_pulse;
	float hl_fill = mix(0.22, 0.68, smoothstep(-0.22, -0.01, hex_d));
	tile_albedo = mix(tile_albedo, highlight_color.rgb, clamp(hl_active * hl_fill * 0.55, 0.0, 0.85));

	// Hover crisp white-cyan outline.
	vec3 hover_col = vec3(0.86, 0.97, 1.0);
	float hover_rim = outer_border * hover_strength;
	tile_albedo = mix(tile_albedo, hover_col, clamp(hover_rim * 0.75 + hover_strength * 0.14, 0.0, 0.92));

	// Breach warning pulsing concentric ring.
	vec3 breach_col = vec3(1.0, 0.38, 0.14);
	float breach_wave = 0.72 + 0.28 * sin(TIME * 5.2);
	float ring_offset = -0.105 + 0.025 * sin(TIME * 4.2);
	float breach_ring = smoothstep(0.024, 0.004, abs(hex_d - ring_offset));
	float breach_edge = outer_border * 0.85;
	float breach_mask = max(breach_ring, breach_edge) * breach_strength * breach_wave;
	tile_albedo = mix(tile_albedo, breach_col, clamp(breach_mask * 0.68, 0.0, 0.88));

	// HDR Emission along hex borders, highlights, hover, and breach warning rings.
	vec3 border_emit = edge_color.rgb * (outer_border * 0.42 + inner_groove * 0.14) * v_top_mask;
	vec3 consecrate_emit = commander_consecrate_color.rgb * consecrate_mask * 1.55;
	vec3 hl_emit = highlight_color.rgb * hl_active * (outer_border * 1.85 + hl_fill * 0.45);
	vec3 hover_emit = hover_col * (hover_rim * 2.1 + hover_strength * 0.22);
	vec3 breach_emit = breach_col * breach_mask * 2.25;

	ALBEDO = tile_albedo;
	METALLIC = mix(0.08, 0.20, outer_border) + micro * 0.03;
	ROUGHNESS = mix(0.84, 0.94, micro) - outer_border * 0.06;
	EMISSION = border_emit + consecrate_emit + hl_emit + hover_emit + breach_emit;
}
