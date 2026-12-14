class_name PlantMeasure
extends Node3D
## Measuring on the plant (Shift+M, or "Measure" in the Layers menu): a click puts a point on the surface under the
## pointer (an item, a line, a structure, a building of the site, or the ground where nothing else is), a second click
## the other end, and the window draws the distance between them with its horizontal and vertical legs. A third click
## starts a new measure. With the section box on, the points land only on what the box shows. Esc or a right click ends
## the measuring. The surface is found by casting the ray against the triangles of the meshes (TriangleMesh), after a
## first test against their boxes, so a point lies on the shape as it is drawn.

const _LabelBox = preload("res://scripts/label_box.gd")
const INK := Color(0.11, 0.15, 0.2)
const LINE := Color(0.1, 0.45, 0.85)
const LEG := Color(0.45, 0.5, 0.58)

var main: Node3D
var active := false
## The points of the measure, Godot frame, m (0, 1 or 2).
var points: Array = []
var panel: PanelContainer

var _draw: Node3D
var _text: Label
var _tri := {}


func _init(owner_main: Node3D) -> void:
	main = owner_main


func _ready() -> void:
	_draw = Node3D.new()
	_draw.name = "measure_marks"
	add_child(_draw)
	_build_panel()


func toggle() -> void:
	set_active(not active)


func set_active(value: bool) -> void:
	active = value
	if not active:
		points.clear()
	_redraw()
	_fill()


## The roots the points land on: the same parts that the section box cuts, and the ground.
func _roots() -> Array:
	var list := []
	for r in [main.items_root, main.lines_root, main.rack_root, main.insulation_root, main.plant_model, main.site_root,
			main.props, main.access_draw, main.room]:
		if r != null and is_instance_valid(r) and (r as Node3D).visible:
			list.append(r)
	return list


## The point of the plant under a place of the screen, Godot frame, or null. It takes the nearest triangle of a
## visible, opaque mesh; with the section box on, a point outside the box doesn't count; without a hit, the ground.
func surface_point(screen: Vector2):
	var cam: Camera3D = main.rig.camera
	var from := cam.project_ray_origin(screen)
	var dir := cam.project_ray_normal(screen)
	var best = null
	var best_d := INF
	var section = main.section if "section" in main else null
	for r in _roots():
		for n in (r as Node).find_children("*", "MeshInstance3D", true, false):
			var mi := n as MeshInstance3D
			if not mi.is_visible_in_tree() or mi.mesh == null:
				continue
			if mi.material_override is StandardMaterial3D and (mi.material_override as StandardMaterial3D).transparency != BaseMaterial3D.TRANSPARENCY_DISABLED:
				continue
			var wb: AABB = mi.global_transform * mi.get_aabb()
			if wb.intersects_ray(from, dir) == null:
				continue
			var tm: TriangleMesh = _triangles(mi.mesh)
			if tm == null:
				continue
			var inv := mi.global_transform.affine_inverse()
			var lf: Vector3 = inv * from
			var ld: Vector3 = (inv.basis * dir).normalized()
			var hit: Dictionary = tm.intersect_ray(lf, ld)
			if hit.is_empty():
				continue
			var wp: Vector3 = mi.global_transform * (hit["position"] as Vector3)
			if section != null and section.on and not section.box.grow(0.01).has_point(wp):
				continue
			var d := from.distance_to(wp)
			if d < best_d:
				best_d = d
				best = wp
	if best == null:
		var g = Plane(Vector3.UP, 0.0).intersects_ray(from, dir)
		if g != null:
			best = g
	return best


func _triangles(mesh: Mesh) -> TriangleMesh:
	var key := mesh.get_rid()
	if _tri.has(key):
		return _tri[key]
	var tm := mesh.generate_triangle_mesh()
	_tri[key] = tm
	return tm


## Puts a point of the measure at a place of the screen. Returns whether a point was found.
func pick(screen: Vector2) -> bool:
	var p = surface_point(screen)
	if p == null:
		return false
	if points.size() >= 2:
		points.clear()
	points.append(p)
	_redraw()
	_fill()
	return true


## The mouse while measuring: a click puts a point, Esc or a right click ends. True when the event was the measure's.
func handle(event: InputEvent) -> bool:
	if not active:
		return false
	if event is InputEventKey and (event as InputEventKey).pressed and (event as InputEventKey).keycode == KEY_ESCAPE:
		set_active(false)
		return true
	if event is InputEventMouseButton and (event as InputEventMouseButton).pressed:
		var mb := event as InputEventMouseButton
		if mb.button_index == MOUSE_BUTTON_RIGHT:
			set_active(false)
			return true
		if mb.button_index == MOUSE_BUTTON_LEFT and not mb.double_click:
			pick(mb.position)
			return true
	return false


## The plant's frame of a point of the window, m: x east, y north, z up.
static func plant(p: Vector3) -> Vector3:
	return Vector3(p.x, -p.z, p.y)


## The distance, the horizontal and the vertical parts, m, or an empty dictionary before two points.
func result() -> Dictionary:
	if points.size() < 2:
		return {}
	var a := plant(points[0])
	var b := plant(points[1])
	var d := b - a
	return {"distance": a.distance_to(b), "horizontal": Vector2(d.x, d.y).length(), "vertical": d.z, "dx": d.x, "dy": d.y, "a": a, "b": b}


func _redraw() -> void:
	for c in _draw.get_children():
		c.queue_free()
	for p in points:
		_dot(p, LINE)
	if points.size() < 2:
		return
	var a: Vector3 = points[0]
	var b: Vector3 = points[1]
	# the legs: level from the lower point, then up to the higher one
	var low := a if a.y <= b.y else b
	var high := b if a.y <= b.y else a
	var corner := Vector3(high.x, low.y, high.z)
	_rod(a, b, LINE, 0.05)
	if low.distance_to(corner) > 0.05:
		_rod(low, corner, LEG, 0.025)
	if corner.distance_to(high) > 0.05:
		_rod(corner, high, LEG, 0.025)
	var r := result()
	var label := _LabelBox.make(tr("%s m") % String.num(float(r["distance"]), 2), LINE, 30, 0.0009, true)
	label.set_meta("declutter_rank", 0)
	label.position = (a + b) / 2.0 + Vector3(0, 0.6, 0)
	_draw.add_child(label)


func _dot(p: Vector3, c: Color) -> void:
	var mi := MeshInstance3D.new()
	var sm := SphereMesh.new()
	sm.radius = 0.12
	sm.height = 0.24
	mi.mesh = sm
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.albedo_color = c
	mat.no_depth_test = true
	mat.render_priority = 4
	mi.material_override = mat
	mi.position = p
	_draw.add_child(mi)


func _rod(p0: Vector3, p1: Vector3, c: Color, radius: float) -> void:
	var mi := MeshInstance3D.new()
	var cm := CylinderMesh.new()
	cm.top_radius = radius
	cm.bottom_radius = radius
	cm.height = p0.distance_to(p1)
	cm.radial_segments = 8
	mi.mesh = cm
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.albedo_color = c
	mat.no_depth_test = true
	mat.render_priority = 3
	mi.material_override = mat
	mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	var d := (p1 - p0).normalized()
	var x := d.cross(Vector3.UP if absf(d.dot(Vector3.UP)) < 0.99 else Vector3.RIGHT).normalized()
	mi.basis = Basis(x, d, x.cross(d))
	mi.position = (p0 + p1) / 2.0
	_draw.add_child(mi)


# --- the panel ------------------------------------------------------------------------------------------

func _build_panel() -> void:
	panel = PanelContainer.new()
	panel.name = "measure_panel"
	panel.visible = false
	panel.add_theme_stylebox_override("panel", main._panel_style())
	var vb := VBoxContainer.new()
	vb.add_theme_constant_override("separation", 4)
	panel.add_child(vb)
	var head := HBoxContainer.new()
	head.name = "measure_head"
	head.add_theme_constant_override("separation", 8)
	vb.add_child(head)
	var title := Label.new()
	title.text = "Measure"
	title.add_theme_color_override("font_color", INK)
	title.add_theme_font_size_override("font_size", 15)
	title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	title.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	head.add_child(title)
	var clear := Button.new()
	clear.text = "Clear"
	clear.focus_mode = Control.FOCUS_NONE
	clear.pressed.connect(func():
		points.clear()
		_redraw()
		_fill())
	head.add_child(clear)
	var done := Button.new()
	done.text = "Done"
	done.focus_mode = Control.FOCUS_NONE
	done.pressed.connect(func(): set_active(false))
	head.add_child(done)
	_text = Label.new()
	_text.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	_text.add_theme_color_override("font_color", INK)
	_text.custom_minimum_size = Vector2(300, 0)
	_text.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	vb.add_child(_text)
	main.hud.add_child(panel)


func _fill() -> void:
	panel.visible = active
	if not active:
		return
	if points.is_empty():
		_text.text = tr("Click on the plant where the measure starts.")
		return
	var a := plant(points[0])
	var lines := [tr("A: x %s, y %s, elevation %s m") % [String.num(a.x, 2), String.num(a.y, 2), String.num(a.z, 2)]]
	if points.size() < 2:
		lines.append(tr("Click where the measure ends."))
	else:
		var r := result()
		var b: Vector3 = r["b"]
		lines.append(tr("B: x %s, y %s, elevation %s m") % [String.num(b.x, 2), String.num(b.y, 2), String.num(b.z, 2)])
		lines.append(tr("Distance: %s m") % String.num(float(r["distance"]), 3))
		lines.append(tr("Horizontal: %s m (x %s, y %s)") % [String.num(float(r["horizontal"]), 3), String.num(float(r["dx"]), 3), String.num(float(r["dy"]), 3)])
		lines.append(tr("Vertical: %s m") % String.num(float(r["vertical"]), 3))
	_text.text = "\n".join(PackedStringArray(lines))
