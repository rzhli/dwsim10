# Preliminary Hazard Analysis (PHA)

#### Overview {#overview-72}

A preliminary hazard analysis (PHA, called APR in Brazil) asks what is stored in the plant, how it can get out, and what happens to the people, the buildings and the equipment around it when it does. Each line of its worksheet is an accident hypothesis: a leak of a given size from a given item, with its causes, how the operators detect it, its effects, its frequency, its severity and the risk that the pair gives. The CCPS guidelines \[1\] describe the method.

A PHA team usually fills in the effects and the frequencies from experience. The PHA of DWSIM computes them from the flowsheet. It takes the hold-up and the conditions of each vessel and line from the simulation, opens the standard holes in them, runs the release and the effect models, and writes the worksheet from the results. When the flowsheet has a 3D plant model, DWSIM knows where each item is, so it also tells which buildings an effect reaches, which areas are hazardous, whether the fire water reaches each item, and whether the people can walk out. The 3D window shows each of these results over the plant. Whatever DWSIM proposes is a draft: the team reads the worksheet, changes what it disagrees with, and ranks the recommendations.

The PHA is part of DWSIM Patreon, level 3 (Premium+), in the Classic interface and in the cross-platform interface. Once the subscription is active, the **Process Safety** menu has the **Preliminary Hazard Analysis (PHA)** entry. A flowsheet holds one PHA, which is kept inside the simulation file. DWSIM keeps the PHA in the flowsheet each time the team changes it, and **Save** on top does the same on demand; the simulation file still has to be saved to keep it. The labels of the window are in English, and the **Language** list on top writes the generated texts (the hazards, the causes, the effects and the recommendations) in English or in Portuguese.

#### The window

The buttons on top are **Build the inventory**, **Save** and **Export to Excel...**, and the **Hints** button next to them shows and hides the hints panel at the right of the tabs (section [Hints and reviews](#sec:pha_hints)). The grey line at the foot of the window says where the study stands: the items, the accident hypotheses and how many of them fall in each risk category after the recommendations. The tabs come in five groups, in the order of the work (table [1](#tab:pha_tabs)). When this section names a tab, the tab is inside its group.



<a id="tab:pha_tabs"></a>



| **Group** | **Tabs** | **What they hold** |
|:---|:---|:---|
| Plant | Inventory, Areas, Compound data | What the plant holds and where |
| Releases and effects | Releases, Effects, Buildings | What can leak, how far its effects reach and which buildings they reach |
| Layout | Plot plan, Hazardous areas, Building siting, Fire coverage, Escape routes | The studies that depend on the position of the equipment and of the buildings |
| Risk | PHA worksheet, Risk matrix | The accident hypotheses with their frequency, severity and risk |
| Settings |  | The assumptions of the study |

Table 1: The groups of tabs of the PHA window.



When a table of the window is wider than the room it has, the table scrolls sideways and keeps the headers of its columns whole. On a screen narrower than 1400 pixels, the window opens with the hints panel hidden, so that the tables have the whole width.

#### The inventory, the areas and the compound data

The window opens on the **Inventory** tab. When the study is new, press **Build the inventory**: DWSIM reads the flowsheet, splits it into items and runs every model of the study. The status line at the bottom shows when the inventory was built. Press the button again whenever the flowsheet or the 3D site changes, so that the PHA follows the new conditions.

The table has one row per item. A vessel is an item, and so is each line of the 3D plant model that leaves it. For each item DWSIM gives its volume, the liquid and the vapour it holds, how much of that is flammable or toxic, its pressure and temperature, the energy that the pressure stores, and the hazards it finds. If DWSIM has to estimate a volume (a line whose length comes from the 3D layout, for example), it marks the volume with an asterisk. When you select a row, the panel below explains each hazard with the numbers of the item, and the table on the right lists the compounds in the item and their class.



<a id="fig:pha_inventory"></a>
![The Inventory tab of the example: 12 items in 2 areas hold 1945 kg, all of it flammable.](images/screens_pha/pha_00_inventory.png)

*Figure 1: The Inventory tab of the example: 12 items in 2 areas hold 1945 kg, all of it flammable.*



The **Areas** tab groups the items. The areas are the nodes of a HAZOP study (section [§](254-hazop-study.md#sec:hazop)): if the flowsheet has a HAZOP study, the PHA takes the nodes of the first one, and otherwise it takes the nodes that DWSIM proposes. The **Areas** list of the Settings tab picks another study or the proposed nodes. The worksheet, the plot plan and the escape routes use the areas.

The effect models need the flammability limits, the flash point and the autoignition temperature of each compound, and the toxic models need the exposure limits and the probit constants. The **Compound data** tab shows them with their source. The values come from the table that ships with DWSIM (NIOSH, EPA AEGL, DOE PAC and PubChem), and the probits come from the Dutch Green Book \[2\]. The table leaves the AIHA ERPGs empty, because AIHA licenses them for non-commercial use only. Type a value in a cell to replace the one of the table for this flowsheet, and clear the cell to take the value of the table back.

#### Releases

The **Releases** tab opens the standard holes in each item: a small leak of 6.4 mm, a medium leak of 25 mm, a large leak of 102 mm and the rupture (406 mm, or the bore of a line when it is smaller). A vessel leaks from its gas space and from its liquid space, and a line leaks from one point. For each hole, DWSIM gives the phase that comes out, the rate, the pressure at the hole when the flow chokes, the inventory that can get out, how long it takes, the feed that keeps coming in, and the type of the release. A gas or a two-phase fluid goes through the homogeneous-equilibrium nozzle of the property package, so the rate and the flash at the hole come from the same thermodynamics as the flowsheet. A liquid follows Bernoulli with its static head, and then it flashes. A release is instantaneous when it lets out 4536 kg in less than 3 minutes (API RP 581 \[3\]).

The last column is the frequency of the release per year, from the tables of the Dutch Purple Book \[4\]: table 3.3 for the vessels and table 3.7 for the lines. The Purple Book doesn’t give a frequency to the medium and large holes of a vessel, so those rows have a frequency of zero. DWSIM still computes their effects, but they don’t count in the risk and don’t become lines of the worksheet.

#### Effects

The **Effects** tab follows each release in each weather case. An immediate ignition gives a jet fire (Chamberlain), a pool fire or a fireball (Yellow Book \[5\]). A delayed ignition burns the cloud as a flash fire out to its lower flammable limit, and the part of the cloud between the limits explodes (TNO multi-energy). If the fluid is toxic, the cloud reaches the toxic limit of its worst compound. The Settings tab defines the weather cases.

For each effect, the table gives the model, the size of the flame, the pool or the fireball, the mass that takes part, the distances to the levels of the study (37.5, 12.5 and 5 kW/m$^{2}$ for the heat, 0.3, 0.1 and 0.03 bar for the overpressure, the LFL and half of it for the cloud), the distances to 1 % and 50 % lethality, the severity and the frequency. The **Notes** column explains the result, for example why the effect has its severity.



<a id="fig:pha_effects"></a>
![The Effects tab, with the fireball of the large leak of the gas space of V-100 selected.](images/screens_pha/pha_04b_effects_fireball.png)

*Figure 2: The Effects tab, with the fireball of the large leak of the gas space of V-100 selected.*



Pick a row and press **Show in 3D**, or double-click the row, to see the effect in the 3D window. If the 3D window isn’t open, DWSIM opens it. The window draws the flame, the pool, the fireball or the cloud at the item that leaks, puts rings on the ground at the levels of the study, and writes the name of the effect above it (figure [3](#fig:pha_3d_fireball)). The effect stays in the window until you show another one or press **Clear the 3D view**. A cloud drifts in the direction that **Wind toward, in the 3D drawings** of the Settings tab gives, in degrees from the +X axis of the 3D model and counterclockwise.



<a id="fig:pha_3d_fireball"></a>
![The fireball of the large gas leak of V-100 in the 3D window, with the rings of 37.5, 12.5 and 5 kW/m<span class="math inline">\(^{2}\)</span>.](images/screens_pha/pha_3d_fireball.jpg)

*Figure 3: The fireball of the large gas leak of V-100 in the 3D window, with the rings of 37.5, 12.5 and 5 kW/m<span class="math inline">\(^{2}\)</span>.*



#### The site, the buildings and the plot plan

The PHA places the effects in the plant with the 3D plant model, which DWSIM builds from the flowsheet. The buildings, the hydrants, the muster points and the fence come from the site of the 3D window, where the build bar places them. The PHA takes the effects at each building and its siting, counts the hose streams of each Fire Hydrant, takes each Assembly Point as a muster point of the escape routes, and takes the fence as the site boundary and its gates as the ways out. Once the site changes, press **Build the inventory** again so that the study reads it.

The **Buildings** tab lists, for each building, every effect that reaches it, the worst first. The columns give the leak, the effect, the weather, the distance from the leak to the building, the effect at the building (the heat, the overpressure or the concentration), the chance of death for the people inside and outside, and the chance of heavy damage to the building in an explosion.

The **Plot plan** tab draws the plant from above, with the equipment and the lines of the 3D plant model and the buildings and the fence of the site. The buttons on top choose what it shows (table [2](#tab:pha_plot)), and **Save PNG...** writes the picture to a file. In every mode, a building outlined in red is reached with 1 % lethality or heavy damage.



<a id="tab:pha_plot"></a>



| **Button** | **What it draws** |
|:---|:---|
| Overview | The farthest 1 % lethality of each item, over all its leaks that have a frequency and all the weather cases |
| Effect picked in the Effects tab | The levels and the 1 % lethality of the effect selected in the Effects tab |
| Hazardous areas | The zones of the hazardous area classification |
| Building siting | The buildings coloured by their decision and the zone 1 of API RP 753 |
| Fire water coverage | The reach of the hydrants, monitors and spray systems, and the status of each item |
| Escape routes | The routes from each building and process area to the muster point |

Table 2: The modes of the plot plan.





<a id="fig:pha_plot"></a>
![The plot plan of one effect: the fireball of the large gas leak of V-100, with the buildings and the fence of the site.](images/screens_pha/pha_06_plot_effect.png)

*Figure 4: The plot plan of one effect: the fireball of the large gas leak of V-100, with the buildings and the fence of the site.*



#### Hazardous areas

The **Hazardous areas** tab classifies the plant by IEC 60079-10-1 \[6\]. The sources of release are the flanges, the instrument connections, the valve stems and the seals of each item, all of them secondary grade (a leak that only happens in abnormal operation). For each source, DWSIM takes the hole of annex B, computes the release rate of the fluid at the conditions of the item, and then the characteristic release. The ventilation velocity of annex C gives the dilution (high, medium or low), and the dilution and the availability of the ventilation give the zone (annex D). The curve of figure D.1 that fits the release (jet, diffusive or heavy gas) gives the extent of the zone. The **Notes** column explains the choices of the standard, and the Settings tab holds the discharge coefficient, the safety factor on the LFL, the availability of the ventilation and whether the plant obstructs the wind.

**Show the zones in 3D** draws each Zone 2 as a yellow volume around its source. The classification is a first proposal for the area classification drawings. The team still checks the ventilation, the grade of each source and the zones that overlap, as the standard asks.

#### Building siting

The **Building siting** tab checks every building of the 3D site against every scenario that has a frequency, as API RP 752 \[7\] (permanent buildings) and API RP 753 \[8\] (portable buildings) ask. For each building, DWSIM finds the worst overpressure, heat and toxic dose, the individual risk of the people inside per year, the potential loss of life (PLL) of the building, and a decision. The blast vulnerability comes from the curves of API RP 752 (2003) and of the CIA, as AIGA 093/16 \[9\] reproduces them. The criteria are those of the HSE \[10\]: an individual risk above $10^{-3}$ per year is intolerable, and below $10^{-6}$ per year it is broadly acceptable. Between the two, the risk has to be reduced as far as reasonably practicable (ALARP).

The first columns describe each building, and you can edit them: the construction (API B1, a wood trailer, to API B5, a blast resistant building), whether the building is portable, the number of occupants, the hours per week the building is occupied, and the hours per week each person spends in it. DWSIM proposes values for each kind of building. The **Reasons** column explains each decision, and the **Move away** column says how much farther from the plant the building would have to stand to reach $10^{-6}$ per year.



<a id="fig:pha_siting"></a>
![The Building siting tab of the example.](images/screens_pha/pha_08_siting.png)

*Figure 5: The Building siting tab of the example.*



**Show the buildings in 3D** colours the buildings of the site by their decision: green when the risk is acceptable, amber for ALARP, orange when the building has to be strengthened, red when it has to move, and grey when the building isn’t occupied. Each building carries a label with its decision and its individual risk.

#### Fire water coverage

The **Fire coverage** tab checks the hydrants, hose reels, monitors and spray nozzles of the fire water networks of the flowsheet and the hydrants of the 3D site against the items and the fires of the PHA. For each item, DWSIM finds the worst heat that the fires of the other items and its own fires put on it. When the heat passes the cooling threshold, the item needs cooling water on its surface. When it passes 32 kW/m$^{2}$, hose streams aren’t enough, and the item needs a fixed water spray system. DWSIM then counts the streams of the hydrants and monitors that reach the item, along the real path of the hose and with the reach of the jet.

The table in the middle gives the fire water of each fire that has a frequency: the cooling of every item it heats above the threshold, plus the hose streams. The largest is the design demand of the plant, and the table highlights it. The last table lists the outlets that DWSIM suggests: a hydrant for an item with too few streams, a monitor where the fires are too hot for a hose crew, and a spray system for an item that needs fixed cooling. **Show the coverage in 3D** draws the reach of each hydrant as a blue circle on the ground and colours the items by their status.



<a id="fig:pha_coverage"></a>
![The Fire coverage tab of the example, with the fire water of each fire and the suggested outlets.](images/screens_pha/pha_09_coverage.png)

*Figure 6: The Fire coverage tab of the example, with the fire water of each fire and the suggested outlets.*



The PHA and the fire water network of the plant, which is a pipe network of DWSIM, share their results through the flowsheet. **Send to the fire network** writes the fires of the PHA, the outlets that each fire opens with their flows, and the suggestions into the flowsheet. In the **Fire Protection** window of the pipe network, **Plant from the 3D Model** draws the plant areas of the 3D model in the plan of the network, **Add PHA Suggestions** adds each suggested outlet with a new branch from the nearest node, and **Import PHA Fires** turns each fire of the PHA into a scenario of the network, with the outlets of that fire open at the flows it needs. When you build the inventory of the PHA again after this, the coverage counts the outlets of the network and their solved flows.

#### Escape routes

The **Escape routes** tab walks the people from each occupied building and each process area to the muster points of the 3D site. The route goes round the equipment, the buildings and the fence, and it leaves the site through the gates. DWSIM computes the route without any hazard, and then in each hazard zone that touches the post or its route: the heat of a fire above 4.73 kW/m$^{2}$ (the limit of API Standard 521 \[11\] for a person who escapes), a fireball, or a flammable or toxic cloud drawn with the wind blowing toward the post. People walk at 1.2 m/s after 60 s to respond. Each route ends with a status (table [3](#tab:pha_escape)).



<a id="tab:pha_escape"></a>



| **Status** | **What it means** |
|:---|:---|
| Clear | The route doesn’t touch any hazard zone |
| Detour | The route goes round the zone, and the Detour column says how much longer it is |
| Crosses the zone | The only route crosses the zone |
| No time to leave | The people start inside the zone and need more time to leave it than the effect gives them |
| No safe muster point | The zone covers every muster point |
| Shelter in the building | The people stay in the building while a fireball or a cloud passes, and the building siting counts their risk |

Table 3: The status of an escape route.



**Show the routes in 3D** draws the routes over the site: green for the routes without a hazard, orange for the detours and red for the routes that cross a zone or leave too late. The **Escape routes** button of the plot plan draws the same routes from above (figure [7](#fig:pha_escape)).



<a id="fig:pha_escape"></a>
![The escape routes of the example on the plot plan.](images/screens_pha/pha_06_plot_escape.png)

*Figure 7: The escape routes of the example on the plot plan.*



#### The worksheet and the risk matrix

The **PHA worksheet** tab has one line per accident hypothesis: each leak of each item that has a frequency. DWSIM proposes every column from the results of the other tabs (table [4](#tab:pha_columns)).



<a id="tab:pha_columns"></a>



| **Column** | **What DWSIM writes in it** |
|:---|:---|
| Hazard (accident hypothesis) | The hole, the fluid, where it leaks from and the release rate |
| Causes | The typical causes of a hole of that size, and the source of its generic frequency in the Purple Book |
| Detection | The instruments of the flowsheet on the item that would see the leak, the field operator, and the gas detectors where they are fitted |
| Effects | The effects of the leak with their distances to 5 kW/m$^{2}$, to 1 % lethality, to half of the LFL and to 0.03 bar |
| Frequency, Severity, Risk | The category of the frequency of the leak, the worst severity of its effects, and the risk that the matrix gives to the pair |
| Recommendations | The measures that fit the effects and the buildings they reach |
| Frequency after, Severity after, Risk after | The ranking once the recommendations are in place |

Table 4: The columns of the PHA worksheet.





<a id="fig:pha_worksheet"></a>
![The PHA worksheet of the example.](images/screens_pha/pha_11_worksheet.png)

*Figure 8: The PHA worksheet of the example.*



The proposals are a draft. Type in a cell to replace the proposal with the text of the team: the cells that still hold a proposal show it in blue. Clear a cell to take the proposal back. The study keeps what the team writes, and it keeps it when you build the inventory again.

The default matrix of the study has five frequency categories and four severity categories (table [5](#tab:pha_matrix)). The risk is *Tolerable*, *Moderate* or *Not tolerable*. A tolerable risk keeps the existing safeguards, a moderate one is reduced where it is practicable, and a risk that is not tolerable has to be reduced before the plant operates. The bounds of the frequency categories are in the Settings tab.



<a id="tab:pha_matrix"></a>



| **Frequency** | **Per year** | **Severity** | **What it means** |
|:---|:---|:---|:---|
| A, extremely remote | below $10^{-4}$ | I, negligible | Injuries don’t happen, and the damage stays in the plant |
| B, remote | $10^{-4}$ to $10^{-3}$ | II, marginal | Injuries without lethality (the effect reaches people below 1 % lethality) |
| C, unlikely | $10^{-3}$ to $10^{-2}$ | III, critical | Lethality of 1 % or more inside the site |
| D, probable | $10^{-2}$ to $10^{-1}$ | IV, catastrophic | Lethality of 1 % or more beyond the site boundary or in an occupied building |
| E, frequent | $10^{-1}$ or more |  |  |

Table 5: The frequency and severity categories of the default matrix.



DWSIM can’t know how much each recommendation lowers the frequency or the severity, so the columns *after* start with the same categories as the columns before. The team sets them once it accepts the recommendations. The **Risk matrix** tab counts the hypotheses in each cell, before and after the recommendations, and the legend below it gives the categories.

#### Settings and export

The **Settings** tab holds every assumption of the study: the temperatures that make a surface hot or cold, the toxic criterion, the areas, the hole diameters, the discharge coefficients, the weather cases, the ambient temperature and humidity, the release height, the heat and overpressure levels, the blast strength, the depth of a pool without a dike, the longest release and the longest exposure, the air changes of a building, the site boundary, the wind direction of the 3D drawings, and the bounds of the frequency categories. Further down are the settings of the hazardous areas, the building siting, the fire water and the escape routes. Press **Apply and build again** to run the study with the new values.

**Export to Excel...** writes the whole study to a workbook, with one sheet for each part: the inventory, the areas, the compounds by item, the compound data, the releases, the effects and their zones, the buildings, the PHA worksheet, the risk matrix, the hazardous areas, the building siting and its contributions, the fire coverage, the fire water demand, the escape routes and the suggested outlets. When the study has items from the AI assistant, the workbook lists them in an **AI-assisted items** sheet.

#### Hints and reviews {#sec:pha_hints}

The PHA window has the same **Hints** panel as the HAZOP window (section [Hints and reviews](254-hazop-study.md#sec:hazop_hints)). When a line of the worksheet or a building of the siting has open hints, a bulb shows in its row header: yellow for information, orange when one of the hints is a warning. The panel shows the hints of the selected line on the PHA worksheet tab and of the selected building on the Building siting tab, and on the other tabs it shows the hints of the whole study. The **Hints** button on top counts the open hints.

DWSIM’s checks find an occupied building that the siting asks to strengthen or move while the worksheet’s recommendations don’t name it, every muster point inside the hazard zone of a scenario, a largest fire that needs more water than the fire outlets give, categories after the recommendations that are worse than before or lower without a note, a line of the highest severity without a recommendation that isolates the inventory, the team’s categories two or more steps away from DWSIM’s, and HAZOP recommendations for a node that its PHA lines don’t mention. **Set aside** drops a finding that the team has weighed, and **Show the row** goes to the line or the building of the hint.

The buttons under the panel send a request to the DWSIM AI assistant about what is selected: **Review this hypothesis** (or **Review this building**, **Review the study**), **What’s missing?** and **Challenge the categories**. The assistant writes its points into the panel as hints, each with its evidence. A hint of the assistant about a line can carry a change to it: text that DWSIM adds to the causes, the detection, the recommendations or the notes, and the categories it sets. DWSIM writes the change into the line only when the team presses **Accept the change**.



<a id="fig:pha_hints"></a>
![The hint of hypothesis 3 of the example: a line of severity IV without a recommendation that isolates the inventory.](images/screens_pha/pha_14_hints.png)

*Figure 9: The hint of hypothesis 3 of the example: a line of severity IV without a recommendation that isolates the inventory.*



#### Example: the two-stage separation plant

The example is the two-stage separation plant of the HAZOP study (section [§](254-hazop-study.md#sec:hazop)): the feed at 30 bar goes to V-100, and its liquid goes through LV-100 to V-200 at 8 bar. Its site, built in the 3D window, has a control room 36 m east of V-100, a plant office in a trailer 45 m north, a warehouse 32 m west, an administration building 130 m away to the south-east, two fire hydrants, an assembly point 90 m west, and a fence of 120 m by 120 m with a gate on its west side.

The inventory has 12 items in 2 areas, which hold 1945 kg, all of it flammable (figure [1](#fig:pha_inventory)). V-100 holds 1067 kg of liquid and 117 kg of vapour at 29 bar g and 31.5 °C, and its hazards are *Flammable*, *Above flash point*, *Flashing liquid* and *Pressure*. The small leak of the gas space of V-100 lets out 0.18 kg/s at $7.4\times10^{-5}$ per year, and the rupture lets out 707 kg/s in 0.2 s at $3.5\times10^{-6}$ per year. Table [6](#tab:pha_example_effects) gives some of the effects.



<a id="tab:pha_example_effects"></a>



| **Effect** | **What it reaches** | **Severity** |
|:---|:---|:---|
| Jet fire, small leak of the gas space of V-100, D 5 m/s | 5 kW/m$^{2}$ at 2.6 m (flame of 6.5 m) | II Marginal |
| Pool fire, small leak of the liquid space of V-100, D 5 m/s | 12.5 kW/m$^{2}$ at 9.7 m, 1 % lethality at 10.5 m | III Critical |
| Fireball, large leak of the gas space of V-100 | 12.5 kW/m$^{2}$ at 47.1 m, 5 kW/m$^{2}$ at 81 m | III Critical |
| Flash fire, small leak of the gas space of V-200, F 1.5 m/s | LFL (3.31 %) at 11.7 m, half of the LFL at 16.5 m | III Critical |
| Explosion, small leak of the gas space of V-100, D 5 m/s | 0.1 bar at 8.7 m, 0.03 bar at 23.8 m | II Marginal |

Table 6: Some effects of the example.



The hazardous area classification finds 35 sources of release: 22 of them make a Zone 2 that reaches up to 3.6 m, and 13 are of negligible extent. In the building siting (figure [5](#fig:pha_siting)), the control room has an individual risk of $1.6\times10^{-5}$ per year and the decision *Reduce (ALARP)*; the explosions give 99 % of its risk. The plant office is a light wood trailer inside the zone 1 of API RP 753, and its decision is *Relocate*. The warehouse isn’t occupied, and the administration building has $2.0\times10^{-6}$ per year and *Reduce (ALARP)*. The potential loss of life of all the buildings is $4.7\times10^{-4}$ per year.

Both hydrants reach V-100 and V-200, but the pool fire of V-100 puts 139.1 kW/m$^{2}$ on V-100 and the jet fire of V-200 puts 149.5 kW/m$^{2}$ on V-200, so both vessels need fixed cooling, and DWSIM suggests a spray system on each. The design fire is the fireball of the rupture of the gas space of V-100, which asks for 223 L/min of cooling and 1900 L/min of hose streams, or 255 m$^{3}$ of water for the 120 minutes of the fire (figure [6](#fig:pha_coverage)). The escape routes have 5 posts, 1 muster point and 24 hazard zones. The flash fire of a rupture of line 8 covers the single muster point in the F weather, so a second assembly point on the other side of the plant is the recommendation.

The worksheet has 28 accident hypotheses (figure [8](#fig:pha_worksheet)): 7 are tolerable and 21 are moderate, and the matrix doesn’t have any risk that is not tolerable. For the rupture of the gas space of V-100, of frequency A and severity IV, DWSIM recommends flammable gas detectors with an alarm, a remotely operated shut-off valve to isolate the inventory of V-100, passive fire protection and the cooling of the nearby equipment, a review of the siting of the control room, and a quantitative risk analysis of the risk to the public beyond the site boundary. The checks of the hints panel find that the plant office has to be moved, that the flash fire of line 8 covers the only muster point, and that four lines of severity IV don’t have a remotely operated shut-off valve among their recommendations.

#### Limitations

- The frequencies are the generic ones of the Purple Book. The medium and large holes of a vessel don’t have a frequency there, so they don’t become lines of the worksheet.

- The effect models are screening models over flat ground. The clouds follow a Gaussian plume, and the explosions follow the TNO multi-energy method with one blast strength for the whole plant.

- The positions come from the 3D plant model and from the site of the 3D window. A volume or a length that DWSIM estimates from the layout carries an asterisk.

- The hazardous area classification is a first proposal, and the team checks it against the standard before it goes to the drawings.

- DWSIM doesn’t know how much a recommendation lowers the frequency or the severity, so the team sets the categories after the recommendations.

- The PHA exports to an Excel workbook; it doesn’t have a Word or PDF report.

#### References

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3rd ed., Wiley/AIChE, New York, 2008.

Committee for the Prevention of Disasters, Methods for the Determination of Possible Damage (Green Book), CPR 16E, The Hague, 1992.

API Recommended Practice 581, Risk-Based Inspection Methodology, 3rd ed., American Petroleum Institute, Washington, 2016.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, The Hague, 1999.

Committee for the Prevention of Disasters, Methods for the Calculation of Physical Effects (Yellow Book), CPR 14E, 3rd ed., The Hague, 1997.

IEC 60079-10-1:2020, Explosive atmospheres, Part 10-1: Classification of areas, Explosive gas atmospheres, International Electrotechnical Commission, Geneva, 2020.

API Recommended Practice 752, Management of Hazards Associated with Location of Process Plant Permanent Buildings, American Petroleum Institute, Washington.

API Recommended Practice 753, Management of Hazards Associated with Location of Process Plant Portable Buildings, American Petroleum Institute, Washington.

AIGA 093/16, Guideline for the Location of Occupied Buildings in Industrial Gas Plants, Asia Industrial Gases Association, Singapore, 2016.

Health and Safety Executive, Reducing Risks, Protecting People (R2P2), HSE Books, Sudbury, 2001.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

