// The open water of a treatment plant: the surface of a tank, a channel or a pond, drawn on the
// top of a thin slab. The uniforms set what the water is doing (scene_builder.gd sets them from the
// effect DWSIM gives the slab):
//   ripple and speed: how strong the small waves are and how fast they travel;
//   boils: the rising air of fine bubble diffusers, as foamy patches that swell and fade on a grid;
//   streaks: the foam lines a mixer or a rotor drags along the surface;
//   dots: the plastic carriers of a moving bed reactor, turning near the surface;
//   mottle: how much the colour varies over the surface (float, algae, scum);
//   sheen: the coloured film of oil;
//   clarity: how much of the bottom shows through clear water (only in water_clear.gdshader).
// The sides of the slab keep the plain colour.

uniform vec3 base : source_color = vec3(0.3, 0.5, 0.7);
uniform vec3 foam_color : source_color = vec3(0.93, 0.92, 0.86);
uniform vec3 dot_color : source_color = vec3(0.92, 0.88, 0.7);
uniform float ripple = 0.3;
uniform float speed = 0.3;
uniform float boils = 0.0;
uniform float streaks = 0.0;
uniform float dots = 0.0;
uniform float mottle = 0.1;
uniform float sheen = 0.0;
uniform float rough = 0.08;
uniform float clarity = 0.0;

varying vec3 wpos;
varying vec3 wnrm;

void vertex() {
	wpos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	wnrm = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

float hash(vec2 p) {
	return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float noise(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	vec2 u = f * f * (3.0 - 2.0 * f);
	return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
	float v = 0.0;
	float a = 0.5;
	for (int i = 0; i < 4; i++) {
		v += a * noise(p);
		p = p * 2.03 + vec2(1.7, 9.2);
		a *= 0.5;
	}
	return v;
}

// the height of the small waves at a point of the surface
float waves(vec2 p, float t) {
	return fbm(p * 1.3 + vec2(t, t * 0.63)) + 0.5 * fbm(p * 2.7 - vec2(t * 0.8, -t * 0.4));
}

// the foam of the air boils: patches on a jittered grid of about 1.6 m, each swelling and fading
float boil(vec2 p, float t) {
	vec2 cell = floor(p / 1.6);
	float f = 0.0;
	for (int i = -1; i <= 1; i++) {
		for (int j = -1; j <= 1; j++) {
			vec2 c = cell + vec2(float(i), float(j));
			float h = hash(c);
			vec2 centre = (c + 0.5 + 0.35 * vec2(hash(c + 3.1) - 0.5, hash(c + 7.7) - 0.5)) * 1.6;
			float pulse = 0.5 + 0.5 * sin(t * (1.5 + h) + h * 6.283);
			float r = 0.35 + 0.35 * pulse;
			float d = length(p - centre) + 0.25 * (noise(p * 6.0 + t) - 0.5);
			f = max(f, smoothstep(r, r * 0.35, d) * (0.55 + 0.45 * pulse));
		}
	}
	return f;
}

// the carriers: small discs on a fine grid, a part of them showing at any time
float carriers(vec2 p, float t) {
	vec2 q = p / 0.11 + vec2(sin(t * 0.7), cos(t * 0.5)) * 0.6;
	vec2 cell = floor(q);
	float h = hash(cell);
	vec2 centre = cell + 0.5 + 0.3 * vec2(hash(cell + 1.3) - 0.5, hash(cell + 5.9) - 0.5);
	float on = step(0.55, fract(h + t * 0.15 * (0.5 + h)));
	return on * smoothstep(0.34, 0.22, length(q - centre));
}

void fragment() {
	vec3 colour = base;
	float r = rough;
	if (wnrm.y > 0.5) {
		vec2 p = wpos.xz;
		float t = TIME * speed;
		// the waves bend the normal of the surface
		float e = 0.04;
		float h0 = waves(p, t);
		float hx = waves(p + vec2(e, 0.0), t);
		float hz = waves(p + vec2(0.0, e), t);
		vec3 n = normalize(vec3((h0 - hx) / e * ripple * 0.2, 1.0, (h0 - hz) / e * ripple * 0.2));
		NORMAL = normalize((VIEW_MATRIX * vec4(n, 0.0)).xyz);
		// the colour varies over the surface
		colour *= 1.0 - mottle + 2.0 * mottle * fbm(p * 0.35 + vec2(t * 0.05));
		float foam = 0.0;
		if (boils > 0.0) {
			foam = max(foam, boils * boil(p, TIME * (0.6 + speed)));
			foam = max(foam, boils * 0.35 * smoothstep(0.55, 0.8, fbm(p * 1.8 + vec2(TIME * 0.4, -TIME * 0.3))));
		}
		if (streaks > 0.0) {
			float s = fbm(vec2(p.x * 0.6 - TIME * speed * 0.8, p.y * 2.4));
			foam = max(foam, streaks * smoothstep(0.58, 0.78, s));
		}
		colour = mix(colour, foam_color, clamp(foam, 0.0, 1.0));
		r = mix(r, 0.85, clamp(foam, 0.0, 1.0));
		if (dots > 0.0) {
			float d = dots * carriers(p, TIME);
			colour = mix(colour, dot_color, d);
			r = mix(r, 0.6, d);
		}
		if (sheen > 0.0) {
			// the thin oil film: bands of colour that drift with the surface
			float band = fbm(p * 0.5 + vec2(TIME * 0.03));
			vec3 film = 0.5 + 0.5 * cos(6.283 * (band * 1.2 + vec3(0.0, 0.33, 0.67)));
			float fres = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 2.0);
			float streak = smoothstep(0.45, 0.7, fbm(p * 0.9 - vec2(TIME * 0.02)));
			colour = mix(colour, mix(colour, film * 0.35, 0.6), sheen * streak * (0.15 + 0.35 * fres));
		}
	}
	ALBEDO = colour;
	ROUGHNESS = r;
	SPECULAR = 0.5;
	METALLIC = 0.0;
#ifdef CLEAR
	float fres_a = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 3.0);
	ALPHA = clamp(1.0 - clarity + 0.6 * fres_a, 0.0, 1.0);
#endif
}
