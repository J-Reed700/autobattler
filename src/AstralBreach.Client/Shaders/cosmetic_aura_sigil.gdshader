shader_type spatial;
render_mode blend_add, unshaded, cull_disabled, depth_draw_never;

uniform int aura_style = 1;
uniform vec4 primary_color : source_color = vec4(0.30, 0.88, 1.0, 1.0);
uniform vec4 secondary_color : source_color = vec4(0.62, 0.80, 1.0, 1.0);
uniform float set_resonance : hint_range(0.0, 1.0) = 0.0;

vec2 rot(vec2 p, float a) {
	float c = cos(a);
	float s = sin(a);
	return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

float sdHexagon(vec2 p, float r) {
	const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
	float inradius = r * 0.866025404;
	p = abs(p.yx);
	p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
	p -= vec2(clamp(p.x, -k.z * inradius, k.z * inradius), inradius);
	return length(p) * sign(p.y);
}

void fragment() {
	vec2 p = UV * 2.0 - 1.0;
	float r = length(p);
	float ang = atan(p.y, p.x);

	// Keep the core pedestal area (r < 0.67) unobscured; concentrate sigil at r = 0.72..0.98.
	float outer_fade = 1.0 - smoothstep(0.92, 0.995, r);
	float inner_cut = smoothstep(0.66, 0.72, r);

	float primary_band = 0.0;
	float secondary_band = 0.0;

	if (aura_style == 1) {
		// HexShards: rotating tactical hexagon rune frame + 6 corner nodes.
		vec2 q = rot(p, TIME * 0.45);
		float hex1 = abs(sdHexagon(q, 0.83));
		float hex2 = abs(sdHexagon(rot(p, -TIME * 0.25), 0.89));
		primary_band = exp(-pow(hex1 / 0.020, 2.0));
		float ticks = pow(max(0.0, cos(atan(q.y, q.x) * 6.0)), 14.0);
		secondary_band = exp(-pow(hex2 / 0.012, 2.0)) * 0.75 + exp(-pow((r - 0.85) / 0.032, 2.0)) * ticks;
	} else if (aura_style == 2) {
		// CinderRing: pulsing forge gear ring with rising ember heat ripples.
		float tooth = 0.022 * sin(ang * 8.0 - TIME * 1.1);
		float ring1 = abs(r - (0.81 + tooth));
		float ring2 = abs(r - 0.89);
		float flicker = 0.78 + 0.22 * sin(ang * 14.0 + TIME * 4.8);
		primary_band = exp(-pow(ring1 / 0.024, 2.0)) * flicker;
		secondary_band = exp(-pow(ring2 / 0.014, 2.0)) * (0.65 + 0.35 * sin(ang * 8.0 + TIME * 2.6));
	} else if (aura_style == 3) {
		// FrostOrbit: 6-pointed crystalline stasis rosette + faceted outer frost ring.
		float star_r = 0.82 + 0.065 * abs(cos((ang + TIME * 0.35) * 3.0));
		float rosette = abs(r - star_r);
		float spoke = pow(max(0.0, abs(cos((ang + TIME * 0.35) * 3.0))), 16.0) * smoothstep(0.70, 0.78, r) * (1.0 - smoothstep(0.88, 0.94, r));
		primary_band = exp(-pow(rosette / 0.018, 2.0));
		secondary_band = exp(-pow((r - 0.90) / 0.013, 2.0)) * 0.70 + spoke * 0.95;
	} else if (aura_style == 4) {
		// SporeMotes: undulating 5-lobe bioluminescent wave + orbiting spore pips.
		float wave_r = 0.82 + 0.048 * sin(ang * 5.0 - TIME * 2.1);
		float ring1 = abs(r - wave_r);
		float spores = pow(max(0.0, sin(ang * 5.0 + TIME * 1.6)), 18.0) * exp(-pow((r - 0.89) / 0.028, 2.0));
		primary_band = exp(-pow(ring1 / 0.024, 2.0));
		secondary_band = spores * 1.25 + exp(-pow((r - 0.76) / 0.015, 2.0)) * 0.45;
	} else if (aura_style == 5) {
		// CoronaRings: dual counter-rotating solar-eclipse rings + 12 compass rays.
		float rays = pow(max(0.0, cos((ang + TIME * 0.40) * 6.0)), 18.0) * exp(-pow((r - 0.84) / 0.06, 2.0));
		float crescent = 0.55 + 0.45 * cos(ang - TIME * 0.95);
		primary_band = exp(-pow((r - 0.80) / 0.022, 2.0)) * crescent + rays * 0.75;
		secondary_band = exp(-pow((r - 0.88) / 0.016, 2.0)) * (0.55 + 0.45 * cos(ang + TIME * 1.15));
	} else {
		// KineticBands: twin high-speed slipstream pressure arcs chasing around the perimeter.
		float chase1 = pow(max(0.0, sin(ang * 2.0 - TIME * 4.2)), 1.6);
		float chase2 = pow(max(0.0, cos(ang * 2.0 - TIME * 4.2)), 2.2);
		float chevrons = pow(max(0.0, sin(ang * 6.0 - TIME * 5.4)), 14.0) * exp(-pow((r - 0.84) / 0.03, 2.0));
		primary_band = exp(-pow((r - 0.79) / 0.020, 2.0)) * (0.35 + 0.65 * chase1);
		secondary_band = exp(-pow((r - 0.89) / 0.016, 2.0)) * (0.35 + 0.65 * chase2) + chevrons;
	}

	// Set resonance adds an outer harmonic ring + counter-rotating resonance pips.
	float res_band = 0.0;
	if (set_resonance > 0.01) {
		float harmonic_ring = exp(-pow((r - 0.95) / 0.015, 2.0));
		float pips = pow(max(0.0, cos((ang - TIME * 1.4) * 4.0)), 20.0) * exp(-pow((r - 0.95) / 0.032, 2.0));
		float pulse = 0.78 + 0.22 * sin(TIME * 4.0);
		res_band = (harmonic_ring * 0.85 + pips * 1.15) * set_resonance * pulse;
	}

	float body = (primary_band + secondary_band + res_band) * inner_cut * outer_fade;
	vec3 col = primary_color.rgb * (primary_band * 2.05)
		+ secondary_color.rgb * (secondary_band * 2.25)
		+ mix(primary_color.rgb, secondary_color.rgb, 0.5) * (res_band * 2.45);
	col *= inner_cut * outer_fade;

	float alpha = clamp(body * 0.92, 0.0, 1.0);
	ALBEDO = col;
	ALPHA = alpha < 0.01 ? 0.0 : alpha;
}
