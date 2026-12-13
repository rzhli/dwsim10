class_name ColourMode
extends Node
## The colour mode of the window: the lines take the colour of a process variable of their stream (temperature,
## pressure, vapor fraction, mass flow, velocity, density or the fraction of a compound) and, for temperature and
## pressure, the equipment takes the colour of its operating conditions. A legend at the bottom left shows the scale in
## the flowsheet's units, and the hover tells the value. DWSIM keeps the mode with the flowsheet ("colour.edit") and
## answers with "colour.info"; the lines and items carry their values as numbers in SI ("num").

## A one-hue scale for magnitudes (light to dark) and a two-hue scale around a neutral grey for temperature and
## pressure (ColorBrewer Blues and RdBu). The blues start at a mid tone: the palest ones vanish on the paving.
const SEQ := ["#9ecae1", "#6baed6", "#4292c6", "#2171b5", "#08519c", "#08306b"]
const DIV := ["#2166ac", "#67a9cf", "#c4c4c4", "#ef8a62", "#b2182b"]
## The variables in the order of the list, the key of each in "num", and the names the list shows.
const VARIABLES := ["temperature", "pressure", "vaporFraction", "massFlow", "velocity", "density", "fraction"]
const KEYS := {"temperature": "t", "pressure": "p", "vaporFraction": "vf", "massFlow": "m", "velocity": "v", "density": "rho", "fraction": "x"}
const NAMES := ["Temperature", "Pressure", "Vapor fraction", "Mass flow", "Velocity", "Density", "Fraction of a compound"]
## Temperature and pressure diverge from the ambient: 25 °C and 1 atm sit at the grey middle of the scale.
const CENTRE := {"temperature": 298.15, "pressure": 101325.0}
## The colours are cut into this many steps, so that the lines share a few materials.
const STEPS := 48
## The units when DWSIM hasn't told the flowsheet's: the value shown is a · SI + b.
const DEFAULT_UNITS := {
	"temperature": {"unit": "C", "a": 1.0, "b": -273.15},
	"pressure": {"unit": "bar", "a": 1e-5, "b": 0.0},
	"massFlow": {"unit": "kg/h", "a": 3600.0, "b": 0.0},
	"velocity": {"unit": "m/s", "a": 1.0, "b": 0.0},
	"density": {"unit": "kg/m3", "a": 1.0, "b": 0.0},
	"vaporFraction": {"unit": "", "a": 1.0, "b": 0.0},
	"fraction": {"unit": "", "a": 1.0, "b": 0.0},
}

var main: Node3D
## The variable that colours the plant, or "" when the mode is off.
var variable := ""
## The variable the mode comes back with (Shift+V).
var last := "temperature"
var compound := ""
var basis := "mole"
## The ends the user typed, SI (null: the range of the plant), and the logarithmic scale.
var user_min = null
var user_max = null
var log_scale := false
var units: Dictionary = DEFAULT_UNITS.duplicate(true)
var compounds: Array = []
## The ends of the scale the colours use now, SI.
var lo := 0.0
var hi := 1.0
var panel: PanelContainer

var _title: Label
var _bar: TextureRect
var _lo_label: Label
var _mid_label: Label
var _hi_label: Label
var _var_pick: OptionButton
var _comp_row: HBoxContainer
var _comp_pick: OptionButton
var _basis_pick: OptionButton
var _min_edit: LineEdit
var _max_edit: LineEdit
var _log_box: CheckBox
var _mats := {}
var _grey: StandardMaterial3D
var _updating := false
var _asked := false
var _insulation_was := true
var _tinted := false


func _init(owner_main: Node3D) -> void:
	main = owner_main


func _ready() -> void:
	_grey = _mat(Color(0.62, 0.63, 0.65), 0.8)
	_build_panel()


func is_on() -> bool:
	return variable != ""


## Shift+V and the row of the Layers menu: the mode on with the variable it had, or off.
func toggle() -> void:
	set_variable("" if is_on() else (last if last != "" else "temperature"))


func set_variable(v: String) -> void:
	if v != "" and not VARIABLES.has(v):
		return
	if v != variable:
		user_min = null
		user_max = null
		log_scale = v == "massFlow"
	_switch(v)
	if v == "fraction" and compound == "" and not compounds.is_empty():
		compound = str(compounds[0])
	_send({"op": "variable", "value": v})
	refresh()


func set_compound(c: String) -> void:
	if c != compound:
		user_min = null
		user_max = null
	compound = c
	_send({"op": "compound", "value": c})
	refresh()


func set_basis(b: String) -> void:
	basis = b
	_send({"op": "basis", "value": b})
	refresh()


## The ends of the scale, SI; null for the range of the plant.
func set_range(mn, mx) -> void:
	if mn != null and mx != null and not (float(mx) > float(mn)):
		main._show_toast("The top of the scale must be above its bottom.")
		_fill_panel()
		return
	user_min = mn
	user_max = mx
	_send({"op": "range", "min": mn, "max": mx})
	refresh()


func set_log(on: bool) -> void:
	log_scale = on
	_send({"op": "log", "value": on})
	refresh()


## The insulation hides the colour of a line: it goes while the mode is on and comes back after.
func _switch(v: String) -> void:
	var was_on := is_on()
	variable = v
	if v != "":
		last = v
	if main.insulation_root == null:
		return
	if v != "" and not was_on:
		_insulation_was = main.insulation_root.visible
		main.insulation_root.visible = false
	elif v == "" and was_on:
		main.insulation_root.visible = _insulation_was


# --- the link --------------------------------------------------------------------------------------------

func _can_send() -> bool:
	var link = main.link
	return link != null and link.has_method("send") and not link.is_remote() and not link.is_view()


func _send(m: Dictionary) -> void:
	if not _can_send():
		return
	m["type"] = "colour.edit"
	main.link.send(m)


## A new connection (a full scene): the window asks for the mode again.
func reset_ask() -> void:
	_asked = false


## Asks DWSIM for the mode kept with the flowsheet, once a connection: the answer turns the mode on as it was saved.
func ask() -> void:
	if _asked or not _can_send():
		return
	_asked = true
	main.link.send({"type": "colour.basis"})


func on_info(m: Dictionary) -> void:
	var u = m.get("units", {})
	if u is Dictionary:
		for k in u.keys():
			if u[k] is Dictionary:
				units[k] = u[k]
	var c = m.get("compounds", [])
	if c is Array:
		compounds = c
	var s = m.get("settings", {})
	if s is Dictionary:
		_switch(str(s.get("variable", "")))
		compound = str(s.get("compound", "")) if s.get("compound") != null else ""
		basis = str(s.get("basis", "mole"))
		user_min = s.get("min")
		user_max = s.get("max")
		log_scale = bool(s.get("log", false))
	refresh()


# --- the values and the colours ----------------------------------------------------------------------

## The value of an object for the mode, SI, or null when it doesn't have one (a line without a stream, an item
## when the mode colours by anything but temperature or pressure).
func value_of(id: String):
	if not main.entries.has(id):
		return null
	var e: Dictionary = main.entries[id]
	var data = e.get("data", {})
	if not (data is Dictionary):
		return null
	if e.get("kind", "") == "item" and not CENTRE.has(variable):
		return null
	var num = data.get("num")
	if not (num is Dictionary):
		return null
	var key: String = KEYS.get(variable, "")
	if key == "" or not num.has(key) or num[key] == null:
		return null
	return float(num[key])


## Where a value falls on the scale, 0 to 1; -1 when the scale can't place it (a flow of zero on a logarithmic scale).
func position_of(v: float) -> float:
	if log_scale:
		if v <= 0.0 or lo <= 0.0:
			return -1.0
		return clampf((log(v) - log(lo)) / maxf(log(hi) - log(lo), 1e-9), 0.0, 1.0)
	if CENTRE.has(variable):
		var c := clampf(float(CENTRE[variable]), lo, hi)
		if v <= c:
			return 0.5 * clampf((v - lo) / maxf(c - lo, 1e-12), 0.0, 1.0) if c > lo else 0.5
		return 0.5 + 0.5 * clampf((v - c) / maxf(hi - c, 1e-12), 0.0, 1.0)
	return clampf((v - lo) / maxf(hi - lo, 1e-12), 0.0, 1.0)


func ramp() -> Array:
	return DIV if CENTRE.has(variable) else SEQ


func colour_at(t: float) -> Color:
	var stops := ramp()
	var x := clampf(t, 0.0, 1.0) * float(stops.size() - 1)
	var i := mini(int(floor(x)), stops.size() - 2)
	return Color(stops[i]).lerp(Color(stops[i + 1]), x - float(i))


## The tint of an object in the mode (main._overlay_for puts it under the selection, the hover and the alarms).
func overlay(id: String) -> Material:
	if not is_on() or not main.entries.has(id):
		return null
	var kind: String = main.entries[id].get("kind", "")
	if kind != "line" and kind != "item":
		return null
	var v = value_of(id)
	if v == null:
		# the equipment steps back behind the lines it doesn't colour; a line without the value goes grey
		return _grey if kind == "line" else main._system_mat("#ffffff", 0.55)
	var t := position_of(float(v))
	if t < 0.0:
		return _grey
	var step := int(round(t * float(STEPS - 1)))
	var key := str(step) + "/" + variable
	if not _mats.has(key):
		_mats[key] = _mat(colour_at(float(step) / float(STEPS - 1)), 0.88)
	return _mats[key]


func _mat(c: Color, alpha: float) -> StandardMaterial3D:
	var m := StandardMaterial3D.new()
	m.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	m.roughness = 0.55
	c.a = alpha
	m.albedo_color = c
	return m


## Works the range of the plant out again, draws the legend and tints every line and item again: after a new scene,
## new values and every change of the mode.
func refresh() -> void:
	ask()
	if is_on():
		_range()
	_mats.clear()
	_fill_panel()
	# with the mode off the objects keep the tint they have, unless the mode had tinted them
	if not is_on() and not _tinted:
		return
	_tinted = is_on()
	for id in main.entries.keys():
		var kind: String = main.entries[id].get("kind", "")
		if kind == "line" or kind == "item":
			main._tint(str(id), main.selected.has(str(id)))


func _range() -> void:
	var vals: Array = []
	for id in main.entries.keys():
		var v = value_of(str(id))
		if v != null and (not log_scale or float(v) > 0.0):
			vals.append(float(v))
	var a := 0.0
	var b := 1.0
	if not vals.is_empty():
		a = vals.min()
		b = vals.max()
	if user_min != null:
		a = float(user_min)
	if user_max != null:
		b = float(user_max)
	if not (b > a):
		var pad := maxf(absf(a) * 0.01, 1e-6)
		a -= pad
		b += pad
	if log_scale and a <= 0.0:
		a = b * 1e-3 if b > 0.0 else 1e-6
	lo = a
	hi = b


# --- what the user reads ---------------------------------------------------------------------------------

func shown(v: float) -> float:
	var u: Dictionary = units.get(variable, {})
	return float(u.get("a", 1.0)) * v + float(u.get("b", 0.0))


func from_shown(x: float) -> float:
	var u: Dictionary = units.get(variable, {})
	var a := float(u.get("a", 1.0))
	return (x - float(u.get("b", 0.0))) / (a if a != 0.0 else 1.0)


func unit() -> String:
	return str(units.get(variable, {}).get("unit", ""))


## A number with three significant figures (a temperature keeps its tenths).
static func fmt(x: float) -> String:
	if x == 0.0:
		return "0"
	var mag := floori(log(absf(x)) / log(10.0))
	var decimals := clampi(2 - mag, 0, 6)
	return String.num(x, decimals)


## The title of the legend: the variable with its unit, or the fraction of the compound.
func title() -> String:
	match variable:
		"temperature": return tr("Temperature (%s)") % unit()
		"pressure": return tr("Pressure (%s)") % unit()
		"massFlow": return tr("Mass flow (%s)") % unit()
		"velocity": return tr("Velocity (%s)") % unit()
		"density": return tr("Density (%s)") % unit()
		"vaporFraction": return tr("Vapor fraction")
		"fraction":
			return (tr("Mass fraction of %s") if basis == "mass" else tr("Mole fraction of %s")) % compound
	return ""


## The line the hover adds under the tag: the value of the object, or nothing.
func hover_text(id: String) -> String:
	if not is_on():
		return ""
	var v = value_of(id)
	if v == null:
		return ""
	var u := unit()
	var x := fmt(shown(float(v))) + (" " + u if u != "" else "")
	var name := title() if variable == "fraction" else tr(NAMES[VARIABLES.find(variable)])
	return "%s: %s" % [name, x]


# --- the panel ---------------------------------------------------------------------------------------------

func _build_panel() -> void:
	panel = PanelContainer.new()
	panel.name = "colour_panel"
	panel.visible = false
	panel.add_theme_stylebox_override("panel", main._panel_style())
	var box := VBoxContainer.new()
	box.add_theme_constant_override("separation", 6)
	panel.add_child(box)

	var head := HBoxContainer.new()
	head.name = "colour_head"
	head.add_theme_constant_override("separation", 8)
	box.add_child(head)
	var by := Label.new()
	by.text = "Colour by"
	by.add_theme_color_override("font_color", Color(0.11, 0.15, 0.2))
	by.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	head.add_child(by)
	_var_pick = OptionButton.new()
	_var_pick.name = "colour_variable"
	_var_pick.focus_mode = Control.FOCUS_NONE
	_var_pick.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_var_pick.add_item(tr("Off"))
	for n in NAMES:
		_var_pick.add_item(tr(n))
	_var_pick.item_selected.connect(func(i):
		if not _updating:
			set_variable("" if i == 0 else VARIABLES[i - 1]))
	head.add_child(_var_pick)

	_comp_row = HBoxContainer.new()
	_comp_row.name = "colour_compound_row"
	_comp_row.add_theme_constant_override("separation", 8)
	box.add_child(_comp_row)
	_comp_pick = OptionButton.new()
	_comp_pick.name = "colour_compound"
	_comp_pick.focus_mode = Control.FOCUS_NONE
	_comp_pick.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	# the names of the compounds stay as DWSIM has them
	_comp_pick.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	_comp_pick.item_selected.connect(func(i):
		if not _updating and i >= 0 and i < compounds.size():
			set_compound(str(compounds[i])))
	_comp_row.add_child(_comp_pick)
	_basis_pick = OptionButton.new()
	_basis_pick.name = "colour_basis"
	_basis_pick.focus_mode = Control.FOCUS_NONE
	_basis_pick.add_item(tr("Mole"))
	_basis_pick.add_item(tr("Mass"))
	_basis_pick.item_selected.connect(func(i):
		if not _updating:
			set_basis("mass" if i == 1 else "mole"))
	_comp_row.add_child(_basis_pick)

	_title = Label.new()
	_title.name = "colour_title"
	_title.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	_title.add_theme_color_override("font_color", Color(0.11, 0.15, 0.2))
	_title.add_theme_font_size_override("font_size", 15)
	box.add_child(_title)
	_bar = TextureRect.new()
	_bar.name = "colour_bar"
	_bar.custom_minimum_size = Vector2(240, 16)
	_bar.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	_bar.stretch_mode = TextureRect.STRETCH_SCALE
	box.add_child(_bar)
	var ticks := HBoxContainer.new()
	box.add_child(ticks)
	_lo_label = _tick(ticks, HORIZONTAL_ALIGNMENT_LEFT)
	_mid_label = _tick(ticks, HORIZONTAL_ALIGNMENT_CENTER)
	_hi_label = _tick(ticks, HORIZONTAL_ALIGNMENT_RIGHT)

	var range_row := HBoxContainer.new()
	range_row.name = "colour_range"
	range_row.add_theme_constant_override("separation", 6)
	box.add_child(range_row)
	var from := Label.new()
	from.text = "From"
	from.add_theme_color_override("font_color", Color(0.11, 0.15, 0.2))
	from.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	range_row.add_child(from)
	_min_edit = _edit(range_row, "colour_min", tr("Bottom of the scale; empty for the lowest value of the plant"))
	var to := Label.new()
	to.text = "to"
	to.add_theme_color_override("font_color", Color(0.11, 0.15, 0.2))
	to.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	range_row.add_child(to)
	_max_edit = _edit(range_row, "colour_max", tr("Top of the scale; empty for the highest value of the plant"))
	var auto := Button.new()
	auto.name = "colour_auto"
	auto.text = "Auto"
	auto.tooltip_text = "The scale goes from the lowest to the highest value of the plant."
	auto.focus_mode = Control.FOCUS_NONE
	auto.pressed.connect(func(): set_range(null, null))
	range_row.add_child(auto)
	_log_box = CheckBox.new()
	_log_box.name = "colour_log"
	_log_box.text = "Log"
	_log_box.tooltip_text = "A logarithmic scale, for flows that span several decades."
	_log_box.focus_mode = Control.FOCUS_NONE
	for c in ["font_color", "font_pressed_color", "font_hover_color", "font_hover_pressed_color"]:
		_log_box.add_theme_color_override(c, Color(0.11, 0.15, 0.2))
	_log_box.toggled.connect(func(on):
		if not _updating:
			set_log(on))
	range_row.add_child(_log_box)
	main.hud.add_child(panel)


func _tick(row: HBoxContainer, align: HorizontalAlignment) -> Label:
	var l := Label.new()
	l.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	l.horizontal_alignment = align
	l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	l.add_theme_color_override("font_color", Color(0.2, 0.23, 0.28))
	l.add_theme_font_size_override("font_size", 13)
	row.add_child(l)
	return l


func _edit(row: HBoxContainer, node_name: String, tip: String) -> LineEdit:
	var e := LineEdit.new()
	e.name = node_name
	e.custom_minimum_size = Vector2(64, 0)
	e.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	e.tooltip_text = tip
	e.text_submitted.connect(func(_t): _typed_range())
	e.focus_exited.connect(_typed_range)
	row.add_child(e)
	return e


## The user typed an end of the scale in the flowsheet's units.
func _typed_range() -> void:
	if _updating:
		return
	var mn = _read(_min_edit.text)
	var mx = _read(_max_edit.text)
	var same_min: bool = (mn == null and user_min == null) or (mn != null and user_min != null and is_equal_approx(float(mn), float(user_min)))
	var same_max: bool = (mx == null and user_max == null) or (mx != null and user_max != null and is_equal_approx(float(mx), float(user_max)))
	if same_min and same_max:
		return
	set_range(mn, mx)


func _read(text: String):
	var t := text.strip_edges().replace(",", ".")
	if t == "" or not t.is_valid_float():
		return null
	return from_shown(t.to_float())


func _fill_panel() -> void:
	if panel == null:
		return
	_updating = true
	panel.visible = is_on()
	_var_pick.select(0 if not is_on() else VARIABLES.find(variable) + 1)
	_comp_row.visible = variable == "fraction"
	_comp_pick.clear()
	for c in compounds:
		_comp_pick.add_item(str(c))
	var ci := compounds.find(compound)
	if ci >= 0:
		_comp_pick.select(ci)
	_basis_pick.select(1 if basis == "mass" else 0)
	_title.text = title()
	var g := Gradient.new()
	g.offsets = PackedFloat32Array()
	g.colors = PackedColorArray()
	var stops := ramp()
	for i in stops.size():
		g.add_point(float(i) / float(stops.size() - 1), Color(stops[i]))
	var tex := GradientTexture1D.new()
	tex.gradient = g
	_bar.texture = tex
	_lo_label.text = fmt(shown(lo))
	_hi_label.text = fmt(shown(hi))
	var mid: float
	if log_scale and lo > 0.0:
		mid = sqrt(lo * hi)
	elif CENTRE.has(variable):
		mid = clampf(float(CENTRE[variable]), lo, hi)
	else:
		mid = (lo + hi) / 2.0
	_mid_label.text = fmt(shown(mid))
	if not _min_edit.has_focus():
		_min_edit.text = fmt(shown(float(user_min))) if user_min != null else ""
	if not _max_edit.has_focus():
		_max_edit.text = fmt(shown(float(user_max))) if user_max != null else ""
	_min_edit.placeholder_text = fmt(shown(lo))
	_max_edit.placeholder_text = fmt(shown(hi))
	_log_box.button_pressed = log_scale
	# a logarithmic scale for the quantities that can't be negative
	_log_box.visible = not CENTRE.has(variable)
	_updating = false
