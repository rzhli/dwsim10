// Clear water that shows the bottom through it (see water.gdshaderinc).
shader_type spatial;
render_mode blend_mix, cull_back, depth_draw_opaque, diffuse_burley, specular_schlick_ggx;

#define CLEAR
#include "res://shaders/water.gdshaderinc"
