## The inside of the control rooms while the field operator walks (control_room.gd draws them):
## the inside shows only to someone in or at the door, and then the light is the building's own,
## while the sky and the plant show through the band of windows of the main room; the entrance door
## swings open in front of the operator; E at a free desk sits the operator down and the view
## becomes the operator's eyes; the other desks have operators of their own, one person stands at
## the coffee machine; the clock over the door of the main room tells the time; the air
## conditioning hums and the servers whirr.
extends Node3D

## How close to the stand of a desk or to its chair E sits down, m.
const SIT_REACH := 1.1
## How close to the entrance its door opens, m.
const DOOR_REACH := 2.4
## How far outside the door the inside still shows, m.
const SHOW_REACH := 9.0
## The desk kept free for the operator of this window: the first desk a console doesn't take, or, in
## the window of a console, the desk DWSIM gave it.
var own_seat := 0
## The desks the consoles of the room sit at: desk -> the trainee's name (room.occupants).
var occupants := {}

var main: Node

## The seat the operator sits on: {building, seat}; empty when standing.
var sitting: Dictionary = {}
## The look of someone sitting: turn and tilt from the desk, radians.
var look_yaw := 0.0
var look_pitch := -0.08
var _looking := false

## The building the camera is in (its node), or null.
var camera_in: Node3D = null

var _hint: Label
var _env_inside: Environment
var _lights_fixed := false
var _clock := 0.0
var _people := {}
var _hums := {}
## The supervisor of each building: {node, path, i, wait, walking}.
var _supervisors := {}
## Whether the lights of the rooms are dimmed for the night (for the checks).
var night_dimmed := false
var _layout_key := ""
## The monitors (room_screens.gd).
var screens: Node
## The security cameras and their screens (room_cctv.gd).
var cctv: Node
## The field seen from the room: the field operator in the plant and the radio of the desks (room_field.gd).
var field: Node
## The time of the simulation in the last values from DWSIM, s; negative when there is none.
var sim_time := -1.0


func _init(owner_main: Node) -> void:
	main = owner_main
	screens = preload("res://scripts/room_screens.gd").new(owner_main, self)
	screens.name = "room_screens"
	add_child(screens)
	cctv = preload("res://scripts/room_cctv.gd").new(owner_main, self)
	cctv.name = "room_cctv"
	add_child(cctv)
	field = preload("res://scripts/room_field.gd").new(owner_main, self)
	field.name = "room_field"
	add_child(field)


## The values DWSIM sent: the clock of the room shows the time of the simulation when it runs.
func on_values(m: Dictionary) -> void:
	var t = m.get("t", null)
	if t is Dictionary and float(t.get("sim", 0.0)) > 0.0:
		sim_time = float(t["sim"])


## Where the consoles of the room sit: their trainees take the place of the operators at those desks.
func set_occupants(m: Dictionary) -> void:
	var now := {}
	for d in m.get("desks", []):
		now[int(d.get("desk", -1))] = str(d.get("name", ""))
	if now == occupants:
		return
	occupants = now
	if main.link != null and not main.link.is_console() and not seated():
		# the window of this computer keeps the first desk no console takes
		var free := 0
		while occupants.has(free):
			free += 1
		own_seat = free
	_reset_people()


## The desk DWSIM gave the console of this window: it sits there (-1: it stands).
func on_console_desk(m: Dictionary) -> void:
	var desk := int(m.get("desk", -1))
	if desk < 0:
		stand_up()
		return
	own_seat = desk
	_reset_people()
	go_inside(true)


## The people of the room are made again (the desks the consoles sit at changed).
func _reset_people() -> void:
	for key in _people.keys():
		var crowd = _people[key]
		if is_instance_valid(crowd):
			crowd.queue_free()
	_people.clear()
	_supervisors.clear()


## The state of the room from DWSIM (a training session): the alarms with their desks, the clock.
var room_state: Dictionary = {}
var _horn: AudioStreamPlayer
var _esd_open_until := 0.0
## What the desk buttons sent (for the checks).
var desk_sent: Array = []


## The last answer to a button of a desk (for the checks).
var last_reply: Dictionary = {}


func on_room_state(m: Dictionary) -> void:
	room_state = m


func build_hint(parent: Node) -> void:
	screens.build_ui(parent)
	field.build_ui(parent)
	_hint = Label.new()
	_hint.add_theme_font_size_override("font_size", 16)
	_hint.add_theme_color_override("font_color", Color(1, 1, 1))
	_hint.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.85))
	_hint.add_theme_constant_override("outline_size", 5)
	main.as_hint(_hint)
	_hint.visible = false
	parent.add_child(_hint)


# --- the buildings -------------------------------------------------------------------------------

## The nodes the control rooms are drawn under (each has the "room" information of control_room.gd).
func buildings() -> Array:
	var out := []
	for n in get_tree().get_nodes_in_group("control_room"):
		if n is Node3D and is_instance_valid(n) and n.is_inside_tree() and (n as Node3D).has_meta("room") and (n as Node3D).is_visible_in_tree():
			out.append(n)
	return out


static func info(b: Node3D) -> Dictionary:
	return b.get_meta("room", {})


## Whether a point of the world is inside a building, and the building.
func building_at(p: Vector3, margin := 0.0) -> Node3D:
	for b in buildings():
		var local: Vector3 = (b as Node3D).global_transform.affine_inverse() * p
		var box: AABB = info(b).get("inside", AABB())
		if box.grow(margin).has_point(Vector3(local.x, box.position.y + 0.1, local.z)):
			return b
	return null


## The floor under a point: the floor of a building when the point is inside one, else the ground.
func floor_at(p: Vector3) -> float:
	var b := building_at(p)
	if b != null:
		return (b.global_transform * Vector3(0, ControlRoomModel.FLOOR, 0)).y
	return SiteObjects.ground_at(p.x, p.z)


## The arrangement of the scene changed: the buildings are drawn again with it.
func set_layout(room) -> void:
	var lay: Dictionary = room if room is Dictionary else {}
	# the areas only change what the monitors and the cameras show; the building changes with the desks
	ControlRoomModel.layout = lay
	var key := ControlRoomModel.building_key()
	if key == _layout_key:
		return
	_layout_key = key
	stand_up()
	for b in buildings():
		_rebuild(b)
	if main.props != null:
		main.props.refresh()


func _rebuild(b: Node3D) -> void:
	for c in b.get_children():
		b.remove_child(c)
		c.queue_free()
	_people.erase(b.get_instance_id())
	_hums.erase(b.get_instance_id())
	_supervisors.erase(b.get_instance_id())
	ControlRoomModel.build(b)
	var site := b.get_parent() as Node3D
	if site != null and site.has_meta("door"):
		site.set_meta("door", ControlRoomModel.door() * b.scale.x)


# --- each frame ----------------------------------------------------------------------------------

func _process(delta: float) -> void:
	if not _lights_fixed:
		_lights_fixed = true
		# the sun and the moon light the plant, not the inside of the buildings
		for l in main.find_children("*", "DirectionalLight3D", true, false):
			(l as DirectionalLight3D).light_cull_mask &= ~ControlRoomModel.INTERIOR_LAYER
	var fm = main.field_mode
	var walking: bool = fm != null and fm.active and fm.body != null
	var here: Vector3 = fm.position_now() if walking else Vector3.INF
	var cam: Camera3D = get_viewport().get_camera_3d()
	camera_in = building_at(cam.global_position, -0.05) if cam != null and walking else null
	if walking:
		# inside a control room the operator is realistic, like everyone there
		var real := building_at(here) != null
		if fm.person_real != real:
			fm.person_real = real
			fm.restyle()
	for b in buildings():
		var inf := info(b)
		var interior: Node3D = b.get_node_or_null("interior")
		var near := false
		if walking:
			var door_w: Vector3 = b.global_transform * Vector3(inf.get("door", Vector3.ZERO))
			near = building_at(here) == b or Vector2(here.x - door_w.x, here.z - door_w.z).length() < SHOW_REACH
		if interior != null:
			interior.visible = near
		_door(b, inf, here, delta)
		if near:
			_ensure_people(b)
			_supervise(b, delta)
		_hum(b, camera_in == b)
	_camera_inside(cam, walking)
	_night_lights()
	if walking:
		_outside_things(delta)
	_clock -= delta
	if _clock <= 0.0:
		_clock = 1.0
		var t := Time.get_time_string_from_system().substr(0, 5)
		if sim_time >= 0.0:
			var s := int(sim_time)
			t = "%02d:%02d:%02d" % [s / 3600, (s / 60) % 60, s % 60]
		if room_state.has("clock"):
			# the clock of the training session, with its speed when it isn't real time
			t = str(room_state["clock"])
			var speed := float(room_state.get("speed", 1.0))
			if absf(speed - 1.0) > 0.01:
				t += "  x%s" % str(snappedf(speed, 0.1))
		for b in buildings():
			var c = info(b).get("clock")
			if c is Label3D and is_instance_valid(c):
				(c as Label3D).text = t
	_show_hint(walking, here)
	_desks(delta)


## The entrance door swings in while the operator or someone of the rounds is close to it.
func _door(b: Node3D, inf: Dictionary, here: Vector3, delta: float) -> void:
	var door_w: Vector3 = b.global_transform * Vector3(inf.get("door", Vector3.ZERO))
	var open := here != Vector3.INF and here.distance_to(door_w + (b.global_transform.basis * Vector3(0, 0, -0.5))) < DOOR_REACH
	if not open and main.crew != null:
		for p in main.crew.get_children():
			if p is Node3D and (p as Node3D).global_position.distance_to(door_w) < DOOR_REACH:
				open = true
				break
	for leaf in inf.get("leaves", []):
		if leaf is Node3D and is_instance_valid(leaf):
			var want := -1.7 if open else 0.0
			(leaf as Node3D).rotation.y = move_toward((leaf as Node3D).rotation.y, want, delta * 2.2)


## Someone inside sees the inside in its own light; through the windows, the sky and the plant (a
## building without windows hides the plant from the camera).
func _camera_inside(cam: Camera3D, walking: bool) -> void:
	var fm = main.field_mode
	if fm == null or fm.cam == null:
		return
	var fc: Camera3D = fm.cam
	if walking and camera_in != null:
		fc.cull_mask = 0xFFFFF if bool(info(camera_in).get("windows", false)) else ControlRoomModel.INTERIOR_LAYER
		fc.environment = _interior_env()
	else:
		fc.cull_mask = 0xFFFFF
		fc.environment = null


var _things_clock := 0.0

## While someone walks: the lamps of the site do not light the inside of the buildings (like the sun),
## and the people of the rounds and of the maintenance jobs do not show while their path crosses a
## building (they walk round the equipment, not round the buildings).
func _outside_things(delta: float) -> void:
	_things_clock -= delta
	if _things_clock <= 0.0:
		_things_clock = 2.0
		for l in main.find_children("*", "Light3D", true, false):
			var light := l as Light3D
			if light.light_cull_mask & ControlRoomModel.INTERIOR_LAYER == 0:
				continue
			var mine := false
			for b in buildings():
				if (b as Node).is_ancestor_of(light):
					mine = true
			if not mine:
				light.light_cull_mask &= ~ControlRoomModel.INTERIOR_LAYER
	for holder in [main.crew, main.maintenance]:
		if holder == null:
			continue
		for c in (holder as Node).get_children():
			if not (c is Node3D) or not c.has_meta("k"):
				continue
			var n := c as Node3D
			var inside := building_at(n.global_position, 0.2) != null
			if inside and n.visible:
				n.visible = false
				n.set_meta("room_hidden", true)
			elif not inside and bool(n.get_meta("room_hidden", false)):
				n.visible = true
				n.remove_meta("room_hidden")


func _interior_env() -> Environment:
	if _env_inside != null:
		return _env_inside
	var e: Environment = (main.world_env as Environment).duplicate() if main.world_env != null else Environment.new()
	# the sky of the window stays behind the windows; the light inside is the lamps' and an even ambient
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	e.ambient_light_color = Color(0.9, 0.9, 0.92)
	e.ambient_light_energy = 0.28
	e.reflected_light_source = Environment.REFLECTION_SOURCE_DISABLED
	e.volumetric_fog_enabled = false
	e.sdfgi_enabled = false
	_env_inside = e
	return e


# --- people at the desks -------------------------------------------------------------------------

## An operator at each desk but the one kept for this window, and someone at the coffee machine;
## the people of the control room are always the realistic ones, whatever the style of the window.
func _ensure_people(b: Node3D) -> void:
	var key := b.get_instance_id()
	if _people.has(key):
		return
	var crowd := Node3D.new()
	crowd.name = "room_people"
	b.add_child(crowd)
	_people[key] = crowd
	var rng := RandomNumberGenerator.new()
	rng.seed = 4242
	var models := ["character-male-a", "character-female-a", "character-male-b", "character-female-b", "character-male-c", "character-female-c"]
	var inf := info(b)
	var console: bool = main.link != null and main.link.is_console()
	for seat in inf.get("seats", []):
		var index := int(seat["index"])
		# the desk of this window stays free, unless a trainee of another computer sits there
		if index == own_seat and (console or not occupants.has(index)):
			continue
		var p := PlantPeople.make(models[index % models.size()], rng, "engineer", true)
		if p == null:
			continue
		crowd.add_child(p)
		var face: Vector3 = seat["face"]
		p.rotation.y = atan2(face.x, face.z)
		p.position = (seat["chair"] as Vector3) + Vector3(0, ControlRoomModel.FLOOR, 0) + seat_offset(p, face)
		_inside_only(p)
		PlantPeople.play(p, "sit")
		if occupants.has(index):
			# a trainee at a console: the name over the head
			var tag := Label3D.new()
			tag.name = "occupant_tag"
			tag.text = str(occupants[index])
			tag.billboard = BaseMaterial3D.BILLBOARD_ENABLED
			tag.font_size = 40
			tag.pixel_size = 0.004
			tag.outline_size = 10
			tag.modulate = Color(1, 1, 1)
			tag.outline_modulate = Color(0.05, 0.1, 0.2)
			tag.position = p.position + Vector3(0, 1.55, 0)
			tag.layers = ControlRoomModel.INTERIOR_LAYER
			tag.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
			crowd.add_child(tag)
	if inf.has("coffee"):
		var p := PlantPeople.make("character-female-b", rng, "engineer", true)
		if p != null:
			crowd.add_child(p)
			p.position = (inf["coffee"] as Vector3) + Vector3(0, ControlRoomModel.FLOOR, 0)
			p.rotation.y = PI
			_inside_only(p)
			PlantPeople.play(p, "idle")
	# the supervisor of the shift walks behind the desks and stops at one now and then
	var path := []
	for seat in inf.get("seats", []):
		path.append({"at": (seat["stand"] as Vector3) + Vector3(0, ControlRoomModel.FLOOR, 0) - (seat["face"] as Vector3) * 0.15, "face": seat["face"]})
	if not path.is_empty():
		var boss := PlantPeople.make("character-male-c", rng, "engineer", true)
		if boss != null:
			boss.name = "supervisor"
			crowd.add_child(boss)
			boss.position = path[0]["at"]
			_inside_only(boss)
			PlantPeople.play(boss, "idle")
			_supervisors[key] = {"node": boss, "path": path, "i": 0, "wait": 4.0, "walking": false, "rng": rng}


## The supervisor stands behind a desk for a few seconds, looking at its monitors, and then walks to
## another one, at an easy pace, across the free centre of the room.
func _supervise(b: Node3D, delta: float) -> void:
	var s = _supervisors.get(b.get_instance_id())
	if s == null or not is_instance_valid(s["node"]):
		return
	var boss: Node3D = s["node"]
	var path: Array = s["path"]
	if float(s["wait"]) > 0.0:
		s["wait"] = float(s["wait"]) - delta
		if float(s["wait"]) <= 0.0:
			var rng: RandomNumberGenerator = s["rng"]
			var next := int(s["i"])
			while path.size() > 1 and next == int(s["i"]):
				next = rng.randi_range(0, path.size() - 1)
			s["i"] = next
		return
	var to: Vector3 = path[int(s["i"])]["at"] - boss.position
	to.y = 0.0
	if to.length() > 0.05:
		if not bool(s["walking"]):
			s["walking"] = true
			PlantPeople.play(boss, "walk", 0.8)
		boss.position += to.normalized() * minf(to.length(), 0.9 * delta)
		boss.rotation.y = atan2(to.x, to.z)
		return
	# at the desk: facing its monitors, for 5 to 12 s
	var face: Vector3 = path[int(s["i"])]["face"]
	boss.rotation.y = atan2(face.x, face.z)
	s["walking"] = false
	PlantPeople.play(boss, "idle")
	s["wait"] = (s["rng"] as RandomNumberGenerator).randf_range(5.0, 12.0)


## The lights of the rooms come down a little at night, as the people of a night shift keep them so
## that the monitors stand out (ISO 11064-6 asks for lighting that can be dimmed).
func _night_lights() -> void:
	var env = main.surroundings
	var night: bool = env != null and bool(env.get("_night"))
	# each building, also one built while it was night
	for b in buildings():
		if b.get_meta("dimmed", false) == night:
			continue
		b.set_meta("dimmed", night)
		for l in info(b).get("lights", []):
			if l is OmniLight3D and is_instance_valid(l):
				(l as OmniLight3D).light_energy = 0.5 * (0.65 if night else 1.0)
	if night == night_dimmed:
		return
	night_dimmed = night
	var panel = ControlRoomModel.material("panel_light")
	if panel is StandardMaterial3D:
		(panel as StandardMaterial3D).emission_energy_multiplier = 1.1 * (0.65 if night else 1.0)


## Where a person sitting goes from the middle of the seat, so that the hips rest at the back of the
## seat and the lower back on the lumbar pad. The sitting animation of the realistic people puts the
## pelvis 0.315 m behind the root and 0.515 m high for the tallest of them (scale K0), and in
## proportion for the others; the shorter ones go up a little, so their thighs stay on the cushion.
const K0 := 0.9488
const PELVIS_BACK := 0.315
const PELVIS_ON_SEAT := 0.085


static func seat_offset(p: Node3D, face: Vector3) -> Vector3:
	if not PlantPeople.is_real(p):
		return Vector3.ZERO
	var r := float(p.get_meta("k", K0)) / K0
	var forward := PELVIS_BACK * r - PELVIS_ON_SEAT
	return face.normalized() * forward + Vector3(0, 0.45 * (1.0 - r) * 0.5, 0)


static func _inside_only(n: Node) -> void:
	for m in n.find_children("*", "VisualInstance3D", true, false):
		(m as VisualInstance3D).layers = ControlRoomModel.INTERIOR_LAYER


## The hum of the air conditioning in the main room and the whirr of the servers, while the camera
## is inside.
func _hum(b: Node3D, inside: bool) -> void:
	var key := b.get_instance_id()
	var env = main.surroundings
	var gain: float = env.volume if env != null and env.sound_on else 0.0
	if not inside or gain <= 0.01:
		if _hums.has(key):
			for a in _hums[key]:
				if is_instance_valid(a):
					(a as AudioStreamPlayer3D).stop()
		return
	if not _hums.has(key):
		var players := []
		var rooms: Dictionary = info(b).get("rooms", {})
		for spec in [["main", 41, 0.25, -20.0], ["equipment", 42, 0.7, -12.0]]:
			if not rooms.has(spec[0]):
				continue
			var a := AudioStreamPlayer3D.new()
			a.stream = _noise(int(spec[1]), float(spec[2]))
			a.unit_size = 4.0
			a.max_distance = 30.0
			a.attenuation_model = AudioStreamPlayer3D.ATTENUATION_INVERSE_DISTANCE
			a.position = (rooms[spec[0]] as AABB).get_center()
			a.set_meta("db", spec[3])
			b.add_child(a)
			players.append(a)
		_hums[key] = players
	for a in _hums[key]:
		if not is_instance_valid(a):
			continue
		var p := a as AudioStreamPlayer3D
		p.volume_db = float(p.get_meta("db", -18.0)) + linear_to_db(gain)
		if not p.playing:
			p.play()


## A second of noise that loops: low and soft for the air (a heavy low-pass), brighter for the fans
## (a light one, with the whine of the fans at 3 kHz).
static func _noise(seed_: int, bright: float) -> AudioStreamWAV:
	var rate := 22050
	var s := PackedFloat32Array()
	s.resize(rate)
	var rng := RandomNumberGenerator.new()
	rng.seed = seed_
	var lp := 0.0
	var k := clampf(bright * 0.35, 0.02, 0.6)
	for i in rate:
		var t := float(i) / rate
		lp += k * (rng.randf_range(-1.0, 1.0) - lp)
		s[i] = 0.6 * lp + bright * 0.02 * sin(TAU * 3000.0 * t) + 0.04 * sin(TAU * 120.0 * t)
	return PlantLife._wav(s, rate)


# --- sitting at a desk ---------------------------------------------------------------------------

func seated() -> bool:
	return not sitting.is_empty()


## The free desk the operator stands at, or {}: {building, seat}.
func _free_seat(here: Vector3) -> Dictionary:
	var b := building_at(here, 0.3)
	if b == null:
		return {}
	for seat in info(b).get("seats", []):
		if int(seat["index"]) != own_seat:
			continue
		var stand: Vector3 = b.global_transform * (seat["stand"] as Vector3)
		var chair: Vector3 = b.global_transform * (seat["chair"] as Vector3)
		if Vector2(here.x - stand.x, here.z - stand.z).length() < SIT_REACH or Vector2(here.x - chair.x, here.z - chair.z).length() < SIT_REACH:
			return {"building": b, "seat": seat}
	return {}


## E: sits at the free desk in front of the operator, or stands up. True when E was for the room.
func use() -> bool:
	if seated():
		stand_up()
		return true
	var fm = main.field_mode
	if fm == null or fm.body == null:
		return false
	var spot := _free_seat(fm.position_now())
	if spot.is_empty():
		return false
	sit(spot)
	return true


## The building and the seat the operator sits on now: the building is drawn again when the scene or
## the arrangement changes, so the seat is found again by its index in the building nearest to where
## the old one stood. Empty when the operator does not sit any more.
func _seat_now() -> Dictionary:
	if sitting.is_empty():
		return {}
	var old = sitting["building"]
	if is_instance_valid(old) and (old as Node3D).is_inside_tree():
		return sitting
	var where: Vector3 = sitting.get("where", Vector3.ZERO)
	var best: Node3D = null
	for b in buildings():
		if best == null or (b as Node3D).global_position.distance_to(where) < best.global_position.distance_to(where):
			best = b
	if best == null:
		sitting = {}
		return {}
	for seat in info(best).get("seats", []):
		if int(seat["index"]) == int(sitting["seat"]["index"]):
			sitting = {"building": best, "seat": seat, "where": best.global_position}
			return sitting
	sitting = {}
	return {}


func sit(spot: Dictionary) -> void:
	var fm = main.field_mode
	var b: Node3D = spot["building"]
	var seat: Dictionary = spot["seat"]
	sitting = {"building": b, "seat": seat, "where": b.global_position}
	look_yaw = 0.0
	look_pitch = -0.08
	fm.body.global_position = b.global_transform * ((seat["chair"] as Vector3) + Vector3(0, ControlRoomModel.FLOOR, 0))
	var face: Vector3 = b.global_transform.basis * (seat["face"] as Vector3)
	if fm.person != null:
		fm.person.rotation.y = atan2(face.x, face.z)
		fm.person.position = seat_offset(fm.person, face)
		fm.person.visible = false
	fm._play("sit")


func stand_up() -> void:
	if not seated():
		return
	var fm = main.field_mode
	var now := _seat_now()
	sitting = {}
	if now.is_empty():
		screens.unfocus()
		if fm != null and fm.person != null:
			fm.person.position = Vector3.ZERO
			fm.person.visible = true
		return
	var b: Node3D = now["building"]
	var seat: Dictionary = now["seat"]
	_looking = false
	screens.unfocus()
	if fm != null and fm.body != null and is_instance_valid(b):
		fm.body.global_position = b.global_transform * ((seat["stand"] as Vector3) + Vector3(0, ControlRoomModel.FLOOR, 0))
		var face: Vector3 = b.global_transform.basis * (seat["face"] as Vector3)
		fm.yaw = atan2(-face.x, -face.z)
		if fm.person != null:
			fm.person.position = Vector3.ZERO
			fm.person.visible = true
		fm._play("idle")


## The camera at the eyes of the operator sitting, looking at the monitors; the right mouse button
## turns the head.
func place_camera(cam: Camera3D) -> void:
	var now := _seat_now()
	if now.is_empty():
		return
	var b: Node3D = now["building"]
	var seat: Dictionary = now["seat"]
	var eyes: Vector3 = b.global_transform * ((seat["eyes"] as Vector3) + Vector3(0, ControlRoomModel.FLOOR, 0))
	var face: Vector3 = b.global_transform.basis * (seat["face"] as Vector3)
	var yaw0 := atan2(-face.x, -face.z)
	cam.global_position = eyes
	cam.global_rotation = Vector3(look_pitch, yaw0 + look_yaw, 0.0)
	# a monitor looked at closely: the camera goes up to it from the eyes
	screens.place_camera(cam, cam.global_transform)


## The mouse of someone sitting: the right button turns the head. True when the event was used.
func handle(event: InputEvent) -> bool:
	if not seated():
		return false
	if event is InputEventMouse and field.under((event as InputEventMouse).position):
		# the radio panel takes its own clicks
		return false
	if screens.handle(event):
		return true
	if event is InputEventKey and (event as InputEventKey).pressed and (event as InputEventKey).keycode == KEY_T and screens.focused == "":
		field.focus_radio()
		return true
	if event is InputEventMouseButton:
		var mb := event as InputEventMouseButton
		if mb.button_index == MOUSE_BUTTON_LEFT and mb.pressed:
			# the buttons of the desk first, then a monitor, which a click brings up close
			if _press_desk_button(mb.position):
				return true
			var hit: Array = screens.monitor_at(mb.position)
			if not hit.is_empty():
				screens.focus(str(hit[0]))
			return true
		if mb.button_index == MOUSE_BUTTON_RIGHT:
			_looking = mb.pressed
			return true
		return mb.button_index == MOUSE_BUTTON_WHEEL_UP or mb.button_index == MOUSE_BUTTON_WHEEL_DOWN
	if event is InputEventMouseMotion and _looking:
		var mm := event as InputEventMouseMotion
		look_yaw = clampf(look_yaw - mm.relative.x * 0.004, -1.3, 1.3)
		look_pitch = clampf(look_pitch - mm.relative.y * 0.004, -0.8, 0.5)
		return true
	return false


func _show_hint(walking: bool, here: Vector3) -> void:
	if _hint == null:
		return
	var text := ""
	if walking:
		# with a training session, the monitors show its operator screens and the desks have their buttons
		var training := room_state.has("alarms")
		if seated() and screens.focused != "" and training:
			text = TranslationServer.translate("Click opens a faceplate or another screen, drag pans, wheel zooms; Esc: back to the desk")
		elif seated() and screens.focused != "":
			text = TranslationServer.translate("Click selects, double click opens the editor, drag pans, wheel zooms, Home fits; Esc: back to the desk")
		elif seated() and training:
			text = TranslationServer.translate("Click a monitor to look at it closely, the yellow button to acknowledge the alarms of the area, or the red button twice for the emergency stop; E or Esc: stand up")
		elif seated():
			text = TranslationServer.translate("Click a monitor to look at it closely; E or Esc: stand up; right mouse: look around")
		else:
			var spot := _free_seat(here)
			if not spot.is_empty():
				text = String(TranslationServer.translate("E: sit at %s")) % str(spot["seat"].get("unit", ""))
	_hint.visible = text != ""
	if _hint.visible:
		_hint.text = text
		var size: Vector2 = get_viewport().get_visible_rect().size
		_hint.reset_size()
		_hint.position = Vector2(roundf((size.x - _hint.size.x) / 2.0), roundf(size.y * 0.72))


# --- going there ---------------------------------------------------------------------------------

## The field operator inside the first control room, in the corridor, facing the door of the main
## room; and sitting at the free desk when asked.
func go_inside(and_sit := false) -> void:
	var list := buildings()
	if list.is_empty():
		main._show_toast(TranslationServer.translate("The plant has no control room."))
		return
	var fm = main.field_mode
	if not fm.active:
		# straight into the control room: the protective equipment of the field stays at the door
		fm.enter(false)
	if fm.body == null:
		return
	stand_up()
	var b: Node3D = list[0]
	var inf := info(b)
	var at: Vector3 = b.global_transform * ((inf.get("entrance_in", Vector3.ZERO) as Vector3))
	at.y = floor_at(at)
	fm.body.global_position = at
	var back: Vector3 = b.global_transform.basis * Vector3(0, 0, -1)
	fm.yaw = atan2(-back.x, -back.z)
	if fm.person != null:
		fm.person.rotation.y = atan2(back.x, back.z)
	if and_sit:
		for seat in inf.get("seats", []):
			if int(seat["index"]) == own_seat:
				sit({"building": b, "seat": seat})
				break


# --- the arrangement, from the dock ----------------------------------------------------------------

var _panel: PanelContainer
var _count: SpinBox
var _cols: SpinBox
var _rows_box: SpinBox
var _list: VBoxContainer
var _units: Array = []
var _monitors: Array = []


## The panel of the arrangement of the control room, beside the menu of the dock: how many desks,
## the unit and the monitors of each, and the grid of camera screens. Apply sends it to DWSIM,
## which keeps it in the flowsheet.
func layout_panel() -> Control:
	if _panel == null:
		_build_panel()
	_fill_panel(ControlRoomModel.current())
	return _panel


func _build_panel() -> void:
	_panel = PanelContainer.new()
	_panel.name = "room_layout"
	_panel.add_theme_stylebox_override("panel", main._panel_style())
	main._glass(_panel)
	# on the screen, beside the Control room menu, while the menu shows it
	_panel.visible = false
	main.hud.add_child(_panel)
	var vb := VBoxContainer.new()
	vb.add_theme_constant_override("separation", 6)
	_panel.add_child(vb)
	var title := Label.new()
	title.text = "Arrangement of the control room"
	title.add_theme_font_size_override("font_size", 13)
	vb.add_child(title)
	_count = _spin(1, 12)
	_count.value_changed.connect(func(_v): _resize_list())
	vb.add_child(_line(tr("Operator desks"), _count))
	var grid := HBoxContainer.new()
	grid.add_theme_constant_override("separation", 4)
	_cols = _spin(1, 3)
	_rows_box = _spin(1, 3)
	grid.add_child(_cols)
	var by := Label.new()
	by.text = "x"
	by.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	grid.add_child(by)
	grid.add_child(_rows_box)
	vb.add_child(_line(tr("Camera screens on the wall"), grid))
	var head := Label.new()
	head.text = "Unit of each desk and its monitors"
	head.add_theme_font_size_override("font_size", 12)
	head.add_theme_color_override("font_color", UiTheme.GREY)
	vb.add_child(head)
	var scroll := ScrollContainer.new()
	scroll.custom_minimum_size = Vector2(main.PANEL_W, 240)
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	vb.add_child(scroll)
	_list = VBoxContainer.new()
	_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	scroll.add_child(_list)
	var buttons := HBoxContainer.new()
	buttons.alignment = BoxContainer.ALIGNMENT_END
	var apply := Button.new()
	apply.text = "Apply"
	apply.tooltip_text = "Builds the control room again with this arrangement and keeps it in the flowsheet."
	apply.focus_mode = Control.FOCUS_NONE
	apply.pressed.connect(func(): apply_panel())
	buttons.add_child(apply)
	vb.add_child(buttons)


func _spin(lo: int, hi: int) -> SpinBox:
	var s := SpinBox.new()
	s.min_value = lo
	s.max_value = hi
	s.step = 1
	s.rounded = true
	s.custom_minimum_size.x = 70
	return s


func _line(text: String, field: Control) -> HBoxContainer:
	var h := HBoxContainer.new()
	var l := Label.new()
	l.text = text
	l.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	l.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	h.add_child(l)
	h.add_child(field)
	return h


func _fill_panel(lay: Dictionary) -> void:
	var positions: Array = lay.get("positions", [])
	var cams: Array = lay.get("cameras", [3, 2])
	_count.set_value_no_signal(positions.size())
	_cols.set_value_no_signal(int(cams[0]) if cams.size() > 0 else 3)
	_rows_box.set_value_no_signal(int(cams[1]) if cams.size() > 1 else 2)
	for c in _list.get_children():
		c.free()
	_units.clear()
	_monitors.clear()
	for p in positions:
		_add_row(str(p.get("unit", "")) if p is Dictionary else "", int(p.get("monitors", 4)) if p is Dictionary else 4)


func _add_row(unit: String, monitors: int) -> void:
	var i := _units.size()
	var h := HBoxContainer.new()
	h.add_theme_constant_override("separation", 4)
	var n := Label.new()
	n.text = str(i + 1)
	n.custom_minimum_size.x = 22
	n.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	n.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	h.add_child(n)
	var e := LineEdit.new()
	e.text = unit
	e.placeholder_text = String(TranslationServer.translate("Console %d")) % (i + 1)
	e.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	e.max_length = 40
	h.add_child(e)
	var o := OptionButton.new()
	for k in [2, 3, 4]:
		o.add_item(str(k), k)
	o.select(clampi(monitors, 2, 4) - 2)
	o.tooltip_text = "Monitors on the desk"
	o.focus_mode = Control.FOCUS_NONE
	h.add_child(o)
	_list.add_child(h)
	_units.append(e)
	_monitors.append(o)


func _resize_list() -> void:
	var want := int(_count.value)
	while _units.size() < want:
		_add_row("", 4)
	while _units.size() > want:
		var row: Node = (_units.back() as Node).get_parent()
		_units.pop_back()
		_monitors.pop_back()
		row.free()


## The arrangement the panel shows.
func panel_layout() -> Dictionary:
	_resize_list()
	var positions := []
	for i in _units.size():
		positions.append({"unit": (_units[i] as LineEdit).text.strip_edges(), "monitors": (_monitors[i] as OptionButton).get_selected_id()})
	return {"positions": positions, "cameras": [int(_cols.value), int(_rows_box.value)]}


## Sends the arrangement to DWSIM and builds the rooms with it at once (DWSIM sends it back in the
## scene); without DWSIM, only the window changes.
func apply_panel() -> void:
	var lay := panel_layout()
	set_layout(lay)
	if main.link != null:
		main.link.send({"type": "room.edit", "room": lay})
	main.dock.close()



# --- the hardware of the desks ---------------------------------------------------------------------

## The beacons of the desks show the alarms of their areas: red blinking for an unacknowledged
## high alarm, amber blinking for an unacknowledged low one, amber steady while acknowledged alarms
## stay active. The horn sounds in the room while an alarm waits to be acknowledged.
func _desks(_delta: float) -> void:
	var alarms: Array = room_state.get("alarms", [])
	var per_desk := {}
	var unacked_high := false
	var unacked_any := false
	for a in alarms:
		var d := int(a.get("desk", -1))
		var e: Dictionary = per_desk.get(d, {"high": false, "low": false, "active": false})
		if not bool(a.get("acked", false)):
			unacked_any = true
			if str(a.get("priority", "")) == "high":
				e["high"] = true
				unacked_high = true
			else:
				e["low"] = true
		if bool(a.get("active", false)):
			e["active"] = true
		per_desk[d] = e
	var blink := fmod(Time.get_ticks_msec() / 1000.0, 1.0) < 0.5
	var everywhere: Dictionary = per_desk.get(-1, {})
	for b in buildings():
		for seat in info(b).get("seats", []):
			var e: Dictionary = per_desk.get(int(seat["index"]), {})
			# alarms of objects outside every area light every desk
			var high := bool(e.get("high", false)) or bool(everywhere.get("high", false))
			var low := bool(e.get("low", false)) or bool(everywhere.get("low", false))
			var active := bool(e.get("active", false)) or bool(everywhere.get("active", false))
			_lamp(seat.get("beacon_red"), 4.0 if high and blink else 0.0)
			_lamp(seat.get("beacon_amber"), 3.0 if (low and blink) or (active and not high and not low) else 0.0)
	# the cover of the emergency buttons closes again after a while
	if _esd_open_until > 0.0 and Time.get_ticks_msec() / 1000.0 > _esd_open_until:
		_esd_open_until = 0.0
		_cover_all(false)
	_sound_horn(unacked_any and camera_in != null, unacked_high)


static func _lamp(mi, energy: float) -> void:
	if mi is MeshInstance3D and is_instance_valid(mi):
		var m := (mi as MeshInstance3D).material_override as StandardMaterial3D
		if m != null and m.emission_energy_multiplier != energy:
			m.emission_energy_multiplier = energy


func _sound_horn(on: bool, high: bool) -> void:
	var env = main.surroundings
	var gain: float = env.volume if env != null and env.sound_on else 0.0
	if _horn == null:
		_horn = AudioStreamPlayer.new()
		_horn.stream = _horn_sound()
		add_child(_horn)
	if on and gain > 0.01:
		_horn.volume_db = (-10.0 if high else -16.0) + linear_to_db(gain)
		_horn.pitch_scale = 1.0 if high else 0.8
		if not _horn.playing:
			_horn.play()
	elif _horn.playing:
		_horn.stop()


## Two tones that take turns, half a second each, as the horn of a control room.
static func _horn_sound() -> AudioStreamWAV:
	var rate := 22050
	var s := PackedFloat32Array()
	s.resize(rate)
	for i in rate:
		var t := float(i) / rate
		var f := 880.0 if t < 0.5 else 660.0
		var env := minf(1.0, minf(fmod(t, 0.5) * 40.0, (0.5 - fmod(t, 0.5)) * 40.0))
		s[i] = 0.35 * env * (sin(TAU * f * t) + 0.3 * sin(TAU * 2.0 * f * t))
	return PlantLife._wav(s, rate)


## A click on the acknowledge button or on the emergency button of the desk the operator sits at.
## The emergency button takes two clicks: the first lifts its cover.
func _press_desk_button(at: Vector2) -> bool:
	var now := _seat_now()
	if now.is_empty():
		return false
	var cam: Camera3D = get_viewport().get_camera_3d()
	if cam == null:
		return false
	var seat: Dictionary = now["seat"]
	var from := cam.project_ray_origin(at)
	var dir := cam.project_ray_normal(at)
	for key in ["ack", "esd"]:
		var mi = seat.get(key)
		if not (mi is Node3D) or not is_instance_valid(mi):
			continue
		var c: Vector3 = (mi as Node3D).global_position
		var along := (c - from).dot(dir)
		if along <= 0.0 or (from + dir * along).distance_to(c) > 0.045:
			continue
		var desk := int(seat["index"])
		if key == "ack":
			_desk_request({"action": "ack", "desk": desk})
			_flash(mi)
		elif _esd_open_until > 0.0:
			_desk_request({"action": "esd", "desk": desk})
			_flash(mi)
			_esd_open_until = Time.get_ticks_msec() / 1000.0 + 1.5
		else:
			_cover_all(true)
			_esd_open_until = Time.get_ticks_msec() / 1000.0 + 6.0
		return true
	return false


func _desk_request(m: Dictionary) -> void:
	m["type"] = "room.request"
	desk_sent.append(m)
	if main.link != null:
		main.link.send(m)


func _flash(mi) -> void:
	var m := (mi as MeshInstance3D).material_override as StandardMaterial3D
	if m == null:
		return
	m.emission_energy_multiplier = 2.5
	get_tree().create_timer(0.25).timeout.connect(func(): if is_instance_valid(mi): m.emission_energy_multiplier = 0.15)


func _cover_all(open: bool) -> void:
	for b in buildings():
		for seat in info(b).get("seats", []):
			var c = seat.get("esd_cover")
			if c is Node3D and is_instance_valid(c):
				(c as Node3D).rotation.x = -1.4 if open else 0.0
