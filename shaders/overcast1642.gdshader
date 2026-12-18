shader_type sky;

// Static radiance pass only. The visible sky reuses the filtered cube.
float hash(vec2 p) {
	vec3 v = fract(p.xyx * vec3(0.1031, 0.1030, 0.0973));
	v += dot(v, v.yzx + 33.33);
	return fract((v.x + v.y) * v.z);
}

float cloud(vec2 p) {
	vec2 i = floor(p);
	vec2 t = smoothstep(vec2(0.0), vec2(1.0), fract(p));
	return mix(mix(hash(i), hash(i + vec2(1,0)), t.x),
		mix(hash(i + vec2(0,1)), hash(i + vec2(1,1)), t.x), t.y);
}

void sky() {
	if (AT_CUBEMAP_PASS) {
		vec3 d = EYEDIR;
		vec2 p = d.xz * vec2(2.4, 3.6) / (max(d.y, 0.0) + 0.16);
		float low = cloud(p + 13.2);
		float veil = cloud(p.yx * 2.3 + low);
		float edge = cloud(p * 5.2 + veil) + 0.45 * cloud(p * 11.0);
		float cover = smoothstep(0.24, 1.02, low * 0.55 + veil * 0.32 + edge * 0.16);
		float gap = smoothstep(0.83, 1.0, dot(d, normalize(vec3(37, 40, 9))));
		vec3 light = mix(vec3(0.21,0.31,0.40), vec3(0.89,1.04,1.12), cover);
		light += vec3(1.15,1.08,0.94) * gap * (0.32 + cover);
		vec3 horizon = mix(vec3(0.06,0.08,0.09), vec3(0.69,0.82,0.89), smoothstep(-0.25,0.0,d.y));
		COLOR = mix(horizon, light, smoothstep(0.0,0.20,d.y));
	} else {
		COLOR = textureLod(RADIANCE, EYEDIR, 0.0).rgb;
	}
}
