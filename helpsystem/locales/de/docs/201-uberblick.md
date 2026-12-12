# Überblick

Die Abwasserwerkzeuge bilden kommunale und industrielle Kläranlagen ab: die Charakterisierung des Zulaufs, das Belebtschlammverfahren mit Stickstoff- und Phosphorentfernung, die Klärbecken, die Schlammlinie mit dem anaeroben Faulbehälter, die UASB-Reaktoren und ihre Nachbehandlung, die die meisten brasilianischen Kläranlagen verwenden, die physikalisch-chemische Vorbehandlung industrieller Abwässer sowie die Nachreinigung und Desinfektion des Ablaufs. Sie sind Teil der Patreon-Edition für Premium-Mitglieder, in der klassischen und in der plattformübergreifenden Oberfläche:

- dreiundsechzig **Abwasserkomponenten**: die Fraktionen der IWA-Modelle, die Stickstoffspezies des N2O-Modells und die Ionen und Feststoffe der anlagenweiten Physikochemie;

- das Hilfsprogramm **Abwasserstromanalyse** (*Wastewater Stream Analysis*);

- dreißig Grundoperationen: **Abwasserzulauf** (*Wastewater Influent*), **Belebtschlamm-Bioreaktor** (*Activated Sludge Bioreactor*), **Nachklärbecken** (*Secondary Clarifier*), **Vorklärbecken** (*Primary Clarifier*), **Schlammeindicker** (*Sludge Thickener*), **Schlammentwässerung** (*Sludge Dewatering*), **Schlammfaulung (ADM1)** (*Sludge Digester (ADM1)*), **UASB-Reaktor** (*UASB Reactor*), **Tropfkörper** (*Trickling Filter*), **Abwasserteich** (*Stabilization Pond*), **API-Öl-Wasser-Abscheider** (*API Oil-Water Separator*), **Druckentspannungsflotation** (*Dissolved Air Flotation*), **Chemikaliendosierung** (*Chemical Dosing*), **pH-Neutralisation** (*pH Neutralization*), **Ausgleichsbecken** (*Equalization Tank*), **Tertiärfilter** (*Tertiary Filter*), **Chlorkontakt** (*Chlorine Contact*), **UV-Desinfektion** (*UV Disinfection*), **Schwebebett-Biofilmreaktor** (*Moving Bed Biofilm Reactor*), **Membranbelüfteter Biofilmreaktor** (*Membrane Aerated Biofilm Reactor*), **SBR-Reaktor** (*Sequencing Batch Reactor*), **Deammonifikationsreaktor** (*Deammonification Reactor*), **Fällungsreaktor** (*Chemical Precipitation Reactor*), **Abwassersensor** (*Wastewater Sensor*), **Ablaufqualitätsmonitor** (*Effluent Quality Monitor*), **Biogasspeicher** (*Biogas Holder*), **Biogas-BHKW** (*Biogas CHP Engine*), **Biogaskessel** (*Biogas Boiler*), **Biogasfackel** (*Biogas Flare*) und die **Belebtschlamm-Auslegung** (*Activated Sludge Designer*);

- das Hilfsprogramm **Unsicherheit und Kalibrierung** (*Uncertainty and Calibration*);

- die Abwasserzeilen der techno-ökonomischen Analyse (*Techno-Economic Analysis*) und der Ökobilanz (*Life Cycle Assessment*);

- siebzehn Kläranlagen in der Fallbibliothek (*Case Library*) und vier Verfahren im Simulationsassistenten.

Die Blöcke befinden sich in der Palette unter *Wasser und Elektrolyte* (*Water and Electrolytes*) und *Bioprozesse* (*Bioprocess*). Jeder Block läuft auch im dynamischen Modus von DWSIM (Abschnitt [§](214-dynamischer-modus.md#sec:ww-dynamic)).

#### Komponenten und Ströme

Die Abwasserkomponenten befinden sich im Ordner der zusätzlichen Komponenten mit dem Tag *Wastewater*. Jede ist eine Fraktion der IWA-Belebtschlammmodelle (ASM1, ASM2d), der BSM2-Schnittstellen des Faulbehälters oder der Desinfektion, und ihre Masse folgt der Bezugsgröße, die ein Labor angibt, sodass ein Strom direkt in mg/L abgelesen werden kann:







| Fraktionen | Bezugsgröße | Art |
|:---|:---|:---|
| Lösliche inerte Stoffe, fermentierbares Substrat, flüchtige Fettsäuren | g CSB | Gelöste |
| Partikuläre inerte Stoffe, langsam abbaubares Substrat, Heterotrophe, Autotrophe, phosphorspeichernde Organismen, PHA, Zerfallsprodukte | g CSB | immer fest |
| Ammonium, Nitrat, gelöstes $\ce{N2}$, lösliches und partikuläres organisches N | g N | Gelöste oder fest |
| Orthophosphat, Polyphosphat | g P | gelöst, fest |
| Alkalinität | g $\ce{HCO3-}$ | Gelöstes |
| Anorganischer Kohlenstoff | g C | Gelöstes |
| Gelöster Sauerstoff, gelöstes Methan | g $\ce{O2}$, g CSB | Gelöste |
| Sulfat, Sulfid | g S | Gelöste |
| Metallhydroxid und Metallphosphat (ASM2d), anorganische Feststoffe | physikalische Masse | immer fest |
| Fäkalcoliforme | $10^{12}$ Organismen je g | Gelöstes |
| Nitrit, gelöstes NO und $\ce{N2O}$, Hydroxylamin | g N | Gelöste |
| Ammoniak- und Nitritoxidierer, Anammox-Bakterien | g CSB | immer fest |
| Calcium, Magnesium, Kalium, Natrium, Chlorid, Eisen, Aluminium | g des Elements | Gelöste |
| Dreizehn Mineralien, wasserhaltige Eisen(III)-oxide, elementarer Schwefel | g Mineral, g Fe, g S | immer fest |



Die Gelösten haben einen verschwindenden Dampfdruck, daher bleiben sie im Wasser. Die Fälle verwenden NRTL oder das Raoultsche Gesetz für das Wasser und die Gase: Peng-Robinson würde der Wärme eines Stroms über seine Flüssigkeitsenthalpie etwa 1.6 % hinzufügen. Die Blöcke lesen die Konzentration einer Fraktion als ihren Massenstrom geteilt durch den Volumenstrom des Stroms, $C = \dot m/Q$.

#### Abwasserstromanalyse (*Wastewater Stream Analysis*)

*Hilfsprogramme \> Abwasser-Werkzeuge \> Abwasserstromanalyse* (*Utilities \> Wastewater Tools \> Wastewater Stream Analysis*) gibt die Größen einer Kläranlage für jeden Strom an: CSB und gelösten CSB, BSB$_5$ (nach den BSM-Formeln für den Zulauf und den Ablauf oder als Anteil des abbaubaren CSB), TKN, Gesamtstickstoff, Ammoniak und Nitrat, Gesamtphosphor und Phosphat, TSS und VSS, die Alkalinität in mg $\ce{CaCO3}$/L, den Carbonat-pH-Wert und die Fäkalcoliformen. Sie prüft den Strom gegen die Artikel 16 und 21 von CONAMA 430/2011 und gegen die BSM1-Ablaufgrenzwerte.

