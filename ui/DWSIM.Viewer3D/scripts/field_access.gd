## The platforms, ladders and stairways of the plant for the walking person (field_mode.gd), from the
## "access" of the scene (DWSIM's PlantAccess: mm, Z up). A deck is a floor above grade: the ring round
## a tall vertical vessel or the deck at a valve. A stairway is a ramp the person walks up and down. A
## ladder takes E at its foot or at one of its landings: W climbs, S climbs down, and E steps off at a
## landing or at the foot. On a deck the handrail keeps the person on it, except where a stairway
## leaves it.
extends RefCounted

## How fast a person climbs a ladder, m/s (about a rung of 300 mm every 0.65 s).
const CLIMB := 0.45
## How far from the ladder a climber's body stands, m.
const OFF_LADDER := 0.35
## How near a ladder E takes it, m.
const LADDER_REACH := 0.8
## How far a step up or down onto a stairway or a deck may go, m.
const STEP := 0.45

## [{id, kind ("ring", "rect" or "poly"), c (centre at the top), top, inner, outer, sx, sz, poly (x, z corners of a "poly")}]
var decks: Array = []
## [{id, foot, top, out (horizontal unit vector to the climber), cage, landings (heights, lowest first), decks}]
var ladders: Array = []
## [{id, deck, foot, head, width, run, dir (horizontal unit vector from the head to the foot)}]
var stairs: Array = []
## The items whose rings people walk round: their shell only stands in the way (id -> {c, r}).
var shells := {}
var _key := ""


## The access of a scene (scene["access"], or null).
func set_access(a) -> void:
	var key := JSON.stringify(a)
	if key == _key:
		return
	_key = key
	decks.clear()
	ladders.clear()
	stairs.clear()
	shells.clear()
	if not (a is Dictionary):
		return
	var by_id := {}
	for d in a.get("decks", []):
		var c := _v(d.get("c", [0, 0, 0]))
		var deck := {"id": str(d.get("id", "")), "item": str(d.get("item", "")), "kind": str(d.get("kind", "rect")), "c": c, "top": c.y,
			"inner": float(d.get("inner", 0)) / 1000.0, "outer": float(d.get("outer", 0)) / 1000.0,
			"sx": float(d.get("sx", 0)) / 1000.0, "sz": float(d.get("sy", 0)) / 1000.0}
		if deck["kind"] == "poly":
			var polys := []
			var all := [d.get("poly", [])]
			if d.get("more") is Array:
				all.append_array(d["more"])
			for raw in all:
				var poly := PackedVector2Array()
				for q in raw:
					poly.append(Vector2(float(q[0]) / 1000.0, -float(q[1]) / 1000.0))
				if poly.size() >= 3:
					polys.append(poly)
			if polys.is_empty():
				continue
			deck["poly"] = polys[0]
			deck["polys"] = polys
		decks.append(deck)
		by_id[deck["id"]] = deck
		if deck["kind"] == "ring":
			shells[deck["item"]] = {"c": c, "r": deck["inner"]}
	for l in a.get("ladders", []):
		var o: Array = l.get("out", [0, -1])
		var landings := []
		for id in l.get("decks", []):
			if by_id.has(str(id)):
				landings.append(float(by_id[str(id)]["top"]))
		landings.sort()
		ladders.append({"id": str(l.get("id", "")), "foot": _v(l.get("foot", [0, 0, 0])), "top": float(l.get("top", 0)) / 1000.0,
			"out": Vector3(float(o[0]), 0, -float(o[1])).normalized(), "cage": bool(l.get("cage", false)), "landings": landings,
			"decks": (l.get("decks", []) as Array).map(func(x): return str(x))})
	for s in a.get("stairs", []):
		var foot := _v(s.get("foot", [0, 0, 0]))
		var head := _v(s.get("head", [0, 0, 0]))
		var flat := Vector3(foot.x - head.x, 0, foot.z - head.z)
		stairs.append({"id": str(s.get("id", "")), "deck": str(s.get("deck", "")), "foot": foot, "head": head,
			"width": float(s.get("width", 800)) / 1000.0, "run": flat.length(), "dir": flat.normalized()})


## DWSIM's mm (x east, y north, z up) to the window's metres.
static func _v(a) -> Vector3:
	return Vector3(float(a[0]) / 1000.0, float(a[2]) / 1000.0, -float(a[1]) / 1000.0)


## Whether a point stands over a deck (its walkable part, a body's width in from its edges).
func on_deck(d: Dictionary, p: Vector3, margin := 0.25) -> bool:
	var c: Vector3 = d["c"]
	if d["kind"] == "ring":
		var r := Vector2(p.x - c.x, p.z - c.z).length()
		return r >= float(d["inner"]) + margin and r <= float(d["outer"]) - margin * 0.5
	if d["kind"] == "poly":
		var q := Vector2(p.x, p.z)
		for poly in d.get("polys", [d["poly"]]):
			if not Geometry2D.is_point_in_polygon(q, poly):
				continue
			if margin <= 0.0:
				return true
			var clear := true
			for i in (poly as PackedVector2Array).size():
				if Geometry2D.get_closest_point_to_segment(q, poly[i], poly[(i + 1) % poly.size()]).distance_to(q) < margin * 0.5:
					clear = false
					break
			if clear:
				return true
		return false
	return absf(p.x - c.x) <= float(d["sx"]) / 2.0 - margin * 0.5 and absf(p.z - c.z) <= float(d["sz"]) / 2.0 - margin * 0.5


## The height of a stairway under a point, when the point is on it; NAN otherwise.
func stair_at(s: Dictionary, p: Vector3) -> float:
	var head: Vector3 = s["head"]
	var dir: Vector3 = s["dir"]
	var rel := Vector3(p.x - head.x, 0, p.z - head.z)
	var u := rel.dot(dir)
	var side := rel.dot(Vector3(-dir.z, 0, dir.x))
	# the landing at the head reaches a little onto the deck, the foot a little past the last step
	if u < -0.3 or u > float(s["run"]) + 0.3 or absf(side) > float(s["width"]) / 2.0:
		return NAN
	var t := clampf(u / maxf(0.01, float(s["run"])), 0.0, 1.0)
	return lerpf(head.y, (s["foot"] as Vector3).y, t)


## The floor under a point for a person whose feet are at a height: the highest deck or stairway the
## feet can step onto, else the ground the caller gives.
func floor_for(p: Vector3, feet: float, ground: float) -> float:
	var best := ground
	for d in decks:
		var top := float(d["top"])
		# the whole deck holds the feet (may_step keeps them off its edge)
		if top > best and top <= feet + STEP and top >= feet - STEP and on_deck(d, p, 0.0):
			best = top
	for s in stairs:
		var h := stair_at(s, p)
		if not is_nan(h) and absf(h - feet) <= STEP and h > best - STEP:
			best = h
	return best


## The deck the feet stand on at a point, or {}.
func deck_under(p: Vector3, feet: float) -> Dictionary:
	for d in decks:
		if absf(float(d["top"]) - feet) < 0.05 and on_deck(d, p, 0.0):
			return d
	return {}


## Whether a step from a point to another on a deck stays on it: the handrail stops the person at the
## edge, except onto a stairway that leaves the deck.
func may_step(from: Vector3, to: Vector3, feet: float) -> bool:
	var d := deck_under(from, feet)
	if d.is_empty():
		return true
	if on_deck(d, to, 0.0):
		return true
	for s in stairs:
		if str(s["deck"]) == str(d["id"]) and not is_nan(stair_at(s, to)):
			return true
	return false


## The ladder E takes here (at its foot from the ground, or at a landing from a deck), or {}.
func ladder_near(p: Vector3, feet: float) -> Dictionary:
	for l in ladders:
		var at: Vector3 = (l["foot"] as Vector3) + (l["out"] as Vector3) * OFF_LADDER
		if Vector2(p.x - at.x, p.z - at.z).length() > LADDER_REACH:
			continue
		if absf(feet - (l["foot"] as Vector3).y) < 0.3:
			return l
		for h in l["landings"]:
			if absf(feet - float(h)) < 0.1:
				return l
	return {}


## Where a climber stands on a ladder at a height (its body, at the feet).
static func climber_at(l: Dictionary, y: float) -> Vector3:
	var f: Vector3 = (l["foot"] as Vector3) + (l["out"] as Vector3) * OFF_LADDER
	return Vector3(f.x, y, f.z)


## Where a climber steps off a ladder at a height: onto the deck of that landing, or to the ground at its foot.
func step_off(l: Dictionary, y: float) -> Vector3:
	var foot: Vector3 = l["foot"]
	var out: Vector3 = l["out"]
	if absf(y - foot.y) < 0.1:
		# a ladder that starts on a deck (the ring of a vessel): the climber steps off where it stands, on that deck
		if foot.y > 0.3:
			var here := climber_at(l, foot.y)
			if not deck_under(here, foot.y).is_empty():
				return here
		return Vector3(foot.x, foot.y, foot.z) + out * 0.8
	for id in l["decks"]:
		for d in decks:
			if str(d["id"]) != id or absf(float(d["top"]) - y) > 0.1:
				continue
			# a ring: the climber already stands over it; a deck at a valve: one step in from its edge
			var at := climber_at(l, y)
			if on_deck(d, at):
				return at
			return Vector3(foot.x, y, foot.z) - out * 0.5
	return climber_at(l, y)


## The landing a climb crosses between two heights (the first one), or NAN.
static func landing_between(l: Dictionary, y0: float, y1: float) -> float:
	for h in l["landings"]:
		var hh := float(h)
		if (y0 < hh and y1 >= hh) or (y0 > hh and y1 <= hh):
			return hh
	return NAN
