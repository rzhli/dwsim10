# LOPA Study

#### Overview {#overview-74}

A layer of protection analysis (LOPA) takes the scenarios of a hazard study with the worst consequences and puts numbers on them. For each scenario it starts from the frequency of the initiating event, multiplies it by the enabling conditions and the conditional modifiers, and then by the probability of failure on demand (PFD) of each independent protection layer. The result is the mitigated frequency, which the study compares with the tolerable frequency of the consequence’s severity. When the mitigated frequency is above the tolerable one, the gap gives the risk reduction that a safety instrumented function (SIF) has to bring, and so its safety integrity level (SIL). The method is described in the CCPS books on LOPA \[1, 2, 3\], and IEC 61511-1 \[4\] sets the requirements of the SIFs.

The LOPA study of DWSIM follows a HAZOP study of the same flowsheet (Section [§](254-hazop-study.md#sec:hazop)). It takes its scenarios from the accepted causes of the HAZOP study and its candidate layers from their safeguards, and it takes its numbers from a catalog in which every entry carries its source. Before the study credits a layer, DWSIM checks the layer against the flowsheet and against the dynamic runs of the HAZOP study. Whatever the AI assistant proposes waits for the team.

The LOPA study is part of DWSIM Patreon, level 2 (Premium), in the Classic interface and in the cross-platform interface. Once the subscription is active, the **Process Safety** menu has the **LOPA Study** entry. The window has the tabs **Study**, **Criterion**, **Catalog**, **Scenarios** and **Results**, in the order of the work, and the buttons **New study**, **Delete**, **Save** and **Export report...** on top. The **Hints** button, next to them, shows and hides the hints panel at the right of the tabs. The grey line at the foot of the window says where the study stands: the scenarios, the ones without the frequency of their initiating event, and the hazardous events above the criterion. The labels of the window are in English in both languages. The studies are kept inside the simulation file, so they travel with the flowsheet.

#### The study

**New study** starts a study that follows the first HAZOP study of the flowsheet. The new study takes the language of that HAZOP study and the levels of its risk matrix. When the flowsheet has more than one HAZOP study, the **HAZOP study** list on the Study tab picks the one to follow, and the line under it sums up that study. Once the LOPA study has scenarios, it keeps its HAZOP study, so the team starts a new study to follow another one. The Study tab also holds the name, the facility, the scope, the description, the team and the sessions.



<a id="fig:lopa_study"></a>
![The Study tab of the example study, which follows the HAZOP study “Unit 100 HAZOP”.](images/screens_lopa/lopa_01_study.png)

*Figure 1: The Study tab of the example study, which follows the HAZOP study “Unit 100 HAZOP”.*



#### The criterion

The **Criterion** tab gives the tolerable frequency of each severity level and the highest frequency of each likelihood level. The levels are the ones of the risk matrix of the HAZOP study. When the matrix doesn’t give the numbers, DWSIM proposes $10^{-2}$ per year for the lowest severity and ten times less for each level up, and 1 per year for the highest likelihood and ten times less for each level down. Table [1](#tab:lopa_criterion) gives the defaults for the IEC 61882 template of the HAZOP study. A company writes its own risk criterion in the cells.



<a id="tab:lopa_criterion"></a>



| **Severity**   | **Tolerable frequency** | **Likelihood** | **Highest frequency** |
|:---------------|:------------------------|:---------------|:----------------------|
| 1 Negligible   | $10^{-2}$             | A Remote       | $10^{-4}$           |
| 2 Minor        | $10^{-3}$             | B Unlikely     | $10^{-3}$           |
| 3 Moderate     | $10^{-4}$             | C Possible     | $10^{-2}$           |
| 4 Major        | $10^{-5}$             | D Likely       | $10^{-1}$           |
| 5 Catastrophic | $10^{-6}$             | E Frequent     | 1                     |

Table 1: The default criterion for the IEC 61882 template, per year.



The tolerable frequencies decide whether a hazardous event meets the criterion. The highest frequencies of the likelihood levels turn the mitigated frequency of a scenario into a likelihood level, which the study can propose to the HAZOP worksheet. Under the tables, the team sets the severity from which the scenarios go to the LOPA. By default it is the second highest level, so the scenarios of the two highest levels go to the LOPA. When the option **The scenarios of the same hazardous event add up against its tolerable frequency** is on, the scenarios that lead to the same hazardous event add their frequencies, and the sum must meet the lowest tolerable frequency among them.



<a id="fig:lopa_criterion"></a>
![The Criterion tab with the levels of the IEC 61882 template.](images/screens_lopa/lopa_07_criterion.png)

*Figure 2: The Criterion tab with the levels of the IEC 61882 template.*



#### The catalog

The **Catalog** tab shows the catalog that gives the study its numbers. DWSIM ships the catalog “Open sources (DWSIM)”, with 18 initiating events and 16 protection layers. Its values come from documents that anyone can read for free, and each value carries its source: most of them come from the EGPC-PSM-GL-015 LOPA guideline \[5\], which reproduces the tables of CCPS \[2\], and the others from the free edition of the Kenexis SIS Engineering Handbook \[6\]. Each initiating event lists the malfunctions of the HAZOP model that take it, and each protection layer gives the kind of safeguard that takes it by default. Among the entries are the BPCS control loop failure (which includes its transmitter and control valve) at 0.1 per year, the failure of a pump, compressor, fan or blower, the loss of a utility and the loss of power at 0.1 per year, the operator’s failure to do a routine task at 0.01 per opportunity, the operator’s response to an alarm with 10 min or more at a PFD of 0.1, a spring-loaded relief valve at 0.01, and a SIF of SIL 1, 2 and 3 at 0.1, 0.01 and 0.001.

DWSIM’s catalog stays as it is. The team copies it to put in the company’s numbers, exports a catalog as a JSON file that others import, and puts a catalog on the study, as it does with the templates of the HAZOP study.



<a id="fig:lopa_catalog"></a>
![The Catalog tab with DWSIM’s catalog of initiating events and protection layers.](images/screens_lopa/lopa_08_catalog.png)

*Figure 3: The Catalog tab with DWSIM’s catalog of initiating events and protection layers.*



#### Scenarios

**Take the scenarios from the HAZOP study** on the Scenarios tab takes every accepted cause whose severity before the recommendations is at or above the criterion’s. The causes that the team hasn’t ranked stay out until the team ranks them, and the same button takes them later without touching the existing scenarios. When the cause is a malfunction of the model, DWSIM gives the scenario its initiating event from the catalog: a control valve that fails or a sensor of a loop that reads wrong takes the BPCS control loop failure, a pump or a compressor that stops takes the failure of a pump or compressor, and the loss of a utility or of the power takes its own entry. For the causes that the team wrote, the team picks an entry of the catalog or writes its own frequency. An operator error happens once in so many tasks, so its entry is a probability per demand, and the frequency is that probability times the demands per year.

Each scenario has its description (the node, the deviation and the cause), the consequence, the hazardous event, the severity, the initiating event in the catalog’s and the team’s words, the frequency, the demands per year, the source of the frequency and the notes. It also keeps a fingerprint of its cause: the text, the consequences, the severity, the malfunction and the object. When the team changes the cause in the HAZOP study, the scenario shows “Changed in the HAZOP”, and when the cause leaves the HAZOP study or falls below the criterion, it shows “Not in the HAZOP”. **Take the change from the HAZOP** brings the new text, consequence and severity into the scenario and keeps its initiating event and its factors.

The Scenarios tab shows the list of scenarios on top and the parts of the selected scenario in four sub-tabs below it: **Scenario** (its fields and the proposal of the assistant), **Factors**, **Protection layers** and **PrHA hypotheses**. Each part fits on a laptop screen, so the list and the part the team works on stay in view together.



<a id="fig:lopa_scenarios"></a>
![The six scenarios of the example study, with the scenario of PV-200 failing closed selected.](images/screens_lopa/lopa_02_scenarios.png)

*Figure 4: The six scenarios of the example study, with the scenario of PV-200 failing closed selected.*



The PrHA of the flowsheet can also give scenarios. **Read the PrHA** lists its lines, and **Add the selected lines as scenarios** makes a scenario from each selected line, with the leak frequency as the initiating event and the ignition of the leak as a factor. The team gives the severity, because the PrHA ranks with its own 5x4 matrix.

#### Enabling conditions and conditional modifiers

Each scenario has a list of factors, each with a kind (enabling, ignition, presence, fatality or other), a text, a probability and a source \[3\]. An enabling condition is a state the plant must be in for the initiating event to lead to the hazard, and a conditional modifier is the probability that the hazard harms someone: the release ignites, a person is in the area, or the exposure is fatal. The frequency before the layers is the initiating event times all the factors.

When the PrHA has been read, the study offers the ignition of the leaks of the scenario’s objects as factors. For each leak there are two of them: the total ignition, immediate and delayed, which is 1 with the PrHA’s default delayed ignition setting (method B of the Purple Book \[7\], in which every cloud that doesn’t ignite at once ignites later), and the immediate ignition on its own.



<a id="fig:lopa_factors"></a>
![The scenario of the V-100 drain left open after maintenance, with its initiating event per demand and its three factors.](images/screens_lopa/lopa_04_factors.png)

*Figure 5: The scenario of the V-100 drain left open after maintenance, with its initiating event per demand and its three factors.*



#### Protection layers and DWSIM’s checks

The candidate layers of a scenario are the safeguards of its cause, and each one takes the catalog entry of its kind: an alarm takes the operator’s response to an alarm, a controller the BPCS control loop, an interlock the BPCS interlock and a relief valve the spring-loaded relief valve. The team adds layers, changes their catalog entry or their PFD, and credits or leaves out each one. When an interlock is a SIF, the team gives it one of the SIF entries of the catalog, and the study treats it as a SIF.

DWSIM checks each layer before the study credits it, and the Check column says whether the layer passed, was refused or wasn’t checked, with the reason in the Why column.

Independence from the initiating event:  
a layer can’t need the object that fails, or a part of that object’s control loop, because the catalog’s BPCS loop failure covers the transmitter, the controller and the valve of the loop.

Independence from the other layers:  
when two layers share a sensor or a final element, they count once. DWSIM keeps one of them in this order: relief device, SIF, BPCS trip, alarm, check valve, controller.

The BPCS:  
following IEC 61511-1:2016, clause 9.3.4 \[4\], a scenario credits at most one BPCS layer when the BPCS is the initiating event, and two when it isn’t. The alarms with the operator’s response and the trips that aren’t SIFs count as BPCS layers.

Procedures and manual isolation:  
a procedure isn’t a protection layer by itself \[1\]. A manual isolation needs an alarm to cue the operator, and when the scenario has one, the manual isolation is the response to that alarm and counts once with it.

The dynamic run:  
when the HAZOP study ran the cause in the dynamic model, an alarm must leave the operator the response time of the HAZOP study (10 min by default) before the limit, including the field operator’s walk to the valve, and a trip must happen in the run.

The relief valve:  
the installed orifice of the PSV must cover the API 520 \[8\] area of the relief load that the steady model of the HAZOP study computed for the cause.

DWSIM takes the credit away from a refused layer. The team can still credit it once it writes its reason, and the next check keeps that decision.



<a id="fig:lopa_layers"></a>
![The protection layers of the scenario of PV-200 failing closed: DWSIM refused the PIT-200 alarm, which shares its transmitter with the trip, and the manual isolation, and the trip passed.](images/screens_lopa/lopa_03_layers.png)

*Figure 6: The protection layers of the scenario of PV-200 failing closed: DWSIM refused the PIT-200 alarm, which shares its transmitter with the trip, and the manual isolation, and the trip passed.*



#### Results and SIL targets

**Compute** on the Results tab multiplies the frequency of each scenario before the layers by the PFD of each credited layer, which gives the mitigated frequency of the scenario and its likelihood level. The scenarios of a hazardous event add up, and the ratio of the sum to the lowest tolerable frequency among them says whether the event is within the criterion. The frequency without the SIFs counts only the credited layers that aren’t SIFs, and the risk reduction that a SIF has to bring is that frequency over the tolerable frequency. Its band gives the SIL target of the event (table [2](#tab:lopa_sil)), and the window writes a recommendation for each event above the criterion.



<a id="tab:lopa_sil"></a>



| **Risk reduction for a SIF** | **SIL target** |
|:---|:---|
| Up to 10 | A SIF isn’t needed; when the event is above the criterion, another layer can close the gap |
| Above 10, up to 100 | SIL 1 |
| Above 100, up to 1000 | SIL 2 |
| Above 1000, up to 10000 | SIL 3 |
| Above 10000 | Beyond SIL 3: change the design |

Table 2: The SIL target from the risk reduction that a SIF has to bring (IEC 61511-1, low demand mode).





<a id="fig:lopa_results"></a>
![The Results tab of the example study: the hazardous events, the scenarios and the SIFs.](images/screens_lopa/lopa_05_results.png)

*Figure 7: The Results tab of the example study: the hazardous events, the scenarios and the SIFs.*



#### Safety instrumented functions

Each credited layer whose catalog entry is a SIF belongs to the SIF of its name, and the SIL target of a SIF is the highest target among the events it protects. The SIF grid gives the SIL that the layers credit, the target and the status (enough, raise to a higher SIL, or change the design). DWSIM drafts the safety requirements specification (SRS) of each SIF: the sensors, the logic, the final elements and the safe state come from the interlock of the same name in the Operator Training Simulator, and the time of the trip after the fault comes from the dynamic runs of the HAZOP study. The team writes the safe state, the process safety time, the required response time and the proof test interval, for which DWSIM proposes 12 months. The draft is a start that the team completes and checks against clause 10 of IEC 61511-1 \[4\].

#### Proposals to the HAZOP study

**Propose the results to the HAZOP study** sends, for each complete scenario that came from a cause, the rank after the layers (the severity and the likelihood level of the mitigated frequency) and the recommendation of its event to that cause as a proposal marked LOPA. The team accepts or rejects it in the HAZOP worksheet. The LOPA isn’t the AI assistant, so these proposals stay out of the items assisted by the AI.

#### Hints

The **Hints** panel, at the right of the tabs, lists DWSIM’s checks of the study next to the hints of the AI assistant. The **Hints** button on top shows how many hints are open, and it shows and hides the panel. Each hint has a bulb: orange for a warning of DWSIM’s checks, yellow for a piece of information and blue for a hint of the assistant. When the team selects a hint, the box under the list shows its whole text, and the buttons **Accept**, **Set aside**, **Show the scenario** and **Ask the assistant for a review** answer it. DWSIM’s checks run each time a tab opens. They find the scenarios that lack a number, the scenarios whose cause changed in the HAZOP study or left it, the team’s own frequencies of an initiating event, factors that cut the frequency more than 100 times together, refused layers that the team credits, hazardous events above the criterion, and SIFs beyond SIL 3, below their target, without a process safety time or with a response slower than half of it.



<a id="fig:lopa_hints"></a>
![The Hints panel of the example study, next to the Results tab, with the five findings of DWSIM’s checks.](images/screens_lopa/lopa_06_hints.png)

*Figure 8: The Hints panel of the example study, next to the Results tab, with the five findings of DWSIM’s checks.*



#### Reports

**Export report** writes, into a folder, the report in Word and in PDF, the Excel workbook with the sheets Study, Scenarios, Layers, Events, SIF and Catalog, and the P&ID that CADCraft draws with the sensors and final elements of each SIF marked (for now its instrument bubbles stay black). The report has the study and the team, the criterion, the results by event, each scenario with its factors, its layers, DWSIM’s checks and the trend of the HAZOP dynamic run that checks them, the SIFs with the draft of their SRS, the recommendations, the scenarios still to complete, the items assisted by the AI, and the catalog entries that the study uses with their sources. **Document form...** chooses the form of the report, Petrobras N-381 or ISO 7200, and fills in its fields (section [Document forms](247-drawings-with-cadcraft.md#sec:document_forms)).

The LOPA studies also go to the simulation report. When the flowsheet has a LOPA study and the subscription is Premium, the Report window of the Results menu offers the section **LOPA Study**, in which you tick the studies that the report brings. The section is written with the other sections of the report, as PDF, Word, Excel or HTML.

#### The AI assistant

The DWSIM AI assistant has nine tools for the LOPA study. Their names start with `dwsim_lopa_` and end in inspect, study, import, scenario, results, draft, tips, tip and export. With them it reads the studies and the catalog, starts a study, takes the scenarios, reads a scenario with its checks, reads the results, proposes an initiating event, factors, layers or a recommendation for a scenario, writes hints and exports the report. Everything it writes waits for the team: a proposal waits in its scenario with **Accept proposal** and **Reject proposal**, and a hint waits on the Hints panel. **Ask the assistant to review this scenario** on the Scenarios tab sends the selected scenario to the assistant.

#### Example: the two-stage separation plant

The file `hazop_two_stage_separation.dwxmz` of the tutorials holds, next to the HAZOP studies of the two-stage separation plant, a LOPA study in each language (“Unit 100 LOPA” and “LOPA da Unidade 100”). The study takes the 6 causes of severity 4 and 5. Two causes of severity 3 stay below the criterion, and 49 accepted causes stay out because they aren’t ranked yet. Table [3](#tab:lopa_example) gives the four hazardous events.



<a id="tab:lopa_example"></a>



|  |  |  |  |  |  |
|:---|:---|:---|:---|:---|:---|
| **Hazardous event** | **Tolerable** |  |  |  |  |
| **SIFs** | **Mitigated** |  |  |  |  |
| **reduction** |  |  |  |  |  |
| **target** |  |  |  |  |  |
| V-200 overpressure by gas blow-by | $10^{-5}$ | $10^{-3}$ | $10^{-3}$ | 100 | SIL 1 |
| V-100 loss of containment at the drain | $10^{-6}$ | $2\times10^{-3}$ | $2\times10^{-3}$ | 2000 | SIL 3 |
| V-100 overpressure | $10^{-6}$ | $3\times10^{-1}$ | $3\times10^{-3}$ | 300000 | beyond SIL 3 |
| V-200 overpressure | $10^{-5}$ | $3\times10^{-3}$ | $9\times10^{-6}$ | 300 | SIL 2 |

Table 3: The hazardous events of the example study, per year.



V-200 overpressure by gas blow-by:  
when LV-100 fails open, a BPCS loop failure at 0.1 per year, 2.62 t/h of gas blow by into V-200. DWSIM refused the manual isolation of LV-100, because an alarm doesn’t cue the operator in that scenario. The team added a planned PSV-200 sized for the blow-by (orifice H) at a PFD of 0.01, which brings the event to $10^{-3}$ per year. The event still needs a SIF of SIL 1 with a risk reduction of 100.

V-100 loss of containment at the drain:  
the operator leaves the drain of V-100 open after maintenance, with a probability of 0.01 per task and 4 tasks a year. The factors are maintenance with the unit in operation (0.5), the immediate ignition of the small leak from the liquid space of V-100 that the PrHA computes (0.4), and a technician near the drain (0.25). DWSIM refused the return-from-maintenance checklist because it is a procedure, so the event comes to $2\times10^{-3}$ per year and needs SIL 3. When the initiating event is an operator error, the inherent fixes come first: a car seal or a lock on the drain valve, or a second block valve, lower the frequency of the error itself.

V-100 overpressure:  
three scenarios lead to it: a hydrate plug in line 3 (the team’s own 0.1 per year, two plugs in 20 years), PV-100 failing closed, and the measurement of PIC-100 failing low. The V-100 high pressure trip (PIT-100 HH, which closes FV-100) is credited in each as a SIF of SIL 2. In the scenarios of PV-100 and PIC-100, DWSIM refused the PIT-100 alarm because it shares PIT-100 with the trip. In the scenario of PV-100 failing closed, the trip passed because it comes at 03:45 in the dynamic run, with the fault at 01:00. The three scenarios add up to $3\times10^{-3}$ per year against $10^{-6}$, the lowest tolerable frequency of the three. The event needs a risk reduction of 300000, beyond SIL 3, so the design has to change. The steady model of the HAZOP study shows that V-100 can reach 44 bar g against its estimated design pressure of 31.9 bar g, so a relief valve sized for the blocked outlet (1.13 t/h, orifice D) or a design pressure above 44 bar g is where the team looks first.

V-200 overpressure:  
when PV-200 fails closed, the BPCS loop failure at 0.1 per year is multiplied by the presence of someone in the area (0.1, because the rounds take 2.4 h a day) and by the ignition of the release (0.3). The V-200 high pressure trip (PIT-200 HH, which closes LV-100 and puts PIC-200 in manual) is credited as a SIF of SIL 2 with a PFD of $3\times10^{-3}$, and DWSIM refused the PIT-200 alarm because it shares the transmitter. The event comes to $9\times10^{-6}$ per year, within $10^{-5}$, and the SIL 2 credited is enough. Its SRS draft gives the trip 02:05 after the fault, a process safety time of 600 s, a response time of 60 s and a proof test interval of 12 months.

In all, one hazardous event is within the criterion and three are above it. DWSIM’s hints repeat the three events above the criterion, the V-100 high pressure trip that would have to go beyond SIL 3, and the team’s own frequency of the hydrate scenario. The report of the example study (14 pages) is published with the tutorials, together with the Excel workbook.

#### Limitations

- The numbers of the catalog are typical values from open sources. A company that has its own data, or its own risk criterion, puts them in a copy of the catalog and in the Criterion tab.

- DWSIM checks a layer against the model only when the HAZOP study ran its cause: the trips and the alarms need a dynamic run, and the relief valves need the steady sizing of the cause. A layer that the flowsheet doesn’t have, such as a planned relief valve, stays unchecked.

- The factors and the PFDs that the team writes are the team’s responsibility. A SIF credited below the catalog’s PFD for its SIL needs the SIL verification of its design.

- The SRS is a draft. The team completes it and checks it against IEC 61511-1 before the design of the SIF.

#### References

Center for Chemical Process Safety, Layer of Protection Analysis: Simplified Process Risk Assessment, AIChE, New York, 2001.

Center for Chemical Process Safety, Guidelines for Initiating Events and Independent Protection Layers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2015.

Center for Chemical Process Safety, Guidelines for Enabling Conditions and Conditional Modifiers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2013.

IEC 61511-1:2016, Functional safety, Safety instrumented systems for the process industry sector, Part 1: Framework, definitions, system, hardware and application programming requirements, International Electrotechnical Commission, Geneva, 2016.

EGPC-PSM-GL-015, Layer of Protection Analysis (LOPA) Guideline, EGPC PSM committee.

Kenexis, SIS Engineering Handbook, free edition.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, The Hague, 1999.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10th ed., American Petroleum Institute, Washington, 2020.

