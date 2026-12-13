## The access tools of the Site menu (category Access): the user draws the platforms, ladders and stairways
## people climb to, edits them, and accepts or discards the decks DWSIM proposes at the valves that no
## access reaches. Everything goes to DWSIM in "access.edit" (AccessLayout.Apply), which keeps it with the
## flowsheet and sends the scene back; Ctrl+Z undoes it like the other changes of the layout.
##  - Platform: click the corners of its outline at the height in hand and finish with a double click or
##    Enter. PgUp and PgDn change the height by 0.1 m (with Shift by 1 m), Ctrl+click takes the height of
##    the surface under the mouse, and Alt+click near a handwheel puts the deck 1 m under it (ABS category 1).
##    D switches between a platform DWSIM draws and one that is only data over an imported model.
##  - Ladder: click on the edge of a platform; it goes down to the floor below, caged when it climbs higher
##    than 3 m.
##  - Stairway: click on the edge of a platform; it goes down and away from it at the slope in hand ([ and ]
##    change it from 30 to 45 degrees).
##  - Edit: click a platform, a ladder or a stairway to change its guard, cage, name or height, or to take it
##    away (Delete).
##  - Proposals: the decks DWSIM proposes, with Accept and Discard.
##  - Find in the model: the platforms, ladders and stairways DWSIM finds in the imported plant model
##    (access.recognize), shown in blue, with Keep, Keep all and Discard; what is kept is only data over the
##    model's steel.
class_name AccessTools
extends Node

const STEP := 0.1
const PICK := 0.8
const DARK := Color(0.16, 0.2, 0.26)

var main: Node3D
## The tool in hand: "", "platform", "ladder", "stair", "edit", "proposals" or "found".
var tool := ""
var height := 2.0
## A new platform is drawn by DWSIM; else it is only data over the steel of an imported model.
var drawn := true
var slope := 42.0
var selected := ""
var panel: PanelContainer
var _box: VBoxContainer
var _pts: Array = []
var _cursor = null
var _edge := {}
var _lines: Node3D
var _line_mat: StandardMaterial3D
var _ghosts: Node3D
var _faces := {}
var _last_click := 0
## What DWSIM found in the imported model and the user didn't keep or discard yet: {decks, ladders, stairs}.
var found := {}
var _found_mat: StandardMaterial3D


func _init(owner_main: Node3D) -> void:
	main = owner_main


func _ready() -> void:
	_lines = Node3D.new()
	main.add_child(_lines)
	_line_mat = StandardMaterial3D.new()
	_line_mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	_line_mat.albedo_color = Color(1.0, 0.5, 0.05)
	_line_mat.no_depth_test = true
	_line_mat.render_priority = 2
	_ghosts = Node3D.new()
	main.add_child(_ghosts)
	_found_mat = StandardMaterial3D.new()
	_found_mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	_found_mat.albedo_color = Color(0.15, 0.55, 1.0)
	_found_mat.no_depth_test = true
	_found_mat.render_priority = 2
	panel = PanelContainer.new()
	panel.name = "access_panel"
	panel.visible = false
	panel.add_theme_stylebox_override("panel", main._panel_style())
	panel.set_anchors_and_offsets_preset(Control.PRESET_TOP_RIGHT)
	panel.offset_left = -330
	panel.offset_right = -12
	panel.offset_top = 60
	_box = VBoxContainer.new()
	_box.custom_minimum_size = Vector2(300, 0)
	_box.add_theme_constant_override("separation", 6)
	panel.add_child(_box)
	main.hud.add_child(panel)


func active() -> bool:
	return tool != ""


## The scene's access as DWSIM sends it (ids, sources, guards, proposals).
func data() -> Dictionary:
	var d = main.access_draw.data
	return d if d is Dictionary else {}


# --- the tiles ---------------------------------------------------------------------------------------

const TOOLS := [["platform", "Platform", "Draws a platform as an outline at a height", "platform"],
	["ladder", "Ladder", "Puts a ladder on the edge of a platform", "ladder"],
	["stair", "Stairway", "Puts a stairway on the edge of a platform", "stairs"],
	["edit", "Edit", "Changes or takes away a platform, a ladder or a stairway", "pencil"],
	["proposals", "Proposals", "The decks DWSIM proposes at the valves no access reaches", "list-check"],
	["found", "Find in the model", "The platforms, ladders and stairways DWSIM finds in the imported plant model, and the platforms of a point cloud", "scan"]]


## The tiles of the Access category of the Site menu.
func fill(grid: GridContainer, builder) -> void:
	for t in TOOLS:
		var b := Button.new()
		b.name = "access_" + t[0]
		b.focus_mode = Control.FOCUS_NONE
		b.custom_minimum_size = Vector2(118, 84)
		var label := tr(str(t[1]))
		if t[0] == "proposals":
			label = tr("Proposals (%d)") % (data().get("proposals", []) as Array).size()
		b.text = label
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
	if main.relief_tools != null:
		main.relief_tools.stop()
	if main.drainage_tools != null:
		main.drainage_tools.stop()
	stop()
	tool = k
	# on an imported model the platforms stand for its steel: only data
	drawn = main.plant_model.info.is_empty()
	if k == "proposals":
		_show_proposals()
	elif k == "found":
		found = {}
		_show_found()
		if not _has_source():
			_say()
			return
		main.link.send({"type": "access.recognize"})
	_say()
	_draw()


func stop() -> void:
	tool = ""
	_pts.clear()
	_cursor = null
	_edge = {}
	selected = ""
	panel.visible = false
	for c in _ghosts.get_children():
		c.queue_free()
	_clear_lines()
	if main.site_builder != null:
		main.site_builder.say("")


func _say() -> void:
	var t := ""
	match tool:
		"platform":
			t = (tr("Platform at %.1f m, drawn by DWSIM: click the corners, double click or Enter to finish. PgUp/PgDn change the height, Ctrl+click takes it from a surface, Alt+click puts it 1 m under a handwheel, D makes it only data, Esc stops.") if drawn \
				else tr("Platform at %.1f m, only data over the model: click the corners, double click or Enter to finish. PgUp/PgDn change the height, Ctrl+click takes it from a surface, Alt+click puts it 1 m under a handwheel, D makes DWSIM draw it, Esc stops.")) % height
		"ladder":
			t = tr("Ladder: click on the edge of a platform; it goes down to the floor below. Esc stops.")
		"stair":
			t = tr("Stairway at %d°: click on the edge of a platform; [ and ] change the slope. Esc stops.") % int(slope)
		"edit":
			t = tr("Edit: click a platform, a ladder or a stairway. Delete takes it away, Esc stops.")
		"proposals":
			t = tr("Proposals: accept or discard the decks DWSIM proposes. Esc stops.")
		"found":
			t = tr("Find in the model: keep or discard what DWSIM found in the imported model. Esc stops.") if _has_source() \
				else tr("The plant doesn't have an imported model or a point cloud: import one in the environment panel first.")
	main.site_builder.say(t)


# --- input -------------------------------------------------------------------------------------------

func handle(event: InputEvent) -> bool:
	if tool == "":
		return false
	if event is InputEventKey and event.pressed and not event.echo:
		var ke := event as InputEventKey
		match ke.keycode:
			KEY_ESCAPE:
				if not _pts.is_empty():
					_pts.clear()
					_draw()
				else:
					stop()
				return true
			KEY_ENTER, KEY_KP_ENTER:
				if tool == "platform":
					_finish()
					return true
			KEY_BACKSPACE:
				if tool == "platform" and not _pts.is_empty():
					_pts.pop_back()
					_draw()
					return true
			KEY_PAGEUP, KEY_PAGEDOWN:
				if tool == "platform":
					set_height(height + (1.0 if ke.shift_pressed else STEP) * (1.0 if ke.keycode == KEY_PAGEUP else -1.0))
					return true
			KEY_D:
				if tool == "platform":
					drawn = not drawn
					_say()
					return true
			KEY_BRACKETLEFT, KEY_BRACKETRIGHT:
				if tool == "stair":
					slope = clampf(slope + (1.0 if ke.keycode == KEY_BRACKETRIGHT else -1.0), 30.0, 45.0)
					_say()
					_draw()
					return true
			KEY_DELETE:
				if tool == "edit" and selected != "":
					remove(selected)
					return true
		return false
	if event is InputEventMouseMotion:
		var pos := (event as InputEventMouseMotion).position
		if tool == "platform":
			var h = _plane(pos, height)
			_cursor = null if h == null else _snap(h, (event as InputEventMouseMotion).shift_pressed)
		elif tool == "ladder" or tool == "stair":
			_edge = edge_at(pos)
		_draw()
		return tool != "edit" and tool != "proposals"
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.button_index == MOUSE_BUTTON_RIGHT and mb.pressed:
			stop()
			return true
		if mb.button_index != MOUSE_BUTTON_LEFT or not mb.pressed:
			return false
		match tool:
			"platform":
				if mb.ctrl_pressed:
					var hit = surface_at(mb.position)
					if hit != null:
						set_height((hit as Vector3).y)
					return true
				if mb.alt_pressed:
					var w = handwheel_at(mb.position)
					if w != null:
						set_height(float(w["deck"]))
					return true
				var h = _plane(mb.position, height)
				if h == null:
					return true
				var p := _snap(h, mb.shift_pressed)
				var now := Time.get_ticks_msec()
				if mb.double_click or (now - _last_click < 350 and not _pts.is_empty() and (_pts[-1] as Vector3).distance_to(p) < 0.05):
					_finish()
				else:
					add_point(p)
				_last_click = now
				return true
			"ladder":
				_edge = edge_at(mb.position)
				if not _edge.is_empty():
					add_ladder(_edge)
				return true
			"stair":
				_edge = edge_at(mb.position)
				if not _edge.is_empty():
					add_stair(_edge)
				return true
			"edit":
				select(item_at(mb.position))
				return true
	return false


func set_height(h: float) -> void:
	height = clampf(snappedf(h, 0.05), 0.2, 150.0)
	if _cursor != null:
		_cursor = Vector3((_cursor as Vector3).x, height, (_cursor as Vector3).z)
	for i in _pts.size():
		_pts[i] = Vector3((_pts[i] as Vector3).x, height, (_pts[i] as Vector3).z)
	_say()
	_draw()


func add_point(p: Vector3) -> void:
	_pts.append(Vector3(p.x, height, p.z))
	_draw()


# --- what goes to DWSIM ------------------------------------------------------------------------------

static func mm(p: Vector3) -> Array:
	return [roundf(p.x * 1000.0), roundf(-p.z * 1000.0), roundf(p.y * 1000.0)]


func _send(m: Dictionary) -> void:
	m["type"] = "access.edit"
	main.link.send(m)


## Finishes the platform being drawn (three corners or more).
func _finish() -> void:
	if _pts.size() < 3:
		return
	var poly := []
	for p in _pts:
		poly.append([roundf((p as Vector3).x * 1000.0), roundf(-(p as Vector3).z * 1000.0)])
	_send({"op": "add", "deck": {"poly": poly, "top": roundf(height * 1000.0), "drawn": drawn}})
	_pts.clear()
	_draw()


func add_ladder(e: Dictionary) -> void:
	var at: Vector3 = e["at"]
	var out: Vector3 = e["out"]
	var foot := at + out * 0.15
	foot.y = floor_below(foot, float(e["top"]))
	_send({"op": "add", "ladder": {"foot": mm(foot), "top": roundf(float(e["top"]) * 1000.0),
		"out": [snappedf(out.x, 0.001), snappedf(-out.z, 0.001)], "cage": float(e["top"]) - foot.y > 3.0, "drawn": _deck_drawn(str(e["deck"]))}})


func add_stair(e: Dictionary) -> void:
	var head: Vector3 = e["at"]
	var out: Vector3 = e["out"]
	var base := floor_below(head + out * 0.5, float(e["top"]))
	var rise := float(e["top"]) - base
	var run := rise / tan(deg_to_rad(slope))
	var foot := head + out * run
	foot.y = base
	_send({"op": "add", "stair": {"deck": str(e["deck"]), "foot": mm(foot), "head": mm(head), "width": 800, "drawn": _deck_drawn(str(e["deck"]))}})


func _deck_drawn(id: String) -> bool:
	for d in data().get("decks", []):
		if str(d.get("id", "")) == id:
			return bool(d.get("drawn", true))
	return drawn


func set_field(id: String, key: String, value) -> void:
	_send({"op": "set", "id": id, key: value})


func remove(id: String) -> void:
	_send({"op": "remove", "id": id})
	selected = ""
	panel.visible = false


func accept(p: Dictionary) -> void:
	_send({"op": "accept", "proposal": p})


func discard(p: Dictionary) -> void:
	_send({"op": "discard", "deck": str(p.get("deck", ""))})


# --- geometry ----------------------------------------------------------------------------------------

func _plane(screen: Vector2, y: float):
	var cam: Camera3D = main.rig.camera
	var from := cam.project_ray_origin(screen)
	var dir := cam.project_ray_normal(screen)
	if absf(dir.y) < 1e-4:
		return null
	var t := (y - from.y) / dir.y
	if t <= 0.0:
		return null
	return from + dir * t


## A point on the 0.1 m grid; with Shift the run from the last corner holds to the axes.
func _snap(p: Vector3, square: bool) -> Vector3:
	var q := Vector3(snappedf(p.x, STEP), height, snappedf(p.z, STEP))
	if square and not _pts.is_empty():
		var last: Vector3 = _pts[-1]
		if absf(q.x - last.x) > absf(q.z - last.z):
			q.z = last.z
		else:
			q.x = last.x
	return q


## The floor under a point below a height: the highest deck under it, or the ground (0).
func floor_below(p: Vector3, below: float) -> float:
	var best := 0.0
	for d in main.field_mode.access.decks:
		var top := float(d["top"])
		if top < below - 0.3 and top > best and main.field_mode.access.on_deck(d, Vector3(p.x, top, p.z), 0.0):
			best = top
	return best


## The edge of a platform (not a ring) nearest the mouse: {deck, top, at (on the edge), out (horizontal, away from it)}.
func edge_at(screen: Vector2) -> Dictionary:
	var best := {}
	var near := PICK
	for d in main.field_mode.access.decks:
		if str(d["kind"]) == "ring":
			continue
		var top := float(d["top"])
		var h = _plane(screen, top)
		if h == null:
			continue
		var q := Vector2((h as Vector3).x, (h as Vector3).z)
		var polys := _outlines(d)
		for poly in polys:
			for i in (poly as PackedVector2Array).size():
				var a: Vector2 = poly[i]
				var b: Vector2 = poly[(i + 1) % poly.size()]
				var c := Geometry2D.get_closest_point_to_segment(q, a, b)
				var dist := c.distance_to(q)
				if dist >= near:
					continue
				var n := (b - a).orthogonal().normalized()
				if Geometry2D.is_point_in_polygon(c + n * 0.05, poly):
					n = -n
				# an edge shared with another panel of the platform is not an edge of it
				if polys.any(func(o): return Geometry2D.is_point_in_polygon(c + n * 0.05, o)):
					continue
				near = dist
				best = {"deck": str(d["id"]), "top": top, "at": Vector3(c.x, top, c.y), "out": Vector3(n.x, 0, n.y)}
	return best


## The outlines of a platform in plan (x, z): one for a deck, one or more for a platform of panels.
static func _outlines(d: Dictionary) -> Array:
	if str(d["kind"]) == "poly":
		return d.get("polys", [d["poly"]])
	return [_outline(d)]


## The outline of a platform in plan (x, z) (the first one of a platform of panels).
static func _outline(d: Dictionary) -> PackedVector2Array:
	if str(d["kind"]) == "poly":
		return d["poly"]
	var c: Vector3 = d["c"]
	var hx := float(d["sx"]) / 2.0
	var hz := float(d["sz"]) / 2.0
	return PackedVector2Array([Vector2(c.x - hx, c.z - hz), Vector2(c.x + hx, c.z - hz), Vector2(c.x + hx, c.z + hz), Vector2(c.x - hx, c.z + hz)])


## The point of the plant under the mouse (the equipment, the imported model, the platforms), or null.
func surface_at(screen: Vector2):
	var cam: Camera3D = main.rig.camera
	var from := cam.project_ray_origin(screen)
	var dir := cam.project_ray_normal(screen)
	var hits := []
	for mi in main.world.find_children("*", "MeshInstance3D", true, false):
		if not (mi as MeshInstance3D).is_visible_in_tree() or (mi as MeshInstance3D).mesh == null:
			continue
		var box: AABB = mi.global_transform * mi.get_aabb()
		var hit = box.intersects_ray(from, dir)
		if hit == null and not box.has_point(from):
			continue
		hits.append([0.0 if hit == null else (hit - from).dot(dir), mi])
	hits.sort_custom(func(a, b): return a[0] < b[0])
	var best := INF
	var at = null
	for k in mini(hits.size(), 6):
		var mi: MeshInstance3D = hits[k][1]
		if float(hits[k][0]) > best:
			break
		if not _faces.has(mi.mesh):
			_faces[mi.mesh] = mi.mesh.get_faces()
		var faces: PackedVector3Array = _faces[mi.mesh]
		var inv := mi.global_transform.affine_inverse()
		var o := inv * from
		var dl := (inv.basis * dir).normalized()
		for i in range(0, faces.size(), 3):
			var p = Geometry3D.ray_intersects_triangle(o, dl, faces[i], faces[i + 1], faces[i + 2])
			if p == null:
				continue
			var w: Vector3 = mi.global_transform * (p as Vector3)
			var t := (w - from).dot(dir)
			if t > 0.0 and t < best:
				best = t
				at = w
	return at


## The handwheel of the scene's access points nearest the mouse (within 1.5 m of the ray), with the height of
## the deck that puts it in ABS category 1: {name, at, deck}.
func handwheel_at(screen: Vector2):
	var cam: Camera3D = main.rig.camera
	var from := cam.project_ray_origin(screen)
	var dir := cam.project_ray_normal(screen)
	var best = null
	var near := 1.5
	for p in data().get("points", []):
		var a: Array = p.get("at", [0, 0, 0])
		var at := Vector3(float(a[0]) / 1000.0, float(a[2]) / 1000.0, -float(a[1]) / 1000.0)
		var t := (at - from).dot(dir)
		if t <= 0.0:
			continue
		var dist := (from + dir * t).distance_to(at)
		if dist < near:
			near = dist
			best = {"name": str(p.get("name", "")), "at": at, "deck": at.y - (1.35 if str(p.get("kind", "")) == "sidewheel" else 1.0)}
	return best


## The platform, ladder or stairway under the mouse: its id, or "".
func item_at(screen: Vector2) -> String:
	var cam: Camera3D = main.rig.camera
	var from := cam.project_ray_origin(screen)
	var dir := cam.project_ray_normal(screen)
	var acc = main.field_mode.access
	var best := INF
	var id := ""
	for d in acc.decks:
		var h = _plane(screen, float(d["top"]))
		if h != null and acc.on_deck(d, h, 0.0):
			var t := ((h as Vector3) - from).dot(dir)
			if t < best:
				best = t
				id = str(d["id"])
	for l in acc.ladders:
		var foot: Vector3 = l["foot"]
		var t := _ray_segment(from, dir, foot, Vector3(foot.x, float(l["top"]), foot.z), 0.4)
		if t < best:
			best = t
			id = str(l["id"])
	for s in acc.stairs:
		var t := _ray_segment(from, dir, s["foot"], s["head"], float(s["width"]) / 2.0)
		if t < best:
			best = t
			id = str(s["id"])
	return id


## The distance along a ray to where it passes a segment within a radius, or INF.
static func _ray_segment(from: Vector3, dir: Vector3, a: Vector3, b: Vector3, r: float) -> float:
	var pts := Geometry3D.get_closest_points_between_segments(from, from + dir * 5000.0, a, b)
	if (pts[0] as Vector3).distance_to(pts[1]) > r:
		return INF
	return ((pts[0] as Vector3) - from).dot(dir)


# --- the panels --------------------------------------------------------------------------------------

func _clear_box() -> void:
	for c in _box.get_children():
		_box.remove_child(c)
		c.queue_free()


func _label(text: String, size := 13) -> Label:
	var l := Label.new()
	l.text = text
	l.add_theme_font_size_override("font_size", size)
	l.add_theme_color_override("font_color", DARK)
	return l


func _title(text: String) -> void:
	_box.add_child(_label(text, 15))


func _note(text: String) -> void:
	var l := _label(text, 12)
	l.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	l.custom_minimum_size = Vector2(290, 0)
	_box.add_child(l)


func _check(text: String, on: bool, changed: Callable) -> void:
	var c := CheckBox.new()
	c.text = text
	c.button_pressed = on
	c.focus_mode = Control.FOCUS_NONE
	c.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	c.custom_minimum_size = Vector2(290, 0)
	for k in ["font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color", "font_focus_color"]:
		c.add_theme_color_override(k, DARK)
	c.toggled.connect(changed)
	_box.add_child(c)


## Finds an item of the scene's access by id: [kind ("deck", "ladder" or "stair"), its dictionary].
func find(id: String) -> Array:
	for k in [["deck", "decks"], ["ladder", "ladders"], ["stair", "stairs"]]:
		for it in data().get(k[1], []):
			if str(it.get("id", "")) == id:
				return [k[0], it]
	return []


func source_text(it: Dictionary) -> String:
	match str(it.get("source", "generator")):
		"user":
			return tr("Drawn by the user")
		"model":
			return tr("Recognised in the imported model")
		"cloud":
			return tr("Recognised in the point cloud")
	return tr("Accepted from DWSIM's proposal") if bool(it.get("saved", false)) else tr("DWSIM's own")


## Shows the panel of an item to edit it (or hides it when the id is "").
func select(id: String) -> void:
	selected = id
	var f := find(id)
	if f.is_empty():
		panel.visible = false
		selected = ""
		_draw()
		return
	var kind: String = f[0]
	var it: Dictionary = f[1]
	var saved := bool(it.get("saved", false))
	_clear_box()
	var names := {"deck": tr("Platform"), "ladder": tr("Ladder"), "stair": tr("Stairway")}
	_title("%s %s" % [names[kind], str(it.get("tag", "")) if kind == "deck" else ""])
	_note(source_text(it))
	if saved:
		_check(tr("DWSIM draws it (else it is only data over the model)"), bool(it.get("drawn", true)), func(on): set_field(id, "drawn", on))
		if kind == "deck":
			var guard: Array = it.get("guard", [true, true, true])
			_check(tr("Handrail at 1.1 m"), bool(guard[0]), func(on): set_field(id, "handrail", on))
			_check(tr("Knee rail"), bool(guard[1]), func(on): set_field(id, "knee", on))
			_check(tr("Toe board"), bool(guard[2]), func(on): set_field(id, "toe", on))
			var row := HBoxContainer.new()
			row.name = "name_row"
			row.alignment = BoxContainer.ALIGNMENT_BEGIN
			var ln := _label(tr("Name:"))
			ln.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			ln.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			row.add_child(ln)
			var tag := LineEdit.new()
			tag.text = str(it.get("tag", ""))
			tag.custom_minimum_size = Vector2(120, 0)
			tag.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			tag.text_submitted.connect(func(t): set_field(id, "tag", t))
			row.add_child(tag)
			_box.add_child(row)
			var hrow := HBoxContainer.new()
			hrow.name = "height_row"
			var lh := _label(tr("Height, m:"))
			lh.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
			lh.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			hrow.add_child(lh)
			var spin := SpinBox.new()
			spin.min_value = 0.2
			spin.max_value = 150.0
			spin.step = 0.05
			spin.value = float((it.get("c", [0, 0, 0]) as Array)[2]) / 1000.0
			spin.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			spin.value_changed.connect(func(v): set_field(id, "top", roundf(v * 1000.0)))
			hrow.add_child(spin)
			_box.add_child(hrow)
		elif kind == "ladder":
			_check(tr("Cage"), bool(it.get("cage", false)), func(on): set_field(id, "cage", on))
	# DWSIM's rings and their ladders belong to their vessels; a valve deck of DWSIM's may go
	var removable := saved or id.begins_with("access-")
	if removable:
		var del := Button.new()
		del.text = tr("Take it away")
		del.focus_mode = Control.FOCUS_NONE
		del.pressed.connect(func(): remove(id))
		_box.add_child(del)
	else:
		_note(tr("It belongs to its vessel: DWSIM draws it with the vessel."))
	panel.visible = true
	panel.reset_size()
	_draw()


func _show_proposals() -> void:
	_clear_box()
	var props: Array = data().get("proposals", [])
	_title(tr("Proposed decks"))
	if props.is_empty():
		_note(tr("Every valve higher than 1.83 m is within reach of a platform."))
	for p in props:
		var valves := ", ".join((p.get("valves", []) as Array).map(func(x): return str(x)))
		var top := float((p.get("c", [0, 0, 0]) as Array)[2]) / 1000.0
		_note((tr("%s at %.1f m, with a stairway: %s") if p.get("stairway") is Dictionary else tr("%s at %.1f m, with a ladder: %s")) % [str(p.get("tag", "")), top, valves])
		var row := HBoxContainer.new()
		for b in [[tr("Show"), func(): _show(p)], [tr("Accept"), func(): accept(p)], [tr("Discard"), func(): discard(p)]]:
			var btn := Button.new()
			btn.text = b[0]
			btn.focus_mode = Control.FOCUS_NONE
			btn.pressed.connect(b[1])
			row.add_child(btn)
		_box.add_child(row)
	panel.visible = true
	panel.reset_size()
	for c in _ghosts.get_children():
		c.queue_free()
	for p in props:
		var c: Array = p.get("c", [0, 0, 0])
		var m := MeshInstance3D.new()
		var box := BoxMesh.new()
		box.size = Vector3(float(p.get("sx", 1500)) / 1000.0, 0.08, float(p.get("sy", 1500)) / 1000.0)
		m.mesh = box
		var mat := StandardMaterial3D.new()
		mat.albedo_color = Color(1.0, 0.55, 0.1, 0.55)
		mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		m.material_override = mat
		m.position = Vector3(float(c[0]) / 1000.0, float(c[2]) / 1000.0, -float(c[1]) / 1000.0)
		_ghosts.add_child(m)


func _show(p: Dictionary) -> void:
	var c: Array = p.get("c", [0, 0, 0])
	main.rig.glide_to(Vector3(float(c[0]) / 1000.0, float(c[2]) / 1000.0, -float(c[1]) / 1000.0), 12.0, 0.4)


## The scene came back: the panels show what DWSIM keeps now.
func refresh() -> void:
	if tool == "proposals":
		_show_proposals()
	elif tool == "found":
		_show_found()
	elif tool == "edit" and selected != "":
		select(selected)
	if main.site_builder != null and main.site_builder._category == "Access":
		main.site_builder._fill("Access")


# --- what DWSIM found in the imported model ----------------------------------------------------------

## Whether the plant has something to look in: an imported model or a point cloud.
func _has_source() -> bool:
	return not main.plant_model.info.is_empty() or (main.point_cloud != null and not main.point_cloud.clouds.is_empty())

## DWSIM's answer to access.recognize.
func on_found(access) -> void:
	found = access if access is Dictionary else {}
	if tool == "found":
		_show_found()


static func _mm_v(a) -> Vector3:
	return Vector3(float(a[0]) / 1000.0, float(a[2]) / 1000.0, -float(a[1]) / 1000.0)


func _show_found() -> void:
	_clear_box()
	for c in _ghosts.get_children():
		c.queue_free()
	_title(tr("Found in the model"))
	var decks: Array = found.get("decks", [])
	var ladders: Array = found.get("ladders", [])
	var stairs: Array = found.get("stairs", [])
	if not _has_source():
		_note(tr("The plant doesn't have an imported model or a point cloud: import one in the environment panel first."))
	elif found.is_empty():
		_note(tr("DWSIM is reading the structures of the model."))
	elif decks.is_empty() and ladders.is_empty() and stairs.is_empty():
		_note(tr("DWSIM didn't find any platform, ladder or stairway that you haven't kept or discarded."))
	else:
		_note(tr("Platforms: %d. Ladders: %d. Stairways: %d. What you keep is only data over the steel of the model.") % [decks.size(), ladders.size(), stairs.size()])
		if decks.any(func(d): return str(d.get("source", "")) == "cloud"):
			_note(tr("A point cloud doesn't show the guard of a platform: tick it in Edit after you keep the platform."))
		var all := Button.new()
		all.text = tr("Keep all")
		all.focus_mode = Control.FOCUS_NONE
		all.pressed.connect(func(): keep_found({"decks": decks, "ladders": ladders, "stairs": stairs}))
		_box.add_child(all)
		for d in decks:
			_found_row(tr("Platform at %.1f m") % (float(d.get("top", 0)) / 1000.0), {"decks": [d]}, str(d.get("id", "")), _mm_v([float((d.get("poly", [[0, 0]]) as Array)[0][0]), float((d.get("poly", [[0, 0]]) as Array)[0][1]), float(d.get("top", 0))]))
		for l in ladders:
			_found_row(tr("Ladder up to %.1f m") % (float(l.get("top", 0)) / 1000.0), {"ladders": [l]}, str(l.get("id", "")), _mm_v(l.get("foot", [0, 0, 0])))
		for st in stairs:
			_found_row(tr("Stairway up to %.1f m") % (float((st.get("head", [0, 0, 0]) as Array)[2]) / 1000.0), {"stairs": [st]}, str(st.get("id", "")), _mm_v(st.get("head", [0, 0, 0])))
		_found_ghosts(decks, ladders, stairs)
	panel.visible = true
	panel.reset_size()


func _found_row(text: String, what: Dictionary, id: String, at: Vector3) -> void:
	_note(text)
	var row := HBoxContainer.new()
	for b in [[tr("Show"), func(): main.rig.glide_to(at, 12.0, 0.4)], [tr("Keep"), func(): keep_found(what)], [tr("Discard"), func(): discard_found(id)]]:
		var btn := Button.new()
		btn.text = b[0]
		btn.focus_mode = Control.FOCUS_NONE
		btn.pressed.connect(b[1])
		row.add_child(btn)
	_box.add_child(row)


## Keeps found access (one item or all of it) as only data over the model's steel.
func keep_found(what: Dictionary) -> void:
	var m := {"op": "adopt"}
	for k in ["decks", "ladders", "stairs"]:
		m[k] = what.get(k, [])
	_send(m)
	var kept := {}
	for k in ["decks", "ladders", "stairs"]:
		for it in what.get(k, []):
			kept[str(it.get("id", ""))] = true
	_forget(kept)


func discard_found(id: String) -> void:
	_send({"op": "discard", "deck": id})
	_forget({id: true})


func _forget(ids: Dictionary) -> void:
	for k in ["decks", "ladders", "stairs"]:
		found[k] = (found.get(k, []) as Array).filter(func(it): return not ids.has(str(it.get("id", ""))))
	_show_found()


## The found access in blue, as thin bars through what stands in front.
func _found_ghosts(decks: Array, ladders: Array, stairs: Array) -> void:
	var segs := []
	for d in decks:
		var top := float(d.get("top", 0)) / 1000.0
		var all := [d.get("poly", [])]
		if d.get("more") is Array:
			all.append_array(d["more"])
		for poly in all:
			for i in (poly as Array).size():
				var a: Array = poly[i]
				var b: Array = poly[(i + 1) % poly.size()]
				segs.append([_mm_v([a[0], a[1], top * 1000.0]), _mm_v([b[0], b[1], top * 1000.0])])
	for l in ladders:
		var foot := _mm_v(l.get("foot", [0, 0, 0]))
		segs.append([foot, Vector3(foot.x, float(l.get("top", 0)) / 1000.0, foot.z)])
	for st in stairs:
		segs.append([_mm_v(st.get("foot", [0, 0, 0])), _mm_v(st.get("head", [0, 0, 0]))])
	for s in segs:
		var a: Vector3 = s[0]
		var b: Vector3 = s[1]
		var len := a.distance_to(b)
		if len < 0.01:
			continue
		var m := MeshInstance3D.new()
		var box := BoxMesh.new()
		box.size = Vector3(0.08, 0.08, len)
		m.mesh = box
		m.material_override = _found_mat
		_ghosts.add_child(m)
		var up := Vector3.UP if absf((b - a).normalized().dot(Vector3.UP)) < 0.99 else Vector3.RIGHT
		m.transform = Transform3D(Basis.looking_at(b - a, up), (a + b) / 2.0)


# --- what the tool shows -----------------------------------------------------------------------------

func _clear_lines() -> void:
	for c in _lines.get_children():
		_lines.remove_child(c)
		c.queue_free()


func _draw() -> void:
	_clear_lines()
	var segs := []
	if tool == "platform":
		var pts := _pts.duplicate()
		if _cursor != null:
			pts.append(_cursor)
		for i in range(1, pts.size()):
			segs.append([pts[i - 1], pts[i]])
		if pts.size() >= 3:
			segs.append([pts[-1], pts[0]])
		if _cursor != null:
			var c: Vector3 = _cursor
			segs.append([c, Vector3(c.x, 0.0, c.z)])
	elif (tool == "ladder" or tool == "stair") and not _edge.is_empty():
		var at: Vector3 = _edge["at"]
		var out: Vector3 = _edge["out"]
		var top := float(_edge["top"])
		if tool == "ladder":
			var foot := at + out * 0.15
			segs.append([foot, Vector3(foot.x, floor_below(foot, top), foot.z)])
		else:
			var base := floor_below(at + out * 0.5, top)
			var foot := at + out * ((top - base) / tan(deg_to_rad(slope)))
			foot.y = base
			var side := Vector3(-out.z, 0, out.x) * 0.4
			segs.append([at + side, foot + side])
			segs.append([at - side, foot - side])
	elif tool == "edit" and selected != "":
		for d in main.field_mode.access.decks:
			if str(d["id"]) == selected and str(d["kind"]) != "ring":
				var top := float(d["top"]) + 0.05
				for poly in _outlines(d):
					for i in (poly as PackedVector2Array).size():
						var a: Vector2 = poly[i]
						var b: Vector2 = poly[(i + 1) % poly.size()]
						segs.append([Vector3(a.x, top, a.y), Vector3(b.x, top, b.y)])
	# thin bars that show through what stands in front
	for s in segs:
		var a: Vector3 = s[0]
		var b: Vector3 = s[1]
		var len := a.distance_to(b)
		if len < 0.01:
			continue
		var m := MeshInstance3D.new()
		var box := BoxMesh.new()
		box.size = Vector3(0.06, 0.06, len)
		m.mesh = box
		m.material_override = _line_mat
		m.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
		_lines.add_child(m)
		var up := Vector3.UP if absf((b - a).normalized().dot(Vector3.UP)) < 0.99 else Vector3.RIGHT
		m.transform = Transform3D(Basis.looking_at(b - a, up), (a + b) / 2.0)
