shader_type spatial;

// Horizontal, unscaled plane. Local metres keep the grid stable under translation.
varying vec2 river_m;
uniform float preview_time = -1.0;
uniform float quay_west = -10.0;
uniform float quay_east = 9.4;
uniform vec2 deck_span = vec2(3.0, 13.0);

void vertex() {
	river_m = VERTEX.xz;
}

float noise2(vec2 uv) {
	vec2 cell = floor(uv);
	vec2 blend = smoothstep(vec2(0.0), vec2(1.0), fract(uv));
	vec4 n = dot(cell, vec2(127.1, 311.7)) + vec4(0.0, 127.1, 311.7, 438.8);
	vec4 values = fract(sin(n) * 4375.13);
	return mix(mix(values.x, values.y, blend.x), mix(values.z, values.w, blend.x), blend.y);
}

void fragment() {
	vec2 p = (floor(river_m * 48.0) + 0.5) / 48.0;
	vec2 offset = p - river_m;
	LIGHT_VERTEX = VERTEX + mat3(VIEW_MATRIX * MODEL_MATRIX) * vec3(offset.x, 0.0, offset.y);
	// A purely visual phase. No gameplay clock or per-frame CPU updates.
	float t = (preview_time < 0.0 ? TIME : preview_time) * (TAU / 20.0);
	float footprint = length(fwidth(river_m));
	float fine = 1.0 - smoothstep(0.035, 0.16, footprint);
	vec2 flow = p + vec2(0.23 * cos(t), -0.34 * sin(t));
	float drift = noise2(flow * 1.25);
	float gust = noise2(flow * vec2(2.8, 4.1));
	float swell = sin(dot(p, vec2(1.7, 3.2)) - 3.0*t + 3.0*drift);
	float chop = sin(dot(p, vec2(-3.1, 10.1)) - 6.0*t + swell + 4.0*drift);
	float ripple = sin(dot(p, vec2(6.7, 24.5)) - 11.0*t + 1.6*chop + 5.0*gust) * fine;
	float cross_wave = sin(dot(p, vec2(-12.2, 19.7)) - 9.0*t - swell - 3.0*gust) * fine;
	vec2 slope = vec2(0.034,0.048)*swell + vec2(-0.027,0.076)*chop
		+ vec2(0.021,0.082)*ripple + vec2(-0.033,0.039)*cross_wave;
	slope *= 0.65 + 0.8*gust;
	NORMAL = normalize(mat3(VIEW_MATRIX * MODEL_MATRIX) * vec3(slope.x, 1.0, slope.y));

	// Limit sky fill near masonry and beneath the deck. Direct shadows stay dynamic.
	float bank = min(p.x - quay_west, quay_east - p.x);
	float deck = max(deck_span.x - p.y, p.y - deck_span.y);
	float sky = mix(0.32, 1.0, smoothstep(0.0, 1.6, bank))
		* mix(0.15, 1.0, smoothstep(-1.0, 2.3, deck));
	// Estimate which sky rays hit the quay cap or bridge parapet instead.
	vec3 ray = mat3(INV_VIEW_MATRIX) * reflect(-VIEW, NORMAL);
	vec2 reach = ray.xz / max(ray.y, 0.035);
	float x = p.x + reach.x * 1.9;
	float z = p.y + reach.y * 2.9;
	float wall = min(x - quay_west, quay_east - x);
	float bridge = max(min(p.y, z) - deck_span.y, deck_span.x - max(p.y, z));
	float blur = mix(3.0, 0.85, fine);
	float blocked = 1.0 - smoothstep(-blur, blur, min(wall, bridge));
	RADIANCE = vec4(vec3(0.065, 0.085, 0.095), 0.86 * blocked);
	AO = sky;
	ALBEDO = vec3(0.016,0.048,0.052) * (0.90 + 0.10*swell + 0.04*chop);
	ROUGHNESS = 0.23 + 0.045*chop + 0.025*ripple + 0.14*(1.0-sky);
	SPECULAR = 0.35;
}
