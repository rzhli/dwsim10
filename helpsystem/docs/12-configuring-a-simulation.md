# Configuring a Simulation

In order to run a simulation/flowsheet, you need to add some Compounds, set up a Property Package, add Objects to the Flowsheet and connect them to each other following the process flow.

The first two are done in either of two places. The **New Simulation** wizard walks through them in order when a simulation is created, and the **Simulation Settings** window, opened from Edit \> Simulation Settings or with Alt+M, holds the same settings permanently and is where they are changed afterwards. The wizard completes the simulation when you click Finish, and Cancel undoes what it did. The Simulation Settings window doesn’t have an OK button: every change in it is written to the simulation as soon as it is made.

The steps of the wizard are listed down its left-hand side: Starting Point, Process (when you start from a process of the catalog), Compounds, Reactions (when DWSIM finds reactions between the compounds), Property Package, and Units and Options. The Simulation Settings window presents the same material as tabs: Compounds, Thermodynamics, Reactions, Mass and Energy Balances, System of Units, Behavior, Object Properties and Details.

#### Process {#sec:process-catalog}

The **Process** step lets DWSIM set the simulation up for a typical process. It appears when you choose **A Process of the Catalog** on the Starting Point step. With **Blank Simulation**, you choose the compounds, the property package and the reactions yourself on the next steps.

To use it, pick an industry in the list above the processes (or keep **All industries**) and a process in the list. The search box finds a process by its name, its description, its compounds or its industry. The panel on the right describes the process and lists its compounds, property package, reactions, system of units and starting flowsheet. A process that needs a Patreon unit operation or property package shows the same level badge (L1, L2 or L3) as the object palette.

When you leave the step, DWSIM adds the compounds, the property package and the reactions of the process to the simulation, sets its system of units, and records the process type and the key compounds in the simulation metadata. The next steps show what was added, and you can change any of it. If you go back and pick another process, what the first one added is taken out again, and if you click Cancel, all of it is taken out.

Under the list, **When you click Finish** chooses what happens at the end of the wizard:

- **Leave the flowsheet empty:** The wizard doesn’t add any object to the flowsheet. It is the default for a process that doesn’t have a starting flowsheet.

- **Build the starting flowsheet:** The wizard adds the feed streams, the main unit operations and their connections, with specifications that let the flowsheet solve as it is, and lays them out. It is the default for a process that has a starting flowsheet. The feed compositions and the specifications are only a starting point: check them against your own process before you use the results.

- **Ask the AI Assistant for it:** The wizard sends the process to the DWSIM Assistant, which builds a starting flowsheet. This option appears when the Assistant is installed.

Some processes, such as the kraft pulp mill or the Bayer alumina refinery, are offered only as ready-made simulations. The panel of such a process says so, and its simulations are on the Examples and Cases page of the welcome screen.

The processes come from catalog files built into DWSIM. You can add processes of your own, or replace a built-in one with the same id, by placing catalog files (JSON) in the Process Catalog folder of DWSIM Application Data in your Documents folder.



<a id="fig:newsim-process-cp"></a>
![<span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>The Process step of the New Simulation wizard.](images/screens111/newsim_process_cp.png)

*Figure 1: <span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>The Process step of the New Simulation wizard.*



#### Components/Compounds

There are two essential information required by DWSIM in order to correctly start a simulation. The first refers to the available components (or compounds).

The compound list is the **Compounds** step of the wizard and the **Compounds** tab of the Simulation Settings window. To add a compound to the simulation, find it with the search box and tick it on the list. To remove an added compound, untick it.

Compounds that are not in the databases shipped with DWSIM can be created or imported with the tools in the **Tools** menu, described later in this part.



<a id="fig:newsim-compounds-cp"></a>
![<span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>The Compounds step of the New Simulation wizard.](images/screens111/newsim_compounds_cp.png)

*Figure 2: <span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>The Compounds step of the New Simulation wizard.*



#### Property Packages

The Property Package consists in a set of methods and models for the calculation of physical and chemical properties of material streams in the simulation. It is composed of a thermodynamic model - an equation of state or a hybrid model - and methods for property calculation, like the surface tension of the liquid phase.



<a id="fig:newsim-package-cp"></a>
![<span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>The Property Package step of the New Simulation wizard.](images/screens111/newsim_package_cp.png)

*Figure 3: <span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>The Property Package step of the New Simulation wizard.*



Property packages are added on the **Property Package** step of the wizard and on the **Thermodynamics** tab of the Simulation Settings window. On the wizard, a click on a recommended package or a choice in the list adds a copy of it to the simulation, and on the Thermodynamics tab, a choice on the combobox does the same. The same package can be added more than once, with different settings each time.

The added packages are listed underneath in a grid, where the name can be edited and each one can be inspected, copied or removed.**Configure** brings up the property package editor, whose tabs are:

- **Interaction Parameters** - the binary parameters of the model, shown only for the packages that use them. Missing pairs can be estimated or regressed from experimental data.

- **Equilibrium Calculations** - the numerical method used for the phase equilibrium calculations (Nested Loops, Inside-Out or Gibbs Minimization), the type of equilibrium to force, the fail-safe procedure and the convergence tolerances.

- **Property Calculations** - which correlation is used for each physical property.

- **Electrolyte Settings** - the reaction set and the solver settings of the electrolyte packages, shown only for them.

- **Advanced Settings** - the compounds forced into the solid phase, and the property overrides described in the Python scripting chapter.



<a id="fig:Viewing-Property-Packages"></a>
![<span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Added property packages on the Thermodynamics tab of the Simulation Settings window.](images/screens102/Captura de tela 2026-08-21 101745.png)

*Figure 4: <span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Added property packages on the Thermodynamics tab of the Simulation Settings window.*






![The property package editor.](images/screens102/Captura de tela 2026-08-21 101759.png)

*The property package editor.*



###### Multiple Property Packages

DWSIM allows multiple Property Packages to be added to a single simulation (Figure [4](#fig:Viewing-Property-Packages)), which can be associated with each unit operation and material stream on an individual basis.

###### Skip Equilibrium Calculation in Well-Defined Streams

Tells the Flowsheet Solver to avoid rework and skip equilibrium calculations in Material Streams connected to specific ports like Separator Vessel and Distillation Column outlets.

###### Force Material Stream Phase

You can override the equilibrium phase for **all** Material Streams in the flowsheet by setting this property property to the desired value (*Vapor*, *Liquid* or *Solid*. The default value is *Do Not Force*.

When this property is set to one of the phase names (*Vapor*, *Liquid* or *Solid*), the equilibrium calculation for all Material Streams is bypassed and all compounds are put into the selected phase with the same composition as the mixture.

#### Systems of Units

Three basic units systems are present in DWSIM: **SI System** (selected by default), **CGS System** and **English (Imperial) System**. The units system in use is selected on the **System of Units** tab of the Simulation Settings window, which also lists the unit chosen for every quantity.




![The System of Units tab of the Simulation Settings window.](images/screens102/Captura de tela 2026-08-21 101814.png)

*The System of Units tab of the Simulation Settings window.*



You can also create a custom system of units, from **Tools \> Systems of Units**. A new set starts as a copy of an existing one, and each quantity is then given the unit you want. It is worth remembering that the units system can be changed at any time during the simulation - every value on screen is converted immediately.




![Creating a new System of Units.](images/screens102/Captura de tela 2026-08-21 101826.png)

*Creating a new System of Units.*



