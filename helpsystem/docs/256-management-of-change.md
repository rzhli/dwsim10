# Management of Change

#### Overview {#overview-75}

A plant changes after its hazard studies: a set point goes up, an alarm moves, a valve is replaced, a compound comes in. OSHA 29 CFR 1910.119(l) \[1\] and the CCPS guidelines \[2, 3\] ask the company to review each change before it goes into service, and to train the operators and check the plant before the start-up (the pre-startup safety review of 1910.119(i)). The review needs to know what the change touches.

The management of change (MOC) of DWSIM compares the open flowsheet, which is the plant after the change, with the plant before it. It weighs each operating condition against its limits, and finds what the change reaches in the HAZOP study (Section [§](254-hazop-study.md#sec:hazop)), the PrHA, the LOPA study (Section [§](255-lopa-study.md#sec:lopa)) and the operator training. It runs the reached causes again on the new plant, and it keeps the record of the change up to its closing. Whatever the AI assistant proposes waits for the team.

The management of change is part of DWSIM Patreon, level 2 (Premium), in the Classic interface and in the cross-platform interface. Once the subscription is active, the **Process Safety** menu has the **Management of Change** entry. The window has the tabs **Baselines**, **Changes**, **Comparison**, **Impact**, **Requantification**, **Documents** and **Record**, in the order of the work, and the buttons **New change**, **Delete**, **Save** and **Export report...** on top. The **Hints** button, next to them, shows and hides the hints panel at the right of the tabs. The window opens on the Baselines tab while the flowsheet doesn’t have a change, and on the Changes tab once it has one. The grey line at the foot of the window says where the selected change stands: whether it was compared, the impact lines and the documents still pending, and the points of the record still open. The labels of the window are in English, and each change has its own language (English or Portuguese) for the report and for DWSIM’s answers. The changes and the baselines are kept inside the simulation file.

#### Baselines

A baseline is a copy of the flowsheet kept inside the simulation file: the objects and their connections, the compounds, the property packages, the reactions, and the interlocks and scenarios of the operator training. The studies stay out of it, because the numbers in the studies are already the plant before the change. The team takes a baseline on the Baselines tab when the flowsheet is the plant it studied, and ticks the studies the baseline is the plant of. In the example of this section, the two-stage separation plant of the HAZOP and LOPA sections, the baseline keeps 31 objects in 137 kB. When a change is closed, a new baseline of the plant after the change becomes the latest one.

#### Changes and the plant before them

**New change** numbers the change (MOC-001, MOC-002, ...) and compares it with the latest baseline. The Changes tab holds the title, the description, who asks for the change, its type (permanent, temporary, emergency or replacement in kind), the date by which a temporary change goes away, the status (draft, screening, review, approved, implemented, closed) and the language. Instead of a baseline, the plant before the change can be another simulation file, which DWSIM reads as XML without opening it. The open flowsheet is always the plant after the change.



<a id="fig:moc_changes"></a>
![The Changes tab with the change of the example, MOC-001, in English, and the same change in Portuguese, MOC-002.](images/screens_moc/moc_01_changes.png)

*Figure 1: The Changes tab with the change of the example, MOC-001, in English, and the same change in Portuguese, MOC-002.*



In the example, operations wants to send more gas to the fuel gas header, so it asks to raise the set point of PIC-200, which holds the pressure of V-200, from 8 to 9 bar. The change also raises the H alarm of PIT-200 from 10.5 to 11 bar, so that it doesn’t sound in normal operation. The HH alarm at 12 bar and the V-200 high pressure trip stay as they are.

#### The comparison

The Comparison tab rebuilds the objects of the plant before the change from their XML, with the types of the open flowsheet, so both plants read their values through the same properties, names and units. Table [1](#tab:moc_kinds) lists what the comparison looks at.



<a id="tab:moc_kinds"></a>



| **Kind** | **What it compares** |
|:---|:---|
| Objects | Added, removed and renamed objects; the connections, by object id |
| Inputs | The writable properties of the unit operations and of the feed streams; the set point, gains, mode and output range of the controllers; the set pressure and orifice of the relief valves |
| Alarms | The H, HH, L and LL alarms of the instruments and the variable they measure |
| Interlocks | The interlocks of the operator training, field by field |
| Models | Compounds, property packages and reactions |
| Operating conditions | Weighed against their limits |

Table 1: What the comparison looks at.



An operating condition counts when a limit watches it and the change crosses the limit, or takes away more than 25 % of the margin to it. The limits are the alarms of the instruments, the set pressure of a relief valve against the pressure of its inlet, and the design limits of the HAZOP studies against the highest pressure and temperature of the streams of the equipment. The condition before the change is weighed against the limit before, and the condition after against the limit after, so a relief valve set that comes down shows even when the pressure stays. A stream that no limit watches counts when its pressure moves by more than 5 %, its temperature by more than 10 K, its mass flow by more than 10 % or a mole fraction by more than 0.02. Each difference is *past a limit*, needs *attention* (a margin that shrank, a safeguard that changed), or has *changed*. In the example the comparison finds the two edits, which both need attention.



<a id="fig:moc_comparison"></a>
![The comparison of MOC-001: the H alarm of PIT-200 and the set point of PIC-200.](images/screens_moc/moc_03_comparison.png)

*Figure 2: The comparison of MOC-001: the H alarm of PIT-200 and the set point of PIC-200.*



#### What the change reaches

The Impact tab lists the parts of the studies, of the operator training or of a screening that the change reaches, each with its reason. A HAZOP node is reached when one of its objects changed, a cause when its object or one of its safeguards changed, and a deviation when a condition of the node moved towards a limit in its direction. The PrHA lists the leaks of each line or equipment item whose inventory or conditions changed. The LOPA lists the scenarios whose objects or layers changed, and the SIFs whose interlock, sensors or final elements changed. The training lists the operators of the changed alarms, interlocks and controllers, and the OTS scenarios that use the changed objects. A change of an alarm reaches only what depends on that alarm level: an alarm safeguard that lists the level, and an interlock or a SIF that reads it. When the flowsheet doesn’t have a study, a screening on the model takes their place, and it recommends a HAZOP study when it finds something serious.

The team marks each item revalidated or not applicable, with a note, and a new comparison keeps the answers. The **Study** and **Status** lists on top show the lines of one study or the ones still pending, and the buttons next to **Mark the selected lines** answer several selected lines at once. In the example the change reaches 20 items: node 3 V-200 and six of its causes in each HAZOP study, scenario 6 (PV-200 fails closed) in each LOPA study through its PIT-200 alarm layer, and four training items.



<a id="fig:moc_impact"></a>
![The impact of MOC-001.](images/screens_moc/moc_04_impact.png)

*Figure 3: The impact of MOC-001.*



#### The numbers before and after

The Requantification tab runs again, on the open flowsheet, the steady quantification and, when asked, the dynamic runs of the reached HAZOP causes, and it checks again the layers of the LOPA scenarios that follow them. It works on copies of the studies, so the studies keep the numbers the team approved, and those are the numbers before the change. A HAZOP study starts its dynamic runs from a stored state, which would undo the change. The runs therefore start from a temporary copy of the state with the fields the change altered on top, and DWSIM removes the copy after the runs. Table [2](#tab:moc_example) gives the numbers of the example for the cause in which PV-200 fails closed.



<a id="tab:moc_example"></a>



| **Number**                        | **Before** | **After** |
|:----------------------------------|:-----------|:----------|
| First alarm (H of PIT-200)        | 02:15      | 02:25     |
| Limit (HH and the trip at 12 bar) | 03:00      | 02:55     |
| Process safety time               | 00:45      | 00:30     |
| V-200 high pressure trip          | 03:05      | 03:00     |

Table 2: PV-200 fails closed, before and after MOC-001 (dynamic run, fault at 01:00).



With V-200 at 9 bar, the H alarm comes later and the limit sooner, so the operator gets 30 s instead of 45 s. The trip still acts before the HH limit is passed, so the check of the SIF in the LOPA study still passes. A limit that comes later is read as changed, not as better, because the change may have moved the alarm or the trip that sets the limit.



<a id="fig:moc_before_after"></a>
![The Requantification tab of MOC-001: 12 causes, 8 dynamic runs and 2 LOPA scenarios.](images/screens_moc/moc_05_before_after.png)

*Figure 4: The Requantification tab of MOC-001: 12 causes, 8 dynamic runs and 2 LOPA scenarios.*



#### The documents

The Documents tab lists the documents that the change asks the team to revise, each one with its reason. DWSIM builds the list from three sources:

- **The differences:** if an object is added, removed or connected differently, the list takes the process flow diagram, the P&ID, the line, equipment or instrument list, the isometrics, the plot plan or the control system configuration, and the data sheet of a new piece of equipment. A changed alarm asks for the alarm and set point list, a changed interlock for the cause and effect matrix, the set pressure or the orifice of a relief valve for the relief device calculations and data sheets, a stream condition for the heat and material balance, and an input of a piece of equipment for its data sheet.

- **The studies:** the report of each HAZOP, PrHA and LOPA study with items on the Impact tab, and the operator training material when the change reaches training scenarios.

- **The screening:** the documents of each question of the questionnaire answered Yes, such as the safety data sheets for a new compound, the safety requirements specification for a SIF, and the procedures.

On each line the team writes the number of the document, the revision that carries the change, the owner and a note, and sets the status to Pending, Revised or Not applicable. **Revised**, **Not applicable** and **Pending** mark all the selected lines, and the **Status** list filters the table. **Add document** adds a document that only the team knows about, and **Remove document** takes it away. If a line that DWSIM listed doesn’t need a revision, mark it Not applicable with a note. The list follows the change while it is open: when the team compares again or answers the screening, the lines keep their answers, new lines come in and a line whose reason is gone leaves. Once the change is closed, the list stays as it was.

**Write drafts...** writes, from the open flowsheet, the documents that DWSIM can generate, into a folder that you choose. If more than one line is selected, it writes those lines; otherwise it writes every line it can. The Draft column says what DWSIM can write for each line and, once it wrote them, the files and the date. The drafts are:

- the PFD with the stream table, the P&ID with the changed and the added objects marked, the data sheet of an item, the plot plan and the piping isometrics, all drawn by CADCraft (if CADCraft isn’t installed, the PFD is the picture of the flowsheet with the change marked);

- the heat and material balance of the report generator, in PDF and Excel;

- the equipment list, the instrument list, the alarm and set point list and the cause and effect matrix, as Excel workbooks written from the model, in which the rows of the objects that the change touched are filled and say what changed;

- the line list, as a CSV file;

- the draft safety requirements specification of each SIF of the LOPA study, as an Excel workbook;

- the report of each HAZOP and LOPA study, and the inventory workbook of a PrHA.

DWSIM doesn’t have a generator for the control system configuration, the relief device calculations, the safety data sheets, the training material, the procedures and the emergency plan, or for the documents that the team added. A draft is the starting point of the revision, so the status of the line stays with the team.



<a id="fig:moc_documents"></a>
![The Documents tab of MOC-001: eight documents from DWSIM and one that the team added.](images/screens_moc/moc_07_documents.png)

*Figure 5: The Documents tab of MOC-001: eight documents from DWSIM and one that the team added.*



#### The record and the closing

The Record tab holds the screening (twelve questions, which DWSIM answers from the comparison and the impact where it can, and the team answers or changes), the actions, the approvals, and the pre-startup safety review (eight points). A line over these parts lists what still stands between the change and its closing, including the documents that are still pending. **Close the change...** closes it, with the points that were still open written into the closing note. Each HAZOP, PrHA and LOPA study the change reached gets a revision with the number of the change and its items, which the reports of those studies show. A new baseline of the plant after the change becomes the latest one.



<a id="fig:moc_record"></a>
![The screening of MOC-001, with DWSIM’s and the team’s answers.](images/screens_moc/moc_06_record.png)

*Figure 6: The screening of MOC-001, with DWSIM’s and the team’s answers.*



The screening and the pre-startup review ask the questions of a questionnaire, and the line over the screening table names it. A company that has its own management of change questionnaire can load it in place of DWSIM’s. **Export questionnaire...** writes the current questionnaire to a JSON file, which is the starting point for the company’s own, and **Import questionnaire...** loads a file. The file has a `Name`, a `Screening` list and a `Pssr` list. Each question has a `Key`, its `Text` in English and its `TextPt` in Portuguese, a `Rule` and a `Documents` list. The rule is the key of the DWSIM question whose automatic answer the question takes (`chemistry`, `limits`, `safeguards`, `equipment`, `studies`, `sif`, `training`, `documents`, `temporary`, `people` or `newstudy` in the screening); if it is empty, only the team answers. The `Documents` list holds what goes to the Documents tab when the answer is Yes: a kind that DWSIM knows (`pfd`, `pid`, `balance`, `equipment`, `lines`, `instruments`, `alarms`, `cause-effect`, `control`, `relief`, `layout`, `isometrics`, `sds`, `srs`, `training`, `procedures`, `emergency`) or the name of a document of the company. The current change takes the imported questionnaire while it is open, and so do the new changes of the flowsheet; the answers to the questions that keep their key stay. Each change keeps its own copy, so a questionnaire loaded later doesn’t rewrite the record of a closed change. **Use DWSIM’s** goes back to DWSIM’s questionnaire.

#### Marks, report and the AI assistant

**Mark on the flowsheet and in 3D** puts a halo on the changed (orange) and the added (green) objects of the flowsheet, and highlights and labels them in the 3D window. **Export report...**, on top of the window, writes the report in Word and PDF, the workbook and the P&ID with the change marked. The report has a section with the documents and names the questionnaire of the screening. On the P&ID, the marked lines, equipment and instruments take the colour of their mark. The Hints panel lists the findings of DWSIM’s checks on the change: a missing comparison, a condition past a limit, a relief valve or an interlock with pending items, numbers for the worse without an action, a SIL target that rose, a temporary change past its date, training pending once the change is approved, documents pending once the change is implemented, and a change in service without its pre-startup review. The AI assistant reads the change through its tools, writes hints, and can leave one proposal (a description, screening answers and actions), which enters the change only when the team accepts it. Only the team approves, implements or closes a change, answers the impact items, marks the documents and signs the approvals. **Document form...** chooses the form of the report, Petrobras N-381 or ISO 7200, and fills in its fields (section [Document forms](247-drawings-with-cadcraft.md#sec:document_forms)).

The changes also go to the simulation report. When the flowsheet has a change and the subscription is Premium, the Report window of the Results menu offers the section **Management of Change**, in which you tick the changes that the report brings. The section is written with the other sections of the report, as PDF, Word, Excel or HTML.

#### Limitations

- The comparison reads what the flowsheet holds. A change outside the model, such as a new procedure, a new material of construction or a change of staffing, needs the team’s answers in the screening.

- The steady model takes the conditions of the open flowsheet as they are. If the change moves the operating point, the flowsheet has to be solved at the new point before the comparison.

- The requantification runs the causes the change reaches. A cause that the change affects through another path, which the links of the study don’t show, needs the team’s review or a requantification of the whole study in the HAZOP window.

- DWSIM keeps names and dates as the approvals; it doesn’t have users, signatures or notifications. A company that needs them keeps the change in its workflow system as well and attaches the report.

#### References

OSHA 29 CFR 1910.119, Process Safety Management of Highly Hazardous Chemicals, paragraphs (i) Pre-startup safety review and (l) Management of change, U.S. Department of Labor.

Center for Chemical Process Safety, Guidelines for the Management of Change for Process Safety, Wiley/AIChE, Hoboken, 2008.

Center for Chemical Process Safety, Guidelines for Risk Based Process Safety, Wiley/AIChE, Hoboken, 2007.

