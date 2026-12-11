## A control room: a single-storey building centred on its parent's origin with its front to +Z. A
## band of high windows runs along the two outer walls of the main room, over the plates of the
## desks, so that the sky and the plant show from inside without a glare on the monitors. Inside, a corridor along the front leads to the main room, where the desks of
## the panel operators stand along three walls and the security-camera screens hang on the fourth,
## beside the door; to the equipment room, with the racks of the servers and the cabinets of the
## controllers (PLC); to the kitchen; and to the restrooms. The arrangement of the main room comes
## from DWSIM ("room" of the scene, key Plant3DControlRoom of the flowsheet): how many positions,
## the unit each one controls, how many monitors each desk has and the grid of camera screens.
## The operators and engineers of the rounds (crew.gd) come out of its door and go back in; the
## field operator walks in (room.gd).
class_name ControlRoomModel
extends RefCounted

## The render layer of the inside: the camera of someone inside sees only it (the plant is out of
## sight without windows), and the sun and the moon do not light it.
const INTERIOR_LAYER := 1 << 10
## The physics layer of the walls (as in field_mode.gd).
const WALL_LAYER := 2

## The top of the floor, over the plinth.
const FLOOR := 0.15
## The band of windows of the main room, from the floor: over the plates of the desks (2.05 m), under
## the ceiling.
const WINDOW_SILL := 2.3
const WINDOW_HEAD := 2.95
const PANE_W := 1.2
const MULLION := 0.2
## From the floor to the ceiling.
const HEIGHT := 3.0
## The top of the roof slab.
const ROOF := 3.65
## Exterior and interior walls.
const OUTER := 0.25
const INNER := 0.2
## The width a position takes along its wall, the depth of a desk, and the room left in a corner.
const POSITION_W := 1.8
const DESK_D := 0.8
const CORNER := 0.95
## The floor of the main room for each desk, at least, m2.
const AREA_PER_DESK := 9.0
## The depth of the corridor and the widths of the rooms beside the main room.
const CORRIDOR := 1.8
const EQUIPMENT_W := 4.2
const KITCHEN_W := 3.4
const RESTROOMS_W := 2.8
## The top of the seat of a chair, and where the eyes of someone sitting are: as high as the eyes
## of the realistic people sitting, a little in front of the middle of the seat (they lean forward).
const SEAT_H := 0.44
const EYES_H := 1.15
const EYES_FORWARD := 0.1

## The arrangement in use: what DWSIM sent, or a default one until it does.
static var layout: Dictionary = {}


## What the building is made from: the layout without the areas, which only change what the monitors
## and the cameras show.
static func building_key() -> String:
	var d := layout.duplicate()
	d.erase("areas")
	return JSON.stringify(d)

static var _mats := {}
static var _shaders := {}


## The arrangement in use, or the default one: eight positions of four monitors, a grid of 3 x 2
## camera screens.
static func current() -> Dictionary:
	if layout.get("positions", []) is Array and not (layout.get("positions", []) as Array).is_empty():
		return layout
	var p := []
	for i in 8:
		p.append({"unit": "", "monitors": 4})
	return {"positions": p, "cameras": [3, 2]}


## How many positions go on the back, the left and the right wall: at most four on each.
static func split(count: int) -> Array:
	var n := clampi(count, 1, 12)
	var back := mini(4, int(ceil(n / 3.0)))
	var rest := n - back
	var left := mini(4, int(ceil(rest / 2.0)))
	return [back, left, rest - left]


## The inside of the main room (width along x, depth along z), m.
static func main_room(lay: Dictionary) -> Vector2:
	var count := (lay.get("positions", []) as Array).size()
	var s := split(count)
	var w := maxf(6.0, int(s[0]) * POSITION_W + 2.0 * CORNER)
	var d := maxf(6.0, maxi(int(s[1]), int(s[2])) * POSITION_W + CORNER + 1.6)
	# at least AREA_PER_DESK for each desk (ISO 11064-3 puts a working position at 9 to 15 m2):
	# the room grows alike in both directions, and the centre stays free
	var need := AREA_PER_DESK * maxi(1, count)
	if w * d < need:
		var k := sqrt(need / (w * d))
		w = snappedf(w * k + 0.049, 0.1)
		d = snappedf(d * k + 0.049, 0.1)
	return Vector2(w, d)


## The inside of the whole building, m.
static func _inner(lay: Dictionary) -> Vector2:
	var m := main_room(lay)
	return Vector2(m.x + 3.0 * INNER + EQUIPMENT_W + KITCHEN_W + RESTROOMS_W, m.y + INNER + CORRIDOR)


## The outside of the building (x, z), m.
static func size(lay: Dictionary = {}) -> Vector2:
	var i := _inner(lay if not lay.is_empty() else current())
	return Vector2(i.x + 2.0 * OUTER, i.y + 2.0 * OUTER)


## Where the entrance is, outside, on the ground, in the building's own frame.
static func door(lay: Dictionary = {}) -> Vector3:
	var l := lay if not lay.is_empty() else current()
	var i := _inner(l)
	return Vector3(_entrance_x(l) - i.x / 2.0, 0.0, i.y / 2.0 + OUTER)


static func _entrance_x(lay: Dictionary) -> float:
	return main_room(lay).x + INNER / 2.0


# --- materials ----------------------------------------------------------------------------------

## A material of the building by its name (the same one every building shares).
static func material(key: String) -> Material:
	return _mat(key)


static func _mat(key: String) -> Material:
	if _mats.has(key):
		return _mats[key]
	var m := StandardMaterial3D.new()
	match key:
		"concrete":
			m.albedo_texture = load("res://assets/textures/concrete_albedo.jpg")
			m.albedo_color = Color(0.93, 0.9, 0.82)
			m.uv1_triplanar = true
			m.uv1_scale = Vector3.ONE / 2.0
		"roof":
			m.albedo_color = Color(0.66, 0.68, 0.7)
			m.metallic = 0.5
		"plinth":
			m.albedo_color = Color(0.55, 0.55, 0.53)
		"paint":
			m.albedo_color = Color(0.76, 0.75, 0.71)
			m.roughness = 0.9
		"accent":
			m.albedo_color = Color(0.32, 0.42, 0.52)
			m.roughness = 0.8
		"raised":
			m.albedo_texture = _tiles(0.6, Color(0.62, 0.64, 0.66), Color(0.5, 0.52, 0.55))
			m.uv1_triplanar = true
			m.uv1_scale = Vector3.ONE / 1.2
			# the sealed tiles of a raised floor shine a little under the lights
			m.roughness = 0.45
		"vinyl":
			m.albedo_texture = _tiles(1.0, Color(0.5, 0.47, 0.43), Color(0.46, 0.43, 0.4))
			m.uv1_triplanar = true
			m.uv1_scale = Vector3.ONE / 2.0
			m.roughness = 0.5
		"kitchen_floor":
			m.albedo_texture = _tiles(0.3, Color(0.82, 0.8, 0.76), Color(0.66, 0.64, 0.6))
			m.uv1_triplanar = true
			m.uv1_scale = Vector3.ONE / 0.6
			m.roughness = 0.35
		"ceiling":
			m.albedo_texture = _tiles(0.6, Color(0.8, 0.8, 0.79), Color(0.62, 0.62, 0.62))
			m.uv1_triplanar = true
			m.uv1_scale = Vector3.ONE / 1.2
			m.roughness = 1.0
		"desk":
			m.albedo_color = Color(0.86, 0.85, 0.82)
			m.roughness = 0.45
		"desk_edge":
			m.albedo_color = Color(0.2, 0.22, 0.25)
			m.roughness = 0.5
		"black":
			m.albedo_color = Color(0.05, 0.05, 0.06)
			m.roughness = 0.35
		"plastic":
			m.albedo_color = Color(0.16, 0.17, 0.19)
			m.roughness = 0.6
		"chair":
			m.albedo_color = Color(0.12, 0.14, 0.2)
			m.roughness = 0.85
		"steel":
			m.albedo_color = Color(0.6, 0.62, 0.64)
			m.metallic = 0.8
			m.roughness = 0.35
		"rack":
			m.albedo_color = Color(0.09, 0.1, 0.11)
			m.metallic = 0.5
			m.roughness = 0.5
		"cabinet":
			m.albedo_color = Color(0.78, 0.79, 0.78)
			m.metallic = 0.3
			m.roughness = 0.55
		"glass":
			m.albedo_color = Color(0.55, 0.65, 0.7, 0.25)
			m.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
			m.roughness = 0.05
			m.metallic = 0.3
		"module":
			m.albedo_color = Color(0.25, 0.42, 0.62)
			m.roughness = 0.6
		"door":
			m.albedo_color = Color(0.42, 0.45, 0.48)
			m.roughness = 0.6
		"wood":
			m.albedo_color = Color(0.62, 0.48, 0.34)
			m.roughness = 0.6
		"white":
			m.albedo_color = Color(0.94, 0.94, 0.93)
			m.roughness = 0.4
		"sink":
			m.albedo_color = Color(0.7, 0.72, 0.74)
			m.metallic = 0.9
			m.roughness = 0.25
		"panel_light":
			m.albedo_color = Color(1, 1, 1)
			m.emission_enabled = true
			m.emission = Color(1.0, 0.97, 0.92)
			m.emission_energy_multiplier = 1.1
		"screen_off":
			m.albedo_color = Color(0.02, 0.025, 0.03)
			m.roughness = 0.15
			m.metallic = 0.2
		"lamp":
			m.albedo_color = Color(1.0, 0.95, 0.85)
			m.emission_enabled = true
			m.emission = Color(1.0, 0.85, 0.55)
			m.emission_energy_multiplier = 0.0
			m.set_meta("night_glow", 2.5)
		"window_glass":
			m.albedo_color = Color(0.55, 0.68, 0.76, 0.22)
			m.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
			m.metallic = 0.4
			m.roughness = 0.04
			m.cull_mode = BaseMaterial3D.CULL_DISABLED
		"window_frame":
			m.albedo_color = Color(0.62, 0.64, 0.66)
			m.metallic = 0.7
			m.roughness = 0.35
		"window_glow":
			# the warm light of the room seen through the windows at night, from outside only (the
			# quad faces out, so the camera inside never sees it); added, so by day it adds nothing
			m.albedo_color = Color(0, 0, 0)
			m.blend_mode = BaseMaterial3D.BLEND_MODE_ADD
			m.emission_enabled = true
			m.emission = Color(1.0, 0.88, 0.62)
			m.emission_energy_multiplier = 0.0
			m.set_meta("night_glow", 0.9)
		"exit":
			m.albedo_color = Color(0.1, 0.6, 0.25)
			m.emission_enabled = true
			m.emission = Color(0.15, 0.85, 0.35)
			m.emission_energy_multiplier = 1.2
	_mats[key] = m
	return m


## A square grid of tiles as a small texture: one tile of `edge` metres a quarter of the picture.
static func _tiles(edge: float, fill: Color, line: Color) -> Texture2D:
	var n := 64
	var img := Image.create(n, n, false, Image.FORMAT_RGB8)
	img.fill(fill)
	for k in 2:
		var at := k * n / 2
		for i in n:
			img.set_pixel(at, i, line)
			img.set_pixel(i, at, line)
	img.generate_mipmaps()
	return ImageTexture.create_from_image(img)


## The material of the screens before they show anything: the glow of an idle screen.
static func screen_material(kind: String) -> Material:
	var key := "screen_" + kind
	if _mats.has(key):
		return _mats[key]
	var m := StandardMaterial3D.new()
	m.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	m.albedo_color = Color(0.07, 0.11, 0.16) if kind == "desk" else Color(0.05, 0.07, 0.06)
	_mats[key] = m
	return m


## The blinking lights of a rack: each little square blinks on its own, from a hash of where it is.
static func _leds() -> ShaderMaterial:
	if _shaders.has("leds"):
		return _shaders["leds"]
	var s := Shader.new()
	s.code = """
shader_type spatial;
render_mode unshaded;
uniform vec3 tint = vec3(0.2, 1.0, 0.35);
uniform float rate = 3.0;
void fragment() {
	vec2 cell = floor(UV * vec2(12.0, 40.0));
	vec2 f = fract(UV * vec2(12.0, 40.0));
	float h = fract(sin(dot(cell + floor(NODE_POSITION_WORLD.xz * 7.0), vec2(12.9898, 78.233))) * 43758.5453);
	float on = step(0.45, fract(h * 13.0 + floor(TIME * rate * (0.5 + h)) * 0.37));
	float dot_ = step(0.25, f.x) * step(f.x, 0.75) * step(0.3, f.y) * step(f.y, 0.7);
	vec3 amber = vec3(1.0, 0.65, 0.1);
	vec3 c = mix(tint, amber, step(0.85, h));
	ALBEDO = mix(vec3(0.03), c * (0.35 + 0.65 * on), dot_);
}
"""
	var m := ShaderMaterial.new()
	m.shader = s
	_shaders["leds"] = m
	return m


# --- boxes, batched -------------------------------------------------------------------------------

## The boxes of the building, gathered by material and layer, made into one mesh each at the end.
class Batch:
	var tools := {}
	var keys := {}
	var cube := BoxMesh.new()
	var rod := ControlRoomModel._cylinder()

	func add(mat_key: String, layers: int, xform: Transform3D) -> void:
		add_mesh(mat_key, layers, xform, cube)

	## A cylinder of diameter 1 and height 1 along y, scaled and placed by the transform.
	func add_round(mat_key: String, layers: int, xform: Transform3D) -> void:
		add_mesh(mat_key, layers, xform, rod)

	func add_mesh(mat_key: String, layers: int, xform: Transform3D, mesh: Mesh) -> void:
		var k := mat_key + "|" + str(layers)
		if not tools.has(k):
			var st := SurfaceTool.new()
			st.begin(Mesh.PRIMITIVE_TRIANGLES)
			tools[k] = st
			keys[k] = [mat_key, layers]
		(tools[k] as SurfaceTool).append_from(mesh, 0, xform)

	func commit(parent: Node3D) -> void:
		for k in tools.keys():
			var st: SurfaceTool = tools[k]
			var mi := MeshInstance3D.new()
			mi.name = "batch_" + str(keys[k][0])
			mi.mesh = st.commit()
			mi.material_override = ControlRoomModel._mat(str(keys[k][0]))
			mi.layers = int(keys[k][1])
			parent.add_child(mi)


## The transform of a box of a size centred at a point, turned about y.
static func _xf(size: Vector3, at: Vector3, yaw := 0.0) -> Transform3D:
	return Transform3D(Basis(Vector3.UP, yaw) * Basis.from_scale(size), at)


## The same with any turn: a box (or a cylinder) of a size in its own axes, turned by a basis.
static func _xb(size: Vector3, at: Vector3, turn: Basis) -> Transform3D:
	return Transform3D(turn * Basis.from_scale(size), at)


static func _cylinder() -> CylinderMesh:
	var c := CylinderMesh.new()
	c.top_radius = 0.5
	c.bottom_radius = 0.5
	c.height = 1.0
	c.radial_segments = 14
	c.rings = 1
	return c


## A wall or a piece of furniture someone walking cannot go through.
static func _solid(parent: Node3D, size: Vector3, at: Vector3, yaw := 0.0) -> void:
	var body := StaticBody3D.new()
	body.collision_layer = WALL_LAYER
	body.collision_mask = 0
	var cs := CollisionShape3D.new()
	var shape := BoxShape3D.new()
	shape.size = size
	cs.shape = shape
	body.add_child(cs)
	body.position = at
	body.rotation.y = yaw
	parent.add_child(body)


# --- the building ---------------------------------------------------------------------------------

## Draws the building under its parent and returns what the room keeper (room.gd) needs: the doors,
## the rooms, the seats of the operator positions with their screens, the camera screens and the
## lights. The inside hangs under a node named "interior", which the keeper shows only when someone
## is in or at the door.
static func build(parent: Node3D, lay: Dictionary = {}) -> Dictionary:
	var l := lay if not lay.is_empty() else current()
	var positions: Array = l.get("positions", [])
	var inner := _inner(l)
	var mr := main_room(l)
	# inner coordinates: x from the inside of the left wall, z from the inside of the back wall
	var origin := Vector3(-inner.x / 2.0, 0.0, -inner.y / 2.0)
	var outside := Batch.new()
	var inside := Batch.new()
	var shell := Node3D.new()
	shell.name = "shell"
	parent.add_child(shell)
	var interior := Node3D.new()
	interior.name = "interior"
	parent.add_child(interior)
	var solids := Node3D.new()
	solids.name = "solids"
	parent.add_child(solids)
	var both := 1 | INTERIOR_LAYER
	parent.add_to_group("control_room")
	var info := {"rooms": {}, "seats": [], "cameras": [], "lights": [], "leaves": [], "origin": origin, "windows": true,
		"floor": FLOOR, "inner": inner, "main": mr}

	# plinth, roof, parapet (all in the inner coordinates, moved to the centre at the end)
	var o := size(l)
	var mid := Vector3(inner.x / 2.0, 0.0, inner.y / 2.0)
	# the plinth: a band round the outer walls only, so it never meets the floor inside
	for k in [[Vector3(o.x + 1.2, FLOOR, 0.6), Vector3(0, FLOOR / 2.0, o.y / 2.0 + 0.3)], [Vector3(o.x + 1.2, FLOOR, 0.6), Vector3(0, FLOOR / 2.0, -o.y / 2.0 - 0.3)],
			[Vector3(0.6, FLOOR, o.y), Vector3(o.x / 2.0 + 0.3, FLOOR / 2.0, 0)], [Vector3(0.6, FLOOR, o.y), Vector3(-o.x / 2.0 - 0.3, FLOOR / 2.0, 0)]]:
		outside.add("plinth", 1, _xf(k[0], mid + (k[1] as Vector3)))
	outside.add("roof", 1, _xf(Vector3(o.x + 0.3, 0.2, o.y + 0.3), mid + Vector3(0, ROOF - 0.1, 0)))
	outside.add("concrete", 1, _xf(Vector3(o.x + 0.3, 0.35, 0.15), mid + Vector3(0, ROOF + 0.12, o.y / 2.0 + 0.08)))
	outside.add("concrete", 1, _xf(Vector3(o.x + 0.3, 0.35, 0.15), mid + Vector3(0, ROOF + 0.12, -o.y / 2.0 - 0.08)))
	outside.add("concrete", 1, _xf(Vector3(0.15, 0.35, o.y + 0.3), mid + Vector3(o.x / 2.0 + 0.08, ROOF + 0.12, 0)))
	outside.add("concrete", 1, _xf(Vector3(0.15, 0.35, o.y + 0.3), mid + Vector3(-o.x / 2.0 - 0.08, ROOF + 0.12, 0)))

	# the exterior walls, concrete outside and painted inside (a thin coat on the inner face)
	var wall_h := ROOF - 0.2
	var ex := _entrance_x(l)
	var ent := [ex - 0.65, ex + 0.65]
	var mr0 := main_room(l)
	var back_panes := _panes(0.0, mr0.x)
	var left_panes := _panes(0.0, mr0.y)
	_wall_x(outside, solids, -OUTER, inner.x + OUTER, -OUTER, 0.0, 0.0, wall_h, _band(back_panes), "concrete", both)
	_wall_x(outside, solids, -OUTER, inner.x + OUTER, inner.y, inner.y + OUTER, 0.0, wall_h, [ent], "concrete", both)
	_wall_z(outside, solids, -OUTER, 0.0, 0.0, inner.y, 0.0, wall_h, _band(left_panes), "concrete", both)
	_wall_z(outside, solids, inner.x, inner.x + OUTER, 0.0, inner.y, 0.0, wall_h, [], "concrete", both)
	# their inner faces painted, seen only from inside
	var lining := FLOOR + HEIGHT
	_wall_x(inside, null, 0.0, inner.x, 0.0, 0.012, FLOOR, lining, _band(back_panes), "paint", INTERIOR_LAYER)
	_wall_x(inside, null, 0.0, inner.x, inner.y - 0.012, inner.y, FLOOR, lining, [ent], "paint", INTERIOR_LAYER)
	_wall_z(inside, null, 0.0, 0.012, 0.0, inner.y, FLOOR, lining, _band(left_panes), "paint", INTERIOR_LAYER)
	_windows(outside, shell, back_panes, left_panes)
	_wall_z(inside, null, inner.x - 0.012, inner.x, 0.0, inner.y, FLOOR, lining, [], "paint", INTERIOR_LAYER)

	# floors and the ceiling
	var x_eq := mr.x + INNER
	var x_kit := x_eq + EQUIPMENT_W + INNER
	var x_wc := x_kit + KITCHEN_W + INNER
	_floor(inside, Rect2(0, 0, mr.x, mr.y), "raised")
	_floor(inside, Rect2(x_eq, 0, EQUIPMENT_W, mr.y), "raised")
	_floor(inside, Rect2(x_kit, 0, KITCHEN_W, mr.y), "kitchen_floor")
	_floor(inside, Rect2(0, mr.y, inner.x, inner.y - mr.y), "vinyl")
	inside.add("ceiling", INTERIOR_LAYER, _xf(Vector3(inner.x, 0.06, inner.y), Vector3(inner.x / 2.0, FLOOR + HEIGHT + 0.03, inner.y / 2.0)))
	# the ceiling also stops the camera that follows someone walking inside
	_solid(solids, Vector3(inner.x, 0.1, inner.y), Vector3(inner.x / 2.0, FLOOR + HEIGHT + 0.05, inner.y / 2.0))
	# the plenum between the ceiling and the roof, so the roof never shows from inside
	inside.add("plastic", INTERIOR_LAYER, _xf(Vector3(inner.x, 0.04, inner.y), Vector3(inner.x / 2.0, ROOF - 0.22, inner.y / 2.0)))

	# the walls between the rooms and the corridor, with their doors
	var main_door := [mr.x - 1.7, mr.x - 0.5]
	var eq_door := [x_eq + EQUIPMENT_W / 2.0 - 0.5, x_eq + EQUIPMENT_W / 2.0 + 0.5]
	var kit_door := [x_kit + KITCHEN_W / 2.0 - 0.5, x_kit + KITCHEN_W / 2.0 + 0.5]
	_wall_x(inside, solids, 0.0, inner.x, mr.y, mr.y + INNER, FLOOR, FLOOR + HEIGHT, [main_door, eq_door, kit_door], "paint", INTERIOR_LAYER)
	_wall_z(inside, solids, mr.x, mr.x + INNER, 0.0, mr.y, FLOOR, FLOOR + HEIGHT, [], "paint", INTERIOR_LAYER)
	_wall_z(inside, solids, x_kit - INNER, x_kit, 0.0, mr.y, FLOOR, FLOOR + HEIGHT, [], "paint", INTERIOR_LAYER)
	_wall_z(inside, solids, x_wc - INNER, x_wc, 0.0, mr.y, FLOOR, FLOOR + HEIGHT, [], "paint", INTERIOR_LAYER)
	# a band of the accent colour at the foot of the walls of the corridor
	inside.add("accent", INTERIOR_LAYER, _xf(Vector3(inner.x, 0.12, 0.02), Vector3(inner.x / 2.0, FLOOR + 0.06, inner.y - 0.01)))

	info["rooms"] = {
		"main": AABB(Vector3(0, 0, 0), Vector3(mr.x, HEIGHT + 1.0, mr.y)),
		"equipment": AABB(Vector3(x_eq, 0, 0), Vector3(EQUIPMENT_W, HEIGHT + 1.0, mr.y)),
		"kitchen": AABB(Vector3(x_kit, 0, 0), Vector3(KITCHEN_W, HEIGHT + 1.0, mr.y)),
		"corridor": AABB(Vector3(0, 0, mr.y), Vector3(inner.x, HEIGHT + 1.0, inner.y - mr.y)),
	}
	info["inside"] = AABB(Vector3(0, 0, 0), Vector3(inner.x, HEIGHT + 1.0, inner.y))

	_positions(inside, interior, solids, positions, mr, info)
	_cameras(inside, interior, l, mr, main_door, info)
	_equipment_room(inside, interior, solids, x_eq, mr.y)
	_kitchen(inside, interior, solids, x_kit, mr.y, info)
	_restrooms(inside, interior, x_wc, mr.y)
	_corridor(inside, interior, inner, mr.y, info)
	_lights(inside, interior, info)

	# the entrance: a door leaf that swings in, a lamp over it and the name of the building
	var leaf := Node3D.new()
	leaf.name = "entrance_leaf"
	leaf.position = Vector3(ent[0], FLOOR, inner.y + OUTER / 2.0)
	var leaf_mesh := MeshInstance3D.new()
	var lm := BoxMesh.new()
	lm.size = Vector3(1.28, 2.15, 0.05)
	leaf_mesh.mesh = lm
	leaf_mesh.material_override = _mat("door")
	leaf_mesh.position = Vector3(0.64, 1.075, 0)
	leaf_mesh.layers = both
	leaf.add_child(leaf_mesh)
	shell.add_child(leaf)
	info["leaves"].append(leaf)
	outside.add("door", 1, _xf(Vector3(1.5, 0.08, 0.3), Vector3(ex, FLOOR + 2.24, inner.y + OUTER + 0.1)))
	var lamp := MeshInstance3D.new()
	var lb := BoxMesh.new()
	lb.size = Vector3(0.5, 0.08, 0.2)
	lamp.mesh = lb
	lamp.material_override = _mat("lamp")
	lamp.position = Vector3(ex, FLOOR + 2.45, inner.y + OUTER + 0.1)
	lamp.add_to_group("night_glow")
	shell.add_child(lamp)
	var label := Label3D.new()
	label.text = "CONTROL ROOM"
	label.font_size = 64
	label.pixel_size = 0.01
	label.modulate = Color(0.15, 0.2, 0.3)
	label.position = Vector3(ex, FLOOR + 3.05, inner.y + OUTER + 0.02)
	shell.add_child(label)

	outside.commit(shell)
	inside.commit(interior)
	# everything kept in the building's own frame (centred), as its parent places it
	for c in [shell, interior, solids]:
		(c as Node3D).position = origin
	# what the keeper reads, in the building's own frame too
	for rk in (info["rooms"] as Dictionary).keys():
		var r: AABB = info["rooms"][rk]
		r.position += origin
		info["rooms"][rk] = r
	var all: AABB = info["inside"]
	all.position += origin
	info["inside"] = all
	for seat in info["seats"]:
		for k in ["chair", "stand", "eyes", "look"]:
			seat[k] = (seat[k] as Vector3) + origin
	if info.has("coffee"):
		info["coffee"] = (info["coffee"] as Vector3) + origin
	info["door"] = door(l)
	info["entrance_in"] = Vector3(ex, FLOOR, inner.y - 1.0) + origin
	parent.set_meta("room", info)
	return info


## A wall along x, from x0 to x1, between z0 and z1, from y0 to y1, with openings along x: [a, b] is
## a door of 2.15 m with the wall above it, [a, b, sill, head] a window.
static func _wall_x(b: Batch, solids: Node3D, x0: float, x1: float, z0: float, z1: float, y0: float, y1: float, gaps: Array, mat: String, layers: int) -> void:
	var cuts := gaps.duplicate()
	cuts.sort_custom(func(p, q): return float(p[0]) < float(q[0]))
	var at := x0
	var top := FLOOR + 2.15
	for g in cuts:
		_piece(b, solids, Vector3(at, y0, z0), Vector3(float(g[0]), y1, z1), mat, layers)
		if g.size() >= 4:
			# a window: the wall under its sill and over its head
			_piece(b, solids, Vector3(float(g[0]), y0, z0), Vector3(float(g[1]), float(g[2]), z1), mat, layers)
			_piece(b, solids, Vector3(float(g[0]), float(g[3]), z0), Vector3(float(g[1]), y1, z1), mat, layers, false)
		else:
			_piece(b, solids, Vector3(float(g[0]), top, z0), Vector3(float(g[1]), y1, z1), mat, layers, false)
		at = float(g[1])
	_piece(b, solids, Vector3(at, y0, z0), Vector3(x1, y1, z1), mat, layers)


## A wall along z, from z0 to z1, between x0 and x1; openings [[a, b]] along z.
static func _wall_z(b: Batch, solids: Node3D, x0: float, x1: float, z0: float, z1: float, y0: float, y1: float, gaps: Array, mat: String, layers: int) -> void:
	var at := z0
	var top := FLOOR + 2.15
	for g in gaps:
		_piece(b, solids, Vector3(x0, y0, at), Vector3(x1, y1, float(g[0])), mat, layers)
		if g.size() >= 4:
			_piece(b, solids, Vector3(x0, y0, float(g[0])), Vector3(x1, float(g[2]), float(g[1])), mat, layers)
			_piece(b, solids, Vector3(x0, float(g[3]), float(g[0])), Vector3(x1, y1, float(g[1])), mat, layers, false)
		else:
			_piece(b, solids, Vector3(x0, top, float(g[0])), Vector3(x1, y1, float(g[1])), mat, layers, false)
		at = float(g[1])
	_piece(b, solids, Vector3(x0, y0, at), Vector3(x1, y1, z1), mat, layers)


## The panes of the band of windows along a stretch of wall: [a, b] each, about PANE_W wide, with a
## mullion between two of them and 0.3 m of wall at each end.
static func _panes(a0: float, a1: float) -> Array:
	var span := a1 - a0 - 0.6
	var n := maxi(1, int(round((span + MULLION) / (PANE_W + MULLION))))
	var w := (span - (n - 1) * MULLION) / n
	var out := []
	for i in n:
		var a := a0 + 0.3 + i * (w + MULLION)
		out.append([a, a + w])
	return out


## The panes as openings of a wall, between the sill and the head of the band.
static func _band(panes: Array) -> Array:
	var out := []
	for p in panes:
		out.append([p[0], p[1], FLOOR + WINDOW_SILL, FLOOR + WINDOW_HEAD])
	return out


## The glass and the frame of each pane of the back and the left walls, an inner sill, and the glow
## that the windows give at night, seen from outside.
static func _windows(b: Batch, shell: Node3D, back: Array, left: Array) -> void:
	var lo := FLOOR + WINDOW_SILL
	var hi := FLOOR + WINDOW_HEAD
	var h := hi - lo
	var yc := (lo + hi) / 2.0
	var both := 1 | INTERIOR_LAYER
	for side in [["back", back], ["left", left]]:
		for p in side[1]:
			var a: float = p[0]
			var c: float = p[1]
			var w := c - a
			var mid := (a + c) / 2.0
			# along the wall: x for the back wall (in its middle, z = -OUTER / 2), z for the left one
			var turn := Basis.IDENTITY if side[0] == "back" else Basis(Vector3.UP, PI / 2.0)
			var at := Vector3(mid, yc, -OUTER / 2.0) if side[0] == "back" else Vector3(-OUTER / 2.0, yc, mid)
			var inward := Vector3(0, 0, 1) if side[0] == "back" else Vector3(1, 0, 0)
			b.add("window_glass", both, _xb(Vector3(w, h, 0.012), at, turn))
			for e in [[Vector3(w + 0.06, 0.05, 0.08), Vector3(0, h / 2.0, 0)], [Vector3(w + 0.06, 0.05, 0.08), Vector3(0, -h / 2.0, 0)],
					[Vector3(0.05, h, 0.08), Vector3(-w / 2.0, 0, 0)], [Vector3(0.05, h, 0.08), Vector3(w / 2.0, 0, 0)]]:
				b.add("window_frame", both, _xb(e[0], at + turn * (e[1] as Vector3), turn))
			# the inner sill
			b.add("white", INTERIOR_LAYER, _xb(Vector3(w + 0.1, 0.03, 0.16), at + inward * (OUTER / 2.0 + 0.06) + Vector3(0, -h / 2.0 - 0.015, 0), turn))
			var glow := MeshInstance3D.new()
			var q := QuadMesh.new()
			q.size = Vector2(w, h)
			glow.mesh = q
			glow.material_override = _mat("window_glow")
			# the quad faces out of the wall, a little outside its outer face
			glow.transform = Transform3D(turn * Basis(Vector3.UP, PI), at - inward * (OUTER / 2.0 + 0.006))
			glow.layers = 1
			glow.add_to_group("night_glow")
			shell.add_child(glow)


## A box between two corners, solid unless it is above the heads (the lintel over a door).
static func _piece(b: Batch, solids: Node3D, lo: Vector3, hi: Vector3, mat: String, layers: int, solid := true) -> void:
	var s := hi - lo
	if s.x <= 0.01 or s.y <= 0.01 or s.z <= 0.01:
		return
	var c := (lo + hi) / 2.0
	b.add(mat, layers, _xf(s, c))
	if solid and solids != null:
		_solid(solids, s, c)


static func _floor(b: Batch, r: Rect2, mat: String) -> void:
	b.add(mat, INTERIOR_LAYER, _xf(Vector3(r.size.x, 0.04, r.size.y), Vector3(r.position.x + r.size.x / 2.0, FLOOR - 0.02, r.position.y + r.size.y / 2.0)))


# --- the main room --------------------------------------------------------------------------------

## The frames of the positions: each one at the middle of its desk on the wall, its +z into the room.
static func position_frames(count: int, mr: Vector2) -> Array:
	var s := split(count)
	var frames := []
	var back: int = s[0]
	var x0 := (mr.x - back * POSITION_W) / 2.0
	for k in back:
		frames.append(Transform3D(Basis.IDENTITY, Vector3(x0 + POSITION_W * (k + 0.5), 0, 0)))
	for k in int(s[1]):
		frames.append(Transform3D(Basis(Vector3.UP, PI / 2.0), Vector3(0, 0, CORNER + POSITION_W * (k + 0.5))))
	for k in int(s[2]):
		frames.append(Transform3D(Basis(Vector3.UP, -PI / 2.0), Vector3(mr.x, 0, CORNER + POSITION_W * (k + 0.5))))
	return frames


static func _positions(b: Batch, interior: Node3D, solids: Node3D, positions: Array, mr: Vector2, info: Dictionary) -> void:
	var frames := position_frames(positions.size(), mr)
	for i in frames.size():
		var f: Transform3D = frames[i]
		f.origin.y = FLOOR
		var p: Dictionary = positions[i] if positions[i] is Dictionary else {}
		var n := clampi(int(p.get("monitors", 4)), 2, 4)
		# the desk: top, front panel, a cabinet at each end, a dark edge
		b.add("desk", INTERIOR_LAYER, f * _xf(Vector3(POSITION_W - 0.1, 0.04, DESK_D), Vector3(0, 0.72, DESK_D / 2.0)))
		b.add("desk_edge", INTERIOR_LAYER, f * _xf(Vector3(POSITION_W - 0.1, 0.05, 0.03), Vector3(0, 0.715, DESK_D + 0.005)))
		b.add("desk", INTERIOR_LAYER, f * _xf(Vector3(POSITION_W - 0.1, 0.6, 0.03), Vector3(0, 0.38, 0.1)))
		for side in [-1.0, 1.0]:
			b.add("plastic", INTERIOR_LAYER, f * _xf(Vector3(0.42, 0.68, DESK_D - 0.1), Vector3(side * (POSITION_W / 2.0 - 0.27), 0.36, DESK_D / 2.0)))
		var desk_box := f * _xf(Vector3(POSITION_W - 0.1, 0.76, DESK_D), Vector3(0, 0.38, DESK_D / 2.0))
		_solid(solids, Vector3(POSITION_W - 0.1, 0.76, DESK_D), desk_box.origin, f.basis.get_euler().y)
		# the monitors on their arms, a keyboard, a mouse and a phone
		var screens := []
		for m in _monitor_spots(n):
			var at: Vector3 = m[0]
			var yaw: float = m[1]
			var tilt: float = m[2] if m.size() > 2 else 0.0
			var mf := f * Transform3D(Basis(Vector3.UP, yaw) * Basis(Vector3.RIGHT, tilt), at)
			b.add("black", INTERIOR_LAYER, mf * _xf(Vector3(0.565, 0.345, 0.035), Vector3.ZERO))
			b.add("plastic", INTERIOR_LAYER, mf * _xf(Vector3(0.05, 0.05, 0.12), Vector3(0, 0, -0.07)))
			var q := QuadMesh.new()
			q.size = Vector2(0.53, 0.3)
			var screen := MeshInstance3D.new()
			screen.mesh = q
			screen.material_override = screen_material("desk")
			screen.transform = mf * Transform3D(Basis.IDENTITY, Vector3(0, 0.005, 0.0185))
			screen.layers = INTERIOR_LAYER
			interior.add_child(screen)
			screens.append(screen)
		b.add("plastic", INTERIOR_LAYER, f * _xf(Vector3(0.1, 0.5, 0.06), Vector3(0, 0.98, 0.17)))
		b.add("plastic", INTERIOR_LAYER, f * _xf(Vector3(0.3, 0.02, 0.2), Vector3(0, 0.75, 0.19)))
		b.add("plastic", INTERIOR_LAYER, f * _xf(Vector3(0.45, 0.02, 0.15), Vector3(0, 0.75, 0.5)))
		b.add("plastic", INTERIOR_LAYER, f * _xf(Vector3(0.06, 0.025, 0.1), Vector3(0.32, 0.75, 0.5)))
		b.add("plastic", INTERIOR_LAYER, f * _xf(Vector3(0.2, 0.07, 0.18), Vector3(-0.66, 0.775, 0.5)))
		# the hardware of the desk: the alarm beacon on its post at the back corner, the acknowledge
		# button and the emergency button under its clear cover at the front corner
		var hw := _hardware(interior, b, f)
		# the chair, pushed in a little
		var chair_at := Vector3(0, 0, DESK_D + 0.42)
		_chair(b, f * Transform3D(Basis.IDENTITY, chair_at))
		# the plate with the unit over the desk
		var plate := Label3D.new()
		var unit := str(p.get("unit", "")).strip_edges()
		plate.text = unit if unit != "" else String(TranslationServer.translate("Console %d")) % (i + 1)
		plate.font_size = 48
		plate.pixel_size = 0.004
		plate.outline_size = 0
		plate.modulate = Color(0.12, 0.16, 0.22)
		plate.transform = f * Transform3D(Basis.IDENTITY, Vector3(0, 2.05, 0.03))
		plate.layers = INTERIOR_LAYER
		interior.add_child(plate)
		# the plate is as wide as its name, up to the width of the desk
		var text_w := plate.text.length() * 0.096
		var plate_w := clampf(text_w + 0.3, 1.1, POSITION_W - 0.1)
		if text_w > plate_w - 0.2:
			# a long name gets smaller letters, so it stays on its plate
			plate.pixel_size *= (plate_w - 0.2) / text_w
		b.add("white", INTERIOR_LAYER, f * _xf(Vector3(plate_w, 0.24, 0.02), Vector3(0, 2.05, 0.012)))
		info["seats"].append({
			"index": i, "unit": plate.text, "screens": screens,
			"chair": f * chair_at, "stand": f * Vector3(0, 0, DESK_D + 1.0),
			"face": -(f.basis * Vector3(0, 0, 1)), "eyes": f * Vector3(0, EYES_H, DESK_D + 0.42 - EYES_FORWARD),
			"look": f * Vector3(0, 1.12, 0.12),
			"beacon_red": hw["red"], "beacon_amber": hw["amber"], "ack": hw["ack"], "esd": hw["esd"], "esd_cover": hw["cover"]})


## The beacon, the acknowledge button and the emergency button of a desk, in the frame of its position.
static func _hardware(interior: Node3D, b: Batch, f: Transform3D) -> Dictionary:
	var out := {}
	var post := Vector3(POSITION_W / 2.0 - 0.14, 0.74, 0.12)
	b.add("steel", INTERIOR_LAYER, f * _xf(Vector3(0.025, 0.5, 0.025), post + Vector3(0, 0.25, 0)))
	for k in [["amber", Color(1.0, 0.62, 0.1), 0.53], ["red", Color(1.0, 0.12, 0.08), 0.62]]:
		var m := StandardMaterial3D.new()
		m.albedo_color = (k[1] as Color).darkened(0.55)
		m.emission_enabled = true
		m.emission = k[1]
		m.emission_energy_multiplier = 0.0
		var cyl := CylinderMesh.new()
		cyl.top_radius = 0.035
		cyl.bottom_radius = 0.035
		cyl.height = 0.085
		var mi := MeshInstance3D.new()
		mi.mesh = cyl
		mi.material_override = m
		mi.transform = f * Transform3D(Basis.IDENTITY, post + Vector3(0, float(k[2]), 0))
		mi.layers = INTERIOR_LAYER
		interior.add_child(mi)
		out[k[0]] = mi
	# the buttons on a small plate at the front right of the desk
	var plate := Vector3(POSITION_W / 2.0 - 0.33, 0.745, DESK_D - 0.17)
	b.add("plastic", INTERIOR_LAYER, f * _xf(Vector3(0.26, 0.03, 0.12), plate))
	var ack := _round_button(Color(1.0, 0.82, 0.1), 0.028)
	ack.transform = f * Transform3D(Basis.IDENTITY, plate + Vector3(-0.06, 0.025, 0))
	interior.add_child(ack)
	out["ack"] = ack
	var esd := _round_button(Color(0.85, 0.06, 0.04), 0.032)
	esd.transform = f * Transform3D(Basis.IDENTITY, plate + Vector3(0.06, 0.025, 0))
	interior.add_child(esd)
	out["esd"] = esd
	# the clear cover over the emergency button, hinged at its back edge
	var hinge := Node3D.new()
	hinge.transform = f * Transform3D(Basis.IDENTITY, plate + Vector3(0.06, 0.06, -0.045))
	var cover := MeshInstance3D.new()
	var cm := BoxMesh.new()
	cm.size = Vector3(0.09, 0.05, 0.09)
	cover.mesh = cm
	cover.material_override = _mat("glass")
	cover.position = Vector3(0, -0.02, 0.045)
	cover.layers = INTERIOR_LAYER
	hinge.add_child(cover)
	interior.add_child(hinge)
	out["cover"] = hinge
	# the radio to the field on its charger, at the front left of the desk
	var dock := Vector3(-POSITION_W / 2.0 + 0.2, 0.745, DESK_D - 0.16)
	b.add("plastic", INTERIOR_LAYER, f * _xf(Vector3(0.09, 0.035, 0.08), dock))
	b.add("steel", INTERIOR_LAYER, f * _xf(Vector3(0.06, 0.15, 0.035), dock + Vector3(0, 0.09, 0)))
	b.add("steel", INTERIOR_LAYER, f * _xf(Vector3(0.01, 0.09, 0.01), dock + Vector3(0.018, 0.2, 0)))
	return out


static func _round_button(colour: Color, radius: float) -> MeshInstance3D:
	var m := StandardMaterial3D.new()
	m.albedo_color = colour
	m.roughness = 0.35
	m.emission_enabled = true
	m.emission = colour
	m.emission_energy_multiplier = 0.15
	var cyl := CylinderMesh.new()
	cyl.top_radius = radius
	cyl.bottom_radius = radius
	cyl.height = 0.025
	var mi := MeshInstance3D.new()
	mi.mesh = cyl
	mi.material_override = m
	mi.layers = INTERIOR_LAYER
	return mi


## Where the monitors of a desk go, in the frame of the position: [centre, turn about y].
static func _monitor_spots(n: int) -> Array:
	match n:
		2:
			return [[Vector3(-0.3, 1.02, 0.3), 0.12], [Vector3(0.3, 1.02, 0.3), -0.12]]
		3:
			return [[Vector3(-0.6, 1.02, 0.36), 0.3], [Vector3(0, 1.02, 0.3), 0.0], [Vector3(0.6, 1.02, 0.36), -0.3]]
	# 2 x 2: about 0.85 m from the eyes; the upper row leans towards them
	return [[Vector3(-0.3, 0.95, 0.3), 0.12], [Vector3(0.3, 0.95, 0.3), -0.12],
		[Vector3(-0.3, 1.29, 0.29), 0.12, 0.17], [Vector3(0.3, 1.29, 0.29), -0.12, 0.17]]


## The chair of a control room, made for sitting round the clock: a five-star base on castors, the
## gas column under the tilt mechanism, a seat with a rounded front edge, a high back that leans
## back a little with its lumbar pad, a headrest, and two T-shaped arms set wide of the body. The
## frame of the chair has +z behind the seat (the desk is towards -z).
static func _chair(b: Batch, f: Transform3D) -> void:
	var L := INTERIOR_LAYER
	var side_x := Vector3(1, 0, 0)
	# the star: a hub, five legs that slope down to the castors
	b.add_round("plastic", L, f * _xf(Vector3(0.1, 0.05, 0.1), Vector3(0, 0.1, 0)))
	for k in 5:
		var a := TAU * (k + 0.5) / 5.0
		var dir := Vector3(sin(a), 0, cos(a))
		var leg := Basis(Vector3.UP, a) * Basis(Vector3.RIGHT, 0.1)
		b.add("plastic", L, f * _xb(Vector3(0.045, 0.03, 0.3), dir * 0.17 + Vector3(0, 0.085, 0), leg))
		var caster := dir * 0.31 + Vector3(0, 0.032, 0)
		b.add_round("black", L, f * _xb(Vector3(0.056, 0.03, 0.056), caster, Basis(Vector3.UP, a) * Basis(Vector3.FORWARD, PI / 2.0)))
		b.add("plastic", L, f * _xf(Vector3(0.03, 0.03, 0.04), caster + Vector3(0, 0.035, 0), a))
	# the column: the housing and the piston
	b.add_round("plastic", L, f * _xf(Vector3(0.06, 0.2, 0.06), Vector3(0, 0.2, 0)))
	b.add_round("steel", L, f * _xf(Vector3(0.036, SEAT_H - 0.4, 0.036), Vector3(0, (SEAT_H + 0.2) / 2.0, 0)))
	b.add("plastic", L, f * _xf(Vector3(0.24, 0.05, 0.26), Vector3(0, SEAT_H - 0.105, 0.01)))
	# the seat: the shell, the cushion and its rounded front edge (top at SEAT_H)
	b.add("plastic", L, f * _xf(Vector3(0.5, 0.025, 0.47), Vector3(0, SEAT_H - 0.075, 0.0)))
	b.add("chair", L, f * _xf(Vector3(0.49, 0.062, 0.42), Vector3(0, SEAT_H - 0.031, 0.02)))
	b.add_round("chair", L, f * _xb(Vector3(0.062, 0.49, 0.062), Vector3(0, SEAT_H - 0.031, -0.19), Basis(Vector3.BACK, PI / 2.0)))
	# the back: a steel spine from under the seat, the back leaning back 4.5 degrees, the lumbar pad
	# that meets the small of the back of someone sitting
	var lean := Basis(Vector3.RIGHT, 0.08)
	b.add("steel", L, f * _xf(Vector3(0.06, 0.03, 0.2), Vector3(0, SEAT_H - 0.1, 0.2)))
	b.add("steel", L, f * _xb(Vector3(0.06, 0.34, 0.025), Vector3(0, SEAT_H + 0.04, 0.3), lean))
	var back_at := Vector3(0, SEAT_H + 0.4, 0.285)
	b.add("chair", L, f * _xb(Vector3(0.46, 0.6, 0.07), back_at, lean))
	b.add("plastic", L, f * _xb(Vector3(0.44, 0.58, 0.02), back_at + lean * Vector3(0, 0, 0.045), lean))
	b.add("chair", L, f * _xb(Vector3(0.38, 0.14, 0.06), back_at + lean * Vector3(0, -0.19, -0.065), lean))
	# the headrest on its stem
	var head_at := back_at + lean * Vector3(0, 0.42, 0.0)
	b.add("steel", L, f * _xb(Vector3(0.04, 0.14, 0.02), back_at + lean * Vector3(0, 0.33, 0.045), lean))
	b.add("chair", L, f * _xb(Vector3(0.28, 0.14, 0.07), head_at, lean))
	# the arms: a bracket under the seat, the post and a short pad, wide of the body so that the
	# forearms of someone with the hands in the lap pass clear of them
	for sx in [-1.0, 1.0]:
		b.add("plastic", L, f * _xf(Vector3(0.2, 0.03, 0.05), side_x * sx * 0.215 + Vector3(0, SEAT_H - 0.09, 0.08)))
		b.add("plastic", L, f * _xf(Vector3(0.035, 0.26, 0.05), side_x * sx * 0.31 + Vector3(0, SEAT_H + 0.04, 0.08)))
		b.add("chair", L, f * _xf(Vector3(0.075, 0.03, 0.22), side_x * sx * 0.31 + Vector3(0, SEAT_H + 0.185, 0.03)))


## The camera screens on the front wall of the main room, beside the door, and the clock over it.
static func _cameras(b: Batch, interior: Node3D, lay: Dictionary, mr: Vector2, main_door: Array, info: Dictionary) -> void:
	var cams: Array = lay.get("cameras", [3, 2])
	var cols := clampi(int(cams[0]) if cams.size() > 0 else 3, 1, 3)
	var rows := clampi(int(cams[1]) if cams.size() > 1 else 2, 1, 3)
	var x_left := 0.9
	var x_right: float = float(main_door[0]) - 0.4
	var xc := (x_left + x_right) / 2.0
	var z := mr.y - 0.04
	var k := 0
	for r in rows:
		for c in cols:
			k += 1
			var at := Vector3(xc + (c - (cols - 1) / 2.0) * 1.02, FLOOR + 1.6 + r * 0.6, z)
			var face := Transform3D(Basis(Vector3.UP, PI), at)
			b.add("black", INTERIOR_LAYER, face * _xf(Vector3(0.98, 0.58, 0.05), Vector3.ZERO))
			var q := QuadMesh.new()
			q.size = Vector2(0.94, 0.53)
			var screen := MeshInstance3D.new()
			screen.mesh = q
			screen.material_override = screen_material("camera")
			screen.transform = face * Transform3D(Basis.IDENTITY, Vector3(0, 0, 0.027))
			screen.layers = INTERIOR_LAYER
			interior.add_child(screen)
			var tag := Label3D.new()
			tag.text = "CAM %02d" % k
			tag.font_size = 24
			tag.pixel_size = 0.0015
			tag.modulate = Color(0.85, 0.9, 0.85)
			tag.outline_size = 0
			tag.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
			tag.transform = face * Transform3D(Basis.IDENTITY, Vector3(-0.43, 0.22, 0.03))
			tag.layers = INTERIOR_LAYER
			interior.add_child(tag)
			info["cameras"].append(screen)
			if not info.has("camera_tags"):
				info["camera_tags"] = []
			info["camera_tags"].append(tag)
	# the clock over the door
	var door_x := (float(main_door[0]) + float(main_door[1])) / 2.0
	var clock_at := Transform3D(Basis(Vector3.UP, PI), Vector3(door_x, FLOOR + 2.55, mr.y - 0.03))
	b.add("black", INTERIOR_LAYER, clock_at * _xf(Vector3(0.7, 0.26, 0.05), Vector3.ZERO))
	var clock := Label3D.new()
	clock.name = "clock"
	clock.text = "--:--"
	clock.font_size = 96
	clock.pixel_size = 0.0018
	clock.modulate = Color(1.0, 0.25, 0.15)
	clock.outline_size = 0
	clock.transform = clock_at * Transform3D(Basis.IDENTITY, Vector3(0, 0, 0.03))
	clock.layers = INTERIOR_LAYER
	interior.add_child(clock)
	info["clock"] = clock


# --- the other rooms ------------------------------------------------------------------------------

## Two rows of cabinets along the room: servers on the left, controllers (PLC) behind glass on the
## right, the cooling unit at the back wall.
static func _equipment_room(b: Batch, interior: Node3D, solids: Node3D, x0: float, depth: float) -> void:
	var count := int(floor((depth - 2.6) / 0.6))
	var z0 := 1.2
	for row in 2:
		var x := x0 + (0.55 if row == 0 else EQUIPMENT_W - 0.55)
		var facing := 1.0 if row == 0 else -1.0
		for k in count:
			var at := Vector3(x, FLOOR + 1.0, z0 + 0.3 + k * 0.6)
			var front := at + Vector3(facing * 0.505, 0, 0)
			if row == 0:
				b.add("rack", INTERIOR_LAYER, _xf(Vector3(1.0, 2.0, 0.58), at))
			else:
				# the body stands back from the door, so the rail shows behind the glass in its frame
				b.add("cabinet", INTERIOR_LAYER, _xf(Vector3(0.84, 2.0, 0.58), at - Vector3(facing * 0.08, 0, 0)))
				for side in [-1.0, 1.0]:
					b.add("cabinet", INTERIOR_LAYER, _xf(Vector3(0.17, 2.0, 0.03), at + Vector3(facing * 0.415, 0, side * 0.275)))
				b.add("cabinet", INTERIOR_LAYER, _xf(Vector3(0.17, 0.08, 0.58), at + Vector3(facing * 0.415, 0.96, 0)))
				b.add("cabinet", INTERIOR_LAYER, _xf(Vector3(0.17, 0.08, 0.58), at + Vector3(facing * 0.415, -0.96, 0)))
			if row == 0:
				# the perforated door of a server rack, the lights of the servers behind it
				var leds := MeshInstance3D.new()
				var q := QuadMesh.new()
				q.size = Vector2(0.44, 1.6)
				leds.mesh = q
				leds.material_override = _leds()
				leds.transform = Transform3D(Basis(Vector3.UP, facing * PI / 2.0), front)
				leds.layers = INTERIOR_LAYER
				interior.add_child(leds)
			else:
				# the controller modules on their rail, seen through the glass
				for m in 6:
					b.add("module", INTERIOR_LAYER, _xf(Vector3(0.12, 0.14, 0.045), front + Vector3(-facing * 0.08, 0.35, -0.2 + m * 0.08)))
				b.add("steel", INTERIOR_LAYER, _xf(Vector3(0.05, 0.03, 0.5), front + Vector3(-facing * 0.12, 0.27, 0)))
				for m in 8:
					b.add("plastic", INTERIOR_LAYER, _xf(Vector3(0.08, 0.06, 0.03), front + Vector3(-facing * 0.08, -0.2, -0.22 + m * 0.063)))
				b.add("glass", INTERIOR_LAYER, _xf(Vector3(0.01, 1.8, 0.52), front + Vector3(facing * 0.01, 0, 0)))
		var length := count * 0.6
		_solid(solids, Vector3(1.0, 2.0, length), Vector3(x, FLOOR + 1.0, z0 + length / 2.0))
	# the precision air conditioner at the back
	var ac := Vector3(x0 + EQUIPMENT_W / 2.0, FLOOR + 0.95, 0.45)
	b.add("white", INTERIOR_LAYER, _xf(Vector3(1.6, 1.9, 0.8), ac))
	b.add("plastic", INTERIOR_LAYER, _xf(Vector3(1.4, 0.5, 0.02), ac + Vector3(0, 0.5, 0.41)))
	_solid(solids, Vector3(1.6, 1.9, 0.8), ac)


## A counter with the sink, the coffee machine and the microwave along the back wall, cupboards over
## it, the fridge in the corner, and a table with four chairs.
static func _kitchen(b: Batch, interior: Node3D, solids: Node3D, x0: float, depth: float, info: Dictionary) -> void:
	var counter_w := KITCHEN_W - 0.8
	var cc := Vector3(x0 + counter_w / 2.0, FLOOR + 0.45, 0.3)
	b.add("white", INTERIOR_LAYER, _xf(Vector3(counter_w, 0.86, 0.6), cc))
	b.add("desk_edge", INTERIOR_LAYER, _xf(Vector3(counter_w + 0.02, 0.04, 0.62), cc + Vector3(0, 0.45, 0)))
	b.add("sink", INTERIOR_LAYER, _xf(Vector3(0.5, 0.02, 0.4), cc + Vector3(-0.5, 0.475, 0)))
	b.add("sink", INTERIOR_LAYER, _xf(Vector3(0.03, 0.3, 0.03), cc + Vector3(-0.5, 0.62, -0.22)))
	b.add("black", INTERIOR_LAYER, _xf(Vector3(0.28, 0.38, 0.32), cc + Vector3(0.35, 0.66, -0.05)))
	b.add("steel", INTERIOR_LAYER, _xf(Vector3(0.48, 0.28, 0.36), cc + Vector3(0.85, 0.61, -0.05)))
	b.add("white", INTERIOR_LAYER, _xf(Vector3(counter_w, 0.7, 0.35), cc + Vector3(0, 1.4, -0.12)))
	_solid(solids, Vector3(counter_w, 0.9, 0.6), cc)
	var fridge := Vector3(x0 + KITCHEN_W - 0.4, FLOOR + 0.9, 0.38)
	b.add("steel", INTERIOR_LAYER, _xf(Vector3(0.7, 1.8, 0.7), fridge))
	b.add("plastic", INTERIOR_LAYER, _xf(Vector3(0.03, 0.5, 0.03), fridge + Vector3(-0.28, 0.25, 0.36)))
	_solid(solids, Vector3(0.7, 1.8, 0.7), fridge)
	var table := Vector3(x0 + KITCHEN_W / 2.0, FLOOR, depth / 2.0 + 0.4)
	b.add("wood", INTERIOR_LAYER, _xf(Vector3(1.2, 0.04, 0.8), table + Vector3(0, 0.74, 0)))
	for sx in [-0.52, 0.52]:
		for sz in [-0.32, 0.32]:
			b.add("steel", INTERIOR_LAYER, _xf(Vector3(0.04, 0.72, 0.04), table + Vector3(sx, 0.36, sz)))
	_solid(solids, Vector3(1.2, 0.76, 0.8), table + Vector3(0, 0.38, 0))
	for side in [-1.0, 1.0]:
		for sx in [-0.3, 0.3]:
			var seat := table + Vector3(sx, 0, side * 0.62)
			b.add("wood", INTERIOR_LAYER, _xf(Vector3(0.4, 0.04, 0.4), seat + Vector3(0, 0.45, 0)))
			b.add("wood", INTERIOR_LAYER, _xf(Vector3(0.4, 0.42, 0.03), seat + Vector3(0, 0.68, side * 0.19)))
			for lx in [-0.17, 0.17]:
				for lz in [-0.17, 0.17]:
					b.add("steel", INTERIOR_LAYER, _xf(Vector3(0.025, 0.45, 0.025), seat + Vector3(lx, 0.225, lz)))
	info["coffee"] = Vector3(cc.x + 0.35, 0, 0.95)


## The doors of the two restrooms, closed, with their signs; what is behind them is not drawn.
static func _restrooms(b: Batch, interior: Node3D, x0: float, depth: float) -> void:
	for k in 2:
		var xc := x0 + RESTROOMS_W * (k + 0.5) / 2.0
		var at := Vector3(xc, FLOOR + 1.05, depth + INNER + 0.012)
		b.add("door", INTERIOR_LAYER, _xf(Vector3(0.8, 2.1, 0.025), at))
		b.add("steel", INTERIOR_LAYER, _xf(Vector3(0.12, 0.025, 0.04), at + Vector3(0.28, 0, 0.02)))
		var sign := Label3D.new()
		sign.text = "WC"
		sign.font_size = 48
		sign.pixel_size = 0.003
		sign.modulate = Color(0.95, 0.95, 0.95)
		sign.outline_size = 0
		sign.position = at + Vector3(0, 0.6, 0.02)
		sign.layers = INTERIOR_LAYER
		interior.add_child(sign)
		b.add("accent", INTERIOR_LAYER, _xf(Vector3(0.24, 0.16, 0.01), at + Vector3(0, 0.6, 0.015)))


## The corridor: an extinguisher by the main room door, the exit sign over the entrance.
static func _corridor(b: Batch, interior: Node3D, inner: Vector2, depth: float, info: Dictionary) -> void:
	var ex: float = (info["main"] as Vector2).x + INNER / 2.0
	var sign_at := Vector3(ex, FLOOR + 2.4, inner.y - 0.03)
	b.add("exit", INTERIOR_LAYER, _xf(Vector3(0.4, 0.16, 0.03), sign_at))
	var exit := Label3D.new()
	exit.text = TranslationServer.translate("EXIT")
	exit.font_size = 40
	exit.pixel_size = 0.0025
	exit.modulate = Color(1, 1, 1)
	exit.outline_size = 0
	exit.transform = Transform3D(Basis(Vector3.UP, PI), sign_at + Vector3(0, 0, -0.02))
	exit.layers = INTERIOR_LAYER
	interior.add_child(exit)
	var ext_at := Vector3(0.6, FLOOR, depth + INNER + 0.15)
	var path := "res://assets/models/polyhaven/korean_fire_extinguisher_01/korean_fire_extinguisher_01.gltf"
	if not ResourceLoader.exists(path):
		path = path.get_basename() + ".glb"
	if ResourceLoader.exists(path):
		var ps := load(path) as PackedScene
		if ps != null:
			var n: Node3D = ps.instantiate()
			n.position = ext_at
			for m in n.find_children("*", "MeshInstance3D", true, false):
				(m as MeshInstance3D).layers = INTERIOR_LAYER
			interior.add_child(n)
			return
	b.add("exit", INTERIOR_LAYER, _xf(Vector3(0.16, 0.5, 0.16), ext_at + Vector3(0, 0.25, 0)))


## Light panels in the ceiling of each room, and a few lights without shadows that light the inside
## only.
static func _lights(b: Batch, interior: Node3D, info: Dictionary) -> void:
	var rooms: Dictionary = info["rooms"]
	for rk in rooms.keys():
		var r: AABB = rooms[rk]
		var nx := maxi(1, int(round(r.size.x / 3.0)))
		var nz := maxi(1, int(round(r.size.z / 3.0)))
		for i in nx:
			for k in nz:
				var at := Vector3(r.position.x + r.size.x * (i + 0.5) / nx, FLOOR + HEIGHT - 0.01, r.position.z + r.size.z * (k + 0.5) / nz)
				b.add("panel_light", INTERIOR_LAYER, _xf(Vector3(0.6, 0.02, 1.2) if rk != "corridor" else Vector3(1.2, 0.02, 0.6), at))
		var lights := 4 if rk == "main" else 1
		var spots := [Vector3(0.5, 0, 0.5)] if lights == 1 else [Vector3(0.28, 0, 0.3), Vector3(0.72, 0, 0.3), Vector3(0.28, 0, 0.72), Vector3(0.72, 0, 0.72)]
		if rk == "corridor":
			spots = [Vector3(0.25, 0, 0.5), Vector3(0.75, 0, 0.5)]
		for s in spots:
			var light := OmniLight3D.new()
			light.position = Vector3(r.position.x + r.size.x * s.x, FLOOR + HEIGHT - 0.35, r.position.z + r.size.z * s.z)
			light.omni_range = maxf(r.size.x, r.size.z) * (0.75 if lights > 1 else 1.0) + 1.0
			light.omni_attenuation = 0.8
			light.light_energy = 0.5
			light.light_color = Color(1.0, 0.97, 0.92)
			light.shadow_enabled = false
			light.light_cull_mask = INTERIOR_LAYER
			light.layers = INTERIOR_LAYER
			interior.add_child(light)
			info["lights"].append(light)
		if rk == "main":
			# what the floor, the desks and the glass of the main room reflect: the room itself, taken once
			var probe := ReflectionProbe.new()
			probe.name = "main_reflections"
			probe.size = Vector3(r.size.x, HEIGHT, r.size.z)
			probe.position = Vector3(r.position.x + r.size.x / 2.0, FLOOR + HEIGHT / 2.0, r.position.z + r.size.z / 2.0)
			probe.box_projection = true
			probe.interior = true
			probe.update_mode = ReflectionProbe.UPDATE_ONCE
			probe.cull_mask = INTERIOR_LAYER
			probe.layers = INTERIOR_LAYER
			probe.intensity = 0.8
			interior.add_child(probe)
