shader_type spatial;
render_mode blend_add, unshaded, cull_disabled, depth_draw_never;

uniform float progress : hint_range(0.0, 1.0) = 0.0;
uniform vec3 slash_color : source_color = vec3(0.22, 0.85, 1.0);
uniform vec3 core_color : source_color = vec3(1.0, 0.98, 0.92);
uniform float flip_dir = 1.0;

void fragment() {
	float p = clamp(progress, 0.0, 1.0);
	vec2 uv = UV * 2.0 - 1.0;
	uv.x *= flip_dir;

	float dist = length(uv);
	float ang = atan(uv.y, uv.x);

	// Sweep bounds (-2.1 to +2.1 rad, ~240 deg max arc)
	float range_mask = smoothstep(-2.12, -2.02, ang) * (1.0 - smoothstep(2.02, 2.12, ang));

	float p_safe = max(p, 0.0001);
	float head = mix(-1.85, 1.95, pow(p_safe, 0.65));
	float tail = mix(-2.2, 1.85, pow(p_safe, 1.35));

	float arc_span = max(head - tail, 0.001);
	float arc_t = clamp((ang - tail) / arc_span, 0.0, 1.0);
	float arc_mask = smoothstep(tail - 0.02, tail + 0.05, ang) * (1.0 - smoothstep(head - 0.03, head + 0.01, ang));

	float taper = sin(arc_t * 3.14159265);
	float outer_r = 0.92;
	float inner_r = mix(0.48, 0.82, 1.0 - taper);

	float radial_mask = smoothstep(inner_r - 0.035, inner_r + 0.03, dist)
		* (1.0 - smoothstep(outer_r - 0.015, outer_r + 0.015, dist));

	// Subtle high-velocity smear streaks along the crescent
	float streak = 0.82 + 0.22 * sin(dist * 46.0 - arc_t * 10.0);
	float body = radial_mask * arc_mask * range_mask * pow(max(taper, 0.0), 0.45) * streak;

	// Bright HDR leading edge and razor outer rim
	float head_edge = smoothstep(0.60, 0.98, arc_t);
	float outer_rim = smoothstep(outer_r - 0.09, outer_r - 0.015, dist);
	float core_mask = clamp(body * (head_edge * 0.95 + outer_rim * 1.1), 0.0, 1.0);

	float fade = 1.0 - smoothstep(0.70, 1.0, p);
	vec3 col = (slash_color * 2.4 * body + core_color * 3.2 * core_mask) * fade;
	float alpha = clamp((body * 0.92 + core_mask * 0.45) * fade, 0.0, 1.0);

	ALBEDO = col;
	ALPHA = alpha;
}
