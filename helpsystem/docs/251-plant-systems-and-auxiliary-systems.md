# Plant Systems and Auxiliary Systems

#### Overview {#overview-72}

A process plant is more than its main process. Around it there are the relief and flare system, the drains, the effluent treatment and the utilities: cooling water, steam, fuel gas, nitrogen, instrument air and fire water. Each of these systems has its own flow diagrams, line lists and data sheets, and the engineers who design it usually work on it apart from the process.

DWSIM keeps these systems in the same flowsheet as the main process. Each object and each stream records the plant system it belongs to, and it can also record an area or unit of the plant. If an object doesn’t have a system, it belongs to the main process, so a flowsheet saved with an earlier version opens with everything in the main process. With the systems in place, the flowsheet, the 3D plant, the CAD drawings and the reports can show one system at a time, and DWSIM can make the documents of each system in a folder of its own.

The plant systems, the views and the documents of a system are part of the open DWSIM, in both interfaces. The Auxiliary Systems wizard, which adds whole systems to the plant, is part of DWSIM Patreon, and each system that it adds needs the level of the blocks it uses (Section [The Auxiliary Systems Wizard](#sec:aux-wizard)).

#### The Plant Systems

A flowsheet always has the main process. The other systems are of these kinds, each with a default name, a code for the drawing numbers and a colour:

- relief and flare (REL);

- closed drain (CDR), oily water and storm drain (ODR, SDR);

- effluent treatment (ETP);

- cooling water (CWS), steam and condensate (STM), fuel gas (FGS), nitrogen (NIT), instrument air (IAS) and fire water (FWS).

You can rename a system and change its code and its colour. If you remove a system, its objects go back to the main process, and the main process itself can’t be removed.

##### Assigning the objects

Open **View \> Plant Systems \> Plant Systems Manager...** in the flowsheet window. The window lists the systems of the plant at the top, with their name, code, kind and colour, and the objects below, filtered by the system selected in the list. The objects list shows the system and the area of each object, and you can change both there. The **Add System** and **Remove System** buttons manage the list of systems.

You can also select objects on the flowsheet and use the **Plant System** entry of the right-click menu to put them in a system. In the cross-platform interface, the General Info section of each editor has the **Plant system** and **Area or unit** rows.

##### Proposals

DWSIM recognises some objects and proposes a system for them. When you click **Propose Systems**, the window lists each proposal with the reason and a check box, and **Apply the Checked Proposals** applies the ones you keep. DWSIM proposes these systems:

- the flare networks (RELIEF-NET and FLARE) and the flares go to relief and flare, and the fire water network (FW-NET) goes to fire water;

- the outlet stream of a relief valve goes to relief and flare, while the valve itself stays with the equipment it protects, as on a P&ID;

- the wastewater blocks go to effluent treatment, but only if the flowsheet also has other unit operations, because in a wastewater plant they are the main process;

- a stream of pure water vapour goes to steam, and a stream of pure nitrogen goes to nitrogen;

- a stream between two objects of the same auxiliary system goes with them, and so does a stream with an auxiliary object at one end and nothing at the other.

##### Views

The **View \> Plant Systems** menu has three views of the flowsheet:

- **Colour by system** draws a halo in the colour of its system around each object of an auxiliary system, with a legend at the bottom right;

- **Show one system** draws the chosen system in full and fades the rest of the plant;

- **Hide the systems** goes back to the plain flowsheet.

The 3D window follows the view: the items of each system take its colour, or they fade when another system is shown. When you change a system or the view, the 3D scene is built again.

#### The Documents of a System

The CAD Tools dialogs (see the section Drawings with CADCraft) have a **Plant system** row when the plant has auxiliary systems. The row works as follows:

- for the PFD and the P&ID, DWSIM draws the chosen system only. A line that crosses the boundary of the system ends at an off-page connector that names the equipment on the other side, such as “FROM PRO E-101”, and the drawing number carries the code of the system, such as PFD-CWS-001;

- for the equipment drawings, the isometrics and the data sheets, DWSIM ticks only the items of the chosen system;

- for the plot plan, DWSIM draws the whole plant and gives the equipment of the chosen system heavier outlines in its colour, with a note that names the system.

The report windows of both interfaces have a **Plant system** field, with **Whole plant** as the default. If you choose a system, the sections that list every object list only the objects of that system, the picture of the flowsheet shows the system with the rest faded, and the subtitle names the system. The sections where you chose the objects yourself keep your choice.

The Plant Systems window has two more buttons for the selected system:

- **Make the Documents** makes the PFD, the P&ID, the plot plan, the data sheets and the equipment drawings of the system, with its equipment list and line list as CSV files and a simulation file of the system, in a folder of its own (for example “CWS - Cooling water”) next to the other drawings, and then it opens the folder. The drawings need CADCraft;

- **Save as Simulation...** writes the system to a simulation file of its own. The file has the objects of the system and the streams that cross its boundary, with their conditions, so it opens with its own feeds and products.

#### The Auxiliary Systems Wizard {#sec:aux-wizard}

The Auxiliary Systems wizard adds whole systems to the plant. Open it from **View \> Plant Systems \> Add Auxiliary Systems...** in the flowsheet window, or from the **Add Auxiliary Systems...** button of the Plant Systems window. Solve the flowsheet before you open the wizard, because the systems are sized from the results of the process.

The wizard has these steps:

1.  **Main Process** offers to apply the proposals of DWSIM first, so that the objects it recognises leave the main process;

2.  **Systems** lists the systems the wizard can add, with a short description each. If a system can’t be added to this flowsheet, it shows as unavailable with the reason, and if a system needs a higher level of DWSIM Patreon, it shows the level and stays locked;

3.  one step for each chosen system, with its basis and a preview of what it will add;

4.  **Review** summarises the systems before DWSIM builds them.

When you click Finish, DWSIM adds the objects of each system below the drawing, in a region of their own, connects them to each other and to the streams of the plant, and puts them in their system. The objects that were on the flowsheet stay where they are. If a tag is already used, the new object gets a suffix, such as E-1-2. The whole wizard is one undo step.

##### Relief and flare

The step asks for the back pressure at the outlets of the relief valves that discharge to the flare (1.5 bar by default) and whether the plant drains the liquid of the flare header. The preview gives the number of relief valves, the largest load to the flare, the kind of flare and the size of the header. DWSIM turns on the relief system of the 3D plant (see the section DWSIM 3D: the Flowsheet as a 3D Plant) with this basis. At level 3 of DWSIM Patreon, the wizard can also put the flare network RELIEF-NET on the flowsheet, with its streams, in the relief system.

##### Closed drain

The drains of the fluids that burn or poison run to a closed drain drum, and its pump empties it in an hour into the slop tank. The step asks for the pressure above which a hazardous drain gets two valves in series (10 bar gauge by default). On the flowsheet, the feed of the drum is the liquid of the largest hazardous hold-up, at the flow of the pump. The objects are the drum V-CDR, the pump P-CDR, the mixer MIX-SLOP and the slop tank TK-SLOP.

##### Oily water and storm drain

The funnels of the drains of water and inert fluids and the rain of the paved process area run to an oil-water separator (API 421). The step asks for the design rain of the local IDF curve (120 mm/h by default), the runoff coefficient (0.9) and the oil content of the oily water (1 %). The rain is Q = C i A over the paved area. The separator OWS sends its oil to the slop tank, when the closed drain is added in the same run, and its water OWS-WATER on to the effluent treatment. This system needs water among the compounds.

##### Effluent treatment

The step **Effluent Sources** lists the water products of the plant, which are the product streams that are at least 90 % water, and you can choose up to six of them. The water of the oil-water separator is on the list when the oily water drain is added in the same run.

The step **Effluent Quality** gives the COD that DWSIM estimates from the theoretical oxygen demand of the dissolved organics of the sources, and the oil it estimates from the heavy hydrocarbons. Correct the COD and type the total suspended solids, the total Kjeldahl nitrogen, the ammonia, the alkalinity and the pH from the data of the plant.

The step **Treatment Train** proposes the steps from that quality, and you can change them:

- dissolved air flotation when there is oil;

- pH neutralization when the pH is outside 6 to 9;

- activated sludge, or a UASB reactor before the activated sludge when the COD is above 2 000 mg/L;

- an optional tertiary filter with UV disinfection.

The train starts with the influent characterisation of the wastewater blocks (see the section on the influent characterization of the wastewater blocks) and ends in the stream ETP-EFFLUENT. The wizard adds the compounds of the wastewater blocks to the simulation (and the gases of the biogas when the UASB reactor is chosen), and the train gets an NRTL property package of its own, so the property package of the process doesn’t change. The activated sludge uses the ideal clarifier inside the block. The effluent treatment needs level 2 of DWSIM Patreon.

##### Cooling water

Each cooler and each condenser of the process whose outlet is at least 5 K above the supply temperature gets a cooling water user. The step asks for the supply and return temperatures (30 and 40 °C by default), and the preview gives the flow of cooling water, the evaporation of the cooling tower and its make-up with the blowdown at 5 cycles of concentration. If the outlet of a cooler is too cold for cooling water, the preview says so and the cooler is left out.

Each user is a heater that reads its duty from the energy stream of its cooler, so the cooling water follows the process when its duties change. The returns join and go through the cooling tower, which cools the water back to the supply temperature, and the pump P-CW and a recycle close the loop.

##### Steam

Each heater and reboiler up to 240 °C takes steam at the lowest level that reaches its outlet: low pressure (5 bar) up to 130 °C, medium pressure (12 bar) up to 170 °C and high pressure (42 bar) up to 240 °C. A feed water pump and the boiler B-STM make steam at the highest level that is needed, and let-down valves feed the lower levels. Each user gets a steam condenser, and the condensate is collected. The step asks for the temperature of the feed water (105 °C by default). The steam flows come from the duties of the solved flowsheet, so they don’t follow the process if it changes later.

##### Fuel gas

The heaters above 240 °C are fired heaters. Natural gas goes through the knock-out drum V-FG and the pressure control valve PCV-FG to the burners of the fired heaters and of the steam boiler, when steam is added in the same run. The fuel of each burner is its duty divided by the efficiency (85 % by default) and by the heating value of natural gas. The wizard adds methane to the simulation when it is missing.

##### Nitrogen

An air compressor, an after-cooler and a PSA generator make nitrogen of about 99.5 %, which goes to the users through a receiver. Each tank takes the nitrogen that replaces the liquid it pumps out, each vessel and column takes a purge (2 Nm<sup>3</sup>/h by default), and you can add other users. The wizard adds nitrogen and oxygen to the simulation when they are missing.

##### Instrument air

A compressor, an after-cooler and a receiver feed the control valves of the plant. DWSIM counts one control loop for each valve, vessel, tank, heater, cooler, heat exchanger, pump and compressor of the process, and three for each column, and each control valve takes 1.5 Nm<sup>3</sup>/h by default. You can add other users, such as the analysers and the plant air.

##### Fire water

The Fire Water System wizard builds the network FW-NET on the plant with its defaults: hydrants on a ring and the newest standard of the location. The step asks for the kind of system and the location, and the fire protection window edits the network afterwards. The fire water needs level 3 of DWSIM Patreon.

#### From Scripts

The FluentAPI gives the systems through `flowsheet.Systems`: it adds, edits and removes systems, assigns objects and areas, lists the members of a system, and proposes and applies the systems that DWSIM recognises. `flowsheet.Systems.SaveSystem(id, path)` saves a system as a simulation, and `CadExport.ExportSystemPFD` and `CadExport.ExportSystemDocuments` make its drawings and documents.

#### Notes and Limitations

- The auxiliary systems are sized from the results of the process when the wizard runs. Only the cooling water reads the duties of the process; the other systems keep the flows of that moment, so run the wizard again on a copy of the plant after a large change.

- The moving bed biofilm reactor isn’t offered in the effluent treatment, because its steady state doesn’t converge with a separate clarifier on the first sizing.

- The instrument air and the nitrogen are estimates from rules of thumb and the count of equipment on the flowsheet; replace them with the data of the project when you have them.

- The classic object editors don’t have the system and area rows. Use the right-click menu and the Plant Systems window instead.

