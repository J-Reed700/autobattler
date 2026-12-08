shader_type canvas_item;

// Full-bleed card art banner finish: subtle top highlight bevel, gentle edge framing,
// vertical fade into the underlying card surface, optional unaffordable desaturation,
// and optional Heroic Commander foil shimmer (default 0.0 so non-heroic cards stay identical).
uniform vec4 fade_color : source_color = vec4(0.059, 0.068, 0.088, 1.0);
uniform vec4 accent_color : source_color = vec4(0.824, 0.651, 0.353, 1.0);
uniform float desaturate : hint_range(0.0, 1.0) = 0.0;
uniform float bottom_fade : hint_range(0.1, 0.8) = 0.42;
uniform vec4 foil_primary : source_color = vec4(0.824, 0.651, 0.353, 1.0);
uniform vec4 foil_secondary : source_color = vec4(0.435, 0.675, 0.812, 1.0);
uniform float foil_strength : hint_range(0.0, 1.0) = 0.0;
uniform float shimmer_speed : hint_range(0.0, 3.0) = 1.1;

void fragment() {
	vec4 tex = texture(TEXTURE, UV);
	float luma = dot(tex.rgb, vec3(0.299, 0.587, 0.114));
	vec3 rgb = mix(tex.rgb, vec3(luma * 0.78), clamp(desaturate, 0.0, 1.0));

	// Subtle horizontal & corner darkening so unit backdrops blend sleekly into the dark card frame.
	float edge_x = abs(UV.x - 0.5) * 2.0;
	float edge_y = abs(UV.y - 0.42) * 1.9;
	float corner_vig = clamp(dot(vec2(edge_x, edge_y), vec2(edge_x, edge_y)) * 0.42, 0.0, 1.0);
	rgb *= 1.0 - smoothstep(0.62, 1.0, edge_x) * 0.36;
	rgb *= 1.0 - corner_vig * 0.32;

	// Optional Heroic holographic foil sheen when the Commander wears a Frame / active set.
	if (foil_strength > 0.001) {
		float diag = UV.x * 1.2 + UV.y * 0.8 - TIME * shimmer_speed * 0.35;
		float foil_wave = pow(sin(diag * 6.28318) * 0.5 + 0.5, 3.0);
		vec3 foil_col = mix(foil_primary.rgb, foil_secondary.rgb, clamp(UV.x, 0.0, 1.0));
		float affordable_scale = 1.0 - clamp(desaturate, 0.0, 1.0) * 0.65;
		rgb += mix(foil_col, vec3(1.0, 0.96, 0.88), 0.25) * foil_wave * foil_strength * affordable_scale * 0.32;
	}

	// Smooth bottom blend into the card body background so text reads cleanly.
	float fade_t = smoothstep(1.0 - bottom_fade, 1.0, UV.y);
	rgb = mix(rgb, fade_color.rgb, fade_t * 0.92);

	// Crisp 1px top accent catch light.
	float top_rim = smoothstep(0.04, 0.0, UV.y);
	vec3 rim_col = mix(accent_color.rgb, mix(foil_primary.rgb, foil_secondary.rgb, UV.x), clamp(foil_strength, 0.0, 1.0));
	rgb = mix(rgb, mix(rim_col, vec3(1.0), 0.35), top_rim * (0.30 + foil_strength * 0.22));

	COLOR = vec4(rgb, tex.a * COLOR.a);
}
