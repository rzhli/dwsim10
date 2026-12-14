class_name PlantVR
extends Node3D
## Virtual reality with OpenXR, on a PC headset (a Meta Quest over Link or Air Link, a Valve Index, an HTC Vive, a
## Windows Mixed Reality headset). DWSIM starts the window for it ("Walk the Plant in VR": Godot's --xr-mode on and the
## window's --vr), and the person walks the plant as the field operator (field_mode.gd) at real scale:
## - the left stick walks along the way the head looks (pressed in, it runs), and the right stick turns in steps of
##   30 degrees (left and right) or, pushed forward, aims a teleport arc that moves the person where it lands when the
##   stick comes back;
## - A on the right controller does what E does on the keyboard (turns a valve, reads a dial, climbs a ladder, sits at a
##   desk), B lets go or closes, and while a valve is turned the right stick opens and shuts it;
## - the trigger of the right hand points at an item, and its card shows over the left wrist;
## - the menu button (or Y) of the left hand opens the tablet: the window's panels on a screen in the left hand, used
##   with the pointer of the right hand, with a number pad for the readings of the dials; X calls the board on the radio.
## Without a headset, the window says why and stays on the screen. The self-test drives the head and the hands by
## itself ("simulated"), so that the logic is checked without a headset.

const SNAP_DEG := 30.0
const TELEPORT_MAX := 12.0
const DEAD := 0.18
## The tablet draws the window's panels at fewer pixels than a screen, so that their text is large enough in the hand.
const TABLET_PX := Vector2i(1024, 640)
const TABLET_M := Vector2(0.44, 0.275)
const INK := Color(0.11, 0.15, 0.2)

var main: Node3D
## The headset is in use.
var on := false
## The self-test drives the head and the hands (no headset).
var simulated := false
## Why the headset didn't start, or "".
var message := ""
var origin: XROrigin3D
var head: XRCamera3D
var left: XRController3D
var right: XRController3D
var card: Label3D
var hint: Label3D
var tablet: MeshInstance3D
var tablet_open := false
var teleport_target := Vector3.INF
## The item the right hand points at, or "".
var pointed := ""
## The inputs of the simulated controllers: "L:name" or "R:name" -> value (Vector2, float or bool).
var sim := {}

var _tablet_vp: SubViewport
var _hud_parent: Node
var _ray: MeshInstance3D
var _arc: MeshInstance3D
var _marker: MeshInstance3D
var _keypad: PanelContainer
var _aiming := false
var _snap_armed := true
var _prev := {}
var _prev_body := Vector3.INF
var _tablet_hover := Vector2(-1, -1)


func _init(owner_main: Node3D) -> void:
	main = owner_main
	# after the field operator has moved the body in the same physics frame
	process_physics_priority = 100


# --- start ------------------------------------------------------------------------------------------------------------

## Puts the person in the headset as the field operator. Returns false (with the reason in message) without a headset.
func start(simulate := false) -> bool:
	if on:
		return true
	simulated = simulate
	if not simulated:
		var xr := XRServer.find_interface("OpenXR")
		if xr == null or not xr.is_initialized():
			message = tr("The headset didn't start. Check that it is connected and that its OpenXR runtime (SteamVR or the Meta Quest Link app) is running and set as the active one, then open the window in VR again.")
			main._show_toast(message)
			return false
		get_viewport().use_xr = true
		DisplayServer.window_set_vsync_mode(DisplayServer.VSYNC_DISABLED)
		if xr is OpenXRInterface and (xr as OpenXRInterface).display_refresh_rate > 0.0:
			Engine.physics_ticks_per_second = int(roundf((xr as OpenXRInterface).display_refresh_rate))
		# a headset draws the plant twice at its own rate: the high quality of a screen (ambient occlusion, indirect light,
		# the large shadow atlas) would drop frames, so the medium quality is the most it takes
		if main.surroundings != null and main.surroundings.quality > PlantEnvironment.Quality.MEDIUM:
			main.surroundings.set_quality(PlantEnvironment.Quality.MEDIUM)
	_build()
	var fm = main.field_mode
	fm.vr = self
	on = true
	fm.enter()
	head.make_current()
	_prev_body = Vector3.INF
	_place_origin()
	_move_hud_to_tablet()
	# the protective equipment at the door is the first thing out: its panel is on the tablet
	if fm.ppe.is_open():
		set_tablet(true)
	return true


func _build() -> void:
	origin = XROrigin3D.new()
	origin.name = "vr_origin"
	main.add_child(origin)
	head = XRCamera3D.new()
	head.name = "vr_head"
	head.near = 0.05
	head.far = 3000.0
	origin.add_child(head)
	left = _hand("left_hand", Color(0.25, 0.5, 0.95))
	right = _hand("right_hand", Color(0.95, 0.55, 0.15))
	if simulated:
		head.position = Vector3(0, 1.65, 0)
		left.position = Vector3(-0.22, 1.2, -0.35)
		right.position = Vector3(0.22, 1.2, -0.35)
	_ray = _line_mesh(Color(1.0, 0.8, 0.3, 0.9))
	_ray.visible = false
	right.add_child(_ray)
	_arc = _line_mesh(Color(0.3, 0.85, 1.0, 0.9))
	_arc.visible = false
	main.add_child(_arc)
	_marker = MeshInstance3D.new()
	var disc := CylinderMesh.new()
	disc.top_radius = 0.3
	disc.bottom_radius = 0.3
	disc.height = 0.02
	_marker.mesh = disc
	_marker.material_override = _flat(Color(0.3, 0.85, 1.0, 0.6))
	_marker.visible = false
	main.add_child(_marker)
	card = Label3D.new()
	card.name = "vr_card"
	card.pixel_size = 0.0007
	card.font_size = 32
	card.outline_size = 8
	card.no_depth_test = true
	card.width = 900.0
	card.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	card.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
	# the card grows up from the wrist, so that it never hides the hand
	card.vertical_alignment = VERTICAL_ALIGNMENT_BOTTOM
	card.position = Vector3(0.0, 0.12, -0.05)
	card.rotation_degrees = Vector3(-30, 0, 0)
	card.visible = false
	left.add_child(card)
	hint = Label3D.new()
	hint.name = "vr_hint"
	hint.pixel_size = 0.0012
	hint.font_size = 32
	hint.outline_size = 10
	hint.no_depth_test = true
	hint.position = Vector3(0, -0.32, -1.2)
	hint.visible = false
	head.add_child(hint)
	_build_tablet()


func _hand(tracker: String, color: Color) -> XRController3D:
	var c := XRController3D.new()
	c.name = "vr_" + tracker
	c.tracker = tracker
	c.pose = "aim"
	origin.add_child(c)
	var m := MeshInstance3D.new()
	var box := BoxMesh.new()
	box.size = Vector3(0.05, 0.04, 0.14)
	m.mesh = box
	m.position = Vector3(0, -0.01, 0.06)
	m.material_override = _flat(color)
	c.add_child(m)
	return c


func _flat(color: Color) -> StandardMaterial3D:
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.albedo_color = color
	if color.a < 1.0:
		mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	return mat


func _line_mesh(color: Color) -> MeshInstance3D:
	var m := MeshInstance3D.new()
	m.mesh = ImmediateMesh.new()
	m.material_override = _flat(color)
	m.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	return m


# --- the tablet: the window's panels in the left hand --------------------------------------------------------------

func _build_tablet() -> void:
	_tablet_vp = SubViewport.new()
	_tablet_vp.name = "vr_tablet_view"
	_tablet_vp.size = TABLET_PX
	_tablet_vp.transparent_bg = false
	_tablet_vp.render_target_update_mode = SubViewport.UPDATE_ALWAYS
	_tablet_vp.gui_embed_subwindows = true
	add_child(_tablet_vp)
	var back := ColorRect.new()
	back.color = Color(0.86, 0.89, 0.92)
	back.set_anchors_preset(Control.PRESET_FULL_RECT)
	_tablet_vp.add_child(back)
	tablet = MeshInstance3D.new()
	tablet.name = "vr_tablet"
	var quad := QuadMesh.new()
	quad.size = TABLET_M
	tablet.mesh = quad
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.albedo_texture = _tablet_vp.get_texture()
	tablet.material_override = mat
	tablet.position = Vector3(0.06, 0.12, -0.12)
	tablet.rotation_degrees = Vector3(-35, 15, 0)
	tablet.visible = false
	left.add_child(tablet)
	_keypad = _build_keypad()


## The window's panels go to the tablet while the headset is in use: in a headset the screen of the window isn't seen.
func _move_hud_to_tablet() -> void:
	var hud: CanvasLayer = main.hud
	if hud == null or hud.get_parent() == _tablet_vp:
		return
	_hud_parent = hud.get_parent()
	hud.reparent(_tablet_vp, false)
	hud.add_child(_keypad)


func toggle_tablet() -> void:
	set_tablet(not tablet_open)


## The lines of the card on the wrist: the tag, the kind and the main values; the rest is on the tablet.
const CARD_LINES := 8


func _card_lines(text: String, n: int) -> String:
	var lines := text.split("\n", false)
	if lines.size() <= n:
		return text
	return "\n".join(lines.slice(0, n)) + "\n..."


func set_tablet(value: bool) -> void:
	tablet_open = value
	if tablet != null:
		tablet.visible = value


## The number pad of the tablet, for the reading of a dial.
func _build_keypad() -> PanelContainer:
	var p := PanelContainer.new()
	p.name = "vr_keypad"
	p.add_theme_stylebox_override("panel", main._panel_style())
	p.visible = false
	var grid := GridContainer.new()
	grid.columns = 4
	grid.add_theme_constant_override("h_separation", 6)
	grid.add_theme_constant_override("v_separation", 6)
	p.add_child(grid)
	for k in ["7", "8", "9", "⌫", "4", "5", "6", "-", "1", "2", "3", ".", "0", "OK"]:
		var b := Button.new()
		b.text = k
		b.custom_minimum_size = Vector2(72, 56)
		b.add_theme_font_size_override("font_size", 24)
		b.focus_mode = Control.FOCUS_NONE
		var key: String = k
		b.pressed.connect(func(): keypad(key))
		grid.add_child(b)
	return p


## A key of the number pad: a digit, the sign, the point, a step back, or OK to write the reading down.
func keypad(key: String) -> void:
	var ops = main.field_mode.ops
	var edit: LineEdit = ops._edit
	if edit == null:
		return
	match key:
		"⌫":
			edit.text = edit.text.left(maxi(0, edit.text.length() - 1))
		"OK":
			ops._on_submit(edit.text)
		_:
			edit.text += key
	edit.caret_column = edit.text.length()


# --- each frame -----------------------------------------------------------------------------------------------------

func _vec(c: XRController3D, name: String) -> Vector2:
	if simulated:
		return sim.get(("L:" if c == left else "R:") + name, Vector2.ZERO)
	return c.get_vector2(name)


func _btn(c: XRController3D, name: String) -> bool:
	if simulated:
		return bool(sim.get(("L:" if c == left else "R:") + name, false))
	return c.is_button_pressed(name)


func _pressed(c: XRController3D, name: String) -> bool:
	var key := ("L:" if c == left else "R:") + name
	var now := _btn(c, name)
	var was := bool(_prev.get(key, false))
	_prev[key] = now
	return now and not was


## The walk the left stick asks for, along the way the head looks (a unit vector, or zero).
func move_vector() -> Vector3:
	if not on or tablet_open:
		return Vector3.ZERO
	var s := _vec(left, "primary")
	if s.length() < DEAD:
		return Vector3.ZERO
	var f := -head.global_basis.z
	f.y = 0.0
	f = f.normalized() if f.length() > 0.01 else Vector3.FORWARD
	var r := Vector3(-f.z, 0.0, f.x)
	return (f * s.y + r * s.x).normalized()


## The left stick forward (1), back (-1) or at rest (0): up and down a ladder.
func stick_forward() -> float:
	if not on:
		return 0.0
	var y := _vec(left, "primary").y
	return 0.0 if absf(y) < 0.5 else signf(y)


func running() -> bool:
	return on and _btn(left, "primary_click")


func head_position() -> Vector3:
	return head.global_position if head != null else Vector3.ZERO


func _physics_process(_delta: float) -> void:
	if not on:
		return
	var fm = main.field_mode
	if fm.body == null:
		return
	# the view goes with the body the field operator moved (walking, a deck, a ladder, a teleport)
	var b: Vector3 = fm.body.global_position
	if _prev_body == Vector3.INF:
		_place_origin()
	else:
		origin.global_position += b - _prev_body
	_prev_body = fm.body.global_position

	var rs := _vec(right, "primary")
	var busy: bool = fm.ops.busy()
	fm.vr_axis = rs.y if busy else 0.0
	if not busy and not tablet_open:
		if absf(rs.x) > 0.6 and _snap_armed:
			snap_turn(-signf(rs.x) * SNAP_DEG)
			_snap_armed = false
		elif absf(rs.x) < 0.3:
			_snap_armed = true
		if rs.y > 0.7:
			_aiming = true
			teleport_target = aim_ground()
			_draw_arc()
		elif _aiming and rs.y < 0.3:
			_aiming = false
			_arc.visible = false
			_marker.visible = false
			if teleport_target != Vector3.INF:
				teleport(teleport_target)

	if _pressed(right, "ax_button"):
		fm.use_pressed()
		if not fm.ops.reading.is_empty():
			# a dial: the number pad is on the tablet
			set_tablet(true)
	if _pressed(right, "by_button"):
		fm.back_pressed()
	if _pressed(left, "menu_button") or _pressed(left, "by_button"):
		toggle_tablet()
	if _pressed(left, "ax_button"):
		fm.radio_pressed()
	_keypad.visible = not fm.ops.reading.is_empty()
	if _keypad.visible:
		var size := Vector2(TABLET_PX)
		_keypad.reset_size()
		_keypad.position = Vector2(size.x - _keypad.size.x - 16.0, size.y - _keypad.size.y - 16.0)

	_point()
	_show_hint()


## Puts the origin so that the head stands over the body, at the body's floor.
func _place_origin() -> void:
	var fm = main.field_mode
	if fm.body == null:
		return
	var b: Vector3 = fm.body.global_position
	var h := head.global_position - origin.global_position
	origin.global_position = Vector3(b.x - h.x, b.y, b.z - h.z)
	_prev_body = b


## Turns the person about the head, degrees (positive to the left).
func snap_turn(deg: float) -> void:
	var pivot := head.global_position
	pivot.y = 0.0
	var t := origin.global_transform
	t.origin -= pivot
	t = t.rotated(Vector3.UP, deg_to_rad(deg))
	t.origin += pivot
	origin.global_transform = t


## Where the arc from the right hand lands on the ground or a deck, or INF.
func aim_ground() -> Vector3:
	var fm = main.field_mode
	var p := right.global_position
	var v := -right.global_basis.z * 7.0
	var feet: float = fm.feet_y
	for i in 60:
		var dt := 0.04
		var q := p + v * dt
		v.y -= 9.8 * dt
		var ground: float = SiteObjects.ground_at(q.x, q.z)
		var floor_y: float = fm.access.floor_for(q, feet, ground)
		if q.y <= floor_y:
			var at := Vector3(q.x, floor_y, q.z)
			var from: Vector3 = fm.body.global_position
			if Vector2(at.x - from.x, at.z - from.z).length() > TELEPORT_MAX:
				return Vector3.INF
			return at
		p = q
	return Vector3.INF


func _draw_arc() -> void:
	var im := _arc.mesh as ImmediateMesh
	im.clear_surfaces()
	var p := right.global_position
	var v := -right.global_basis.z * 7.0
	im.surface_begin(Mesh.PRIMITIVE_LINE_STRIP)
	for i in 60:
		im.surface_add_vertex(p)
		var dt := 0.04
		p += v * dt
		v.y -= 9.8 * dt
		if teleport_target != Vector3.INF and p.y <= teleport_target.y:
			im.surface_add_vertex(teleport_target)
			break
	im.surface_end()
	_arc.visible = true
	_marker.visible = teleport_target != Vector3.INF
	if _marker.visible:
		_marker.global_position = teleport_target + Vector3(0, 0.02, 0)


## Moves the person to a place on the ground or a deck.
func teleport(at: Vector3) -> void:
	var fm = main.field_mode
	fm.climbing = {}
	fm.feet_y = at.y
	fm.body.global_position = at
	fm._start_walk(at)


## The pointer of the right hand: on the tablet it moves and clicks the window's panels; in the plant, with the trigger
## held, it shows the card of the item it points at.
func _point() -> void:
	var from := right.global_position
	var dir := -right.global_basis.z
	var trigger := _btn(right, "trigger_click")
	var length := 3.0
	if tablet_open:
		var uv = _tablet_uv(from, dir)
		if uv != null:
			length = from.distance_to(tablet.global_transform * Vector3((uv.x - 0.5) * TABLET_M.x, (0.5 - uv.y) * TABLET_M.y, 0.0))
			var px := Vector2(uv.x * TABLET_PX.x, uv.y * TABLET_PX.y)
			tablet_mouse(px, _pressed(right, "trigger_click"), trigger)
		_draw_ray(length)
		return
	if trigger:
		pointed = main.pick_ray(from, dir)
		card.text = _card_lines(main.card_plain(pointed), CARD_LINES) if pointed != "" else ""
		card.visible = card.text != ""
		_draw_ray(length)
	else:
		_ray.visible = false
		card.visible = false


func _draw_ray(length: float) -> void:
	var im := _ray.mesh as ImmediateMesh
	im.clear_surfaces()
	im.surface_begin(Mesh.PRIMITIVE_LINES)
	im.surface_add_vertex(Vector3.ZERO)
	im.surface_add_vertex(Vector3(0, 0, -length))
	im.surface_end()
	_ray.visible = true


## Where a ray meets the tablet, as (u, v) from its top left corner (0 to 1), or null.
func _tablet_uv(from: Vector3, dir: Vector3):
	var t := tablet.global_transform
	var n := t.basis.z.normalized()
	var denom := n.dot(dir)
	if absf(denom) < 1e-5:
		return null
	var d := n.dot(t.origin - from) / denom
	if d < 0.0:
		return null
	var local := t.affine_inverse() * (from + dir * d)
	var u := local.x / TABLET_M.x + 0.5
	var v := 0.5 - local.y / TABLET_M.y
	if u < 0.0 or u > 1.0 or v < 0.0 or v > 1.0:
		return null
	return Vector2(u, v)


## Moves the mouse of the tablet to a point (pixels) and clicks when the trigger was just pressed.
func tablet_mouse(px: Vector2, click: bool, held: bool) -> void:
	if px != _tablet_hover:
		var m := InputEventMouseMotion.new()
		m.position = px
		m.global_position = px
		m.button_mask = MOUSE_BUTTON_MASK_LEFT if held else 0
		_tablet_vp.push_input(m)
		_tablet_hover = px
	if click:
		for pressed in [true, false]:
			var e := InputEventMouseButton.new()
			e.position = px
			e.global_position = px
			e.button_index = MOUSE_BUTTON_LEFT
			e.pressed = pressed
			_tablet_vp.push_input(e)


## The prompt of the field operator (a valve, a dial, a ladder) in front of the eyes.
func _show_hint() -> void:
	var fm = main.field_mode
	var text := ""
	if fm.ops._prompt != null and fm.ops._prompt.visible:
		text = fm.ops._prompt.text
	elif fm._climb_hint != null and fm._climb_hint.visible:
		text = fm._climb_hint.text
	hint.text = text
	hint.visible = text != ""
