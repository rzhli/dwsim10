// A realistic person with its clothing and its skin recoloured: the mask of the character (red on
// the clothing, green on the bare skin, made by tools/rig_person.py) says where, and each texel
// keeps its light and shade (its luminance against the mean colour of its kind in the original).
// The light is its own (light()): cloth and skin let the light wrap past the line where they turn
// away from the sun, the shadows the person casts on itself take away only part of the sunlight,
// and the cloth and the skin are matt, so the person doesn't look like plastic.
shader_type spatial;

uniform sampler2D albedo_tex : source_color, filter_linear_mipmap, repeat_disable;
uniform sampler2D mr_tex : hint_default_white, filter_linear_mipmap, repeat_disable;
uniform sampler2D normal_tex : hint_normal, filter_linear_mipmap, repeat_disable;
uniform sampler2D mask_tex : hint_default_black, filter_linear_mipmap, repeat_disable;
uniform bool has_mr = false;
uniform bool has_normal = false;
uniform float metallic_factor = 1.0;
uniform float roughness_factor = 1.0;
uniform vec3 cloth_base : source_color = vec3(0.885, 0.316, 0.047);
uniform vec3 cloth_to : source_color = vec3(0.885, 0.316, 0.047);
uniform vec3 skin_base : source_color = vec3(0.72, 0.56, 0.5);
uniform vec3 skin_to : source_color = vec3(0.72, 0.56, 0.5);

// white cotton gloves (cotton doesn't melt in a flash fire): the vertex colour marks the hands (red,
// from the weights of the hand and finger bones), and the hand takes the white of the glove, over
// whatever the model has there (bare skin, or gloves of another colour)
uniform bool gloves = false;
uniform vec3 glove_color : source_color = vec3(0.9, 0.9, 0.87);

// how far the light wraps past the terminator (0: none, as the plain Lambert shading), and how much
// of the sunlight a shadow on the person takes away (1: all of it)
// the logo of the user's company (CompanyLogo, scripts/company_logo.gd), on the back and on the chest
// pocket of the coverall. The mesh of the person carries where each vertex is when the person stands
// at rest (UV2: across and up, in the character's units; COLOR.g: how much it faces forward), so the
// logo is projected from the front and from behind whatever the pieces of the texture atlas.
// logo_height is the height of the character at rest (the crown of the head), in its units.
global uniform sampler2D company_logo;
global uniform bool company_logo_on;
global uniform float company_logo_aspect;
uniform float logo_height = 1.87;

uniform float wrap : hint_range(0.0, 1.0) = 0.5;
uniform float sun_shadow : hint_range(0.0, 1.0) = 0.7;

const vec3 LUMA = vec3(0.2126, 0.7152, 0.0722);

varying float hand;
varying vec2 rest;
varying float facing;

void vertex() {
	hand = gloves ? COLOR.r : 0.0;
	rest = UV2;
	facing = gloves ? COLOR.g * 2.0 - 1.0 : 0.0;
}

// the logo over the colour, in a box centred at (cx, cy) of width w (in heights of the person), seen
// from the front (side 1) or from behind (side -1)
vec4 logo_at(float cx, float cy, float w, float side) {
	float H = logo_height;
	vec2 uv = vec2(0.5 + side * (rest.x - cx * H) / (w * H), 0.5 - (rest.y - cy * H) / (w * H * company_logo_aspect));
	if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) {
		return vec4(0.0);
	}
	vec4 c = texture(company_logo, uv);
	// the picture comes in display (sRGB) values
	c.rgb = pow(c.rgb, vec3(2.2));
	c.a *= smoothstep(0.25, 0.55, side * facing);
	return c;
}

void fragment() {
	vec3 c = texture(albedo_tex, UV).rgb;
	vec2 m = texture(mask_tex, UV).rg;
	float l = dot(c, LUMA);
	vec3 cloth = cloth_to * (l / max(dot(cloth_base, LUMA), 0.002));
	vec3 skin = skin_to * (l / max(dot(skin_base, LUMA), 0.002));
	c = mix(c, min(cloth, vec3(1.0)), m.r);
	c = mix(c, min(skin, vec3(1.0)), m.g);
	// the glove keeps the light and shade of the hand under it
	vec3 glove = glove_color * clamp(0.55 + 0.6 * l, 0.6, 1.0);
	// the whole hand, whatever the mask calls each texel there (the back of the hand is partly
	// painted as cloth on some models)
	c = mix(c, glove, smoothstep(0.06, 0.2, hand));
	if (company_logo_on) {
		// on the cloth only: the back, between the shoulder blades, and the left chest pocket
		vec4 back = logo_at(0.0, 0.775, 0.16, -1.0);
		vec4 pocket = logo_at(0.058, 0.745, 0.055, 1.0);
		c = mix(c, back.rgb, back.a * m.r);
		c = mix(c, pocket.rgb, pocket.a * m.r);
	}
	ALBEDO = c;
	// cloth, skin and gloves are matt and not metal; the buckles and the hard hat keep the model's own
	float soft = max(max(m.r, m.g), smoothstep(0.06, 0.2, hand));
	if (has_mr) {
		vec4 mr = texture(mr_tex, UV);
		ROUGHNESS = mix(mr.g * roughness_factor, max(mr.g * roughness_factor, 0.85), soft);
		METALLIC = mr.b * metallic_factor * (1.0 - soft);
	} else {
		ROUGHNESS = 0.85;
		METALLIC = 0.0;
	}
	if (has_normal) {
		NORMAL_MAP = texture(normal_tex, UV).rgb;
		NORMAL_MAP_DEPTH = 0.7;
	}
}

void light() {
	float ndl = dot(NORMAL, LIGHT);
	float d = clamp((ndl + wrap) / (1.0 + wrap), 0.0, 1.0);
	// a lamp's attenuation is its reach as well, so only the sun's shadow is softened
	float shade = LIGHT_IS_DIRECTIONAL ? mix(1.0 - sun_shadow, 1.0, ATTENUATION) : ATTENUATION;
	DIFFUSE_LIGHT += d * shade * LIGHT_COLOR / PI;
	// a faint highlight, wide on the matt parts and narrower on the glossy ones (the hard hat)
	float gloss = 1.0 - ROUGHNESS;
	vec3 h = normalize(LIGHT + VIEW);
	SPECULAR_LIGHT += pow(max(dot(NORMAL, h), 0.0), 8.0 + 120.0 * gloss) * (0.04 + 0.5 * gloss * gloss)
		* clamp(ndl, 0.0, 1.0) * shade * LIGHT_COLOR / PI;
}
