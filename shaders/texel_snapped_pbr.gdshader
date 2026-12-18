shader_type spatial;
render_mode cull_back, diffuse_burley, specular_schlick_ggx;

// Globaali sade/märkyysparametri (säädettävissä ajon aikana [R]-näppäimellä tai sääjärjestelmällä)
global uniform float world_wetness;

uniform sampler2D albedo_tex : source_color, filter_nearest, repeat_enable;
uniform sampler2D roughness_tex : hint_default_white, filter_nearest, repeat_enable;
uniform sampler2D emission_tex : source_color, hint_default_black, filter_nearest, repeat_enable;

// Same textures, separate sampler state. Only the paving opts in.
uniform bool stabilize_paving = false;
uniform bool granite = false;
uniform sampler2D wetness_tex : hint_default_black, filter_nearest, repeat_enable;
uniform sampler2D paving_mask : hint_default_black, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D paving_color : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D paving_roughness : filter_linear_mipmap_anisotropic, repeat_enable;

uniform vec4 albedo_tint : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform vec2 uv_scale = vec2(1.0, 1.0);
uniform float roughness_scale : hint_range(0.0, 2.0) = 1.0;
uniform float wetness_sensitivity : hint_range(0.0, 1.0) = 0.65;
uniform float emission_energy : hint_range(0.0, 16.0) = 0.0;
uniform vec3 emission_color : source_color = vec3(1.0, 0.72, 0.30);

// Skarven-tyylin ydinasetukset
uniform bool use_world_planar_uv = true;
uniform float texels_per_meter : hint_range(8.0, 128.0) = 48.0;
uniform bool snap_light_vertex = true;
uniform bool snap_normal = true;
uniform float max_snap_offset : hint_range(0.0, 0.25) = 0.0; // 0 selects the density-specific cap, positive values override it.
uniform int debug_view : hint_range(0, 4) = 0;

varying vec3 v_world_pos;
varying vec3 v_world_normal;

void vertex() {
	v_world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	v_world_normal = normalize(MODEL_NORMAL_MATRIX * NORMAL);
}

void fragment() {
	// Work in texels. Compute all derivatives before any divergent control flow.
	vec2 tex_size = vec2(textureSize(albedo_tex, 0));
	vec2 grid = UV * uv_scale * tex_size;
	vec2 dx = dFdx(grid);
	vec2 dy = dFdy(grid);
	vec3 wx = dFdx(v_world_pos);
	vec3 wy = dFdy(v_world_pos);
	vec3 px = dFdx(VERTEX);
	vec3 py = dFdy(VERTEX);
	vec3 nx = dFdx(NORMAL);
	vec3 ny = dFdy(NORMAL);
	if (use_world_planar_uv) {
		// Project each derivative on the same axis as its fragment, even at axis boundaries.
		vec3 an = abs(v_world_normal);
		if (an.y >= an.x && an.y >= an.z) {
			grid = v_world_pos.xz; dx = wx.xz; dy = wy.xz;
		} else if (an.x >= an.z) {
			grid = v_world_pos.zy; dx = wx.zy; dy = wy.zy;
		} else {
			grid = v_world_pos.xy; dx = wx.xy; dy = wy.xy;
		}
		grid *= texels_per_meter;
		dx *= texels_per_meter;
		dy *= texels_per_meter;
	}

	vec2 center = floor(grid) + vec2(0.5);
	vec2 texel_center_uv = center / tex_size;
	vec2 delta = center - grid;
	float det = dx.x * dy.y - dx.y * dy.x;
	float cap = max_snap_offset > 0.0 ? max_snap_offset :
		(texels_per_meter >= 56.0 ? 0.014 : (texels_per_meter >= 40.0 ? 0.018 : 0.026));
	float ratio = 0.0;
	bool valid = abs(det) > max(1e-10, 1e-5 * length(dx) * length(dy));
	if (valid) {
		vec2 screen_delta = vec2(delta.x * dy.y - delta.y * dy.x,
			dx.x * delta.y - dx.y * delta.x) / det;
		vec3 offset = px * screen_delta.x + py * screen_delta.y;
		ratio = length(offset) / cap;
		if (snap_light_vertex) {
			LIGHT_VERTEX = VERTEX + offset / max(1.0, ratio);
		}
		if (snap_normal) {
			vec3 change = nx * screen_delta.x + ny * screen_delta.y;
			vec3 candidate = NORMAL + change;
			if (dot(change,change) < 0.2025 && dot(candidate,candidate) > 1e-8) {
				NORMAL = normalize(candidate);
			}
		}
	}

	// 3. Albedo + korkeakontrastinen Roughness (EI normal-karttoja!)
	vec4 alb = texture(albedo_tex, texel_center_uv) * albedo_tint;
	float rgh = texture(roughness_tex, texel_center_uv).r;
	float retention = 0.0;
	if (granite) retention = textureLod(wetness_tex, texel_center_uv, 0.0).r;
	if (stabilize_paving) {
		// Projected footprint in base texels per screen pixel, before floor().
		float span = sqrt(max(dot(dx,dx),dot(dy,dy)));
		float blend = smoothstep(0.85, 1.65, span);
		if (blend > 0.0) {
			vec2 uv = grid / tex_size;
			vec2 gx = dx / tex_size;
			vec2 gy = dy / tex_size;
			alb = mix(alb, textureGrad(paving_color, uv, gx, gy) * albedo_tint, blend);
			if (granite) retention = mix(retention, textureGrad(paving_mask, uv, gx, gy).r, blend);
			rgh = mix(rgh, textureGrad(paving_roughness, uv, gx, gy).r, blend);
		}
	}
	rgh = clamp(rgh * roughness_scale, 0.05, 1.0);

	// 4. Dynaaminen tekselikohtainen märkyys (sade & märät mukulakivet)
	float wet = clamp(world_wetness * wetness_sensitivity, 0.0, 1.0);
	float puddle_mask = 1.0 - smoothstep(0.45, 0.92, rgh);
	if (granite) {
		// Dry depressions are matte. Only the wettest pockets reach 0.22.
		float film = smoothstep(0.06, 0.95, wet);
		float uptake = smoothstep(0.03, 0.92, retention);
		float dry = max(rgh, 0.54);
		float damp = mix(dry, max(0.22, rgh * 0.52), uptake);
		rgh = mix(dry, damp, film);
		alb.rgb *= 1.0 - film * (0.10 + 0.26 * uptake);
		SPECULAR = 0.36 + 0.18 * film * uptake;
	} else {
		alb.rgb *= mix(1.0, 0.68, wet * (0.4 + 0.6 * puddle_mask));
		rgh = mix(rgh, min(rgh, 0.16), wet * puddle_mask);
		SPECULAR = mix(0.45, 0.85, wet * puddle_mask);
	}

	ALBEDO = alb.rgb;
	ROUGHNESS = rgh;
	METALLIC = 0.0;

	if (emission_energy > 0.001) {
		vec3 em = texture(emission_tex, texel_center_uv).rgb;
		float has_tex = max(em.r, max(em.g, em.b));
		EMISSION = (has_tex > 0.01 ? em : emission_color) * emission_energy;
	}
	if (debug_view != 0) {
		vec3 color = vec3(rgh);
		if (debug_view == 1) color = vec3(mix(0.08, 0.75, mod(floor(grid.x)+floor(grid.y),2.0)));
		if (debug_view == 2) color = vec3(clamp(ratio,0.0,1.0));
		if (debug_view == 3) color = !valid ? vec3(1,0,1) : (ratio > 1.0 ? vec3(1,0,0) : vec3(0.0,0.16,0.03));
		ALBEDO = vec3(0.0);
		SPECULAR = 0.0;
		EMISSION = color;
	}
}
