# DWSIM 3D: the Flowsheet as a 3D Plant

DWSIM 3D shows the flowsheet as a 3D plant in a window of its own, and the window stays in step with the flowsheet while you work. It is part of DWSIM in both interfaces and on Windows, Linux and macOS, and it does not need SolidCraft: DWSIM sizes the equipment from the simulation, as it does for the 3D plant model, and the window draws it with a game engine (Godot), with lights, shadows, weather and sound. Besides looking at the plant, you can arrange the equipment, build the flowsheet in 3D, record a video that flies over the plant, and build the site around the plant, whose costs and materials can go into the Techno-Economic Analysis and the Life Cycle Assessment.

#### Opening the window

CAD Tools \> 3D Designer/Viewer opens the window for the flowsheet in front of you. DWSIM starts the window as a separate program and talks to it over a local connection, so if the window closes or fails, DWSIM keeps working and the menu opens it again. The window closes when you close the flowsheet. The window uses Vulkan (and Metal on Apple Silicon Macs); if the computer does not have Vulkan, as in some virtual machines, it uses OpenGL with fewer effects.




![The 3D window with the Natural Gas Processing Unit sample in edit mode. The left bar and the bottom bar meet at the bottom left corner, the card of the selected compressor is at the top right, the Place panel for exact coordinates is at the bottom right, and the Settings panel, folded to its title, is above the bottom bar.](images/screens_3d/window.png)

*The 3D window with the Natural Gas Processing Unit sample in edit mode. The left bar and the bottom bar meet at the bottom left corner, the card of the selected compressor is at the top right, the Place panel for exact coordinates is at the bottom right, and the Settings panel, folded to its title, is above the bottom bar.*



DWSIM sizes each item from the simulation: vessels and columns from their diameters and heights, heat exchangers from their area, pumps, compressors and expanders from their power, and reactors from their volume. The material streams become pipes that run over a pipe rack, an energy stream is a spinning golden bolt with dashed links to the nozzles it joins, a logical block (adjust, specification, recycle) is a sphere with two rings on a pole, and a controller is an old computer cabinet with blinking lamps. A CAPE-OPEN column, such as a ChemSep column, is drawn as a column with its condenser, its reboiler and its platforms, with a diameter estimated from its feed. The unit operations of the extensions are blocks of their size, unless they draw themselves (see Unit operations that draw themselves, below).

#### The bars, the menus and the search

The window keeps its tools in two bars of icons, in the manner of Stellarium and of city-building games: one bar runs down the left edge and the other along the bottom, and they meet at the bottom left corner. The button in the corner hides both bars and shows them again. When you rest the mouse on an icon, a tip gives its name and its key. An icon either does its job at once or opens a menu beside the bar. Only one menu stays open at a time, and Esc or a click outside closes it. A strip at the top left gives the name of the flowsheet, how many items and lines it has, the warnings, the mode of the window and a button for the DWSIM Assistant.

- **The left bar:** It holds what you put in the scene or show in it. **Equipment** (P) lists the groups of the DWSIM palette, **Site** (U) lists the categories of the objects of the site, **Layers** turns the labels, the values, the live gauges, the insulation, the pipe rack, the grid and the animation on and off, and **Surroundings** switches between noon and night, steps through the weather and turns the sound on and off.

- **The bottom bar:** It holds what you do now. The lock switches the edit mode on and off (F3). **Selection** opens the editor of the selected item, frames it, asks the DWSIM Assistant about it, turns it, raises it or lowers it, and **View** has the isometric views, the plan, the front, the side, the turns of 90 degrees and the zoom. The next icons let you walk the plant as a field operator (F2), start the flyby (B), follow a person (J) and chat with the DWSIM Assistant (F12). The last icons fold the panels down to their titles, open the search (Ctrl+K) and open the list of the keys and of the mouse (F1).

- **The menus with tiles:** In the Equipment and Site menus, when the mouse passes over a group, a panel of tiles opens beside the menu, with a picture and the name of each object, and in the Site menu its cost too. When you click a tile, the menus close, the object comes to the mouse, and a strip at the bottom of the window says what the tool in hand does. Esc or the right button puts the tool down.

- **The Settings panel:** The panel above the bottom bar holds the settings that need a value: the hour, the day cycle, the weather, the quality of the picture, the labels, the HDR display, the sound, the flow on the pipes, the flyby stop, and the rows of the plant model, of the point cloud and of the field station. A click on its title folds it and unfolds it.




![The Equipment menu with the Exchangers group open. The box at the top of the menu searches the palette by name or by function.](images/screens_3d/equipment_menu.png)

*The Equipment menu with the Exchangers group open. The box at the top of the menu searches the palette by name or by function.*



**The search:** Ctrl+K, or the magnifier of the bottom bar, opens a box at the top of the window. As you type, the box lists the commands of all the menus, with the menu that holds each one and its key, the groups and the objects of the palette, and the objects of the plant by their tags. The arrow keys move through the list, and Enter or a click runs the line that is lit. A command runs, a group opens the Equipment menu on it, an object of the palette comes to the mouse to be placed, and a tag selects its object and centres the view on it. When the layout is locked, the commands that would change it are marked (edit mode), and they only tell you how to unlock the layout. Esc clears the box first and then closes it.




![The search for exch: the exchangers of the palette, each with its group, marked (edit mode) because the layout is locked.](images/screens_3d/search.png)

*The search for exch: the exchangers of the palette, each with its group, marked (edit mode) because the layout is locked.*



**Simulation mode and edit mode:** The window opens in simulation mode, with the layout locked, so that a click or a drag can’t move the equipment by accident. In this mode you look around, select items, open their editors, walk the plant and use every tool that doesn’t change it. F3, the lock of the bottom bar or the mode button of the top strip switch to edit mode, where you move, add, connect and delete equipment and build the site. The top strip says which mode is on, and if you try to change the plant in simulation mode, the window tells you how to unlock it. A field station and a screen of the control room always stay in simulation mode.

**Language:** The window follows the language of DWSIM. When DWSIM runs in Portuguese, the menus, the panels, the help and the messages of the window are in Portuguese. The names of the equipment and of their properties come from DWSIM as they are, and so do the texts that DWSIM itself writes for the window, such as the status of the digital twin, the instructions of a round, the legend of a flare study and the warnings of the field. These texts stay in English.

#### The plot plan

When DWSIM places the equipment for the first time, it keeps the columns and rows of the flowsheet drawing and packs them close together, so that the plant looks like the plot plan of a real plant. The layout leaves room for the people and the vehicles that have to reach the equipment:

- **Walkways:** there are at least 3 m of clear space between two items, so that people and a forklift can reach every item.

- **Access lanes:** if the plant is longer than 25 m in one direction, DWSIM opens access lanes 6 m wide across it, one for every 40 m of plant, so that a fire truck or a mobile crane can get in.

- **Pipes overhead:** when a pipe would run low across a walkway or a lane, DWSIM lifts it so that it leaves 2.5 m of headroom over the walkways and 5 m over the lanes. The legs that go down into the nozzles stay where they are.

- **Pipe supports:** the pipes that do not run on the pipe rack stand on steel supports on a 6 m grid, and when several pipes run side by side, they share one frame with a crossbar. The supports do not stand on the items, on the rack or in the lanes.

This arrangement is only a start. When you move an item, DWSIM keeps the place you gave it, and it routes the pipes and places the supports again around it.




![The Natural Gas Processing Unit with Turbo-Expansion sample in the 3D window: the walkways between the items, the pipes lifted over them, and the supports that carry the pipes that leave the rack.](images/screens_3d/layout.jpg)

*The Natural Gas Processing Unit with Turbo-Expansion sample in the 3D window: the walkways between the items, the pipes lifted over them, and the supports that carry the pipes that leave the rack.*



#### Unit operations that draw themselves

A unit operation of an extension can bring a 3D model of its own, and then the window draws that model in the place of the block of the operation. The Pipe Network of DWSIM Plus (Patreon) does this when its nodes have plant positions: its pipes, hydrants, monitors, pumps, reservoirs, protected tanks and buildings appear where its designer put them, centred on the block. If the nodes of a network do not have plant positions, the network stays a block.

The window shows this model read-only. When you click any part of it, the window selects the whole operation, so a drag moves it and T turns it as one piece. A double click opens the editor of the operation, where you change its pipes, nodes and equipment, and the 3D view follows the changes you make there.




![The Pipe Network - Fire Water Network sample in the 3D window: the network is drawn inside its block and selected as one item.](images/screens_3d/network.jpg)

*The Pipe Network - Fire Water Network sample in the 3D window: the network is drawn inside its block and selected as one item.*



#### Views and keys

The camera keeps to fixed views, as in a technical drawing, so that the plant always reads the same way. With the mouse over an item or a line, the window outlines it and shows its tag and its size.

- **Views:** keys 1 to 4 give the four isometric views, 5 the plan, and 6 and 7 the front and the right side. Q and E turn the view by 90 degrees, and F fits the whole plant.

- **Mouse:** a left click selects an item (Ctrl adds to the selection), and a double click opens its editor. The right button turns the view, the middle button (or Shift and the right button) moves it, and the wheel zooms. When you drag the ground with the left button, the view moves, and with Shift or Alt it turns. Shift+F frames the selection. Only the selected items show their tags, so that the tags don’t crowd the plant, and L, or All labels in the Layers menu, shows the tags of every item.

- **Layers:** the Layers menu of the left bar, and its keys, show or hide the tags of every item (L), the values on the plant (V), the live gauges and the labels of the twin (H), the insulation (I), the pipe rack (R), the grid (G) and the animation (A). O shows or hides the site around the plant, and F1 opens the list of the keys and of the mouse, grouped by what they do.

**Labels that make room:** When the tags or the values crowd the plant, the window moves the labels apart, so that they don’t cover each other or the panels, and it hides the labels that don’t find room. In that case a button with the number of hidden labels appears in the bottom bar. Its menu lists them, and when you click a line, the window selects the object and centres the view on it, or brings the view closer to the place of the label.




![The values on the plant (V) with the view zoomed out. The button with the number in the bottom bar lists the labels that didn’t find room.](images/screens_3d/hidden_labels.png)

*The values on the plant (V) with the view zoomed out. The button with the number in the bottom bar lists the labels that didn’t find room.*



#### How the window follows the flowsheet

The objects and their connections are the same in the 2D drawing and in the 3D window. When you add, connect, rename or delete an object in the drawing, the 3D plant changes a moment later, and when you do the same in the 3D window, the drawing changes too. A selection in one of them selects the same object in the other one, and new results update the plant after each calculation. The positions are separate: when you move an icon in the drawing, the equipment stays where it is in 3D, and the other way round. When an object does not have a place in 3D yet, DWSIM places it from the drawing, near the objects it is connected to.

The arrangement of the equipment is saved in the simulation file, and it is the same arrangement that Export 3D Plant Model uses, so the plant you arrange in the 3D window is the plant that SolidCraft builds. The site you build round it goes into the plot plan, and its buildings, walls, roads and paving go into the SolidCraft model as simple solids.

#### Arranging the equipment and building the flowsheet

The tools of this section change the plant, so they work in edit mode (F3). Most of them are also rows of the Equipment and Selection menus.

- **Moving:** drag an item to move it over the ground on a 0.5 m grid (Alt moves it freely). The arrow keys nudge the selection by 0.5 m (with Shift, 0.1 m), Page Up and Page Down raise and lower it, and T and Shift+T turn it by a quarter turn. The Place panel takes exact coordinates and lines several items up.

- **Adding:** P opens the Equipment menu. Pick the object on the tiles of its group, or type part of its name or of its function in the box at the top of the menu (when the search leaves a single object, Enter takes it), and then click on the ground. The groups are those of the DWSIM palette, with the built-in equipment and the logical blocks, and the unit operations of the extensions that DWSIM loaded are in the group of their class, as in the 2D palette. The new object also appears in the 2D drawing next to the others.

- **Connecting:** C shows the nozzles of every item, green for outlets, blue for inlets, orange for energy and grey for the ones in use. If you click a nozzle and then a nozzle of another item, DWSIM joins them with a new stream; if you click the ground instead, it makes a feed (from an inlet) or a product (from an outlet).

- **Deleting and renaming:** Delete removes the selection from the flowsheet, and the Tag field of the Place panel renames an item.

- **Editors:** a double click (or Enter) opens the editor of the item in a floating window that stays above the 3D view, the same editor that the flowsheet window shows.

- **Undo:** Ctrl+Z and Ctrl+Y undo and redo what you did in the 3D window, step by step.

#### Environment

The Settings panel sets the hour of the day (or lets a day pass in 4 minutes), the weather, the quality of the picture and the sound, and the window keeps these settings between runs. In the Surroundings menu of the left bar, N jumps between noon and night, W steps through the weather and M turns the sound off and on.

- **Day and night:** the sun follows the hour, and the moon and the stars light the night. At night the lamp posts come on, the windows of the buildings light up, and a red warning light blinks on top of every item taller than 15 m.

- **Weather:** clear, cloudy, rain, storm with lightning, snow and fog. Rain darkens and wets the ground, snow whitens it, and the wind leans the rain and the snow. The ambient sounds follow the hour and the weather.

- **Quality:** Low, Medium and High trade detail for speed. Medium and High add ambient occlusion and bloom, and High adds antialiasing, indirect light and larger shadows.

- **Bloom and HDR:** lamps, lit windows, flames, the welding arc and alarms are brighter than the sunlit ground, so they glow. If the display and the system have HDR turned on, the HDR display option sends the picture in high dynamic range, so these lights can be brighter than white; otherwise the option is greyed out.

- **Company logo:** Choose in the Company logo row takes a picture of your company’s logo (PNG, JPEG or WebP, best with a transparent background). The realistic people then wear it on the back and on the chest pocket of their coveralls, and each tank shows it on the side of its shell that faces out of the plant. The Coveralls and Tanks boxes turn each place off, Remove takes the logo away, and the window keeps a copy of the picture between runs.




![The same plant and its site at 21:00, with the lamp posts, the lit windows and the warning lights glowing.](images/screens_3d/night.jpg)

*The same plant and its site at 21:00, with the lamp posts, the lit windows and the warning lights glowing.*



#### A living plant

- **Flow:** dashes run along every pipe in the direction of the flow, at a pace that follows the velocity of the stream.

- **Dynamic simulations:** while a dynamic simulation runs, the values on the plant (V) and the card of the selected item follow the simulation.

- **Alarms and errors:** when a gauge goes into alarm, it blinks in red together with the object it measures, and an object with an error turns orange.

- **Fire and steam:** a fired heater smokes from its stack and glows at its burners, a flare burns with a flame and smoke, and a cooling tower gives off a plume of steam.

- **Sound:** pumps hum, compressors and expanders whine, and burners and flares roar. You hear the equipment near the middle of the view.

#### Colouring the plant by a process variable

Shift+V, or Colour the plant by a process variable in the Layers menu, colours each line by a value of the stream that it carries: temperature, pressure, vapor fraction, mass flow, velocity, density, or the mole or mass fraction of a compound that you choose. When the plant is coloured by temperature or pressure, the equipment takes the colour of its operating conditions, which DWSIM reads from its first outlet stream. With the other variables the equipment fades behind the lines, and a line that doesn’t carry a stream turns grey.




![The plant coloured by temperature: the hot lines and equipment are red, the cold ones are blue, and the panel at the bottom left shows the scale.](images/screens_3d/colour_temperature.jpg)

*The plant coloured by temperature: the hot lines and equipment are red, the cold ones are blue, and the panel at the bottom left shows the scale.*



- **The scale:** temperature and pressure run from blue through grey to red, with the grey at 25 °C and 1 atm, so that you can tell the hot lines from the cold ones and the pressure from the vacuum at a glance. The other variables run from a light to a dark blue. Mass flow starts on a logarithmic scale, because the flows of a plant often span several orders of magnitude, and the Log box turns that scale on or off for the other variables that can’t be negative.

- **The range:** the scale runs from the lowest to the highest value of the plant. If you type a bottom or a top in the panel, in the units of the flowsheet, the scale keeps them, and Auto takes it back to the range of the plant.

- **Reading a value:** when you hover over a line or an item, the card under the pointer adds its value. The insulation hides while the mode is on, so that you can see the colour of the lines.

- **Dynamic simulations:** while a dynamic simulation runs, the colours follow the new values, and the velocity is the one in the pipe that the window draws.

- **Saving and scripts:** DWSIM saves the mode with the simulation, and the window takes it again when it opens, also when it records a flyby. In a script, Plant3D.Of(fs).Colour sets the mode (By, ByFraction, Range, Log and Off) and reads the value that colours each line (Values).




![The lines coloured by the mole fraction of ethanol, with the equipment faded behind them.](images/screens_3d/colour_fraction.jpg)

*The lines coloured by the mole fraction of ethanol, with the equipment faded behind them.*



#### Spacing between the equipment

X, or Spacing check between the equipment in the Layers menu, checks the minimum distances between the equipment and between the equipment and the site. DWSIM gives each item a class from its unit operation and its size (fired heater, compressor, pump, reactor, column, vessel, heat exchanger, air cooler, tank, pressure storage, flare, cooling tower and pipe rack) and each site object a class too (occupied building, other building, road and fence). A table of typical distances between the classes, taken from public practice, says how far apart they have to stand, measured edge to edge on the plan. When two of them are closer than that, a red line joins their closest points, with the distance there is and the one the table asks for.




![The spacing check while a pump is dragged: the amber lines show the pairs that would be too close, and the panel lists the pairs and edits the table.](images/screens_3d/spacing.jpg)

*The spacing check while a pump is dragged: the amber lines show the pairs that would be too close, and the panel lists the pairs and edits the table.*



- **While you drag:** in edit mode, the window measures the items you drag against their neighbours on each frame and draws the pairs that would be too close in amber. When you drop them, DWSIM checks the plant again, and its result is the one that counts.

- **The table:** the panel at the bottom left lists the pairs (a click frames them), sets the distance of a pair of classes or gives it back the default, and changes the class of the selected item or leaves it out of the check. The typical distances are a starting point: replace them with the distances of your company or of the standard of the project. In a script, Plant3D.Of(fs).Spacing sets the distances and the classes, checks the plant, and exports and imports the table as CSV.

- **Flowsheet Check:** once the plant was arranged in the 3D window, the Flowsheet Check lists the pairs that are too close as well.

#### Maintenance envelopes, laydown areas and crane pads

Shift+X, or Maintenance envelopes and crane pads in the Layers menu, shows the room that the maintenance of the plant needs. DWSIM reserves an envelope for each job from the template and the size of the item: the tube bundle of a shell and tube exchanger comes out on the channel side, the tubes of an air cooler along its length, the rotor and the motor of a pump or a compressor on the driver side, and the internals of a column and the catalyst of a reactor go down to a drop zone at grade. Filters get the room to withdraw their elements, and valves on lines from 8 in get the room to lift them out. An envelope is green when it is clear and red when an item, a line or a building of the site stands in it, and its label says what is in the way. The lines of the item itself don’t count, because they connect to its nozzles.




![The maintenance layer: the envelopes of the pump and the exchanger, the laydown areas in amber, and the crane pad for the tube bundle with the hook’s way from the pad to the lift.](images/screens_3d/maintenance.jpg)

*The maintenance layer: the envelopes of the pump and the exchanger, the laydown areas in amber, and the crane pad for the tube bundle with the hook’s way from the pad to the lift.*



- **Laydown areas:** DWSIM proposes a laydown area beside each group of equipment, long enough for the largest piece of the group to come out, on the first side that is clear. In edit mode you can drag a laydown area to another place, and DWSIM keeps it there.

- **Access:** a vehicle 3 m wide has to reach each drop zone, bundle and laydown area from a road of the site, without going through items, buildings, fences or walls. A road that crosses a fence is its gate. When the site doesn’t have roads, the vehicle comes from the edge of the plant. The places that a vehicle doesn’t reach turn red.

- **Crane pads:** each heavy lift (a tube bundle, a compressor rotor, the internals of a column or the catalyst of a reactor) gets a crane pad of 8 by 8 m on free ground within the working radius of the crane, 20 m by default, and reachable from a road. The blue line shows the hook’s way: up from the pad, over at the height of the tallest thing between the pad and the lift plus 3 m of room, and down to the lift. A lift turns red when something stands over it, when that swing is higher than the crane’s highest hook (40 m by default), or when the pad is beyond the working radius. You can drag a pad to another place in edit mode. DWSIM doesn’t check the crane’s capacity, because it doesn’t know the weights of the equipment.

- **The panel:** the panel at the bottom left lists the places that need room or access first. When you pick an envelope, Other side turns it to the other side of its item, and Leave out takes it out of the plant when the team does that job another way. The list next to them brings back an envelope that you left out, and the crane’s working radius and highest hook are set below.

- **Scripts and the assistant:** Plant3D.Of(fs).Maintenance lists the envelopes, the laydown areas, the access and the crane pads, and turns, leaves out and places them. The AI assistant reads and changes the same through its spacing, maintenance and maintenance_edit tools.

- **The window’s own site:** while the window draws a site of its own (the fence, the road, the control room and the vehicles) because you haven’t adopted one, DWSIM counts that site for the laydown areas, the access and the crane pads, as it counts a site that you adopted.

#### Measuring and the section box

Shift+M, or Measure between two points of the plant in the Layers menu, measures on the plant. Click where the measure starts and where it ends: each click puts a point on the surface under the pointer (an item, a line, a structure or a building of the site, or the ground where nothing else is). The window draws the distance with its horizontal and vertical legs, and the panel at the bottom left gives both points in the plant’s frame, the distance, its horizontal part with its east and north parts, and the difference in height. A third click starts a new measure, and Esc or a right click ends the measuring.




![A measure between a valve platform and a level controller: the distance, its horizontal and vertical legs, and both points in the panel.](images/screens_3d/measure.jpg)

*A measure between a valve platform and a level controller: the distance, its horizontal and vertical legs, and both points in the panel.*



Shift+S, or Section box in the Layers menu, cuts the plant with a box, so that you can see the inside of a unit, one level of a structure or the pipes behind a vessel. The box starts round the whole plant, and the panel moves each of its six faces. Fit to the selection puts it round the selected equipment, 2 m beyond it, and Whole plant puts it back round the plant. The window cuts the parts on the video card and paints their inside in orange, so that a cut vessel or pipe reads as solid. The labels and the parts with materials of their own, such as glass and people, show only while they stand inside the box, and the point clouds take the same box as their cut. While the box is on, a measure lands only on what the box shows, and the box follows the changes of the plant until you turn it off.




![The plant cut at 2.5 m by the section box: the vessels and the pipes show their inside in orange.](images/screens_3d/section.jpg)

*The plant cut at 2.5 m by the section box: the vessels and the pipes show their inside in orange.*



#### Exporting the plant

Export the plant in the bottom bar writes the plant to a file for other programs, or for people who don’t have DWSIM. The file goes next to the simulation by default, and you choose one of three formats:

- **3D model (glTF, .glb):** the plant as it is drawn, with its equipment, lines, pipe rack, insulation, plant model, structures and site. Each item and line is a node named by its tag, and it carries its kind and the values of its card as glTF extras. Blender, web viewers, game engines and PowerPoint read it.

- **IFC 4 model (.ifc):** each item and line becomes an IFC element of its kind (a pump, a compressor, a heat exchanger, a tank, a valve or a pipe segment, else a proxy), with its triangles in metres in the plant’s frame, its colours, and a property set named DWSIM with its tag, its kind and the values of its card. The pipe rack, the structures and the buildings of the site come as proxies. Navisworks, Revit, BIMcollab and other IFC viewers open it.

- **Web page for any browser (.html):** one file with the plant inside and a small viewer of its own, which opens in any browser without DWSIM and without the network. Drag to turn the plant, right-drag to move it and use the wheel to zoom. A click on an item shows its card.




![The exported web page in a browser: a click on V-200 shows its card.](images/screens_3d/web_page.jpg)

*The exported web page in a browser: a click on V-200 shows its card.*



In a script, Plant3D.Of(fs).Export(path) writes the same files without opening the window, by the extension of the path, and the AI assistant does it with its dwsim_3d_export tool.

The trees, vehicles and people around the plant stay out of the GLB and the web page, because they make the files several times larger. If you want them, tick **Include the trees, vehicles and people around the plant** in the save dialog. The CAD Tools menu of the flowsheet has the same export as **Export 3D Plant (GLB, IFC, Web Page)**, and its save dialog offers each format with or without the surroundings. DWSIM writes the file in the background and tells you in the log when it is ready.

#### Construction sequence (4D)

Shift+C, or **Construction sequence (4D)** in the Layers menu, shows the plant on a date of its construction. DWSIM proposes the sequence in six stages over the construction period: the period of the techno-economic analysis (TEA) when the flowsheet has one, else 24 months.

- **Site preparation and foundations:** from the start to 20 % of the period: the site, its buildings and its props.

- **Steel structures and pipe racks:** from 12 % to 40 %: the pipe racks and the access structures.

- **Equipment setting:** from 30 % to 62 %: the equipment one after another, largest first.

- **Piping and instruments:** from 45 % to 82 %: the lines after the equipment they join, then the control valves and the instruments.

- **Insulation and painting:** from 72 % to 92 %: the insulation.

- **Commissioning:** from 90 % to the end.

The slider of the panel picks the day, and **Play** runs it forward at a week, a month or three months a second. An item that is finished shows as usual, an equipment under construction has a translucent orange box round it, a line under construction is orange, and an item that hasn’t started is hidden. The panel shows the date, the stage, the share of the equipment and lines finished and, when the flowsheet has a TEA analysis, the cost to date. The cost spreads the purchased price of each equipment over its days and the rest of the capital over the other stages by their length. The table of the panel changes the stage, the start and the length of an item, and **Back to DWSIM’s dates** and **Reset the sequence** give an item or the whole sequence back to DWSIM; each change is a step of the undo. The start and the length of the construction are at the top of the panel.




![The two-stage separation plant on the first day of its second year of construction: V-200 is being set and three lines are being piped.](images/screens_3d/construction.jpg)

*The two-stage separation plant on the first day of its second year of construction: V-200 is being set and three lines are being piped.*



In a script, Plant3D.Of(fs).Construction gives the plan with its dates and cost, and changes the start, the length, a stage or an item; the AI assistant does the same with its construction tools.

#### Virtual reality

You can walk the plant as the field operator in a PC VR headset, such as a Meta Quest with Link or Air Link, a Valve Index, an HTC Vive or a Windows Mixed Reality headset. Start the headset’s OpenXR runtime first (SteamVR or the Meta Quest Link app) and set it as the active one. Then pick **CAD Tools \> Walk the Plant in VR (DWSIM 3D)** in DWSIM. If the 3D window is already open for the flowsheet, DWSIM closes it and opens it again in VR, because the headset starts together with the window. You start at the control room door, as the field operator does on the screen, and the protective equipment kit opens on the tablet. The controllers take the place of the keys:

- **Left stick:** walks the way you look, and runs when you press it.

- **Right stick:** turns you 30 degrees to the left or the right. When you push it forward, it aims a teleport arc, and you jump to its end when you release it.

- **Right trigger:** points at an item and shows its card over your left wrist.

- **A:** uses what is near: it takes a valve, reads a dial, and takes or leaves a ladder.

- **B:** lets a valve go or closes the panel that is open.

- **X:** opens the radio.

- **Y or the menu button:** shows or hides the tablet in your left hand.

While you hold a valve, the right stick opens and shuts it. When you read a dial, a number pad shows on the tablet, and you type the reading with the right pointer and the trigger. The tablet carries the panels of the window, so the radio, the kit and the menus work in VR the same way as on the screen. In VR the window uses the medium quality at most, so that the headset keeps its frame rate. If the headset doesn’t start, the window says why and stays on the screen.




![The field operator in VR beside V-200, with the card of the vessel over the left wrist.](images/screens_3d/vr.jpg)

*The field operator in VR beside V-200, with the card of the vessel over the left wrist.*



#### Control room, rounds and maintenance

You can build a control room from the Buildings category of the Site menu (see Building the site, below). From time to time an operator or an engineer walks out of it, visits two to four units (the ones in alarm first), stops by each one to write a note about its alarm, its error or its main values, and walks back. Maintenance crews also come out, set cones and tape around a unit, and weld, grind, hammer or tighten bolts there for a while, with sparks and sounds, and a second person keeps fire watch while the welder works. K, or the last row of the Site menu, shows the panel with the latest notes and jobs.

The people are of every skin tone, and they wear the protective equipment that their job calls for: everyone wears a hard hat (white for engineers), safety glasses, gloves and a high-visibility vest, the welder adds a welding mask and a leather apron, whoever grinds adds a face shield, and whoever grinds or hammers adds ear muffs.

The people of the rounds are the crew of the plant, which DWSIM saves with the flowsheet. A flowsheet starts with four people, Carlos Lima, Ana Ribeiro, Daniel Wagner and Nicolas Spogis, one for each realistic character, and the Rounds panel (K) lists them. There you can rename a person, change the role (operator, mechanic or engineer), the character and the colour of the coverall, add a person or take one away. A person who is out doesn’t go out again until the person is back.

The Inspection row of the panel sends a person on an inspection of all the units or of the selected ones. The person visits them in the order of the way, writes a note at each one and, once back inside, sends DWSIM the report: the note, the state and the values of each unit, the time and the distance walked. DWSIM keeps the last 50 reports with the flowsheet. The FluentAPI does the same with Plant3D.Of(flowsheet).Crew: Inspect walks the inspection in the open window and waits for the report, or works it out at once when the window isn’t open, and Reports reads the reports. The DWSIM Assistant has the tools dwsim_3d_crew, dwsim_3d_crew_edit, dwsim_3d_crew_inspect and dwsim_3d_crew_inspections.

#### Inside the control room

The control room of the site has an inside that you can walk into and work from. Its building has the main room, an equipment room with the server racks and the PLC cabinets, a pantry, two restrooms and a corridor that joins them. The main room has the desks of the operators along three walls and keeps its centre free, as the control rooms of plants with several units do. The fourth wall holds the door, the clock and the screens of the security cameras, and a band of high windows looks out at the plant over the desks.




![The control room of the site, with the plant beside it.](images/screens_3d/room_building.jpg)

*The control room of the site, with the plant beside it.*



**Going in and sitting down:** Go into the control room and Sit at your desk, in the Control room menu of the bottom bar, take the person of the walking mode to the entrance of the building or to the free desk. When you walk in, the door opens, the camera sees only the inside, and the room has its own light. At the free desk, E sits down and the view goes to the eyes of the operator. The right mouse button turns the head, and E or Esc stands up again.

**The monitors:** each desk answers for an area of the plant. DWSIM cuts the unit operations, in the order the material goes through them, into as many areas as there are desks, and the desks beyond the units watch the whole flowsheet. On a desk of four monitors, two show the area of the desk, one the whole flowsheet and one the trends of the area, as DWSIM draws them. A click on a monitor brings it up close: then a click selects the object under the pointer, a double click opens its editor in DWSIM, a drag pans, the wheel zooms, Home frames the screen again, and Esc goes back to the desk. The window asks DWSIM only for the monitors that the camera sees, at the size they take on the screen.




![The main room of the control room, with the operators at their desks and the supervisor of the shift.](images/screens_3d/room_main.jpg)

*The main room of the control room, with the operators at their desks and the supervisor of the shift.*



**The security cameras:** the screens on the front wall show the Security Camera objects of the site (a camera on a 6 m pole, in the Safety category of the Site menu). When the site doesn’t have any, the window puts one camera beside each area of the desks, looking at it. When there are more cameras than screens, the last screen shows four of them at once, and the name of each camera and the time go over its picture.




![The screens of the security cameras on the front wall of the main room.](images/screens_3d/room_cameras.jpg)

*The screens of the security cameras on the front wall of the main room.*



**The arrangement:** Arrangement of the control room, in the Control room menu, sets the number of desks (1 to 12), the unit on the plate of each desk, the number of monitors of each desk (2 to 4) and the grid of the camera screens. Apply saves the arrangement in the flowsheet, and the building changes its size to it.




![The arrangement of the control room, from the Control room menu.](images/screens_3d/room_arrangement.jpg)

*The arrangement of the control room, from the Control room menu.*



**Sizes and people:** the sizes follow ergonomic reference values. The main room has at least 9 m² for each desk, the desks are 0.74 m high, and the monitors stand about 0.88 m from the eyes of someone sitting. In a stack of 2 x 2 the upper row leans towards the eyes, and a desk of two or three monitors keeps them all below the line of sight. Operators sit at the desks, someone stands at the coffee machine, and the supervisor of the shift walks behind the desks. Inside the control room the people are always the realistic ones, whatever the style of the window. At night the lights of the rooms come down a little.

#### Walking the plant

F2, or the walker of the bottom bar, puts a person in the plant, seen from behind: W, A, S and D (or the arrows) walk, Shift runs, the right mouse button turns the view, the wheel brings the camera nearer, and Esc leaves. The equipment, the objects of the site at ground level and the fences stand in the way, while the pipes on the rack pass overhead. The person comes out of the door of the control room, and when a wall stands behind them, the camera comes in close.

The walking mode is the field operator of the Operator Training Simulator: with it, a trainee turns the valves and reads the dials of the plant, talks to the board on a radio, and wears protective equipment. The Field station row of the Settings panel lets the 3D window of a field operator on another computer connect to the simulation. The section on the Operator Training Simulator describes all of it.

#### Flyby videos

B, or the drone of the bottom bar, starts a flyby: the camera opens on the whole plant, flies to each unit in the order that the material goes through them (from the feeds to the products), circles it while a card shows its tag, its type and its main values, and ends on the whole plant again. B or Esc stops it. Flyby stop, in the Settings panel, sets how many seconds the camera stays on each unit, so that the cards can be read.

CAD Tools \> Record 3D Flyby Video records the flyby at 1920 x 1080 and saves it next to the simulation. If ffmpeg is installed and on the path, the video is an MP4 file; otherwise it is an AVI file.

#### Building the site

U, or the Site icon of the left bar, opens the Site menu, in the manner of a city-building game, for the site around the plant, and the site is built in edit mode. The categories are Buildings, Roads and paving, Fences and barriers, Nature, Vehicles, Safety and Utilities, with 60 kinds of object in all, from a control room, a warehouse and an electrical substation to roads, parking lots, fences, trees, rocks, fire hydrants, safety showers, lamp posts, tanks and a wind turbine. Two more categories hold your own objects and the terrain brushes. When the mouse passes over a category, its tiles open beside the menu, each with a picture of the object, its name and its estimated cost.

- **Placing:** when you click a tile, a ghost of the object follows the mouse on a 1 m grid. The ghost is green where the object fits and red where it would stand on the equipment or on another object. R turns it, V shows its next look (trees, rocks and many buildings come in several looks), and a click builds it.

- **Lines:** roads, footpaths, fences, walls, hedges and rows of trees are drawn by dragging, or by clicking their points and finishing with a double click or Enter. Shift holds the line to steps of 45 degrees.

- **Areas:** paving, gravel, lawns, woods, parking lots and tank bunds are drawn as a rectangle by dragging, or as an outline by clicking their corners.

- **Changing:** drag a built object to move it, T turns it, Del demolishes it and Ctrl+Z undoes each step. Demolish, in the Site menu, is a bulldozer that removes what you click, or everything that a dragged rectangle touches, and it leaves the equipment alone.

- **The automatic site:** until you open a category of the Site menu for the first time, the window draws a fence, a road, cars and woods around the plant by itself. When you open one, these become objects that you can move or demolish like anything you build.

- **The samples:** the samples that come with DWSIM, and many cases of the Case Library, already have a site built around the plant, with a control room, an administration building, a workshop, a substation, a gatehouse, parking and woods, so they open in the 3D window as a complete plant.

Objects rise out of the ground with dust when they are built and sink when they are demolished, with sounds that follow the sound setting. The site is saved in the simulation file.




![The Site menu with the Buildings category open. The Site budget row gives the cost of the site so far.](images/screens_3d/site_menu.png)

*The Site menu with the Buildings category open. The Site budget row gives the cost of the site so far.*



#### Terrain

Terrain, the last category of the Site menu, shapes the ground with brushes in three sizes: Raise, Lower, Level (to the height where you press), Smooth, Pond (which digs a bowl and fills it with water) and Drain. Hold the left button and move over the ground. The platform of the plant (the equipment, the concrete pad and the gravel around it) stays flat, and the brush ring turns red over it. The ground turns from grass to bare earth on steep slopes, and the buildings, trees, roads and fences follow the ground where they stand.




![A site built around the plant: a control room, an administration building, an access road, parking, a pond and woods.](images/screens_3d/site.jpg)

*A site built around the plant: a control room, an administration building, an access road, parking, a pond and woods.*



#### Your own objects

The My objects category of the Site menu holds the 3D models you bring in yourself, such as trees, vehicles or buildings bought from a model store. Its Import... tile reads a file in the same formats as the plant model: glTF, GLB, FBX, OBJ, STL, PLY, 3D DWF and IFC, and STEP, IGES, Rhino and FreeCAD through SolidCraft. DWSIM stands the model on its base, guesses its unit from its size when the file does not give one, and keeps it in a library in your user data folder, with a picture for its tile. The name of the file gives the object its name and a category: a tree is nature, a truck is a vehicle, and anything else is utilities.

Once an object is in the library, you place, turn, move and demolish it like the others, and it also shows among the objects of its category. A right click on its tile opens a panel where you change its name, its category, its cost and its height, or take it out of the library; the model is scaled to the new height the same in every direction. The category decides the line of the budget, and of the Techno-Economic Analysis, that the cost goes to, and the cost stays at zero until you give one.

The simulation keeps only the name, the size, the cost and a fingerprint of each object it uses, and never the model, because the licence of a bought model seldom lets you pass it on. When the simulation opens on a computer whose library does not have the object, the window draws a see-through box of its size with a question mark, and the budget still counts it.

A detailed model can have millions of triangles. When an object is small on the screen, the window draws its picture in its place, so a wood of such trees costs little seen from far. Seen up close, many copies of a heavy model still slow the window down, and the message of the import says so when a model has more than 300 000 triangles.




![The My objects category of the Site menu, with the Import... tile and an imported tree.](images/screens_3d/site_my_objects.png)

*The My objects category of the Site menu, with the Import... tile and an imported tree.*



#### Site budget, TEA and LCA

Every kind of object has an estimated cost (each, per metre or per square metre) in US dollars of 2026, shown on its tile before you build it. The Site budget row of the Site menu shows the cost of the whole site, and a click on it opens a panel with the count and the cost of each category, the earthworks (the volume of ground the terrain brushes moved), and the CO2 embodied in the concrete, steel and asphalt of the site and in the diesel of the earthworks. These are rough estimates for planning, and they do not replace a quote.

DWSIM keeps a summary of the site in the simulation, and two tools of DWSIM Plus (Patreon) can use it:

- **Techno-Economic Analysis:** an option on the Capital cost tab takes the Auxiliary Buildings (the buildings of the site), the Site Preparation (roads, paving, fences, nature and earthworks) and a Site Facilities item (safety, utilities and vehicles) from the site, brought to the date, the location and the currency of the case, instead of percentages of the purchased equipment cost. The Percentage of column shows 3D site on these lines, and turning the option off brings the percentages back.

- **Life Cycle Assessment:** an option adds the construction of the site to the inventory as the concrete, steel, asphalt and earthworks diesel it takes, spread over a site lifetime that you set (20 years by default).

Both options are off by default, and they are available only when the simulation has a site built in the 3D window.




![The Capital cost tab of the Techno-Economic Analysis with the option on: Site Preparation, Auxiliary Buildings and Site Facilities come from the site built in the 3D window.](images/screens_3d/tea_site.png)

*The Capital cost tab of the Techno-Economic Analysis with the option on: Site Preparation, Auxiliary Buildings and Site Facilities come from the site built in the 3D window.*



#### Platforms, ladders and stairways

DWSIM draws the access that the operators use to reach the plant. A vertical vessel taller than 8 m gets a ring of platform every 6 m, with a handrail, a knee rail and a toe board, and a caged ladder from grade. When the handwheel of a manual valve stands higher than 1.83 m above grade and a platform doesn’t reach it, DWSIM adds a platform under the handwheel, with the handwheel 300 mm inside its edge. The way up is a stairway when the valve throttles (a globe or an angle valve), because it is worked often, and a ladder for the other valves, with a cage above 3 m (ISO 14122).

When the handwheel or the lever stands over the head of a vessel that has rings, the platform rests on the vessel and reaches out over its highest ring, where a short ladder starts. The operator climbs the caged ladder of the vessel to that ring and then the short ladder, so a single flight doesn’t climb more than 10 m (ISO 14122-4).




![The operator of the walking mode climbing the caged ladder of a column, with the rings of platform above.](images/screens_3d/access_climb.jpg)

*The operator of the walking mode climbing the caged ladder of a column, with the rings of platform above.*



**Climbing:** in the walking mode, E at the foot of a ladder or on a platform takes the ladder. W climbs at 0.45 m/s and S goes down, the climb stops at each platform, and E steps off there or at the foot. The operator walks up and down the stairways and walks on the rings and the platforms, and the railing holds the operator back except where a ladder or a stairway arrives. A valve or a gauge is within reach between 0.6 m below the feet and 2.4 m above them.

**Drawing your own access:** when you import a plant model or build one, the Access category of the Site menu has the tools for its platforms. Platform draws a platform as an outline: click its corners and finish with a double click or Enter. PgUp and PgDn change its height, a click on the model takes the height of the point you click, and a click on a handwheel puts the platform at the height that reaches it. Ladder puts a ladder on the edge of a platform, down to the floor below it, with a cage above 3 m. Stairway puts a stairway on an edge, and \[ and \] change its slope from 30 to 45 degrees. Edit changes the guard, the name, the height or the cage of an item, or takes it away. On an imported model, the platforms are only data over its steel: they give the floor, the climb and the study, and an outline shows them while you edit.




![A platform drawn as an outline with the Platform tool of the Access category.](images/screens_3d/access_platform.jpg)

*A platform drawn as an outline with the Platform tool of the Access category.*



**Proposals and recognition:** when the flowsheet has an imported model or access of the user, DWSIM doesn’t add platforms by itself. Proposals lists the valves that an access doesn’t reach yet, with a platform for each one, and you accept or discard each proposal. Find in the model reads the imported model and the planes of the point clouds and finds the platforms (flat plates higher than 0.5 m with more than 1 m²), the ladders (pairs of rails with rungs, and their cages) and the stairways (stringers with treads). You keep or discard what it finds. The classes of an IFC file and the names of an E3D tree help where the shape alone doesn’t decide.




![The platforms that DWSIM proposes at the valves that an access doesn’t reach.](images/screens_3d/access_proposals.jpg)

*The platforms that DWSIM proposes at the valves that an access doesn’t reach.*



**Saved with the flowsheet:** the access of the user is saved in the flowsheet with the source of each item: drawn by the user, accepted from a proposal, found in the imported model or found in a point cloud. The work at height study of the PrHA reads all of it, together with the access that DWSIM draws.

#### The relief system

The Relief category of the Site menu draws the relief system that the plant needs, from a screening by API 520 and API 521. Every vessel, drum, column and pressurized tank gets a pressure relief valve set at its design pressure, which is the larger of the operating pressure plus 10 % and plus 1.7 bar (gauge) unless you type one. Its load is the larger of the fire, from the wetted area up to 7.6 m above grade, and the blocked outlet of the vapour, and its orifice is the API 526 letter that API 520 asks for. A fluid that burns or poisons goes to the flare, and water, nitrogen, oxygen, argon, carbon dioxide, helium and air go to the atmosphere. An atmospheric tank breathes through pressure and vacuum valves (API 2000), so it doesn’t get a relief valve.

**The panel:** Relief system opens the panel. It has the switch that draws the system in the plant, a sentence with the flare, the bands of the flare type, and a row for each valve with its equipment, its set pressure (type yours there), its load, the case that governs, its orifice and where it relieves. A valve can be left out.




![The panel of the relief system, with the valves of the plant and the flare they need.](images/screens_3d/relief_panel.png)

*The panel of the relief system, with the valves of the plant and the flare they need.*



**In the plant:** each valve stands on a riser on top of its equipment, with its lifting lever, so that the access of the plant reaches it. The laterals fall 1 in 100 to the header, and the header runs on top of the pipe rack and falls 1 in 500 to the knock-out drum, 15 m before the flare. An enclosed ground flare takes up to 50 t/h, an elevated flare up to 500 t/h, and above that an elevated flare with a larger knock-out drum and a seal drum. You can change these bands in the panel. DWSIM puts the flare on the side of the plant away from the control room, at the distance that keeps 1.58 kW/m² on the nearest equipment, and Move the flare puts it where you click. A valve that relieves to the atmosphere gets a vent that ends 3 m above the platforms within 15 m of it.




![The relief valves on the separators, the header to the knock-out drum and the elevated flare.](images/screens_3d/relief_plant.jpg)

*The relief valves on the separators, the header to the knock-out drum and the elevated flare.*



**The flare network:** with the Pipe Network of DWSIM Premium+, Build the flare network in the flowsheet turns the system into a network that the flowsheet calculates (RELIEF-NET). The network has a relief device for each valve, the laterals and the header with the lengths and the rises of their routes in the plant, the knock-out drum, the line to the flare, the stack and the tip. Every valve relieves its governing load at once, so the network checks the back pressures of the header conservatively, and its Relief Scenarios split the loads by contingency. To build it again, delete the network first. Without Premium+, the panel shows the screening only.

#### The drainage

The Drainage category of the Site menu draws the drainage of the plant. A manual drain valve goes at the bottom of each vessel, column and tank, on the casing of each pump and at the low points of the liquid lines. When a drain takes a fluid that burns or poisons, it goes to the closed drain: a buried header to the closed drain drum, whose pump sends the liquid to the slop tank. When it takes water or an inert fluid, it goes to a funnel of the oily water drain, which runs to the oil-water separator. A hazardous drain above 10 barg gets two valves in series.

**Storm water:** the paved process area, 3 m round the equipment, has a curb, and its rain runs through a catch basin for every 400 m² to the separator. The flow follows the rational method, Q = C i A, with 120 mm/h and C = 0.9 unless you change them, and the pipe to the separator is sized by Manning, running full. The separator follows API 421: oil droplets of 150 µm rise at 1.8 mm/s, its horizontal area is 1.6 Q / Vt, and its length is five times its width. It sends its oil to the slop tank and its water to the effluent treatment, which discharges at the outfall.




![The drainage beside the plant: the closed drain drum in its pit with its pump, the oil-water separator, the slop tank in its bund and the effluent treatment.](images/screens_3d/drainage_plant.jpg)

*The drainage beside the plant: the closed drain drum in its pit with its pump, the oil-water separator, the slop tank in its bund and the effluent treatment.*



**The panel:** Drainage opens the panel. It has the switch, three sentences with the drum and its pump, the storm water and the separator, the fields of the rain, the runoff and the pressure of the double block, and a row for each drain point with its kind, its fluid, its temperature and pressure, the drain it goes to and its valves. You can send a drain to the other drain or leave it out, and two tools move the separator and the slop tank. The buried lines stay underground, and the window keeps the ground at grade over them.




![The panel of the drainage, with the drain points of the plant.](images/screens_3d/drainage_panel.png)

*The panel of the drainage, with the drain points of the plant.*



**In the study:** the drain valves are manual valves of the plant, so the access and the ergonomics of the PrHA find them. The PrHA also checks what each drain takes, where it goes and through how many valves.

#### Importing a 3D model of the plant

When the plant already has a 3D model, such as the model of a plant design program, an IFC or STEP file from the designers or a scan of a plant in operation, the 3D window can show that model in the place of the equipment that DWSIM draws. The window splits the model into equipment, piping, structure and civil works, proposes the flowsheet object that each item of equipment stands for, and lets you check and correct the proposals in a review. The model file stays where it is: the simulation keeps its path, as it is and relative to the simulation file, and DWSIM keeps a prepared copy of the model in your user data folder.

##### Formats

- **glTF, GLB, OBJ, STL and PLY:** DWSIM reads them, with the names and the colours of the objects when the file has them.

- **FBX:** the 3D window converts it.

- **3D DWF and DWFX:** the files that Navisworks and the plant design programs publish. DWSIM reads the tree of the model (areas, equipment, lines) and the name of each object.

- **IFC (IFC2x3 and IFC4):** DWSIM reads the tag and the name of each element, the assemblies that hold it, its colour and its class. The class says whether the element is equipment (a tank, a pump), a pipe or a part of the structure.

- **STEP, IGES, Rhino (.3dm) and FreeCAD (.fcstd):** SolidCraft converts them, so it must be installed. The products of the file keep their names.

When a file does not give its unit or its vertical axis, DWSIM guesses them from the size of the model. The first import moves the model so that the middle of its plan is at the origin and its lowest point is on the ground.

##### Importing the model

Import... on the Plant model row of the Settings panel opens the file dialog. DWSIM reads the model in the background, and the status line tells how the import goes; a model of a few million triangles takes from a few seconds to a minute. The model then appears in the plant, and the Show row turns the model and the equipment that DWSIM draws on and off. Remove takes the model out of the simulation, and Ctrl+Z brings it back.

When you open the simulation on another computer, DWSIM looks for the model file at its path and next to the simulation file, and it prepares the model again once it finds the file. If DWSIM does not find the file, the window draws the equipment as it does without a model.

When the designers save a new revision of the model file over the old one, DWSIM notices it while the 3D window is open and reads the model again where the old one stood. The groups you made keep their islands, each flowsheet object keeps the group that holds most of its old islands, and the cuts are made again where they were. The status line tells what was kept, and what was not found again shows in the review. Ctrl+Z goes back to the previous revision until you open the window again.

##### Equipment, piping and structure

DWSIM splits the model into groups, and each group is equipment, piping, structure or civil works. When the file keeps a tree of objects, the groups come from the tree: the words of the names say what a branch holds (EQUIPMENT, PIPING, STRUCTURE, CIVIL and their Portuguese forms), and an object whose name carries a tag, such as V-100 or P-250A, is an item of equipment. When the model is a single mesh, the groups come from the shapes. A round body of vessel size is a vessel or a column, and it takes the nozzles, heads, skirts and platforms that touch it; the pipes and fittings that touch each other make lines; a compact box of machine size is a machine; and the rest is structure. When a line touches two items of equipment, it joins them, as a pipe of the plant does.

DWSIM then proposes, for each item of equipment, the flowsheet object it stands for. The tag weighs most: when the item and the object have the same tag, or when the name of the item is the tag of the object, the proposal is all but certain. When the items do not carry tags, DWSIM compares the kind of equipment, its size, its place in the plant and the lines that join it to the others, and it proposes only the clear cases. Match proposes again after you change the flowsheet, and it keeps the choices you already made.

##### The review

Review shows the model with its groups in colours: green for equipment that stands for a flowsheet object, yellow for a proposal, grey for equipment without an object, blue for piping, and sand and brown for structure and civil works. The panel lists the equipment with the proposals, and for the selected group it shows the size, the number of islands and the reasons for the proposal.

- **Selecting:** a click selects a group, Ctrl+click adds groups to the selection, Alt+click picks single islands of a group, and a double click frames the group.

- **Choosing the object:** Accept takes the proposal, Clear drops the object, and Assign chooses another object from the list. Add makes the group stand for one more object, as when the flowsheet draws one heat exchanger as two heaters. Create in flowsheet adds a flowsheet object of the kind of the group, where the group stands.

- **Correcting the groups:** Set role changes what the selected groups are (equipment, piping, structure, civil works or hidden), Join makes the selected groups one, and Split makes the islands picked with Alt+click a group of their own.

- **Missing connections:** the list shows the pairs of objects that a line of the model joins while a stream of the flowsheet does not. Connect -\> and Connect \<- add the stream in the direction you choose.

Each change is one step of Ctrl+Z in the window, and DWSIM keeps the groups and the choices in the simulation.




![The review of a model exported from the Natural Gas Processing Unit sample. Each item carries the tag of its flowsheet object, so all ten items are proposed (yellow), and the lines are blue.](images/screens_3d/model_review.png)

*The review of a model exported from the Natural Gas Processing Unit sample. Each item carries the tag of its flowsheet object, so all ten items are proposed (yellow), and the lines are blue.*



Once a group stands for a flowsheet object, the window draws the group of the model in the place of the equipment that DWSIM builds, and the object takes its place in the 3D layout from the group, so you cannot move it there by hand. Where the model has its own piping between two of its items, the lines that DWSIM routes between them give way to it.




![The same plant after the proposals were accepted: the model stands in for the equipment, and the lines that DWSIM routes give way to the piping of the model.](images/screens_3d/model_in_place.png)

*The same plant after the proposals were accepted: the model stands in for the equipment, and the lines that DWSIM routes give way to the piping of the model.*



##### Scans and fused meshes

A photogrammetry or a laser scan gives the whole plant as one continuous surface, and so does a program that fuses and remeshes a model. In that case DWSIM first takes out the floor, the plane that most of the surface facing up lies on, and then splits the rest where the surface bends into a concave crease, as where a pipe enters a vessel or a vessel stands on a skid. A region shaped as a run of pipe counts as a line, even where it bends. The regions then go through the same grouping and matching as the objects of a CAD file.

When a region still holds two things, as a drum with its saddles in a noisy scan, the Cut row of the review splits it. Select the islands or the group, choose Horizontal, Across X or Across Y, move the plane with the slider, and click Cut: the faces beyond the plane become new islands. DWSIM keeps the cut with the model and makes it again each time it prepares the model.




![A plant meshed as one continuous surface: the floor, the two drums, the line and the pump skid come out as groups of their own, and the plane of the Cut row crosses the selected drum.](images/screens_3d/model_scan_cut.png)

*A plant meshed as one continuous surface: the floor, the two drums, the line and the pump skid come out as groups of their own, and the plane of the Cut row crosses the selected drum.*



#### Point clouds: a laser scan of the plant

A laser scan of a plant that is already built can be shown in the 3D window, over the plant of the flowsheet. You can measure on it, let DWSIM find the lines and the vessels in it, take the routes of the scanned lines to the Pipe Segments of the simulation, and check new equipment against what is there. The simulation only changes when you accept a value.

##### Importing a cloud

Import... on the Point cloud row of the Settings panel takes an E57, LAS, PTS, PTX, XYZ (also TXT, ASC and CSV) or PLY file. Scanner programs keep formats of their own (RCP, LGS, LFD, FLS), so export E57 from them. The scans of the file must already be registered, that is, they must share one system of coordinates.

DWSIM indexes the file once, and the status line shows how far it is. A scan of some gigabytes takes a few minutes, and after that the cloud opens at once. The simulation file keeps the path of the cloud file and where the cloud sits in the plant, and it does not keep the points. The index is kept in a cache on your computer. When you open the simulation on another computer, DWSIM looks for the cloud file at its path and next to the simulation file, and it makes the index again when it finds the file.

A new cloud is put with the middle of its base at the origin of the plant, because the coordinates of a site may be kilometres away from it. The rows at the bottom of the Measure panel move and turn the cloud, and Put this height at zero, after you measured a point of the ground, brings the ground of the scan to the ground of the plant.

The rows under Point cloud choose what colours the points (the colour of the scan, the intensity, the height, the class or the deviation), the size of a point, a cut below and above a height, and a clip box round the selected items, so that you see one floor or one unit alone. The window draws as many points as the picture quality allows (2 million at Low, 5 million at Medium and 10 million at High) and takes more detail where the view is close.

##### Measuring

Measure opens a panel at the top right, and from then on a click on the cloud measures. Esc clears what was measured.

- **Point, distance and angle:** one point gives its place and elevation, two points give the distance, the distance on the plan and the height difference, and three points give the angle at the second one.

- **Pipe or shell:** a click on the side of a pipe or of a vessel fits a cylinder to the points round it. The panel shows the outside diameter, the length, the lean and the error of the fit.

- **Follow line:** the same click, and DWSIM then follows the pipe through its bends until the points end. The panel shows the length along the centre line and the number of bends.

- **Plane and sphere:** a floor, a wall or a plate, and a spherical tank or a head.

When the diameter is within 3 mm or 2 % of a nominal size, the panel shows that size. When it falls between two sizes, the line is probably insulated, and the panel lists the pairs of size and usual insulation thickness that explain it. A scanner on the ground does not see the top of a line, so click on its side.

Create makes a unit operation from a fitted cylinder or sphere, where the scan has it: a vessel takes the diameter and the length of the shell and lies down when the shell does. Give to the selected object gives the place and the size to an object that the flowsheet already has.

##### Finding the plant

Find plant looks for the whole plant in the cloud without a click. It runs in the background, and the same button cancels it. DWSIM finds the ground, the walls and the platforms, fits the pipes and joins them into lines with their bends and tees, and takes the larger cylinders and spheres as vessels, columns and spherical tanks. What is left near a shell is part of it, what is left on a line is a fitting, and what stands alone is a body.

The result opens in the review of the plant model, described above, where each piece of equipment is matched with an object of the flowsheet by its kind, size, place and lines, and where you accept, assign, join, split or create objects. With Cloud colour \> Class, the ground shows brown, walls and platforms grey, pipes green, shells blue, spheres violet, bodies orange and fittings yellow. The points that the extraction did not use show dark grey, and they are where to look for what it missed.

##### From the field to the simulation

To the simulation... on the Field data row shows what Find plant found beside what the flowsheet has.

- **Lines:** each line of the field becomes the hydraulic profile of a Pipe Segment: a straight section for each leg, with its length and its rise, an elbow at each change of direction, and the tees and reducers of the line. A scan only sees the outside of a pipe, so DWSIM reads the nominal size from the measured diameter and takes the wall from the schedule that you choose. Apply writes the profile to a Pipe Segment, or puts a new Pipe Segment in the place of a stream.

- **Equipment:** for each object that a piece of equipment of the scan stands for, a table shows the diameter, the length, the orientation and the elevation of the simulation and of the field, and the field value is red when the two differ by more than 2 % or 2 cm. Write gives the ticked values to the object. A separator vessel takes the diameter, the length and the orientation, and a tank takes the volume that they give.

The extraction does not tell valves, flanges and supports apart, so they are not in the profile: the panel says how many fittings the line has, and you add the valves in the editor of the Pipe Segment. Solve the flowsheet after an Apply to see the pressure drop.

##### Checking an existing plant

Existing plant... on the Field data row has the checks of a revamp against the scan of the plant.

- **Hidden volumes:** put the clip box round a part of the cloud that was demolished or that stands in the way, and press Hide the clip box. Its points are left out of the drawing, of the clicks, of the clash list and of the deviation map, and Restore shows them again.

- **Clashes:** Check clashes tests the new objects of the flowsheet against the cloud. An object is new when the scan did not see it, that is, when it did not take a piece of the extraction, a fitted shape or a line of the field, and a line is new when it starts or ends at a new piece of equipment. The list has the objects with points of the cloud deeper than the tolerance under their surface, and a click on a row takes the view there.

- **Deviation map:** Compare measures the distance of every point of the cloud to the equipment and the lines of the flowsheet, or to an imported plant model. With Cloud colour \> Deviation the cloud is blue on the reference, red at the range that you gave and grey beyond it, and the panel says how many points are within the range and how far they are on average.

- **Scanner positions:** when the file says where the scanner stood (an E57 with the pose of each scan, or a PTX), Go takes the view to that place and Walk starts the field operator from it.

##### The assistant, scripts and the sample

The AI Assistant lists the clouds, imports a file whose path you give, measures a pipe, a shell or a level at a place, finds the plant, lists what the field has against the simulation, lists the clashes and writes the deviation map. It reads the clouds and does not write to the flowsheet. Scripts reach the same tools through the Clouds part of the 3D plant in the Fluent API, which can also write a synthetic scan of the plant of a flowsheet to try the tools with.

The sample DWSIM 3D - Existing Plant against a Point Cloud comes with a small synthetic scan beside it. Its drum V-201 is new, so the scan does not have it, and it stands across a scanned line.

The extraction was tested on synthetic scans, drawn from flowsheets with the noise and the shadows of a real instrument, where it finds 96 to 100 % of the pipe length and every vessel and column. It was not run on a real scan yet. Expect it to miss pipes thinner than three spacings of the points, pipes hidden behind others and equipment that is not round, such as pumps, compressors and air coolers, and take out in the review the handrails and posts that come out as lines.

#### Notes and limitations

- **Models:** the window draws simple low-poly models. The equipment comes from its simulated sizes, so it looks like the plant in proportions but not in every detail, and the people and vehicles are stylized.

- **Positions:** the 2D drawing and the 3D window keep separate positions, so arranging one does not rearrange the other.

- **Language:** the window follows the language of DWSIM, but the names of the equipment and of their properties, and the texts that DWSIM writes for the window (the status of the twin, the instructions of a round, the legend of a flare study, the warnings of the field), stay in English.

- **Simulation:** the site, the people and the effects do not take part in the simulation.

- **Plant models:** the window shows an imported model as it is and does not edit its geometry. The openings of IFC walls and slabs are not cut, and a curved IFC edge is drawn through its control points. A scan without tags needs the review, because its shapes tell the kind of each item of equipment and leave open which flowsheet object it is.

- **Point clouds:** the scans of a file must already be registered, since DWSIM does not align one scan with another. A field station and a screen of the control room do not draw the cloud, because its index is on the computer that runs DWSIM. The deviation does not have a sign, so a point inside a solid shows the same colour as one that far outside it.

