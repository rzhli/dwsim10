# Welcome Screen

When DWSIM starts, it shows the welcome screen (Figure [1](#fig:figura-boasvindas)). The screen fills the main window until you create or open a simulation. You can close it with the button at its top right corner, and View \> Home Screen shows it again.



<a id="fig:figura-boasvindas"></a>
![The start page of the DWSIM welcome screen.](images/screens110/welcome_classic.png)

*Figure 1: The start page of the DWSIM welcome screen.*



The bar on the left shows the name and the version of DWSIM and the four pages of the screen. At the bottom of the bar, DWSIM shows your membership level and a link that compares the levels. The four pages are the following:

- **Start Page:** This page shows the simulations you opened last, in one row, and the cards that start the main tasks. The cards are in five groups: Simulate, Safety and Relief, Flow and Production, Plant Operation, and Data.

- **Recent Files:** This page lists every simulation you opened recently. When you click one, the panel on the right shows its property package, its compounds and a summary of the flowsheet, and a double-click opens it.

- **Examples and Cases:** This page lists the samples installed with DWSIM and the cases of the online Case Library (Figure [2](#fig:welcome-examples)). You can filter them by industry, by kind of study and by source. The links next to the source filter open the repository of the Case Library and the page where you can contribute a case.

- **Learn:** This page links to this user guide in PDF and in HTML, the online tutorials, the API documentation, the literature about DWSIM, and the page where you can support the project.



<a id="fig:welcome-examples"></a>
![The Examples and Cases page of the welcome screen.](images/screens110/welcome_examples_classic.png)

*Figure 2: The Examples and Cases page of the welcome screen.*



When you click a card, DWSIM opens a short wizard. The wizard asks for the few things the task needs, builds the flowsheet and then opens the tool. The cards are the following:

- **New Simulation:** You choose the compounds, the property package and a typical process, and DWSIM starts from a ready flowsheet.

- **New Dynamic Simulation:** The wizard turns a converged steady-state flowsheet into a dynamic model with controllers, events and an integrator.

- **From a Drawing or Another Simulator:** DWSIM builds the flowsheet from a PFD or a P&ID, or it imports a simulation made in another simulator. The card shows when the drawing import or the simulation import is installed.

- **Describe It to the AI Assistant:** You describe the process in your own words, and the assistant builds the flowsheet. The card shows when the AI Assistant is installed.

- **Depressurization Study:** The study follows the pressure and the temperature of a vessel during blowdown, with or without a fire.

- **Flare Network:** You rate an existing flare network, or you design a new one from the relief loads. This card needs level 3.

- **Fire Water System:** You design or check a hydrant, sprinkler, deluge or foam system against the standard of the site. This card needs level 3.

- **Process Safety Study:** You run a HAZOP, a preliminary hazard analysis, a LOPA or a management of change on a flowsheet. This card needs level 2.

- **Integrated Production:** DWSIM couples the reservoir, the wells and the gathering network up to the inlet of the plant. This card needs level 3.

- **Digital Twin:** You connect a flowsheet to the data of the plant and follow the process as it runs. This card needs level 3.

- **Operator Training:** You build an operator training simulator from a dynamic flowsheet, with an HMI and guided exercises. This card needs level 3.

- **Compounds and Data:** You create compounds and solids, regress interaction parameters and manage the compound databases.

If a card needs a membership level, it shows the level as a badge (L2 or L3). When your level is lower than the one the card needs, the card also shows a lock, and a click on it opens the comparison of the levels.

The following items are displayed on DWSIM’s main window:

- ***Menu bar***, with buttons to open/save/create simulations, component creator and data regression cases, configure the active simulation, general preferences, launch tools, configure the child windows view mode, etc.;

- ***Button strip,*** to open, save and create new steady-state simulations, component creator and data regression cases.

There are various ways to access the most commonly operations with simulation files and component creator/data regression cases - open, save and create. In the next sections you will be guided through some necessary steps to create and configure a steady-state simulation, a compound creator and/or a data regression case.

