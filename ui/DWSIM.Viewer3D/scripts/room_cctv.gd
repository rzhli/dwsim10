## The security cameras of the plant and their screens on the wall of the main room of a control
## room. The cameras are the Security Camera objects of the site; when the site has none, the window
## puts one on a pole beside each area of the desks (the units each desk answers for), looking at it.
## Each camera draws the plant into a small picture of its own; while someone in the main room can
## see the wall, one camera draws a new picture every 1/20 s, in turn. A screen shows one camera;
## when there are more cameras than screens, the last screen shows four of them at once. The name of
## the camera and the time go over each picture.
extends Node

const PICTURE := Vector2i(512, 288)
## The render layer of the labels of the window over the plant: the cameras of the plant don't see it.
const LABEL_LAYER := 1 << 17
## One camera draws every this many seconds, in turn.
const EVERY := 0.05
## The pole of an automatic camera stands this far out of its area, m.
const OUT := 5.0

var main: Node
var keeper: Node

## [{name, eye, look, vp, cam}]
var cams: Array = []
var _poles: Node3D
var _built_for := ""
var _clock := 0.0
var _turn := 0
var _check := 0.0
var _mosaic: SubViewport = null
var _label_clock := 0.0
var _materials := {}

## Pictures drawn (for the checks).
var renders := 0
## Whether the wall is being fed now (for the checks).
var live := false


func _init(owner_main: Node, owner_keeper: Node) -> void:
	main = owner_main
	keeper = owner_keeper


func _ready() -> void:
	_poles = Node3D.new()
	_poles.name = "cctv_poles"
	add_child(_poles)


# --- the cameras -----------------------------------------------------------------------------------

func _signature() -> String:
	var parts := [str(main.entries.size()), str(main.scenes_loaded), JSON.stringify((ControlRoomModel.layout.get("areas", []) as Array).map(func(a): return a.get("ids", [])))]
	for n in _site_cameras():
		parts.append(str((n as Node3D).global_position.snapped(Vector3.ONE * 0.1)) + str((n as Node3D).global_rotation.y))
	for b in keeper.buildings():
		parts.append(str(b.get_instance_id()))
	return "|".join(parts)


func _rebuild() -> void:
	for c in cams:
		if is_instance_valid(c["vp"]):
			(c["vp"] as Node).queue_free()
	cams.clear()
	for c in _poles.get_children():
		c.queue_free()
	if _mosaic != null:
		_mosaic.queue_free()
		_mosaic = null
	# the cameras of the site
	var k := 0
	for n in _site_cameras():
		var node := n as Node3D
		k += 1
		var eye: Vector3 = node.global_transform * SiteObjects.CCTV_EYE
		var look: Vector3 = node.global_transform.basis * SiteObjects.CCTV_LOOK
		_add_camera("CAM %02d" % k, eye, eye + look.normalized() * 20.0)
	# or one by each area of the desks
	if cams.is_empty():
		var areas: Array = ControlRoomModel.layout.get("areas", [])
		var plant: AABB = main._bounds()
		for i in areas.size():
			var a: Dictionary = areas[i]
			var box := AABB()
			var first := true
			for id in a.get("ids", []):
				if not main.entries.has(str(id)):
					continue
				var nb: AABB = main._node_bounds(main.entries[str(id)]["node"])
				box = nb if first else box.merge(nb)
				first = false
			if first:
				continue
			var c := box.get_center()
			var out := Vector3(c.x - plant.get_center().x, 0.0, c.z - plant.get_center().z)
			if out.length() < 0.5:
				out = Vector3(0, 0, 1)
			out = out.normalized()
			var reach := Vector2(box.size.x, box.size.z).length() / 2.0 + OUT
			var foot := Vector3(c.x, 0.0, c.z) + out * reach
			foot.y = SiteObjects.ground_at(foot.x, foot.z)
			var pole := Node3D.new()
			_poles.add_child(pole)
			pole.global_position = foot
			pole.rotation.y = atan2(-out.x, -out.z)
			SiteObjects.cctv_model(pole)
			var title := str(a.get("name", ""))
			if title == "":
				title = String(TranslationServer.translate("Area %d")) % (i + 1)
			var eye: Vector3 = pole.global_transform * SiteObjects.CCTV_EYE
			_add_camera("CAM %02d  %s" % [cams.size() + 1, title], eye, Vector3(c.x, box.position.y + box.size.y * 0.3, c.z))
	_wire_screens()
	_built_for = _signature()


func _site_cameras() -> Array:
	var out := []
	for id in main.entries.keys():
		var e: Dictionary = main.entries[id]
		if str(e.get("data", {}).get("site", "")) == "cctv" and is_instance_valid(e.get("node")):
			out.append(e["node"])
	if main.props != null:
		for n in main.props.get_children():
			if n is Node3D and str((n as Node3D).get_meta("site", "")) == "cctv":
				out.append(n)
	return out


func _add_camera(title: String, eye: Vector3, at: Vector3) -> void:
	var vp := SubViewport.new()
	vp.size = PICTURE
	vp.render_target_update_mode = SubViewport.UPDATE_DISABLED
	vp.msaa_3d = Viewport.MSAA_DISABLED
	vp.screen_space_aa = Viewport.SCREEN_SPACE_AA_DISABLED
	add_child(vp)
	var cam := Camera3D.new()
	cam.fov = 62.0
	cam.near = 0.2
	cam.far = 1500.0
	# the inside of the buildings stays out of the pictures of the plant
	cam.cull_mask = 0xFFFFF & ~ControlRoomModel.INTERIOR_LAYER & ~LABEL_LAYER
	vp.add_child(cam)
	cam.global_position = eye
	if eye.distance_to(at) > 0.1:
		cam.look_at(at, Vector3.UP)
	cams.append({"name": title, "eye": eye, "look": at, "vp": vp, "cam": cam})


# --- following the field operator ----------------------------------------------------------------

## The camera that follows the field operator after a call (an index of cams; -1: none), what it
## follows, until when (s of the clock of the window) and the name on its screen.
var follow_cam := -1
var _follow_target: Node3D
var _follow_until := 0.0
var _follow_name := ""
var _follow_clock := 0.0


## Turns the camera nearest to the field operator to it and puts its picture on the first screen of
## the wall, with the operator's name, for a while.
func follow(target: Node3D, name: String, seconds: float) -> void:
	if cams.is_empty() or target == null or not is_instance_valid(target):
		return
	var best := -1
	var near := INF
	for i in cams.size():
		var d := (cams[i]["eye"] as Vector3).distance_to(target.global_position)
		if d < near:
			near = d
			best = i
	if follow_cam >= 0 and follow_cam != best:
		_unfollow()
	follow_cam = best
	_follow_target = target
	_follow_until = Time.get_ticks_msec() / 1000.0 + seconds
	_follow_name = name
	var tex: Texture2D = (cams[best]["vp"] as SubViewport).get_texture()
	for b in keeper.buildings():
		var screens: Array = keeper.info(b).get("cameras", [])
		var tags: Array = keeper.info(b).get("camera_tags", [])
		if screens.is_empty():
			continue
		(screens[0] as MeshInstance3D).material_override = _screen_material(tex)
		if not tags.is_empty() and is_instance_valid(tags[0]):
			(tags[0] as Label3D).set_meta("name", String(TranslationServer.translate("Field: %s")) % name)


## The camera looks where it looked before, and the screens show their cameras again.
func _unfollow() -> void:
	if follow_cam >= 0 and follow_cam < cams.size():
		var c: Dictionary = cams[follow_cam]
		var cam: Camera3D = c["cam"]
		if (c["eye"] as Vector3).distance_to(c["look"]) > 0.1:
			cam.look_at(c["look"], Vector3.UP)
	follow_cam = -1
	_follow_target = null
	_wire_screens()


func _follow_step(delta: float) -> void:
	if follow_cam < 0:
		return
	if follow_cam >= cams.size() or _follow_target == null or not is_instance_valid(_follow_target) or Time.get_ticks_msec() / 1000.0 > _follow_until:
		_unfollow()
		return
	var cam: Camera3D = cams[follow_cam]["cam"]
	var at := _follow_target.global_position + Vector3(0, 1.0, 0)
	if cam.global_position.distance_to(at) > 0.5:
		cam.look_at(at, Vector3.UP)
	# the camera that follows draws more often than the others, in turn
	_follow_clock -= delta
	if _follow_clock <= 0.0:
		_follow_clock = 0.15
		(cams[follow_cam]["vp"] as SubViewport).render_target_update_mode = SubViewport.UPDATE_ONCE
		renders += 1


## The pictures on the screens of each building: one camera a screen, and four on the last screen
## when there are more cameras than screens.
func _wire_screens() -> void:
	for b in keeper.buildings():
		var inf: Dictionary = keeper.info(b)
		var screens: Array = inf.get("cameras", [])
		var tags: Array = inf.get("camera_tags", [])
		var n := screens.size()
		for s in n:
			var mesh := screens[s] as MeshInstance3D
			var tex: Texture2D = null
			var label := ""
			if cams.size() > n and s == n - 1:
				tex = _mosaic_texture(cams.slice(n - 1, n + 3))
				label = String(TranslationServer.translate("%d cameras")) % mini(4, cams.size() - n + 1)
			elif s < cams.size():
				tex = (cams[s]["vp"] as SubViewport).get_texture()
				label = str(cams[s]["name"])
			mesh.material_override = _screen_material(tex) if tex != null else ControlRoomModel.screen_material("camera")
			if s < tags.size() and is_instance_valid(tags[s]):
				(tags[s] as Label3D).set_meta("name", label if label != "" else "CAM %02d" % (s + 1))


## A screen of four cameras: a small 2D view with their four pictures.
func _mosaic_texture(four: Array) -> Texture2D:
	_mosaic = SubViewport.new()
	_mosaic.size = PICTURE
	_mosaic.disable_3d = true
	_mosaic.render_target_update_mode = SubViewport.UPDATE_ALWAYS
	add_child(_mosaic)
	for i in four.size():
		var r := TextureRect.new()
		r.texture = (four[i]["vp"] as SubViewport).get_texture()
		r.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		r.stretch_mode = TextureRect.STRETCH_SCALE
		r.position = Vector2((i % 2) * PICTURE.x / 2, (i / 2) * PICTURE.y / 2)
		r.size = Vector2(PICTURE) / 2.0
		_mosaic.add_child(r)
		var caption := Label.new()
		caption.text = str(four[i]["name"])
		caption.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
		caption.add_theme_font_size_override("font_size", 11)
		caption.add_theme_color_override("font_color", Color(0.9, 0.95, 0.9))
		caption.position = r.position + Vector2(4, 2)
		_mosaic.add_child(caption)
	return _mosaic.get_texture()


## The picture of a camera on a screen, with the grain and the dark corners of a security monitor.
func _screen_material(tex: Texture2D) -> Material:
	var key := tex.get_rid().get_id()
	if _materials.has(key):
		return _materials[key]
	var sh := Shader.new()
	sh.code = """
shader_type spatial;
render_mode unshaded;
uniform sampler2D picture : source_color, filter_linear;
void fragment() {
	vec3 c = texture(picture, UV).rgb;
	float grain = fract(sin(dot(UV * 431.0 + vec2(TIME * 13.0, TIME * 7.0), vec2(12.9898, 78.233))) * 43758.5453);
	c += (grain - 0.5) * 0.05;
	vec2 d = UV - 0.5;
	c *= 1.0 - dot(d, d) * 0.6;
	ALBEDO = c * 0.92;
}
"""
	var m := ShaderMaterial.new()
	m.shader = sh
	m.set_shader_parameter("picture", tex)
	_materials[key] = m
	return m


# --- each frame -------------------------------------------------------------------------------------

func _process(delta: float) -> void:
	_check -= delta
	if _check <= 0.0:
		_check = 2.0
		if _signature() != _built_for:
			follow_cam = -1
			_rebuild()
	live = _wall_seen()
	if not live or cams.is_empty():
		return
	_follow_step(delta)
	if _check >= 1.95:
		# the labels of the window are for the eyes of the user, not for the cameras of the plant
		for l in get_tree().get_nodes_in_group("screen_label"):
			if l is VisualInstance3D and (l as VisualInstance3D).layers != LABEL_LAYER:
				(l as VisualInstance3D).layers = LABEL_LAYER
	_clock -= delta
	if _clock <= 0.0:
		_clock = EVERY
		_turn = (_turn + 1) % cams.size()
		var vp: SubViewport = cams[_turn]["vp"]
		vp.render_target_update_mode = SubViewport.UPDATE_ONCE
		renders += 1
	_label_clock -= delta
	if _label_clock <= 0.0:
		_label_clock = 1.0
		var t := Time.get_datetime_string_from_system(false, true)
		for b in keeper.buildings():
			for tag in keeper.info(b).get("camera_tags", []):
				if is_instance_valid(tag):
					(tag as Label3D).text = "%s  %s" % [str((tag as Label3D).get_meta("name", "")), t]


## Whether someone walking is in a main room whose camera screens the camera can see.
func _wall_seen() -> bool:
	var fm = main.field_mode
	if fm == null or not fm.active or keeper.camera_in == null:
		return false
	var cam: Camera3D = get_viewport().get_camera_3d()
	if cam == null:
		return false
	for mesh in keeper.info(keeper.camera_in).get("cameras", []):
		if is_instance_valid(mesh) and cam.is_position_in_frustum((mesh as Node3D).global_position):
			return true
	return false
