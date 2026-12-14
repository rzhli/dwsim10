// The plant cut by the section box: a copy of the plain material of a part (its colour, texture,
// roughness, metal and transparency) that discards what lies outside the box, and paints the inside of a
// cut part, the back faces that the cut shows, in a flat colour so that the cut reads as solid.
shader_type spatial;
render_mode cull_disabled, depth_draw_opaque;

global uniform bool section_on;
global uniform vec3 section_min;
global uniform vec3 section_max;

uniform vec4 albedo : source_color = vec4(1.0);
uniform sampler2D albedo_texture : source_color, filter_linear_mipmap, repeat_enable;
uniform bool use_texture = false;
uniform bool use_vertex_color = false;
uniform vec3 uv1_scale = vec3(1.0);
uniform vec3 uv1_offset = vec3(0.0);
uniform float roughness : hint_range(0.0, 1.0) = 1.0;
uniform float metallic : hint_range(0.0, 1.0) = 0.0;
uniform vec4 emission : source_color = vec4(0.0, 0.0, 0.0, 1.0);
uniform float emission_energy = 0.0;
uniform vec4 cap_color : source_color = vec4(0.93, 0.55, 0.2, 1.0);

varying vec3 world_pos;

void vertex() {
	UV = UV * uv1_scale.xy + uv1_offset.xy;
	world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	if (section_on && (any(lessThan(world_pos, section_min)) || any(greaterThan(world_pos, section_max)))) {
		discard;
	}
	vec4 c = albedo;
	if (use_texture) {
		c *= texture(albedo_texture, UV);
	}
	if (use_vertex_color) {
		c *= COLOR;
	}
	if (!FRONT_FACING) {
		// the inside of a part that the box cuts open
		ALBEDO = cap_color.rgb;
		ROUGHNESS = 1.0;
		METALLIC = 0.0;
	} else {
		ALBEDO = c.rgb;
		ROUGHNESS = roughness;
		METALLIC = metallic;
		EMISSION = emission.rgb * emission_energy;
	}
}
