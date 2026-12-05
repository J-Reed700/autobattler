shader_type spatial;
render_mode cull_disabled;

uniform sampler2D portrait_tex : source_color, filter_linear_mipmap_anisotropic;
uniform vec4 rim_color : source_color = vec4(0.18, 0.85, 0.98, 1.0);
uniform vec4 inner_glow_color : source_color = vec4(0.18, 0.85, 0.98, 0.4);
uniform float hit_flash : hint_range(0.0, 1.0) = 0.0;
uniform vec3 hit_flash_color : source_color = vec3(1.0, 1.0, 1.0);
uniform float frozen_amount : hint_range(0.0, 1.0) = 0.0;
uniform float blight_amount : hint_range(0.0, 1.0) = 0.0;
uniform float burn_amount : hint_range(0.0, 1.0) = 0.0;
uniform float bleed_amount : hint_range(0.0, 1.0) = 0.0;
uniform float overload_amount : hint_range(0.0, 1.0) = 0.0;
uniform float tier_glow : hint_range(0.0, 1.0) = 0.0;
uniform float shield_amount : hint_range(0.0, 1.0) = 0.0;
uniform float is_commander : hint_range(0.0, 1.0) = 0.0;
// Mirrors the portrait left to right: unit art faces left, and the player's units face right, toward the enemy.
uniform bool mirrored = false;
// The hexagon's circumradius on the card's texture, which the card's mesh is cut to. It has no default, so a material that forgets to set it is plainly broken.
uniform float hex_radius;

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
	p = fract(p * vec2(123.34, 456.21));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}

float frostFacet(vec2 p) {
	vec2 g = floor(p);
	vec2 f = fract(p);
	float min_dist = 1.0;
	for (int y = -1; y <= 1; y++) {
		for (int x = -1; x <= 1; x++) {
			vec2 neighbor = vec2(float(x), float(y));
			float h = hash21(g + neighbor);
			vec2 pt = neighbor + vec2(h, fract(h * 17.31)) - f;
			min_dist = min(min_dist, dot(pt, pt));
		}
	}
	return sqrt(min_dist);
}

void fragment() {
	vec2 centered = UV - 0.5;
	float d = sdHexagon(centered, hex_radius);
	if (d > 0.004) {
		discard;
	}

	float aa = max(fwidth(d), 0.0015);
	vec2 p_uv = (centered / 0.96) + 0.5;
	if (mirrored) {
		p_uv.x = 1.0 - p_uv.x;
	}
	vec3 portrait = texture(portrait_tex, clamp(p_uv, 0.002, 0.998)).rgb;

	// Real-time 3x3 Sobel luminance gradient for armor/highlight relief normal mapping.
	const vec3 luma_w = vec3(0.299, 0.587, 0.114);
	vec2 texel = (1.0 / vec2(textureSize(portrait_tex, 0))) * 1.15;

	float tl = dot(texture(portrait_tex, clamp(p_uv + vec2(-texel.x, -texel.y), 0.002, 0.998)).rgb, luma_w);
	float tc = dot(texture(portrait_tex, clamp(p_uv + vec2(0.0,      -texel.y), 0.002, 0.998)).rgb, luma_w);
	float tr = dot(texture(portrait_tex, clamp(p_uv + vec2( texel.x, -texel.y), 0.002, 0.998)).rgb, luma_w);
	float ml = dot(texture(portrait_tex, clamp(p_uv + vec2(-texel.x,  0.0),      0.002, 0.998)).rgb, luma_w);
	float mr = dot(texture(portrait_tex, clamp(p_uv + vec2( texel.x,  0.0),      0.002, 0.998)).rgb, luma_w);
	float bl = dot(texture(portrait_tex, clamp(p_uv + vec2(-texel.x,  texel.y), 0.002, 0.998)).rgb, luma_w);
	float bc = dot(texture(portrait_tex, clamp(p_uv + vec2(0.0,       texel.y), 0.002, 0.998)).rgb, luma_w);
	float br = dot(texture(portrait_tex, clamp(p_uv + vec2( texel.x,  texel.y), 0.002, 0.998)).rgb, luma_w);

	float sobel_x = (tr + 2.0 * mr + br) - (tl + 2.0 * ml + bl);
	float sobel_y = (bl + 2.0 * bc + br) - (tl + 2.0 * tc + tr);

	float border_mask = smoothstep(-0.036 - aa, -0.036 + aa, d);
	float inner_rim_band = smoothstep(-0.068, -0.036, d) * (1.0 - border_mask);

	// Outward hex gradient for beveled metallic frame normal.
	vec2 hex_grad = normalize(vec2(dFdx(d), dFdy(d)) + vec2(1e-5));
	float bevel_profile = sin(clamp((d + 0.036) / 0.036, 0.0, 1.0) * 3.14159265);
	vec2 portrait_grad = vec2(-sobel_x, -sobel_y) * 0.10;
	vec2 frame_grad = -hex_grad * bevel_profile * 0.85;
	vec2 combined_grad = mix(portrait_grad, frame_grad, border_mask);

	vec3 tangent_normal = normalize(vec3(combined_grad, 1.0));
	NORMAL_MAP = tangent_normal * 0.5 + 0.5;
	NORMAL_MAP_DEPTH = 1.0;

	// Portrait base + subtle inner rim aura + bioluminescent highlights.
	float luma = dot(portrait, luma_w);
	float sat = max(portrait.r, max(portrait.g, portrait.b)) - min(portrait.r, min(portrait.g, portrait.b));
	float biolum_mask = smoothstep(0.55, 0.92, luma) * smoothstep(0.12, 0.45, sat);

	vec3 body_col = mix(portrait, inner_glow_color.rgb, inner_rim_band * inner_glow_color.a * 0.35);

	// Frost crystalline tint (Stasis).
	if (frozen_amount > 0.001) {
		float crystal = frostFacet(centered * 16.0);
		float ice_vein = smoothstep(0.45, 0.85, crystal);
		vec3 frost_col = mix(vec3(0.46, 0.84, 0.98), vec3(0.86, 0.96, 1.0), ice_vein);
		float frost_weight = frozen_amount * (0.45 + 0.35 * smoothstep(-0.22, -0.04, d));
		body_col = mix(body_col, frost_col, clamp(frost_weight, 0.0, 0.85));
	}

	// Pulsing emerald venom vignette (Blight).
	vec3 blight_emit = vec3(0.0);
	if (blight_amount > 0.001) {
		float blight_pulse = 0.72 + 0.28 * sin(TIME * 4.2 + centered.y * 8.0);
		float edge_vignette = smoothstep(-0.24, -0.045, d);
		vec3 venom_col = vec3(0.24, 0.94, 0.32);
		float v_mix = blight_amount * edge_vignette * blight_pulse;
		body_col = mix(body_col, venom_col, clamp(v_mix * 0.68, 0.0, 0.78));
		blight_emit = venom_col * v_mix * 0.95;
	}

	// Flickering rising molten orange-gold ember aura along inner bevel & bottom rim (PlasmaBurn).
	vec3 burn_emit = vec3(0.0);
	if (burn_amount > 0.001) {
		float edge_band = smoothstep(-0.23, -0.045, d);
		float bottom_bias = smoothstep(-0.22, 0.36, centered.y);
		float flame_wave = 0.60 + 0.40 * sin(TIME * 10.5 - centered.y * 20.0 + centered.x * 11.0);
		float ember_spark = smoothstep(0.62, 0.92, hash21(floor((centered + vec2(0.0, TIME * 0.45)) * 22.0)));
		vec3 ember_col = mix(vec3(1.0, 0.42, 0.10), vec3(1.0, 0.80, 0.26), clamp(flame_wave * 0.65 + ember_spark * 0.45, 0.0, 1.0));
		float b_strength = burn_amount * edge_band * (0.45 + 0.75 * bottom_bias) * (0.72 + 0.28 * flame_wave + ember_spark * 0.35);
		body_col = mix(body_col, ember_col, clamp(b_strength * 0.62, 0.0, 0.80));
		burn_emit = ember_col * b_strength * 1.35;
	}

	// Pulsing crimson rift-bleed veins along the inner rim (RiftBleed).
	vec3 bleed_emit = vec3(0.0);
	if (bleed_amount > 0.001) {
		float angle = atan(centered.y, centered.x);
		float vein_wave = pow(0.5 + 0.5 * sin(angle * 8.0 + sin(length(centered) * 16.0 - TIME * 3.5) * 1.6), 2.2);
		float heartbeat = 0.65 + 0.35 * pow(max(0.0, sin(TIME * 5.2)), 2.0);
		float rim_band = smoothstep(-0.21, -0.045, d);
		vec3 bleed_col = vec3(0.95, 0.14, 0.28);
		float r_strength = bleed_amount * rim_band * (0.45 + 0.75 * vein_wave) * heartbeat;
		body_col = mix(body_col, bleed_col, clamp(r_strength * 0.68, 0.0, 0.82));
		bleed_emit = bleed_col * r_strength * 1.25;
	}

	// Rapid crackling electric violet-cyan energy arcs pulsing around the hex frame (Overload).
	vec3 overload_emit = vec3(0.0);
	if (overload_amount > 0.001) {
		float angle = atan(centered.y, centered.x);
		float frame_band = smoothstep(0.036, 0.0, abs(d + 0.036));
		float arc_a = abs(sin(angle * 13.0 + TIME * 24.0 + sin(TIME * 11.0) * 2.0));
		float arc_b = abs(cos(angle * 7.0 - TIME * 19.0));
		float crackle = smoothstep(0.45, 0.96, arc_a * arc_b + 0.25 * hash21(vec2(floor(angle * 6.0), floor(TIME * 22.0))));
		vec3 overload_col = mix(vec3(0.76, 0.36, 1.0), vec3(0.32, 0.94, 1.0), crackle * 0.55);
		float o_strength = overload_amount * frame_band * (0.40 + 0.95 * crackle);
		body_col = mix(body_col, overload_col, clamp(o_strength * 0.72, 0.0, 0.85));
		overload_emit = overload_col * o_strength * 1.85;
	}

	// Crystalline cyan shield energy ring inside the bevel.
	vec3 shield_emit = vec3(0.0);
	if (shield_amount > 0.001) {
		float ring_dist = abs(d + 0.048);
		float ring = smoothstep(0.018, 0.002, ring_dist);
		float wave = 0.78 + 0.22 * sin(TIME * 5.0 - atan(centered.y, centered.x) * 6.0);
		vec3 shield_col = vec3(0.22, 0.92, 1.0);
		float s_strength = ring * shield_amount * wave;
		body_col = mix(body_col, shield_col, clamp(s_strength * 0.8, 0.0, 0.9));
		shield_emit = shield_col * s_strength * 2.1;
	}

	// Forged dark-iron metallic bevel border + rim color + gold foil shimmer for tiered/commander tokens.
	float border_t = clamp((d + 0.036) / 0.036, 0.0, 1.0);
	float inner_ridge = smoothstep(0.18, 0.0, abs(border_t - 0.14));
	float outer_ridge = smoothstep(0.20, 0.0, abs(border_t - 0.86));
	vec3 forged_iron = vec3(0.075, 0.09, 0.13);
	vec3 bevel_col = mix(forged_iron, rim_color.rgb, 0.35 + 0.55 * (inner_ridge + outer_ridge));

	float foil_active = max(tier_glow, is_commander > 0.5 ? 0.9 : 0.0);
	vec3 gold_emit = vec3(0.0);
	if (foil_active > 0.001) {
		float diag = (UV.x * 1.25 + UV.y * 0.95) * 8.5 - TIME * 2.4;
		float shimmer = pow(max(0.0, sin(diag)), 6.0);
		float gold_band = smoothstep(0.25, 0.0, abs(border_t - 0.52)) + shimmer * 0.85;
		vec3 gold_col = vec3(1.0, 0.82, 0.28);
		bevel_col = mix(bevel_col, gold_col, clamp(foil_active * (0.42 + 0.55 * shimmer), 0.0, 0.95));
		gold_emit = gold_col * foil_active * (0.22 + 0.65 * gold_band) * border_mask;
	}

	// Outer anti-aliased edge darkening so hex cuts cleanly against the 3D scene.
	float edge_aa = smoothstep(0.0, -aa * 1.5, d);
	vec3 final_albedo = mix(body_col, bevel_col, border_mask) * mix(0.6, 1.0, edge_aa);

	// HDR Emission: rim glow, bioluminescent portrait highlights, status & shield accents.
	vec3 rim_emit = rim_color.rgb * border_mask * (0.30 + 0.70 * (inner_ridge + outer_ridge));
	vec3 inner_emit = inner_glow_color.rgb * inner_rim_band * inner_glow_color.a * 0.32;
	vec3 portrait_emit = portrait * biolum_mask * (1.0 - border_mask) * 0.12;
	vec3 frost_emit = vec3(0.32, 0.78, 1.0) * frozen_amount * border_mask * 0.45;
	vec3 final_emit = rim_emit + inner_emit + portrait_emit + gold_emit + shield_emit + blight_emit + burn_emit + bleed_emit + overload_emit + frost_emit;

	// Hit flash overrides albedo & boosts crisp white/gold emission.
	final_albedo = mix(final_albedo, hit_flash_color, hit_flash);
	final_emit = mix(final_emit, hit_flash_color * 2.4, hit_flash);

	ALBEDO = final_albedo;
	METALLIC = mix(0.04, 0.86, border_mask) * (1.0 - hit_flash * 0.8);
	ROUGHNESS = mix(0.78, 0.24, border_mask);
	EMISSION = final_emit;
}
