class_name MaintenanceEnvelopes
extends Node3D
## The maintenance of the plant in the window (Shift+X, or "Maintenance envelopes and crane pads" in the Layers menu):
## the spaces kept free to pull out tube bundles, take out rotors, lower internals and catalyst, withdraw filter
## elements and lift large valves, drawn as boxes (green when they are clear, red when something stands in them); the
## laydown areas beside the groups of equipment; and the crane pads of the heavy lifts with the hook's way from the pad
## up, over and down to the lift. While the layer is shown the window asks DWSIM for the maintenance ("maintenance.basis")
## after each change of the plant; the answer is "maintenance.info". In edit mode the user drags a crane pad or a
## laydown area to a new place, and the panel turns an envelope to the other side or leaves it out
## ("maintenance.edit").

const _LabelBox = preload("res://scripts/label_box.gd")
const MM := 0.001
const GREEN := Color(0.18, 0.62, 0.36)
const RED := Color(0.86, 0.15, 0.15)
const AMBER := Color(0.85, 0.64, 0.0)
const BLUE := Color(0.25, 0.44, 0.71)
const INK := Color(0.11, 0.15, 0.2)

var main: Node3D
## The last "maintenance.info": envelopes, laydowns, pads, off, settings, roads.
var info := {}
var shown := false
var panel: PanelContainer
## The last "maintenance.edit" the window sent (for the self-test).
var last_edit := {}

var _root: Node3D
var _title: Label
var _list: VBoxContainer
var _on_box: CheckBox
var _flip: Button
var _leave: Button
var _back: OptionButton
var _radius: SpinBox
var _hook: SpinBox
## The envelope picked in the panel.
var _current := ""
var _updating := false
var _asked := false
var _again := false
## The pads and laydown areas the user can drag: id -> {node, base (Godot), kind ("pad" | "laydown"), box (mm)}.
var _movable := {}
var _drag_id := ""
var _drag_anchor := Vector3.ZERO
var _drag_offset := Vector3.ZERO


func _init(owner_main: Node3D) -> void:
	main = owner_main


func _ready() -> void:
	_root = Node3D.new()
	_root.name = "maintenance_envelopes"
	add_child(_root)
	_build_panel()


# --- the link ------------------------------------------------------------------------------------------

func _can_send() -> bool:
	var link = main.link
	return link != null and link.has_method("send") and not link.is_remote() and not link.is_view()


func toggle() -> void:
	shown = not shown
	if shown:
		ask()
	redraw()
	_fill_panel()


## The plant changed: the window asks again while the layer is shown (one question at a time).
func ask() -> void:
	if not shown or not _can_send():
		return
	if _asked:
		_again = true
		return
	_asked = true
	var m := {"type": "maintenance.basis"}
	# the site the window draws until the user adopts it counts for the laydown areas, the access and the crane pads
	if not main.site_adopted and main.props != null:
		m["site"] = main.props.auto_items()
	main.link.send(m)


func on_info(m: Dictionary) -> void:
	_asked = false
	info = m
	redraw()
	_fill_panel()
	if _again:
		_again = false
		ask()


func on_error() -> void:
	_asked = false


func _send(m: Dictionary) -> void:
	m["type"] = "maintenance.edit"
	if not main.site_adopted and main.props != null:
		m["site"] = main.props.auto_items()
	last_edit = m
	if not _can_send():
		main._show_toast("The maintenance changes in DWSIM's own 3D window.")
		return
	_asked = true
	main.link.send(m)


# --- drawing -------------------------------------------------------------------------------------------

static func _box_of(b) -> AABB:
	var p0 := SceneBuilder.g(Vector3(float(b[0]), float(b[1]), float(b[2])) * MM)
	var p1 := SceneBuilder.g(Vector3(float(b[3]), float(b[4]), float(b[5])) * MM)
	var lo := Vector3(minf(p0.x, p1.x), minf(p0.y, p1.y), minf(p0.z, p1.z))
	var hi := Vector3(maxf(p0.x, p1.x), maxf(p0.y, p1.y), maxf(p0.z, p1.z))
	return AABB(lo, hi - lo)


static func _flat_of(b, z0: float, z1: float) -> AABB:
	return _box_of([b[0], b[1], z0, b[2], b[3], z1])


func _material(c: Color, alpha: float) -> StandardMaterial3D:
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	mat.albedo_color = Color(c.r, c.g, c.b, alpha)
	mat.cull_mode = BaseMaterial3D.CULL_DISABLED
	mat.no_depth_test = false
	return mat


func _solid(box: AABB, c: Color, alpha: float, parent: Node3D) -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	var bm := BoxMesh.new()
	bm.size = Vector3(maxf(box.size.x, 0.02), maxf(box.size.y, 0.02), maxf(box.size.z, 0.02))
	mi.mesh = bm
	mi.material_override = _material(c, alpha)
	mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	mi.position = box.get_center()
	parent.add_child(mi)
	return mi


## The edges of a box, so that a box stays readable from inside or against the sky.
func _edges(box: AABB, c: Color, parent: Node3D) -> void:
	var mesh := ImmediateMesh.new()
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.albedo_color = c
	mesh.surface_begin(Mesh.PRIMITIVE_LINES, mat)
	var p := box.position
	var e := box.end
	var corners := [Vector3(p.x, p.y, p.z), Vector3(e.x, p.y, p.z), Vector3(e.x, p.y, e.z), Vector3(p.x, p.y, e.z),
		Vector3(p.x, e.y, p.z), Vector3(e.x, e.y, p.z), Vector3(e.x, e.y, e.z), Vector3(p.x, e.y, e.z)]
	for pair in [[0, 1], [1, 2], [2, 3], [3, 0], [4, 5], [5, 6], [6, 7], [7, 4], [0, 4], [1, 5], [2, 6], [3, 7]]:
		mesh.surface_add_vertex(corners[pair[0]])
		mesh.surface_add_vertex(corners[pair[1]])
	mesh.surface_end()
	var mi := MeshInstance3D.new()
	mi.mesh = mesh
	mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	parent.add_child(mi)


func _rod(p0: Vector3, p1: Vector3, c: Color, parent: Node3D) -> void:
	if p0.distance_to(p1) < 0.05:
		return
	var mi := MeshInstance3D.new()
	var cm := CylinderMesh.new()
	cm.top_radius = 0.07
	cm.bottom_radius = 0.07
	cm.height = p0.distance_to(p1)
	cm.radial_segments = 6
	mi.mesh = cm
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.albedo_color = c
	mi.material_override = mat
	mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	var d := (p1 - p0).normalized()
	var x := d.cross(Vector3.UP if absf(d.dot(Vector3.UP)) < 0.99 else Vector3.RIGHT).normalized()
	mi.basis = Basis(x, d, x.cross(d))
	mi.position = (p0 + p1) / 2.0
	parent.add_child(mi)


func _label(text: String, at: Vector3, c: Color, rank: int, parent: Node3D) -> void:
	var label := _LabelBox.make(text, c, 24, 0.0009, true)
	label.set_meta("declutter_rank", rank)
	label.position = at
	parent.add_child(label)


func redraw() -> void:
	for c in _root.get_children():
		c.queue_free()
	_movable.clear()
	_drag_id = ""
	if not shown or info.is_empty():
		return
	var selected := {}
	for id in main.selected:
		selected[str(id)] = true
	for e in info.get("envelopes", []):
		if not (e is Dictionary):
			continue
		var blocked: bool = not e.get("blockers", []).is_empty()
		var far: bool = bool(e.get("road", false)) and e.get("reach") == null
		var c := RED if blocked or far else GREEN
		var box := _box_of(e["box"])
		var node := Node3D.new()
		node.name = str(e.get("id", ""))
		_root.add_child(node)
		_solid(box, c, 0.22 if blocked or far else 0.14, node)
		_edges(box, c, node)
		# a label for the envelopes in trouble, for the one picked in the panel and for those of the selection
		if blocked or far or str(e.get("id", "")) == _current or selected.has(str(e.get("item", ""))):
			var text := "%s: %s" % [str(e.get("tag", "")), str(e.get("name", ""))]
			if blocked:
				text = tr("%s: %s, blocked by %s") % [str(e.get("tag", "")), str(e.get("name", "")), ", ".join(PackedStringArray(e["blockers"].map(func(b): return str(b))))]
			elif far:
				text = tr("%s: %s, out of a vehicle's reach") % [str(e.get("tag", "")), str(e.get("name", ""))]
			_label(text, Vector3(box.get_center().x, box.end.y + 0.8, box.get_center().z), c, 2, node)
	for l in info.get("laydowns", []):
		if not (l is Dictionary):
			continue
		var far2: bool = l.get("reach") == null
		var c2 := RED if far2 else AMBER
		var node2 := Node3D.new()
		node2.name = str(l.get("id", ""))
		_root.add_child(node2)
		var box2 := _flat_of(l["box"], 0.0, 60.0)
		_solid(box2, c2, 0.35, node2)
		_edges(box2, c2, node2)
		var items := ", ".join(PackedStringArray(l.get("items", []).map(func(t): return str(t))))
		_label(tr("Laydown area for %s") % items if not far2 else tr("Laydown area for %s, out of a vehicle's reach") % items, Vector3(box2.get_center().x, 0.9, box2.get_center().z), c2, 3, node2)
		_movable[str(l.get("id", ""))] = {"node": node2, "kind": "laydown", "box": l["box"], "rect": box2}
	var lifts := {}
	for e in info.get("envelopes", []):
		if e is Dictionary:
			lifts[str(e.get("id", ""))] = e
	for p in info.get("pads", []):
		if not (p is Dictionary) or not bool(p.get("found", false)):
			continue
		var bad: bool = not p.get("blockers", []).is_empty() or not bool(p.get("reach", false))
		var c3 := RED if bad else BLUE
		var node3 := Node3D.new()
		node3.name = str(p.get("id", ""))
		_root.add_child(node3)
		var box3 := _flat_of(p["box"], 0.0, 150.0)
		_solid(box3, c3, 0.5, node3)
		_edges(box3, c3, node3)
		# the hook's way: up from the pad, over to the lift at the swing height, down to the top of the lift
		var hook := float(p.get("hook", 0.0))
		var centre := SceneBuilder.g(Vector3(float(p["centre"][0]), float(p["centre"][1]), 0.0) * MM)
		var lift = lifts.get(str(p.get("lift", "")))
		if lift is Dictionary and hook > 0.0:
			var lb := _box_of(lift["box"])
			var top := Vector3(lb.get_center().x, lb.end.y, lb.get_center().z)
			var a := Vector3(centre.x, hook, centre.z)
			var b := Vector3(top.x, hook, top.z)
			_rod(Vector3(centre.x, 0.15, centre.z), a, c3, node3)
			_rod(a, b, c3, node3)
			_rod(b, top, c3, node3)
		var text3 := tr("Crane pad for %s: %s m away, hook at %s m") % [str(p.get("tag", "")), String.num(float(p.get("radius", 0.0)), 1), String.num(hook, 1)]
		if not p.get("blockers", []).is_empty():
			text3 = tr("Crane pad for %s: %s") % [str(p.get("tag", "")), ", ".join(PackedStringArray(p["blockers"].map(func(b): return str(b))))]
		elif not bool(p.get("reach", false)):
			text3 = tr("Crane pad for %s, out of a vehicle's reach") % str(p.get("tag", ""))
		_label(text3, Vector3(centre.x, 1.2, centre.z), c3, 2, node3)
		# the node stands at the centre of the pad, so that a drag moves its children
		_movable[str(p.get("id", ""))] = {"node": node3, "kind": "pad", "centre": p["centre"], "rect": box3}


# --- dragging a pad or a laydown area in edit mode -------------------------------------------------------

func _ground(screen: Vector2):
	var cam: Camera3D = main.rig.camera
	return Plane(Vector3.UP, 0.0).intersects_ray(cam.project_ray_origin(screen), cam.project_ray_normal(screen))


func _movable_at(screen: Vector2) -> String:
	var g = _ground(screen)
	if g == null:
		return ""
	# the pads first: a pad lying in a laydown area is the one picked
	for kind in ["pad", "laydown"]:
		for id in _movable.keys():
			var m: Dictionary = _movable[id]
			if m["kind"] != kind:
				continue
			var r: AABB = m["rect"]
			if g.x >= r.position.x and g.x <= r.end.x and g.z >= r.position.z and g.z <= r.end.z:
				return str(id)
	return ""


## The mouse in edit mode: a press on a crane pad or a laydown area starts its drag on a 0.5 m grid, and the release
## sends DWSIM its new place. True when the event was the drag's.
func handle(event: InputEvent) -> bool:
	if not shown or _movable.is_empty():
		return false
	if event is InputEventMouseButton and (event as InputEventMouseButton).button_index == MOUSE_BUTTON_LEFT:
		var mb := event as InputEventMouseButton
		if mb.pressed and not mb.double_click:
			var id := _movable_at(mb.position)
			if id == "":
				return false
			_drag_id = id
			_drag_anchor = _ground(mb.position)
			_drag_offset = Vector3.ZERO
			return true
		if not mb.pressed and _drag_id != "":
			var id := _drag_id
			_drag_id = ""
			if _drag_offset.length() >= 0.25:
				var m: Dictionary = _movable[id]
				# the offset in the plant frame, m: x is x, y is -z
				var dx := _drag_offset.x
				var dy := -_drag_offset.z
				if m["kind"] == "pad":
					_send({"op": "pad", "id": id, "x": snappedf(float(m["centre"][0]) * MM + dx, 0.01), "y": snappedf(float(m["centre"][1]) * MM + dy, 0.01)})
				else:
					var b = m["box"]
					_send({"op": "laydown", "id": id, "box": [snappedf(float(b[0]) * MM + dx, 0.01), snappedf(float(b[1]) * MM + dy, 0.01), snappedf(float(b[2]) * MM + dx, 0.01), snappedf(float(b[3]) * MM + dy, 0.01)]})
			return true
	if event is InputEventMouseMotion and _drag_id != "":
		var g = _ground((event as InputEventMouseMotion).position)
		if g != null:
			var d: Vector3 = g - _drag_anchor
			_drag_offset = Vector3(snappedf(d.x, 0.5), 0.0, snappedf(d.z, 0.5))
			var node: Node3D = _movable[_drag_id]["node"]
			if is_instance_valid(node):
				node.position = _drag_offset
		return true
	return false


# --- the panel ------------------------------------------------------------------------------------------

func _row(node_name: String) -> HBoxContainer:
	var row := HBoxContainer.new()
	row.name = node_name
	row.add_theme_constant_override("separation", 6)
	return row


func _text(s: String) -> Label:
	var l := Label.new()
	l.text = s
	l.add_theme_color_override("font_color", INK)
	l.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	return l


func _button(s: String, tip: String) -> Button:
	var b := Button.new()
	b.text = s
	b.tooltip_text = tip
	b.focus_mode = Control.FOCUS_NONE
	return b


func _spin(lo: float, hi: float, step: float) -> SpinBox:
	var sb := SpinBox.new()
	sb.min_value = lo
	sb.max_value = hi
	sb.step = step
	sb.custom_minimum_size = Vector2(80, 0)
	return sb


func _build_panel() -> void:
	panel = PanelContainer.new()
	panel.name = "maintenance_panel"
	panel.visible = false
	panel.add_theme_stylebox_override("panel", main._panel_style())
	var box := VBoxContainer.new()
	box.add_theme_constant_override("separation", 6)
	panel.add_child(box)
	var head := _row("maintenance_head")
	box.add_child(head)
	_title = Label.new()
	_title.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	_title.add_theme_color_override("font_color", INK)
	_title.add_theme_font_size_override("font_size", 15)
	_title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_title.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	head.add_child(_title)
	_on_box = CheckBox.new()
	_on_box.text = "Check"
	_on_box.tooltip_text = "Turns the maintenance check of the plant on or off."
	_on_box.focus_mode = Control.FOCUS_NONE
	for c in ["font_color", "font_pressed_color", "font_hover_color", "font_hover_pressed_color"]:
		_on_box.add_theme_color_override(c, INK)
	_on_box.toggled.connect(func(on):
		if not _updating:
			_send({"op": "on", "value": on}))
	head.add_child(_on_box)
	var scroll := ScrollContainer.new()
	scroll.custom_minimum_size = Vector2(380, 150)
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	box.add_child(scroll)
	_list = VBoxContainer.new()
	_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	scroll.add_child(_list)
	# the envelope picked in the list
	var act := _row("maintenance_envelope")
	box.add_child(act)
	_flip = _button("Other side", "Turns the picked envelope to the other side of its item.")
	_flip.pressed.connect(func():
		var e := _envelope(_current)
		if not e.is_empty():
			_send({"op": "flip", "id": _current, "value": not bool(e.get("flip", false))}))
	act.add_child(_flip)
	_leave = _button("Leave out", "Leaves the picked envelope out of the plant, when the team does that job another way.")
	_leave.pressed.connect(func():
		if _current != "":
			_send({"op": "off", "id": _current, "value": true}))
	act.add_child(_leave)
	_back = OptionButton.new()
	_back.name = "maintenance_back"
	_back.focus_mode = Control.FOCUS_NONE
	_back.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	_back.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_back.item_selected.connect(func(i):
		if _updating or i <= 0:
			return
		_send({"op": "off", "id": str(_back.get_item_metadata(i)), "value": false}))
	act.add_child(_back)
	# the crane the plant counts on
	var crane := _row("maintenance_crane")
	box.add_child(crane)
	crane.add_child(_text("Crane radius, m"))
	_radius = _spin(1, 200, 1)
	crane.add_child(_radius)
	crane.add_child(_text("Highest hook, m"))
	_hook = _spin(1, 200, 1)
	crane.add_child(_hook)
	var set_b := _button("Set", "Keeps the crane's working radius and highest hook with the plant.")
	set_b.pressed.connect(func():
		_send({"op": "set", "name": "radiusM", "value": _radius.value})
		_send({"op": "set", "name": "maxHookM", "value": _hook.value}))
	crane.add_child(set_b)
	main.hud.add_child(panel)


func _envelope(id: String) -> Dictionary:
	for e in info.get("envelopes", []):
		if e is Dictionary and str(e.get("id", "")) == id:
			return e
	return {}


## The rows of the list: the places in trouble first, then the clear envelopes; a click picks the row and frames its item.
func _fill_panel() -> void:
	if panel == null:
		return
	_updating = true
	panel.visible = shown
	var envs: Array = info.get("envelopes", [])
	var pads: Array = info.get("pads", [])
	var lays: Array = info.get("laydowns", [])
	var trouble := 0
	for e in envs:
		if e is Dictionary and (not e.get("blockers", []).is_empty() or bool(e.get("road", false)) and e.get("reach") == null):
			trouble += 1
	for p in pads:
		if p is Dictionary and (not bool(p.get("found", false)) or not p.get("blockers", []).is_empty() or not bool(p.get("reach", false))):
			trouble += 1
	for l in lays:
		if l is Dictionary and l.get("reach") == null:
			trouble += 1
	if info.is_empty():
		_title.text = tr("Maintenance: asking DWSIM")
	elif trouble > 0:
		_title.text = tr("Maintenance: %d places need room or access") % trouble
	else:
		_title.text = tr("Maintenance: %d envelopes clear") % envs.size()
	_on_box.button_pressed = bool(info.get("settings", {}).get("on", true))
	for c in _list.get_children():
		c.queue_free()
	var rows: Array = []
	for e in envs:
		if not (e is Dictionary):
			continue
		var blocked: bool = not e.get("blockers", []).is_empty()
		var far: bool = bool(e.get("road", false)) and e.get("reach") == null
		var text := "%s: %s" % [str(e.get("tag", "")), str(e.get("name", ""))]
		if blocked:
			text = tr("%s: %s, blocked by %s") % [str(e.get("tag", "")), str(e.get("name", "")), ", ".join(PackedStringArray(e["blockers"].map(func(b): return str(b))))]
		elif far:
			text = tr("%s: %s, out of a vehicle's reach") % [str(e.get("tag", "")), str(e.get("name", ""))]
		rows.append({"bad": blocked or far, "text": text, "id": str(e.get("id", "")), "item": str(e.get("item", ""))})
	for p in pads:
		if not (p is Dictionary):
			continue
		var text2 := ""
		var bad2 := true
		if not bool(p.get("found", false)):
			text2 = tr("%s: a crane doesn't find a place within reach") % str(p.get("tag", ""))
		elif not p.get("blockers", []).is_empty():
			text2 = tr("Crane pad for %s: %s") % [str(p.get("tag", "")), ", ".join(PackedStringArray(p["blockers"].map(func(b): return str(b))))]
		elif not bool(p.get("reach", false)):
			text2 = tr("Crane pad for %s, out of a vehicle's reach") % str(p.get("tag", ""))
		else:
			bad2 = false
			text2 = tr("Crane pad for %s: %s m away, hook at %s m") % [str(p.get("tag", "")), String.num(float(p.get("radius", 0.0)), 1), String.num(float(p.get("hook", 0.0)), 1)]
		rows.append({"bad": bad2, "text": text2, "id": str(p.get("lift", "")), "item": ""})
	for l in lays:
		if l is Dictionary and l.get("reach") == null:
			rows.append({"bad": true, "text": tr("Laydown area for %s, out of a vehicle's reach") % ", ".join(PackedStringArray(l.get("items", []).map(func(t): return str(t)))), "id": "", "item": ""})
	rows.sort_custom(func(a, b): return a["bad"] and not b["bad"])
	for r in rows:
		var b := Button.new()
		b.flat = true
		b.focus_mode = Control.FOCUS_NONE
		b.alignment = HORIZONTAL_ALIGNMENT_LEFT
		b.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
		b.text_overrun_behavior = TextServer.OVERRUN_TRIM_ELLIPSIS
		b.text = ("> " if r["id"] != "" and r["id"] == _current else "") + str(r["text"])
		b.tooltip_text = str(r["text"])
		b.add_theme_color_override("font_color", Color(0.62, 0.1, 0.1) if r["bad"] else INK)
		var id := str(r["id"])
		var item := str(r["item"])
		if item == "" and id != "":
			item = str(_envelope(id).get("item", ""))
		b.pressed.connect(func():
			if id != "":
				_current = id
			if item != "" and main.entries.has(item):
				main._set_selection([item], true)
				main.fly_to(item, 0.8)
			redraw()
			_fill_panel())
		_list.add_child(b)
	var e := _envelope(_current)
	_flip.disabled = e.is_empty()
	_leave.disabled = e.is_empty()
	_back.clear()
	_back.add_item(tr("Bring back a left-out envelope"))
	_back.set_item_metadata(0, "")
	var k := 1
	for id in info.get("off", []):
		_back.add_item(str(id).trim_prefix("mnt-"))
		_back.set_item_metadata(k, str(id))
		k += 1
	_back.select(0)
	_back.disabled = k == 1
	var st = info.get("settings", {})
	if st is Dictionary:
		_radius.set_value_no_signal(float(st.get("radiusM", 20.0)))
		_hook.set_value_no_signal(float(st.get("maxHookM", 40.0)))
	_updating = false


## The selection changed: the labels of its envelopes show.
func on_selection() -> void:
	if shown:
		redraw()
