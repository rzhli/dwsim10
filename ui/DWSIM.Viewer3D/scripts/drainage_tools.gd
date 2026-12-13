class_name DrainageTools
extends Node
## The Drainage category of the Site menu: the panel of the drainage of the plant (the drain points with their fluid,
## the drain they go to and their double block, the rain, the runoff and the pressure of the double block, the sizes of
## the closed drain drum, its pump, the storm pipe and the oil-water separator, and the switch that draws the drainage
## in the plant), and the tools that move the separator and the slop tank. DWSIM keeps the changes ("drainage.edit")
## and answers the panel with "drainage.info".

const DARK := Color(0.16, 0.2, 0.26)
const GREY := Color(0.45, 0.5, 0.56)

var main: Node3D
## The tool in hand: "drainage" (the panel), "separator" or "slop" (moving one), or "".
var tool := ""
## The last drainage DWSIM sent ("drainage.info").
var info := {}
var panel: PanelContainer
var _box: VBoxContainer
var _scroll: ScrollContainer
var _ghost: MeshInstance3D


func _init(owner_main: Node3D) -> void:
	main = owner_main


func _ready() -> void:
	panel = PanelContainer.new()
	panel.name = "drainage_panel"
	panel.visible = false
	panel.add_theme_stylebox_override("panel", main._panel_style())
	panel.set_anchors_and_offsets_preset(Control.PRESET_TOP_RIGHT)
	panel.offset_right = -12
	panel.offset_top = 60
	_scroll = ScrollContainer.new()
	_scroll.name = "drainage_scroll"
	panel.add_child(_scroll)
	_box = VBoxContainer.new()
	_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_box.add_theme_constant_override("separation", 8)
	_scroll.add_child(_box)
	main.hud.add_child(panel)
	# a window made smaller or scaled gets the panel inside it again
	get_viewport().size_changed.connect(func():
		if panel.visible:
			_fit.call_deferred())
	_ghost = MeshInstance3D.new()
	var b := BoxMesh.new()
	b.size = Vector3(4.0, 2.0, 8.0)
	_ghost.mesh = b
	var m := StandardMaterial3D.new()
	m.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	m.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	m.albedo_color = Color(0.2, 0.55, 0.9, 0.45)
	_ghost.material_override = m
	_ghost.visible = false
	main.add_child(_ghost)


func active() -> bool:
	return tool != ""


# --- the tiles ---------------------------------------------------------------------------------------

const TOOLS := [["drainage", "Drainage", "The drain points of the plant with the drain they go to, the storm water of the process area, the oil-water separator, and the switch that draws them in the plant", "drain"],
	["separator", "Move the separator", "Puts the oil-water separator where you click on the ground", "move-flare"],
	["slop", "Move the slop tank", "Puts the slop tank where you click on the ground", "move-flare"]]


## The tiles of the Drainage category of the Site menu.
func fill(grid: GridContainer, builder) -> void:
	for t in TOOLS:
		var b := Button.new()
		b.name = "drainage_" + t[0]
		b.focus_mode = Control.FOCUS_NONE
		b.custom_minimum_size = Vector2(118, 84)
		b.text = tr(str(t[1]))
		b.tooltip_text = tr(str(t[2]))
		builder._tile_icon(b, str(t[3]), 30)
		b.toggle_mode = true
		b.button_pressed = tool == t[0]
		var k: String = t[0]
		b.pressed.connect(func():
			main.dock.close()
			start(k))
		grid.add_child(b)


func start(k: String) -> void:
	main.site_builder.stop()
	if main.access_tools != null:
		main.access_tools.stop()
	if main.relief_tools != null:
		main.relief_tools.stop()
	stop()
	tool = k
	if k == "drainage":
		_show()
		ask()
	elif k == "separator":
		(_ghost.mesh as BoxMesh).size = Vector3(4.0, 2.0, 8.0)
		main.site_builder.say(tr("Click on the ground where the oil-water separator goes. Esc puts the tool down."))
	else:
		(_ghost.mesh as BoxMesh).size = Vector3(4.0, 5.0, 4.0)
		main.site_builder.say(tr("Click on the ground where the slop tank goes. Esc puts the tool down."))


func stop() -> void:
	tool = ""
	panel.visible = false
	_ghost.visible = false
	if main.site_builder != null:
		main.site_builder.say("")


## Asks DWSIM for the drainage of the plant.
func ask() -> void:
	main.link.send({"type": "drainage.basis"})


## The scene came back: the panel asks for the drainage again, since what it shows may have changed.
func refresh() -> void:
	if tool == "drainage":
		ask()


func on_info(m: Dictionary) -> void:
	info = m
	if tool == "drainage":
		_show()


func _send(m: Dictionary) -> void:
	m["type"] = "drainage.edit"
	main.link.send(m)


func generate(on: bool) -> void:
	_send({"op": "generate", "on": on})


func set_off(id: String, off: bool) -> void:
	_send({"op": "off", "id": id, "off": off})


## Sends a drain to the "closed" or the "open" drain, or gives the choice back to DWSIM (null).
func set_route(id: String, route) -> void:
	_send({"op": "route", "id": id, "route": route})


func set_value(op: String, key: String, v: float) -> void:
	_send({"op": op, key: v})


## Moves the separator or the slop tank to a point of the ground (the window's frame), or gives it back to DWSIM (null).
func move(what: String, p) -> void:
	if p == null:
		_send({"op": what, "at": null})
	else:
		var q: Vector3 = p
		_send({"op": what, "at": [roundf(q.x * 1000.0), roundf(-q.z * 1000.0)]})


# --- the move tools ----------------------------------------------------------------------------------

func handle(event: InputEvent) -> bool:
	if tool == "":
		return false
	if event is InputEventKey and event.pressed and not event.echo and (event as InputEventKey).keycode == KEY_ESCAPE:
		stop()
		return true
	if tool == "drainage":
		return false
	if event is InputEventMouseMotion:
		var p = _ground((event as InputEventMouseMotion).position)
		_ghost.visible = p != null
		if p != null:
			_ghost.position = (p as Vector3) + Vector3(0, (_ghost.mesh as BoxMesh).size.y / 2.0, 0)
		return false
	if event is InputEventMouseButton and event.pressed and (event as InputEventMouseButton).button_index == MOUSE_BUTTON_LEFT:
		var p = _ground((event as InputEventMouseButton).position)
		if p == null:
			return true
		move(tool, p)
		stop()
		return true
	return false


func _ground(screen: Vector2):
	var cam: Camera3D = main.rig.camera
	var from := cam.project_ray_origin(screen)
	var dir := cam.project_ray_normal(screen)
	if absf(dir.y) < 1e-4:
		return null
	var t := -from.y / dir.y
	return null if t <= 0.0 else from + dir * t


# --- the panel ---------------------------------------------------------------------------------------

func _label(text: String, size := 13, color := DARK) -> Label:
	var l := Label.new()
	l.text = text
	l.add_theme_font_size_override("font_size", size)
	l.add_theme_color_override("font_color", color)
	# in a row of fields, the text sits on the middle of the row
	l.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	return l


func _width() -> float:
	return minf(760.0, panel.get_viewport_rect().size.x - 80.0)


func _note(text: String) -> void:
	var l := _label(text, 12)
	l.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	l.custom_minimum_size = Vector2(_width() - 20.0, 0)
	_box.add_child(l)


func _clear() -> void:
	for c in _box.get_children():
		_box.remove_child(c)
		c.queue_free()


## The panel as tall as what it shows, up to the height of the window less the bars, inside the window.
func _fit() -> void:
	var view := panel.get_viewport_rect().size
	var w := _width()
	var need := _box.get_combined_minimum_size()
	_scroll.custom_minimum_size = Vector2(w, minf(need.y + (14.0 if need.x > w else 0.0), maxf(view.y - 160.0, 120.0)))
	panel.update_minimum_size()
	var size := panel.get_combined_minimum_size()
	panel.offset_right = -12.0
	panel.offset_left = -12.0 - size.x
	panel.offset_bottom = panel.offset_top + size.y


static func _n(v, fmt := "%.0f") -> String:
	return fmt % float(v)


static func _nps(v) -> String:
	var f := float(v)
	if is_equal_approx(f, 0.75):
		return "3/4"
	return str(int(f)) if is_equal_approx(f, roundf(f)) else "%.1f" % f


func _kind(k: String) -> String:
	match k:
		"column":
			return tr("Column")
		"tank":
			return tr("Tank")
		"pump":
			return tr("Pump")
		"line":
			return tr("Low point of a line")
	return tr("Vessel")


func _show() -> void:
	_fit.call_deferred()
	_clear()
	panel.visible = true
	_box.add_child(_label(tr("Drainage"), 15))
	if info.is_empty():
		_note(tr("Asking DWSIM for the drainage of the plant..."))
		return
	var draw := CheckBox.new()
	draw.name = "drainage_generate"
	draw.text = tr("Draw the drainage in the plant")
	draw.button_pressed = bool(info.get("generated", false))
	draw.focus_mode = Control.FOCUS_NONE
	for k in ["font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color", "font_focus_color"]:
		draw.add_theme_color_override(k, DARK)
	draw.toggled.connect(func(on): generate(on))
	_box.add_child(draw)
	_note(tr("The closed drain drum holds %s m³ (%s x %s m), and its pump sends %s m³/h to the slop tank.") % [_n(info.get("drum", 0), "%.1f"),
		_n(float(info.get("drumDiameter", 0)) / 1000.0, "%.1f"), _n(float(info.get("drumLength", 0)) / 1000.0, "%.1f"), _n(info.get("pump", 0))])
	_note(tr("The paved process area of %s m² gives %s m³/h of rain to %s catch basins and a pipe of DN %s.") % [_n(info.get("area", 0)),
		_n(info.get("storm", 0)), _n(info.get("basins", 0)), _n(info.get("stormPipe", 0))])
	_note(tr("The oil-water separator takes %s m³/h in a basin of %s x %s m (API 421).") % [_n(info.get("separator", 0)),
		_n(float(info.get("separatorWidth", 0)) / 1000.0, "%.1f"), _n(float(info.get("separatorLength", 0)) / 1000.0, "%.1f")])

	# the rain, the runoff and the double block
	var row := HBoxContainer.new()
	row.name = "drainage_values"
	row.add_theme_constant_override("separation", 8)
	var rain := _spin(float(info.get("rain", 120.0)), 5.0, 500.0, 5.0)
	rain.name = "drainage_rain"
	rain.value_changed.connect(func(v): set_value("rain", "mmh", v))
	var runoff := _spin(float(info.get("runoff", 0.9)), 0.05, 1.0, 0.05)
	runoff.name = "drainage_runoff"
	runoff.value_changed.connect(func(v): set_value("runoff", "c", v))
	var dbb := _spin(float(info.get("doubleBlock", 10.0)), 0.0, 1000.0, 1.0)
	dbb.name = "drainage_double"
	dbb.value_changed.connect(func(v): set_value("doubleBlock", "barg", v))
	row.add_child(_label(tr("Rain, mm/h")))
	row.add_child(rain)
	row.add_child(_label(tr("Runoff")))
	row.add_child(runoff)
	row.add_child(_label(tr("Double block above, barg")))
	row.add_child(dbb)
	_box.add_child(row)

	# the drain points
	var grid := GridContainer.new()
	grid.name = "drainage_points"
	grid.columns = 7
	grid.add_theme_constant_override("h_separation", 10)
	grid.add_theme_constant_override("v_separation", 4)
	for h in [tr("Drain"), tr("Kind"), tr("Fluid"), tr("°C"), tr("barg"), tr("Drains to"), tr("Valves")]:
		grid.add_child(_label(h, 12, GREY))
	var warned := false
	for p in info.get("points", []):
		_row(grid, p)
		warned = warned or not (p.get("warnings", []) as Array).is_empty()
	_box.add_child(grid)
	for p in info.get("points", []):
		if bool(p.get("off", false)) and str(p.get("reason", "")) != "":
			_note(tr("%s doesn't get a drain valve. %s") % [str(p.get("tag", "")), str(p.get("reason", ""))])
	if warned:
		_note(tr("Some drains have a warning: hover over their name to read it."))

	# the places of the separator and the slop tank
	var moves := HBoxContainer.new()
	moves.add_theme_constant_override("separation", 8)
	for k in [["separator", tr("Move the separator")], ["slop", tr("Move the slop tank")]]:
		var mb := Button.new()
		mb.name = "drainage_move_" + k[0]
		mb.text = k[1]
		mb.focus_mode = Control.FOCUS_NONE
		var what: String = k[0]
		mb.pressed.connect(func(): start(what))
		moves.add_child(mb)
	if bool(info.get("movedSeparator", false)) or bool(info.get("movedSlop", false)):
		var back := Button.new()
		back.name = "drainage_back"
		back.text = tr("Put them back in DWSIM's places")
		back.focus_mode = Control.FOCUS_NONE
		back.pressed.connect(func():
			move("separator", null)
			move("slop", null))
		moves.add_child(back)
	_box.add_child(moves)
	for w in info.get("warnings", []):
		_note(str(w))
	_note(tr("This is a screening: the rational method for the rain, API 421 for the separator, and a closed drain drum that holds the largest hold-up drained to it."))


func _spin(value: float, lo: float, hi: float, step: float) -> SpinBox:
	var s := SpinBox.new()
	s.min_value = lo
	s.max_value = hi
	s.step = step
	s.value = value
	s.custom_minimum_size = Vector2(90, 0)
	s.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	return s


func _row(grid: GridContainer, p: Dictionary) -> void:
	var id := str(p.get("id", ""))
	var off := bool(p.get("off", false))
	var reason := str(p.get("reason", ""))
	var on := CheckBox.new()
	on.name = "drainage_on_" + id
	on.text = str(p.get("tag", ""))
	on.button_pressed = not off
	on.focus_mode = Control.FOCUS_NONE
	on.tooltip_text = "\n".join(PackedStringArray(p.get("warnings", [])))
	for k in ["font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color", "font_focus_color"]:
		on.add_theme_color_override(k, DARK)
	# DWSIM leaves a point out by itself when it can't drain it (a flowsheet not solved)
	on.disabled = off and not bool(p.get("userOff", false))
	on.toggled.connect(func(v): set_off(id, not v))
	grid.add_child(on)
	grid.add_child(_label(_kind(str(p.get("kind", "")))))
	if off:
		grid.add_child(_label(tr("Left out"), 12, GREY))
		for i in 4:
			grid.add_child(_label(""))
		return
	grid.add_child(_label(tr("Burns or poisons") if bool(p.get("hazardous", false)) else tr("Water or inert")))
	grid.add_child(_label(_n(p.get("temperature", 0))))
	grid.add_child(_label(_n(p.get("pressure", 0), "%.1f")))
	# the drain it goes to: DWSIM's choice by the fluid, or the user's
	var route := OptionButton.new()
	route.name = "drainage_route_" + id
	route.focus_mode = Control.FOCUS_NONE
	route.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	route.add_item(tr("By the fluid: closed drain") if bool(p.get("hazardous", false)) else tr("By the fluid: oily water drain"))
	route.add_item(tr("Closed drain"))
	route.add_item(tr("Oily water drain"))
	route.selected = 0 if not bool(p.get("typed", false)) else (1 if str(p.get("route", "")) == "closed" else 2)
	route.item_selected.connect(func(i): set_route(id, null if i == 0 else ("closed" if i == 1 else "open")))
	grid.add_child(route)
	var valves := tr("2 x %s in") if bool(p.get("doubleBlock", false)) else tr("1 x %s in")
	grid.add_child(_label(valves % _nps(p.get("valve", 1))))
