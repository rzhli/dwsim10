class_name PlantExport
extends Node
## The plant out of the window, for other programs and for people without DWSIM ("Export the plant" in the bottom bar,
## or "--export=file" with a saved scene; "--export-surroundings" keeps the trees and vehicles). Three files:
## - GLB (glTF 2.0): the plant as it is drawn (the equipment, the lines, the rack, the insulation, the plant model, the
##   structures and the site, and its props when with_surroundings is on), each item and line a node named by its tag that carries, as glTF "extras",
##   its tag, its kind and the values of its card.
## - IFC 4 (IFC4 ReferenceView, STEP text): each item and line an IFC element of its kind (IfcPump, IfcCompressor,
##   IfcHeatExchanger, IfcTank, IfcValve, IfcPipeSegment, else IfcBuildingElementProxy) with its triangles in metres in
##   the plant's frame (x east, y north, z up), its colours, and a property set "DWSIM" with the values of its card; the
##   rack, the structures and the buildings of the site come as proxies.
## - A web page: one HTML file with the GLB inside and a small viewer of its own (web/viewer.html) that turns, pans and
##   zooms the plant and shows the card of the clicked item, in any browser, without DWSIM and without the network.

const VIEWER := "res://web/viewer.html"

var main: Node3D
## The text of the last export's problem, or "".
var last_error := ""
## Whether the GLB and the web page also carry the props round the plant (trees, vehicles, people); they make the
## files several times larger, so they stay out unless asked for.
var with_surroundings := false


func _init(owner_main: Node3D) -> void:
	main = owner_main


## Writes the plant to a file; the extension picks the format (.glb, .ifc, .html). Returns "" or what went wrong.
func export_to(path: String) -> String:
	last_error = ""
	var ext := path.get_extension().to_lower()
	match ext:
		"glb":
			last_error = _write_glb(path)
		"ifc":
			last_error = _write_ifc(path)
		"html", "htm":
			last_error = _write_html(path)
		_:
			last_error = tr("The plant exports to .glb, .ifc or .html files.")
	return last_error


# --- what goes out ----------------------------------------------------------------------------------------

## The items and lines of the plant that are drawn: [{id, node, data}].
func _objects() -> Array:
	var list := []
	for id in main.entries.keys():
		var e: Dictionary = main.entries[id]
		var node = e.get("node")
		if node == null or not is_instance_valid(node) or not (node as Node3D).is_visible_in_tree():
			continue
		var d: Dictionary = e.get("data", {})
		if d.has("site"):
			continue
		list.append({"id": str(id), "node": node, "data": d})
	return list


## The scenery that goes out with the items: the rack, the insulation, the plant model, the access structures and
## the site (with its props when they are asked for, in the GLB and the web page).
func _scenery(with_props: bool) -> Array:
	var list := []
	var roots := [["Pipe rack", main.rack_root], ["Insulation", main.insulation_root], ["Plant model", main.plant_model],
		["Access", main.access_draw], ["Site", main.site_root]]
	if with_props:
		roots.append(["Props", main.props])
	for r in roots:
		if r[1] != null and is_instance_valid(r[1]) and (r[1] as Node3D).visible:
			list.append(r)
	return list


## The values the card of an object shows, as text: {tag, kind, values: {name: value}}.
func _card(d: Dictionary) -> Dictionary:
	var values := {}
	var props = d.get("props", {})
	if props is Dictionary:
		for k in props.keys():
			values[main.prop_label(str(k))] = main.prop_value(str(props[k]))
	return {"tag": str(d.get("tag", "")), "kind": tr(str(d.get("desc", d.get("type", "")))), "values": values}


# --- GLB --------------------------------------------------------------------------------------------------

## A copy of the plant for the glTF writer: the objects and the scenery under one root, at their places, without
## the labels, the lights, the particles, the sounds and the transparent overlays.
func _export_tree() -> Node3D:
	var root := Node3D.new()
	root.name = _safe(str(main.scene_name)) if str(main.scene_name) != "" else "Plant"
	var used := {}
	for o in _objects():
		var src: Node3D = o["node"]
		var dup := src.duplicate(0) as Node3D
		_strip(dup)
		dup.transform = src.global_transform
		var card := _card(o["data"])
		var name := _safe(card["tag"]) if card["tag"] != "" else "Object"
		while used.has(name):
			name += "_"
		used[name] = true
		dup.name = name
		dup.set_meta("dwsim", card)
		root.add_child(dup)
	for s in _scenery(with_surroundings):
		var src2: Node3D = s[1]
		var dup2 := src2.duplicate(0) as Node3D
		_strip(dup2)
		dup2.transform = src2.global_transform
		dup2.name = _safe(s[0])
		root.add_child(dup2)
	return root


## Takes out of a copy what glTF doesn't carry or what is only a mark of the window.
func _strip(n: Node) -> void:
	n.set_script(null)
	for c in n.get_children():
		if c is Label3D or c is Light3D or c is GPUParticles3D or c is CPUParticles3D or c is AudioStreamPlayer3D or c is Decal or c is Sprite3D or c is Camera3D:
			n.remove_child(c)
			c.free()
			continue
		if c is GeometryInstance3D:
			var g := c as GeometryInstance3D
			if g.material_override is StandardMaterial3D and (g.material_override as StandardMaterial3D).transparency != BaseMaterial3D.TRANSPARENCY_DISABLED:
				n.remove_child(c)
				c.free()
				continue
		_strip(c)


static func _safe(s: String) -> String:
	var out := ""
	for ch in s:
		out += ch if (ch.is_valid_identifier() or ch.is_valid_int() or ch in "-_.") else "_"
	return out if out != "" else "_"


class _Extras extends GLTFDocumentExtension:
	func _export_node(_state: GLTFState, _gltf_node: GLTFNode, json: Dictionary, node: Node) -> Error:
		if node != null and node.has_meta("dwsim"):
			json["extras"] = node.get_meta("dwsim")
		return OK


## The GLB of the plant, in memory.
func glb_bytes() -> PackedByteArray:
	var tree := _export_tree()
	var ext := _Extras.new()
	GLTFDocument.register_gltf_document_extension(ext, false)
	var doc := GLTFDocument.new()
	var state := GLTFState.new()
	var err := doc.append_from_scene(tree, state)
	var bytes := PackedByteArray()
	if err == OK:
		bytes = doc.generate_buffer(state)
	GLTFDocument.unregister_gltf_document_extension(ext)
	tree.free()
	return bytes


func _write_glb(path: String) -> String:
	var bytes := glb_bytes()
	if bytes.is_empty():
		return tr("The plant couldn't be written as glTF.")
	var f := FileAccess.open(path, FileAccess.WRITE)
	if f == null:
		return tr("The file %s can't be written.") % path
	f.store_buffer(bytes)
	f.close()
	return ""


# --- web page ---------------------------------------------------------------------------------------------

func _write_html(path: String) -> String:
	var template := FileAccess.get_file_as_string(VIEWER)
	if template == "":
		return tr("The viewer of the web page is missing from the window.")
	var bytes := glb_bytes()
	if bytes.is_empty():
		return tr("The plant couldn't be written as glTF.")
	var title := str(main.scene_name) if str(main.scene_name) != "" else "DWSIM plant"
	var html := template.replace("%%TITLE%%", _html_escape(title)).replace("%%GLB%%", Marshalls.raw_to_base64(bytes))
	html = html.replace("%%HINT%%", _html_escape(tr("Drag to turn, right-drag to move, wheel to zoom. Click an item for its values.")))
	html = html.replace("%%MADE%%", _html_escape(tr("Made with DWSIM")))
	var f := FileAccess.open(path, FileAccess.WRITE)
	if f == null:
		return tr("The file %s can't be written.") % path
	f.store_string(html)
	f.close()
	return ""


static func _html_escape(s: String) -> String:
	return s.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;").replace("\"", "&quot;")


# --- IFC 4 ------------------------------------------------------------------------------------------------

var _lines: PackedStringArray
var _next := 1


func _e(text: String) -> int:
	var n := _next
	_next += 1
	_lines.append("#%d=%s;" % [n, text])
	return n


## An IFC GlobalId: 128 random bits in the 22 characters of IFC's base 64.
static func _guid() -> String:
	const CH := "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz_$"
	var bytes := PackedByteArray()
	for i in 16:
		bytes.append(randi() % 256)
	var out := ""
	# 4 zero bits in front make 132 bits: 22 characters of 6 bits, the first one with the top 2 bits
	var bits := ""
	for b in bytes:
		for k in range(7, -1, -1):
			bits += "1" if (b >> k) & 1 else "0"
	bits = "0000" + bits
	for i in 22:
		var v := 0
		for k in 6:
			v = v * 2 + (1 if bits[i * 6 + k] == "1" else 0)
		out += CH[v]
	return out


## A STEP string: quotes doubled, and the characters beyond ASCII as \X2\hhhh\X0\.
static func _s(text: String) -> String:
	var out := "'"
	for ch in text:
		var c := ch.unicode_at(0)
		if ch == "'":
			out += "''"
		elif ch == "\\":
			out += "\\\\"
		elif c < 32:
			out += " "
		elif c < 127:
			out += ch
		else:
			out += "\\X2\\%04X\\X0\\" % c
	return out + "'"


static func _f(v: float) -> String:
	var t := String.num(v, 4)
	return t if "." in t or "e" in t else t + "."


## The IFC entity of a kind of object, and its predefined type.
static func _ifc_class(d: Dictionary) -> Array:
	var t := str(d.get("type", ""))
	if d.has("from") or d.has("od"):
		return ["IFCPIPESEGMENT", ".RIGIDSEGMENT."]
	match t:
		"Pump": return ["IFCPUMP", ".NOTDEFINED."]
		"Compressor", "Expander": return ["IFCCOMPRESSOR", ".NOTDEFINED."]
		"HeatExchanger": return ["IFCHEATEXCHANGER", ".SHELLANDTUBE."]
		"Heater", "Cooler", "AirCooler2": return ["IFCHEATEXCHANGER", ".NOTDEFINED."]
		"Tank": return ["IFCTANK", ".STORAGE."]
		"Vessel", "Separator": return ["IFCTANK", ".VESSEL."]
		"Valve": return ["IFCVALVE", ".NOTDEFINED."]
	if t.begins_with("RCT_") or t.ends_with("Column"):
		return ["IFCTANK", ".USERDEFINED."]
	return ["IFCBUILDINGELEMENTPROXY", ".NOTDEFINED."]


## The triangles of the meshes under a node, by colour: {Color: [PackedVector3Array of the plant's frame, m]}.
func _triangles(root: Node3D) -> Dictionary:
	var by := {}
	var meshes := root.find_children("*", "MeshInstance3D", true, false)
	if root is MeshInstance3D:
		meshes.append(root)
	for n in meshes:
		var mi := n as MeshInstance3D
		if not mi.is_visible_in_tree() or mi.mesh == null:
			continue
		var xf := mi.global_transform
		for s in mi.mesh.get_surface_count():
			var mat = mi.material_override if mi.material_override != null else mi.get_surface_override_material(s)
			if mat == null:
				mat = mi.mesh.surface_get_material(s)
			if mat is StandardMaterial3D and (mat as StandardMaterial3D).transparency != BaseMaterial3D.TRANSPARENCY_DISABLED:
				continue
			# lines (an ImmediateMesh, or an ArrayMesh of lines) have no faces
			if mi.mesh is ImmediateMesh:
				continue
			if mi.mesh is ArrayMesh and (mi.mesh as ArrayMesh).surface_get_primitive_type(s) != Mesh.PRIMITIVE_TRIANGLES:
				continue
			var col := Color(0.7, 0.7, 0.72)
			if mat is StandardMaterial3D:
				col = (mat as StandardMaterial3D).albedo_color
			col = Color(snappedf(col.r, 0.02), snappedf(col.g, 0.02), snappedf(col.b, 0.02))
			var arrays := mi.mesh.surface_get_arrays(s)
			var verts: PackedVector3Array = arrays[Mesh.ARRAY_VERTEX]
			var idx = arrays[Mesh.ARRAY_INDEX]
			var tri := by.get(col, PackedVector3Array()) as PackedVector3Array
			if idx is PackedInt32Array and (idx as PackedInt32Array).size() > 0:
				for i in (idx as PackedInt32Array):
					var p: Vector3 = xf * verts[i]
					tri.append(Vector3(p.x, -p.z, p.y))
			else:
				for v in verts:
					var p2: Vector3 = xf * v
					tri.append(Vector3(p2.x, -p2.z, p2.y))
			by[col] = tri
	return by


## The face sets of an element's triangles, styled by colour. Returns the ids of the styled items.
func _face_sets(by: Dictionary, context: int) -> Array:
	var items := []
	for col in by.keys():
		var tri: PackedVector3Array = by[col]
		if tri.size() < 3:
			continue
		# the vertices once each, rounded to the millimetre
		var index := {}
		var pts := PackedStringArray()
		var faces := PackedStringArray()
		var face := []
		for p in tri:
			var key := Vector3i(roundi(p.x * 1000.0), roundi(p.y * 1000.0), roundi(p.z * 1000.0))
			var k: int
			if index.has(key):
				k = index[key]
			else:
				k = pts.size() + 1
				index[key] = k
				pts.append("(%s,%s,%s)" % [_f(key.x / 1000.0), _f(key.y / 1000.0), _f(key.z / 1000.0)])
			face.append(k)
			if face.size() == 3:
				if face[0] != face[1] and face[1] != face[2] and face[0] != face[2]:
					faces.append("(%d,%d,%d)" % face)
				face = []
		if faces.is_empty():
			continue
		var list := _e("IFCCARTESIANPOINTLIST3D((%s))" % ",".join(pts))
		var fs := _e("IFCTRIANGULATEDFACESET(#%d,$,.F.,(%s),$)" % [list, ",".join(faces)])
		var rgb := _e("IFCCOLOURRGB($,%s,%s,%s)" % [_f((col as Color).r), _f((col as Color).g), _f((col as Color).b)])
		var shading := _e("IFCSURFACESTYLESHADING(#%d,0.)" % rgb)
		var style := _e("IFCSURFACESTYLE($,.BOTH.,(#%d))" % shading)
		_e("IFCSTYLEDITEM(#%d,(#%d),$)" % [fs, style])
		items.append(fs)
	return items


func _write_ifc(path: String) -> String:
	_lines = PackedStringArray()
	_next = 1
	var name := str(main.scene_name) if str(main.scene_name) != "" else "DWSIM plant"
	var origin := _e("IFCCARTESIANPOINT((0.,0.,0.))")
	var zdir := _e("IFCDIRECTION((0.,0.,1.))")
	var xdir := _e("IFCDIRECTION((1.,0.,0.))")
	var axes := _e("IFCAXIS2PLACEMENT3D(#%d,#%d,#%d)" % [origin, zdir, xdir])
	var context := _e("IFCGEOMETRICREPRESENTATIONCONTEXT($,'Model',3,1.E-05,#%d,$)" % axes)
	var body := _e("IFCGEOMETRICREPRESENTATIONSUBCONTEXT('Body','Model',*,*,*,*,#%d,$,.MODEL_VIEW.,$)" % context)
	var metre := _e("IFCSIUNIT(*,.LENGTHUNIT.,$,.METRE.)")
	var units := _e("IFCUNITASSIGNMENT((#%d))" % metre)
	var project := _e("IFCPROJECT(%s,$,%s,$,$,$,$,(#%d),#%d)" % [_s(_guid()), _s(name), context, units])
	var site_place := _e("IFCLOCALPLACEMENT($,#%d)" % axes)
	var site := _e("IFCSITE(%s,$,%s,$,$,#%d,$,$,.ELEMENT.,$,$,$,$,$)" % [_s(_guid()), _s(tr("Site")), site_place])
	_e("IFCRELAGGREGATES(%s,$,$,$,#%d,(#%d))" % [_s(_guid()), project, site])
	var elements := []
	var place := _e("IFCLOCALPLACEMENT(#%d,#%d)" % [site_place, axes])
	for o in _objects():
		var d: Dictionary = o["data"]
		var items := _face_sets(_triangles(o["node"]), body)
		if items.is_empty():
			continue
		var rep := _e("IFCSHAPEREPRESENTATION(#%d,'Body','Tessellation',(%s))" % [body, ",".join(PackedStringArray(items.map(func(i): return "#%d" % i)))])
		var pds := _e("IFCPRODUCTDEFINITIONSHAPE($,$,(#%d))" % rep)
		var card := _card(d)
		var cls := _ifc_class(d)
		var el := _e("%s(%s,$,%s,%s,%s,#%d,#%d,%s,%s)" % [cls[0], _s(_guid()), _s(card["tag"]), _s(card["kind"]),
			_s(str(d.get("type", ""))), place, pds, _s(card["tag"]), cls[1]])
		elements.append(el)
		# the values of the card as the property set "DWSIM"
		var props := [_e("IFCPROPERTYSINGLEVALUE('Tag',$,IFCLABEL(%s),$)" % _s(card["tag"])),
			_e("IFCPROPERTYSINGLEVALUE('Kind',$,IFCLABEL(%s),$)" % _s(card["kind"]))]
		var values: Dictionary = card["values"]
		for k in values.keys():
			props.append(_e("IFCPROPERTYSINGLEVALUE(%s,$,IFCLABEL(%s),$)" % [_s(str(k)), _s(str(values[k]))]))
		var pset := _e("IFCPROPERTYSET(%s,$,'DWSIM',$,(%s))" % [_s(_guid()), ",".join(PackedStringArray(props.map(func(i): return "#%d" % i)))])
		_e("IFCRELDEFINESBYPROPERTIES(%s,$,$,$,(#%d),#%d)" % [_s(_guid()), el, pset])
	for s in _scenery(false):
		var items2 := _face_sets(_triangles(s[1]), body)
		if items2.is_empty():
			continue
		var rep2 := _e("IFCSHAPEREPRESENTATION(#%d,'Body','Tessellation',(%s))" % [body, ",".join(PackedStringArray(items2.map(func(i): return "#%d" % i)))])
		var pds2 := _e("IFCPRODUCTDEFINITIONSHAPE($,$,(#%d))" % rep2)
		elements.append(_e("IFCBUILDINGELEMENTPROXY(%s,$,%s,$,$,#%d,#%d,$,.NOTDEFINED.)" % [_s(_guid()), _s(tr(s[0])), place, pds2]))
	if elements.is_empty():
		return tr("The plant doesn't have anything drawn to export.")
	_e("IFCRELCONTAINEDINSPATIALSTRUCTURE(%s,$,$,$,(%s),#%d)" % [_s(_guid()), ",".join(PackedStringArray(elements.map(func(i): return "#%d" % i))), site])
	var stamp := Time.get_datetime_string_from_system(false, false)
	var head := PackedStringArray([
		"ISO-10303-21;",
		"HEADER;",
		"FILE_DESCRIPTION(('ViewDefinition [ReferenceView_V1.2]'),'2;1');",
		"FILE_NAME(%s,%s,(''),(''),'DWSIM 3D','DWSIM 3D','');" % [_s(path.get_file()), _s(stamp)],
		"FILE_SCHEMA(('IFC4'));",
		"ENDSEC;",
		"DATA;"])
	var f := FileAccess.open(path, FileAccess.WRITE)
	if f == null:
		return tr("The file %s can't be written.") % path
	f.store_string("\n".join(head) + "\n" + "\n".join(_lines) + "\nENDSEC;\nEND-ISO-10303-21;\n")
	f.close()
	return ""
