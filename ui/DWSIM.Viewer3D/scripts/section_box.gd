class_name PlantSection
extends Node3D
## The section box (Shift+S, or "Section box" in the Layers menu): the plant is cut by a box, so that the inside of a
## unit, one floor of a structure or the pipes behind a vessel can be seen. The box starts round the whole plant; the
## panel moves each of its six faces, fits it round the selection, and the window keeps it until the box is turned off.
## The cut runs on the video card: while the box is on, the plain materials of the plant (StandardMaterial3D) are
## swapped for copies with the shader section.gdshader, which discards what lies outside the box and paints the inside
## of a cut part in a flat colour; the parts with materials of their own (glass, flames, people) and the labels show
## only while they stand inside the box. The point clouds take the same box as their cut.

const _Shader = preload("res://shaders/section.gdshader")
const INK := Color(0.11, 0.15, 0.2)
const BOX_COLOR := Color(0.93, 0.55, 0.2)

var main: Node3D
var on := false
## The box, Godot frame (Y up), m.
var box := AABB()
## The bounds of the plant when the box was turned on: the sliders run over them.
var bounds := AABB()
var panel: PanelContainer

## The copies of the materials, by the original, and what each part had before the swap.
var _copies := {}
var _swapped: Array = []
var _hidden: Array = []
var _frame: MeshInstance3D
var _sliders := {}
var _title: Label
var _updating := false


func _init(owner_main: Node3D) -> void:
	main = owner_main


func _ready() -> void:
	_frame = MeshInstance3D.new()
	_frame.name = "section_frame"
	_frame.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	_frame.visible = false
	add_child(_frame)
	_build_panel()


## The roots of the plant the box cuts: the equipment, the lines, the rack, the insulation, the plant model, the site,
## the props, the access structures and the control room. The ground, the terrain and the sky stay whole.
func _roots() -> Array:
	var list := []
	for r in [main.items_root, main.lines_root, main.rack_root, main.insulation_root, main.plant_model, main.site_root,
			main.props, main.access_draw, main.room, main.labels_root, main.values_root]:
		if r != null and is_instance_valid(r):
			list.append(r)
	return list


func toggle() -> void:
	set_on(not on)


func set_on(value: bool) -> void:
	if value == on:
		return
	on = value
	if on:
		bounds = main._bounds().grow(1.0)
		if bounds.size.length() < 0.1:
			bounds = AABB(Vector3(-20, 0, -20), Vector3(40, 20, 40))
		box = bounds
		_swap()
	else:
		_restore()
	_apply()
	_fill_panel()


## Sets the box, Godot frame, m (clipped to nothing smaller than 0.2 m a side).
func set_box(b: AABB) -> void:
	var lo := b.position
	var hi := b.end
	for i in 3:
		if hi[i] - lo[i] < 0.2:
			hi[i] = lo[i] + 0.2
	box = AABB(lo, hi - lo)
	if on:
		_apply()
		_fill_panel()


## Fits the box round the selected items, 2 m beyond them.
func fit_selection() -> void:
	var first := true
	var b := AABB()
	for id in main.selected:
		if not main.entries.has(id):
			continue
		var node = main.entries[id].get("node")
		if node == null or not is_instance_valid(node):
			continue
		for mi in (node as Node3D).find_children("*", "MeshInstance3D", true, false):
			var bb: AABB = (mi as MeshInstance3D).global_transform * (mi as MeshInstance3D).get_aabb()
			b = bb if first else b.merge(bb)
			first = false
	if first:
		main._show_toast("Select the equipment to fit the box round.")
		return
	if not on:
		set_on(true)
	set_box(b.grow(2.0))


## The plant changed (a new scene, a delta): the new parts take the cut too.
func reapply() -> void:
	if on:
		_swap()
		_apply()


func _apply() -> void:
	RenderingServer.global_shader_parameter_set("section_on", on)
	RenderingServer.global_shader_parameter_set("section_min", box.position if on else Vector3(-1e6, -1e6, -1e6))
	RenderingServer.global_shader_parameter_set("section_max", box.end if on else Vector3(1e6, 1e6, 1e6))
	# the parts with materials of their own and the labels show only inside the box
	for h in _hidden:
		if is_instance_valid(h[0]):
			(h[0] as Node3D).visible = h[1]
	_hidden.clear()
	if on:
		for r in _roots():
			for n in (r as Node).find_children("*", "", true, false):
				if n is Label3D or (n is GeometryInstance3D and n.has_meta("section_whole")):
					var nd := n as Node3D
					if not nd.visible:
						continue
					var inside := true
					if n is Label3D:
						inside = box.has_point(nd.global_position)
					else:
						var g := n as GeometryInstance3D
						inside = box.intersects(g.global_transform * g.get_aabb())
					if not inside:
						_hidden.append([nd, true])
						nd.visible = false
	if main.point_cloud != null and main.point_cloud.has_method("set_clip"):
		if on:
			main.point_cloud.set_clip(true, box)
	_draw_frame()


## Swaps the plain materials of the parts for their cut copies (once a part), and marks the parts that stay whole.
func _swap() -> void:
	for r in _roots():
		for mi in (r as Node).find_children("*", "MeshInstance3D", true, false):
			var m := mi as MeshInstance3D
			if m.has_meta("section_done") or m == _frame:
				continue
			m.set_meta("section_done", true)
			var whole := false
			var record := {"node": m, "override": m.material_override, "surfaces": []}
			var mo = m.material_override
			if mo != null:
				var c = _copy(mo)
				if c == null:
					whole = true
				else:
					m.material_override = c
			elif m.mesh != null:
				for s in m.mesh.get_surface_count():
					var cur = m.get_surface_override_material(s)
					record["surfaces"].append(cur)
					var src = cur if cur != null else m.mesh.surface_get_material(s)
					if src == null:
						continue
					var c2 = _copy(src)
					if c2 == null:
						whole = true
					else:
						m.set_surface_override_material(s, c2)
			if whole:
				m.set_meta("section_whole", true)
			_swapped.append(record)


## The cut copy of a material, or null for a material the box can't cut (a shader of its own, a transparent one).
func _copy(src: Material):
	if _copies.has(src):
		return _copies[src]
	if not (src is StandardMaterial3D):
		return null
	var s := src as StandardMaterial3D
	if s.transparency != BaseMaterial3D.TRANSPARENCY_DISABLED:
		return null
	var c := ShaderMaterial.new()
	c.shader = _Shader
	c.set_shader_parameter("albedo", s.albedo_color)
	if s.albedo_texture != null:
		c.set_shader_parameter("albedo_texture", s.albedo_texture)
		c.set_shader_parameter("use_texture", true)
	c.set_shader_parameter("use_vertex_color", s.vertex_color_use_as_albedo)
	c.set_shader_parameter("uv1_scale", s.uv1_scale)
	c.set_shader_parameter("uv1_offset", s.uv1_offset)
	c.set_shader_parameter("roughness", s.roughness)
	c.set_shader_parameter("metallic", s.metallic)
	if s.emission_enabled:
		c.set_shader_parameter("emission", s.emission)
		c.set_shader_parameter("emission_energy", s.emission_energy_multiplier)
	_copies[src] = c
	return c


func _restore() -> void:
	for rec in _swapped:
		var m = rec["node"]
		if not is_instance_valid(m):
			continue
		(m as MeshInstance3D).material_override = rec["override"]
		var surfaces: Array = rec["surfaces"]
		for s in surfaces.size():
			(m as MeshInstance3D).set_surface_override_material(s, surfaces[s])
		(m as MeshInstance3D).remove_meta("section_done")
		if (m as MeshInstance3D).has_meta("section_whole"):
			(m as MeshInstance3D).remove_meta("section_whole")
	_swapped.clear()
	_copies.clear()
	if main.point_cloud != null and main.point_cloud.has_method("set_clip"):
		main.point_cloud.set_clip(false, main.point_cloud.clip_box)


## The edges of the box, in orange.
func _draw_frame() -> void:
	_frame.visible = on
	if not on:
		return
	var mesh := ImmediateMesh.new()
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.albedo_color = BOX_COLOR
	mesh.surface_begin(Mesh.PRIMITIVE_LINES, mat)
	var p := box.position
	var e := box.end
	var c := [Vector3(p.x, p.y, p.z), Vector3(e.x, p.y, p.z), Vector3(e.x, p.y, e.z), Vector3(p.x, p.y, e.z),
		Vector3(p.x, e.y, p.z), Vector3(e.x, e.y, p.z), Vector3(e.x, e.y, e.z), Vector3(p.x, e.y, e.z)]
	for pair in [[0, 1], [1, 2], [2, 3], [3, 0], [4, 5], [5, 6], [6, 7], [7, 4], [0, 4], [1, 5], [2, 6], [3, 7]]:
		mesh.surface_add_vertex(c[pair[0]])
		mesh.surface_add_vertex(c[pair[1]])
	mesh.surface_end()
	_frame.mesh = mesh


# --- the panel ------------------------------------------------------------------------------------------

## The six faces of the box: the key, the axis (0 x, 1 y up, 2 z) and whether it is the far face. The plant's west and
## east are the window's x, its south and north the window's -z and +z turned: north is -z.
const FACES := [["west", 0, false], ["east", 0, true], ["south", 2, true], ["north", 2, false], ["bottom", 1, false], ["top", 1, true]]


func _build_panel() -> void:
	panel = PanelContainer.new()
	panel.name = "section_panel"
	panel.visible = false
	panel.add_theme_stylebox_override("panel", main._panel_style())
	var vb := VBoxContainer.new()
	vb.add_theme_constant_override("separation", 4)
	panel.add_child(vb)
	var head := HBoxContainer.new()
	head.name = "section_head"
	head.add_theme_constant_override("separation", 8)
	vb.add_child(head)
	_title = Label.new()
	_title.text = "Section box"
	_title.add_theme_color_override("font_color", INK)
	_title.add_theme_font_size_override("font_size", 15)
	_title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_title.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	head.add_child(_title)
	var off := Button.new()
	off.text = "Turn off"
	off.focus_mode = Control.FOCUS_NONE
	off.pressed.connect(func(): set_on(false))
	head.add_child(off)
	var names := {"west": "West", "east": "East", "south": "South", "north": "North", "bottom": "Bottom", "top": "Top"}
	var grid := GridContainer.new()
	grid.name = "section_faces"
	grid.columns = 3
	grid.add_theme_constant_override("h_separation", 8)
	grid.add_theme_constant_override("v_separation", 2)
	vb.add_child(grid)
	for f in FACES:
		var l := Label.new()
		l.text = names[f[0]]
		l.add_theme_color_override("font_color", INK)
		l.custom_minimum_size = Vector2(56, 0)
		grid.add_child(l)
		var s := HSlider.new()
		s.min_value = 0.0
		s.max_value = 1.0
		s.step = 0.005
		s.custom_minimum_size = Vector2(200, 0)
		s.size_flags_vertical = Control.SIZE_SHRINK_CENTER
		s.focus_mode = Control.FOCUS_NONE
		var key: String = f[0]
		s.value_changed.connect(func(v): _face_moved(key, v))
		grid.add_child(s)
		var val := Label.new()
		val.name = "val_" + key
		val.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
		val.add_theme_color_override("font_color", INK)
		val.custom_minimum_size = Vector2(70, 0)
		val.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
		grid.add_child(val)
		_sliders[key] = [s, val]
	var row := HBoxContainer.new()
	row.name = "section_buttons"
	row.add_theme_constant_override("separation", 6)
	vb.add_child(row)
	var fit := Button.new()
	fit.text = "Fit to the selection"
	fit.tooltip_text = "Puts the box round the selected equipment, 2 m beyond it."
	fit.focus_mode = Control.FOCUS_NONE
	fit.pressed.connect(fit_selection)
	row.add_child(fit)
	var whole := Button.new()
	whole.text = "Whole plant"
	whole.tooltip_text = "Puts the box round the whole plant again."
	whole.focus_mode = Control.FOCUS_NONE
	whole.pressed.connect(func(): set_box(bounds))
	row.add_child(whole)
	main.hud.add_child(panel)


## The share of the plant's bounds where a face stands, 0 to 1 (south and north measured from the south).
func _share(key: String) -> float:
	match key:
		"west": return inverse_lerp(bounds.position.x, bounds.end.x, box.position.x)
		"east": return inverse_lerp(bounds.position.x, bounds.end.x, box.end.x)
		"bottom": return inverse_lerp(bounds.position.y, bounds.end.y, box.position.y)
		"top": return inverse_lerp(bounds.position.y, bounds.end.y, box.end.y)
		"south": return inverse_lerp(bounds.end.z, bounds.position.z, box.end.z)
		"north": return inverse_lerp(bounds.end.z, bounds.position.z, box.position.z)
	return 0.0


func _face_moved(key: String, v: float) -> void:
	if _updating:
		return
	var lo := box.position
	var hi := box.end
	match key:
		"west": lo.x = minf(lerpf(bounds.position.x, bounds.end.x, v), hi.x - 0.2)
		"east": hi.x = maxf(lerpf(bounds.position.x, bounds.end.x, v), lo.x + 0.2)
		"bottom": lo.y = minf(lerpf(bounds.position.y, bounds.end.y, v), hi.y - 0.2)
		"top": hi.y = maxf(lerpf(bounds.position.y, bounds.end.y, v), lo.y + 0.2)
		"south": hi.z = maxf(lerpf(bounds.end.z, bounds.position.z, v), lo.z + 0.2)
		"north": lo.z = minf(lerpf(bounds.end.z, bounds.position.z, v), hi.z - 0.2)
	box = AABB(lo, hi - lo)
	_apply()
	_fill_values()


func _fill_panel() -> void:
	panel.visible = on
	if not on:
		return
	_updating = true
	for key in _sliders.keys():
		(_sliders[key][0] as HSlider).set_value_no_signal(clampf(_share(key), 0.0, 1.0))
	_updating = false
	_fill_values()


## The place of each face in the plant's frame, m: x east, y north (the window's -z), elevation.
func _fill_values() -> void:
	var at := {"west": box.position.x, "east": box.end.x, "south": -box.end.z, "north": -box.position.z,
		"bottom": box.position.y, "top": box.end.y}
	for key in _sliders.keys():
		(_sliders[key][1] as Label).text = "%s m" % String.num(float(at[key]), 1)
