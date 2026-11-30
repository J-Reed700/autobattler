shader_type canvas_item;

// Beveled circular / octagonal medallion clip + metallic rim + soft inner vignette for Star-Chart nodes.
uniform vec4 rim_color : source_color = vec4(0.824, 0.651, 0.353, 1.0);
uniform vec4 glow_color : source_color = vec4(0.435, 0.675, 0.812, 1.0);
uniform float rim_width : hint_range(0.01, 0.16) = 0.036;
uniform float hover_boost : hint_range(0.0, 1.0) = 0.0;
uniform float desaturate : hint_range(0.0, 1.0) = 0.0;
uniform float is_octagon : hint_range(0.0, 1.0) = 0.0;
uniform float brightness_scale : hint_range(0.2, 1.5) = 1.0;
uniform float legend_dim : hint_range(0.0, 1.0) = 0.0;
uniform float visited_sepia : hint_range(0.0, 1.0) = 0.0;

float sd_octagon(vec2 p, float r) {
	const vec3 k = vec3(-0.9238795325, 0.3826834323, 0.4142135623);
	p = abs(p);
	p -= 2.0 * min(dot(vec2(k.x, k.y), p), 0.0) * vec2(k.x, k.y);
	p -= 2.0 * min(dot(vec2(-k.x, k.y), p), 0.0) * vec2(-k.x, k.y);
	p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
	return length(p) * sign(p.y);
}

void fragment() {
	vec2 p = (UV - vec2(0.5)) * 2.0;
	float circle_sd = length(p) - 0.96;
	float oct_sd = sd_octagon(p, 0.90);
	float sd = mix(circle_sd, oct_sd, clamp(is_octagon, 0.0, 1.0));

	float aa = max(fwidth(sd), 0.012);
	float alpha_mask = 1.0 - smoothstep(-aa, aa, sd);

	vec4 tex = texture(TEXTURE, UV);
	float luma = dot(tex.rgb, vec3(0.299, 0.587, 0.114));
	vec3 grey = vec3(luma * 0.92);
	vec3 sepia = vec3(luma * 1.06, luma * 0.87, luma * 0.65);
	float eff_desat = clamp(max(desaturate, legend_dim * 0.82), 0.0, 1.0);
	vec3 rgb = mix(tex.rgb, grey, eff_desat);
	rgb = mix(rgb, sepia, clamp(visited_sepia, 0.0, 1.0));

	// Gentle studio key-light bevel catch while keeping painted icon details crisp.
	float inner_vig = smoothstep(0.58, 0.98, length(p));
	rgb *= mix(1.0, 0.78, inner_vig * 0.22);

	float bevel_dir = clamp((-p.x * 0.65 - p.y * 0.75) * 0.5 + 0.5, 0.0, 1.0);
	float rim_outer = 1.0 - smoothstep(-aa, aa, sd);
	float rim_inner = 1.0 - smoothstep(-aa, aa, sd + rim_width);
	float rim_band = clamp(rim_outer - rim_inner, 0.0, 1.0);

	// Razor-thin dark separator groove just inside the metallic rim.
	float groove = clamp(
		(1.0 - smoothstep(-aa, aa, sd + rim_width)) -
		(1.0 - smoothstep(-aa, aa, sd + rim_width + 0.016)),
		0.0, 1.0);
	rgb = mix(rgb, vec3(0.04, 0.03, 0.025), groove * 0.78);

	vec3 rim_shaded = mix(rim_color.rgb * 0.78, mix(rim_color.rgb, vec3(1.0, 0.95, 0.85), 0.42), bevel_dir);
	rgb = mix(rgb, rim_shaded, rim_band * rim_color.a);

	// Subtle hover luminance & inner halo lift, plus smooth legend filter dimming.
	float glow_ring = clamp(inner_vig * (0.12 + hover_boost * 0.45), 0.0, 0.60);
	rgb += glow_color.rgb * glow_ring * 0.26;
	float dim_mult = mix(1.0, 0.46, clamp(legend_dim, 0.0, 1.0));
	rgb *= (brightness_scale + hover_boost * 0.16) * dim_mult;

	float final_alpha = tex.a * alpha_mask * COLOR.a * mix(1.0, 0.65, clamp(legend_dim, 0.0, 1.0));
	COLOR = vec4(rgb, final_alpha);
}
