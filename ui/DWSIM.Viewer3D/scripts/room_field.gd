## The field seen from the control room. The field operator of the field station walks in the plant of
## every other window (room.field: where DWSIM heard the operator stands), with the name over the
## head, so that the windows and the security cameras show where the operator is. The radio of the
## desks keeps the messages between the board and the field (room.radio); sitting at a desk, the
## operator reads them in the radio panel and speaks to the field from there (T or a click on the
## panel), and a call from the field turns a security camera to the field operator.
extends Node

## How fast the field operator walks to the last place DWSIM heard of, m/s.
const SPEED := 1.6
## How long a camera follows the field operator after a call, s.
const FOLLOW_FOR := 60.0
## The ready phrases of the board, in English: the training session keeps them in English in its
## journal and the field hears them in its language.
const PHRASES := ["Go to the area and report.", "Open the bypass slowly.", "Close the valve.", "Read the gauge and report.",
	"Hold your position.", "Report when done.", "Copy.", "Say again, please."]

var main: Node
var keeper: Node

## The field operator in the plant, or null before DWSIM said where one is.
var person: Node3D
var who := ""
var _tag: Label3D
var _target := Vector3.INF
var _moving := false
## How many times DWSIM said where the field operator stands (for the checks).
var positions := 0

## The radio messages, oldest first: {who, text, from}.
var messages: Array = []
## What this window said on the radio (for the checks).
var sent: Array = []
var _panel: PanelContainer
var _log: Label
var _edit: LineEdit
var _phrases: OptionButton
var _squelch: AudioStreamPlayer


func _init(owner_main: Node, owner_keeper: Node) -> void:
	main = owner_main
	keeper = owner_keeper


# --- the field operator in the plant --------------------------------------------------------------

func on_field(m: Dictionary) -> void:
	positions += 1
	who = str(m.get("who", ""))
	var at := Vector3(float(m.get("x", 0.0)) / 1000.0, float(m.get("z", 0.0)) / 1000.0, -float(m.get("y", 0.0)) / 1000.0)
	if person == null or not is_instance_valid(person):
		var rng := RandomNumberGenerator.new()
		rng.seed = 77
		person = PlantPeople.make("character-male-b", rng, "operator")
		if person == null:
			return
		person.name = "field_operator"
		main.add_child(person)
		person.global_position = at
		_tag = Label3D.new()
		_tag.billboard = BaseMaterial3D.BILLBOARD_ENABLED
		_tag.font_size = 44
		_tag.pixel_size = 0.005
		_tag.outline_size = 10
		_tag.outline_modulate = Color(0.05, 0.1, 0.2)
		_tag.position = Vector3(0, 2.05, 0)
		_tag.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
		# the labels of the window stay out of the pictures of the security cameras
		_tag.add_to_group("screen_label")
		person.add_child(_tag)
	_tag.text = who
	_target = at


func _process(delta: float) -> void:
	if person == null or not is_instance_valid(person) or _target == Vector3.INF:
		return
	var to := _target - person.global_position
	var flat := Vector3(to.x, 0, to.z)
	if flat.length() > 0.08:
		var step := minf(flat.length(), SPEED * delta)
		person.global_position += flat.normalized() * step
		person.global_position.y = _target.y
		person.rotation.y = atan2(flat.x, flat.z)
		if not _moving:
			_moving = true
			PlantPeople.play(person, "walk")
	elif _moving:
		_moving = false
		person.global_position = _target
		PlantPeople.play(person, "idle")
	if _panel != null:
		_panel.visible = keeper.seated() and keeper.screens.focused == "" and (keeper.room_state.has("alarms") or not messages.is_empty())


# --- the radio of the desks -----------------------------------------------------------------------

func build_ui(parent: Node) -> void:
	_panel = PanelContainer.new()
	_panel.name = "room_radio"
	_panel.add_theme_stylebox_override("panel", main._panel_style(0.94))
	_panel.visible = false
	var v := VBoxContainer.new()
	v.custom_minimum_size = Vector2(360, 0)
	_panel.add_child(v)
	var title := Label.new()
	title.text = "Radio"
	title.add_theme_font_size_override("font_size", 14)
	title.add_theme_color_override("font_color", Color(0.11, 0.15, 0.2))
	v.add_child(title)
	_log = Label.new()
	_log.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	_log.custom_minimum_size = Vector2(340, 0)
	_log.add_theme_font_size_override("font_size", 12)
	_log.add_theme_color_override("font_color", Color(0.2, 0.24, 0.3))
	_log.auto_translate_mode = Node.AUTO_TRANSLATE_MODE_DISABLED
	_log.text = "The field hasn't called yet."
	v.add_child(_log)
	var row := HBoxContainer.new()
	v.add_child(row)
	_edit = LineEdit.new()
	_edit.placeholder_text = "Message to the field"
	_edit.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_edit.text_submitted.connect(func(t): _send_typed())
	row.add_child(_edit)
	var send := Button.new()
	send.text = "Send"
	send.focus_mode = Control.FOCUS_NONE
	send.pressed.connect(_send_typed)
	row.add_child(send)
	_phrases = OptionButton.new()
	_phrases.add_item(tr("Ready phrases"))
	for p in _shown_phrases():
		_phrases.add_item(p)
	_phrases.focus_mode = Control.FOCUS_NONE
	_phrases.item_selected.connect(func(i):
		if i > 0:
			say(PHRASES[i - 1])
		_phrases.select(0))
	v.add_child(_phrases)
	parent.add_child(_panel)
	# at the top left, under the title of the window, clear of the hints and of the monitor up close
	_panel.position = Vector2(24, 64)


## The ready phrases in the language of the window, in the order of PHRASES.
func _shown_phrases() -> Array:
	return [tr("Go to the area and report."), tr("Open the bypass slowly."), tr("Close the valve."), tr("Read the gauge and report."),
		tr("Hold your position."), tr("Report when done."), tr("Copy."), tr("Say again, please.")]


## T at a desk: the radio's text field takes the keys.
func focus_radio() -> void:
	if _panel != null and _panel.visible:
		_edit.grab_focus()


## Whether a point of the window is on the radio panel (its clicks are its own).
func under(at: Vector2) -> bool:
	return _panel != null and _panel.visible and _panel.get_global_rect().has_point(at)


func _send_typed() -> void:
	var t := _edit.text.strip_edges()
	if t == "":
		return
	say(t)
	_edit.text = ""
	_edit.release_focus()


## Speaks to the field from the desk this window sits at (DWSIM names the desk in the journal).
func say(text: String) -> void:
	var m := {"type": "room.request", "action": "radio", "text": text, "desk": keeper.own_seat}
	sent.append(m)
	if main.link != null:
		main.link.send(m)


func on_radio(m: Dictionary) -> void:
	var from := str(m.get("from", ""))
	messages.append({"who": str(m.get("who", "")), "text": str(m.get("text", "")), "from": from})
	if messages.size() > 30:
		messages = messages.slice(messages.size() - 30)
	var lines := []
	for x in messages.slice(maxi(0, messages.size() - 6)):
		lines.append("%s: %s" % [x["who"], x["text"]])
	if _log != null:
		_log.text = "\n".join(lines)
	_beep()
	# a call from the field: a camera of the wall turns to the field operator
	if from == "field" and person != null and is_instance_valid(person):
		keeper.cctv.follow(person, who, FOLLOW_FOR)


## The click of the radio when a message comes, while someone is in the room.
func _beep() -> void:
	if keeper.camera_in == null:
		return
	var env = main.surroundings
	var gain: float = env.volume if env != null and env.sound_on else 0.0
	if gain <= 0.01:
		return
	if _squelch == null:
		var rate := 22050
		var s := PackedFloat32Array()
		s.resize(int(rate * 0.18))
		var rng := RandomNumberGenerator.new()
		for i in s.size():
			var t := float(i) / rate
			s[i] = 0.25 * (rng.randf() * 2.0 - 1.0) * exp(-t * 18.0) + 0.2 * sin(TAU * 1400.0 * t) * exp(-t * 30.0)
		_squelch = AudioStreamPlayer.new()
		_squelch.stream = PlantLife._wav(s, rate)
		add_child(_squelch)
	_squelch.volume_db = -14.0 + linear_to_db(gain)
	_squelch.play()
