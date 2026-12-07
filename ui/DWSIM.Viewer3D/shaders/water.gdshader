// Open water that hides what is under it (see water.gdshaderinc).
shader_type spatial;
render_mode cull_back, diffuse_burley, specular_schlick_ggx;

#include "res://shaders/water.gdshaderinc"
