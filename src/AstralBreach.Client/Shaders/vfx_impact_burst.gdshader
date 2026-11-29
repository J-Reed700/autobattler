shader_type spatial;
render_mode blend_add, unshaded, cull_disabled, depth_draw_never;

uniform float progress : hint_range(0.0, 1.0) = 0.0;
uniform vec3 burst_color : source_color = vec3(1.0, 0.85, 0.30);
uniform vec3 core_color : source_color = vec3(1.0, 1.0, 1.0);
uniform float burst_style = 0.0;

float starCross(vec2 p, float reach, float half_w) {
	float rx = max(0.0, 1.0 - abs(p.x) / max(reach, 0.001));
	float wx = max(half_w * rx, 0.004);
	float arm_x = rx * max(0.0, 1.0 - abs(p.y) / wx);

	float ry = max(0.0, 1.0 - abs(p.y) / max(reach, 0.001));
	float wy = max(half_w * ry, 0.004);
	float arm_y = ry * max(0.0, 1.0 - abs(p.x) / wy);

	return clamp(max(arm_x, arm_y), 0.0, 1.0);
}

void fragment() {
	float p = clamp(progress, 0.0, 1.0);
	float p_safe = max(p, 0.0001);

	vec2 uv = UV * 2.0 - 1.0;
	float dist = length(uv);
	float ang = atan(uv.y, uv.x);
	float quad_mask = 1.0 - smoothstep(0.90, 0.99, dist);

	vec3 col = vec3(0.0);
	float alpha = 0.0;

	if (burst_style < 0.5) {
		// Style 0: Hades/Anime Impact Cross + Expanding Shock Ring
		vec2 diag_uv = vec2(uv.x - uv.y, uv.x + uv.y) * 0.70710678;

		float diag_reach = mix(0.45, 0.94, pow(p_safe, 0.45));
		float diag_w = mix(0.15, 0.045, p);
		float diag_star = pow(starCross(diag_uv, diag_reach, diag_w), 1.35);

		float card_reach = mix(0.32, 0.78, pow(p_safe, 0.50));
		float card_w = mix(0.095, 0.028, p);
		float card_star = pow(starCross(uv, card_reach, card_w), 1.55) * 0.85;

		float stars = max(diag_star, card_star);
		float star_core = pow(max(diag_star, card_star * 0.9), 2.6);

		float ring_r = mix(0.18, 0.92, pow(p_safe, 0.65));
		float ring_w = mix(0.062, 0.018, p);
		float ring = exp(-pow((dist - ring_r) / ring_w, 2.0));

		float flash_env = 1.0 - smoothstep(0.0, 0.35, p);
		float center_flash = exp(-dist * dist * 26.0) * flash_env;

		float fade = 1.0 - p;
		float body = (stars + ring * 0.95) * fade * quad_mask;
		float hot = (star_core + ring * 0.45 + center_flash * 1.25) * fade * quad_mask;

		col = burst_color * 2.3 * body + core_color * 3.1 * hot;
		alpha = clamp(body * 0.9 + hot * 0.85, 0.0, 1.0);
	} else if (burst_style < 1.5) {
		// Style 1: Bioluminescent Spore / Venom Nova
		float ring_r = mix(0.16, 0.84, pow(p_safe, 0.62));
		float mod_dist = dist + 0.08 * sin(ang * 7.0 + p * 4.0);
		float ring_w = mix(0.065, 0.022, p);
		float ring = exp(-pow((mod_dist - ring_r) / ring_w, 2.0));

		// 6 radiating elongated spore droplets flying outward
		float droplets = 0.0;
		float droplet_cores = 0.0;
		float drop_r = mix(0.16, 0.86, pow(p_safe, 0.55));
		float drop_size = mix(0.095, 0.055, p);
		for (int i = 0; i < 6; i++) {
			float fi = float(i);
			float a = fi * (6.2831853 / 6.0) + 0.28;
			float r_var = drop_r * (0.88 + 0.14 * mod(fi, 2.0));
			vec2 dir = vec2(cos(a), sin(a));
			vec2 perp = vec2(-dir.y, dir.x);
			vec2 rel = uv - dir * r_var;
			float d_drop = length(vec2(dot(rel, dir) * 0.55, dot(rel, perp) * 1.45));
			float d_mask = smoothstep(drop_size, drop_size * 0.15, d_drop);
			droplets = max(droplets, d_mask);
			droplet_cores = max(droplet_cores, pow(d_mask, 2.4));
		}

		float fade = 1.0 - smoothstep(0.35, 1.0, p);
		float body = (ring * 0.92 + droplets) * fade * quad_mask;
		float hot = (pow(ring, 2.2) * 0.65 + droplet_cores) * fade * quad_mask;

		col = burst_color * 2.2 * body + core_color * 2.7 * hot;
		alpha = clamp(body * 0.92 + hot * 0.65, 0.0, 1.0);
	} else {
		// Style 2: Hexagonal Hardlight Shield Ripple
		float hex_d = max(abs(uv.x) * 0.866025 + abs(uv.y) * 0.5, abs(uv.y));
		float r1 = mix(0.18, 0.78, pow(p_safe, 0.60));
		float r2 = r1 * 0.78;

		float ring1 = exp(-pow((hex_d - r1) / mix(0.034, 0.014, p), 2.0));
		float ring2 = exp(-pow((hex_d - r2) / mix(0.024, 0.011, p), 2.0)) * 0.72;

		// Glowing hexagon vertices (at multiples of 60 deg = PI/3)
		float vert_ang = abs(mod(ang + 0.5235988, 1.0471976) - 0.5235988);
		float vert_glow = smoothstep(0.18, 0.0, vert_ang) * exp(-pow((hex_d - r1) / 0.055, 2.0));

		float inner_fill = (1.0 - smoothstep(r1 - 0.02, r1 + 0.01, hex_d)) * 0.14 * (1.0 - p);

		float fade = 1.0 - smoothstep(0.50, 1.0, p);
		float body = (ring1 + ring2 + inner_fill) * fade * quad_mask;
		float hot = (ring1 * 0.55 + vert_glow * 1.15) * fade * quad_mask;

		col = burst_color * 2.2 * body + core_color * 2.9 * hot;
		alpha = clamp(body * 0.9 + hot * 0.7, 0.0, 1.0);
	}

	ALBEDO = col;
	ALPHA = alpha;
}
