# DWSIM 3D

DWSIM 3D is the 3D view of a flowsheet: a Godot 4.7 program (GDScript) that DWSIM starts from
**CAD Tools > 3D Designer/Viewer**. DWSIM builds the scene from the plant model of the SolidCraft
extension (equipment sized from the simulation, routed lines, pipe rack) and sends it over a local
connection; the window draws it and sends the user's edits back. The DWSIM side lives in
`extensions/DWSIM.Extensions.SolidCraft/Viewer3D` (protocol in `SceneProtocol.cs`).

## Running it while working on it

Point DWSIM at this folder and at a Godot 4.7 editor, and the menu command runs the project in the
editor instead of an exported build:

```
DWSIM_VIEWER3D=<this folder>
DWSIM_GODOT=<path to Godot_v4.7.2-stable_win64.exe>
```

`DWSIM_VIEWER3D` may also point at an exported executable. Without DWSIM, the window draws a saved
scene, and with a capture folder it saves pictures of the views and quits:

```
godot --path . -- --dwsim-scene=scene.json --capture-dir=out --views=IsoSE,Plan --size=1400x900
```

## Exporting

`export.sh <godot> <out> [rid ...]` exports the window into `<out>/<rid>/viewer3d`, the folder
DWSIM looks in next to its own executable (macOS: `DWSIM.app/Contents/Helpers`). It needs the
export templates of the same Godot version. The release workflows run it once and copy the result
into every package.

The release templates are built from the Godot source with `templates/custom.py`: it leaves out
the parts the window does not use (physics, navigation, XR, networking, video, Direct3D 12 and
the runtime glTF and texture compressors) and optimizes the binary for size with full link-time
optimization. The workflow `viewer3d-templates.yml`, run by hand when Godot or the profile
changes, builds them for every platform and publishes them on the release
`viewer3d-templates-<godot version>`; `templates/install.sh` then puts them over the official
templates before the export, and it keeps the official ones if that release cannot be reached.
With them, the Windows x64 build is about 65 MB (about 22 MB of that is textures, models and
sounds), against 126 MB with the official template. The profile keeps the 3D physics (field mode),
glTF and FBX (model import, the user's own objects), noise (hazards) and mbedtls (the TLS link),
and leaves the deprecated API out, so an export that starts without script errors is the check
that the scripts use only what the templates have. Windows
runs on Vulkan, and the OpenGL 3 renderer is still the fallback everywhere.

To build a template locally, check out the Godot tag, copy `custom.py` next to `SConstruct` and
run, for example, `scons platform=windows target=template_release arch=x86_64 profile=custom.py
d3d12=no accesskit=no` (the platform defaults override those two in the profile). On Linux, use
Godot's buildroot toolchain `godot-2023.08.x-4`, so the template needs glibc 2.28 like the
official one.

## Bars and panels

A column of icons runs down the left edge and a row of icons along the bottom, and they meet at a
button in the bottom left corner that hides and shows both. The column opens the menus of what goes
in the scene or shows on it: Equipment, Site, Layers and Surroundings. The row holds the edit lock,
the Selection and View menus, the walk, the flyby, following a person, the chat, the round of the
digital twin (when it has one), the count of the labels hidden for lack of room (when there are
any), a button that folds every panel, the search (Ctrl+K) and the help of the keys (F1). A
row of a menu does what its key does, a switch stays in its menu so that the next one can change
too, and Esc or a click on the scene closes the menu. The icons are Tabler Icons (MIT).

The Equipment and Site menus work as the build menus of SimCity 4. Each lists its categories, and
when you click a category, a panel of tiles opens beside the menu at the line of that row, with a
picture and the name of each object (and its cost, on the site). When you pick a tile, the menus
close, so that the next click goes to the ground, and a strip at the bottom of the window says what
the tool in hand does until you put it down with Esc or the right button. P opens and closes the
Equipment menu, and U the Site menu.

Ctrl+K, or the magnifier in the bottom row, opens a search box at the top of the window. It finds
every command of the menus (with its menu and its key), the categories and the objects of the
Equipment menu, and the objects of the plant by their tags. When the box is empty, it lists the
menus. The arrows move the lit row, Enter runs it and a click runs any row. If you choose a
category, the Equipment menu opens on it; if you choose an object of the palette, it goes into
your hand as its tile would put it; and if you choose a tag, the window selects that object and
centres it. While the layout is locked, the commands that edit carry "(edit mode)" and only say
how to unlock it. Esc clears the search and then closes the box, and a click outside closes it too.

The title strip at the top left shows the name of the simulation, its counts, the mode and the
assistant on one line. The panels stand in regions that `dock.gd` lays out on every frame: the
properties of the selection and the tools of the point cloud down the right edge, the settings in
the column beside the icons, the strip of the tool in hand, the rounds log and the trends at the
bottom centre, and the banner of the digital twin beside the title strip. The banner shows one line
with the source, the plant time and how far the model is off; its arrow opens the state, the
reconciliation and the optimum, and it turns red while the reconciliation suspects a transmitter.

## Look and language

The colours, the font sizes and the styles of the panels, the fields, the buttons, the buttons of
the bars ("BarButton") and the rows of the menus ("MenuRow") live in `scripts/ui_theme.gd`. A
control takes a look by its `theme_type_variation`, so when you change the theme there, every panel
changes with it. The plain buttons of the panels show an icon beside their text: `BUTTON_ICONS`
maps the English text of a button to a Tabler icon in `assets/icons`, and the window puts it on
the button when the button appears and again when its text changes (Start and Stop of one button).

The window speaks the language of DWSIM. DWSIM passes its culture with `--lang=pt-BR`, and
The catalogs of the window live with the other ones of DWSIM, in `locales/<language>/viewer3d.po` of
DWSIMCore, so that the same merge, check and glossary cover them. The builds of DWSIM copy them next
to the program, and DWSIM passes that folder with `--locales=<folder>` and its language with
`--lang=<code>`. `scripts/locales.gd` loads the `viewer3d.po` of each language folder (and a `.po`
put in `res://locales`, if any) and picks the one of that language (or of its base language), and
English when it does not have one. When the window runs from the sources without `--locales`, it
reads the catalogs of the repository. The English text is the key, so the code keeps writing
English: Godot translates the texts of the controls and of the 3D labels when it draws them, and a
text that the code puts together from parts goes through `tr()`. Names that come from DWSIM (the
equipment, the properties) stay as DWSIM sends them.

When the code gains a text, run `python tools/make_pot.py`, which writes
`locales/templates/viewer3d.pot` of DWSIMCore with every text of the window, and then bring the
catalogs up to date and check them from the root of DWSIMCore:

    dotnet run --project tools/DWSIM.L10n -- merge --config locales/l10n.json --domain viewer3d
    dotnet run --project tools/DWSIM.L10n -- check --config locales/l10n.json --domain viewer3d

To add a language, run the merge with `--language <code>`, which writes `locales/<code>/viewer3d.po`,
and fill in the `msgstr` lines. Run the window with `--lang=<code>` to see it in that language
without DWSIM.

## Controls

With the mouse over an item or a line, the window tints it, draws a box at its limits (seen
through the other items too) and shows its tag and size (width x depth x height). Left click selects (Ctrl adds), a double click opens the item's editor, Shift+F frames it, right drag turns the view, middle
drag (or Shift + right drag) moves the view, and the wheel zooms. Keys 1 to 4 are the isometric views,
5 is the plan, 6 and 7 the front and right side, Q and E turn the view by 90 degrees, F fits the
plant, I, R and G show or hide the insulation, pipe rack and grid, and F1 opens the help of the keys.
Only the selected items show their tags, so that the tags do not crowd the plant; L (or All labels
in the panel, which the window keeps between runs) shows the tags of every item, and
`--all-labels` does the same for one run (pictures).

When labels would cover each other or a panel, the window moves them aside: a tag steps up and a
value steps down, by its own height, up to three times. If a label still doesn't find room, it fades
out, and a button with a count appears in the bottom row. Its menu lists the hidden labels, and when
you click one, the window selects that object and centres it (or zooms in where the label stands),
so that its label shows. The labels of the selection claim their room first, then the equipment's,
then the rest, and the values last. This covers the tags, the values (V), the labels of the digital
twin and of the flare study, and what the people say. While you walk the plant (F2), the labels hide
behind walls and equipment. On the digital twin, each coloured halo carries an icon that says what
its colour says: a triangle for an alarm, a circle with an exclamation mark for a warning, a check for a reading
in range, a question mark for a missing reading and an arrow for a move of the what-if or the optimum.

## Editing the layout

The window opens in simulation mode, where the layout is locked: a drag on an item moves the view
as a drag on the ground does, the categories of the Equipment and Site menus wait for edit mode,
the Place panel stays hidden, and the keys that move, build or delete only show a message. F3, the lock of the bottom row or
the mode button of the title strip switches to edit mode and back. A field station and a screen of the control room stay in
simulation mode. Everything below works in edit mode.

Dragging an item moves it over the ground on a 0.5 m grid (Alt drags freely), the arrow keys nudge
the selection 0.5 m (Shift: 0.1 m) along the plot plan axis closest to the screen direction,
Page Up and Page Down raise and lower it, T and Shift+T turn it by a quarter turn, and the Place
panel takes exact coordinates and lines several items up. Each change goes to DWSIM as one `place`
command and lands in the flowsheet's layout, the one the SolidCraft model reads. Ctrl+Z and Ctrl+Y
undo and redo the changes made in the window, in a history that DWSIM keeps apart from the 2D one.

The unit operations only give an item its first, approximate size. When an item is placed in the
window for the first time, DWSIM keeps its size with the simulation (`size` command, flowsheet extra
property `SolidCraftSizes`), so that later solves do not resize it. The Size rows of the Place panel
(diameter and height for a vertical vessel, diameter and length for a horizontal one, length, width
and height for the rest) stretch the item to the real equipment, and Size from flowsheet takes the
size the unit operation gives now. The sizes do not flow back to the flowsheet, except when the
unit operation was added in the window: a vessel then takes the diameter and length given there as
its own dimensions, and a tank takes the volume.

## Building the flowsheet

The Equipment menu (P) is the palette. Its categories are the groups of the catalog DWSIM sends:
the built-in equipment that has a body in the plant model, with the icons and descriptions of the
2D palette, and the unit operations of the extensions, which join the group the 2D palette files
them under (Exchangers, Reactors, Solids, Clean energy and so on). A category opens its tiles beside
the menu. The search box at the top of the menu shows the tiles of every group whose name, group or
description has every word typed, and Enter adds the entry when only one is left. A click on a tile
and then on the ground adds it there (Shift keeps the tool for more),
and the 2D drawing gets the new icon next to the others. The Connect tool (C) shows the nozzles of
every item, green for outlets, blue for inlets and grey for the ones in use: a click on a nozzle and
then on a nozzle of another item joins them with a new material stream, and a click on the ground
instead makes a feed (on an inlet) or a product (on an outlet). Delete removes the selection, and
the Tag field of the Place panel renames an item. Ctrl+Z takes back these changes too, one by one.
The palette also lists the logical blocks (adjust, specification, recycle, energy recycle, PID
controller). The plant model draws a unit operation of an extension as a block of its size. Energy nozzles are orange: joining an energy outlet (an
energy connector, or an outlet of the energy kind) to an energy inlet makes an energy stream, and
DWSIM's own rules decide which units give or take energy.

In the plant, a logical block is a spinning sphere with two rings, floating 3 m up on a thin pole;
a controller is a giant old computer on the ground, with a green screen, blinking lamps and turning
tape reels; an energy stream is a spinning golden bolt with dashed links to the nozzles it joins.
A turns the animation on and off.

A unit operation that draws itself shows its own 3D model inside its block. A pipe network with
plant positions on its nodes is one: its pipes, hydrants, monitors, pumps, reservoirs, protected
tanks and buildings appear where its designer puts them, centred on the block. That model is
read-only here. A click on any part of it selects the network, a drag moves and T turns the whole
network, and a double click opens the network's own editor, where every change is made; the 3D view
follows it. A network without plant positions stays a block. (DWSIM finds the operation's
BuildPlant3DModel() method by reflection, so the extension does not need the CAD Tools to load.)

A double click (or Enter) on an item asks DWSIM to open its editor in a floating window that stays
above the 3D view: the cross-platform interface builds the same editor it docks, in a window of
its own, and the Windows interface floats the object's editor form.

When DWSIM has the DWSIM Assistant, a button under the mode button asks it about the selected item,
or about the plant when nothing is selected, and Shift+Enter does the same. DWSIM opens the
assistant's panel in its own window with a question about that item (or, if the item has an
error, with the error), and the 3D window shows a note that the question went there. If DWSIM
doesn't have the assistant, the button stays hidden.

When DWSIM can start the assistant, the button and Shift+Enter ask it in a chat panel of the 3D
window instead, so that the answer shows over the plant, in full screen and while you walk the
plant too; F12 opens and closes the panel. The window asks DWSIM for the address of the
assistant's server (DWSIM starts it if it isn't running, which takes seconds the first time) and
talks to it over the same WebSocket as the assistant's page, with the conversation of the
flowsheet. Each question carries a short note with the selection, so that the assistant answers
about what you see. The panel shows the answer as it is written, the tools the assistant runs and
their pictures, and Stop ends an answer. When the assistant wants to save a file, the panel asks
first. "Open in DWSIM" asks about the selection in the DWSIM window, which suits a long answer, a
report or a file. While you type in the panel, the keys don't move the view or the operator.

`-- --selftest-item=<object name> --selftest-out=<folder>` runs a self-test of the editing once
DWSIM has sent the scene: it drags the item 6 m along X, turns it, raises it twice and undoes the
last step, with input events fed to the window itself, and saves a picture after each step (the
first one with the mouse over the item). With `--selftest-item=build` it adds a cooler from the
palette, gives it a feed and a product from its nozzles, renames it, deletes it and undoes that,
and with `edit:<tag>` it double-clicks that item. With `ask:<tag>` it asks the assistant about
that item with Shift+Enter and about the plant with the button, and saves the button's text and
place to `selftest_ask.json`. `chat:<tag>` needs a stand-in for the assistant's server on the
address DWSIM gives: it asks about that item in the chat panel, saves a file after the panel's
confirmation, and writes the panel's text and the centres of its rows at the scales 1 and 2 to
`selftest_chat.json`. `chatlive:<tag>` does the same against the real assistant: it asks about
the item, then asks the questions in DWSIM_VIEWER3D_SELFTEST_ASK (separated by `||`) one after the
other, and writes the panel's text to `selftest_chatlive.json`. DWSIM_VIEWER3D_SELFTEST and
DWSIM_VIEWER3D_SELFTEST_OUT ask for the same in a window that DWSIM starts itself.

## Surroundings

The plant stands on a concrete pad, inside a band of gravel, on grass. The panel at the bottom left
sets the hour (or lets a day pass in 4 minutes), the weather, the quality of the picture and the
sound; the window keeps them between runs (user://environment.cfg). N jumps between noon and night,
W steps through the weather and M turns the sound off and on.

- The sun follows the hour at the equinox for a latitude of 22.9 S (the plot plan's Y is north),
  with a physical sky; the moon and the stars light the night.
- At night the lamp posts around the plant come on, and a red warning light blinks on top of every
  item taller than 15 m.
- Cloudy, Rain, Storm (with lightning), Snow and Fog dim the sun and veil the view; rain darkens
  and wets the ground, snow whitens it, and the wind leans the rain and the snow.
- The ambient sounds follow the hour and the weather: wind, birds by day, crickets by night, rain
  and storm.
- Quality: Low (no ambient occlusion or glow, small shadows, fewer drops; the start setting with
  the OpenGL renderer), Medium, High (4x MSAA, indirect light, large shadows, and the high
  resolution models of the realistic style).
- The window draws the scene in high dynamic range and tone maps it with ACES (exposure 0.9 by day,
  1.3 at night), which keeps the sunlit concrete near white. Lamps, lit windows,
  the warning lights, flames, the welding arc and its sparks, and alarms are brighter than the lit
  ground, so they bloom (Medium and High); the sunlit concrete stays below the bloom threshold.
- Style: Stylized draws the people and the vehicles with the low-poly Kenney models. Realistic draws
  the people with realistic characters (see "Realistic people" below) and the fire truck, the front
  loader and the delivery van with realistic models, and the rest of the site keeps its models until
  realistic ones come. In the realistic style the site the window draws by itself also parks a
  service pickup by the road and a forklift by the storage corner, the woods and the rows of trees
  become eucalyptus plantations, the Tree is a mango tree, the Autumn Tree a yellow ipê in bloom and the Small Tree an oiti. The site
  the window draws by itself then also lines the road in with oitis, puts a mango tree and an ipê
  by the control room and shrubs along its side, and the Bush becomes a dense green shrub. Clumps
  of grass grow on the lawn round the plant (`scripts/grass.gd`), from the gravel band to 70 m out,
  kept off the equipment, the site's objects, the roads and the paved areas; the window stops
  drawing them far from the camera. When you change the style, the
  people out on the plant go back in, the next ones come out in the new style, and the field
  operator, the vehicles and the trees change at once. The Service Pickup, the Forklift, the Tanker
  Truck and the Eucalyptus of the Site menu only have realistic models, so they look the same in
  both styles.
- Brightness: the slider makes the whole picture brighter or darker, from 50 % to 200 % of the
  exposure that the hour and the weather give, by day and by night.
- HDR display: if the system can show the window in HDR (Windows with HDR turned on, for example),
  this box sends the picture to the display in high dynamic range. Otherwise the box is greyed out.

`--time=<hour> --weather=<name> --quality=<name> --style=<stylized|realistic> --brightness=<x> --mute` set them for
one run (pictures, tests).
The textures and sounds, all CC0, are listed in `assets/CREDITS.md`.

## Point clouds

A laser scan of the plant shows in the window as scenery to check the plant against. **Point
cloud > Import...** in the Settings panel takes an E57, LAS, PTS, PTX, XYZ (also TXT, ASC, CSV)
or PLY file. Scanner programs keep their own formats (RCP, LGS, LFD, FLS), so export E57 from
them. DWSIM indexes the file once into an octree in `%LOCALAPPDATA%/DWSIM/Plant3DClouds` (the
status line shows how far it is), and the flowsheet keeps only the path of the file and where the
cloud sits in the plant, so the points never go into the simulation file. If the cache is missing
when the flowsheet opens (another computer, a cleaned folder), DWSIM makes it again from the file.

When the flowsheet has an imported plant model and the cloud falls over it in the same site
coordinates, the cloud takes the model's turn and move, so that both land together. Otherwise the
centre of the cloud's base goes to the origin of the plant, because site coordinates may be
kilometres away from it. Import and Remove are steps of the window's undo.

The window draws a cut through the octree (`scripts/point_cloud.gd`): it goes down the tree where
the points of a node would show more than a pixel apart, until the points drawn reach the budget
of the picture quality (2 million at Low, 5 million at Medium, 10 million at High). The nodes are
read in a thread, and a node stands in for its children until they are loaded, so the cloud does
not show holes while the view moves. The rows under Point cloud choose the cloud that Remove and
**show** act on, what colours the points (the scan's colour, the intensity of the return, the
height, or the class that Find plant gave each point), the size of a point, a cut below and above a height, and a clip box round the selected
items, so that one floor or one unit is seen alone. A field station and a screen of the control
room do not draw the cloud, because its cache is on DWSIM's computer.

`--selftest-item=cloud` (with `--dwsim-scene=` naming a scene whose `clouds` give a cache folder)
looks at the cloud from far and from near, in a parallel and in a perspective view, at each
quality, in each colouring and with each cut, and writes what was drawn and the checks to
`selftest_cloud.json`. `--measure=<s> --measure-zoom=0.08` prints the frame rate with the view
close to the cloud, where the budget is full, together with the points drawn.

### Measuring on a cloud

**Measure** in the Point cloud rows opens a panel at the top right, and from then on a click of
the left button on the cloud measures (Esc clears what was measured, and leaves when there is
nothing to clear). The window only holds the points it draws, so it sends the ray of the click
to DWSIM (`cloud.pick`), which looks in the cache at its full detail for the first place along
the ray where at least three points lie within three pixels of it, and answers with the point
(`cloud.picked`). The height cut and the clip box of the window count: a point they hide is not
picked.

- **Point:** the place and the elevation of a point.
- **Distance:** two points give the distance, the distance on the plan and the height
  difference.
- **Angle:** three points give the angle at the second one.
- **Pipe or shell:** a click on the side of a pipe or of a vessel fits a cylinder (`cloud.fit`,
  answered by `cloud.fitted`). DWSIM estimates the normals of the points round the click, takes
  the axis they are across and the circle through the click that most points lie on, refines the
  cylinder by least squares, and then walks along the axis while the points go on. It goes past a
  gap (a pipe that crosses in front) only when what comes after is as long as the gap. The panel
  shows the outside diameter, the length, the lean and the error of the fit.
- **Follow line:** the same click, and then DWSIM looks past each end of the straight run for
  the next run of the same diameter whose axis meets this one, through the bends, until the
  points end. The panel shows the length along the centre line and the number of bends.
- **Plane** and **Sphere:** the floor, a wall or a plate, and a spherical tank or a head.

A diameter within 3 mm or 2 % of a nominal size shows that size. When the diameter falls between
two sizes, the panel says that the line is probably insulated and lists the pairs of size and
usual insulation thickness that explain it; when you type the thickness in **Insulation**, the
panel shows the bare pipe that is left.

**Create** makes a unit operation from a fitted cylinder or sphere (`cloud.create`): a vessel
takes the diameter and the length of the shell as its dimensions and lies down when the shell
does, and the item stands where the scan has it. **Give to the selected object** gives the
place and the size to an object the flowsheet has already; if that object came from the
flowsheet, the 3D model takes the size and the unit operation keeps its own dimensions. The
flowsheet keeps what was measured with the object (in the frame of the cloud's file), for the
sizes to be checked against later. The 3D model turns an item by quarter turns, so a drum that
lies askew is placed along the nearest one.

The rows at the bottom of the panel move and turn the cloud picked in Settings (`cloud.place`),
and **Put this height at zero**, after a point or a plane was measured, moves the cloud up or
down so that the ground of the scan is the ground of the plant. Create, Give and Apply are steps
of the window's undo.

`--selftest-item=cloudmeasure` needs DWSIM on the other side with the synthetic yard of the
tests (`PointCloudFitTests.Yard`) as the cloud: it clicks with the mouse for a point, a height
difference and an angle, fits the shell of the vessel and makes a vessel from it, measures an 8"
line and follows a 6" line through two bends, fits the ground, moves the cloud and undoes it, and
writes the checks and the centres of the controls of each row of the panel (at 100% and at 150%)
to `selftest_cloudmeasure.json`.

### Finding the plant in a cloud

**Find plant** in the Point cloud rows asks DWSIM to look for the plant in the picked cloud
without a click (`cloud.extract`, in `PointCloud/CloudExtract.cs`). It runs in the background, the
status line shows how far it is, and the same button cancels it while it runs. DWSIM works on the
points of the cache thinned to 1.5 cm, in these steps:

- **Ground:** the lowest points of each square metre that hold together make the ground, and a
  plane is fitted to them.
- **Walls and platforms:** planes are found by RANSAC. A wall or a sloping plane has to be at
  least 4 m by 1 m, and a level one (a platform) at least 1.5 m by 1 m. The rim and the other
  face of a platform go with it.
- **Pipes, shells and spheres:** a cylinder or a sphere is fitted at each place where the surface
  is round, on the cache at its full detail, as a click of Measure does. A cylinder is kept when
  enough of its surface has points, the points face as its surface does, they go round it for
  90 degrees without a break and they lie on it as closely as the noise lets them. These rules
  keep out the cylinders that the corner of a saddle, the two rails of a ladder or the rim of a
  platform would take.
- **Lines:** the pipes (up to 0.35 m of radius) are joined into lines. Runs on one axis become
  one, runs whose axes cross make a bend, and a run that ends in the middle of another makes a
  tee. Each line gets its nominal diameter, with the insulation when the radius asks for it.
- **Equipment:** the larger cylinders on one axis are a vessel, a column or a horizontal vessel,
  and a large sphere is a spherical tank. A short wide pipe with a closed end is a small shell
  (an exchanger, the motor of a pump). What is left is gathered by nearness: beside a shell it
  is part of it, beside a line it is a fitting, and alone it is a body.

DWSIM saves what it found beside the cache (`extraction.dwcloud`) and reads it as a plant model
of plain solids that lies on the cloud, so the result opens in the **Review** of the plant model:
the equipment found is matched with the flowsheet's objects by kind, size, place and the lines
that join it, and you accept, assign, join, split or create objects there. The simulation is not
changed until you do. A flowsheet holds one plant model, so the window asks before the result
takes the place of an imported one. Find plant is one step of the window's undo.

The extraction also writes the class of each point (`classes.bin` beside the cache). With
**Cloud colour > Class** the ground shows brown, walls and platforms grey, pipes green, shells
blue, spheres violet, bodies orange and fittings yellow, and what the extraction left shows dark
grey, which is where to look for what it missed.

On the synthetic scans of the tests (a yard, a flash plant and a distillation plant drawn from
their flowsheets) the extraction finds 96 to 100% of the pipe length and every vessel and column,
with less than 10% of what it finds not being there. It was not run on a real scan yet. Expect
it to miss pipes thinner than three spacings of the points, pipes hidden behind others, and
equipment that is not round (pumps, compressors, air coolers come out as bodies or are left).
It does not tell a short column from a tall vessel, and thin round bars (handrails, posts) may
come out as lines: take them out in the review.

`--selftest-item=cloudextract` needs DWSIM on the other side with the same yard: it presses Find
plant and cancels, presses it again, checks that the review opens with the vessel, the drum and
the sphere, that the cloud is coloured by class, that the row of the button is aligned and fits
the panel at 100% and at 150%, and that the undo takes the plant away, and writes the checks to
`selftest_cloudextract.json`.

### From the field to the simulation

**Settings > Field data > To the simulation...** opens what Find plant found beside what the
flowsheet has (`cloud.bridge`, in `PointCloud/CloudBridge.cs`). DWSIM only reads the simulation
to fill the panel: an object changes when you press **Apply** or **Write**, and each of them is
one step of the window's undo.

- **Lines:** the lines of the extraction whose free ends meet are joined into one line of the
  field. When the scan missed a stretch (up to 15 m), two ends with the same pipe are still
  joined if they face each other on one axis or point at the same corner, and the panel says how
  many metres were not seen. An end that stops within 1 m of a piece of equipment, or that
  points at one within 1.5 m, is taken as reaching it.
- **Hydraulic profile:** each leg of the line becomes a straight section of a Pipe Segment with
  its length, its rise and its direction in plan. A change of direction above 22.5 degrees adds
  an elbow (45 degrees up to 60, 90 degrees above that), a change of pipe adds a reducer or an
  expansion, and the tees of the line are added after the first leg.
- **Schedule:** a scan only sees the outside of the pipe. DWSIM reads the nominal size from the
  measured diameter and takes the wall from the schedule you choose (40 at first) in the pipe
  table of the Pipe Segment. When the measure does not fit a bare pipe, DWSIM reads it as a pipe
  with insulation and says which; tick **known** and give the thickness when it is another. The
  thickness is kept with the line in the flowsheet.
- **Goes to:** when the two ends of the line reach equipment that the review gave to flowsheet
  objects, and the flowsheet joins the same two objects by a stream or by a Pipe Segment between
  two streams, that object comes first and the flow takes the way of the flowsheet. A Pipe
  Segment takes the profile in the place of its sections and keeps the material and the
  roughness of its first straight section. A stream gets a new Pipe Segment in its place: the
  stream feeds it, and a new stream goes on to where the stream went. You can also pick another
  Pipe Segment, or select a stream or a Pipe Segment in the window. The item of the Pipe Segment
  then stands where the scan has the line.
- **Equipment:** for each object that a piece of equipment of the scan stands for (accepted in
  the review, or made from a fitted shape in Measure) the table shows the diameter, the length,
  the orientation and the elevation of the simulation and of the field, with the field value in
  red when the two differ by more than 2% or 2 cm. Tick what the object takes and press
  **Write**: a separator vessel takes the diameter, the length and the orientation, and a tank
  takes the volume they give. The other objects do not keep a shell in the simulation, so their
  table is only to be read, and the elevation is always only read.

The valves, the flanges and the supports on a line are not told apart by the extraction, so they
are not in the profile: the panel says how many such fittings the line has, and you add the
valves in the editor of the Pipe Segment. Solve the flowsheet after an Apply to see the pressure
drop. In the test of this bridge, a Pipe Segment of 30 m of 4 inch pipe with four elbows, drawn
as a synthetic scan and extracted, gives back the pressure drop of the original within 0.2%.

`--selftest-item=cloudbridge` needs DWSIM on the other side with two drums joined by a Pipe
Segment, the cloud of that plant, its extraction and the two drums given to their objects: it
opens the panel, checks the line and the table, changes the schedule, applies the profile,
writes a diameter, undoes both, checks that the rows of the panel are aligned at 100% and at
150%, and writes the checks to `selftest_cloudbridge.json`.

### An existing plant against its scan

**Settings > Field data > Existing plant...** opens the checks of a plant that is already built
against its point cloud (`PointCloud/CloudCheck.cs`). The simulation is not changed by any of them.

- **Hidden volumes:** when a part of the cloud is not there any more (it was demolished) or stands
  in the way, put the clip box round it and press **Hide the clip box**. The flowsheet keeps the
  box with the cloud (`cloud.hide`), in the frame of the cloud's file, so that it stays on the
  same points when the cloud is moved. The points of a hidden volume are left out of the
  drawing, of the clicks, of the clash list and of the deviation map. **Restore** shows a volume
  again (`cloud.restore`). A cloud takes up to 16 hidden volumes, and hiding or restoring one is
  one step of the window's undo.
- **Deviation map:** **Compare** asks DWSIM for the distance of every point of the cloud to the
  solids of the equipment and the lines of the flowsheet, or to the triangles of the plant model
  when the flowsheet has one that did not come from the cloud (`cloud.deviation`). DWSIM writes
  one byte for each point beside the cache of the cloud (`deviation.bin`), and the window then
  colours the cloud by it (**Cloud colour > Deviation**): blue on the reference, red at the
  range you gave, and grey beyond it. The panel says how many points are within the range, their
  average distance and the distance 95 % of them stay under. Because the distance does not have
  a sign, a point inside a solid shows the same colour as one that far outside it.
- **Clashes:** **Check clashes** tests the new objects of the flowsheet against the clouds on
  show (`cloud.clash`). An object is new when the scan did not see it: it did not take a piece
  of the extraction in the review, a fit, or a line of the field. A line is new when it starts
  or ends at a new piece of equipment. DWSIM counts the points of the cloud that lie deeper than
  the tolerance under the surface of each object, so that a support on the ground or a nozzle on
  a shell is not a clash, and the list has the objects with at least 8 such points. A click on a
  row takes the view to the middle of those points.
- **Scanner positions:** when the file of the cloud says where the scanner stood (an E57 with the
  pose of each scan, a PTX), **Go** takes the view to that place and **Walk** starts the field
  operator from it, so that the plant is seen as the scan saw it.

The self-test item `cloudcheck` runs the window against a flowsheet with a drum the scan did not
see, put across a line of the cloud. It goes to a place of the scanner, lists the clash, hides
the stretch of the line and checks again, writes and clears the deviation map, starts the field
operator from the scanner, checks that the rows of the panel are aligned at 100% and at 150%,
and writes the checks to `selftest_cloudcheck.json`.

### Point clouds from scripts and from the assistant

`Plant3D.Clouds` in the Fluent API (`Viewer3D/Fluent/Plant3DCloud.cs`, described in
`engine/DWSIM.FluentAPI/docs/api/plant-3d.md`) sends the same messages as the panels above and
waits for the answers, so a script imports a cloud, measures, finds the plant and checks an existing
plant without the window. `WriteSynthetic` writes a scan of the plant of a flowsheet, which is how
the cloud of the installed sample "DWSIM 3D - Existing Plant against a Point Cloud" was made. The
AI Assistant reaches the clouds through the routes of `Assistant/Plant3DRoutes.Clouds.cs`
(`clouds`, `cloud_import`, `cloud_measure`, `cloud_extract`, `cloud_field`, `cloud_clashes` and
`cloud_deviation`). These routes read the clouds and do not write to the flowsheet, and an import,
an extraction or a deviation map that takes longer than 40 s goes on in the background while
`clouds` follows it.

## A living plant

- When the Flow box of the environment panel is on (it starts off), the flow runs along every
  line in the direction of flow, as strong as the slider next to the box sets it, and each phase moves at its real
  velocity (1 m/s in the line is 1 m/s on the screen). DWSIM works out the share of the section
  that each phase takes and the velocity it moves at, so the gas slips past the liquid by the
  Chisholm slip ratio, and the solids move with the liquid, or with the gas when there isn't any
  liquid. Each phase has a look of its own: the liquid flows as soft waves over a light tint, the
  gas as thin bright streaks, a second, heavier liquid as a layer of another tint, and the solids
  as dark grains. When a horizontal line carries gas and liquid, or two liquids, they flow in
  layers, and the liquid fills the lower part of the pipe up to the level its holdup gives. In a
  vertical line, or when one phase is only a trace, the minor phase flows as bubbles or droplets
  in the other one. The info panel of a line with more than one phase lists the holdup and the
  velocity of each phase. A stops all the animation. `--flow=0.8` (or `--flow=off`) on the
  command line sets the flow for offline pictures.
- When the screen has a high DPI, the panels, cards and labels grow by its DPI over 96 (the system
  scale on macOS and Wayland), so they read at the size the other programs have, and the 3D view
  keeps the full resolution. `--ui-scale=<x>` sets the scale by hand; offline pictures keep 1.
  The panels down the left side (the title, the palette and the environment panel) are as wide
  as the widest of them. If the window is too small for them or for the card of the shortcuts,
  the window shrinks them until they fit, down to half their size.
- In field mode the lines that run lower than a person walks under (2.1 m) stop the operator as
  the equipment does, and a bump into a hot one warns as a hot vessel does.
- While a dynamic simulation runs, DWSIM sends only the new values (a `values` message), without
  building the geometry again: the info panel, the value labels (V) and the flow of each line
  follow them. Outside dynamics new results build the scene again, since they may resize the
  equipment and the lines.
- A gauge in alarm blinks in red together with the object it measures; an object with an error is
  tinted orange.
- A fired heater (a heater above 5 MW) smokes from its stack and glows at its burners. A unit
  operation of an extension whose name says flare burns with a flame and smoke on its tip, and
  one that says cooling tower gives off a plume of steam.
- Pumps hum, compressors and expanders whine, burners and flares roar; the sounds are made by the
  window itself, and the ones nearest the middle of the view are heard, from where the camera looks.

`--dwsim-messages=<file>` feeds the window, after the scene, a JSON array of messages as DWSIM
would send them (values, a selection), and `--audio-driver Dummy` (a Godot option) runs it without
any sound reaching the speakers.

## Colour by a process variable

Shift+V (or "Colour the plant by a process variable" in the Layers menu) colours each line by a value of its
stream: temperature, pressure, vapor fraction, mass flow, velocity, density or the mole or mass fraction of a
compound (colour_mode.gd). With temperature or pressure the equipment takes the colour of its operating
conditions; with the other variables it fades behind the lines, and a line without a stream turns grey.
Temperature and pressure use a red and blue scale with grey at 25 °C and 1 atm; the other variables use one
blue from light to dark, and mass flow starts on a logarithmic scale. The scale runs from the lowest to the
highest value of the plant, or between the ends the user types in the panel at the bottom left, in the
flowsheet's units; the hover adds the value of the object. The insulation hides while the mode is on.

The lines and items carry their values as numbers in SI ("num": t, p, m, vf, v, rho, and x when the mode asks
for a compound), in the scene and in each "values" message; the velocity is the one in the pipe the window
draws ("di"). DWSIM keeps the mode with the flowsheet (Plant3DColour): the window asks "colour.basis" once a
connection, sends "colour.edit" for each change, and DWSIM answers "colour.info" with the settings, the
compounds and the units. The mode is a way of looking at the plant, so it isn't a step of the undo. A
window that connects asks again and takes the saved mode, and so does the window that records a flyby.
`Plant3D.Of(fs).Colour` sets the mode from a script (By, ByFraction, Range, Log, Off) and reads the value of
each line (Values); the window reports the variable in "ui.state" ("colour"), which the Assistant sees.
`--selftest-item=colourby`, with the scene Viewer3DColourTests writes to COLOUR_SCENE_OUT, checks the ends of
the scale, the typed range, the logarithmic scale, the fraction of a compound, the mode turned off and the
centres of each row of the panel at 100 % and 200 %.

## Spacing check

X (or "Spacing check between the equipment" in the Layers menu) shows the pairs closer than the spacing table allows
(spacing.gd): a red line on the ground between the closest points of the two outlines, with the distance there is and
the one the table asks for, and a panel at the bottom left with a row for each pair (a click frames it), the distance
of a pair of classes and the class of the selected item. The table is SpacingTable in SolidCraft (key
Plant3DSpacing): 16 classes of equipment and of the site, typical minimum distances of public practice as defaults,
the user's distances and classes, CSV import and export. The scene carries "spacing" (the classes, the distances of
the classes there are, the violations); while the user drags equipment in edit mode, the window measures the dragged
items against their neighbours on each frame and draws those pairs in amber, and DWSIM's check is the reference once
they land. The panel's edits go as "spacing.edit" and are a step of the undo. The check also joins the Flowsheet
Check (code SPACING_TOO_CLOSE) when the plant was arranged in the 3D window. `--selftest-item=spacing`, with the scene
SpacingCheckTests writes to SPACING_SCENE_OUT, checks the pairs, a drag and the centres of the panel rows.

## Maintenance envelopes and crane pads

Shift+X (or "Maintenance envelopes and crane pads" in the Layers menu) shows the maintenance of the plant
(envelopes.gd): the spaces kept free to pull out tube bundles, take out pump and compressor rotors, lower column
internals and reactor catalyst, withdraw filter elements and lift valves from 8 in, as boxes that are green when they
are clear and red when something stands in them; the laydown area DWSIM proposes beside each group of equipment, in
amber; and a crane pad for each heavy lift, in blue, with the hook's way up from the pad, over at the swing height and
down to the lift. DWSIM works these out in MaintenanceLayout, MaintenanceAccess and CraneLift (SolidCraft, key
Plant3DMaintenance), and a vehicle 3 m wide has to reach each drop zone, bundle, laydown area and pad from a road of
the site (or from the edge of the plant when the site doesn't have roads). The data isn't in the scene: while the layer
is shown, the window asks for it ("maintenance.basis") after each change of the plant, and the answer is
"maintenance.info". In edit mode the user drags a crane pad or a laydown area to a new place; the panel at the bottom
left lists the places that need room or access first, turns the picked envelope to the other side, leaves it out or
brings it back, and sets the crane's working radius and highest hook. The edits go as "maintenance.edit" and are a step
of the undo. While the user hasn't adopted a site, the question carries the site the window draws on its own (fence,
road, control room, vehicles, as site.adopt would send it), and DWSIM counts it like the flowsheet's site. `--selftest-item=maintenance`, with the scene MaintenanceLayoutTests writes to MAINTENANCE_SCENE_OUT, checks
the layer, a drag of a pad and the centres of the panel rows.


## Measuring and the section box

Shift+M (or "Measure between two points of the plant" in the Layers menu) measures on the plant (measure_tool.gd): a
click puts a point on the surface under the pointer and a second click the other end, and the window draws the distance
with its horizontal and vertical legs and lists both points in the plant's frame. The point is found by casting the ray
against the triangles of the visible, opaque meshes (Mesh.generate_triangle_mesh and TriangleMesh.intersect_ray, after a
test against their boxes), and it falls on the ground where nothing else is. Esc or a right click ends the measuring.

Shift+S (or "Section box" in the Layers menu) cuts the plant with a box (section_box.gd). The box starts round the whole
plant; the panel moves its six faces and fits it round the selection. While it is on, the plain materials of the plant
(StandardMaterial3D, opaque) are swapped for copies with shaders/section.gdshader, which discards the fragments outside
the box (the global shader parameters section_on, section_min and section_max) and paints the back faces that the cut
shows in a flat colour; the parts with materials of their own and the labels show only while they stand inside the box,
and the point clouds take the box as their cut. The parts that come with a new scene or a delta take the cut too, and
turning the box off gives the materials back. A point of the measure lands only on what the box shows.
`--selftest-item=measure`, with any scene, measures between two items, cuts the plant round one of them and checks the
centres of the panel rows.


## Export

"Export the plant" in the bottom bar writes the plant to a file (plant_export.gd), and `--export=<file>` does the same
for a saved scene and quits (exit code 3 when it fails); the FluentAPI's Plant3D.Export and the assistant's route
`plant3d/export` run the window that way with `--headless`. The extension picks the format:
- **.glb:** glTF 2.0 from GLTFDocument, of a copy of the drawn plant without labels, lights, particles, sounds and
  transparent overlays; each item and line is a node named by its tag, with {tag, kind, values} as glTF extras (a
  GLTFDocumentExtension writes them from the node's "dwsim" meta).
- **.ifc:** IFC 4 (ReferenceView) STEP text written by the window: each item and line an element of its kind (IfcPump,
  IfcCompressor, IfcHeatExchanger, IfcTank, IfcValve, IfcPipeSegment, else IfcBuildingElementProxy) placed on the site,
  its triangles as IfcTriangulatedFaceSet in metres in the plant's frame, one face set per colour with its surface style,
  and a property set "DWSIM" with the tag, the kind and the values of the card; the rack, the insulation, the plant
  model, the access structures and the site come as proxies.
- **.html:** web/viewer.html with the GLB inside as base 64: a WebGL viewer of its own (no libraries) that turns, pans
  and zooms the plant, frames the items and lines, and shows the card of the clicked object from its extras. The web
  folder is in the include filter of the export presets.

The props (trees, vehicles, people) stay out of the GLB and the web page unless PlantExport.with_surroundings is
on: the save dialog has a checkbox for it, `--export-surroundings` turns it on for `--export`, and Plant3D.Export
takes includeSurroundings. The CAD Tools menu runs the same export from DWSIM (Plant3DExportExtender), with the
format and the surroundings chosen in its save dialog.

## Construction sequence (4D)

Shift+C, or "Construction sequence (4D)" in the Layers menu, opens the panel of construction.gd. The window asks DWSIM for
the sequence ("construction.basis"; the answer is "construction.info": the start date, the days, the six stages and the
days of each item, and the cost curve when the flowsheet has a TEA analysis) and shows the plant on the day of the
slider. An item finished is drawn as usual, an item under construction has a translucent orange box round it, and an
item that hasn't started is hidden; the site (with the window's own props), the racks and access structures, and the
insulation follow their stage as groups. Play runs the day at a week, a month or three months a second. The table of
the panel changes the stage, the start (a date) and the length of an item, and the buttons give an item or the whole
sequence back to DWSIM ("construction.edit", a step of the undo). ConstructionSchedule (SolidCraft) proposes the
sequence: the equipment largest first over the equipment stage, the lines after the equipment they join over the
piping stage, over the TEA's construction period (the summary "TEAConstructionSummary" the TEA writes at each
analysis) or 24 months. Turning the panel off shows every item again.

## Virtual reality

"Walk the Plant in VR (DWSIM 3D)" in DWSIM (Viewer3DSession.OpenVR) starts the window with Godot's `--xr-mode on` and
the window's `--vr`; a window already open for the flowsheet closes first, because OpenXR starts with the window. The
project keeps OpenXR off otherwise, so the window on a screen never starts a VR runtime. vr.gd (PlantVR) puts the person
in the headset as the field operator once the plant is there: an XROrigin3D follows the body of field_mode.gd, the
XRCamera3D is the eyes, and the controllers stand for the keys (the left stick walks along the way the head looks and,
pressed, runs; the right stick turns in 30 degree steps or, pushed forward, aims a teleport arc; A is E, B lets go or
closes, X is the radio, Y or the menu button the tablet; the right trigger points at an item and its card shows over the
left wrist; while a valve is turned the right stick opens and shuts it). The window's HUD goes to a SubViewport shown on a
tablet in the left hand, where the right pointer moves and clicks (push_input), with a number pad for the reading of a
dial. The headset takes the medium quality at most. openxr_action_map.tres is Godot's default action map with the Valve
Index, HTC Vive, Windows Mixed Reality and KHR simple controllers added. Without an OpenXR runtime the window says why and
stays on the screen. The self-test "vr" drives the head and the hands itself (PlantVR.sim) to check the walk, the turn, the
teleport, the pointer, the tablet and the number pad without a headset.

## Flyby videos

B plays a flyby in the window (B or Esc stops it): a perspective camera opens on the whole plant,
flies in an arc to each unit in the order the material goes through them (DWSIM works it out from
the feeds to the products; a recycle does not take the tour back), closes in from an angle no
other item hides, turns slowly around it while a card shows its tag, kind and main values, and
ends on the whole plant again.

CAD Tools > Record 3D Flyby Video (DWSIM 3D) records it: a window of its own runs in Godot's Movie
Maker mode (`--write-movie`, every frame drawn at a fixed rate, the sound mixed in and nothing
played aloud) with `-- --flyby-record`, and quits at the end. "Flyby stop" in the panel sets how
long the camera stays on each unit (1 to 30 s) so the cards can be read, both for B and for the
recordings; `--flyby-hold=<s>` sets it for one run. The video is
1920 x 1080 (the size the window starts with, which is why the project is that size and the
window people work in shrinks itself when it opens). It goes to the folder of the 3D model next
to the simulation, as MP4 (H.264, about 6 Mbit/s) when ffmpeg is on the PATH, else as the AVI.

## The site and the materials

The equipment keeps the sizes and colours the simulation gives it, with surface detail on top
(scratched paint, bare metal grain, ribbed cladding on insulation; off at Low quality), concrete
foundations under it and the platforms and caged ladders of tall columns and vessels (see below). Around the plant stand a
chain-link fence with a gate and an access road, parked vehicles and a fire truck, a front loader,
a storage corner, fire hydrants round the pad, extinguishers by pumps and compressors, lamp posts,
and woods on the grass outside. O shows or hides the site. `--capture-zoom=<k>` takes k times more
in the pictures and `--capture-clean` leaves the panels out.

## Building the site

U opens the Site menu, in the manner of SimCity 4. It has the categories Buildings, Roads and
paving, Fences and barriers, Nature, Vehicles, Safety, Utilities, My objects and Terrain, then
Demolish and the Site budget. When you click a category, a panel of its objects opens beside the
menu, each with a picture made in the window, its name and its estimated cost. When you pick an object, a ghost of it follows the mouse on a 1 m grid.
The ghost is green where the object fits and red where it would stand on the equipment (or within
1 m of it) or on another object. R turns it a quarter turn and Shift+R turns it back. A click
builds it, and the tool stays for the next one until you press Esc or click the right button.
Some kinds have several looks (office buildings, factory halls, sheds, containers, trees, autumn
trees, small trees, pines, palms, bushes, flowers, stones, rocks, tall rocks): the bar deals one at each placement, as SimCity does, and V shows
the next one before you click.

The catalog holds 60 kinds. The buildings are a control room, an administration building, a
maintenance workshop, a warehouse with a loading dock, an electrical substation with a fenced yard
of transformers, a canteen with parasols, a guardhouse, an office building, a factory hall, a plant
office and a storage shed. Roads and paving have roads, footpaths, asphalt, concrete, gravel and
parking lots. Fences and barriers have chain-link fences, concrete walls, gates, road barriers and
tank bunds. Nature has trees (18 looks, in two greens), autumn trees (9), small trees and young
pines (9), pines (12), palms (6), rows of trees, hedges, bushes, flowers, stones (14), rocks (6),
tall rocks (10), lawns and woods; the woods mix 15 kinds of tree. Vehicles has cars, delivery vans, trucks, a fire truck and a front loader. Safety has
fire hydrants, extinguishers, safety showers, assembly points, windsocks and traffic cones.
Utilities has lamp posts, flagpoles, LPG tanks, electrical cabinets, drums, crates, shipping
containers, dumpsters, parasol tables, a water tower, solar arrays, a wind turbine whose rotor turns
while the plant runs, and power lines (a pole every 35 m with three wires). The buildings made in
the window carry their names over the door, and their windows light up at night.
Once an object is built, you drag it to move it, T turns it and Del demolishes it, and Ctrl+Z
undoes each step.

A road, a footpath, a fence, a wall, a hedge or a row of trees is a line. If you press and drag,
the line runs straight from where you pressed to where you let go. If you click instead, each click
adds a point, and a double click or Enter finishes the line; Backspace takes the last point back
and Shift holds the run to steps of 45 degrees. Paving, gravel, a lawn, woods, a parking lot or a
tank bund is an area: drag a rectangle, or click the corners of an outline and finish with a double
click or Enter. While you draw, the window shows the object as it will be, with its length or area
and its estimated cost in the hint, and paints it red if it would cross the equipment (DWSIM is
then not asked to build it).

Every object of the catalog has an estimated cost: each, per metre of a line, or per square metre
of an area (a point object scaled up costs its scale squared, since it covers more ground). The
grid shows the cost of each kind, the hint shows the cost of what you are about to build, and the
tip over a built object shows its cost. The strip of the tool in hand and the Site budget row of
the menu show the cost of the whole site, as SimCity shows the funds of the city, and the Site
budget row opens a panel with the count and the cost of each category.
DWSIM works the budget out (SiteCatalog.Budget) and sends it with the scene. The costs are rough
estimates in US dollars of 2026, for planning, not a quote. The ground the terrain brushes moved
counts too, as a line of earthworks (the cut and fill volume times a cost per m3), and the panel
shows the embodied CO2e of the site, from the concrete, steel and asphalt each kind of object
takes and the diesel the earthworks burn.

DWSIM keeps a summary of the site in the flowsheet (key `Plant3DSiteSummary`): the cost of each
category, the earthworks, the materials and the CO2e. The techno-economic and life cycle tools of
DWSIM Plus read it. In the TEA, a case can take Auxiliary Buildings (the buildings), Site
Preparation (roads, paving, fences, nature and earthworks) and Site Facilities (safety, utilities
and vehicles) from the site, brought to the date, place and currency of the case, instead of the
percentages of the equipment cost. In the LCA, a study can include the construction of the site
(its concrete, steel, asphalt and earthworks diesel) spread over the years the site serves.

Terrain, the last category, shapes the ground round the plant with brushes: Raise builds it up,
Lower digs it down, Level brings it to the height where you press, Smooth evens out bumps, Pond
digs a bowl and fills it with water up to the height where you press, and Drain takes the water
away. Hold the left button and move over the ground; the brush comes in three sizes (4, 8 and
14 m) and its ring turns red over the platform of the plant (the equipment, the pad and the gravel
round it, 15 m out), which stays flat. The ground turns from grass to bare earth as it gets
steeper. The relief is a grid with one height every metre, about 110 m beyond the plant, made the
first time a brush touches the ground; each stroke goes to DWSIM as one step (the terrain message),
which keeps it with the flowsheet (key `Plant3DTerrain`) and undoes it with Ctrl+Z. The objects of
the site stand on the relief: buildings and trees at the height of the ground where they stand,
roads, fences and power lines following the slopes, and paving, lawns and woods laid over them.

Building and demolishing look and sound as in SimCity 3000. When something is built (an object of
the site, or equipment from the palette), it rises out of the ground with a small bounce, a cloud of
dust and a thud. When it goes, it sinks into the ground under the sound of a bulldozer, with dust,
rubble and a crunch. The terrain brushes rumble like earthmoving machines and throw up dust where
they work, and the tiles of the Site menu click. A change of many objects at once (a scene that
loads, the site adopted) passes quietly. The sounds are made in the window, like the other sounds
of the plant, and follow the sound setting.

Demolish is the bulldozer. When you click an object of the site, it goes; when you drag a
rectangle, every object of the site that the rectangle touches goes, a road or a fence if any part
of it crosses the rectangle, and an area if the rectangle lies inside it. The bulldozer leaves the
equipment alone; Del takes equipment out of the flowsheet.

Until the bar is opened for the first time, the window draws the site above by itself, from the
bounds of the plant. When the bar opens, that site becomes objects of the flowsheet (DWSIM keeps
them in its extra properties, key `Plant3DSite`, and the window sends them with `site.adopt`), so
the user can move, turn or demolish the fence, the cars or the woods like anything built later. A
flowsheet that was never edited this way keeps the site the window draws.

The samples come with their site already made. `-- --bake-site [--bake-out=<folder>]` does it:
once DWSIM has sent the scene, the window adopts the site it draws by itself together with the
buildings of a plant in front of the gate, on both sides of a longer road (a guardhouse, the
administration building with flags, a parking lot, the canteen, a lawn with the assembly point,
the maintenance workshop, the warehouse with containers and the substation with its power line),
with lamp posts and rows of trees along the road, safety showers and a windsock on the plant, and
the woods kept clear of the buildings. When DWSIM sends the adopted site back, the window saves
IsoSE.png in the folder, writes bake.txt (ok, or what went wrong) and quits. A flowsheet whose site
was already adopted keeps it.

## Platforms, ladders and stairways

The plant model (PlantAccess.cs in SolidCraft) gives the access people climb to, and the scene carries
it in "access" (decks, ladders, stairs and the points worked by hand, mm, Z up):

- **Rings:** a tall vertical vessel has a ring platform every 6 m and near its top, with a handrail,
  and a ladder from grade with rungs every 300 mm and a cage from 2.2 m up when it climbs higher than
  3 m (ISO 14122-4).
- **Decks at valves:** a manual valve whose handwheel stands higher than 1.83 m above grade (ABS
  Guide for Ergonomic Notations 4/10) and that no deck reaches gets a deck of 1.5 x 1.5 m beside its
  line, on the side its solids clash least, at the height that puts the handwheel in ABS category 1
  (1 m above the deck, or 1.35 m for a handwheel on a horizontal stem). Handwheels within a deck's
  width and half a metre of height share a deck. The deck has toe boards and a handrail with a knee
  rail, open where its way up arrives.
- **Stairway or ladder:** a valve that throttles (a globe or an angle valve) is worked often and gets
  a stairway at 42 degrees (ISO 14122-3); the others get a ladder, caged when it climbs higher than 3 m.

- **The user's access:** the platforms, ladders and stairways that the user draws, accepts, or that DWSIM
  recognises in an imported model or a point cloud are saved with the flowsheet in "Plant3DAccess"
  (AccessLayout.cs: a platform is an outline in plan at a height, with its handrail, knee rail and toe
  board), with the ids of DWSIM's rings, ladders and valve decks the user took away. A platform of the
  user's reaches the valves as DWSIM's do, and a ladder of the user's lands on the platforms its line
  passes. The window draws them (scripts/access_draw.gd), or only their outline when they stand for the
  steel of an imported model. If the flowsheet has an imported model or access of the user's, the
  generator doesn't add decks: it proposes one for each group of handwheels that no access reaches
  ("proposals" in the scene). The rings of an item that an imported model stands for are left out,
  since the model draws its own platforms.

The category Access of the Site menu (scripts/access_tools.gd) draws and edits them, and every change goes
to DWSIM in "access.edit"; Ctrl+Z takes it back like the other changes of the layout:

- **Platform:** click the corners of its outline at the height in hand and finish with a double click or
  Enter (Backspace takes a corner back, Shift holds a run to the axes). PgUp and PgDn change the height by
  0.1 m, or 1 m with Shift; Ctrl+click takes the height of the surface under the mouse, and Alt+click near
  a handwheel puts the deck 1 m under it (ABS category 1). On a plant with an imported model a new platform
  is only data; D switches it.
- **Ladder** and **Stairway:** click on the edge of a platform. A ladder goes down to the floor below and
  has a cage when it climbs higher than 3 m; a stairway goes down and away from the edge at the slope in
  hand ([ and ] change it from 30 to 45 degrees).
- **Edit:** click a platform, a ladder or a stairway for its panel: drawn or only data, handrail, knee
  rail, toe board, name and height of a platform, cage of a ladder, and Take it away (or Delete). DWSIM's
  rings belong to their vessels; a valve deck of DWSIM's may be taken away, and it stays away.
- **Proposals:** the decks DWSIM proposes at the valves no access reaches, shown in orange, with Show,
  Accept and Discard. An accepted deck becomes the user's, with its stairway or ladder.

- **Find in the model:** DWSIM reads the index of the imported plant model (ModelImport/AccessRecognition.cs,
  "access.recognize") and shows in blue what it finds, with Keep, Keep all and Discard; what the user keeps
  is only data over the model's steel, and what the user discards isn't found again. A platform is a set of
  thin flat plates higher than 0.5 m that touch at one height, each outlined by the hull of its top face;
  its guard comes from the bars along its edges at 0.9 to 1.25 m and 0.35 to 0.75 m and from the upright
  plates at its edge. A ladder is two upright bars 0.3 to 0.65 m apart with rungs between them, caged when
  pieces stand round the climber higher than 2 m. A stairway is two stringers at 20 to 50 degrees with
  treads between them, rising 0.5 to 8 m. The classes of an IFC file (IfcStair, IfcStairFlight,
  IfcRailing) and the names of a plant design program's tree (ESCADA, STAIR, MARINHEIRO, LADDER, GAIOLA,
  CAGE, GCORPO, GUARDA, HANDRAIL, RODAPE, TOE) help where the shapes alone don't, and the groups of the
  roles equipment and piping are left out. On real plant models from a plant design program the
  recognition takes from 15 ms to 3 s.
  A point cloud whose plant was looked for (Look for the plant) gives its level planes higher than 0.5 m
  above its ground as platforms, put in the plant by the cloud's placement; a cloud doesn't show the
  guard of a platform, nor its ladders and stairways, so the user ticks the guard in Edit and draws
  the ways up.

`--selftest-item=accesstools` (with `--dwsim-scene=` of a plant with a platform "user-deck-1") draws a
platform, puts a ladder and a stairway on the edge of the user's platform, opens its panel, changes its
guard and accepts a proposal, and checks what the window sends (selftest_accesstools.json).

In the walking mode (scripts/field_access.gd), E at the foot of a ladder or at one of its platforms
takes it: W climbs at 0.45 m/s, S climbs down, the climb stops at each platform it passes, and E
steps off there or at the foot. People walk up and down a stairway, walk round a ring and across a
deck, and the handrail keeps them on it except where a stairway leaves it. A vessel with rings stands
in the way by its shell only, and people walk under a deck. A valve or a dial is within reach from
0.6 m below the feet to 2.4 m above them, so a handwheel overhead takes the deck under it.

`--selftest-item=climb` (with `--dwsim-scene=`) takes the ladder of the first column with rings,
climbs to its first ring and steps off, walks round the ring and against its handrail, climbs down,
and then walks up the first stairway to its deck; the checks go to selftest_climb.json.

## The relief system

ReliefBasis.cs (SolidCraft) screens the relief of the plant by API 520 and API 521: a relief valve on each
vessel, drum, column and pressurized tank, set at its design pressure (the larger of the operating
pressure plus 10 % and plus 1.7 bar, gauge, unless the user types one), sized for the larger of the
fire (the wetted area up to 7.6 m above grade, 43 200 F A^0.82 W over the heat of vaporization at the
bubble point, at least 115 kJ/kg) and the blocked vapour outlet, with its API 526 orifice, its line at
Mach 0.5 and the header at Mach 0.3. A flammable or toxic fluid goes to the flare; water, nitrogen,
oxygen, argon, carbon dioxide, helium and air go to the atmosphere. The flare type follows the bands
of the settings ("Plant3DRelief": an enclosed ground flare up to 50 t/h, an elevated flare up to 500
t/h, and one with a larger knock-out drum and a seal drum above).

Once the user generates it (Plant3D.Relief.Generate), ReliefLayout.cs draws it in the plant model:
each valve on an inlet riser on top of its equipment, its outlet above the header, with its lifting
lever (the access of the plant reaches it); laterals that fall 1 in 100 to the header and drop into it;
the header on top of the pipe rack, falling 1 in 500 to the knock-out drum 15 m before the flare; the
flare on the side of the plant away from the control room, at the distance that keeps 1.58 kW/m² on
the nearest equipment (at least 30 m for an elevated flare and 45 m for a ground flare), or where the
user moved it; and a vent 3 m above the highest platform within 15 m for a fluid that goes to the
atmosphere. The items are named "relief-..." and the scene marks them "relief": "line" or "body", so
they stand without foundations and people walk under the lines. `--selftest-item=relief` takes
pictures of a scene with the relief generated.

The Relief category of the Site menu (relief_tools.gd) has the panel of the relief: the switch that draws
the system ("relief.edit" generate), the sentence of the flare, the bands of the flare type, and a row for
each valve with its equipment, its set pressure (typed there, or DWSIM's), its load, the case that governs,
its orifice and where it relieves; a valve can be left out. "Move the flare" puts the flare where the user
clicks on the ground, and the panel puts it back in DWSIM's place. The panel asks "relief.basis" when it
opens and each time the scene comes back; DWSIM answers "relief.info". The edits go into the undo of the
window. `--selftest-item=reliefpanel` (with --relief-info= the file of an answer) checks the tiles, the
edits and the centres of each row of the panel at 100 % and 200 %.

With the Pipe Network of DWSIM Premium+, the panel also builds the generated system as a flare network on
the flowsheet ("relief.network"): ReliefNetwork.cs in SolidCraft finds the builder by name
(DWSIM.UnitOperations.PipeNetwork.Relief.PlantReliefNetwork, with Status and Build) among the loaded
assemblies, so DWSIM open doesn't depend on it. The network (tag RELIEF-NET) gets a relief device for
each valve that goes to the flare (set pressure, governing load, relieving temperature, orifice and the
vapour of its equipment), each lateral with the length and the rise of its route in the plant, the header
as pipes between the tie-ins and on to the knock-out drum, the drum, the seal drum of the largest
flares, the line to the flare, the stack and the tip. Every valve relieves its governing load at once.
The flowsheet keeps one such network: the user deletes it to build it again.

## Fire and gas detectors

The fire and gas mapping of the PrHA (DWSIM Premium and Premium+) draws its detectors with "detector" items of the
hazard message (hazard.gd): a point detector on its post with the sphere of the reference cloud it sees, an open
path as its two heads and the beam between them, and a flame detector as its head with its cone of vision, faint
and at most 12 m long. The graded zones come as contours and their coverage as heat maps. In edit mode (F3) the user
drags a detector on a 0.5 m grid, and the window sends "hazard.move" with its id ("fg:" for a detector, "fgp:" for a
proposal); the PrHA moves it, works the coverage out again and sends the drawing back. `--selftest-item=firegas`,
with the scene and the message that FireGasTests writes to FIREGAS_3D_OUT, checks the drawing and a drag.

## The drainage

DrainageBasis.cs (SolidCraft) puts a manual drain valve at the bottom of each vessel, column and tank, on the
casing of each pump and at the low points of the liquid lines. A fluid that burns or poisons goes to the
closed drain, and water or an inert fluid to a funnel of the oily water drain; a hazardous drain above
10 barg gets two valves in series. It sizes the closed drain drum (the largest hold-up with 20 % more, 5 m³
at least) and its pump (an hour to empty it), the storm water of the paved process area (Q = C i A, 120 mm/h
and C 0.9 by default), its catch basins (one for every 400 m²), the pipe to the separator (Manning, full)
and the oil-water separator (API 421, droplets of 150 µm). The settings are saved under "Plant3DDrainage".

Once the user generates it (Plant3D.Drainage.Generate), DrainageLayout.cs draws it: the drain valves with
their handwheels (the access and the ergonomics find them), the funnels and the hubs, the buried closed
drain header and oily water sewer with their manholes, the curb and the catch basins, and beside the plant
the closed drain drum in its covered pit with its pump, the slop tank in its bund, the separator, the
effluent treatment and the line to the outfall. The items are named "drainage-..." and the scene marks
them "drainage": "line" or "body". The window keeps the ground at grade over what goes underground (the
items marked "drainage" don't lower the box of the plant). `--selftest-item=drainage` takes pictures.

The Drainage category of the Site menu (drainage_tools.gd) has the panel of the drainage: the switch that
draws it ("drainage.edit" generate), three sentences with the closed drain drum and its pump, the storm water
of the process area and the separator, the rain, the runoff and the pressure of the double block, and a row
for each drain point with its kind, its fluid, its temperature and pressure, the drain it goes to (DWSIM's
choice by the fluid, or the closed or the oily water drain) and its valves; a point can be left out. Two
tools move the separator and the slop tank where the user clicks, and the panel puts them back in DWSIM's
places. The panel asks "drainage.basis" when it opens and each time the scene comes back; DWSIM answers
"drainage.info". The edits go into the undo of the window. `--selftest-item=drainagepanel` (with
--drainage-info= the file of an answer) checks the tiles, the edits and the centres of the rows at 100 %
and 200 %.

## The control room and the rounds

The palette has a Site group with a Control Room. When you place one, it becomes a building of the
site: it moves, turns, goes with Del and undoes like any item, and the flowsheet keeps it in its
extra properties (key `Plant3DSite`), apart from the equipment layout. It has no editor and does
not take part in the simulation. If the flowsheet doesn't have a control room, the window draws one
by the road on its own.

### Inside the control room

The main room has a band of high windows (2.3 to 2.95 m) along its two outer walls, over the
plates of the desks, so that the sky and the plant show from inside and the monitors don't catch a
glare; at night the windows glow from outside (scripts/control_room.gd). The building's entrance
opens on a corridor along
the front, and the corridor leads to the main room, the equipment room, the kitchen and the two
restrooms. In the main room the operator desks stand along three walls, at most four on each, and
the centre stays free; the fourth wall holds the door and the grid of security-camera screens, with
a clock over the door. Each desk has a plate with the unit it controls, two to four monitors, a
keyboard, a phone and a high-back chair on castors, with a lumbar pad, a headrest and arms set wide
of the body. The people sit with the hips at the back of the seat and the lower back on the lumbar
pad (room.gd seat_offset, from the scale of each model). The equipment room has a row of server racks with blinking
lights and a row of controller (PLC) cabinets behind glass, with the cooling unit at the back. The
kitchen has a counter with the sink, the coffee machine and the microwave, a fridge, and a table
with four chairs.

The arrangement comes from DWSIM in the scene ("room") and the flowsheet keeps it in its extra
properties (key `Plant3DControlRoom`): the number of desks (1 to 12, eight when the flowsheet
doesn't have an arrangement yet), the unit and the monitors of each desk, and the grid of camera
screens (1 to 3 by 1 to 3). The Control room menu of the bottom bar has "Arrangement of the
control room", whose panel sends `room.edit` to DWSIM; the building grows with the number of desks.

While the field operator walks (F2), the inside shows only to someone in the building or near its
door (scripts/room.gd). When the camera is inside, the inside (render layer 11) is in the building's
own light: the sun, the moon and the lamps of the site don't light it, and the sky and the plant show
through the windows. The site drawn on its own doesn't put anything inside the building, and the
people of the rounds and of the maintenance jobs don't show while their path crosses it. The entrance door swings open in front of whoever comes to it. The other desks have
operators sitting at them, and someone stands at the coffee machine. Inside the building everyone
is realistic, whatever the style of the window: the field operator becomes realistic at the
entrance and takes the style of the window again on the way out. At the free desk, E sits the
field operator down and the view becomes the operator's eyes on the monitors; the right mouse
button turns the head, and E or Esc stands up. The menu also has "Go into the control room" and
"Sit at your desk". The air conditioning hums in the main room and the servers whirr in the
equipment room, with the sound of the window.

Each desk answers for an area of the plant: DWSIM cuts the unit operations, in the order the
material goes through them, into as many runs as there are desks, and the scene carries them in
"room"."areas" (name, ids and the rectangle of the flowsheet drawing they take); desks beyond the
units watch the whole flowsheet. The monitors show what DWSIM draws for them (scripts/room_screens.gd
and ScreenHost on DWSIM's side): on a desk of four, the area of the desk twice (each with its own
pan and zoom), the whole flowsheet and the trends of the area; on a desk of two, the area and its
trends. The window subscribes the monitors the camera sees (`screen.subscribe`), at the width each
one takes on the screen (192 to 3840 px), at one frame a second; DWSIM sends the 64 px tiles that
changed as PNG (`screen.frame`), the PNGs are read on a worker thread and at most one frame goes on
the monitors each frame of the window. Sitting at a desk, a click on a monitor brings it up close
and asks for it at the width of the window and ten frames a second: then a click selects the object
under the pointer (in DWSIM and in the window), a double click opens its editor in DWSIM, a drag
pans, the wheel zooms, Home frames it again, and Esc goes back to the desk (`screen.input`). The
clock over the door shows the time of the simulation while DWSIM sends it.

When a training session of the operator training extension runs, that extension puts its own screens
on the monitors through ControlRoomHooks (on DWSIM's side): the operator screen of the area (the
screen whose widgets name most of the units of the desk), the home screen and the alarm summary of
the area, while the second monitor keeps the drawing of the area as DWSIM draws it ("area2"). A click
on a widget navigates or opens its faceplate, which comes to the window as `screen.faceplate` (the
rows with their text, tone and state) and shows beside the monitor; its fields and buttons go back
as `room.request` "faceplate.row", run as the desk ("Console 1" or the unit of its plate), and the
journal of the session names the desk and marks the commands on objects outside its area. Esc closes
the faceplate first. The session sends `room.state` when it changes: the alarms with the desk of
their area, the clock and the speed. Each desk has a beacon (red blinking for an unacknowledged high
alarm of its area, amber for a low one, amber steady while acknowledged alarms stay active), and the
horn sounds in the room while an alarm waits. The yellow button of the desk acknowledges the alarms
of its area, and the red button under its clear cover (two clicks: the cover, then the button) trips
the interlocks marked "Emergency button of the control room trips it"; both go as `room.request`
("ack", "esd") and the answers come back as `room.reply`. A change of the flowsheet keeps the
building, with whoever sits in it, as long as the desks don't change and its automatic place moves
less than 2 m.

The screens on the front wall show the security cameras of the plant (scripts/room_cctv.gd): the
Security Camera objects of the site (a camera on a 6 m pole), or, when the site has none, one on a
pole beside each area, looking at it. Each camera draws the plant into a picture of 512 x 288 px,
one camera every 1/20 s in turn, while someone in the main room can see the wall; the labels of the
window and the inside of the buildings stay out of the pictures. When there are more cameras than
screens, the last screen shows four of them at once. The name of each camera and the time go over
its picture.

`--selftest-item=screens` needs DWSIM on the other side: the operator sits at the free desk, the
monitors fill, a click brings the first one up close, the wheel zooms it, a click selects what is
under the middle, Esc twice stands up, the monitors of the other desks fill, and the camera screens
draw; the checks and the frame times go to selftest_screens.json.

Trainees on other computers sit at the desks as consoles of the room. The window of DWSIM's
computer starts them under Consoles, in the environment panel (port 4853 by default, a password,
TLS when wanted), like the field station and the screens; DWSIM serves them with ConsoleHost, one
link with the role "console" for each, up to ten. A trainee starts the window with `--console`
(and `--connect=host:port --password=... --station-name=...`, or the connect panel), and
`--desk=n` to ask for a desk; without it the console takes the first free desk (`console.claim`, and
DWSIM answers `console.desk`). Two consoles never share a desk, and the instructor can send a console
away from the Consoles row. A console works only the monitors, the faceplates and the buttons of its
own desk, and the journal names it as the desk with the trainee's name ("Console 1 (Ana)"); it can't
edit the flowsheet or the room, select in DWSIM or open its editors. Every window hears where the
consoles sit (`room.occupants`): the trainees take the place of the operators at those desks, with
their names over their heads, and the window of DWSIM's computer keeps the first desk none of them
takes. A screen two windows see at the same size and view is drawn once: the frames of the flowsheet
and of the training session's screens go through SharedFrames, and each window only gets the tiles
that changed for it.

The room sees the field (scripts/room_field.gd). When a field station tells DWSIM where its operator
stands, DWSIM passes it to every other window of the room (`room.field`), and the field operator walks
there in the plant, with the name over the head, so that the windows and the security cameras show
the operator. The radio between the board and the field reaches the desks too (`room.radio`, from
"field" or "board"): sitting at a desk, the operator reads the last messages in the Radio panel and
speaks to the field from it (T, a typed message or a ready phrase). The message goes as
`room.request` "radio" and the field hears it with the name of the desk. With a training session,
its journal keeps it like the board's radio. When the field calls, the camera of the wall nearest
to the field operator turns to the operator for a minute, and its picture goes on the first screen
of the wall with the operator's name. Each desk has a radio on its charger.

The sizes follow ergonomic reference values: the main room has at least 9 m2 for each desk (ISO
11064-3 puts a working position at 9 to 15 m2), so it grows alike in both directions when the desks
along the walls alone would leave less, and the centre stays free. With 8 desks the main room is
8.2 x 8.9 m and the building 19.7 x 11.4 m. The desks are 0.74 m high, and the monitors stand about
0.88 m from the eyes of someone sitting. In a stack of 2 x 2 the upper row leans towards the eyes,
and its upper edge is about 19 degrees above the line of sight; a desk of two or three monitors keeps
them all below it. The supervisor of the shift walks behind the desks and stops at one now and then.
At night the lights of the rooms come down to 65 % (ISO 11064-6 asks for lighting that can be
dimmed). The sealed tiles of the raised floor shine a little, and a reflection probe of the main room,
taken once, gives the floor and the desks the room to reflect.

`--selftest-item=budget` (with DWSIM on the other side) measures the frame time without waiting for
the screen, the GPU time, the render time on the CPU and the draw calls outside by the entrance, at
the back of the main room with every desk in view, in front of the camera screens and sitting at a
desk, by day and at night; the numbers go to selftest_budget.json.

`--selftest-item=fieldroom` needs a field station on DWSIM's side that walks and calls: the operator
sits at the free desk, waits for the field operator and the call, checks that a camera follows,
answers with a ready phrase, and takes pictures of the desk, the camera screens and the field
operator; the checks go to selftest_fieldroom.json.

`--selftest-item=console` runs in a console (it waits for its desk, sits, checks the monitors of its
desk, presses the acknowledge button and looks at the room) and in the window of DWSIM's computer (it
waits for two consoles and checks the Consoles row and the names over their heads); the checks go to
selftest_console.json.

`--selftest-item=ots` needs DWSIM with a training session on the other side: the operator sits at
the free desk, the beacon and the horn show the alarm of its area, clicks over the home screen open
faceplates until one has a button, which is pressed, Esc closes the faceplate and leaves the monitor,
and then the acknowledge button and the emergency button (cover and button) are pressed; the checks
go to selftest_ots.json, and the journal on DWSIM's side shows the commands with the desk.

`--selftest-item=room` (with `--dwsim-scene=`) takes pictures of the building from outside (and of
the side with the windows, by day and at night), walks
the operator in through the entrance, checks that the door opened, that the feet stand on the floor
of the building and that the plant shows through the windows, sits at the free desk, looks at the
monitors and stands up, takes a picture of each room, changes the arrangement to ten desks from its
panel and leaves. It writes the checks and the frame times inside and outside to selftest_room.json.

Every 20 to 45 s an operator or an engineer comes out of the control room door, walks round the
equipment to two to four units (the ones in alarm first), stops by each one with a clipboard and
writes a note about it: the alarm, the error, or its temperature, pressure, power or duty. A bubble
over the person shows the note, and then the person walks back in. At most four people are out at
once.

Every 35 to 70 s a maintenance team comes out too, walks to a unit (the ones in alarm or in error
first), sets four cones and red tape round the place of the job, and works there for 30 to 50 s:
welding (a blue arc that comes and goes, sparks and the crackle of the arc, with a second person on
fire watch holding an extinguisher), grinding (a fan of orange sparks and the whine of the disc),
hammering (the swing of the hammer and the clank of each blow) or tightening flange bolts (the
clicks of a ratchet). Then the team takes the cones away and walks back in. At most two jobs go on
at once, and the sounds are made in the window, like the sounds of the plant.

Everyone on the plant wears PPE: a hard hat (white for engineers, the yellow one of the worker
model for operators and maintenance), safety glasses, gloves and a high-visibility vest with
reflective bands. The welder wears a welding mask, a leather apron and leather gloves; whoever
grinds wears a face shield over the glasses; whoever grinds or hammers wears ear muffs. The people
come in seven skin tones, from very light to very dark, dealt in turn so that every group of seven
has one of each.

In the realistic style the characters already wear their hard hats, glasses and coveralls (one of
them also wears gloves, goggles, a radio and a tool belt), so the window adds only what a task
needs: the welding mask, the face shield and the ear muffs. Operators wear orange, red or royal
blue coveralls, maintenance wears navy, grey or green, and engineers wear khaki, grey or royal blue.
The people come in seven skin tones there too.

K shows the Rounds and maintenance panel with the last notes and jobs. `--rounds` opens that panel
at start, `--capture-after=<s>` waits s seconds before the pictures so that the rounds and the jobs
have started, and `--capture-focus=<tag>` centres the pictures on a unit.

## The mascot

The Mascot list of the environment panel puts a pet out at the plant: a Shiba Inu, named Luna by
default, or a calico cat, named Bigode. The dog lives in a wooden doghouse beside the door of the
first control room, with its name on the bone over the door. By day it sits at the door, later lies down for a nap, and now and then takes a few steps round
the house. When an operator or an engineer of the rounds walks by, it gets up, wags its tail and
follows them for a while, galloping to catch up, then goes back to its house. At night and in the
rain it stays inside. The name field sets the name on the house and on the badge, and with PPE on it
wears a small hard hat, a high-visibility vest and a collar with its badge ("MASCOTE"). The mascot
belongs to the plant: DWSIM keeps it in the flowsheet's site, and undo takes a change back.
`--mascot=<id|none>` sets it for one run, and `--selftest-item=mascot` takes pictures of the pet
standing, sitting, lying, galloping and walking (`--mascot-sit=` tries other measures for sitting).

The cat lives in a cat house, but by day it roams the whole plant, now and then dashes off at a run,
and when an operator or an engineer of the rounds comes by it walks right in front of them for a
while; at night and in the rain it goes back to its house. With PPE on it wears the collar and the badge, and a
hard hat that falls off the first time it runs and stays on the ground where it fell. The cat is
"Rigged and animated Cat" by JonasDichelle (Blend Swap #86110, CC-BY 3.0), exported from its .blend
by `tools/cat_export.py`, run inside Blender, which keeps the walk and the run and adds an idle with
the tail swaying, all baked from the rig's controllers. Its fur is particle hair, which glTF does not
carry, so the body shows its painted coat. `tools/cat_gear.py` then makes the images JPEGs next to
the model and writes `cat.json` with the scale to metres, the height of the feet and where the hat
and the collar go. Its rig has no master bone, so the cat does not sit or lie down.

    blender -b cat.blend --python tools/cat_export.py -- cat_raw.glb
    python -I tools/cat_gear.py cat_raw.glb assets/models/realistic/pets/cat.glb

The doghouse (`doghouse.glb`) and the cat house (`cathouse.glb`, with a cat's ears on its roof and
a cat's face for a door, on legs) were made with Meshy and reduced by `tools/simplify.gd` and
`tools/pack_model.py` like the vehicles; without the doghouse the window draws a plain one. Each
house goes beside the door of the control room, the dog's on one side and the cat's on the other, at
the first place there that is clear of the site's objects and of the equipment, with the pet's name
on it.

The Shiba Inu is the dog of the Quaternius Ultimate Animated Animal Pack, with its own mesh, weights
and animations (walk, gallop, sniffing, looking about). `tools/pet_gear.py` gives it the vest (the
node "Vest", a band round the trunk skinned to the bones of the trunk) and writes
`shiba-animations.json` with the scale to metres and where the hard hat and the collar go. The
pack's animals are low-poly and flat-shaded, so the tool rounds the body with one step of Loop
subdivision (the weights carried along) and gives it smooth normals. The pack's paws hang on the
feet of its IK chains, so the tool gives their weight to the lower legs.
Sitting and lying are poses the window works out on top of the animation from the dog's own
measures (`POSES` and `_rest_pose` in `scripts/mascot.gd`): the hips go down, the trunk rises until
the front legs reach the ground, and the hind legs fold by two-bone IK with the hocks on the ground.

    python -I tools/pet_gear.py ShibaInu.glb assets/models/realistic/pets/shiba-animations.glb --front +z --height 0.45

Other dogs can be made with Meshy, standing on four legs, and put on the Shiba's skeleton by
`tools/rig_animal.py`, which moves the skeleton's joints to the pet along and up the body instead of
stretching the pet, turns a head that looks aside straight (`--head-turn auto`) and gives the pet a
vest of its own. Luna, a Yorkshire made that way (`luna.glb`), stays out of the list until her
sitting pose looks right.

    python -I tools/rig_animal.py ShibaInu.glb pet.glb assets/models/realistic/pets/<id>.glb --front -x --skeleton-front +z --height 0.28 --head-turn auto

## Realistic people

The realistic people are characters made with Meshy (meshy.ai), standing in an A-pose, that
`tools/rig_person.py` puts on the skeleton of the mannequin of the Quaternius Universal Animation
Library, so they play that library's animations (walk, jog, idle, kneeling at a repair, interact,
a swing, a torch held up). The tool needs Python with numpy and Pillow:

    python -I tools/rig_person.py UAL1_Standard.glb character.glb assets/models/realistic/people/<name>.glb

It turns the mannequin's arms and legs to the character's pose and gives every vertex the bone
weights of the nearest parts of the mannequin. It also writes `<name>_mask.png` (red on the
coverall, green on the bare skin), which the shader `shaders/person.gdshader` uses to recolour the
coverall and the skin. The shader also lights the person itself: the light wraps past the line
where the cloth and the skin turn away from the sun, the shadows a person casts on itself take
away only 70 % of the sunlight, and the cloth, the skin and the gloves are matt and not metal, so the
people don't look like plastic. It writes the measures the window reads to `<name>.json`: the mean colours of the coverall and of
the skin, the tip of the nose and the half width of the head. `REAL_PEOPLE` in `scripts/people.gd`
lists the characters with their roles, the protective equipment they wear and their height.
For the normal file, use the remeshed character of about 10 000 triangles. The original of a
million triangles goes through `tools/simplify.gd` first (see the `-hi` files below).

Meshy's "animate" download of a character comes rigged already, with a skeleton of its own. When such
a character stands with its hands close to its hips, the nearest parts of the mannequin give its
hands the weights of the thighs, and the hands twist as it walks. In that case, rig it with
`--regions-from-skin`: each vertex then takes weights only from the mannequin's vertices of the same
region (an arm, a leg or the rest of the body), as the character's own skin tells. operator-c was
rigged this way; when only the remeshed character exists, its `-hi` file is the same mesh with
textures of 2048 x 2048 (`--tex 2048`), as for operator-b.

The realistic vehicles come from Meshy with 2 to 4 million triangles. `tools/simplify.gd` brings a
model down with the LOD generator of Godot, which halves the triangles at each level, and
`tools/pack_model.py` turns it to face +z, puts it on the ground and scales it to its real length,
width and height. The `-hi` file is the level of about 100 000 triangles, and the normal file the
next one, about 50 000 (40 000 for the pickup). The levels below it tear the panels and the wheels
of a vehicle, because the generator moves the vertices along the seams of the texture. The normal
file keeps the textures of its folder, whose brand marks were painted out, since every level has the
UVs of the original:

    godot --headless --path . -s tools/simplify.gd -- model.glb model.bin 50000
    python -I tools/pack_model.py model.glb model.bin <scratch folder>/<name>.glb --front=-x --length 9 --width 2.9 --height 3.5

and only the new `<name>.glb` goes into assets/models/realistic/vehicles.

`--selftest-item=vehicles` saves a picture close to each kind of vehicle of the site, one of the
whole site from high up and one of the edge of the woods.

A tree from Meshy has a crown of thousands of loose pieces, and `tools/simplify.gd` stops at about
80 000 triangles for it (a dense crown, like the mango tree's, stops at over 300 000). The eucalyptus
keeps that mesh as its `-hi` file. `tools/tree_cards.py` draws the full model from the front and
from the side into the light version: two crossed cards cut out by their alpha, 8 triangles in all.
A dense crown gets 4 cards at 45 degrees and 2048 px (`--views 4 --px 2048`) as its `-hi` file
instead of the heavy mesh. The tool also draws the crown from above on a level card, "Shadow", which
the window draws only into the shadows: a tree on cards casts the round shadow of its crown and not
the cross of its cards. The pictures are saved as lossy WebP, a tenth of the size of a PNG. The woods and the rows draw hundreds of these cards in one MultiMesh. A single
tree in the High quality shows the full mesh up to 60 m away and the cards beyond, and the
vehicles switch the same way from their -hi files to their light ones.

    godot --headless --path . -s tools/simplify.gd -- tree.glb tree.bin 30000
    python -I tools/pack_model.py tree.glb tree.bin assets/models/realistic/trees/<name>-hi.glb --front +z --height 25 --width 11 --length 9 --tex 2048
    python -I tools/tree_cards.py assets/models/realistic/trees/<name>-hi.glb assets/models/realistic/trees/<name>.glb

A plant of millions of triangles is too much for the simplifier and for drawing in Python, so
`tools/bake_cards.gd` draws its full model on the graphics card (it needs a window): the side views
and the view from above, against a clear background. `tree_cards.py --pictures` then makes the cards
from those pictures, no taller than `--px`, their colours scaled by `--tone` (the window lights the
cards again). The shrub was made so; the grass clump, simplified to 480 000 triangles, was drawn by
`tree_cards.py` itself on three cards.

    godot --path . -s tools/bake_cards.gd -- shrub.glb pic 1.0 4 768
    python -I tools/tree_cards.py --pictures pic assets/models/realistic/plants/shrub.glb --px 400 --tone 0.62

Each realistic model has a `-hi` file next to it: the same character or vehicle with more triangles
(about 60 000 for a person, 100 000 for a vehicle) and textures of 2048 x 2048. The window loads
them when the Quality is High, and Godot's automatic LODs keep the far ones light. The tools write
the textures as JPEG files next to the model (`<name>_color.jpg`, `_mr.jpg`, `_normal.jpg`), so the
repository holds each image once. For a `-hi` person, simplify the original Meshy model (not the
remeshed one) to 60 000 triangles, pack it with `--front +z --length <its depth> --tex 2048 --embed`
and rig that with `--tex 2048`.

## Crew and inspections

The people of the rounds are the crew of the plant (`CrewSettings` in SolidCraft, saved with the
flowsheet as `Plant3DCrew`): a flowsheet starts with four named people, one for each realistic
character, and the scene carries them as `crew`. The Rounds panel (K, `scripts/crew.gd`) lists them;
a change of a name, a role, a character or a colour of coverall goes to DWSIM as `crew.edit`, and a
round sends out a member who isn't out already. The Inspection row of the panel, or DWSIM with
`inspect.start` {id, member, units}, sends a member to units (all of them when the list is empty),
nearest first from the door; back in, the window sends `inspect.report` {id, member, entries: [{id,
note}], seconds, distance}, and DWSIM keeps the report with the flowsheet (`Plant3DInspections`, the
last 50). The FluentAPI (`Plant3D.Of(flowsheet).Crew`) lists and changes the crew, and `Inspect`
walks the inspection in the open window and waits for the report, or works it out at once without the
window (`Inspections.Simulate`: the way from the control room, nearest first, 30 % longer than the
straight lines at 1.3 m/s, plus 6.5 s at each unit). The assistant's routes are `crew`, `crew_edit`,
`crew_inspect` and `crew_inspections`. `--selftest-item=crew` checks the panel, the rounds of the
crew and an inspection.

## Company logo

The Company logo row of the Settings panel takes a picture (PNG, JPEG or WebP) as the logo of the
user's company (`scripts/company_logo.gd`). The window keeps a copy of it, at 1024 px at most, in
`user://company_logo.png`, and keeps where it goes in its settings. The realistic people wear it on
the back, between the shoulder blades, and on the left chest pocket of the coverall: the mesh that
the gloves are marked on (`people.gd`) also carries where each vertex is at rest (UV2) and how much it
faces forward (the green of the vertex colour), and `shaders/person.gdshader` projects the logo from
behind and from the front onto the cloth, through the global uniforms `company_logo`,
`company_logo_on` and `company_logo_aspect` (project settings, `shader_globals`). Each tank shows it
on a thin band of the curve of its shell, 12 mm out from it, on the side that faces out of the plant.
`--selftest-item=logo --logo-file=<picture>` takes a picture as the logo in a plant with a tank and
saves pictures of the tank and of the four realistic characters from the front and from behind.

`tools/ual_animations.py` keeps the animations the window uses in
`assets/models/realistic/people/animations.glb`, which all the characters share.

`--selftest-item=people` sends out three rounds and two maintenance jobs, waits
`--people-wait=<s>` seconds (16 by default) and saves a picture close to each person.

## Licences

The window is part of DWSIM (GPL 3). The Godot Engine is MIT licensed; `licenses/` holds its
licence and the notices of the third-party code it includes, and every export carries them.
Only CC0 assets go into this project (see `assets/CREDITS.md`). The realistic characters and
vehicles were made for DWSIM with a paid Meshy plan, which gives their ownership to the maker, and
they are released here under CC0 as well.
