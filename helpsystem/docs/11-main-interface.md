# Main Interface

#### Welcome Screen {#welcome-screen}

DWSIM opens on a welcome screen, which lives in the same window as the simulations. When you create or open the first simulation, the simulation takes the place of the welcome screen, and the welcome screen comes back when you close the last one.

It is the same welcome screen as the one of the Classic UI (Section [§](05-welcome-screen.md#sec:welcome-screen)), with the same pages, the same cards and the same wizards (Figure [1](#fig:welcome-crossplatform)). The start page of the Cross-Platform UI doesn’t have the close button of the Classic UI, because the first simulation you open takes the place of the screen.

In the open source edition of DWSIM, the bar on the left shows only the name DWSIM, and the cards that need the Patreon Edition show the label "Patreon Edition". When you click one of those cards, DWSIM opens the page of the Patreon Edition.



<a id="fig:welcome-crossplatform"></a>
![The welcome screen of the Cross-Platform UI.](images/screens110/welcome_crossplatform.png)

*Figure 1: The welcome screen of the Cross-Platform UI.*



#### The Simulation Window

Simulations are opened as tabs of a single window, not as separate windows. The tab that is in front supplies the menu bar, the toolbars and the panels, and the window title shows its name. A tab can be dragged out of the window when you want two simulations side by side, and dropped back in afterwards. Closing a tab asks for confirmation, because unsaved changes are lost.

When you create a simulation, the **New Simulation** wizard opens over it (Figure [2](#fig:newsim-start-cp)). It is the same wizard as the one of the Classic UI, with the same steps (Section [New Simulation Wizard](06-simulation.md#sec:new-simulation-wizard)).



<a id="fig:newsim-start-cp"></a>
![<span id="fig:newsim-start-cp" data-label="fig:newsim-start-cp"></span>The New Simulation wizard in the Cross-Platform UI.](images/screens111/newsim_start_cp.png)

*Figure 2: <span id="fig:newsim-start-cp" data-label="fig:newsim-start-cp"></span>The New Simulation wizard in the Cross-Platform UI.*



#### Panels

The simulation window is a set of dockable panels. Any of them can be resized, moved to another edge, stacked as a tab next to another panel, or pinned so that it collapses to a strip when it is not in use. The default arrangement is:

- **Editor** (left) - the property editor of the object selected on the flowsheet. Streams and unit operations open an editor laid out like the one in the Classic UI; other objects use a generic editor with tabs for Connections, Properties, Custom Properties, Dynamics, Results and Appearance, showing only the tabs that apply.

- **Flowsheet** (centre) - the process flow diagram.

- **Results** (centre) - the list of flowsheet objects, with a property grid and a text report for the selected one.

- **Material Streams** (centre) - one column per material stream and one row per property. The specified properties of feed streams can be edited directly in this grid.

- **Spreadsheet** (centre) - a spreadsheet whose cells can read from and write to the flowsheet.

- **Dynamics Manager** (centre) - event sets, cause-and-effect matrices, integrators and schedules.

- **Objects** (right) - the object palette, grouped by category. Objects are added by dragging them onto the diagram or by double-clicking them.

- **Log** (bottom) - solver and application messages, newest first.

- **Integrator Controls** (bottom) - runs a dynamic simulation schedule.

The panels are shown and hidden from the **View** menu. Their arrangement is saved inside the simulation file, so a flowsheet re-opens with the layout it was saved with. The Classic UI keeps its own layout in the same file, and neither interface disturbs the other’s.

#### Menus and Toolbars

The menu bar belongs to the simulation that is in front:

- **File** - new, open and recent files, save and save as, export the flowsheet as a PNG image, an SVG drawing or a PDF file, and close.

- **Edit** - undo and redo, the clipboard and selection commands, clone and disconnect, and the two configuration windows: Simulation Settings (Alt+M) and General Settings (Alt+G).

- **Solver** - Solve (F5), Force Solve and Abort, plus the Flowsheet Calculator Active (F6) and Simultaneous Adjust Solver (F7) switches.

- **Insert** - material and energy streams, property tables, master property tables, spreadsheet tables, charts and text blocks.

- **Tools** - the unit operation extension manager, the compound creation and petroleum characterization tools, the reaction manager, data regression, the script manager, the systems of units editor, the inspector reports and the AI tools.

- **Dynamics** - the dynamic mode switch, the dynamics manager, the integrator controls and the PID controller tuning tool.

- **Utilities** - the stand-alone calculations described later in this part.

- **Flowsheet Analysis** - sensitivity analysis, the multivariate optimizer, the mass and energy balance summary and the property chart.

- **Results** - the Markdown report viewer.

- **Plugins** - the plugins found in the plugins folder next to the application.

- **View** - show or hide the Editor panel, the Object Palette, the Log panel and the sub-toolbar, close all open editors, and the zoom commands.

- **Help** - the user guide, support, bug reporting and the About window.

Installed extensions add their own entries to the File, Edit, View, Tools, Utilities, Dynamics, Results and Help menus, according to the category each one declares.

The main toolbar under the menu is divided into groups: save and simulation settings; the steady-state solver, with the calculator switch, Force Solve, Solve and Abort; undo and redo; the dynamics solver; the **flowsheet states**, where the current solution can be stored under a name, restored later or removed; and the zoom, connect, delete and inspector commands.

A second toolbar, hidden by default and turned on from View \> Show Sub-Toolbar, carries the Grid, Snap and Multi-Select switches, the eight alignment and spacing commands, and a box that finds an object by its name and brings it into view.

The status bar at the foot of the window reports the last action on the left and the current zoom level on the right.

#### Appearance

The look of the application is set in the **Interface** tab of the Preferences window:

- **Theme** - Light, Dark or System default. Light and Dark are remembered between sessions and are applied from the splash screen onwards.

- **Scaling Factor** - between 0.2 and 3.0, for high-density displays. It takes effect the next time DWSIM starts.

- **Culture** - English, Portuguese (Brazil), German, Spanish, Russian, French and Simplified Chinese.

The font sizes used by the object editors and by the text reports are on the **Flowsheet** tab of the same window.

