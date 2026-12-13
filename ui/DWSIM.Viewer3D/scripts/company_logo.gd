## The logo of the user's company: on the coveralls of the realistic people (on the back and on the
## chest pocket, through the global uniforms of shaders/person.gdshader) and on the shell of the
## tanks (a thin band of the shell's own curve, on the side that faces out of the plant). The window
## keeps a copy of the picture (user://company_logo.png) and, in its settings (environment.gd), where
## it goes.
class_name CompanyLogo
extends RefCounted

const FILE := "user://company_logo.png"
const GROUP := "company_logo"
## The largest side of the copy the window keeps, px.
const MAX_SIZE := 1024
## The picture formats Godot reads at run time.
const FILTERS := ["*.png, *.jpg, *.jpeg, *.webp ; Pictures"]

static var texture: ImageTexture
## The height of the logo over its width.
static var aspect := 1.0
static var on_coveralls := true
static var on_tanks := true
static var _blank: ImageTexture


## Reads the copy kept by an earlier run, if there is one.
static func load_saved() -> void:
	if FileAccess.file_exists(FILE):
		var img := Image.load_from_file(ProjectSettings.globalize_path(FILE))
		if img != null and not img.is_empty():
			_use(img)
			return
	texture = null
	apply_people()


## Takes a picture of the user's as the logo and keeps a copy; "" when it went well, else why not.
static func choose(path: String) -> String:
	var img := Image.load_from_file(path)
	if img == null or img.is_empty():
		return TranslationServer.translate("The 3D window could not read that picture.")
	img.convert(Image.FORMAT_RGBA8)
	var big := maxi(img.get_width(), img.get_height())
	if big > MAX_SIZE:
		img.resize(maxi(1, img.get_width() * MAX_SIZE / big), maxi(1, img.get_height() * MAX_SIZE / big), Image.INTERPOLATE_LANCZOS)
	img.save_png(FILE)
	_use(img)
	return ""


## Takes the logo away, and the copy with it.
static func clear() -> void:
	if FileAccess.file_exists(FILE):
		DirAccess.remove_absolute(ProjectSettings.globalize_path(FILE))
	texture = null
	apply_people()


static func has_logo() -> bool:
	return texture != null


static func _use(img: Image) -> void:
	img.convert(Image.FORMAT_RGBA8)
	aspect = float(img.get_height()) / float(maxi(1, img.get_width()))
	img.generate_mipmaps()
	texture = ImageTexture.create_from_image(img)
	apply_people()


## The global uniforms the people's shader reads.
static func apply_people() -> void:
	if _blank == null:
		var b := Image.create(1, 1, false, Image.FORMAT_RGBA8)
		b.fill(Color(0, 0, 0, 0))
		_blank = ImageTexture.create_from_image(b)
	var on := texture != null and on_coveralls
	RenderingServer.global_shader_parameter_set("company_logo", texture if on else _blank)
	RenderingServer.global_shader_parameter_set("company_logo_on", on)
	RenderingServer.global_shader_parameter_set("company_logo_aspect", aspect)


## Draws the logo again on every tank of the plant (after the plant was built or the logo changed).
static func refresh_tanks(main: Node) -> void:
	for n in main.get_tree().get_nodes_in_group(GROUP):
		n.queue_free()
	if texture == null or not on_tanks:
		return
	var tanks := []
	var centre := Vector3.ZERO
	var count := 0
	for id in main.entries:
		var e: Dictionary = main.entries[id]
		if str(e.get("kind", "")) != "item" or e.get("node") == null:
			continue
		var node: Node3D = e["node"]
		centre += node.global_position
		count += 1
		if str((e["data"] as Dictionary).get("type", "")) == "Tank":
			tanks.append(e)
	if tanks.is_empty():
		return
	centre /= float(maxi(count, 1))
	var mat := StandardMaterial3D.new()
	mat.albedo_texture = texture
	mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA_DEPTH_PRE_PASS
	mat.roughness = 0.6
	mat.texture_filter = BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC
	for e in tanks:
		var node: Node3D = e["node"]
		var out := node.global_position - centre
		out.y = 0.0
		out = out.normalized() if out.length() > 0.5 else Vector3(0, 0, 1)
		var band := _band(e["data"], out, mat)
		if band != null:
			node.add_child(band)


## The band of the logo on the shell of a tank: the tallest vertical cylinder of its parts, 12 mm
## out from it, centred at 62 % of its height, as wide as 70 % of the diameter while it stays under
## 45 % of the height and 115 degrees of the shell.
static func _band(it: Dictionary, out: Vector3, mat: Material) -> MeshInstance3D:
	var shell := {}
	for p in it.get("parts", []):
		if not (p is Dictionary) or str(p.get("k", "")) != "Cylinder":
			continue
		var a = p.get("a", [0, 0, 1])
		if not (a is Array) or a.size() < 3 or absf(float(a[2])) < 0.99:
			continue
		if shell.is_empty() or float(p.get("h", 0)) > float(shell.get("h", 0)):
			shell = p
	if shell.is_empty():
		return null
	var r := float(shell.get("d", 0)) * 0.0005 + 0.012
	var h := float(shell.get("h", 0)) * 0.001
	if r < 0.3 or h < 0.5:
		return null
	var base := SceneBuilder.vec(shell.get("p"))
	var w := minf(minf(1.4 * (r - 0.012), 0.45 * h / aspect), 2.0 * r)
	var lh := w * aspect
	var y0 := base.y + 0.62 * h - lh / 2.0
	var span := w / r
	var phi := atan2(out.x, out.z)
	var st := SurfaceTool.new()
	st.begin(Mesh.PRIMITIVE_TRIANGLES)
	var segs := 32
	# two triangles per segment, from the left edge (as seen from outside) to the right one
	for i in segs:
		var ta := float(i) / segs
		var tb := float(i + 1) / segs
		var pa := _on_shell(phi, span, ta, r)
		var pb := _on_shell(phi, span, tb, r)
		var na := Vector3(pa.x, 0, pa.z).normalized()
		var nb := Vector3(pb.x, 0, pb.z).normalized()
		for v in [[pa, na, ta, 0.0], [pb, nb, tb, 0.0], [pb, nb, tb, 1.0], [pa, na, ta, 0.0], [pb, nb, tb, 1.0], [pa, na, ta, 1.0]]:
			st.set_normal(v[1])
			st.set_uv(Vector2(v[2], v[3]))
			st.add_vertex(Vector3(v[0].x, y0 + lh * (1.0 - v[3]), v[0].z) + Vector3(base.x, 0, base.z))
	var mi := MeshInstance3D.new()
	mi.mesh = st.commit()
	mi.material_override = mat
	mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	mi.add_to_group(GROUP)
	mi.name = "company_logo"
	return mi


## A point of the band, at a fraction t of its width (0 on the left as seen from outside).
static func _on_shell(phi: float, span: float, t: float, r: float) -> Vector3:
	var ang := phi + (t - 0.5) * span
	return Vector3(sin(ang) * r, 0.0, cos(ang) * r)
