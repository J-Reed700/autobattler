shader_type canvas_item;

// Universal Commander portrait frame overlay: dual-tone beveled border from equipped Frame,
// corner halo glow from equipped Aura, top crest jewel from equipped Crown, and Mythic/Set shimmer.
uniform vec4 frame_primary : source_color = vec4(0.824, 0.651, 0.353, 1.0);
uniform vec4 frame_secondary : source_color = vec4(0.435, 0.675, 0.812, 1.0);
uniform vec4 aura_primary : source_color = vec4(0.435, 0.675, 0.812, 1.0);
uniform vec4 aura_secondary : source_color = vec4(0.585, 0.495, 0.735, 1.0);
uniform vec4 crown_primary : source_color = vec4(0.950, 0.720, 0.220, 1.0);
uniform vec4 crown_secondary : source_color = vec4(0.824, 0.651, 0.353, 1.0);
uniform float has_frame : hint_range(0.0, 1.0) = 0.0;
uniform float has_aura : hint_range(0.0, 1.0) = 0.0;
uniform float has_crown : hint_range(0.0, 1.0) = 0.0;
uniform int frame_style : hint_range(0, 5) = 0;
uniform float shimmer_strength : hint_range(0.0, 1.0) = 0.0;

void fragment() {
	vec2 centered = UV - vec2(0.5);
	vec2 edge_dist = abs(centered) * 2.0;
	float box_edge = max(edge_dist.x, edge_dist.y);

	vec3 accum_rgb = vec3(0.0);
	float accum_alpha = 0.0;

	// Subtle corner halo glow from Aura cosmetic.
	if (has_aura > 0.5) {
		float radial = clamp((length(centered) - 0.24) / 0.48, 0.0, 1.0);
		float corner_glow = pow(radial, 2.1) * 0.58;
		float aura_mix = clamp(UV.x * 0.6 + UV.y * 0.4, 0.0, 1.0);
		vec3 aura_col = mix(aura_primary.rgb, aura_secondary.rgb, aura_mix);
		accum_rgb += aura_col * corner_glow;
		accum_alpha = max(accum_alpha, corner_glow * 0.78);
	}

	// Dual-tone beveled border from Frame cosmetic.
	if (has_frame > 0.5) {
		float border_t = smoothstep(0.82, 0.89, box_edge);
		float inner_groove = smoothstep(0.77, 0.81, box_edge) * (1.0 - smoothstep(0.81, 0.84, box_edge));
		float split = clamp((centered.x * (0.6 + float(frame_style) * 0.08) - centered.y * 0.7) + 0.5, 0.0, 1.0);
		vec3 frame_col = mix(frame_primary.rgb, frame_secondary.rgb, split);
		float bevel = clamp((-centered.x - centered.y) + 0.5, 0.0, 1.0);
		frame_col = mix(frame_col * 0.82, mix(frame_col, vec3(1.0, 0.96, 0.88), 0.34), bevel);

		// Corner notch accent on outer corners.
		float corner_pip = smoothstep(1.68, 1.80, edge_dist.x + edge_dist.y);
		frame_col = mix(frame_col, mix(frame_secondary.rgb, vec3(1.0), 0.30), corner_pip * 0.65);

		accum_rgb = mix(accum_rgb, vec3(0.03, 0.035, 0.048), inner_groove * 0.85);
		accum_rgb = mix(accum_rgb, frame_col, border_t);
		accum_alpha = max(accum_alpha, max(border_t, inner_groove * 0.85));
	}

	// Animated resonance / Mythic foil shimmer along the perimeter.
	if (shimmer_strength > 0.01) {
		float perimeter = smoothstep(0.79, 0.91, box_edge);
		float wave = sin((UV.x + UV.y) * 7.0 - TIME * 2.4) * 0.5 + 0.5;
		float foil = pow(wave, 3.0) * perimeter * shimmer_strength;
		vec3 shimmer_col = mix(frame_primary.rgb, vec3(1.0, 0.96, 0.85), 0.55);
		accum_rgb += shimmer_col * foil * 0.65;
		accum_alpha = max(accum_alpha, foil * 0.55);
	}

	// Crisp top-center crest jewel when Crown is equipped.
	if (has_crown > 0.5) {
		vec2 cp = vec2(centered.x, UV.y - 0.085);
		float diamond = abs(cp.x) * 1.15 + abs(cp.y) * 1.45;
		float crest_fill = 1.0 - smoothstep(0.085, 0.105, diamond);
		float crest_rim = (1.0 - smoothstep(0.105, 0.125, diamond)) - crest_fill;
		vec3 crest_col = mix(crown_primary.rgb, crown_secondary.rgb, clamp(cp.y * 5.0 + 0.5, 0.0, 1.0));
		crest_col = mix(crest_col, vec3(1.0, 0.97, 0.88), 0.28);
		accum_rgb = mix(accum_rgb, vec3(0.04, 0.04, 0.06), crest_rim);
		accum_rgb = mix(accum_rgb, crest_col, crest_fill);
		accum_alpha = max(accum_alpha, max(crest_fill, crest_rim));
	}

	COLOR = vec4(accum_rgb, clamp(accum_alpha, 0.0, 1.0) * COLOR.a);
}
