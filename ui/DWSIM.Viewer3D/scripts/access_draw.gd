## The platforms, ladders and stairways of the plant that DWSIM's equipment doesn't draw: the ones the user drew
## or accepted (grating, handrail, knee rail and toe board, posts down to grade; ladder rails, rungs and cage;
## stairway stringers and treads), and the outline of the ones that are only data over the steel of an imported
## model. The access comes from the scene ("access", mm, Z up); DWSIM's own rings and valve decks are parts of
## their items and are left to them.
extends Node3D

const RAIL := 1.1
const KNEE := 0.55
const TOE := 0.1
const BAR := 0.045
const CAGE_FROM := 2.2

var _key := ""
## The access of the scene as DWSIM sent it (for the access tools).
var data := {}
var _steel: StandardMaterial3D
var _grating: StandardMaterial3D
var _outline: StandardMaterial3D


func _init() -> void:
	_steel = StandardMaterial3D.new()
	_steel.albedo_color = Color(0.85, 0.72, 0.15)
	_steel.metallic = 0.3
	_steel.roughness = 0.6
	_grating = StandardMaterial3D.new()
	_grating.albedo_color = Color(0.42, 0.45, 0.47)
	_grating.metallic = 0.4
	_grating.roughness = 0.7
	_outline = StandardMaterial3D.new()
	_outline.albedo_color = Color(0.1, 0.85, 0.95)
	_outline.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	_outline.no_depth_test = true
	_outline.render_priority = 1


## DWSIM's mm (x east, y north, z up) to the window's metres.
static func _v(a) -> Vector3:
	return Vector3(float(a[0]) / 1000.0, float(a[2]) / 1000.0, -float(a[1]) / 1000.0)


## Draws the access of a scene (scene["access"], or null) that DWSIM's equipment doesn't draw.
func set_access(a) -> void:
	var key := JSON.stringify(a)
	if key == _key:
		return
	_key = key
	data = a if a is Dictionary else {}
	for c in get_children():
		c.queue_free()
	if not (a is Dictionary):
		return
	var openings := {}
	for s in a.get("stairs", []):
		var arr: Array = openings.get(str(s.get("deck", "")), [])
		arr.append(_v(s.get("head", [0, 0, 0])))
		openings[str(s.get("deck", ""))] = arr
	for l in a.get("ladders", []):
		for id in l.get("decks", []):
			var arr: Array = openings.get(str(id), [])
			arr.append(_v(l.get("foot", [0, 0, 0])))
			openings[str(id)] = arr
	for d in a.get("decks", []):
		if not bool(d.get("saved", false)) or str(d.get("kind", "")) != "poly":
			continue
		var top := float((d.get("c", [0, 0, 0]) as Array)[2]) / 1000.0
		var all := [d.get("poly", [])]
		if d.get("more") is Array:
			all.append_array(d["more"])
		for raw in all:
			var poly := PackedVector2Array()
			for q in raw:
				poly.append(Vector2(float(q[0]) / 1000.0, -float(q[1]) / 1000.0))
			if poly.size() < 3:
				continue
			if bool(d.get("drawn", true)):
				var guard: Array = d.get("guard", [true, true, true])
				_deck(poly, top, bool(guard[0]), bool(guard[1]), bool(guard[2]), openings.get(str(d.get("id", "")), []))
			else:
				_loop(poly, top)
	for l in a.get("ladders", []):
		if not bool(l.get("saved", false)):
			continue
		var foot := _v(l.get("foot", [0, 0, 0]))
		var top := float(l.get("top", 0)) / 1000.0
		var o: Array = l.get("out", [0, -1])
		var out := Vector3(float(o[0]), 0, -float(o[1])).normalized()
		if bool(l.get("drawn", true)):
			_ladder(foot, top, out, bool(l.get("cage", false)))
		else:
			_line(foot, Vector3(foot.x, top, foot.z))
	for s in a.get("stairs", []):
		if not bool(s.get("saved", false)):
			continue
		var foot := _v(s.get("foot", [0, 0, 0]))
		var head := _v(s.get("head", [0, 0, 0]))
		var width := float(s.get("width", 800)) / 1000.0
		if bool(s.get("drawn", true)):
			_stair(foot, head, width)
		else:
			var side := Vector3(head.z - foot.z, 0, foot.x - head.x).normalized() * width / 2.0
			_line(foot + side, head + side)
			_line(foot - side, head - side)


## A box from one point to another, of a thickness across.
func _bar(a: Vector3, b: Vector3, t: float, mat: Material) -> void:
	var len := a.distance_to(b)
	if len < 0.01:
		return
	var m := MeshInstance3D.new()
	var box := BoxMesh.new()
	box.size = Vector3(t, t, len)
	m.mesh = box
	m.material_override = mat
	add_child(m)
	var mid := (a + b) / 2.0
	var up := Vector3.UP if absf((b - a).normalized().dot(Vector3.UP)) < 0.99 else Vector3.RIGHT
	m.transform = Transform3D(Basis.looking_at(b - a, up), mid)


## A grating on a polygon at a height, its handrail, knee rail and toe board along the edges (open at the ways
## up), and posts down to grade at the corners.
func _deck(poly: PackedVector2Array, top: float, rail: bool, knee: bool, toe: bool, openings: Array) -> void:
	var tris := Geometry2D.triangulate_polygon(poly)
	if tris.size() >= 3:
		var st := SurfaceTool.new()
		st.begin(Mesh.PRIMITIVE_TRIANGLES)
		for y in [top, top - 0.05]:
			for i in range(0, tris.size(), 3):
				var order := [0, 1, 2] if y == top else [0, 2, 1]
				for k in order:
					var q: Vector2 = poly[tris[i + k]]
					st.set_normal(Vector3.UP if y == top else Vector3.DOWN)
					st.add_vertex(Vector3(q.x, y, q.y))
		var m := MeshInstance3D.new()
		m.mesh = st.commit()
		m.material_override = _grating
		add_child(m)
	for i in poly.size():
		var a2: Vector2 = poly[i]
		var b2: Vector2 = poly[(i + 1) % poly.size()]
		_bar(Vector3(a2.x, 0, a2.y), Vector3(a2.x, top + (RAIL if rail else 0.0), a2.y), 0.08, _steel)
		# the stretches of the edge that a way up doesn't open
		var cuts := []
		for o in openings:
			var p := Vector2((o as Vector3).x, (o as Vector3).z)
			var c := Geometry2D.get_closest_point_to_segment(p, a2, b2)
			if c.distance_to(p) < 0.6:
				var t := a2.distance_to(c)
				cuts.append([t - 0.45, t + 0.45])
		cuts.sort_custom(func(x, y): return x[0] < y[0])
		var length := a2.distance_to(b2)
		var dir := (b2 - a2) / maxf(length, 0.001)
		var from := 0.0
		var spans := []
		for c in cuts:
			if float(c[0]) > from + 0.05:
				spans.append([from, minf(length, float(c[0]))])
			from = maxf(from, float(c[1]))
		if length > from + 0.05:
			spans.append([from, length])
		for sp in spans:
			var p0 := a2 + dir * float(sp[0])
			var p1 := a2 + dir * float(sp[1])
			if rail:
				_bar(Vector3(p0.x, top + RAIL, p0.y), Vector3(p1.x, top + RAIL, p1.y), BAR, _steel)
			if knee:
				_bar(Vector3(p0.x, top + KNEE, p0.y), Vector3(p1.x, top + KNEE, p1.y), BAR, _steel)
			if toe:
				var m := MeshInstance3D.new()
				var box := BoxMesh.new()
				box.size = Vector3(0.01, TOE, p0.distance_to(p1))
				m.mesh = box
				m.material_override = _steel
				add_child(m)
				var mid := (p0 + p1) / 2.0
				m.transform = Transform3D(Basis.looking_at(Vector3(p1.x - p0.x, 0, p1.y - p0.y), Vector3.UP), Vector3(mid.x, top + TOE / 2.0, mid.y))


## A ladder from its foot up to a height, its climber on the side out: two rails, rungs every 300 mm, and a
## cage of hoops and bars from 2.2 m up when it is caged.
func _ladder(foot: Vector3, top: float, out: Vector3, cage: bool) -> void:
	var side := Vector3(-out.z, 0, out.x) * 0.225
	var height := top + RAIL - foot.y
	for s in [side, -side]:
		_bar(foot + s, Vector3(foot.x, top + RAIL, foot.z) + s, 0.06, _steel)
	var y := 0.3
	while y < height - 0.1:
		_bar(foot - side + Vector3(0, y, 0), foot + side + Vector3(0, y, 0), 0.025, _steel)
		y += 0.3
	if not cage or height < CAGE_FROM + 0.5:
		return
	var centre := foot + out * 0.35
	var hy := CAGE_FROM
	while hy <= height:
		var n := 10
		for k in n:
			var a0 := PI * float(k) / n
			var a1 := PI * float(k + 1) / n
			var p0 := centre + (side.normalized() * cos(a0) + out * sin(a0)) * 0.35 + Vector3(0, hy, 0)
			var p1 := centre + (side.normalized() * cos(a1) + out * sin(a1)) * 0.35 + Vector3(0, hy, 0)
			_bar(p0, p1, 0.02, _steel)
		hy += 1.0
	for k in 5:
		var a := PI * float(k) / 4.0
		var p := centre + (side.normalized() * cos(a) + out * sin(a)) * 0.35
		_bar(p + Vector3(0, CAGE_FROM, 0), p + Vector3(0, height, 0), 0.02, _steel)


## A stairway from its foot up to its head: two stringers with a handrail and treads every rise of about 200 mm.
func _stair(foot: Vector3, head: Vector3, width: float) -> void:
	var flat := Vector3(head.x - foot.x, 0, head.z - foot.z)
	var side := Vector3(-flat.z, 0, flat.x).normalized() * width / 2.0
	for s in [side, -side]:
		_bar(foot + s, head + s, 0.08, _steel)
		_bar(foot + s + Vector3(0, 0.9, 0), head + s + Vector3(0, 0.9, 0), BAR, _steel)
	var steps := maxi(1, roundi((head.y - foot.y) / 0.2))
	for k in range(1, steps):
		var p := foot.lerp(head, float(k) / steps)
		var m := MeshInstance3D.new()
		var box := BoxMesh.new()
		box.size = Vector3(0.25, 0.03, width)
		m.mesh = box
		m.material_override = _grating
		add_child(m)
		m.transform = Transform3D(Basis.looking_at(side, Vector3.UP), p)


## The outline of a polygon at a height, for an access that is only data.
func _loop(poly: PackedVector2Array, top: float) -> void:
	for i in poly.size():
		var a: Vector2 = poly[i]
		var b: Vector2 = poly[(i + 1) % poly.size()]
		_line(Vector3(a.x, top + 0.02, a.y), Vector3(b.x, top + 0.02, b.y))


func _line(a: Vector3, b: Vector3) -> void:
	_bar(a, b, 0.03, _outline)
