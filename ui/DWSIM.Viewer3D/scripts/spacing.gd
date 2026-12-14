class_name SpacingView
extends Node3D
## The spacing check in the window (X, or "Spacing check" in the Layers menu): a red line on the ground between each
## pair of things closer than the spacing table allows, with the distance there is and the one the table asks for, and
## a panel that lists the pairs and edits the table. While the user drags equipment in edit mode, the window measures
## the dragged items against their neighbours on each frame and draws the pairs that would be too close; DWSIM's check
## (the "spacing" of the scene) is the reference once the items land. The edits go to DWSIM as "spacing.edit".

const _LabelBox = preload("res://scripts/label_box.gd")
const RED := Color(0.86, 0.15, 0.15)
const AMBER := Color(0.95, 0.55, 0.1)

var main: Node3D
## The "spacing" of the scene: on, classes {id: class}, dist {"a|b": m}, names {class: name}, violations.
var info := {}
var shown := false
var panel: PanelContainer
## The pairs the window found while dragging: [{a, b, req, act, pa, pb}] (Godot frame).
var live: Array = []

var _lines: Node3D
var _list: VBoxContainer
var _title: Label
var _class_a: OptionButton
var _class_b: OptionButton
var _dist: SpinBox
var _item_row: HBoxContainer
var _item_class: OptionButton
var _on_box: CheckBox
var _updating := false
var _live_sig := ""


func _init(owner_main: Node3D) -> void:
	main = owner_main


func _ready() -> void:
	_lines = Node3D.new()
	_lines.name = "spacing_lines"
	add_child(_lines)
	_build_panel()


func set_info(s) -> void:
	info = s if s is Dictionary else {}
	if shown:
		redraw()
	_fill_panel()


func toggle() -> void:
	shown = not shown
	redraw()
	_fill_panel()


func classes() -> Dictionary:
	var c = info.get("classes", {})
	return c if c is Dictionary else {}


func class_name_of(c: String) -> String:
	var n = info.get("names", {})
	return str(n.get(c, c)) if n is Dictionary else c


func required(a: String, b: String) -> float:
	var d = info.get("dist", {})
	if not (d is Dictionary):
		return 0.0
	return float(d.get(a + "|" + b, d.get(b + "|" + a, 0.0)))


# --- drawing -------------------------------------------------------------------------------------------

func redraw() -> void:
	for c in _lines.get_children():
		c.queue_free()
	if not shown:
		return
	var dragged := _dragged()
	for v in info.get("violations", []):
		if not (v is Dictionary):
			continue
		# a pair with a dragged item is drawn from the live measure
		if dragged.has(str(v.get("a", ""))) or dragged.has(str(v.get("b", ""))):
			continue
		var p0 := SceneBuilder.g(Vector3(float(v["from"][0]), float(v["from"][1]), 0.0) * 0.001)
		var p1 := SceneBuilder.g(Vector3(float(v["to"][0]), float(v["to"][1]), 0.0) * 0.001)
		_pair(p0, p1, float(v.get("act", 0.0)), float(v.get("req", 0.0)), RED)
	for v in live:
		_pair(v["pa"], v["pb"], float(v["act"]), float(v["req"]), AMBER)


func _pair(p0: Vector3, p1: Vector3, act: float, req: float, c: Color) -> void:
	p0.y = 0.15
	p1.y = 0.15
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.albedo_color = c
	if p0.distance_to(p1) > 0.05:
		var mi := MeshInstance3D.new()
		var cm := CylinderMesh.new()
		cm.top_radius = 0.08
		cm.bottom_radius = 0.08
		cm.height = p0.distance_to(p1)
		cm.radial_segments = 8
		mi.mesh = cm
		mi.material_override = mat
		var d := (p1 - p0).normalized()
		var x := d.cross(Vector3.UP if absf(d.dot(Vector3.UP)) < 0.99 else Vector3.RIGHT).normalized()
		mi.basis = Basis(x, d, x.cross(d))
		mi.position = (p0 + p1) / 2.0
		_lines.add_child(mi)
	for p in [p0, p1]:
		var dot := MeshInstance3D.new()
		var sm := SphereMesh.new()
		sm.radius = 0.25
		sm.height = 0.5
		dot.mesh = sm
		dot.material_override = mat
		dot.position = p
		_lines.add_child(dot)
	var text := tr("%s m of %s m") % [String.num(act, 1), String.num(req, 1)]
	var label := _LabelBox.make(text, c, 26, 0.0009, true)
	label.set_meta("declutter_rank", 1)
	label.position = (p0 + p1) / 2.0 + Vector3(0, 1.2, 0)
	_lines.add_child(label)


# --- the live measure while dragging --------------------------------------------------------------------

func _dragged() -> Dictionary:
	var ed = main.editor
	if ed == null or not ed._dragging:
		return {}
	return ed._starts


func _process(_delta: float) -> void:
	if not shown or info.is_empty() or not bool(info.get("on", true)):
		if not live.is_empty():
			live.clear()
			redraw()
		return
	var dragged := _dragged()
	if dragged.is_empty():
		if not live.is_empty():
			live.clear()
			_live_sig = ""
			redraw()
		return
	var cls := classes()
	var found: Array = []
	for id in dragged.keys():
		var ca := str(cls.get(id, ""))
		if ca == "" or not main.entries.has(id):
			continue
		var ra = _rect(str(id))
		if ra == null:
			continue
		for other in cls.keys():
			if other == id or dragged.has(other) or not main.entries.has(other):
				continue
			var need := required(ca, str(cls[other]))
			if need <= 0.0:
				continue
			var rb = _rect(str(other))
			if rb == null:
				continue
			var m := _rect_distance(ra, rb)
			if m["d"] + 0.001 < need:
				found.append({"a": str(id), "b": str(other), "req": need, "act": m["d"], "pa": m["pa"], "pb": m["pb"]})
	var sig := JSON.stringify(found.map(func(v): return [v["a"], v["b"], snappedf(v["act"], 0.1)]))
	if sig != _live_sig:
		_live_sig = sig
		live = found
		redraw()


## The plan of an entry's solid parts in the Godot frame: Rect2 over (x, z), or null.
func _rect(id: String):
	var node = main.entries[id].get("node")
	if node == null or not is_instance_valid(node):
		return null
	var first := true
	var box := AABB()
	for mi in (node as Node3D).find_children("*", "MeshInstance3D", true, false):
		var m := mi as MeshInstance3D
		if m.material_override is StandardMaterial3D and (m.material_override as StandardMaterial3D).transparency != BaseMaterial3D.TRANSPARENCY_DISABLED:
			continue
		var b: AABB = m.global_transform * m.get_aabb()
		box = b if first else box.merge(b)
		first = false
	if first:
		return null
	return Rect2(box.position.x, box.position.z, box.size.x, box.size.z)


static func _rect_distance(a: Rect2, b: Rect2) -> Dictionary:
	var dx := maxf(0.0, maxf(b.position.x - a.end.x, a.position.x - b.end.x))
	var dz := maxf(0.0, maxf(b.position.y - a.end.y, a.position.y - b.end.y))
	# the closest points: the middle of the overlap on an axis where they overlap, else the facing corners
	var ax := clampf((b.position.x + b.end.x) / 2.0, a.position.x, a.end.x)
	var az := clampf((b.position.y + b.end.y) / 2.0, a.position.y, a.end.y)
	var bx := clampf(ax, b.position.x, b.end.x)
	var bz := clampf(az, b.position.y, b.end.y)
	ax = clampf(bx, a.position.x, a.end.x)
	az = clampf(bz, a.position.y, a.end.y)
	return {"d": sqrt(dx * dx + dz * dz), "pa": Vector3(ax, 0, az), "pb": Vector3(bx, 0, bz)}


# --- the panel ------------------------------------------------------------------------------------------

func _build_panel() -> void:
	panel = PanelContainer.new()
	panel.name = "spacing_panel"
	panel.visible = false
	panel.add_theme_stylebox_override("panel", main._panel_style())
	var box := VBoxContainer.new()
	box.add_theme_constant_override("separation", 6)
	panel.add_child(box)
	var head := HBoxContainer.new()
	head.name = "spacing_head"
	head.add_theme_constant_override("separation", 8)
	box.add_child(head)
	_title = Label.new()
	_title.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	_title.add_theme_color_override("font_color", Color(0.11, 0.15, 0.2))
	_title.add_theme_font_size_override("font_size", 15)
	_title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_title.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	head.add_child(_title)
	_on_box = CheckBox.new()
	_on_box.text = "Check"
	_on_box.tooltip_text = "Turns the spacing check of the plant on or off."
	_on_box.focus_mode = Control.FOCUS_NONE
	for c in ["font_color", "font_pressed_color", "font_hover_color", "font_hover_pressed_color"]:
		_on_box.add_theme_color_override(c, Color(0.11, 0.15, 0.2))
	_on_box.toggled.connect(func(on):
		if not _updating:
			_send({"op": "on", "value": on}))
	head.add_child(_on_box)
	var scroll := ScrollContainer.new()
	scroll.custom_minimum_size = Vector2(340, 130)
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	box.add_child(scroll)
	_list = VBoxContainer.new()
	_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	scroll.add_child(_list)
	# the distance of a pair of classes
	var pair := HBoxContainer.new()
	pair.name = "spacing_pair"
	pair.add_theme_constant_override("separation", 6)
	box.add_child(pair)
	_class_a = _classes_pick("spacing_a")
	_class_b = _classes_pick("spacing_b")
	pair.add_child(_class_a)
	pair.add_child(_class_b)
	_class_a.item_selected.connect(func(_i): _show_pair())
	_class_b.item_selected.connect(func(_i): _show_pair())
	var dist_row := HBoxContainer.new()
	dist_row.name = "spacing_dist"
	dist_row.add_theme_constant_override("separation", 6)
	box.add_child(dist_row)
	var dl := Label.new()
	dl.text = "Minimum distance, m"
	dl.add_theme_color_override("font_color", Color(0.11, 0.15, 0.2))
	dl.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	dist_row.add_child(dl)
	_dist = SpinBox.new()
	_dist.min_value = 0
	_dist.max_value = 1000
	_dist.step = 0.5
	_dist.custom_minimum_size = Vector2(90, 0)
	dist_row.add_child(_dist)
	var set_b := Button.new()
	set_b.text = "Set"
	set_b.focus_mode = Control.FOCUS_NONE
	set_b.pressed.connect(func(): _send({"op": "distance", "a": _key(_class_a), "b": _key(_class_b), "m": _dist.value}))
	dist_row.add_child(set_b)
	var def_b := Button.new()
	def_b.text = "Default"
	def_b.tooltip_text = "Gives the pair back DWSIM's typical distance."
	def_b.focus_mode = Control.FOCUS_NONE
	def_b.pressed.connect(func(): _send({"op": "distance", "a": _key(_class_a), "b": _key(_class_b), "m": null}))
	dist_row.add_child(def_b)
	# the class of the selected item
	_item_row = HBoxContainer.new()
	_item_row.name = "spacing_item"
	_item_row.add_theme_constant_override("separation", 6)
	box.add_child(_item_row)
	var il := Label.new()
	il.text = "Class of the selection"
	il.add_theme_color_override("font_color", Color(0.11, 0.15, 0.2))
	il.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	_item_row.add_child(il)
	_item_class = OptionButton.new()
	_item_class.name = "spacing_item_class"
	_item_class.focus_mode = Control.FOCUS_NONE
	_item_class.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	_item_class.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_item_class.item_selected.connect(func(i):
		if _updating or main.selected.is_empty():
			return
		var k := str(_item_class.get_item_metadata(i))
		_send({"op": "class", "id": str(main.selected[0]), "value": null if k == "*" else k}))
	_item_row.add_child(_item_class)
	main.hud.add_child(panel)


func _classes_pick(node_name: String) -> OptionButton:
	var o := OptionButton.new()
	o.name = node_name
	o.focus_mode = Control.FOCUS_NONE
	o.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	o.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	return o


static func _key(o: OptionButton) -> String:
	return str(o.get_item_metadata(o.selected)) if o.selected >= 0 else ""


func _send(m: Dictionary) -> void:
	if main.link == null or main.link.is_remote() or main.link.is_view():
		main._show_toast("The spacing table changes in DWSIM's own 3D window.")
		return
	m["type"] = "spacing.edit"
	main.link.send(m)


func _show_pair() -> void:
	if _updating:
		return
	_dist.set_value_no_signal(required(_key(_class_a), _key(_class_b)))


## The panel again: the title with the count, a row for each pair (a click frames it), the pickers and the class of the selection.
func _fill_panel() -> void:
	if panel == null:
		return
	_updating = true
	panel.visible = shown
	var vs: Array = info.get("violations", [])
	_title.text = tr("Spacing: %d pairs too close") % vs.size() if not vs.is_empty() else tr("Spacing: every pair keeps its distance")
	_on_box.button_pressed = bool(info.get("on", true))
	for c in _list.get_children():
		c.queue_free()
	for v in vs:
		if not (v is Dictionary):
			continue
		var b := Button.new()
		b.flat = true
		b.focus_mode = Control.FOCUS_NONE
		b.alignment = HORIZONTAL_ALIGNMENT_LEFT
		b.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
		b.text = tr("%s and %s: %s m of %s m") % [str(v.get("ta", "")), str(v.get("tb", "")), String.num(float(v.get("act", 0)), 1), String.num(float(v.get("req", 0)), 1)]
		b.tooltip_text = "%s / %s" % [class_name_of(str(v.get("ca", ""))), class_name_of(str(v.get("cb", "")))]
		b.add_theme_color_override("font_color", Color(0.62, 0.1, 0.1))
		var a := str(v.get("a", ""))
		var bb := str(v.get("b", ""))
		b.pressed.connect(func():
			var ids := [a, bb].filter(func(i): return main.entries.has(i))
			if ids.is_empty():
				return
			main._set_selection(ids, true)
			main.fly_to(ids[0], 0.8))
		_list.add_child(b)
	var names = info.get("names", {})
	for o in [_class_a, _class_b]:
		var keep := _key(o)
		o.clear()
		var i := 0
		if names is Dictionary:
			for k in names.keys():
				o.add_item(str(names[k]))
				o.set_item_metadata(i, k)
				if k == keep:
					o.select(i)
				i += 1
	if _class_a.selected < 0 and _class_a.item_count > 0:
		_class_a.select(0)
	if _class_b.selected < 0 and _class_b.item_count > 0:
		_class_b.select(0)
	_dist.set_value_no_signal(required(_key(_class_a), _key(_class_b)))
	# the class of the selected item: DWSIM's, another one, or left out
	_item_class.clear()
	var sel := "" if main.selected.is_empty() else str(main.selected[0])
	_item_row.visible = sel != "" and main.entries.has(sel) and not main.entries[sel].get("data", {}).has("site")
	var current := str(classes().get(sel, ""))
	_item_class.add_item(tr("DWSIM's class"))
	_item_class.set_item_metadata(0, "*")
	_item_class.add_item(tr("Left out of the check"))
	_item_class.set_item_metadata(1, "")
	var j := 2
	if names is Dictionary:
		for k in names.keys():
			_item_class.add_item(str(names[k]))
			_item_class.set_item_metadata(j, k)
			if k == current:
				_item_class.select(j)
			j += 1
	if current == "":
		var left = info.get("out", [])
		_item_class.select(1 if left is Array and left.has(sel) else 0)
	_updating = false


## The selection changed: the class row follows it.
func on_selection() -> void:
	if shown:
		_fill_panel()
