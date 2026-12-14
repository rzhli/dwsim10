class_name PlantConstruction
extends Node3D
## The construction sequence (4D) of the plant (Shift+C, or "Construction sequence" in the Layers menu). While it is on,
## the window asks DWSIM for the sequence ("construction.basis"; the answer is "construction.info": the start, the
## days, the stages and the days of each item) and shows the plant on the date of the slider: the items finished are
## drawn as usual, the equipment under construction has a translucent orange box round it, a line under construction is
## tinted orange, and the items that haven't started are hidden. The site, the racks and access structures and the insulation follow the days of their stage.
## Play runs the date forward. The panel shows the date, the stage, the share of the items finished and, when the
## flowsheet has a TEA analysis, the cost to date; its table changes the stage, the start and the length of an item
## ("construction.edit"), which is a step of the undo.

const INK := Color(0.11, 0.15, 0.2)
const BUILDING := Color(1.0, 0.6, 0.1, 0.28)
const SPEEDS := [7.0, 30.0, 91.0]

var main: Node3D
var on := false
## The last "construction.info".
var info: Dictionary = {}
## The day of the slider, from the start of the construction.
var day := 0.0
var playing := false
var speed := 30.0
var panel: PanelContainer
var _slider: HSlider
var _start: LineEdit
var _months: SpinBox
var _date: Label
var _stage: Label
var _built: Label
var _cost: Label
var _play: Button
var _tree: Tree
var _asked := false
var _again := false
var _updating := false
var _box_mat: StandardMaterial3D
## What each node had before the sequence hid it: node -> visible.
var _was := {}
## The boxes round the items under construction, by id.
var _boxes := {}
## The lines tinted as under construction: id -> true.
var _tinted := {}
var _line_mat: StandardMaterial3D


func _init(owner_main: Node3D) -> void:
	main = owner_main


func _ready() -> void:
	_box_mat = StandardMaterial3D.new()
	_box_mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	_box_mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	_box_mat.cull_mode = BaseMaterial3D.CULL_DISABLED
	_box_mat.albedo_color = BUILDING
	_line_mat = StandardMaterial3D.new()
	_line_mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	_line_mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	_line_mat.albedo_color = Color(1.0, 0.55, 0.05, 0.75)
	_build_panel()
	set_process(false)


func _can_send() -> bool:
	var link = main.link
	return link != null and link.has_method("send") and not link.is_remote() and not link.is_view()


func toggle() -> void:
	set_on(not on)


func set_on(value: bool) -> void:
	if value == on:
		return
	on = value
	panel.visible = on
	if on:
		ask()
		_apply()
	else:
		_set_playing(false)
		_restore()


## Asks DWSIM for the sequence while the panel is open (one question at a time).
func ask() -> void:
	if not on or not _can_send():
		return
	if _asked:
		_again = true
		return
	_asked = true
	main.link.send({"type": "construction.basis"})


func on_info(m: Dictionary) -> void:
	_asked = false
	info = m
	day = clampf(day, 0.0, float(info.get("days", 0.0)))
	_fill_panel()
	_apply()
	if _again:
		_again = false
		ask()


func on_error() -> void:
	_asked = false


## Sends a change of the sequence to DWSIM; the answer is the sequence again.
func edit(m: Dictionary) -> void:
	if not _can_send():
		return
	m["type"] = "construction.edit"
	main.link.send(m)


## The day of the sequence, from the start; the plant shows that day.
func set_day(d: float) -> void:
	day = clampf(d, 0.0, float(info.get("days", 0.0)))
	if _slider != null:
		_updating = true
		_slider.value = day
		_updating = false
	_apply()


func _process(delta: float) -> void:
	if not playing:
		return
	var end := float(info.get("days", 0.0))
	var d := day + speed * delta
	if d >= end:
		d = end
		_set_playing(false)
	set_day(d)


func _set_playing(value: bool) -> void:
	playing = value and on and not info.is_empty()
	if playing and day >= float(info.get("days", 0.0)) - 0.01:
		day = 0.0
	set_process(playing)
	if _play != null:
		_play.text = tr("Pause") if playing else tr("Play")
		_play.icon = main.dock.icon("player-stop" if playing else "player-play") if main.dock != null else null


# --- the plant on the day -------------------------------------------------------------------------------------------

## The nodes of an item of the sequence.
func _nodes(t: Dictionary) -> Array:
	var id := str(t.get("id", ""))
	match id:
		"group:site":
			return [main.site_root, main.props]
		"group:structures":
			return [main.rack_root, main.access_draw]
		"group:insulation":
			return [main.insulation_root]
	var e = main.entries.get(id)
	if e is Dictionary and e.get("node") != null and is_instance_valid(e["node"]):
		return [e["node"]]
	return []


## 0 before the item starts, 1 while it is built, 2 once it is finished.
static func state_of(t: Dictionary, d: float) -> int:
	var s := float(t.get("start", 0.0))
	var e := float(t.get("end", 0.0))
	if d < s:
		return 0
	return 1 if d < e else 2


func _apply() -> void:
	if not on:
		return
	var keep := {}
	var tint := {}
	for t in info.get("tasks", []):
		var st := state_of(t, day)
		var id := str(t.get("id", ""))
		for n in _nodes(t):
			if n == null or not is_instance_valid(n):
				continue
			if not _was.has(n):
				_was[n] = n.visible
			n.visible = bool(_was[n]) and st > 0
		if st == 1 and str(t.get("kind", "")) == "line":
			tint[id] = true
			_tint_line(id, true)
		elif st == 1 and str(t.get("kind", "")) != "group":
			keep[id] = true
			_box(id, t)
	for id in _tinted.keys():
		if not tint.has(id):
			_tint_line(id, false)
	_tinted = tint
	for id in _boxes.keys():
		if not keep.has(id):
			if is_instance_valid(_boxes[id]):
				_boxes[id].queue_free()
			_boxes.erase(id)
	_fill_status()


## Tints a line under construction orange, or gives it back the tint of the selection.
func _tint_line(id: String, on_: bool) -> void:
	var e = main.entries.get(id)
	if not (e is Dictionary) or e.get("node") == null or not is_instance_valid(e["node"]):
		return
	if not on_:
		main._tint(id, main.selected.has(id))
		return
	for mi in (e["node"] as Node).find_children("*", "MeshInstance3D", true, false):
		(mi as MeshInstance3D).material_overlay = _line_mat


## The translucent box round an item under construction.
func _box(id: String, t: Dictionary) -> void:
	var nodes := _nodes(t)
	if nodes.is_empty():
		return
	var aabb := AABB()
	var first := true
	for mi in (nodes[0] as Node).find_children("*", "MeshInstance3D", true, false):
		var g := (mi as MeshInstance3D).global_transform * (mi as MeshInstance3D).get_aabb()
		aabb = g if first else aabb.merge(g)
		first = false
	if first:
		return
	aabb = aabb.grow(0.15)
	var mi2: MeshInstance3D = _boxes.get(id)
	if mi2 == null or not is_instance_valid(mi2):
		mi2 = MeshInstance3D.new()
		mi2.name = "building_" + id.validate_node_name()
		mi2.mesh = BoxMesh.new()
		mi2.material_override = _box_mat
		mi2.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
		add_child(mi2)
		_boxes[id] = mi2
	(mi2.mesh as BoxMesh).size = aabb.size
	mi2.global_position = aabb.get_center()


func _restore() -> void:
	for n in _was.keys():
		if n != null and is_instance_valid(n):
			n.visible = bool(_was[n])
	_was.clear()
	for id in _tinted.keys():
		_tint_line(id, false)
	_tinted.clear()
	for id in _boxes.keys():
		if is_instance_valid(_boxes[id]):
			_boxes[id].queue_free()
	_boxes.clear()


## The plant was built again: the new nodes take the day of the sequence.
func reapply() -> void:
	if not on:
		return
	for n in _was.keys():
		if n == null or not is_instance_valid(n):
			_was.erase(n)
	_apply()


# --- the panel ------------------------------------------------------------------------------------------------------

func _label(text: String, auto := true) -> Label:
	var l := Label.new()
	l.text = text
	if not auto:
		l.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	l.add_theme_color_override("font_color", INK)
	l.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	return l


func _build_panel() -> void:
	panel = PanelContainer.new()
	panel.name = "construction_panel"
	panel.visible = false
	panel.add_theme_stylebox_override("panel", main._panel_style())
	var vb := VBoxContainer.new()
	vb.add_theme_constant_override("separation", 4)
	panel.add_child(vb)
	var head := HBoxContainer.new()
	head.name = "construction_head"
	head.add_theme_constant_override("separation", 8)
	vb.add_child(head)
	var title := _label("Construction sequence")
	title.add_theme_font_size_override("font_size", 15)
	title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	head.add_child(title)
	var off := Button.new()
	off.text = "Turn off"
	off.focus_mode = Control.FOCUS_NONE
	off.pressed.connect(func(): set_on(false))
	head.add_child(off)

	var dates := HBoxContainer.new()
	dates.name = "construction_dates"
	dates.add_theme_constant_override("separation", 6)
	vb.add_child(dates)
	dates.add_child(_label("Start"))
	_start = LineEdit.new()
	_start.custom_minimum_size = Vector2(110, 0)
	_start.placeholder_text = "yyyy-mm-dd"
	_start.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	_start.text_submitted.connect(func(t): edit({"op": "start", "value": t.strip_edges()}))
	dates.add_child(_start)
	dates.add_child(_label("Months"))
	_months = SpinBox.new()
	_months.min_value = 1
	_months.max_value = 240
	_months.step = 1
	_months.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	_months.value_changed.connect(func(v): if not _updating: edit({"op": "months", "value": v}))
	dates.add_child(_months)

	_slider = HSlider.new()
	_slider.name = "construction_slider"
	_slider.min_value = 0.0
	_slider.max_value = 1.0
	_slider.step = 1.0
	_slider.custom_minimum_size = Vector2(320, 0)
	_slider.focus_mode = Control.FOCUS_NONE
	_slider.value_changed.connect(func(v): if not _updating: set_day(v))
	vb.add_child(_slider)

	var play_row := HBoxContainer.new()
	play_row.name = "construction_play"
	play_row.add_theme_constant_override("separation", 6)
	vb.add_child(play_row)
	_play = Button.new()
	_play.text = "Play"
	_play.focus_mode = Control.FOCUS_NONE
	_play.pressed.connect(func(): _set_playing(not playing))
	play_row.add_child(_play)
	var pace := OptionButton.new()
	pace.focus_mode = Control.FOCUS_NONE
	pace.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	for t in ["A week a second", "A month a second", "Three months a second"]:
		pace.add_item(t)
	pace.select(1)
	pace.item_selected.connect(func(i): speed = SPEEDS[i])
	play_row.add_child(pace)
	_date = _label("", false)
	_date.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_date.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	play_row.add_child(_date)

	_stage = _label("", false)
	vb.add_child(_stage)
	_built = _label("", false)
	vb.add_child(_built)
	_cost = _label("", false)
	vb.add_child(_cost)

	_tree = Tree.new()
	_tree.name = "construction_items"
	_tree.columns = 4
	_tree.column_titles_visible = true
	_tree.hide_root = true
	_tree.custom_minimum_size = Vector2(420, 200)
	_tree.set_column_title(0, tr("Item"))
	_tree.set_column_title(1, tr("Stage"))
	_tree.set_column_title(2, tr("Start"))
	_tree.set_column_title(3, tr("Days"))
	_tree.set_column_expand(0, true)
	_tree.set_column_expand_ratio(0, 2)
	_tree.set_column_expand(1, true)
	_tree.set_column_expand_ratio(1, 3)
	_tree.set_column_expand(2, false)
	_tree.set_column_custom_minimum_width(2, 100)
	_tree.set_column_expand(3, false)
	_tree.set_column_custom_minimum_width(3, 56)
	_style_tree(_tree)
	_tree.item_edited.connect(_item_edited)
	_tree.item_selected.connect(func():
		var it := _tree.get_selected()
		if it != null:
			var t: Dictionary = it.get_metadata(0)
			set_day(float(t.get("start", 0.0)) + 0.5 * (float(t.get("end", 0.0)) - float(t.get("start", 0.0)))))
	vb.add_child(_tree)

	var buttons := HBoxContainer.new()
	buttons.name = "construction_buttons"
	buttons.add_theme_constant_override("separation", 6)
	vb.add_child(buttons)
	var back := Button.new()
	back.text = "Back to DWSIM's dates"
	back.focus_mode = Control.FOCUS_NONE
	back.pressed.connect(func():
		var it := _tree.get_selected()
		if it != null:
			edit({"op": "reset", "id": str((it.get_metadata(0) as Dictionary).get("id", ""))}))
	buttons.add_child(back)
	var all := Button.new()
	all.text = "Reset the sequence"
	all.focus_mode = Control.FOCUS_NONE
	all.pressed.connect(func(): edit({"op": "reset"}))
	buttons.add_child(all)
	main.hud.add_child(panel)


func _stage_names() -> Array:
	var names := []
	for s in info.get("stages", []):
		names.append(str(s.get("name", s.get("key", ""))))
	return names


func _fill_panel() -> void:
	_updating = true
	var days := float(info.get("days", 0.0))
	_slider.max_value = maxf(1.0, days)
	_slider.value = day
	_start.text = str(info.get("start", ""))
	_months.value = float(info.get("months", 24.0))
	_tree.clear()
	var root := _tree.create_item()
	var names := _stage_names()
	var keys := []
	for s in info.get("stages", []):
		keys.append(str(s.get("key", "")))
	for t in info.get("tasks", []):
		var it := _tree.create_item(root)
		it.set_metadata(0, t)
		it.set_text(0, str(t.get("tag", t.get("id", ""))))
		it.set_auto_translate_mode(0, Node.AUTO_TRANSLATE_MODE_DISABLED)
		var k := keys.find(str(t.get("stage", "")))
		if str(t.get("kind", "")) != "group":
			it.set_cell_mode(1, TreeItem.CELL_MODE_RANGE)
			it.set_text(1, ",".join(PackedStringArray(names)))
			it.set_range(1, maxi(0, k))
			it.set_editable(1, true)
			it.set_editable(2, true)
			it.set_editable(3, true)
		else:
			it.set_text(1, names[k] if k >= 0 else "")
		it.set_text(2, _date_text(float(t.get("start", 0.0))))
		it.set_text(3, "%d" % roundi(float(t.get("end", 0.0)) - float(t.get("start", 0.0))))
		for c in range(1, 4):
			it.set_auto_translate_mode(c, Node.AUTO_TRANSLATE_MODE_DISABLED)
		if bool(t.get("user", false)):
			it.set_custom_color(0, Color(0.44, 0.28, 0.91))
	_updating = false
	_fill_status()


func _item_edited() -> void:
	if _updating:
		return
	var it := _tree.get_edited()
	if it == null:
		return
	var t: Dictionary = it.get_metadata(0)
	var id := str(t.get("id", ""))
	match _tree.get_edited_column():
		1:
			var stages: Array = info.get("stages", [])
			var i := int(it.get_range(1))
			if i >= 0 and i < stages.size():
				edit({"op": "item", "id": id, "stage": str(stages[i].get("key", ""))})
		2:
			var d := _day_of(it.get_text(2).strip_edges())
			if d >= 0.0:
				edit({"op": "item", "id": id, "start": d})
			else:
				main._show_toast(tr("Type the date as year-month-day, such as 2026-12-31."))
				_fill_panel()
		3:
			var text := it.get_text(3).strip_edges()
			if text.is_valid_float() and float(text) >= 0.0:
				edit({"op": "item", "id": id, "days": float(text)})
			else:
				main._show_toast(tr("The length needs a number of days of 0 or more."))
				_fill_panel()


## The date of a day of the sequence, yyyy-mm-dd.
func _date_text(d: float) -> String:
	var s := str(info.get("start", ""))
	if s.length() < 10:
		return "%d" % roundi(d)
	var unix := Time.get_unix_time_from_datetime_string(s + "T00:00:00") + int(roundf(d)) * 86400
	return Time.get_date_string_from_unix_time(unix)


## The day of the sequence of a date yyyy-mm-dd, or -1.
func _day_of(text: String) -> float:
	var s := str(info.get("start", ""))
	if s.length() < 10 or text.length() != 10 or text[4] != "-" or text[7] != "-":
		return -1.0
	var a := Time.get_unix_time_from_datetime_string(s + "T00:00:00")
	var b := Time.get_unix_time_from_datetime_string(text + "T00:00:00")
	return maxf(0.0, (b - a) / 86400.0)


## The cost to date from the curve of the answer, by linear interpolation.
func cost_at(d: float) -> float:
	var curve: Array = (info.get("cost", {}) as Dictionary).get("curve", [])
	if curve.is_empty():
		return 0.0
	if d <= float(curve[0][0]):
		return float(curve[0][1])
	for i in range(1, curve.size()):
		var a: Array = curve[i - 1]
		var b: Array = curve[i]
		if d <= float(b[0]):
			var f := 0.0 if float(b[0]) <= float(a[0]) else (d - float(a[0])) / (float(b[0]) - float(a[0]))
			return lerpf(float(a[1]), float(b[1]), f)
	return float(curve[curve.size() - 1][1])


static func money(v: float) -> String:
	if absf(v) >= 1.0e6:
		return "US$ %.1f M" % (v / 1.0e6)
	if absf(v) >= 1.0e3:
		return "US$ %.0f k" % (v / 1.0e3)
	return "US$ %.0f" % v


## The share of the items (equipment and lines) finished on a day.
func built_at(d: float) -> float:
	var n := 0
	var done := 0
	for t in info.get("tasks", []):
		if str(t.get("kind", "")) == "group":
			continue
		n += 1
		if state_of(t, d) == 2:
			done += 1
	return 0.0 if n == 0 else float(done) / n


func stage_at(d: float) -> String:
	var name := ""
	var best := -1.0
	for s in info.get("stages", []):
		var a := float(s.get("start", 0.0))
		if a <= d and a >= best:
			best = a
			name = str(s.get("name", ""))
	return name


func _fill_status() -> void:
	if _date == null:
		return
	if info.is_empty():
		_date.text = ""
		_stage.text = tr("Waiting for the sequence from DWSIM...")
		_built.text = ""
		_cost.text = ""
		return
	_date.text = tr("Day %d of %d, %s") % [roundi(day), roundi(float(info.get("days", 0.0))), _date_text(day)]
	_stage.text = tr("Stage: %s") % stage_at(day)
	_built.text = tr("Equipment and lines finished: %d %%") % roundi(100.0 * built_at(day))
	var cost: Dictionary = info.get("cost", {})
	if bool(cost.get("has", false)):
		_cost.text = tr("Cost to date: %s of %s") % [money(cost_at(day)), money(float(cost.get("total", 0.0)))]
	else:
		_cost.text = tr("Run the techno-economic analysis to see the cost by date.")


## The light look of the panels for the table: a pale background, dark text, light column titles and a blue selection.
func _style_tree(t: Tree) -> void:
	var flat := func(c: Color) -> StyleBoxFlat:
		var sb := StyleBoxFlat.new()
		sb.bg_color = c
		sb.set_corner_radius_all(3)
		sb.content_margin_left = 4
		sb.content_margin_right = 4
		sb.content_margin_top = 2
		sb.content_margin_bottom = 2
		return sb
	t.add_theme_stylebox_override("panel", flat.call(Color(1, 1, 1, 0.65)))
	t.add_theme_stylebox_override("focus", StyleBoxEmpty.new())
	for k in ["title_button_normal", "title_button_hover", "title_button_pressed"]:
		t.add_theme_stylebox_override(k, flat.call(Color(0.9, 0.92, 0.95)))
	for k in ["selected", "selected_focus"]:
		t.add_theme_stylebox_override(k, flat.call(Color(0.76, 0.86, 0.98)))
	for k in ["font_color", "font_selected_color", "title_button_color", "font_hovered_color"]:
		t.add_theme_color_override(k, INK)
	t.add_theme_color_override("guide_color", Color(0.86, 0.88, 0.91))
	t.add_theme_color_override("relationship_line_color", Color(0, 0, 0, 0))
