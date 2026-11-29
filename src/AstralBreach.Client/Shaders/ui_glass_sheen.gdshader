shader_type canvas_item;

// Subtle architectural matte surface finish: razor-thin top bevel catch + gentle edge grounding.
// No animated holographic rainbow sweep.
uniform vec4 tint_color : source_color = vec4(0.08, 0.10, 0.14, 0.03);
uniform vec4 sheen_color : source_color = vec4(0.88, 0.90, 0.94, 1.0);
uniform float sheen_strength : hint_range(0.0, 1.0) = 0.06;
uniform float sheen_speed : hint_range(0.0, 2.0) = 0.0;
uniform float corner_vignette : hint_range(0.0, 1.0) = 0.22;

void fragment() {
	vec2 uv = UV;

	// Crisp 1px top architectural edge catch, subtly brighter near center.
	float center_fade = 0.40 + 0.60 * sin(clamp(uv.x, 0.0, 1.0) * 3.14159265);
	float top_hairline = smoothstep(0.014, 0.0, uv.y) * center_fade;
	float upper_sheen = smoothstep(0.18, 0.0, uv.y) * 0.12;
	float light_alpha = clamp((top_hairline * 0.55 + upper_sheen) * min(sheen_strength, 0.14), 0.0, 0.09);

	// Subtle bottom grounding shadow for matte panel depth.
	float bottom_depth = smoothstep(0.55, 1.0, uv.y) * corner_vignette * 0.28;

	vec3 top_col = mix(vec3(0.92, 0.94, 0.97), sheen_color.rgb, 0.25);
	vec3 dark_col = vec3(0.015, 0.018, 0.025);

	float total_a = clamp(light_alpha + bottom_depth, 0.0, 0.24);
	vec3 rgb = mix(dark_col, top_col, light_alpha / max(total_a, 0.0001));

	COLOR = vec4(rgb, total_a * COLOR.a);
}
