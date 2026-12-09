# HAZOP Study

#### Overview {#overview-73}

A hazard and operability study (HAZOP) goes through a plant one part at a time and asks, for each process variable, what happens if it deviates from the design intent: more pressure, less flow, no level, reverse flow. For each deviation the team writes down the causes, the consequences, the safeguards that detect or stop it, the risk, and the recommendations. The method is described in IEC 61882 \[1\], and the CCPS guidelines \[2\] and the HAZOP guide of Crawley and Tyler \[3\] describe how a team runs it.

A HAZOP team spends much of its time copying information that already sits in the simulation: the operating conditions of each line, the loops, the alarm limits, the interlocks and the relief valves. The HAZOP study of DWSIM starts from that information. DWSIM proposes the nodes, writes the causes it can find in the flowsheet with their safeguards, and gives each cause its numbers from the steady model and, when the flowsheet has a dynamic setup, from a dynamic run. The team reads, corrects and completes the worksheet, ranks the risks and writes the recommendations. Whatever the program or the AI assistant proposes stays a draft until the team accepts it.

The HAZOP study is part of DWSIM Patreon, level 2 (Premium), in the Classic interface and in the cross-platform interface. Once the subscription is active, a **Process Safety** menu appears on the main menu bar with the **HAZOP Study** entry. The studies are kept inside the simulation file, so they travel with the flowsheet, and a flowsheet can hold several studies. The grey line at the foot of the window says where the study stands: the nodes, the deviations without a cause, the drafts to review, the causes without a rank and the open actions.

#### The study and its template

The **Study** tab holds the name of the study, the facility, the scope, the basis (the design case and its revision), the team and the sessions. **New study** starts a study on the IEC 61882 template in English, and the **Template** list with **Use this template** changes it. A template sets the language of the study, its process parameters, the guide words of each parameter, the columns of the worksheet and the risk matrix.

DWSIM ships the IEC 61882 template in English and in Portuguese. It has the eleven guide words of IEC 61882:2016 (no, more, less, as well as, part of, reverse, other than, early, late, before, after), ten parameters (flow, pressure, temperature, level, composition, reaction, phase, utilities, start-up and shutdown, maintenance), the thirteen columns of the standard worksheet and a 5x5 risk matrix with the categories Low, Medium, High and Very high. A company can copy the template, change it and export it as a JSON file that others import. Once a study has nodes it keeps its template, because the deviations of the worksheet follow it.



<a id="fig:hazop_study"></a>
![The Study tab of the example study: details, template, team and sessions.](images/screens_hazop/hazop_en_01_study.png)

*Figure 1: The Study tab of the example study: details, template, team and sessions.*



#### Nodes

**Propose nodes** divides the flowsheet into nodes. Each node starts at a main item (a vessel, tank, column, exchanger, heater or cooler, reactor, pump, compressor or expander) and takes the lines around it up to a boundary. A boundary is a control valve, a valve whose pressure drop is above a limit (3 bar by default), a relief valve or another main item. The valve at a boundary goes with the node upstream of it, a mixer goes with the node it feeds, and a splitter goes with the node that feeds it. The controllers and the instruments go with the node of what they measure, and DWSIM writes a design intent for each node from its operating conditions.

The team then shapes the nodes. It can merge nodes, make a new node of some objects of another (**Make a node of these**), rename them, change their design intent and colour, and add or remove objects. The objects of the flowsheet that aren’t in a node are listed under the node grid. When a node is selected, it shows in its colour on the 2D flowsheet, in the 3D window (**Show in 3D**) and on the P&ID (**P&ID of the node**, which CADCraft draws with every node in its colour and number).

Under the objects, the Nodes tab has the design limits of the node’s equipment. Until the team writes the values of the data sheets, DWSIM estimates them as 1.1 times the operating pressure (at least 1 bar above it) and the operating temperature plus 25 °C, and marks them as estimates. Below the design limits, the manual isolation grid gives the valves where the field operator can isolate the node and the walk to each one (section [Manual isolation and the 3D window](#sec:hazop_3d)).



<a id="fig:hazop_nodes"></a>
![The Nodes tab with the V-100 gas line, a node that the team made out of the V-100 node.](images/screens_hazop/hazop_en_03_gas_node.png)

*Figure 2: The Nodes tab with the V-100 gas line, a node that the team made out of the V-100 node.*



#### Deviations, causes and safeguards

**Suggest from the model** on the Worksheet tab fills the deviations of the node from the template and adds the causes the model can find by rule:

- a control valve that fails closed, fails open, sticks or passes, on the gas or the liquid outlet of a vessel or on its feed;

- a manual valve closed by mistake or opened too far;

- a valve of the node upstream that fails open and lets gas blow by into the node;

- a pump or a compressor that stops, which also brings back-flow;

- the loss of cooling or heating in a cooler or a heater, and fouling or a tube leak in an exchanger;

- a loop sensor that reads low or high, which makes the controller move its valve the wrong way;

- a change in the feed, the failure of the instrument air or of the power, and a pool fire under each vessel.

Each cause comes with the safeguards the flowsheet holds for its deviation: the H, HH, L and LL alarms of the gauges, the controllers, the interlocks of the Operator Training Simulator and the relief valves. A safeguard that depends on the object that failed is left out. The gauges that watch a node are its own and every gauge that measures one of its objects or an object connected to them, so a pressure transmitter of a vessel still guards the vessel when the team puts it in the node of the vessel’s gas line. For example, an interlock that closes the same valve that failed open doesn’t count, and a controller doesn’t protect against the failure of its own valve or its own sensor.

The causes of the model come in as drafts, in italics, with the source “model”. The team accepts them one by one (**Accept**) or all at once (**Accept all drafts**), removes the ones that do not apply, edits their text and adds its own causes, which the rules cannot see: human error, maintenance, corrosion, external events, the hazards of the substances. A deviation that does not apply to the node can be marked as such, and the worksheet hides it.

The buttons above the worksheet come in four groups: **Model** for what DWSIM computes (**Suggest from the model**, **Quantify with the model** and **Dynamic run...**), **Causes** for what the team does to the rows (**Add cause**, **Remove cause** and **Not applicable**), **Drafts** for the causes that the rules wrote, and **Assistant** for the proposals of the AI assistant.

#### Steady quantification

**Quantify with the model** gives each cause of the node its numbers from the steady model. The results go to the Model result column and to the report.

Blocked outlet:  
the vessel can reach the highest pressure upstream of it (the settle-out pressure), which the study compares with its design pressure. When the pressure goes above the design pressure, the relief load is the flow of the blocked line, and DWSIM sizes the orifice with API 520 Part I \[4\] for the relieving pressure at 10 % overpressure. On a liquid outlet, the study also gives the time the level takes to reach the top of the vessel.

Valve fully open:  
the flow comes from the valve’s own Kv with the equations of IEC 60534-2-1 \[6\]. On the liquid outlet of a vessel, the gas blows by into the vessel downstream, and the study gives the gas flow, how many times it is the normal gas flow of that vessel, and the relief load when the upstream pressure is above its design pressure.

Loss of cooling or heating:  
DWSIM solves the flowsheet again with the duty at zero, reports the outlet temperature before and after, and puts the flowsheet back as it was.

Pool fire:  
the heat input on the wetted area of the vessel and the relief load follow API 521 \[5\].

#### Dynamic runs

When the flowsheet has a dynamics schedule with an integrator, **Run in the dynamic model** runs each cause of the node in the dynamic model, through the session of the Operator Training Simulator, while the operator doesn’t act. **Dynamic run...**, in the Model group above the worksheet, shows the settings of the runs. They choose the schedule, the stored state the runs start from, the duration of each run (30 min by default), when the fault starts (1 min by default) and the time the operator needs to answer an alarm (10 min by default). Each fault runs once, even when several deviations share it, and the plant goes back to its state after each run.

The run records the alarms and the trips with their times. The process safety time of a deviation runs from its first alarm (H or L) to its limit, which is the HH or LL alarm or a trip whose condition watches the same variable. The worksheet marks in red the causes where that time is shorter than the operator’s response time, and the causes whose limit comes without an alarm before it. For the stuck level valve LV-100 of the two-stage separation plant, the level reaches H at 17:05 and HH at 27:00 of the run: the operator has 9.9 minutes, less than the 10 minutes of the response time.



<a id="fig:hazop_dynamic"></a>
![The worksheet of node V-100 with the result of a dynamic run.](images/screens_hazop/hazop_en_05_worksheet_dynamic.png)

*Figure 3: The worksheet of node V-100 with the result of a dynamic run.*



#### Manual isolation and the 3D window {#sec:hazop_3d}

The manual isolation grid of the Nodes tab lists the valves where the field operator can isolate the node: its manual valves, the bypass station of each control valve, and the valves that exist only in the 3D field. For each one it gives the walk from the control room. Once the 3D window has been opened for the flowsheet, it reports the doors of its control rooms, and DWSIM estimates the walk as the shortest path along the plant’s axes from the nearest door, at 1.2 m/s. When someone walks from the door to a valve in the field operator mode of the 3D window and turns it, the window times the walk, and that time takes the place of the estimate.

Once the walk is known, each cause of the model gets a “Manual isolation” safeguard that says what the field operator does (open the bypass of a stuck valve, close the block valves of a valve that failed open, close or open a manual valve) and how long the walk takes. The dynamic run compares the walk plus one minute to get ready with the time the process allows: the process safety time, or the time from the fault to the limit when an alarm doesn’t come before it.

When a row of the worksheet is selected, the 3D window puts pins over the place of the consequence (the vessel whose level or pressure reaches its limit), the relief point, the object that fails, and the valve of the manual isolation with its walk.



<a id="fig:hazop_3d"></a>
![The 3D window with node V-100 in its colour and the pins of the stuck LV-100: the level limit of V-100, and the cause with the walk to the LV-100 bypass.](images/screens_hazop/hazop_3d_pins.jpg)

*Figure 4: The 3D window with node V-100 in its colour and the pins of the stuck LV-100: the level limit of V-100, and the cause with the walk to the LV-100 bypass.*



#### Ranks, recommendations and actions

Each cause has a severity and a likelihood before the recommendations and again after them, and the matrix of the template gives the risk category of each pair. The worksheet colours the risk cells by category. Each line of the Recommendations column becomes an action with a number, an owner, a due date, a status (open, in progress, closed) and a response. The **Actions** tab lists them with filters by node, risk and status, and the **Risk matrix** tab counts the causes in each cell of the matrix, before and after the recommendations.



<a id="fig:hazop_actions"></a>
![The action list of the example study.](images/screens_hazop/hazop_en_06_actions.png)

*Figure 5: The action list of the example study.*





<a id="fig:hazop_matrix"></a>
![The risk matrix of the example study, before and after the recommendations.](images/screens_hazop/hazop_en_07_matrix.png)

*Figure 6: The risk matrix of the example study, before and after the recommendations.*



#### Reports

**Export report** writes, into a folder, the report in Word and in PDF, the Excel workbook with the study, a sheet per node and the action list, the action list on its own, and the P&IDs with the nodes in their colours (one with every node, and one per node). The report has the study details, the team and sessions, the template, a picture of the flowsheet with the nodes, one worksheet per node with the numbers of the model, the scenarios of the dynamic runs grouped by fault with their trends, the risk matrix and the action list. When the AI assistant brought items to the study, the report ends with them and with the team’s answer to each (section [Hints and reviews](#sec:hazop_hints)). **Document form...** chooses the form of the report, Petrobras N-381 or ISO 7200, and fills in its fields (section [Document forms](247-drawings-with-cadcraft.md#sec:document_forms)).

The HAZOP studies also go to the simulation report. When the flowsheet has a HAZOP study and the subscription is Premium, the Report window of the Results menu offers the section **HAZOP Study**, in which you tick the studies that the report brings. The section is written with the other sections of the report, as PDF, Word, Excel or HTML.

#### The AI assistant

The DWSIM AI assistant has tools for the HAZOP study. It reads the study, the nodes and the numbers of the model, and it drafts what the rules cannot see. A cause that the assistant adds comes in as a draft with the source “assistant”. For a cause that the worksheet already has, what the assistant proposes (consequences, safeguards, recommendations and ranks) waits in that cause until the team clicks **Accept proposal** or **Reject proposal**.

#### Hints and reviews {#sec:hazop_hints}

The HAZOP window has a **Hints** panel beside its tabs. When a row of the worksheet or of the node list has open hints, a bulb shows in its header: yellow for information, orange when one of the hints is a warning. The panel shows the hints of the selected row (the cause, its deviation and its node), or of the whole study on the tabs without a selection. The **Hints** button on top counts the open hints and hides or shows the panel, and the list above the hints shows all of them, only the warnings, or only the ones from the assistant. When the team selects a hint, the panel shows its text, its evidence and where it comes from, and three buttons answer it: **Accept** (or **Accept the proposal**, which writes the hint’s proposal into the cause), **Set aside**, and **Show the row**.

##### DWSIM’s checks

DWSIM checks the study by itself every time it changes, without the AI assistant and at no cost. The checks find:

- a safeguard that needs the object that fails, or an alarm or a trip that reads the same transmitter as the control loop that fails;

- an alarm that leaves the operator less time than the study’s operator response time before the trip, the relief or the design limit;

- a peak pressure above the design pressure without a relief device;

- accepted causes without a rank, high risks without a recommendation, and ranks after the recommendations that are worse than before;

- deviations without causes, and nodes with only equipment causes;

- design limits that are still estimates;

- actions without an owner or a due date, overdue, or vaguely worded.

A finding can’t be accepted. It goes away when the team changes the study, or when the team sets it aside because it doesn’t agree with it.

##### Reviews by the assistant

The buttons **Review this node**, **What’s missing?** and **Challenge this ranking** send a request about the selected node or cause to the AI assistant, which opens on the flowsheet with the request as the user’s question. The assistant reads DWSIM’s findings and the worksheet, and it writes its points as hints on the panel, each with its evidence and, for a cause, an optional proposal. Its hints enter the study only when the team accepts them.

The depth of the review follows the AI model. A model on the user’s computer with fewer than 30 billion parameters reviews at the basic depth: it explains DWSIM’s findings in the chat and writes at most two hints, without proposals. A larger local model or a hosted model (Claude, GPT, Gemini) reviews at the full depth: it also reads the node’s alarms and model results, searches its knowledge base for the checklist of the equipment, the criteria of independent protection layers and the human error and maintenance causes, and writes hints with proposals. The assistant’s settings page has the option **Safety review depth** to fix the depth.

For the cause “LV-100 fails closed” of the example, a full review by claude-opus-5-5 wrote four hints (figure [7](#fig:hazop_hints)). The first says that the manual bypass of LV-100 can’t count as an independent protection layer, because an alarm doesn’t call the operator to it in the dynamic run. The second says that the consequences leave out the 37.1 bar g of the run. The third proposes the ranks 4D before and 4B after a high-high level trip and a relief valve. The fourth says that LIC-100 and the level alarms read the same transmitter.



<a id="fig:hazop_hints"></a>
![The hints of the cause “LV-100 fails closed”: DWSIM’s findings (yellow and orange) and the review of the AI assistant (blue).](images/screens_hazop/hazop_en_08_hints.png)

*Figure 7: The hints of the cause “LV-100 fails closed”: DWSIM’s findings (yellow and orange) and the review of the AI assistant (blue).*



##### The preliminary hazard analysis

The window of the preliminary hazard analysis (PrHA, APR in Portuguese) has the same panel, with the bulbs on the lines of its worksheet and on the buildings of its siting. Its checks find an occupied building that the siting asks to strengthen or move while the worksheet’s recommendations don’t name it, every muster point inside the hazard zone of a scenario, a largest fire that needs more water than the fire outlets give, categories after the recommendations that are worse than before or lower without a note, a line of the highest severity without a recommendation that isolates the inventory, the team’s categories two or more steps away from DWSIM’s, and HAZOP recommendations for a node that its PrHA lines don’t mention. A hint of the assistant about a line can carry a change to it, which DWSIM writes into the line when the team accepts it.

##### The record in the report

When the study has items from the assistant, the report ends with a section **Items assisted by the AI**. It lists each cause the assistant drafted, each proposal and each hint it wrote, with the model, the date and the team’s answer (accepted, set aside, or waiting for the team), and the findings of DWSIM’s checks that the team set aside. The HAZOP workbook and the PrHA workbook have the same list in a sheet, and in the worksheets the causes that the assistant drafted carry the mark (AI).

#### Example: the two-stage separation plant

The tutorials of DWSIM have an example study of the two-stage separation plant of the Operator Training course, in the file `hazop_two_stage_separation.dwxmz`, which holds the same study in English and in Portuguese. A feed of 10800 kg/h enters the separator V-100 at 30 bar through the manual valve FV-100. PIC-100 holds the pressure of V-100 with PV-100 on the gas outlet, and LIC-100 holds its level with LV-100, which lets the liquid flash into the separator V-200 at 8 bar.

DWSIM proposed two nodes, V-100 and V-200, and the team made a third one out of the V-100 node for the gas line (streams 3 and 4, PV-100 and its loop). The model found 55 causes in the three nodes, and the team added two: a hydrate plug in the gas line on a cold day, and the drain of V-100 left open after maintenance. A door of the control room was placed 25 m and 20 m away from the corner of the plant, and one walk to the bypass of LV-100 was timed in the field at 96 s. Table [1](#tab:hazop_example) gives some of the numbers of the study.



<a id="tab:hazop_example"></a>



| **Cause** | **What the model gives** |
|:---|:---|
| PV-100 fails closed | V-100 can reach 44 bar g, above its design 31.9 bar g (estimated); a relief load of 1.13 t/h needs 0.07 in$^2$ (API 520, orifice D). PIT-100 reaches H at 02:25 and HH at 03:40 of the run, and the high pressure trip acts at 03:45: 1.3 min for the operator. |
| LV-100 fails open | 2.62 t/h of gas blow by into V-200, 3.9 times its normal gas flow; V-200 would need 0.596 in$^2$ (orifice H) at 8 bar g. LIT-100 reaches L at 04:45 and LL at 06:55, and the low level trip acts at 07:00. |
| LV-100 stuck | LIT-100 reaches H at 17:05 and HH at 27:00: 9.9 min, less than the 10 min of the operator’s response. The field operator opens the LV-100 bypass in about 2.6 min (the timed walk plus 1 min). |
| LV-100 fails closed | The level of V-100 reaches the top in about 15 min (4.2 m$^3$ free at 16.3 m$^3$/h). |
| Pool fire under V-100 | 8.3 m$^2$ wetted take 245 kW; a relief load of 2.8 t/h needs 0.158 in$^2$ (API 521 and API 520, orifice E). |

Table 1: Numbers of the example study from the steady and the dynamic model.



The team ranked eight causes. Before the recommendations, six of them were High and two Medium; with the recommendations in place, all eight are Medium. The report of the example study (60 pages) is published with the tutorials, together with the Excel workbook.

#### Limitations

- The rules find only the causes that the flowsheet can show (equipment, valves, instruments and utilities). Human error, maintenance, corrosion, external events and the hazards of the substances are left to the team and to the AI assistant.

- The steady numbers of a blocked outlet are relief-study estimates: the highest pressure upstream of the vessel and the flow of the blocked line. The dynamic runs give the times, and they need a dynamics schedule with an integrator.

- The design limits are estimates until the team writes the values of the data sheets.

- The hints of the AI assistant are as good as the model that writes them. A small local model explains DWSIM’s findings, and the team weighs a hint like any other contribution to the study.

- The walk estimate follows the plant’s axes and doesn’t know the obstacles between the door and the valve; a walk timed in the field is the better number.

#### References

IEC 61882:2016, Hazard and operability studies (HAZOP studies), Application guide, International Electrotechnical Commission, Geneva, 2016.

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3rd ed., Wiley/AIChE, New York, 2008.

F. Crawley, B. Tyler, HAZOP: Guide to Best Practice, 3rd ed., Elsevier, Amsterdam, 2015.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10th ed., American Petroleum Institute, Washington, 2020.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

IEC 60534-2-1:2011, Industrial-process control valves, Part 2-1, Flow capacity, Sizing equations for fluid flow under installed conditions, International Electrotechnical Commission, Geneva, 2011.

