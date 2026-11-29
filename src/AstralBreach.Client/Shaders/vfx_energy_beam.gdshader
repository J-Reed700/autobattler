shader_type spatial;
render_mode blend_add, unshaded, cull_disabled, depth_draw_never;

uniform float progress : hint_range(0.0, 1.0) = 0.0;
uniform vec3 beam_color : source_color = vec3(0.22, 0.85, 1.0);
uniform vec3 core_color : source_color = vec3(1.0, 0.98, 0.95);
uniform float is_bolt = 0.0;
uniform float pulse_speed = 14.0;

void fragment() {
	float p = clamp(progress, 0.0, 1.0);
	float dy = abs(UV.y - 0.5) * 2.0;

	// Procedural high-frequency electric wave along UV.x (zero external textures)
	float wave_a = sin(UV.x * 28.0 - TIME * pulse_speed);
	float wave_b = sin(UV.x * 61.0 + TIME * pulse_speed * 1.4);
	float elec = 0.5 + 0.5 * (0.6 * wave_a + 0.4 * wave_b);
	float wobbled_dy = max(0.0, dy - 0.045 * (wave_a * 0.6 + wave_b * 0.4));

	vec3 col = vec3(0.0);
	float alpha = 0.0;

	if (is_bolt < 0.5) {
		// Full Laser / Rail / Plasma Beam: snap-in, hold, thin & dissolve
		float width_scale = mix(1.25, 0.15, p);
		float end_taper = smoothstep(0.0, 0.07, UV.x) * (1.0 - smoothstep(0.93, 1.0, UV.x));

		float core = pow(max(0.0, 1.0 - dy / max(0.35 * width_scale, 0.02)), 2.5);
		float aura_width = clamp(0.92 * width_scale, 0.08, 0.98);
		float aura = pow(max(0.0, 1.0 - wobbled_dy / aura_width), 1.75) * (0.68 + 0.52 * elec);

		float fade = 1.0 - smoothstep(0.62, 1.0, p);
		col = (beam_color * 2.2 * aura + core_color * 2.8 * core) * end_taper * fade;
		alpha = clamp((aura * 0.85 + core) * end_taper * fade, 0.0, 1.0);
	} else {
		// Razor-Tapered Directional Bio/Plasma Lance Bolt (spearhead at UV.x=0.95, widest at 0.72, streak tail to 0.0)
		float nose_t = clamp((0.95 - UV.x) / 0.23, 0.0, 1.0);
		float tail_t = clamp(UV.x / 0.72, 0.0, 1.0);
		float profile = UV.x > 0.72
			? pow(max(nose_t, 0.0001), 0.85)
			: pow(max(tail_t, 0.0001), 1.55);
		profile *= (1.0 - smoothstep(0.93, 0.98, UV.x)) * smoothstep(0.0, 0.06, UV.x);

		float aura = pow(max(0.0, 1.0 - wobbled_dy / max(profile * 0.90, 0.001)), 1.55) * (0.78 + 0.35 * elec);
		float core_profile = max(profile * 0.38, 0.001);
		float core = pow(max(0.0, 1.0 - dy / core_profile), 2.4) * smoothstep(0.08, 0.68, UV.x);

		float fade = 1.0 - smoothstep(0.80, 1.0, p);
		col = (beam_color * 2.3 * aura + core_color * 3.0 * core) * fade;
		alpha = clamp((aura * 0.88 + core) * fade, 0.0, 1.0);
	}

	ALBEDO = col;
	ALPHA = alpha;
}
