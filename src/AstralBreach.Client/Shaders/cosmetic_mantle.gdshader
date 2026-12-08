shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never;

uniform int mantle_style = 1;
uniform vec4 primary_color : source_color = vec4(0.24, 0.90, 1.0, 1.0);
uniform vec4 secondary_color : source_color = vec4(0.89, 0.72, 0.34, 1.0);
uniform float set_resonance : hint_range(0.0, 1.0) = 0.0;
uniform bool mirrored = false;

float sdSegment(vec2 p, vec2 a, vec2 b) {
	vec2 pa = p - a;
	vec2 ba = b - a;
	float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
	return length(pa - ba * h);
}

float sdBox(vec2 p, vec2 b) {
	vec2 d = abs(p) - b;
	return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

vec2 rot(vec2 p, float a) {
	float c = cos(a);
	float s = sin(a);
	return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

void fragment() {
	float u = mirrored ? (1.0 - UV.x) : UV.x;
	float v = 1.0 - UV.y;
	vec2 p = vec2(u, v);

	// Soft root tuck behind the standee shoulders and clean quad edge fade.
	float root_fade = smoothstep(0.02, 0.14, p.x);
	float edge_fade = (1.0 - smoothstep(0.92, 0.99, p.x))
		* smoothstep(0.01, 0.06, p.y)
		* (1.0 - smoothstep(0.94, 0.99, p.y));

	float body_mask = 0.0;
	float accent_mask = 0.0;
	float glow_halo = 0.0;

	if (mantle_style == 1) {
		// WingPinions: 4 swept holographic feather blades fanning outward.
		for (int i = 0; i < 4; i++) {
			float fi = float(i);
			vec2 root = vec2(0.05, 0.44 + fi * 0.08);
			vec2 tip = vec2(0.94 - fi * 0.07, 0.88 - fi * 0.17);
			float d = sdSegment(p, root, tip);
			float t = clamp((p.x - root.x) / max(tip.x - root.x, 0.01), 0.0, 1.0);
			float half_w = mix(0.062, 0.012, pow(t, 0.85));
			float blade = smoothstep(half_w + 0.018, half_w - 0.012, d);
			float rib = smoothstep(0.016, 0.003, d) * smoothstep(0.05, 0.95, t);
			float scan = 0.82 + 0.18 * sin(p.x * 28.0 - TIME * 5.0 - fi * 1.1);
			body_mask = max(body_mask, blade * scan);
			accent_mask = max(accent_mask, rib);
			glow_halo = max(glow_halo, exp(-d * 18.0) * 0.45);
		}
	} else if (mantle_style == 2) {
		// ClockBlades: counter-ticking escapement gear-blades + brass hub.
		float tick_step = floor(TIME * 2.0) + smoothstep(0.0, 0.25, fract(TIME * 2.0));
		float tick_a = 0.06 * sin(tick_step * 1.5707963);
		vec2 q1 = rot(p - vec2(0.16, 0.56), 0.28 + tick_a);
		float arc1 = abs(length(q1 - vec2(0.28, -0.18)) - 0.46) - 0.055;
		float clip1 = max(arc1, -q1.x + 0.02);
		float blade1 = smoothstep(0.018, -0.008, clip1) * step(0.0, q1.y + 0.25);

		vec2 q2 = rot(p - vec2(0.14, 0.40), -0.36 - tick_a * 0.8);
		float arc2 = abs(length(q2 - vec2(0.24, 0.16)) - 0.38) - 0.045;
		float clip2 = max(arc2, -q2.x + 0.02);
		float blade2 = smoothstep(0.016, -0.008, clip2) * step(q2.y - 0.20, 0.0);

		vec2 hub_p = p - vec2(0.24, 0.49);
		float hub_ang = atan(hub_p.y, hub_p.x) + tick_step * 0.45;
		float gear = abs(length(hub_p) - (0.14 + 0.022 * step(0.0, sin(hub_ang * 8.0)))) - 0.022;
		float gear_mask = smoothstep(0.015, -0.004, gear);

		body_mask = max(blade1, blade2 * 0.88);
		accent_mask = max(gear_mask, smoothstep(0.022, 0.002, abs(clip1)));
		glow_halo = exp(-abs(min(clip1, clip2)) * 20.0) * 0.45;
	} else if (mantle_style == 3) {
		// AnvilShoulders: heavy stepped forge pauldron plates + molten vents.
		float vents = 0.0;
		for (int i = 0; i < 3; i++) {
			float fi = float(i);
			vec2 center = vec2(0.32 + fi * 0.12, 0.66 - fi * 0.17);
			vec2 q = rot(p - center, -0.18 + fi * 0.10);
			float plate = sdBox(q, vec2(0.28 - fi * 0.03, 0.085 - fi * 0.008));
			float plate_mask = smoothstep(0.018, -0.006, plate);
			float rim_hot = smoothstep(0.024, 0.002, abs(plate));
			body_mask = max(body_mask, plate_mask);
			vents = max(vents, rim_hot * (0.72 + 0.28 * sin(TIME * 5.2 - fi * 1.4)));
		}
		float vent_slit = sdSegment(p, vec2(0.18, 0.56), vec2(0.68, 0.52));
		accent_mask = max(vents, smoothstep(0.028, 0.004, vent_slit) * body_mask);
		glow_halo = vents * 0.45;
	} else if (mantle_style == 4) {
		// BoneSpines: swept jagged organic chitin rib-fronds + spore veins.
		for (int i = 0; i < 3; i++) {
			float fi = float(i);
			vec2 a = vec2(0.06, 0.34 + fi * 0.11);
			vec2 mid = vec2(0.48 - fi * 0.04, 0.60 + (1.0 - fi) * 0.10);
			vec2 tip = vec2(0.92 - fi * 0.08, 0.84 - fi * 0.20);
			float d1 = sdSegment(p, a, mid);
			float d2 = sdSegment(p, mid, tip);
			float d = min(d1, d2);
			float spine = smoothstep(0.048 - fi * 0.006, 0.010, d);
			float node = smoothstep(0.055, 0.012, length(p - mid));
			body_mask = max(body_mask, spine);
			accent_mask = max(accent_mask, max(node, smoothstep(0.015, 0.002, d) * 0.85));
			glow_halo = max(glow_halo, exp(-d * 18.0) * 0.42);
		}
	} else if (mantle_style == 5) {
		// MoonArcs: floating crescent scythe brackets + solar phase orb.
		vec2 q = p - vec2(0.46, 0.52);
		float c_outer = length(q) - 0.38;
		float c_inner = length(q - vec2(-0.14, 0.02)) - 0.33;
		float crescent = max(c_outer, -c_inner);
		float crescent_mask = smoothstep(0.020, -0.008, crescent);

		float c2_outer = length(q - vec2(0.08, 0.0)) - 0.26;
		float c2_inner = length(q - vec2(-0.04, 0.0)) - 0.235;
		float thin_arc = max(c2_outer, -c2_inner);
		float arc_mask = smoothstep(0.015, -0.004, thin_arc);

		float orb = smoothstep(0.075, 0.025, length(p - vec2(0.66, 0.52)));
		float pulse = 0.84 + 0.16 * sin(TIME * 3.4);
		body_mask = crescent_mask * pulse;
		accent_mask = max(arc_mask, orb);
		glow_halo = exp(-abs(crescent) * 16.0) * 0.48;
	} else {
		// JetFins: swept Mach-9 supersonic delta wing + strakes + afterburner plume.
		vec2 q = rot(p - vec2(0.46, 0.52), -0.34);
		float top_edge = q.y - (0.14 + 0.18 * (0.4 - q.x));
		float bot_edge = -q.y - (0.08 - 0.05 * q.x);
		float delta = max(max(top_edge, bot_edge), abs(q.x) - 0.42);
		float wing_mask = smoothstep(0.018, -0.008, delta);

		float strake1 = smoothstep(0.016, 0.002, sdSegment(p, vec2(0.14, 0.52), vec2(0.84, 0.72)));
		float strake2 = smoothstep(0.014, 0.002, sdSegment(p, vec2(0.14, 0.38), vec2(0.76, 0.44)));
		float jet = exp(-sdSegment(p, vec2(0.16, 0.30), vec2(0.62, 0.22)) * 22.0)
			* (0.72 + 0.28 * sin(TIME * 16.0 - p.x * 24.0));

		body_mask = wing_mask;
		accent_mask = max(max(strake1, strake2), jet);
		glow_halo = exp(-abs(delta) * 18.0) * 0.42 + jet * 0.5;
	}

	float res_boost = 1.0 + 0.38 * set_resonance * (0.82 + 0.18 * sin(TIME * 4.2));
	float mask = clamp(max(body_mask, accent_mask), 0.0, 1.0);
	float total_alpha = clamp((mask * 0.94 + glow_halo * 0.55) * root_fade * edge_fade, 0.0, 1.0);

	// HDR energy well above GlowHdrThreshold (1.25) on glowing edges and accents for crisp HD-2D bloom.
	vec3 primary_hdr = primary_color.rgb * (1.42 * res_boost);
	vec3 secondary_hdr = secondary_color.rgb * (2.15 * res_boost);
	vec3 col = mix(primary_hdr, secondary_hdr, clamp(accent_mask, 0.0, 1.0));
	col += primary_color.rgb * glow_halo * 1.15 * res_boost;

	ALBEDO = col;
	ALPHA = total_alpha < 0.01 ? 0.0 : total_alpha;
}
