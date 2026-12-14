# Preliminary Hazard Analysis (PrHA)

#### Overview {#overview-73}

A preliminary hazard analysis (PrHA, called APR in Brazil) asks what is stored in the plant, how it can get out, and what happens to the people, the buildings and the equipment around it when it does. Each line of its worksheet is an accident hypothesis: a leak of a given size from a given item, with its causes, how the operators detect it, its effects, its frequency, its severity and the risk that the pair gives. The CCPS guidelines \[1\] describe the method.

A PrHA team usually fills in the effects and the frequencies from experience. The PrHA of DWSIM computes them from the flowsheet. It takes the hold-up and the conditions of each vessel and line from the simulation, opens the standard holes in them, runs the release and the effect models, and writes the worksheet from the results. When the flowsheet has a 3D plant model, DWSIM knows where each item is, so it also tells which buildings an effect reaches, which areas are hazardous, whether the fire water reaches each item, and whether the people can walk out. The 3D window shows each of these results over the plant. Whatever DWSIM proposes is a draft: the team reads the worksheet, changes what it disagrees with, and ranks the recommendations.

The PrHA is part of DWSIM Patreon, level 2 (Premium), in the Classic interface and in the cross-platform interface. Once the subscription is active, the **Process Safety** menu has the **Preliminary Hazard Analysis (PrHA)** entry. A flowsheet holds one PrHA, which is kept inside the simulation file. DWSIM keeps the PrHA in the flowsheet each time the team changes it, and **Save** on top does the same on demand; the simulation file still has to be saved to keep it. The window and the texts that DWSIM writes in the study (the hazards, the causes, the effects and the recommendations) follow the language of the interface.

#### The window

The buttons on top are **Build the inventory**, **Save** and **Export to Excel...**, and the **Hints** button next to them shows and hides the hints panel at the right of the tabs (section [Hints and reviews](#sec:pha_hints)). The grey line at the foot of the window says where the study stands: the items, the accident hypotheses and how many of them fall in each risk category after the recommendations. The tabs come in six groups, in the order of the work (table [1](#tab:pha_tabs)). When this section names a tab, the tab is inside its group.



<a id="tab:pha_tabs"></a>



| **Group** | **Tabs** | **What they hold** |
|:---|:---|:---|
| Plant | Inventory, Areas, Compound data | What the plant holds and where |
| Releases and effects | Releases, Effects, Buildings | What can leak, how far its effects reach and which buildings they reach |
| Layout | Plot plan, Hazardous areas, Building siting, Fire coverage, Escape routes, Risk map | The studies that depend on the position of the equipment and of the buildings, and the risk map of the plant |
| Risk | PrHA worksheet, Risk matrix, Risk contours | The accident hypotheses with their frequency, severity and risk, and the individual and societal risk of the plant |
| Occupational health | Work points and groups, Noise, Chemicals, Heat, Manual valves, Work at height, Risk inventory | The daily exposure of the people who work in the plant |
| Settings |  | The assumptions of the study |

Table 1: The groups of tabs of the PrHA window.



When a table of the window is wider than the room it has, the table scrolls sideways and keeps the headers of its columns whole. On a screen narrower than 1400 pixels, the window opens with the hints panel hidden, so that the tables have the whole width.

#### The inventory, the areas and the compound data

The window opens on the **Inventory** tab. When the study is new, press **Build the inventory**: DWSIM reads the flowsheet, splits it into items and runs every model of the study. The status line at the bottom shows when the inventory was built. Press the button again whenever the flowsheet or the 3D site changes, so that the PrHA follows the new conditions.

The table has one row per item. A vessel is an item, and so is each line of the 3D plant model that leaves it. For each item DWSIM gives its volume, the liquid and the vapour it holds, how much of that is flammable or toxic, its pressure and temperature, the energy that the pressure stores, and the hazards it finds. If DWSIM has to estimate a volume (a line whose length comes from the 3D layout, for example), it marks the volume with an asterisk. When you select a row, the panel below explains each hazard with the numbers of the item, and the table on the right lists the compounds in the item and their class.



<a id="fig:pha_inventory"></a>
![The Inventory tab of the example: 12 items in 2 areas hold 1945 kg, all of it flammable.](images/screens_pha/pha_00_inventory.png)

*Figure 1: The Inventory tab of the example: 12 items in 2 areas hold 1945 kg, all of it flammable.*



The **Areas** tab groups the items. The areas are the nodes of a HAZOP study (section [§](255-hazop-study.md#sec:hazop)): if the flowsheet has a HAZOP study, the PrHA takes the nodes of the first one, and otherwise it takes the nodes that DWSIM proposes. The **Areas** list of the Settings tab picks another study or the proposed nodes. The worksheet, the plot plan and the escape routes use the areas.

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

The PrHA places the effects in the plant with the 3D plant model, which DWSIM builds from the flowsheet. The buildings, the hydrants, the muster points and the fence come from the site of the 3D window, where the build bar places them. The PrHA takes the effects at each building and its siting, counts the hose streams of each Fire Hydrant, takes each Assembly Point as a muster point of the escape routes, and takes the fence as the site boundary and its gates as the ways out. Once the site changes, press **Build the inventory** again so that the study reads it.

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

The **Fire coverage** tab checks the hydrants, hose reels, monitors and spray nozzles of the fire water networks of the flowsheet and the hydrants of the 3D site against the items and the fires of the PrHA. For each item, DWSIM finds the worst heat that the fires of the other items and its own fires put on it. When the heat passes the cooling threshold, the item needs cooling water on its surface. When it passes 32 kW/m$^{2}$, hose streams aren’t enough, and the item needs a fixed water spray system. DWSIM then counts the streams of the hydrants and monitors that reach the item, along the real path of the hose and with the reach of the jet.

The table in the middle gives the fire water of each fire that has a frequency: the cooling of every item it heats above the threshold, plus the hose streams. The largest is the design demand of the plant, and the table highlights it. The last table lists the outlets that DWSIM suggests: a hydrant for an item with too few streams, a monitor where the fires are too hot for a hose crew, and a spray system for an item that needs fixed cooling. **Show the coverage in 3D** draws the reach of each hydrant as a blue circle on the ground and colours the items by their status.



<a id="fig:pha_coverage"></a>
![The Fire coverage tab of the example, with the fire water of each fire and the suggested outlets.](images/screens_pha/pha_09_coverage.png)

*Figure 6: The Fire coverage tab of the example, with the fire water of each fire and the suggested outlets.*



The PrHA and the fire water network of the plant, which is a pipe network of DWSIM, share their results through the flowsheet. **Send to the fire network** writes the fires of the PrHA, the outlets that each fire opens with their flows, and the suggestions into the flowsheet. In the **Fire Protection** window of the pipe network, **Plant from the 3D Model** draws the plant areas of the 3D model in the plan of the network, **Add PrHA Suggestions** adds each suggested outlet with a new branch from the nearest node, and **Import PrHA Fires** turns each fire of the PrHA into a scenario of the network, with the outlets of that fire open at the flows it needs. When you build the inventory of the PrHA again after this, the coverage counts the outlets of the network and their solved flows.

#### Fire and gas mapping

The **Fire and gas** tab maps the gas and flame detectors of the plant against its releases, after ISA TR84.00.07 \[35\]. **Start the mapping** gives a graded zone to each area of the inventory that holds a flammable or toxic fluid: the outline round its equipment, 3 m beyond it, at the height of the releases. A zone is graded A when one of its outcomes is catastrophic, B when one is critical, and C otherwise, and a zone of grade A or B needs two detectors to act (2ooN). You can also give a zone the grade A\*, for the areas whose risk asks for more than grade A; the technical report then also asks for a quantitative risk analysis. The confinement of a zone (high, moderate or low) sets the size of its design gas cloud, and it follows the grade unless you set it: A and A\* are taken as highly confined, B as moderately confined and C as open. When you change the grade, the voting, the height, the confinement or the toxic cloud of a zone, the zone stays as you set it, and **Go back to DWSIM’s zones** proposes them again from the releases.

The detectors are point gas detectors for a flammable or a toxic gas, open path gas detectors and flame detectors. A point detector has a low and a high alarm, in % LFL or in ppm of its compound; an open path has them in LFL$\cdot$m; and a flame detector has its aim, its cone of vision and the range at which it sees the reference fire. You add them one by one, or **Propose detectors** lays out candidate places in each zone (a grid at the height of the releases and on the side the gas goes to, rings round each item, and flame detectors at the corners and sides of the zone) and adds, one at a time, the detector that raises the coverage most where the zone falls short. The proposal keeps the point gas detectors at least 1.5 m from the equipment, because a detector at a leak source tends to miss the cloud that drifts away from it. The proposals wait in violet in the **Detectors** tab until you accept or discard them.

DWSIM gives two coverages for each zone and hazard, with the zone’s voting:

- **Geographic coverage:** the share of the plane of the zone where a gas cloud of the zone’s design diameter or a fire of the design size of the zone’s grade would be seen. The design gas cloud is 5 m wide for high, 7.5 m for moderate and 10 m for low confinement. The design toxic cloud is as wide as the distance from the zone’s smallest toxic release to the toxic limit, in the most frequent weather, unless you type its size. A point detector sees a cloud whose sphere reaches it, an open path a cloud whose chord along its beam reaches its alarm in LFL$\cdot$m with the cloud at its LFL, and a flame detector a fire within its cone and its range, with the line of sight clear of the equipment of the 3D plant model. The design fires are radiant heat outputs: 50 kW for grades A\* and A, 100 kW for B and 250 kW for C. The range of a flame detector is its rated range for the test fire of FM 3260, a 1 ft by 1 ft pan of n-heptane that radiates about 45 kW, and it grows with the square root of the radiant heat output of the fire. In grades A\* and A, one detector must also see a smaller fire of 10 kW, which raises the alarm; the **Fire alarm** column gives that coverage.

- **Scenario coverage:** the share of the frequency of the releases of the zone that the detectors see. DWSIM takes each release of the inventory with each weather case and each direction of the wind rose. A gas detector sees the release when the concentration of its cloud at the detector reaches the low alarm, and an open path when the integral along its beam reaches it. A flame detector sees a jet or a pool fire when any point up its flame is in view, within the range for the radiant heat output of the fire.

- **FGS effectiveness:** the coverage (the scenario coverage when the zone has releases, else the geographic one) times the safety availability of the zone’s FGS functions and the effectiveness of their actions, which you set for each zone (99 % and 90 % by default). The column also gives the risk reduction that this effectiveness allows, 1 / (1 $-$ effectiveness). A coverage below 90 % keeps the risk reduction below 10, whatever the availability, and the summary names those zones.



<a id="fig:pha_firegas"></a>
![The Fire and gas tab of the example after the proposals are accepted: the geographic and the scenario coverage of each zone.](images/screens_pha/pha_firegas_tab.png)

*Figure 7: The Fire and gas tab of the example after the proposals are accepted: the geographic and the scenario coverage of each zone.*



The **Releases not seen** tab lists the most frequent releases that the detectors don’t see, with the weather and the wind. **Show in 3D** draws the zones, a map of the plane by the number of detectors that see a gas cloud there, and each detector with what it sees: the sphere of the reference cloud, the beam of an open path or the cone of a flame detector. In edit mode (F3) you drag a detector in the 3D window, and the PrHA moves it and works the coverage out again. The legend of the mapping also has a button for each kind of detector: click one, then click on the ground where the detector stands. The targets, the design fires, the design clouds and the settings of the mapping are in the **Targets and settings** tab. Their defaults come from the examples of ISA TR84.00.07: the targets of Annex A.8, the design fires of Table 5 and the gas clouds of Table 6. The technical report leaves the final values to the owner of the plant, so set the ones of your company. The Report window has a **Fire and gas mapping** section.



<a id="fig:pha_3d_firegas"></a>
![The fire and gas mapping in the 3D window: the zones coloured by the gas coverage, the gas detectors with their spheres and the flame detectors with their cones.](images/screens_pha/pha_3d_firegas.jpg)

*Figure 8: The fire and gas mapping in the 3D window: the zones coloured by the gas coverage, the gas detectors with their spheres and the flame detectors with their cones.*



When the plume of a small leak is narrow, a few detectors may meet the geographic target and still see a small share of those leaks, because the Gaussian cloud is less than 1 m wide a few metres from the release. The proposal stops when one more detector adds less than 2 % to the coverage of the zone, and the message lists the zones that stay below their targets.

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



**Show the routes in 3D** draws the routes over the site: green for the routes without a hazard, orange for the detours and red for the routes that cross a zone or leave too late. The **Escape routes** button of the plot plan draws the same routes from above (figure [9](#fig:pha_escape)).



<a id="fig:pha_escape"></a>
![The escape routes of the example on the plot plan.](images/screens_pha/pha_06_plot_escape.png)

*Figure 9: The escape routes of the example on the plot plan.*



#### The worksheet and the risk matrix

The **PrHA worksheet** tab has one line per accident hypothesis: each leak of each item that has a frequency. DWSIM proposes every column from the results of the other tabs (table [4](#tab:pha_columns)).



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

Table 4: The columns of the PrHA worksheet.





<a id="fig:pha_worksheet"></a>
![The PrHA worksheet of the example.](images/screens_pha/pha_11_worksheet.png)

*Figure 10: The PrHA worksheet of the example.*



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

#### Risk contours and the F-N curve {#sec:pha_risk}

The worksheet ranks each accident hypothesis on its own. The **Risk contours** tab of the **Risk** group adds all the scenarios up, as a quantitative risk analysis does \[4, 12\]. For each place round the plant, it sums the chance of death of a person who stays there all the time over every leak, every outcome and every weather case, which gives the individual risk per year. A jet fire, a pool fire, a fireball and an explosion act round the item. A flash fire and a toxic cloud travel down the wind, so their risk at a place depends on how often the wind blows toward it, which the wind rose of the settings gives. DWSIM sums the risk on a grid and draws the contours at each decade from $10^{-3}$ to $10^{-9}$ per year.

The table on the left of the tab gives the risk at the fence and at each building: the location risk of a person outdoors, the person risk of the occupants of a building as the building siting counts it, the criterion and the class (not tolerable, reduce (ALARP) or negligible). The table below it lists the people round the plant: the occupied buildings of the site, indoors, each process area, outdoors, and the places that the team adds, such as a village, a road or a car park, with their position, radius, people, presence and whether they are indoors. The chart on the right is the F-N curve, the frequency per year of an accident that kills $N$ people or more, against the lines of the not tolerable and the negligible societal risk, and the table under it lists the events that make the curve. DWSIM follows each effect down to a chance of death of one in a million, so a risk below the sum of the frequencies times $10^{-6}$ can’t be told apart from zero, and the contours below that resolution are left out.



<a id="fig:pha_risk"></a>
![The Risk contours tab of the example: the risk at the fence and at the buildings, the people round the plant and the F-N curve.](images/screens_pha/pha_15_risk.png)

*Figure 11: The Risk contours tab of the example: the risk at the fence and at the buildings, the people round the plant and the F-N curve.*



**Show on the plot plan** draws the bands of each decade with the contour lines, the fence and the places, and **Show the contours in 3D** draws the same bands on the ground of the 3D window (figure [12](#fig:pha_3d_risk)). The settings of the risk are the wind rose (the share of the time that the wind blows from each of 8 directions), the north of the 3D site, the cell of the grid, the individual risk to the public ($10^{-5}$ not tolerable and $10^{-6}$ negligible per year by default) and the F-N lines ($F = 10^{-3}/N^{2}$ and $F = 10^{-5}/N^{2}$ by default). The defaults of the criteria are those of CETESB P4.261 \[12\] as secondary sources quote them, so check them against the edition that applies to the plant.



<a id="fig:pha_3d_risk"></a>
![The individual risk contours of the example in the 3D window.](images/screens_pha/pha_3d_risk.jpg)

*Figure 12: The individual risk contours of the example in the 3D window.*



#### Integrity and inspection {#sec:pha_integrity}

The **Integrity** tab is a risk-based inspection of the plant in the style of API RP 580 and API RP 581. It groups the lines and equipment into corrosion loops, places thickness points on them, and works out from the readings the corrosion rate, the remaining life, the risk on a 5x5 matrix and the date of the next inspection of each point. **Start the study** proposes the loops and a thickness point on each line of the 3D plant model and on each shell of a vessel, tank, column or exchanger.

- **Corrosion loops:** DWSIM reads each stream for free water, CO2, H2S, oxygen and chlorides, and for its temperature band (below 60 °C, 60 to 260 °C, above 260 °C). A unit operation takes the environment of its first inlet, and two neighbours share a loop when their environments are the same. A loop takes carbon steel (low-temperature carbon steel below -29 °C, or 304L below -46 °C) and a corrosion allowance of 3 mm, or 1.5 mm when it is dry; the team changes both. **Propose loops again** proposes the loops from the streams as they are now, to accept or discard.

- **Damage mechanisms:** wet CO2, H2S and oxygen corrosion and sulfide stress cracking (NACE MR0175 / ISO 15156) for carbon and low-alloy steels, chloride stress corrosion cracking of austenitic stainless steels above 60 °C, high-temperature sulfidation above 260 °C with H2S, brittle fracture below the limit of the material, a derated allowable stress above its temperature limit, and erosion above the erosional velocity of API RP 14E. The predicted rate of carbon and low-alloy steel comes from the CO2, H2S and oxygen models of the Corrosion and Scaling extension at the worst stream of the loop, and the team can type its own rate for the loop.

- **Thickness points:** the nominal thickness of a line is its wall in the 3D model, and that of a shell is the plate above the required thickness plus the corrosion allowance. The required thickness follows the pressure design of ASME B31.3 for pipe and ASME VIII UG-27 for shells, at 1.1 times the operating pressure, with a structural minimum of 1.8 mm for pipe and 2.5 mm for shells. The readings carry their date, who took them and the method, and **Import readings...** reads them from a text file with one reading per line (point; date; thickness in mm; taken by; method).

- **Rates and remaining life:** the long-term rate runs from the first reading (or the nominal thickness and the date in service) to the last one, and the short-term rate from the reading before the last one (API 570). A point takes the larger of these and the rate of its loop. Its thickness on the date of the study is the last reading less the rate over the years since then, and its remaining life is the thickness above the required one over the rate.

- **Risk:** the probability category comes from the remaining life (category 1 from 20 years, 2 from 10, 3 from 5, 4 from 2, and 5 below), one category up without readings or with a last reading older than the longest interval, and at least category 3 with a cracking mechanism. The consequence category comes from the area where the releases of the item in the PrHA reach 1 % lethality outdoors, weighted by their frequencies, from A (up to 100 ft$^2$, 9.3 m$^2$) to E (above 10000 ft$^2$, 929 m$^2$). The sum of the two categories gives the risk level: up to 4 is low, 5 and 6 medium, 7 and 8 medium-high, and 9 and 10 high.

- **Inspection plan:** the next inspection is the last reading plus the lesser of the longest interval of the risk level (10, 5, 3 and 1 years) and half the remaining life (API 510, API 570). A point without readings wants a baseline reading, and a point at or below its required thickness asks for a fitness-for-service assessment (API 579-1) or a repair. The **Method** column proposes ultrasonic thickness for general thinning, ultrasonic scanning or profile radiography for local thinning, and the checks of the welds for cracking.



<a id="fig:pha_integrity"></a>
![The thickness points of the example with their rates, remaining lives, risk and next inspections, and the readings of the shell of V-100.](images/screens_pha/integrity_points.png)

*Figure 13: The thickness points of the example with their rates, remaining lives, risk and next inspections, and the readings of the shell of V-100.*



**Show in 3D** draws each loop in the colour of the risk of its worst point and each thickness point as a marker that the user can drag to its place on the pipe. The Report window has the section **Integrity and inspection**, the AI assistant reads and changes the study with its integrity tools, and the tutorial *Integrity and inspection of the plant* works through the example. The bounds of the categories, the areas and the intervals are DWSIM’s defaults, taken from public summaries of API 580/581, API 510 and API 570, and the **Settings** tab of the study lets the team set its own; the probability is a semi-quantitative scale from the remaining life and doesn’t replace the damage factors of API 581.

#### Occupational health {#sec:pha_health}

The accidents are rare events. The people who run the plant also meet its agents every day, in small doses: the noise of the valves and the machines, the vapours that leak from the fittings, the heat of the hot equipment and the effort of working the manual valves. The **Occupational health** group of the window estimates these exposures from the same flowsheet, the same 3D plant model and the same site. The results are estimates from models, which serve to plan the measurements and the controls, and they don’t replace the measurements that the standards ask for.

##### The standards of the study

The setting **Occupational health: standards applied and cited** picks the standards that the tabs apply and cite (table [6](#tab:pha_frames)). A new study takes the Brazil frame when the interface is in Brazilian Portuguese, and the International frame in the other languages. The physics of the noise, the dispersion and the heat doesn’t change with the frame, and only the criteria, the names and the citations change.



<a id="tab:pha_frames"></a>



| **Frame** | **Noise** | **Heat** | **Inventory and map** |
|:---|:---|:---|:---|
| Brazil | NR-15 Anexo 1 ($q=5$) and NHO-01 ($q=3$) \[15, 17\] | IBUTG of NHO-06, NR-15 Anexo 3 and the action level of NR-09 \[15, 16, 18\] | PGR inventory of NR-1, risk map of NR-5 \[24, 25\] |
| International | 85 dB(A), $q=3$ (ACGIH TLV, ISO 9612) \[26\] | WBGT of ISO 7243, ACGIH TLV \[19, 26\] | Risk inventory of ISO 45001 \[27\] |
| United States | OSHA PEL ($q=5$) and NIOSH REL ($q=3$) | WBGT of ISO 7243, NIOSH REL \[19\] | Risk inventory of ISO 45001 \[27\] |

Table 6: The standards frames of the occupational health study.



##### Work points and exposure groups

A work point is a place where people spend time, and a homogeneous exposure group is a set of workers with the same tasks, so the same exposure. Each group has a base, where it spends the time that its tasks leave free, and its tasks: a stay at a point or a round through several points, with the minutes at each point, how many times a shift and how many shifts apart. A task can open the process (sampling, draining, a filter change, pigging, maintenance or loading) and has an activity, from resting to very heavy work. **Propose from the plant**, in the **Work points and groups** tab, adds a point in each occupied building of the site and beside each item that a person visits, the group of the control room operators and the group of the field operators, who go round the items twice a shift. If the button is pressed again, DWSIM adds only what is missing, and the points that the team removed or moved stay as the team left them.

The **Compound data** tab holds the occupational limits that the chemical exposure uses: NR-15 Anexo 11, the NIOSH REL and the OSHA PEL. The ACGIH TLVs are copyrighted by ACGIH, so DWSIM doesn’t ship them, and the team can type them in.

##### Noise

The **Noise** tab computes the sound power of the control valves of the flowsheet with IEC 60534-8-3 for gas and IEC 60534-8-4 for liquid \[13, 14\], of the pumps, compressors and expanders by their power (Bies and Hansen), and of the air coolers by their fan tip speed. Then it takes the sound to the ground with ISO 9613-2 \[20\], in octaves from 63 Hz to 8 kHz, with the distance, the absorption of the air, the ground and the screening by the large equipment and the buildings. The team can type the sound power of the maker, leave a source out, or add a source that DWSIM doesn’t model, such as a flare or a fired heater. The daily dose of each group follows its shift on a day when every task comes, against the criteria of the frame, and the action level is a dose of 50 %. The plot plan and the 3D window draw the noise map in bands of 5 dB(A).



<a id="fig:pha_noise"></a>
![The Noise tab of the example: the sources, the daily dose of the groups and the level at the work points.](images/screens_pha/pha_17_noise.png)

*Figure 14: The Noise tab of the example: the sources, the daily dose of the groups and the level at the work points.*



##### Chemicals

The **Chemicals** tab estimates the fugitive emissions of each item from its fittings (valves, pump and compressor seals, relief valves, connectors, open-ended lines and sampling connections), their service and the average emission factors of EPA-453/R-95-017 \[21\]. It spreads them to the work points outdoors with a Gaussian plume in the weather with the lowest wind and the worst direction for each point, and inside a building that holds equipment with a well-mixed box. A task that opens the process adds its peak in the near field of the worker, by the two-zone model of AIHA. The exposure of a group is its time-weighted average over the shift with its 15-minute peaks, and a shift longer than 8 hours takes the limit down by Brief and Scala. A mixture adds the ratio of each compound over its limit. The verdict compares the exposure with the limits of the frame: above the limit, above the action level (half the limit) or below it.

##### Heat

The **Heat** tab finds the hot surfaces of the 3D plant model, more than 5 °C above the air, with their insulation, and computes at each work point the air temperature, the mean radiant temperature, the globe temperature (ISO 7726) and the natural wet bulb (Liljegren et al.), and from them the WBGT \[19\]. A point outdoors takes the sun if the settings give the solar irradiance, and a point in a building that holds hot equipment takes its warmer air. The limits refer to the hottest hour of the work, so DWSIM takes the 60 minutes of the shift of each group that are the furthest above the limit of their own activity, and compares their average WBGT and metabolic rate $M$ (in W) with the limit, $56.7 - 11.5\log_{10}M$, and the action level, $59.9 - 14.1\log_{10}M$. These are the numbers of NR-15 Anexo 3 and NR-09, of the ACGIH TLV and action limit, and of the NIOSH REL and RAL, so they are the same in the three frames.



<a id="fig:pha_heat"></a>
![The Heat tab of the example: the hot surface, the hottest hour of each group and the thermal environment at the work points.](images/screens_pha/pha_19_heat.png)

*Figure 15: The Heat tab of the example: the hot surface, the hottest hour of each group and the thermal environment at the work points.*



##### Manual valves

The **Manual valves** tab checks the hand valves of the 3D plant model by the ABS Guide for Ergonomic Notations \[22\] and EN 12570 \[23\]. For each valve, DWSIM finds the surface the operator stands on, the grade or a platform within 600 mm of the valve, and whether the operator has to reach over a railing. It compares the height of the handwheel or the lever above that surface with the bands of the category of the valve, and the force at the rim with 450 N to crack the valve open and with the operating force of EN 12570. The force comes from a screening estimate of the torque from the pressure on the closed valve, until the team types the figure of the maker. The verdict is *needs a change*, *should be improved* or *fine*, and the findings say what fixes the valve.

When the drainage of the plant is drawn in the 3D window, its drain valves are manual valves like the others. A drain is opened seldom, for maintenance, so its valves are of category 3. The first valve of each drain also tells what the drain takes and where it goes. A fluid that burns or poisons sent to an open funnel, and a hazardous drain above the pressure of the double block with a single valve, need a change, because the closed drain and two valves in series are the usual practice. A drain hotter than 60 °C should be improved, because the fluid burns the skin it splashes (ISO 13732-1 \[32\]): the operator needs gloves and a face shield, or the drain needs a cooler.

A drain colder than 0 °C should be improved, because the valve and its line ice up and the cold burns the skin (ISO 13732-3 \[33\]): the operator needs insulated gloves and a face shield. A drain colder than $-29$ °C needs a change, because the carbon steel of an ordinary drain system turns brittle below the limit that ASME B31.3 \[34\] sets for it without impact tests. Such a drain needs a cold drain drum or a vaporizer, or the vessel warms up before it is drained.

##### Work at height

The **Work at height** tab lists the platforms, the ladders and the stairways of the 3D plant model: the rings of the tall vessels, the platforms DWSIM adds at the valves higher than 1.83 m, and the access that the user draws, accepts from a proposal, or finds in an imported model or a point cloud. The Source column says where each place comes from. A platform where a fall is higher than 0.5 m needs a handrail at 1.1 m, a knee rail and a toe board (ISO 14122-3 \[29\]). A ladder that climbs higher than 3 m needs a cage or a fall arrest system, and above 10 m it climbs in staggered flights of 6 m at most (ISO 14122-4). A stairway has a slope from 20 to 45 degrees and is at least 600 mm wide. A valve that throttles is worked often, so it is better reached by a stairway than by a ladder (ISO 14122-1). Work at a place higher than 2 m is work at height by NR-35 \[30\]. The time to reach a place, and each manual valve, is a screening figure: a walk from the control room along a route 30 % longer than the straight line, 5 s to take a ladder, and a climb of 0.25 m/s on a ladder or 0.35 m/s on a stairway.

When the relief system of the plant is drawn, the Flare column gives the radiation of its elevated flare at each place while it burns the peak relief, by the simple approach of API 521 \[31\]: 20 % of the heat of the gas radiates from a point at the tip of the stack, without wind and without the sun. People can stay where it is up to 1.58 kW/m$^2$, act for 2 to 3 minutes up to 4.73 kW/m$^2$, and act for up to 30 s up to 6.31 kW/m$^2$, so a place above 4.73 kW/m$^2$ needs a change and a place above 1.58 kW/m$^2$ should be improved. An enclosed ground flare keeps its flame inside its shell, so the study doesn’t count its radiation. A vent of a relief valve to the atmosphere ends 3 m above the platforms within 15 m of it, and a platform that doesn’t meet this needs a change.

##### The risk inventory

The **Risk inventory** tab (**PGR inventory** in the Brazil frame) puts the results of the other tabs into one inventory: for each group, its noise, its heat, each compound it breathes, their mixture, the manual valves, the work at height, the drains and the radiation of the flare when the group works in the plant, with the source, the possible harm and the exposure against its limit. DWSIM rates the probability from 1 to 4 from the exposure over the limit, by the exposure categories of the AIHA strategy \[28\], and the severity from 1 to 4 from the harm of the agent, by the health effect ratings of the same strategy. The level is their product: low up to 3, moderate up to 6, high up to 9 and critical from 12. The team types its own ratings where DWSIM’s don’t apply, the controls in place and the action of the plan, and the study keeps only what the team typed, so the inventory follows every change of the other tabs.



<a id="fig:pha_pgr"></a>
![The risk inventory of the example, with its matrix of probability and severity.](images/screens_pha/pha_21_pgr.png)

*Figure 16: The risk inventory of the example, with its matrix of probability and severity.*



#### The risk map {#sec:pha_riskmap}

A risk map is a drawing of the plant with a circle at each place where people meet a risk, posted at the entrance of each area. Its colours come from Portaria 25/1994 of NR-5 \[25\]: green for physical, red for chemical, brown for biological, yellow for ergonomic and blue for accident risks. Each circle is small, medium or large by the severity of the risk, and the risks of one place and one size share a circle in sectors. The **Risk map** tab of the **Layout** group (**Risk map (NR-5)** in the Brazil frame) proposes the risks from what the study already has: the noise sources, the hot and cold surfaces, the toxic and corrosive compounds of the items, the exposure at the work points, the manual valves, the fire and explosion of each item with flammable material, the pressure of each vessel by its TNT equivalent, the rotating machines, the equipment taller than 4 m, and the control room, the warehouse, the workshop, the substation and the gate of the site. The safety committee (the CIPA in Brazil) reviews the map: it changes the size or the text of a risk, sets aside the ones that don’t apply and adds its own.



<a id="fig:pha_riskmap"></a>
![The Risk map tab of the example: the 10 risks that DWSIM proposes at 6 places.](images/screens_pha/pha_22_risk_map.png)

*Figure 17: The Risk map tab of the example: the 10 risks that DWSIM proposes at 6 places.*



**Show on the plot plan** draws the circles under each place, and **Show in 3D** draws a ring on the ground for each risk in the colour of its group (figure [18](#fig:pha_3d_riskmap)). **Save the poster...** writes the map on A3 landscape pages, as PDF or PNG, with the plan and the table of the risks (figure [19](#fig:pha_poster)). **Document form...**, next to **Export to Excel...**, chooses the form of the workbook and of the poster, Petrobras N-381 or ISO 7200, and fills in its fields (section [Document forms](247-drawings-with-cadcraft.md#sec:document_forms)).



<a id="fig:pha_3d_riskmap"></a>
![The risk map of the example in the 3D window.](images/screens_pha/pha_3d_risk_map.jpg)

*Figure 18: The risk map of the example in the 3D window.*





<a id="fig:pha_poster"></a>
![The poster of the risk map of the example, on an A3 page.](images/screens_pha/pha_22b_poster.png)

*Figure 19: The poster of the risk map of the example, on an A3 page.*



#### Settings and export

The **Settings** tab holds every assumption of the study: the temperatures that make a surface hot or cold, the toxic criterion, the areas, the hole diameters, the discharge coefficients, the weather cases, the ambient temperature and humidity, the release height, the heat and overpressure levels, the blast strength, the depth of a pool without a dike, the longest release and the longest exposure, the air changes of a building, the site boundary, the wind direction of the 3D drawings, and the bounds of the frequency categories. Further down are the settings of the hazardous areas, the building siting, the fire water, the escape routes, the risk contours and the occupational health study. Press **Apply and build again** to run the study with the new values.

**Export to Excel...** writes the whole study to a workbook, with one sheet for each part: the inventory, the areas, the compounds by item, the compound data, the releases, the effects and their zones, the buildings, the PrHA worksheet, the risk matrix, the hazardous areas, the building siting and its contributions, the fire coverage, the fire water demand, the escape routes and the suggested outlets, the individual risk, the population and the F-N curve, the noise sources and doses, the chemical sources and exposure, the heat sources and stress, the manual valves, the risk inventory and the risk map. When the study has items from the AI assistant, the workbook lists them in an **AI-assisted items** sheet.

The Report window of the Results menu has a section for each part of the study that has a result: **Quantitative risk**, **Occupational noise**, **Occupational chemical exposure**, **Occupational heat stress**, **Ergonomics of the manual valves**, **Occupational risk inventory** and **Risk map of the plant**, each with its plot plan, its tables and its method.

#### Hints and reviews {#sec:pha_hints}

The PrHA window has the same **Hints** panel as the HAZOP window (section [Hints and reviews](255-hazop-study.md#sec:hazop_hints)). When a line of the worksheet or a building of the siting has open hints, a bulb shows in its row header: yellow for information, orange when one of the hints is a warning. The panel shows the hints of the selected line on the PrHA worksheet tab and of the selected building on the Building siting tab, and on the other tabs it shows the hints of the whole study. The **Hints** button on top counts the open hints.

DWSIM’s checks find an occupied building that the siting asks to strengthen or move while the worksheet’s recommendations don’t name it, every muster point inside the hazard zone of a scenario, a largest fire that needs more water than the fire outlets give, categories after the recommendations that are worse than before or lower without a note, a line of the highest severity without a recommendation that isolates the inventory, the team’s categories two or more steps away from DWSIM’s, and HAZOP recommendations for a node that its PrHA lines don’t mention. **Set aside** drops a finding that the team has weighed, and **Show the row** goes to the line or the building of the hint.

The buttons under the panel send a request to the DWSIM AI assistant about what is selected: **Review this hypothesis** (or **Review this building**, **Review the study**), **What’s missing?** and **Challenge the categories**. The assistant writes its points into the panel as hints, each with its evidence. A hint of the assistant about a line can carry a change to it: text that DWSIM adds to the causes, the detection, the recommendations or the notes, and the categories it sets. DWSIM writes the change into the line only when the team presses **Accept the change**.



<a id="fig:pha_hints"></a>
![The hint of hypothesis 3 of the example: a line of severity IV without a recommendation that isolates the inventory.](images/screens_pha/pha_14_hints.png)

*Figure 20: The hint of hypothesis 3 of the example: a line of severity IV without a recommendation that isolates the inventory.*



#### Example: the two-stage separation plant

The example is the two-stage separation plant of the HAZOP study (section [§](255-hazop-study.md#sec:hazop)): the feed at 30 bar goes to V-100, and its liquid goes through LV-100 to V-200 at 8 bar. Its site, built in the 3D window, has a control room 36 m east of V-100, a plant office in a trailer 45 m north, a warehouse 32 m west, an administration building 130 m away to the south-east, two fire hydrants, an assembly point 90 m west, and a fence of 120 m by 120 m with a gate on its west side.

The inventory has 12 items in 2 areas, which hold 1945 kg, all of it flammable (figure [1](#fig:pha_inventory)). V-100 holds 1067 kg of liquid and 117 kg of vapour at 29 bar g and 31.5 °C, and its hazards are *Flammable*, *Above flash point*, *Flashing liquid* and *Pressure*. The small leak of the gas space of V-100 lets out 0.18 kg/s at $7.4\times10^{-5}$ per year, and the rupture lets out 707 kg/s in 0.2 s at $3.5\times10^{-6}$ per year. Table [7](#tab:pha_example_effects) gives some of the effects.



<a id="tab:pha_example_effects"></a>



| **Effect** | **What it reaches** | **Severity** |
|:---|:---|:---|
| Jet fire, small leak of the gas space of V-100, D 5 m/s | 5 kW/m$^{2}$ at 2.6 m (flame of 6.5 m) | II Marginal |
| Pool fire, small leak of the liquid space of V-100, D 5 m/s | 12.5 kW/m$^{2}$ at 9.7 m, 1 % lethality at 10.5 m | III Critical |
| Fireball, large leak of the gas space of V-100 | 12.5 kW/m$^{2}$ at 47.1 m, 5 kW/m$^{2}$ at 81 m | III Critical |
| Flash fire, small leak of the gas space of V-200, F 1.5 m/s | LFL (3.31 %) at 11.7 m, half of the LFL at 16.5 m | III Critical |
| Explosion, small leak of the gas space of V-100, D 5 m/s | 0.1 bar at 8.7 m, 0.03 bar at 23.8 m | II Marginal |

Table 7: Some effects of the example.



The hazardous area classification finds 35 sources of release: 22 of them make a Zone 2 that reaches up to 3.6 m, and 13 are of negligible extent. In the building siting (figure [5](#fig:pha_siting)), the control room has an individual risk of $1.6\times10^{-5}$ per year and the decision *Reduce (ALARP)*; the explosions give 99 % of its risk. The plant office is a light wood trailer inside the zone 1 of API RP 753, and its decision is *Relocate*. The warehouse isn’t occupied, and the administration building has $2.0\times10^{-6}$ per year and *Reduce (ALARP)*. The potential loss of life of all the buildings is $4.7\times10^{-4}$ per year.

Both hydrants reach V-100 and V-200, but the pool fire of V-100 puts 139.1 kW/m$^{2}$ on V-100 and the jet fire of V-200 puts 149.5 kW/m$^{2}$ on V-200, so both vessels need fixed cooling, and DWSIM suggests a spray system on each. The design fire is the fireball of the rupture of the gas space of V-100, which asks for 223 L/min of cooling and 1900 L/min of hose streams, or 255 m$^{3}$ of water for the 120 minutes of the fire (figure [6](#fig:pha_coverage)). The escape routes have 5 posts, 1 muster point and 24 hazard zones. The flash fire of a rupture of line 8 covers the single muster point in the F weather, so a second assembly point on the other side of the plant is the recommendation.

The worksheet has 28 accident hypotheses (figure [10](#fig:pha_worksheet)): 7 are tolerable and 21 are moderate, and the matrix doesn’t have any risk that is not tolerable. For the rupture of the gas space of V-100, of frequency A and severity IV, DWSIM recommends flammable gas detectors with an alarm, a remotely operated shut-off valve to isolate the inventory of V-100, passive fire protection and the cooling of the nearby equipment, a review of the siting of the control room, and a quantitative risk analysis of the risk to the public beyond the site boundary. The checks of the hints panel find that the plant office has to be moved, that the flash fire of line 8 covers the only muster point, and that four lines of severity IV don’t have a remotely operated shut-off valve among their recommendations.

The risk contours count 172 scenarios with a frequency (figure [11](#fig:pha_risk)). The highest individual risk is $1.7\times10^{-4}$ per year, at the items, and the fence reaches $6.9\times10^{-6}$ per year, which is in the ALARP band of the public criterion. The control room has a location risk of $2.2\times10^{-5}$ and a person risk of $5.1\times10^{-6}$ per year. The F-N curve goes up to 6 deaths, from the explosions of the ruptures of the lines in the F weather, and stays in the ALARP band, and the potential loss of life is $1.9\times10^{-4}$ per year.

When DWSIM proposes the work points and groups, it adds 5 points and the two groups. The five control valves are the only noise sources: PV-200 is the loudest, with 89.7 dB(A) of sound power, and the highest level of the map is 80.1 dB(A) next to it (figure [14](#fig:pha_noise)). The 17 emission points leak 0.632 kg/h in all, and the groups breathe 0.076 and 0.078 ppm of n-hexane against the NIOSH REL of 50 ppm. V-100 is the only hot surface, at 31.5 °C, and the hottest hour of both groups has a WBGT of 22.5 °C against limits of 30.8 and 30.0 °C (figure [15](#fig:pha_heat)). The only manual valve, FV-100, has its handwheel 2020 mm above the grade, which is out of reach, so it needs a platform, a chain wheel or an extension stem. The risk inventory has 17 risks, all of them low except the manual valves of the field operators, which are high (figure [16](#fig:pha_pgr)). The risk map has 10 risks at 6 places: 2 large, 5 medium and 3 small (figure [17](#fig:pha_riskmap)).

#### Limitations

- The frequencies are the generic ones of the Purple Book. The medium and large holes of a vessel don’t have a frequency there, so they don’t become lines of the worksheet.

- The effect models are screening models over flat ground. The clouds follow a Gaussian plume, and the explosions follow the TNO multi-energy method with one blast strength for the whole plant.

- The positions come from the 3D plant model and from the site of the 3D window. A volume or a length that DWSIM estimates from the layout carries an asterisk.

- The hazardous area classification is a first proposal, and the team checks it against the standard before it goes to the drawings.

- DWSIM doesn’t know how much a recommendation lowers the frequency or the severity, so the team sets the categories after the recommendations.

- The worksheet of the PrHA exports to an Excel workbook. The Report window has sections for the quantitative risk, the occupational health study and the risk map, and it doesn’t have one for the worksheet.

- The individual risk is computed for a person outdoors who doesn’t escape, from the screening models over flat ground, so the contours are a first estimate for the siting and the land use planning.

- The occupational exposures are estimates from models for a plant in normal operation. The emission factors describe a plant without a leak detection and repair programme, the heat tab takes one set of weather conditions, and the torque of a valve is a screening estimate. The team checks the high and critical risks with measurements before it acts on them.

- The risk inventory and the risk map cover the agents that DWSIM can find in the study, the 3D plant model and the site. Vibration, radiation, confined spaces, skin contact and the risks of the tasks aren’t in them, so the team adds them.

- The fire and gas mapping takes the clouds of the screening models at the release height of the settings, without obstacles or confinement, and a flame detector’s range from the square root of the heat release. Its targets and design fires are defaults that the team sets.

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

CETESB, Norma P4.261, Risco de Acidente de Origem Tecnológica: Método para Decisão e Termos de Referência, Companhia Ambiental do Estado de São Paulo, São Paulo.

IEC 60534-8-3, Industrial-process control valves, Part 8-3: Noise considerations, Control valve aerodynamic noise prediction method, International Electrotechnical Commission, Geneva.

IEC 60534-8-4, Industrial-process control valves, Part 8-4: Noise considerations, Prediction of noise generated by hydrodynamic flow, International Electrotechnical Commission, Geneva.

Ministério do Trabalho e Emprego, NR-15, Atividades e Operações Insalubres, Anexos 1, 3 e 11, Brasília.

Ministério do Trabalho e Emprego, NR-09, Avaliação e Controle das Exposições Ocupacionais a Agentes Físicos, Químicos e Biológicos, Anexo 3, Brasília.

FUNDACENTRO, NHO 01, Avaliação da Exposição Ocupacional ao Ruído, São Paulo, 2001.

FUNDACENTRO, NHO 06, Avaliação da Exposição Ocupacional ao Calor, 2nd ed., São Paulo, 2017.

ISO 7243:2017, Ergonomics of the thermal environment, Assessment of heat stress using the WBGT index, International Organization for Standardization, Geneva, 2017.

ISO 9613-2:1996, Acoustics, Attenuation of sound during propagation outdoors, Part 2: General method of calculation, International Organization for Standardization, Geneva, 1996.

U.S. Environmental Protection Agency, Protocol for Equipment Leak Emission Estimates, EPA-453/R-95-017, Research Triangle Park, 1995.

American Bureau of Shipping, Guide for Ergonomic Notations, Houston, 2021.

EN 12570, Industrial valves, Method for sizing the operating element, European Committee for Standardization, Brussels.

Ministério do Trabalho e Emprego, NR-1, Disposições Gerais e Gerenciamento de Riscos Ocupacionais, Brasília.

Ministério do Trabalho e Emprego, NR-5, Comissão Interna de Prevenção de Acidentes, and Portaria 25 of 29 December 1994 (risk map), Brasília.

ACGIH, TLVs and BEIs, American Conference of Governmental Industrial Hygienists, Cincinnati.

ISO 45001:2018, Occupational health and safety management systems, Requirements with guidance for use, International Organization for Standardization, Geneva, 2018.

Jahn, S. D., Bullock, W. H., Ignacio, J. S., A Strategy for Assessing and Managing Occupational Exposures, 4th ed., AIHA, Falls Church, 2015.

ISO 14122, Safety of machinery, Permanent means of access to machinery, Parts 1, 3 and 4, International Organization for Standardization, Geneva, 2016.

Ministério do Trabalho e Emprego, NR-35, Trabalho em Altura.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

ISO 13732-1:2006, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 1: Hot surfaces, International Organization for Standardization, Geneva, 2006.

ISO 13732-3:2005, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 3: Cold surfaces, International Organization for Standardization, Geneva, 2005.

ASME B31.3-2022, Process Piping, The American Society of Mechanical Engineers, New York, 2022.

ISA-TR84.00.07-2026, Guidance on the Evaluation of Fire, Combustible Gas, and Toxic Gas System Effectiveness, International Society of Automation, Research Triangle Park, 2026.

