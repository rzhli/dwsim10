# Digital Twin

A digital twin is a dynamic model that runs next to the plant it describes. DWSIM’s Digital Twin (DWSIM Patreon, level 3, in the Classic and the cross-platform interfaces) connects a dynamic flowsheet to a running plant over OPC UA. The model reads what the plant reads, in step with the plant’s clock, and computes what the plant should be doing. When the two agree, the model tells you things the plant can’t measure; when they drift apart, the drift tells you that something changed in the equipment. The window opens from **Digital Twin \> Plant Connection and Tags** in the flowsheet window.

The twin needs a flowsheet that solves in dynamic mode, with an integrator and a schedule. Everything it knows (the connection, the tag map, the parameters, the forecast, reconciliation and optimization settings, the write-back rules and the service settings) is saved in the flowsheet file. Passwords are kept apart, in the user’s protected store, so a colleague who opens the file gets the twin without the passwords. The Tutorials site has a course of eight pages on the twin, with the aftercooler sample and a virtual plant.

The window has the **Plant data** panel on the left, with **Apply**, **Revert**, **Export...** and **Import...** at its foot, and the tabs on the right. The arrow button at the left of the tab headers hides the panel, so that the tabs use the whole window, and the same button shows the panel again.

#### The plant connection and the tag map

**The virtual plant:** **Virtual plant...** starts a second DWSIM with a copy of the saved simulation. The copy runs as an Operator Training session, serves its tags over OPC UA on the same computer and opens its Instructor Station, where you can change setpoints and inject faults, such as sensor noise, drift and freezing, stuck valves and a hidden loss of duty in a heater or a cooler. The twin trusts the certificate of that server, maps the tags and connects, so the whole twin can be tried without a plant.

**The connection:** with a real plant, the **Plant data** panel takes the server URL, the security (the most secure the server offers, or None on closed test networks only), a user name and a password if the server asks for them, the publishing and sampling intervals, and the time after which a silent tag counts as stale. The twin subscribes to the tags, keeps the time stamp and the quality of each value, and reconnects on its own. The first time it meets a server, the twin stops and shows **Trust server certificate...** with the certificate’s subject, thumbprint and expiry; a person checks the thumbprint with the server’s owner before accepting it. The twin never trusts a certificate on its own, except the one of the virtual plant it started.

**The tag map:** **Browse plant tags...** opens the address space of the server, and **Map automatically** matches the names of the plant’s tags to the model’s objects and points through name patterns such as `{tag}.{point}`. Each tag has a role. An input drives the model: a feed, a setpoint, a controller output or a valve opening. A measurement is calculated by the model too, so the two values are compared. An output is calculated by the model and published: a soft sensor or a recommended setpoint. Each tag also has its plant units, a scale and an offset, a first-order filter, a spike limit (a sample that jumps too far from the last good value is rejected), a time after which a value that doesn’t change is flagged as frozen, an optional failsafe value, the measurement noise (sigma) and a time constant for the state correction. The table always shows the plant units, and it shows the columns from the scale to the correction time only when **Advanced columns**, above the table, is ticked.

**Data quality:** each tag is Good, Held (the last sample came with a bad status), Spike, Frozen, Stale or Failsafe. The model keeps the last good value of a tag that isn’t good. The twin leaves frozen and stale tags out of the residuals, and it adjusts its parameters only on good data.




![The tag map of the aftercooler sample after the automatic mapping against the virtual plant.](images/screens_twin/tags.png)

*The tag map of the aftercooler sample after the automatic mapping against the virtual plant.*



#### Following the plant

**Start following** runs the model as an Operator Training session whose clock is anchored to the wall clock: when a step takes longer than it should, the next step starts at once, and when the model can’t catch up, the status line says how far behind it is. Before each step, the twin writes the plant’s inputs into the model. With **Controllers take the plant’s output**, every controller whose output is mapped runs in manual while the twin follows the plant and takes its output from the plant’s controller, so the model sees the same valve openings and duties as the plant. With **Vessels start at the plant’s levels**, the first step rebuilds the holdup of every vessel whose level differs from the plant’s by more than 5 %. **Model speed** stays at 1 for a real plant.

After each step, the twin computes the residual of every measured tag (the plant value minus the model value), in units, as a percentage of the plant value and in sigmas, and its RMS. The **Live values** tab lists them with the quality and the time stamp of each tag. A residual that is large from the start usually comes from the tag map (a missing input, a wrong unit); a residual that grows slowly means that the plant changed; a jump on one tag alone usually comes from the instrument.




![The Live values tab while the twin follows the virtual plant: the residuals stay under 0.1 %.](images/screens_twin/live.png)

*The Live values tab while the twin follows the virtual plant: the residuals stay under 0.1 %.*



In the DWSIM 3D window, every object with measured tags shows a label with its plant and model values and the residual, and a halo in the colour of its worst tag: green below 2 %, amber from 2 %, red from 5 %, and grey when the data isn’t good. A click on an object opens the trend of its tags, with the plant, the model and the latest forecast. The sight glasses of vessels, the opening bars of valves, the rotors of pumps and the burner glow of fired heaters follow the plant, and H hides and shows all of it.




![The twin in the DWSIM 3D window: plant and model values on the equipment.](images/screens_twin/following_3d.png)

*The twin in the DWSIM 3D window: plant and model values on the equipment.*



#### Equipment health and soft sensors

**State correction:** a holdup that drifts from the plant stays off forever, because the model doesn’t know the plant’s level. For each measured tag with a correction time above zero, the twin pulls the model’s state toward the measurement before every step: a vessel’s level corrects its liquid mass, its pressure the mass of its vapour, and its temperature the energy of the holdup through a flash at the measured temperature. The automatic mapping puts 30 s on the level, the pressure and the temperature of every vessel.

**Tracked parameters:** a tracked parameter is a number that the twin adjusts slowly so that the residual of one measured tag goes to zero. An input gain multiplies an input before it reaches the model (the duty of a heater or a cooler, the opening of a valve); a property is written into an object of the model (an exchanger’s UA, a valve’s Kv, a pump’s efficiency). Each parameter has a direction, a nominal value, a range, a time constant and the time the plant has to be quiet before the parameter moves. The twin moves it only while the plant is quiet and the data is good, and it halves its pace whenever the residual changes sign, so that it settles. The value as a percentage of nominal is the health of the equipment.

In the aftercooler sample, a parameter multiplies the output of TIC-101 (the cooler’s duty) and is driven by the outlet temperature of E-101. When 30 % of the cooler’s duty is taken away in the virtual plant, the plant’s controller asks for more duty and keeps the outlet at its setpoint, so the plant’s instruments read normal. The model, which delivers all of the larger duty, runs colder, and the twin lowers the effectiveness until it settles at 0.70, which shows as a red 70 % of nominal on the cooler in the 3D window.




![The duty effectiveness of E-101 settled at 70 % of nominal after a hidden 30 % loss of duty in the virtual plant.](images/screens_twin/params.png)

*The duty effectiveness of E-101 settled at 70 % of nominal after a hidden 30 % loss of duty in the virtual plant.*






![The twin while it learns the loss of duty: the cooler’s tags and its effectiveness in red.](images/screens_twin/health_3d.png)

*The twin while it learns the loss of duty: the cooler’s tags and its effectiveness in red.*



**Soft sensors:** a tag with the output role is a value that the model calculates and the plant doesn’t measure, such as the gas to the flare. The twin shows it in the Live values tab, marks it as a model value in the 3D window, and publishes it on its own OPC UA server.

#### History and replay

While it is connected, the twin records the plant: the raw value and the quality of every plant tag. While it follows the plant, it also records the plant and the model values of every mapped tag and the value of every parameter, after each step. The recording goes into one compressed CSV file per hour, with an index, in a folder under the user’s local application data or in a folder of your own, and the files older than the retention you set are deleted. The **History** tab draws any period, with the plant and the model of each tag in a band of their own, and exports it to a CSV file.




![The History tab: the cooler’s duty steps up, the model’s outlet temperature dips and recovers as the effectiveness settles at 0.70.](images/screens_twin/history.png)

*The History tab: the cooler’s duty steps up, the model’s outlet temperature dips and recovers as the effectiveness settles at 0.70.*



The twin can also run over a recorded period as if the plant were live, from a CSV file (a time column and one column per tag), from its own historian, or from the history of the OPC UA server (Historical Access), with a replay speed that multiplies the model speed. A replay is never recorded. An hour of the virtual plant recorded at five times real time and replayed at ten times came within 0.4 % RMS of the live run, from the historian and from the server alike.

#### Forecast and what-if

Between two steps, the twin saves the model’s state and hands it to a second DWSIM without windows, which puts the controllers back in the modes of the plant’s controllers and runs to the horizon as fast as it can. Half an hour of the sample plant takes about a minute. The **Forecast** tab runs a forecast every few minutes (every 5 minutes, 30 minutes ahead by default) or on demand, and a what-if runs the same forecast with changes to inputs at given times. The worker applies the plant’s alarm limits, and the status line lists the alarms it predicts with the minutes ahead. After a setpoint step, the 30-minute forecast came 5 to 20 times closer to what the virtual plant did than holding the current values. A tracked input gain on a controller’s output doesn’t carry into the forecast, because the forecast’s controller moves that output itself; a tracked property does.




![A what-if: the outlet setpoint of the aftercooler goes from 45 to 42 °C a minute from now, and the twin doesn’t predict any alarm.](images/screens_twin/forecast.png)

*A what-if: the outlet setpoint of the aftercooler goes from 45 to 42 °C a minute from now, and the twin doesn’t predict any alarm.*



#### Writing to the plant

The twin writes only the tags listed in its rules. Each rule has a minimum and a maximum (a value outside them is refused), a maximum rate (the twin ramps toward the value on the plant’s clock) and a deadband. A recommendation is typed in the **Write-back** tab as a tag and a value followed by **Recommend**, taken from the latest what-if with **Recommend the last what-if**, or left by the AI assistant. In the advisory mode, the default, a person selects each recommendation and either applies it with **Apply** or refuses it with **Turn down**. The armed mode applies them when they are due, within the rules; arming needs a password, of which the flowsheet keeps only a salted hash, and the armed state is never saved. **Stop writing** disarms the twin, ends every ramp and turns down what waits. Before every write, the twin checks that it is connected to a live source, that it follows the plant, that its RMS residual and its share of good data are within the limits you set, and that the tag’s quality is good.

A heartbeat tag tells the plant’s logic that the twin is alive: the twin writes a counter to it every few seconds, and the plant’s watchdog reacts when the counter stops. The OPC UA server of an Operator Training session, and so the virtual plant, has a Watchdog folder for this. Every write, refusal, hold, arming and disarming goes to the Writes list, to the log and to the journal of the session. The twin can also publish its values on an OPC UA server of its own, in the namespace `urn:dwsim:twin`: the plant and model value, the residual, the quality and the forecast of every tag, its health, its parameters and the state of the write-back, for a DCS or a historian to read.




![The Write-back tab: 47 °C applied with a ramp of 6 °C/min, and 60 °C refused by the rule.](images/screens_twin/writeback.png)

*The Write-back tab: 47 °C applied with a ramp of 6 °C/min, and 60 °C refused by the rule.*



#### Data reconciliation

The residuals compare each measurement with the model one tag at a time, so a growing residual doesn’t say whether the plant changed or the instrument did. Data reconciliation looks at all the measurements together. When the plant is steady, the twin averages its inputs and measured tags over the steady-state window and hands the averages to a second DWSIM without windows, where the model runs at steady state. The reconciliation then adjusts a few model values so that the model agrees with the averaged measurements, each one weighted by its sigma: the tracked parameters, the pressures of the feeds when **Adjust the feed pressures** is ticked, and the object properties listed under **Extra inputs to adjust**, each within its range. When a tag doesn’t have a sigma in the tag map, the twin uses its spread over the window, with at least 0.2 °C for a temperature and 1 % of the value for anything else. On the sample plant, a reconciliation takes 5 to 10 seconds, and the model that follows the plant keeps running while it works.

The twin checks all the time whether the plant is steady, over a window of the last 10 minutes of process time (the plant’s clock multiplied by the model speed). Each measured tag must stay within a spread and must not drift: a tag with a sigma is held to 8 sigmas of spread and 3 sigmas of drift, and a tag without one is held to 2 % and 1 % of its mean. A vessel level must also not move more mass than 1 % of the liquid that flows through the vessel over the window. The result is the second line of the connection status, for example `Plant steady since 03:45 (31 tags over 10 min)`. These limits are saved with the twin’s settings, in the `SteadyState` section of the file that **Export...** writes and **Import...** reads.

The **Reconciliation** tab runs the reconciliation every few minutes while the plant is steady (**Reconcile every**, 30 minutes by default) or on demand (**Reconcile now**), with the solver chosen in **Method**. **Measured tags** lists each measurement with its mean, its sigma, the reconciled value, the adjustment and the normalized residual, which is the adjustment divided by its own standard deviation. **Estimates** lists what the reconciliation adjusted, with its initial value, the estimate and its sigma. The sum of the squared normalized adjustments is compared with the chi-square limit at the confidence you set (95 % by default) for the redundancy of the measurements. When the sum is below the limit, the global test passes, and the measurements agree with the model within their sigmas. When it is above, at least one measurement is wrong or the model doesn’t describe part of the process, and the twin marks the tag with the largest normalized residual as the suspect, in this tab and in the **Live values** tab. The reconciliation doesn’t change the model that follows the plant: **Use the estimates in the mirror** copies its estimates of the tracked parameters into the twin, within their ranges.

In the virtual plant, a sensor bias made TT-101, the transmitter of the aftercooler’s temperature controller, read 3 °C high. Because TIC-101 held TT-101 at its setpoint of 45 °C, the gas left the aftercooler at 42 °C while the plant’s screens showed 45 °C. The reconciliation failed its global test with a sum of 176.57 against a limit of 18.31 for 10 degrees of freedom, and it named TT-101 as the suspect, with a normalized residual of 13.2 and a reconciled temperature of 42.56 °C. Once the bias was cleared, the test passed with 1.59.




![The Reconciliation tab with a transmitter that reads 3 °C high: the global test fails and TT-101 is the suspect.](images/screens_twin/reconciliation.png)

*The Reconciliation tab with a transmitter that reads 3 °C high: the global test fails and TT-101 is the suspect.*



#### Real-time optimization

Right after a reconciliation that passes the global test, the second DWSIM starts from the reconciled steady state and moves the decision tags to the best value of the objective within the constraints. The **Optimization** tab sets this up. **Optimize after each reconciliation** turns it on, and **Objective** chooses whether to minimize or maximize. Each objective term has a target, a name, the units its value is read in and a weight. A target is a tag of the map, a plant point such as `E-101.Duty`, or an object’s property id such as `E-101.PROP_CL_3`. Without an **Objective expression**, the objective is the weighted sum of the terms; with one, the terms enter the expression by name, in the expression language of the Spec block. Each constraint keeps a target between a minimum and a maximum, and **Keep the transmitters within their alarm limits** adds the low and high alarm limits of every transmitter as constraints.

A decision tag is a tag with a rule on the **Write-back** tab, and the rule’s minimum and maximum are the range the optimizer may use. For a controller’s setpoint, the optimizer moves what the controller holds in the model (the cooler’s duty for the aftercooler’s temperature setpoint), and a constraint keeps the controlled variable within the rule’s range. For any other input, such as a valve opening, the optimizer moves the input itself. **Decision tags at the optimum** gives the recommended value of each decision tag, and **Objective and constraints** gives each term and constraint at the reconciled point and at the optimum, with the constraints that stop the optimum marked as at their limit.

When the optimum improves the objective by at least the percentage you set (0.5 % by default), the twin puts it on the Write-back tab as recommendations from `optimization of HH:mm`, with a note that gives the gain; **Recommend the optimum** does the same by hand. A newer optimum replaces the recommendations of the older one that still wait. The recommendations follow the write-back as any other: in the advisory mode a person applies each one, and the twin ramps the plant to it within the rule. **Optimize now** runs a reconciliation and the optimization after it. The twin also records the optimum in the historian, in columns that start with `opt:`, and a twin that runs as a service writes it to its status file.

On the sample plant, the objective was to minimize the aftercooler’s duty, with the drum’s temperature at or below 48 °C and the temperature setpoint of the aftercooler as the decision tag, within a rule of 40 to 55 °C. The optimizer raised the setpoint from 45 to 48.89 °C, and the duty fell from 475.32 to 451.35 kW, 5.04 % less, in three iterations and about 3 seconds. The drum’s temperature, at 48 °C, was the constraint that stopped the setpoint. When an optimum of this kind was applied to the virtual plant, the plant’s duty settled at 443.67 kW against the 444.77 kW the optimizer had predicted.




![The Optimization tab: the aftercooler’s setpoint goes from 45 to 48.89 °C, and the drum’s temperature limit stops it.](images/screens_twin/optimization.png)

*The Optimization tab: the aftercooler’s setpoint goes from 45 to 48.89 °C, and the drum’s temperature limit stops it.*



#### Running as a service

The **Service** tab saves a launcher (a .cmd file on Windows, a .sh file on Linux and macOS) that runs the saved simulation as a twin without windows, under a supervisor that starts it again whenever it stops, after a delay that grows when the twin keeps failing. The service connects, follows the plant, records, forecasts and writes as the simulation’s settings say. Its folder holds a rotating log, the supervisor’s log, a status.json file that the service updates every five seconds, and the stop file: when a file named stop appears there, the service stops.

The service can serve read-only 3D screens for the control room and a field station, each on its own port and with its own password. The tab groups its settings in three boxes: **Running the service** (whether the service connects and follows the plant as soon as it starts, the log folder, the size and the number of log files, and the delay before a restart), **Screens of the control room** and **Field station**. Each of the last two has its own **Password...** button, and the text next to the button says whether a password is set. A screen is the DWSIM 3D window on another computer, started with `DWSIM3D.exe -- --view`: it shows the plant that the twin follows, with its labels, halos and trends, and it can look, select, open trends and fly around, but it can’t change anything. The link to the screens and to the field station can be encrypted with TLS, with a certificate that DWSIM makes for itself; a screen started with `--tls-cert=link.crt` also checks that certificate. A DWSIM on a desk can serve screens without the service, from the Screens row of the 3D window’s Settings panel.




![The Service tab.](images/screens_twin/service.png)

*The Service tab.*



#### The twin in the 3D window

DWSIM 3D (**CAD Tools \> 3D Designer/Viewer**) shows the plant that the twin follows. Besides the live gauges, the labels with the plant and model values and the halos, the window shows what the twin concludes, sends the field operator where a reading is needed, moves along the plant’s clock, and keeps the maintenance and the alarms in view. A banner of one line at the top of the window gives the source, the plant’s clock and how far the model is from the plant. The arrow at its right end opens the lines that say what the twin is doing, with the reconciliation and the optimum, and it turns red when the reconciliation suspects a transmitter.

**Diagnosis:** When the reconciliation fails its global test, the banner says so in red and names the suspect tag, and the suspect’s label and halo turn red in the plant. **Go to** takes the view to the instrument. When the reconciliation passes and the optimization finds better setpoints, the banner gives the gain and the label of each decision tag shows where it would go (for example `TIC-101.SP 45.0 to 48.9 C at the optimum`). The label of a constraint that holds the optimum back says that it is **at its limit**.

**Field rounds:** When the reconciliation suspects a transmitter, the twin proposes a round: the clipboard of the bottom bar turns orange, and its panel says which local gauge to read, at the same point as the suspect, and why. **Show me** takes the view to the gauge, where a beacon stands, and a dashed path leads to it from the field operator. When the operator presses **I’m going**, the twin marks the round as taken; the operator walks to the gauge, reads the dial, types the value and presses **Send**. If the plant is steady, the twin reconciles at once, and the reading enters the reconciliation as one more measurement with the sigma of a local gauge. The panel then gives the verdict: in the sample plant, with TT-101 reading 3 °C high, the local reading of 42.6 °C agrees with the reconciled value of 42.56 °C, and the twin says that TT-101 reads 2.4 °C high and should be recalibrated or replaced. The **Field readings** list under the measured tags of the Reconciliation tab, in both interfaces, shows each reading, who took it, and the reconciliation that used it. The reconciliation uses a reading for 30 minutes after it was taken; this time and the sigmas are in the `Field` section of the twin’s settings file.




![The round from the twin in the 3D window, with the verdict on TT-101.](images/screens_twin/twin3d_round.png)

*The round from the twin in the 3D window, with the verdict on TT-101.*



**Time bar:** The time bar, beside the bottom bar, moves the view along the plant’s clock. To the left of now, the labels show the values the plant and the model had at that moment, from the mirror’s memory or from the historian, and the banner says which moment is shown. To the right, the labels show the latest forecast as a ghost: each value that will move by more than 1 % is drawn in purple with its future value and the present one. **What-if** shows the end of the latest what-if the same way, and **Optimum** shows the optimum of the latest optimization, with the constraints that limit it. **Now** goes back to the live plant.




![The forecast as a ghost: the drum’s temperature 20 minutes ahead.](images/screens_twin/twin3d_time_ahead.png)

*The forecast as a ghost: the drum’s temperature 20 minutes ahead.*



**Maintenance notes:** For each tracked parameter, the twin draws a straight line through its health (percent of nominal) over the last days in the historian, and works out when the line crosses the cleaning limit, 70 % of nominal by default. When the limit is near, the equipment gets a work order hanging over it in the plant, with the rate, the date and a small curve of its health. **Maintenance notes** in the banner (**Work orders** when there are any) lists every parameter with the work orders first, and a click flies to the equipment. When the historian doesn’t hold enough history yet, the note says so. The maintenance crew of the 3D window takes a work order from the twin before the random jobs.




![A work order from the twin on the aftercooler.](images/screens_twin/twin3d_maint.png)

*A work order from the twin on the aftercooler.*



**Alarms:** When a very high or very low alarm comes in, the banner flashes, the newest such alarm stays in the banner, and, with **Follow HH/LL alarms** ticked, the view flies to the instrument and selects it. The option is on by default on the read-only screens of the control room and off in the window of the flowsheet. The alarms that were already active when the window opened don’t move the view.

**Live flare:** When the flowsheet has a pipe network with a Flare Tip, the twin draws the flame of the tip that burns the most as the network’s last solve left it, with its radiation, and draws it again when the heat release changes by more than 10 %, at most every 30 seconds. Below 0.5 MW, the tip burns only the purge gas and the window doesn’t draw a flame. The banner gives the heat release and the most exposed target with its radiation.




![The live flare of the sample flare network.](images/screens_twin/twin3d_flare.png)

*The live flare of the sample flare network.*



A screen of the control room can start at one piece of equipment with `DWSIM3D.exe -- --view --focus=E-101`: the view frames that object as soon as the scene arrives, which suits a screen next to the equipment or a link from a work order.

#### Exercises from the plant’s history

While the model follows the plant, the twin keeps a copy of the model every 15 minutes of plant time, in the `snapshots` folder of the historian, for 7 days. **Training exercise...** on the History tab turns the period shown into an exercise of the Operator Training: it takes the copy right before the period, puts the controllers back in the modes they had in the plant, and adds a scenario that starts from that state. The scenario plays back the plant’s inputs (feeds, valves and the other input tags) and the tracked parameters as they were recorded, so the hidden fault develops in the exercise as it did in the plant, and the alarms of the period become objectives to avoid. The setpoints, the modes and the outputs of the controllers stay with the trainee: the changes the operators made in the plant go into the scenario’s expected response instead, and the description, which the instructor reads, names the hidden fault. A second DWSIM without windows builds the file, as for the forecast.

When the period starts before the first copy, the exercise starts at the first copy. The settings of the copies are in the `Training` section of the twin’s settings file (**Export...** and **Import...** on the first tab): `SnapshotMinutes`, `RetentionDays` and `Enabled`.

In the sample plant, the aftercooler’s duty fell to 68 % of nominal in the virtual plant. The twin made an exercise of 19 minutes that starts from a copy taken 2 minutes before the fault, and, because the plant didn’t go into any alarm in that period, the scenario doesn’t have objectives to avoid. When the exercise ran without anyone touching the controllers, its temperatures came within 3.2 % (RMS) of the plant’s record, and the flows, levels and pressures within 2.5 %.

#### The AI assistant and the twin

The AI assistant reads the twin while it runs. It lists the largest residuals and the data quality, explains the equipment health, reads the history, runs forecasts and what-ifs, reconciles the plant data and names the instrument to check when the global test fails, reads the latest optimum, reads the values at a moment of the past or of the forecast, lists the maintenance notes, and makes a training exercise from a stretch of the history. When the write-back rules allow a tag, it leaves a recommendation with its reason for a person to apply, or puts the optimum on the Write-back tab. It never trusts a server certificate, arms the write-back or applies a write.

