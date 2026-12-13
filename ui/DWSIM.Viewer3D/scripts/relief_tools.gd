class_name ReliefTools
extends Node
## The Relief category of the Site menu: the panel of the relief system of the plant (the relief valves with their
## design pressures, loads, orifices and where they relieve, the bands of the flare type, and the switch that draws
## the system in the plant), and the tool that moves the flare. DWSIM keeps the changes ("relief.edit") and answers
## the panel with "relief.info".

const DARK := Color(0.16, 0.2, 0.26)
const GREY := Color(0.45, 0.5, 0.56)

var main: Node3D
## The tool in hand: "relief" (the panel) or "flare" (moving the flare), or "".
var tool := ""
## The last relief DWSIM sent ("relief.info").
var info := {}
var panel: PanelContainer
var _box: VBoxContainer
var _scroll: ScrollContainer
var _ghost: MeshInstance3D


func _init(owner_main: Node3D) -> void:
	main = owner_main


func _ready() -> void:
	panel = PanelContainer.new()
	panel.name = "relief_panel"
	panel.visible = false
	panel.add_theme_stylebox_override("panel", main._panel_style())
	panel.set_anchors_and_offsets_preset(Control.PRESET_TOP_RIGHT)
	panel.offset_left = -712
	panel.offset_right = -12
	# a wider table grows to the left, into the window
	panel.grow_horizontal = Control.GROW_DIRECTION_BEGIN
	panel.offset_top = 60
	_scroll = ScrollContainer.new()
	_scroll.name = "relief_scroll"
	_scroll.custom_minimum_size = Vector2(680, 0)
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
	var c := CylinderMesh.new()
	c.top_radius = 1.0
	c.bottom_radius = 1.6
	c.height = 10.0
	_ghost.mesh = c
	var m := StandardMaterial3D.new()
	m.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	m.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	m.albedo_color = Color(1.0, 0.45, 0.1, 0.45)
	_ghost.material_override = m
	_ghost.visible = false
	main.add_child(_ghost)


func active() -> bool:
	return tool != ""


# --- the tiles ---------------------------------------------------------------------------------------

const TOOLS := [["relief", "Relief system", "The relief valves of the plant with their loads and orifices, the flare, and the switch that draws them in the plant", "flare"],
	["flare", "Move the flare", "Puts the flare and its knock-out drum where you click on the ground", "move-flare"]]


## The tiles of the Relief category of the Site menu.
func fill(grid: GridContainer, builder) -> void:
	for t in TOOLS:
		var b := Button.new()
		b.name = "relief_" + t[0]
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
	if main.drainage_tools != null:
		main.drainage_tools.stop()
	stop()
	tool = k
	if k == "relief":
		_show()
		ask()
	else:
		main.site_builder.say(tr("Click on the ground where the flare goes. Esc puts the tool down."))


func stop() -> void:
	tool = ""
	panel.visible = false
	_ghost.visible = false
	if main.site_builder != null:
		main.site_builder.say("")


## Asks DWSIM for the relief of the plant.
func ask() -> void:
	main.link.send({"type": "relief.basis"})


## The scene came back: the panel asks for the relief again, since what it shows may have changed.
func refresh() -> void:
	if tool == "relief":
		ask()


func on_info(m: Dictionary) -> void:
	info = m
	if tool == "relief":
		_show()


func _send(m: Dictionary) -> void:
	m["type"] = "relief.edit"
	main.link.send(m)


## Asks DWSIM to build the relief system as a flare network of the Pipe Network (DWSIM Premium+).
func build_network() -> void:
	main.link.send({"type": "relief.network"})


func generate(on: bool) -> void:
	_send({"op": "generate", "on": on})


func set_design(obj: String, barg) -> void:
	_send({"op": "design", "object": obj, "barg": barg})


func set_off(obj: String, off: bool) -> void:
	_send({"op": "off", "object": obj, "off": off})


func set_bands(ground_th: float, elevated_th: float) -> void:
	_send({"op": "bands", "ground": ground_th * 1000.0, "elevated": elevated_th * 1000.0})


## Moves the flare to a point of the ground (the window's frame), or gives it back to DWSIM (null).
func move_flare(p) -> void:
	if p == null:
		_send({"op": "flare", "at": null})
	else:
		var q: Vector3 = p
		_send({"op": "flare", "at": [roundf(q.x * 1000.0), roundf(-q.z * 1000.0)]})


# --- the flare tool ----------------------------------------------------------------------------------

func handle(event: InputEvent) -> bool:
	if tool == "":
		return false
	if event is InputEventKey and event.pressed and not event.echo and (event as InputEventKey).keycode == KEY_ESCAPE:
		stop()
		return true
	if tool != "flare":
		return false
	if event is InputEventMouseMotion:
		var p = _ground((event as InputEventMouseMotion).position)
		_ghost.visible = p != null
		if p != null:
			_ghost.position = (p as Vector3) + Vector3(0, 5.0, 0)
		return false
	if event is InputEventMouseButton and event.pressed and (event as InputEventMouseButton).button_index == MOUSE_BUTTON_LEFT:
		var p = _ground((event as InputEventMouseButton).position)
		if p == null:
			return true
		move_flare(p)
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


func _note(text: String) -> void:
	var l := _label(text, 12)
	l.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	l.custom_minimum_size = Vector2(minf(660.0, panel.get_viewport_rect().size.x - 110.0), 0)
	_box.add_child(l)


func _clear() -> void:
	for c in _box.get_children():
		_box.remove_child(c)
		c.queue_free()


## The sentence of the flare: its type, the peak relief it takes and its header.
func flare_text() -> String:
	var peak := float(info.get("peak", 0.0))
	if peak <= 0.0:
		return tr("The valves don't relieve to the flare.")
	var nps := _nps(info.get("header", 0.0))
	match str(info.get("flareType", "")):
		"ground":
			return tr("An enclosed ground flare takes the peak relief of %s kg/h through a header of %s in.") % [_kg(peak), nps]
		"elevated-large":
			return tr("An elevated flare with a larger knock-out drum and a seal drum takes the peak relief of %s kg/h through a header of %s in.") % [_kg(peak), nps]
	return tr("An elevated flare takes the peak relief of %s kg/h through a header of %s in.") % [_kg(peak), nps]


static func _kg(v: float) -> String:
	var s := str(int(roundf(v)))
	var out := ""
	while s.length() > 3:
		out = " " + s.substr(s.length() - 3) + out
		s = s.substr(0, s.length() - 3)
	return s + out


static func _nps(v) -> String:
	var f := float(v)
	return str(int(f)) if is_equal_approx(f, roundf(f)) else "%.1f" % f


## The panel as tall as what it shows, up to the height of the window less the bars.
func _fit() -> void:
	var view := panel.get_viewport_rect().size
	var room: float = view.y - 160.0
	# on a small or scaled window the panel keeps inside it, and its table scrolls sideways
	var w := minf(680.0, view.x - 80.0)
	var need := _box.get_combined_minimum_size()
	_scroll.custom_minimum_size = Vector2(w, minf(need.y + (14.0 if need.x > w else 0.0), maxf(room, 120.0)))
	panel.update_minimum_size()
	# the right edge stays 12 px from the window's, and the panel takes the size of what it shows
	var size := panel.get_combined_minimum_size()
	panel.offset_right = -12.0
	panel.offset_left = -12.0 - size.x
	panel.offset_bottom = panel.offset_top + size.y


func _show() -> void:
	_fit.call_deferred()
	_clear()
	panel.visible = true
	_box.add_child(_label(tr("Relief system"), 15))
	if info.is_empty():
		_note(tr("Asking DWSIM for the relief of the plant..."))
		return
	var draw := CheckBox.new()
	draw.name = "relief_generate"
	draw.text = tr("Draw the relief system in the plant")
	draw.button_pressed = bool(info.get("generated", false))
	draw.focus_mode = Control.FOCUS_NONE
	for k in ["font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color", "font_focus_color"]:
		draw.add_theme_color_override(k, DARK)
	draw.toggled.connect(func(on): generate(on))
	_box.add_child(draw)
	_note(flare_text())

	# the bands of the flare type
	var bands := HBoxContainer.new()
	bands.add_theme_constant_override("separation", 8)
	bands.alignment = BoxContainer.ALIGNMENT_BEGIN
	var ground := _spin(float(info.get("ground", 50000.0)) / 1000.0, 0.0, 100000.0, 1.0)
	ground.name = "relief_ground"
	var elevated := _spin(float(info.get("elevated", 500000.0)) / 1000.0, 0.0, 1000000.0, 10.0)
	elevated.name = "relief_elevated"
	bands.add_child(_label(tr("Ground flare up to, t/h")))
	bands.add_child(ground)
	bands.add_child(_label(tr("Elevated flare up to, t/h")))
	bands.add_child(elevated)
	var apply_bands := func(_v): set_bands(ground.value, elevated.value)
	ground.value_changed.connect(apply_bands)
	elevated.value_changed.connect(apply_bands)
	_box.add_child(bands)

	# the valves
	var grid := GridContainer.new()
	grid.name = "relief_valves"
	grid.columns = 7
	grid.add_theme_constant_override("h_separation", 10)
	grid.add_theme_constant_override("v_separation", 4)
	for h in [tr("Valve"), tr("Equipment"), tr("Set, barg"), tr("Load, kg/h"), tr("Case"), tr("Orifice"), tr("Relieves to")]:
		grid.add_child(_label(h, 12, GREY))
	for c in info.get("cases", []):
		_row(grid, c)
	_box.add_child(grid)
	for c in info.get("cases", []):
		if bool(c.get("off", false)) and str(c.get("reason", "")) != "":
			_note(tr("%s doesn't get a relief valve. %s") % [str(c.get("tag", "")), str(c.get("reason", ""))])
	if (info.get("cases", []) as Array).is_empty():
		_note(tr("The flowsheet doesn't have a vessel, a column or a pressurized tank."))

	# the flare's place
	var row := HBoxContainer.new()
	row.add_theme_constant_override("separation", 8)
	var move := Button.new()
	move.name = "relief_move"
	move.text = tr("Move the flare")
	move.focus_mode = Control.FOCUS_NONE
	move.pressed.connect(func(): start("flare"))
	row.add_child(move)
	if bool(info.get("dragged", false)):
		var back := Button.new()
		back.name = "relief_back"
		back.text = tr("Put the flare back in DWSIM's place")
		back.focus_mode = Control.FOCUS_NONE
		back.pressed.connect(func(): move_flare(null))
		row.add_child(back)
	_box.add_child(row)
	for w in info.get("warnings", []):
		_note(str(w))
	# the flare network the flowsheet calculates: the Pipe Network of DWSIM Premium+
	var net: Dictionary = info.get("network", {}) if info.get("network") is Dictionary else {}
	if bool(net.get("available", false)) and bool(net.get("licensed", false)):
		_note(tr("This is a screening by API 520 and API 521."))
		if net.get("network") != null:
			_note(tr("The flowsheet has the flare network %s, and the Pipe Network calculates its back pressures.") % str(net["network"]))
		elif bool(info.get("generated", false)):
			var build := Button.new()
			build.name = "relief_network"
			build.text = tr("Build the flare network in the flowsheet")
			build.tooltip_text = tr("The Pipe Network gets the valves, the laterals and the header with the lengths and rises of the plant, the knock-out drum and the flare, and calculates their back pressures.")
			build.focus_mode = Control.FOCUS_NONE
			build.pressed.connect(build_network)
			_box.add_child(build)
		else:
			_note(tr("Draw the relief system in the plant to build its flare network in the flowsheet."))
	else:
		_note(tr("This is a screening by API 520 and API 521. The Pipe Network of DWSIM Premium+ calculates the flare network with its back pressures."))


func _spin(value: float, lo: float, hi: float, step: float) -> SpinBox:
	var s := SpinBox.new()
	s.min_value = lo
	s.max_value = hi
	s.step = step
	s.value = value
	s.custom_minimum_size = Vector2(96, 0)
	s.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	return s


func _row(grid: GridContainer, c: Dictionary) -> void:
	var obj := str(c.get("object", ""))
	var off := bool(c.get("off", false))
	var reason := str(c.get("reason", ""))
	var tip := "\n".join(PackedStringArray(c.get("warnings", [])))
	var on := CheckBox.new()
	on.name = "relief_on_" + obj
	on.text = "PSV-" + str(c.get("tag", ""))
	on.button_pressed = not off
	on.focus_mode = Control.FOCUS_NONE
	on.tooltip_text = tip
	for k in ["font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color", "font_focus_color"]:
		on.add_theme_color_override(k, DARK)
	# DWSIM leaves a piece of equipment out by itself when it doesn't need a valve (an atmospheric tank)
	on.disabled = off and reason != ""
	on.toggled.connect(func(v): set_off(obj, not v))
	grid.add_child(on)
	grid.add_child(_label(str(c.get("tag", ""))))
	if off:
		var why := _label(tr("Not needed") if reason != "" else tr("Left out"), 12, GREY)
		why.tooltip_text = reason
		why.mouse_filter = Control.MOUSE_FILTER_PASS
		grid.add_child(why)
		for i in 4:
			grid.add_child(_label(""))
		return
	var set_p := _spin(float(c.get("design", 0.0)), 0.1, 1000.0, 0.1)
	set_p.name = "relief_design_" + obj
	set_p.tooltip_text = tr("Typed by the user") if bool(c.get("typed", false)) else tr("DWSIM's: the larger of the operating pressure plus 10 % and plus 1.7 bar")
	set_p.value_changed.connect(func(v): set_design(obj, v))
	grid.add_child(set_p)
	grid.add_child(_label(_kg(float(c.get("rate", 0.0)))))
	grid.add_child(_label(tr("Fire") if str(c.get("governing", "")) == "fire" else tr("Blocked outlet")))
	grid.add_child(_label(tr("%s (%s x %s in)") % [str(c.get("orifice", "")), _nps(c.get("inlet", 0)), _nps(c.get("outlet", 0))]))
	grid.add_child(_label(tr("Flare") if str(c.get("destination", "")) == "flare" else tr("Atmosphere")))
