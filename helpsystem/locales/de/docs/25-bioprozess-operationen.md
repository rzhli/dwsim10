# Bioprozess-Operationen

Dieser Abschnitt fasst die bioprozessorientierten Grundoperationen zusammen, die DWSIM zur Unterstützung von Bioraffinerie-, Fermentations- und Biologika-Workflows hinzugefügt wurden. Gemeinsam ermöglichen sie die durchgängige Modellierung dreier repräsentativer Prozessketten: (i) Ethanol der zweiten Generation / nachhaltiger Flugkraftstoff (Vorbehandlung → Enzymatische Hydrolyse (*Enzymatic Hydrolysis*) → Fermentation → Zentrifuge → UF/DF → Destillation); (ii) Herstellung rekombinanter Proteine und Enzyme (Fermentation → Zentrifuge → Lyse → UF/DF → Chromatographie → Kristallisation); und (iii) erneuerbares Erdgas (Anaerober Faulbehälter (*Anaerobic Digester*) → Biogasaufbereitung (*Biogas Upgrader*)). Die reaktiven Einheiten teilen ein gemeinsames Wärmebilanzmodell (*Thermal Balance*) (isotherm / adiabat / vorgegebene Austrittstemperatur) und geben die Netto-Wärmeleistung an den angeschlossenen Energiestrom Wärmeleistung (*Heat Duty*) ab.

#### Biomassevorbehandlung

###### Überblick {#überblick-25-.unnumbered}

Der Block Vorbehandlung wandelt eine lignocellulosehaltige Aufschlämmung (Cellulose + Hemicellulose + Lignin) in eine vorbehandelte Aufschlämmung um, die sich für die nachgeschaltete enzymatische Hydrolyse oder die direkte Fermentation eignet. Über den Parameter **Technologie (*Technology*)** können vier Technologien gewählt werden: Verdünnte Säure (*Dilute Acid*), Dampfexplosion (*Steam Explosion*), alkalisch und Organosolv. Die Auswahl lädt einen typischen Satz von Umsatzanteilen vor, den der Benutzer überschreiben kann.

###### Reaktionen und Stöchiometrie {#reaktionen-und-stöchiometrie-.unnumbered}

- **Cellulose → Glucose** (Hydrolyse): $(C_{6}H_{10}O_{5})_{n}+n\,H_{2}O\rightarrow n\,C_{6}H_{12}O_{6}$ , 1.111 g Glucose pro g verbrauchter Cellulose.

- **Glucose → HMF** (Dehydratisierung): C $_{6}$ H $_{12}$ O $_{6}\rightarrow$ C $_{6}$ H $_{6}$ O $_{3}+3\,H_{2}O$ , ein Furan-Inhibitor.

- **Hemicellulose → Xylose**: $(C_{5}H_{8}O_{4})_{n}+n\,H_{2}O\rightarrow n\,C_{5}H_{10}O_{5}$ , 1.136 g Xylose pro g Xylan.

- **Xylose → Furfural**: C $_{5}$ H $_{10}$ O $_{5}\rightarrow$ C $_{5}$ H $_{4}$ O $_{2}+3\,H_{2}O$ .

- **Freisetzung von Essigsäure (*Acetic Acid*)**: proportional zur verbrauchten Hemicellulose über den Parameter Essigsäureausbeute bezogen auf Hemicellulose (Standard 0.12 g/g).

- **Löslichmachung von Lignin**: Ein vom Benutzer festgelegter Anteil des Lignins wird in die Pseudokomponente Soluble Lignin umgewandelt.

###### Anschlüsse {#anschlüsse-10-.unnumbered}

- **Biomasseaufschlämmung (Eintritt)**: in Wasser suspendierte Lignocellulose.

- **Vorbehandelte Aufschlämmung (Austritt)**: Zucker, Inhibitoren, Restfeststoffe und lösliches Lignin.

###### Eingabeparameter {#eingabeparameter-14-.unnumbered}

- **Allgemein (*General*)**: Technologie, Schweregrad log R $_{0}$ , Verweilzeit (*Residence Time*), Feststoffbeladung, optional Austrittstemperatur (*Outlet Temperature*).

- **Komponentenrollen**: Cellulose, Hemicellulose, Lignin, Glucose, Xylose, HMF, Furfural, Essigsäure, Wasser, Soluble Lignin.

- **Umsatzanteile** (0–1): Cellulose → Glucose, Glucose → HMF, Hemicellulose → Xylose, Xylose → Furfural, Ligninlösung (*Lignin Solubilization*), Essigsäureausbeute bezogen auf Hemicellulose.

###### Ergebnisse {#ergebnisse-8-.unnumbered}

- Massenströme (kg/s) der verbrauchten Cellulose und Hemicellulose, des gelösten Lignins sowie der erzeugten Glucose, Xylose, HMF, Furfural und Essigsäure.

###### Praktische Hinweise {#praktische-hinweise-3-.unnumbered}

- Die Umsatzanteile der Vorbehandlung sind an die gewählte Technologie gekoppelt. Die Voreinstellungen Alkalisch und Organosolv begünstigen die Ligninentfernung gegenüber der Zuckerfreisetzung, während Verdünnte Säure die Xylose-Ausbeute maximiert (auf Kosten von mehr Furfural).

- Eine niedrige HMF- und Furfural-Ausbeute ist erwünscht, weil diese Inhibitoren das mikrobielle Wachstum in den nachgeschalteten Schritten unterdrücken. Sie werden explizit ausgewiesen, damit das Fermentermodell sie berücksichtigen kann (z. B. über einen kinetischen Ausdruck als UserScript im Bioreaktor).

#### Bioreaktor

###### Überblick {#überblick-26-.unnumbered}

Der Bioreaktor bildet ein mikrobielles Kultursystem ab, in dem Biomasse (Zellen) auf einem limitierenden Substrat wächst und optional ein oder mehrere Stoffwechselprodukte bildet. Anders als die oben beschriebenen chemischen Reaktoren stützt sich der Bioreaktor nicht auf die Reaktionen, die in der Reaktionsverwaltung (*Reactions Manager*) des Fließbildes definiert sind. Stattdessen verwendet er kinetische Ausdrücke der Monod-Familie zusammen mit vom Benutzer gewählten Komponentenrollen (Biomasse, Substrat, Produkt, O $_{2}$ , CO $_{2}$ , N-Quelle, Wasser), um Zellwachstum, Substratverbrauch, Produktbildung und, bei aeroben Kulturen, Sauerstoffaufnahme und Kohlendioxidfreisetzung zu berechnen.

Der Bioreaktor unterstützt drei Betriebsmodi:

- **Kontinuierlich (*Continuous*)**: stationärer Chemostat mit konstanten Zulauf- und Brühe-Austrittsströmen.

- **Batch**: bildet einen diskontinuierlichen Batch-Reaktor als zyklusgemittelten stationären Zustand für das umgebende Fließbild ab. Die mikrobiellen Bilanzen werden ausgehend von den Eintrittskonzentrationen von Substrat und Biomasse über die vom Benutzer vorgegebene *Chargendauer* (*Batch Duration*) $t_{b}$ integriert; die Endkonzentrationen $S(t_{b}),\,X(t_{b}),\,P(t_{b})$ werden in den Brühe-Austritt geschrieben, und der vom Fließbild gesehene äquivalente Volumenstrom ist $Q_{eff}=V/t_{b}$ (eine Charge mit dem Volumen V, die alle $t_{b}$ Sekunden verarbeitet wird). Die Massenströme des Eintrittsstroms werden mit $Q_{eff}/Q_{in}$ skaliert, sodass der zyklusgemittelte Eintritt $Q_{eff}$ entspricht. Eine Warnung wird ausgegeben, wenn $Q_{in}$ des vorgelagerten Stroms um mehr als 5% von $V/t_{b}$ abweicht.

- **Fed-Batch**: im vereinfachten Modell dieselbe zyklusgemittelte stationäre Darstellung wie Batch: Der Reaktor erhält kontinuierlich Substrat, füllt sich über $t_{b}$ bis zum Arbeitsvolumen $V$ und wird am Ende entleert. Der vom Fließbild gesehene äquivalente Strom ist wieder $Q_{eff}=V/t_{b}$ . Eine strenge Behandlung der Volumenzunahme (mit sich verdünnenden Konzentrationen) ist noch nicht implementiert.

###### Kinetische Modelle {#kinetische-modelle-.unnumbered}

Die spezifische Wachstumsrate $\mu$ (1/h) kann durch einen der folgenden Ausdrücke beschrieben werden:

- **Monod**: $\mu=\mu_{max}\,S/(K_{s}+S)$ .

- **Contois**: $\mu=\mu_{max}\,S/(K_{s}\,X+S)$ , wobei die Sättigungskonstante mit der Biomassekonzentration skaliert; nützlich für dichte Kulturen.

- **Moser**: $\mu=\mu_{max}\,S^{n}/(K_{s}+S^{n})$ , eine Verallgemeinerung von Monod mit dem Exponenten $n$ .

- **Haldane**: $\mu=\mu_{max}\,S/(K_{s}+S+S^{2}/K_{i})$ , die über $K_{i}$ eine Substrathemmung enthält.

- **Benutzerskript (*User Script*)**: Ein IronPython-Skript wird in jedem Integrationsschritt ausgewertet. Das Skript erhält die aktuellen Werte $X$ , $S$ , $P$ , $T$ , $p$ und muss die spezifische Wachstumsrate $\mu$ (1/s) zurückgeben. Das ermöglicht beliebige Modelle (Luedeking–Piret, Andrews, Limitierung durch mehrere Substrate usw.). Im Gültigkeitsbereich des Skripts stehen die folgenden Python-Variablen zur Verfügung:

- `S`: Substratkonzentration (g/L)

- `X`: Biomassekonzentration (g/L)

- `Px`: Produktkonzentration (g/L)

- `T`: Temperatur (K)

- `P`: Druck (Pa)

- `mu_max`: maximale spezifische Wachstumsrate (1/s)

- `Ks`: Sättigungskonstante (g/L)

- `Ki`: Hemmkonstante (g/L)

- `reactor`: Verweis auf das Bioreaktor-Objekt

- `Flowsheet`: Verweis auf das Fließbild-Objekt

Das Skript muss die Variable `mu` auf die berechnete spezifische Wachstumsrate in der Einheit 1/s setzen.

###### Massenbilanzen {#massenbilanzen-.unnumbered}

Das unstrukturierte Modell integriert das folgende ODE-System:



\[
\begin{align*}
\frac{dX}{dt} & =\mu X-k_{d}X-\frac{F_{out}}{V}X\\
\frac{dS}{dt} & =-\frac{\mu X}{Y_{x/s}}-m_{s}X+\frac{F_{in}}{V}\bigl(S_{in}-S\bigr)\\
\frac{dP}{dt} & =Y_{p/s}\frac{\mu X}{Y_{x/s}}-\frac{F_{out}}{V}P
\end{align*}
\]


wobei $X$ , $S$ und $P$ die Konzentrationen von Biomasse, Substrat und Produkt (g/L), $Y_{x/s}$ und $Y_{p/s}$ Ausbeutekoeffizienten (g/g), $m_{s}$ der Erhaltungskoeffizient (g/g/h), $k_{d}$ die endogene Absterberate (1/h) und $V$ das Arbeitsvolumen (m $^{3}$ ) ist.

###### Aerobe Betriebsweise und Gasaustausch {#aerobe-betriebsweise-und-gasaustausch-.unnumbered}

Wenn die Option **Aerob (*Aerobic*)** aktiviert ist, schließt der Bioreaktor automatisch die Elementbilanz (C/H/O/N) der Wachstumsstöchiometrie, indem er die Formeln der zugewiesenen Komponenten für Biomasse, Substrat, Sauerstoff, Kohlendioxid, Stickstoffquelle und Wasser verwendet. Die Wachstumsreaktion wird in der verallgemeinerten Form geschrieben



\[
\mathrm{Substrate}+a\,\mathrm{O_{2}}+b\,\mathrm{NH_{3}}\;\longrightarrow\;Y_{x/s}\,\mathrm{Biomass}+Y_{p/s}\,\mathrm{Product}+c\,\mathrm{CO_{2}}+d\,\mathrm{H_{2}O}
\]


und die Koeffizienten $a$ , $b$ , $c$ , $d$ werden aus den vier Elementbilanzen gelöst. Daraus gibt das Modell aus:

- **Sauerstoffaufnahmerate (OUR)**, g O $_{2}$ /L/h

- **Kohlendioxid-Freisetzungsrate (CER)**, g CO $_{2}$ /L/h

- **Respiratorischer Quotient** $RQ=CER/OUR$ (mol/mol)

Der volumetrische Sauerstoffübergangskoeffizient $k_{L}a$ (1/h) wird verwendet, um zu prüfen, ob die vorgegebene OUR bei der angenommenen Sättigung an gelöstem Sauerstoff aufrechterhalten werden kann. Ist das nicht der Fall, wird die Wachstumsrate durch den maximalen Sauerstoffübergang begrenzt.

###### Anaerobe Betriebsweise {#anaerobe-betriebsweise-.unnumbered}

Wenn die Option **Aerob** deaktiviert ist, wird der Sauerstoffverbrauch auf null gesetzt und die Elementbilanz in fermentativer Form gelöst: Mit $a=0$ schließt sich die Sauerstoffbilanz über den Wasserkoeffizienten $d$ , der negativ werden kann, wenn das Substrat stärker oxidiert ist, als zur Bereitstellung des angenommenen Spektrums aus CO $_{2}$ , Biomasse und Produkt nötig ist (d. h. Wasser wird netto verbraucht, nach Buswell). Die Wasserstoffbilanz wird nicht mehr streng erzwungen, da Wasserstoff den Reaktor implizit in Form nicht modellierter reduzierter Produkte verlässt (H $_{2}$ , flüchtige Fettsäuren, Alkohole). Damit die Bilanz geschlossen bleibt, sollten Sie die Komponente **Produkt (*Product*)** und die Ausbeute **Y $_{p/s}$** konsistent zur beabsichtigten Fermentation konfigurieren (z. B. Ethanol mit Y $_{p/s}\approx0.51$ g/g für Glucose). Im anaeroben Modus wird der Term der Stoffwechselwärme auf null gesetzt, weil der Großteil der Verbrennungsenthalpie von den reduzierten Produkten abtransportiert wird.

###### Austrittsströme {#austrittsströme-.unnumbered}

Der Bioreaktor stellt zwei Stoffstromaustritte bereit:

- **Brühe-Austritt** (Anschluss 0, seitlich): führt die Hauptflüssigphase: Restsubstrat, Biomasse, Produkt, Wasser und gelöste Stickstoffquelle.

- **Abgas-Austritt** (Anschluss 1, oben): führt die flüchtigen Spezies: im Stoffwechsel gebildetes CO $_{2}$ und, im aeroben Modus, nicht verbrauchten Sauerstoff. Der Abgasanschluss ist optional. Wenn kein Strom angeschlossen ist, verbleiben diese Komponenten im Brühe-Wörterbuch, werden aber nicht nachgelagert geschrieben.

###### Wärmebilanz {#wärmebilanz-.unnumbered}

Fermentationen sind exotherm: Bei aeroben Kulturen ist die Freisetzung von Stoffwechselwärme eng an die Sauerstoffaufnahmerate (OUR) gekoppelt. Der Bioreaktor schätzt die Stoffwechselwärme aus der Korrelation von Cooney, Wang und Mateles,



\[
\dot{Q}_{met}=\Delta H_{O_{2}}\cdot\dot{n}_{O_{2},\,consumed}\quad\mathrm{with}\quad\Delta H_{O_{2}}\approx460\;\mathrm{kJ/mol\,O_{2}}
\]


wobei $\dot{n}_{O_{2}}$ der aus dem Schritt der Elementbilanz erhaltene molare Sauerstoffaufnahmestrom ist. Die spezifische Wärme pro Mol O $_{2}$ ist eine Benutzereingabe (Standard 460 kJ/mol). Bei anaeroben Kulturen wird der Term der Stoffwechselwärme auf null gesetzt, weil der Großteil der Verbrennungsenthalpie den Reaktor als reduzierte Produkte (Ethanol, Lactat usw.) verlässt.

Über den Parameter **Thermischer Modus (*Thermal Mode*)** stehen drei thermische Modi zur Verfügung:

- **Isotherm (*Isothermal*)**: Die Brühetemperatur wird auf der Eintrittstemperatur gehalten, und die erforderliche Netto-Wärmeleistung wird als Kühlung ausgewiesen (negatives $\dot{Q}_{duty}$ ). Dies ist der Standard und der in der Industrie häufigste Betriebsmodus.

- **Adiabat (*Adiabatic*)**: Die externe Wärmeleistung ist null; die Stoffwechselwärme erhöht die Austrittstemperatur gemäß $\Delta T=\dot{Q}_{met}/(\dot{m}\,c_{p})$ im kontinuierlichen Betrieb bzw. $\Delta T=\dot{Q}_{met}\tau/(m_{holdup}\,c_{p})$ bei Batch und Fed-Batch.

- **Vorgegebene Austrittstemperatur (*Defined Outlet Temperature*)**: Der Benutzer schreibt die Austrittstemperatur vor, und der Bioreaktor berechnet die Netto-Wärmeleistung aus der Enthalpiebilanz $\dot{m}\,c_{p}(T_{out}-T_{in})=\dot{Q}_{met}+\dot{Q}_{duty}$ zurück.

In allen Modi wird das berechnete $\dot{Q}_{duty}$ (kW, positiv = Heizen, negativ = Kühlen) über den angeschlossenen Energiestrom **Wärmeleistung (*Heat Duty*)** veröffentlicht.

###### Komponenten und der Biomasse-Komponenten-Ersteller {#komponenten-und-der-biomasse-komponenten-ersteller-.unnumbered}

Biomasse wird als normale DWSIM-Komponente mit einer vom Benutzer definierten Summenformel behandelt (typischerweise C $_{a}$ H $_{b}$ O $_{c}$ N $_{d}$ , z. B. CH $_{1.8}$ O $_{0.5}$ N $_{0.2}$ für eine repräsentative Trockenzelle). Unter den Werkzeugen der Komponentendatenbank steht ein Hilfsformular bereit, der *Biomasse-Komponenten-Ersteller* (*Biomass Compound Creator*): Der Benutzer gibt die Formel, die C-Molmasse und einige kinetische Standardwerte ein, und das Werkzeug erzeugt eine JSON-Komponentendefinition (einschließlich einer Abschätzung der Bildungswärme nach Heijnen). Die erzeugte Komponente behält eine kritische Temperatur von 8000 K, sodass sie nie verdampft, und übernimmt ihren kritischen Druck aus dem Molvolumen bei einer Flüssigkeitsdichte von 1100 kg/m $^{3}$ , was einer kubischen Zustandsgleichung (Peng-Robinson, SRK) ein Kovolumen von der Größe des Moleküls verleiht. Eine Aufschlämmung, die solche Komponenten enthält, bleibt mit diesen Stoffdatenpaketen dann flüssig.

Eine kleine Datenbank gängiger Mikroorganismen wird mit DWSIM ausgeliefert und kann wie jede normale Komponente zu einer Simulation hinzugefügt werden: *Escherichia coli*, *Saccharomyces cerevisiae* (Bäckerhefe), *Pichia pastoris* (Komagataella phaffii), *CHO* (Säugetierzellen), allgemeine photosynthetische *Microalgae*, *Activated Sludge* als Mischkultur und ein allgemeiner Platzhalter *Biomass* (CH $_{1.8}$ O $_{0.5}$ N $_{0.2}$ ).

###### Anschlüsse {#anschlüsse-11-.unnumbered}

Der Bioreaktor stellt zwei Eintritts- und zwei Austrittsströme bereit:

- **Eintritt (Zulauf)**: flüssiger Zulauf (Substrat, Inokulum, Nährstoffe, Wasser).

- **Begasungs-Gaseintritt (optional)**: Gaszulauf (typischerweise Luft) für aerobe Kulturen; liefert O $_{2}$ und strippt CO $_{2}$ .

- **Brühe-Austritt**: Flüssigkeitsaustritt mit Restsubstrat, Biomasse und Produkten.

- **Abgas-Austritt**: Gasaustritt mit CO $_{2}$ , nicht umgesetztem O $_{2}$ und Wasserdampf.

- **Wärmeleistung** (Energiestrom): gibt die Netto-Wärmeleistung $\dot{Q}_{duty}$ (kW, positiv = Heizen, negativ = Kühlen) aus, die erforderlich ist, um den gewählten thermischen Modus zu erfüllen.

###### Eingabeparameter {#eingabeparameter-15-.unnumbered}

Der Editor ist in vier Registerkarten gegliedert (Verbindungen, Parameter, Ergebnisse, Anmerkungen). Die Eingabeparameter sind:

- **Allgemein (*General*)**: Stoffdatenpaket (*Property Package*), Betriebsmodus (*Operating Mode*), Kinetisches Modell (*Kinetic Model*), Option Aerob, Nutzvolumen (*Working Volume*), Chargendauer.

- **Komponentenrollen**: Komponenten für Biomasse, Substrat, Produkt, Sauerstoff, CO $_{2}$ , N-Quelle und Wasser.

- **Kinetik (*Kinetics*)**: $\mu_{max}$ (1/h), $K_{s}$ (g/L), $K_{i}$ (g/L, Haldane), Moser-Exponent $n$ .

- **Stöchiometrie / Ausbeuten**: $Y_{x/s}$ (g/g), $Y_{p/s}$ (g/g), Erhaltung $m_{s}$ (g/g/h), Absterberate $k_{d}$ (1/h).

- **Sauerstoffübergang**: $k_{L}a$ (1/h).

- **Wärmebilanz (*Thermal Balance*)**: Thermischer Modus (Isotherm / Adiabat / DefinedOutletTemperature), Wärme pro mol O $_{2}$ (J/mol, Cooney-Standard 460 000), Sollwert der Austrittstemperatur (*Outlet Temperature Setpoint*) (K, nur verwendet, wenn Thermischer Modus = DefinedOutletTemperature).

- **Benutzer-Kinetikskript**: Fließbildskript, das ausgewertet wird, wenn das Kinetische Modell auf UserScript gesetzt ist.

###### Ergebnisse {#ergebnisse-9-.unnumbered}

Die Registerkarte „Ergebnisse“ meldet nach der Berechnung:

- Austrittskonzentrationen von Biomasse, Substrat und Produkt (g/L).

- Mittlere spezifische Wachstumsrate $\mu$ (1/h).

- Sauerstoffaufnahme- und CO $_{2}$ -Freisetzungsraten (g/L/h) und respiratorischer Quotient.

- Freisetzung von Stoffwechselwärme $\dot{Q}_{met}$ (kW), geschätzt aus der Cooney-Korrelation.

- Netto-Wärmeleistung $\dot{Q}_{duty}$ (kW, positiv = Heizen, negativ = Kühlen), ausgegeben an den Energiestrom Wärmeleistung.

- Austrittstemperatur (K): im isothermen Modus gleich der Eintrittstemperatur, im adiabaten Modus aus der Enthalpiebilanz gelöst oder im Modus Vorgegebene Austrittstemperatur gleich dem Sollwert des Benutzers.

###### Praktische Hinweise {#praktische-hinweise-4-.unnumbered}

- Geben Sie einen konsistenten Satz von Komponentenrollen an: Mindestens die Komponenten für Biomasse und Substrat müssen gesetzt sein; Sauerstoff, CO $_{2}$ , N-Quelle und Wasser sind nur erforderlich, wenn **Aerob** aktiviert ist.

- Bei den Modi Batch und Fed-Batch legt die Chargendauer $t_{b}$ sowohl das Integrationsintervall als auch die Zykluslänge der äquivalenten stationären Darstellung fest: Der mit dem Fließbild ausgetauschte äquivalente Volumenstrom ist $Q_{eff}=V/t_{b}$ . Damit die Massenbilanz des Fließbildes geschlossen bleibt, stellen Sie den Volumenstrom des vorgelagerten Stroms so ein, dass $Q_{in}\approx V/t_{b}$ gilt (andernfalls wird eine Warnung ausgegeben). Kürzere Dauern mit engeren Toleranzen verbessern die Genauigkeit nahe der exponentiellen Wachstumsphase.

- Halten Sie bei einem kinetischen UserScript-Modell das Skript kurz und frei von Nebeneffekten, weil es in jedem Integrationsschritt aufgerufen wird.

- Wenn die Elementbilanz nicht geschlossen werden kann (z. B. weil eine erforderliche Komponentenrolle fehlt oder ihre Formel unvollständig ist), greift der Bioreaktor auf eine rein kinetische Bilanz zurück, ohne OUR, CER und RQ auszuweisen.

###### Dynamische Verläufe und Diagramme {#dynamische-verläufe-und-diagramme-.unnumbered}

Jede Berechnung des Bioreaktors zeichnet jetzt den vollständigen internen Verlauf des Vorwärts-Euler-Integrators in einem transienten Objekt`LastTrajectory` auf. Für die Modi mit Wachstumskinetik (Monod, Contois, Moser, Haldane) sind die gespeicherten Reihen X(t), S(t), P(t), die spezifische Wachstumsrate μ(t), die spezifischen Raten von Substrat und Produkt q $_{S}$ / q $_{P}$ und die metabolischen Flüsse OUR, CER und RQ. Im Modus Enzymatische Hydrolyse (*Enzymatic Hydrolysis*) folgen die Reihen stattdessen den Konzentrationen von Cellulose, Hemicellulose, Glucose und Xylose über die Zeit. Zwei neue Schaltflächen am unteren Rand der Registerkarte „Parameter“ öffnen die Ergebnisse: **Results & Charts…** startet einen modalen OxyPlot-Dialog mit Registerkarten für Growth, Specific Rates, Metabolic Fluxes (oder Hydrolysis), eine Registerkarte Benutzerdefiniert zum Auswählen und Darstellen sowie ein Raster Datentabelle (*Data Table*); seine Symbolleiste exportiert CSV und PNG (1600×900) des aktuellen Diagramms und kopiert CSV in die Zwischenablage. **Zeitreihen exportieren… (*Export Time Series…*)** ist eine Ein-Klick-Verknüpfung für CSV. Der Verlauf ist auf 2000 Stützpunkte begrenzt, wobei das Intervall geometrisch verdoppelt wird, und mit` XmlIgnore` /`JsonIgnore` markiert, sodass er bei jeder Berechnung neu befüllt und nie in der Fließbilddatei gespeichert wird.

#### Reaktor für die CFB-Schnellpyrolyse

###### Überblick {#überblick-27-.unnumbered}

Der Reaktor für die Schnellpyrolyse im zirkulierenden Wirbelbett (CFB-Schnellpyrolyse, *CFB Fast Pyrolysis*) bildet einen Reaktor mit verdünntem Steigrohr (Riser) für die schnelle thermochemische Umwandlung von trockener lignocellulosehaltiger Biomasse in Bioöl, nicht kondensierbares Gas und Koks ab. Heißer zirkulierender Sand (typischerweise Quarz oder Olivin) liefert die endotherme Pyrolysewärme. Der Sand wird entweder mit einer vom Benutzer festgelegten Temperatur zurückgeführt (externer Modus) oder durch Verbrennung des erzeugten Kokses in einem gekoppelten Regenerator wieder aufgeheizt (Modus mit internem Koksbrenner). Der Block ist als direkter Ersatz für Gleichgewichts-Blackboxen im Stil von Aspen und CHEMCAD gedacht, die axiale Temperatur-, Verweilzeit- oder Ausbeuteprofile nicht auflösen können.

###### Kinetisches Schema {#kinetisches-schema-.unnumbered}

Der Reaktor verwendet eine reduzierte Version des mehrstufigen Pyrolyseschemas für Lignocellulose von Ranzi et al.. Cellulose, Hemicellulose und Lignin werden jeweils zunächst zu einem festen Zwischenprodukt aktiviert (CELLA, HCEA, LIGA) und zerfallen dann auf parallelen Pfaden zu primären Dämpfen (Bioöl-Lump), nicht kondensierbarem Gas und Koks, mit einem sekundären Dampfcrackschritt BIO_OIL $\rightarrow$ GAS, der bei Dampfverweilzeiten über 2 s bedeutsam wird. Jeder Elementarschritt ist erster Ordnung im Massenanteil des jeweiligen Feststoffs oder Dampfes und folgt einer Arrhenius-Form $k=A\exp(-E_{a}/RT)$ . Die Standardwerte für die präexponentiellen Faktoren und die Aktivierungsenergien reproduzieren die Bioöl-Ausbeute von 65–75 Gew.-%, die für Kiefer und Laubholz bei 773–823 K und Dampfverweilzeiten unter 2 s berichtet wird, und gehen ohne Brüche in das klassische Dreikomponentenverhalten nach Shafizadeh über, wenn die Aktivierungsraten der Zwischenspezies groß sind. Die Eigenschaften des Kokses verwenden die Korrelationen von Debiagi et al..

###### Hydrodynamik und Energiebilanz {#hydrodynamik-und-energiebilanz-.unnumbered}

Das Steigrohr wird in *NumAxialCells* (Standard 50) eindimensionale PFR-Zellen der Länge $\Delta z=H/N$ diskretisiert. Jede Zelle wird mit einem RK2-Teilschrittverfahren für die gekoppelten Massenbilanzen der Spezies und mit einer zellenweisen Energiebilanz zwischen den Feststoffen (Biomasse + Zwischenprodukte + Koks) und dem getragenen Trägergas samt Sand gelöst. Der Feststoff-Holdup wird als vom Benutzer festgelegter Wert für ein verdünntes Steigrohr genommen (Standard 0.05, Sand der Geldart-Gruppe A). Der Heißsandstrom tritt bei *SandInletTemperature_K* mit dem Massenverhältnis Sand zu Biomasse *SandToBiomassRatio* (Standard 15 kg/kg) ein und wird adiabat abgekühlt (abzüglich eines Anteils *HeatLossFraction*), während er die Endothermie von $\Delta H_{pyr}\approx250$ kJ/kg liefert. Die Gasgeschwindigkeit in jeder Zelle wird um den stromaufwärts kumulativ gebildeten Dampf erhöht, sodass sich die am Austritt ausgewiesene effektive Dampfverweilzeit selbst um die Massenzunahme durch die primäre Entgasung korrigiert.

###### Optionaler interner Koksbrenner {#optionaler-interner-koksbrenner-.unnumbered}

Wenn *SandMode = InternalCharCombustor* gilt, iteriert der Reaktor das Verhältnis von Sand zu Biomasse (ausgehend vom Startwert des Benutzers), bis die Wärmeleistung des Koksbrenners innerhalb von 0.5 % mit der Netto-Endothermie des Steigrohrs übereinstimmt. Der Brenner wird stöchiometrisch auf den erzeugten Koks (als reiner Kohlenstoff angenommen) ausgelegt, mit einem vom Benutzer festgelegten *CharCombustorExcessAir* (Standard 20 %) und einem kleinen Wärmeverlustanteil. Die adiabate Rauchgastemperatur und der Luftmassenstrom werden auf der Registerkarte Ergebnisse (*Results*) ausgewiesen und, falls vorhanden, an den Rauchgasaustritt exportiert. In diesem Modus führt der Energieanschluss die Wärmeleistung null (das System ist autotherm). Der externe Modus weist die Netto-Pyrolyse-Wärmeleistung am Energieanschluss aus, wie bei einer klassischen beheizten Bettkonfiguration.

###### Axialer Verlauf, Diagramme und Export {#axialer-verlauf-diagramme-und-export-.unnumbered}

Jede Berechnung zeichnet das vollständige axiale Profil auf: Temperatur $T(z)$ , kumulierte Dampfverweilzeit $\tau(z)$ , Feststoff- und Gasgeschwindigkeiten, Feststoff-Holdup und die Massenanteilsverläufe der 9 Spezies (CELL, CELLA, HCE, HCEA, LIG, LIGA, CHAR, BIO_OIL, GAS), und zwar in der transienten Eigenschaft `LastTrajectory` vom Typ `CFBPyrolysisTrajectoryResult`. Die Registerkarte Parameter des Editors stellt zwei Schaltflächen bereit: *Results“ Charts…* öffnet einen OxyPlot-basierten Dialog mit mehreren Registerkarten (Temperatur, Spezies, Hydrodynamik, Dampfverweilzeit, Zusammenfassung, Benutzerdefiniert, Datentabelle (*Data Table*)) mit PNG-Export in 1600×900 und CSV-Export des gesamten Profils samt Austrittszusammenfassung. *Zeitreihen exportieren…* (*Export Time Series…*) ist eine Ein-Klick-Verknüpfung für CSV. Der Verlauf ist mit `XmlIgnore` /`JsonIgnore` markiert und wird bei jeder Berechnung neu befüllt (nicht in der Fließbilddatei gespeichert).

#### Anaerober Faulbehälter

###### Überblick {#überblick-28-.unnumbered}

Der Anaerobe Faulbehälter (*Anaerobic Digester*) wandelt eine einzelne vom Benutzer gewählte Komponente Organisches Substrat in Biogas (CH $_{4}$ + CO $_{2}$ ) plus Klärschlammbiomasse um, und zwar mit einer Stöchiometrie nach Buswell, die von der Summenformel des Substrats bestimmt und mit einem vom Benutzer vorgegebenen COD-Abbaugrad skaliert wird. Das Modell ist eine Black-Box-Darstellung der Stufe A, die für Stoff- und Energiebilanzen auf Fließbildebene und zur Abschätzung der Biogasausbeute geeignet ist.

###### Stöchiometrie und COD-Bilanz {#stöchiometrie-und-cod-bilanz-.unnumbered}

Für ein Substrat C $_{a}$ H $_{b}$ O $_{c}$ N $_{d}$ ergibt die Buswell-Gleichung



\[
C_{a}H_{b}O_{c}N_{d}S_{e}+\bigl(a-\tfrac{b}{4}-\tfrac{c}{2}+\tfrac{3d}{4}+\tfrac{e}{2}\bigr)\,H_{2}O\;\longrightarrow\;\bigl(\tfrac{a}{2}-\tfrac{b}{8}+\tfrac{c}{4}+\tfrac{3d}{8}+\tfrac{e}{4}\bigr)\,CO_{2}+\bigl(\tfrac{a}{2}+\tfrac{b}{8}-\tfrac{c}{4}-\tfrac{3d}{8}-\tfrac{e}{4}\bigr)\,CH_{4}+d\,NH_{3}+e\,H_{2}S
\]


Der theoretische COD des Substrats wird aus seiner Formel berechnet und verwendet, um den Reaktionsumsatz zu skalieren: tatsächlich abgebauter COD = COD des Zulaufs × **CODRemovalEfficiency**. Ein Teil des abgebauten COD wird über den Parameter **Biomasseausbeute** (≈ 1.42 g COD je g VSS) der Biomassesynthese zugeteilt; der Rest treibt die Biogasproduktion an. Der Benutzer kann den CH $_{4}$ -Stoffmengenanteil im Biogas überschreiben (andernfalls folgt er der Aufteilung nach Buswell).

Im Substrat gebundener Schwefel braucht hier keine gesonderte Behandlung: Buswell setzt ihn als H $_{2}$ S frei, und der Term $-e/4$ im CH $_{4}$ -Koeffizienten ist das Methan, das ihn kostet. Sulfat, das nicht Teil des Moleküls ist, wird über die unten beschriebene Schwefelbilanz behandelt.

###### Anschlüsse {#anschlüsse-12-.unnumbered}

- **Zulauf (Eintritt)**: organisches Abwasser, Schlamm oder Aufschlämmung landwirtschaftlicher Reststoffe.

- **Ablauf (Austritt)**: stabilisierte Flüssigkeit mit Rest-COD, NH $_{3}$ und Biomasse (Schlamm).

- **Biogas (Austritt)**: CH $_{4}$ /CO $_{2}$ -Gemisch, zusätzlich H $_{2}$ S, wenn der Zulauf Schwefel enthält (siehe den Abschnitt Schwefelbilanz weiter unten), und zusätzlich im Zulauf mitgeführtes gelöstes Gas. Ist die Option „Biogas mit Wasser sättigen“ (*Saturate Biogas with Water*) aktiviert, führt das Biogas außerdem Wasserdampf bis zu seinem Taupunkt bei der Austrittstemperatur mit.

- **Wärmeleistung (*Heat Duty*) (Energiestrom)**: Netto-Wärmeleistung, die erforderlich ist, um den gewählten Thermischen Modus (*Thermal Mode*) einzuhalten.

###### Eingabeparameter {#eingabeparameter-16-.unnumbered}

- **Allgemein (*General*)**: Nutzvolumen (*Working Volume*), HRT.

- **Komponentenrollen**: Organisches Substrat, Methan, CO $_{2}$ , Wasser, NH $_{3}$ , Biomasse (Schlamm), H $_{2}$ S. Die letzte ist optional: Ohne sie läuft die Schwefelbilanz weiterhin und gibt Ergebnisse aus, aber das H $_{2}$ S wird nicht in die Austrittsströme geschrieben. ADM1-S fügt eine weitere optionale Rolle hinzu, den Sulfatträger, der das von den Reduzierern nicht veratmete Sulfat mit dem Ablauf austrägt. Schwefelsäure oder jedes Sulfatsalz genügt, da der Schwefel über die eigene Summenformel der Komponente umgesetzt wird.

- **Parameter des Faulbehälters**: COD-Abbaugrad (0–1), Biomasseausbeute (g VSS / g COD), Überschreibung des Methan-Molanteils.

- **Wärmebilanz (*Thermal Balance*)**: Thermischer Modus, Wärme pro g abgebautem COD (J/g, Standard -500), Biogas mit Wasser sättigen (standardmäßig aus). Die anaerobe Faulung ist nahezu thermoneutral: Die freigesetzte Wärme ist die Verbrennungswärme des Substrats abzüglich der des gebildeten Methans, etwa -700 J/g COD für Kohlenhydrate und nahe null oder leicht endotherm für Fettsäuren, Lipide und Proteine; -200 bis -800 J/g COD deckt die meisten Zuläufe ab. Wenn die Option aktiviert ist, wandert Wasser aus dem Ablauf in das Biogas, bis das Gas bei Austrittstemperatur und -druck seinen Taupunkt erreicht; der Taupunkt ergibt sich aus einem Flash des trockenen Biogases mit überschüssigem Wasser im Stoffdatenpaket des Reaktors. Die Verdampfungswärme dieses Wassers wird zur Wärmeleistung addiert oder senkt im adiabaten Modus die Austrittstemperatur. Aktivieren Sie die Option, wenn die nachgeschalteten Einheiten (Entschwefelung, Gasspeicher, Verdichtung) die tatsächliche Wasserfracht des Biogases sehen müssen; ist sie deaktiviert, verlässt das Biogas den Reaktor trocken, wie in früheren Versionen.

###### Schwefelbilanz {#schwefelbilanz-.unnumbered}

Das Standard-ADM1 (Batstone et al. 2002) lässt die Sulfatreduktion außerhalb des Betrachtungsbereichs, sodass keines der vier Modelle von sich aus Schwefel bilanziert. DWSIM ergänzt eine Schwefelbilanz, die in allen vieren verfügbar ist: Sie geben den in den Faulbehälter eintretenden Schwefel an, und das Modell mineralisiert ihn zu Sulfid und teilt es zwischen Biogas (als H $_{2}$ S) und Ablauf auf. Das ist für Biogas wichtig, weil H $_{2}$ S die primäre Entschwefelungsstufe vor jeder Aufbereitung dimensioniert und Substrate wie Schweinegülle viel davon enthalten.

Sulfat und organischer Schwefel werden getrennt angegeben, weil sie sich unterschiedlich verhalten, und genau diese Unterscheidung ist der Kern:

- **Sulfatschwefel** trägt keinen eigenen COD. Seine Reduktion zu Sulfid benötigt acht Elektronen pro Schwefelatom, 64 kg COD je kmol S oder 2 g COD je g S, und entnimmt sie genau dem Vorrat, der sonst Methan gebildet hätte. Rechnen Sie mit einem echten Verlust an CH $_{4}$ .

- **Organischer Schwefel** kommt bereits reduziert im Substratmolekül an. Seine Mineralisierung ist kein Redoxschritt, sodass er H $_{2}$ S ohne Methankosten bildet.

- **Eingaben**: Sulfatschwefel im Zulauf (mg S/L, als S und nicht als SO $_{4}$ ), Organischer Schwefel des Substrats (g S/kg Substrat), Angenommener pH-Wert für die Sulfidspeziierung und die Komponentenrolle H $_{2}$ S.

Lassen Sie den Organischen Schwefel des Substrats auf $-1$ stehen, um ihn aus der Summenformel der Substratkomponente zu lesen, was ihn konsistent zum theoretischen COD hält; setzen Sie einen Wert nur, um Schwefel anzugeben, den die Formel auslässt. Nur undissoziiertes H $_{2}$ S ist flüchtig, und sein pK $_{a1}$ von etwa 7 liegt mitten im Betriebsbereich, sodass die Aufteilung zwischen Gas und Flüssigkeit stark vom pH-Wert abhängt: Der Angenommene pH-Wert wird von BlackBox und ADM1-Lite verwendet, die keinen mechanistischen pH-Wert haben, während ADM1-Full und ADM1-S ihn ignorieren und ihren eigenen pH-Wert aus der Ladungsbilanz verwenden.

Bereits im Zulauf gelöstes Sulfid gelangt in denselben Vorrat, statt unverändert durchzulaufen. In BlackBox, ADM1-Lite und ADM1-Full ist diese Bilanz stöchiometrisch: Die Elektronenbilanz stimmt, aber jedes zugeführte Sulfat wird als reduziert angenommen, und es stehen keine Populationsdynamiken dahinter. Die kinetische Konkurrenz zwischen sulfatreduzierenden Bakterien und Methanogenen um Wasserstoff und Acetat ist Gegenstand des vierten Modells, ADM1-S, das am Ende dieses Abschnitts beschrieben wird.

###### Ergebnisse {#ergebnisse-10-.unnumbered}

- CSB des Zulaufs (*Feed COD*), abgebauter COD, verbrauchtes Substrat, Biogas-Molenstrom, Massenströme von CH $_{4}$ und CO $_{2}$ , CH $_{4}$ -Stoffmengenanteil, spezifische CH $_{4}$ -Ausbeute (Nm³/kg COD), Schlammproduktion, Stoffwechselwärme, Netto-Wärmeleistung, Austrittstemperatur.

- Schwefel: H $_{2}$ S im Biogas (ppmv, trockene Basis, die Zahl, die die Entschwefelungsstufe dimensioniert), H $_{2}$ S-Massenstrom und gelöstes Sulfid im Ablauf (kg S/m³).

###### Praktische Hinweise {#praktische-hinweise-5-.unnumbered}

- Typische mesophile Faulung läuft bei 35 °C mit CODRemovalEfficiency 0.75–0.90 und BiomassYield_gVSS 0.04–0.10. Thermophiler Betrieb (55 °C) ergibt einen höheren Abbau, erfordert aber eine erhebliche Wärmeleistung.

###### ADM1-Lite-Modell (reduziertes ADM1) {#adm1-lite-modell-reduziertes-adm1-.unnumbered}

Ein zweiter Genauigkeitsmodus (**Digester Model = ADM1Lite**) ersetzt die Black-Box-Stöchiometrie nach Buswell durch eine reduzierte Version des IWA Anaerobic Digestion Model No. 1. Das reduzierte Modell verfolgt vier zusammengefasste lösliche Substrate (Zucker S $_{s}$ , flüchtige Fettsäuren S $_{VFA}$ , Acetat S $_{Ac}$ und Wasserstoff S $_{H_{2}}$ ) und vier mikrobielle Populationen (Hydrolysierer/Acidogene X $_{hyd}$ , Acetogene X $_{ace}$ , acetoclastische Methanogene X $_{am}$ , hydrogenotrophe Methanogene X $_{hm}$ ). Die Monod-Kinetik treibt jeden Aufnahmeschritt an, mit nichtkompetitiver H $_{2}$ -Hemmung bei der Acetogenese:



\[
\rho_{j}=k_{m,j}\,\frac{S_{j}}{K_{S,j}+S_{j}}\,X_{j}\,I_{H_{2}},\qquad I_{H_{2}}=\frac{1}{1+S_{H_{2}}/K_{I,H_{2}}}
\]


Die Biomasse wächst mit den Ausbeuten Y $_{j}$ auf jedem Substrat und zerfällt nach erster Ordnung (k $_{dec}$ ). Das System wird über das 10× HRT (kontinuierlich) oder die BatchDuration (Batch) mit einem Vorwärts-Euler-Verfahren (20 000 Schritte) integriert, bis eine quasistationäre Austrittszusammensetzung erreicht ist. Die Bildung von CH $_{4}$ und CO $_{2}$ wird dann aus der COD-Bilanz berechnet (4 g COD / g CH $_{4}$ ). Eine grobe pH-Abschätzung auf Basis der angesammelten VFA-Konzentration wird bereitgestellt.

###### Eingaben für ADM1-Lite {#eingaben-für-adm1-lite-.unnumbered}

- **Anfangszustand (8)**: S $_{s,0}$ , S $_{VFA,0}$ , S $_{Ac,0}$ , S $_{H_{2},0}$ , X $_{hyd,0}$ , X $_{ace,0}$ , X $_{am,0}$ , X $_{hm,0}$ (alle in g COD / L bzw. g VSS / L).

- **Kinetik (*Kinetics*) (15)**: k $_{hyd}$ , k $_{m,su}$ / K $_{S,su}$ / Y $_{su}$ , k $_{m,vfa}$ / K $_{S,vfa}$ / Y $_{ace}$ , K $_{I,H_{2}}$ , k $_{m,ac}$ / K $_{S,ac}$ / Y $_{am}$ , k $_{m,h_{2}}$ / K $_{S,h_{2}}$ / Y $_{hm}$ , k $_{dec}$ . Die Standardwerte folgen den mesophilen Parameterwerten von Batstone.

###### Ergebnisse von ADM1-Lite {#ergebnisse-von-adm1-lite-.unnumbered}

- Endwerte S $_{s}$ , S $_{VFA}$ , S $_{Ac}$ , S $_{H_{2}}$ , X $_{hyd}$ , X $_{ace}$ , X $_{am}$ , X $_{hm}$ ; grobe pH-Abschätzung. Biogas-Massenströme, COD-Bilanz und Wärmeführung werden mit dem Black-Box-Pfad geteilt.

###### ADM1-Full-Modell (Batstone 2002 / BSM2) {#adm1-full-modell-batstone-2002-bsm2-.unnumbered}

Ein dritter Genauigkeitsmodus (**Digester Model = ADM1Full**) aktiviert das vollständige IWA Anaerobic Digestion Model No. 1 nach Batstone et al., implementiert nach Rosen & Jeppsson für den IWA-Benchmark BSM2. Der Pfad ADM1-Full integriert 31 dynamische Zustandsvariablen: 12 lösliche Spezies (Monosaccharide, Aminosäuren, LCFA, Valerat, Butyrat, Propionat, Acetat, gelöstes H $_{2}$ , gelöstes CH $_{4}$ , anorganischer Kohlenstoff, anorganischer Stickstoff, lösliche Inertstoffe), 12 Partikelspezies (Komposite, Kohlenhydrate, Proteine, Lipide, sieben Biomassepopulationen, partikuläre Inertstoffe), 2 Ionenersatzgrößen (S $_{cat}$ , S $_{an}$ ), 4 Gasphasenspezies (H $_{2}$ , CH $_{4}$ , CO $_{2}$ , H $_{2}$ S) und gelöstes anorganisches Sulfid. Die letzten beiden sind die Schwefelerweiterung, die genau auf das Standard-ADM1 zurückfällt, wenn kein Schwefel angegeben wird. Der Zustandsvektor enthält fünf weitere Zustände (das gelöste Sulfat und vier sulfatreduzierende Populationen), die nur ADM1-S bewegt. Die Integration läuft mit 19 biochemischen Prozessen, Hill-pH-Hüllkurven für die drei Gruppen Acidogene, Acetoklasten und Hydrogenotrophe, Hemmung durch freies NH $_{3}$ und H $_{2}$ sowie Gas-Flüssigkeits-Transfer mit Henry-Konstanten je Spezies. Anorganischer Kohlenstoff und Stickstoff werden über alle 19 Prozesse aus dem Kohlenstoff- und Stickstoffgehalt jeder Komponente geschlossen, sodass das CO $_{2}$ im Biogas der Kohlenstoff ist, den die Reaktionen tatsächlich freisetzen, und der Ammoniak ansteigt, wenn die Zelllyse ihn zurückgibt. Ein algebraischer pH-Wert aus der Ladungsbilanz wird in jeder ODE-Stufe mit Newton-Raphson gelöst (mit Bisektion als Rückfall), und die Säure-Base- und Henry-Konstanten werden nach van ’t Hoff von ihrer Referenz bei 25 °C auf die Reaktortemperatur korrigiert, sodass das Einstellen der Betriebstemperatur die gesamte Chemie mitbewegt.

Auf diesen pH-Wert aus der Ladungsbilanz wirkt die Eingabe Alkalinität des Zulaufs (*Feed Alkalinity*) (eq/L). Sie umfasst die starken mineralischen Kationen, die die Zulaufflüssigkeit mitführt (Kalium, Natrium, Calcium, Magnesium), über Ammoniak und Bicarbonat hinaus, und ist nicht die Gesamtalkalinität, die eine Titration ausweist. Die titrierte Alkalinität einer Aufschlämmung enthält bereits das Bicarbonat und den Ammoniak, und das Modell erzeugt beides selbst aus dem Kohlenstoff und dem Stickstoff des Substrats. Wenn Sie den titrierten Wert eingeben, werden beide doppelt gezählt, und der pH-Wert wird viel zu hoch getrieben (ein Gülle-Überstand mit 457 meq/L bringt den Faulbehälter bei unveränderter Eingabe auf pH 12). Stellen Sie die Alkalinität des Zulaufs durch Kalibrierung ein: Erhöhen Sie sie, bis der vom Faulbehälter gemeldete pH-Wert dem am Substrat oder am Gärrest gemessenen pH-Wert entspricht, der bei einem gesunden Faulbehälter nahe 7 liegt. Bei einem ammoniakreichen Substrat wie Schweinegülle ist der kalibrierte Wert ein kleiner Bruchteil der titrierten Alkalinität, weil der größte Teil dieser titrierten Alkalinität der Ammoniak ist, den das Modell bereits berücksichtigt.

Das System wird mit einem adaptiven eingebetteten RK45-Integrator nach Cash-Karp fortgeschrieben. Gelöstes H $_{2}$ wird nicht integriert, sondern in jeder Stufe aus seiner eigenen Massenbilanz gelöst (die DAE-Form nach Rosen & Jeppsson): Es liegt bei etwa $2.5\times10^{-7}$ kg COD/m³ gegenüber einer Halbsättigung von $7\times10^{-6}$ , was ihm eine Zeitkonstante von einem Bruchteil einer Sekunde gibt, in einem Modell mit Verweilzeiten von Wochen, und ein explizites Verfahren muss die schnellste Mode auflösen, die man ihm vorgibt. Würde man es direkt integrieren, wäre der Schritt auf etwa $2\times10^{-6}$ d festgelegt, und die Rechnung würde nie fertig.

Das Verlaufsergebnis enthält, ob die Rechnung konvergiert ist, die tatsächlich erreichte Zeit, die Schrittanzahl und, falls sie vorzeitig angehalten wurde, den Grund. Eine Rechnung, die ihren Horizont nicht erreicht, löst einen Fehler aus, statt einen halbfertigen Übergangsverlauf als Antwort auszugeben. Die Abtastung ist vom adaptiven Schritt entkoppelt: Akzeptierte Schritte werden für Berichte und Diagramme auf ein festes Stützstellenraster interpoliert (Standard 500 Punkte, begrenzt auf 2000).

Validierung: Das Modell reproduziert den veröffentlichten stationären Zustand des offenen BSM2-Regelkreises (Open-Loop; Rosen & Jeppsson 2006; 3400 m³ Flüssigkeit, 178.47 m³/d, 35 °C) über den gesamten Zustandsvektor auf 0.25 % genau: die flüchtigen Fettsäuren, die Biomassepopulationen, den anorganischen Kohlenstoff und Stickstoff, die Gasphasenkonzentrationen, den pH-Wert und den freien Ammoniak. Es konvergiert außerdem von einem gestörten Start zu diesem stationären Zustand zurück. Ein automatisierter Regressionstest treibt den Integrator bei jedem Build mit dem exakten Benchmark-Zulauf an und prüft den gesamten Ablauf gegen die veröffentlichte Tabelle des stationären Zustands, sodass die Übereinstimmung gegen künftige Änderungen abgesichert ist.

###### Was der Zulaufstrom liefern muss {#was-der-zulaufstrom-liefern-muss-.unnumbered}

- Ein einzelner angeschlossener Stoffstrom (MaterialStream) an Eingang 0 mit vollständig spezifizierten T, P und Massenstrom.

- Ein von null verschiedener Flüssigkeits-Volumenstrom (aus der Flüssigphase entnommen, mit Rückfall auf den Gesamtvolumenstrom). Dieser wird zu Q $_{in}$ für die Massenbilanz des CSTR.

- Die Komponente Organisches Substrat muss im Strom mit einem positiven Massenstrom vorhanden sein und einen berechenbaren theoretischen COD haben (d. h. C/H/O/N-Atome müssen in ihren ConstantProperties definiert sein; S wird ebenfalls gelesen, falls vorhanden, und trägt zum COD bei). Der CSB des Zulaufs wird als m $_{sub}\times\text{TheoreticalCOD}$ erhalten.

- Die Komponenten Methan und CO $_{2}$ müssen zugeordnet sein (sie werden verwendet, um den Biogasaustritt zu schreiben). Die Zuordnungen für Wasser und NH $_{3}$ sind optional, aber für eine realistische Zusammensetzung des flüssigen Ablaufs empfohlen. Die Komponente Biomasse (Schlamm) ist optional und erhält, wenn sie gesetzt ist, den gesamten Biomassemassenstrom (ΣX $_{*}$ ) im flüssigen Austritt.

- Am Faulbehälter müssen zwei Produkt-Stoffströme an die Ausgänge angeschlossen werden: Ausgang 0 = flüssiger Ablauf (Gärrest), Ausgang 1 = Biogas. Optional kann ein Energiestrom (*Energy Stream*) angeschlossen werden, um die Wärmeleistung aufzunehmen.

Das Betriebskennzeichen **UseInfluentFromFeedStream** (im Dialog ADM1-Parameter (*ADM1 Parameters*), Registerkarte Operating) legt fest, wie der Zulaufvektor S $_{in}$ aufgebaut wird: Bei **true** wird der gesamte COD des Zulaufs in den Platz X $_{ch}$ der hydrolysierbaren Kohlenhydrate geleitet (pragmatischer Standard für jedes organische Substrat), während anorganisches C/N, Kationen, Anionen und Inertstoffe aus den JSON-Standardwerten stammen. Bei **false** werden sowohl der vollständig aufgelöste Zulauf (Sin\_ $\ast$ , Xin\_ $\ast$ ) als auch der Durchfluss Q $_{in}$ aus dem Parametersatz und nicht aus dem Strom entnommen. Dies ist der Modus, der für Läufe im BSM2-Stil verwendet wird, bei denen der Zulauf der des Benchmarks und nicht der des Fließbildes ist. Die Betriebstemperatur, die die Kinetik und die Säure-Base-Chemie antreibt, stammt in beiden Fällen aus dem Thermischen Modus des Reaktors: aus der Zulauftemperatur bei isothermem oder adiabatem Betrieb oder aus der festen Reaktortemperatur, wenn der Thermische Modus eine vorgibt.

Beachten Sie, dass es in diesem Modus keinen Platz für Zulaufsulfat gibt: Der Parametersatz enthält Sin_IS, das Sulfid ist und bereits reduziert vorliegt, und die COD-Belastung gilt dafür nicht, weil Sie den Zulaufzustand direkt vorgeben. Um die Sulfatreduktion und das dadurch verlorene Methan zu modellieren, verwenden Sie den Modus mit Zulaufstrom und die Eingabe Sulfatschwefel im Zulauf.

###### Dialoge und Ausgabe von ADM1-Full {#dialoge-und-ausgabe-von-adm1-full-.unnumbered}

Wenn **Digester Model = ADM1Full** ausgewählt ist, erscheinen am unteren Rand der Registerkarte Parameter im Bearbeitungsformular drei Schaltflächen:

- **ADM1-Parameter…**: öffnet einen modalen Dialog mit sieben Registerkarten (Stöchiometrie, Kinetik, Inhibition & pH, Physicochemical, Initial Conditions, Operating, Numerics), der jeden der etwa 100 Parameter bereitstellt. Beachten Sie, dass die Konstanten der Registerkarte Physicochemical bei 25 °C angegeben und vom Modell auf die Betriebstemperatur korrigiert werden, sodass ihre Bearbeitung die Chemie bei 25 °C verändert. Aktionen in der Fußzeile: Auf Benchmark zurücksetzen (*Reset to Benchmark*), JSON laden (*Load JSON*), JSON speichern (*Save JSON*), OK, Abbrechen. Parametersätze werden über eine am Grundoperationsobjekt gespeicherte JSON-Zeichenfolge hin und zurück übertragen und wandern damit mit der Fließbilddatei.

- **ADM1-Ergebnisse & Diagramme… (*ADM1 Results & Charts…*)**: öffnet einen modalen Dialog mit OxyPlot-Zeitreihendiagrammen auf Registerkarten für Biogas (Q $_{gas}$ , x $_{CH_{4}}$ , x $_{CO_{2}}$ , x $_{H_{2}}$ ), VFAs & Acids, pH & Inorganic, Biomass, Substrates, Dissolved gases sowie einer Registerkarte Benutzerdefiniert (beliebige Reihe auswählen und darstellen), einer Registerkarte Datentabelle (*Data Table*) (vollständiger Verlauf als Raster) und einer Symbolleiste für CSV exportieren (*Export CSV*), PNG exportieren (*Export PNG*) (aktuelles Diagramm) und CSV kopieren (*Copy CSV*) in die Zwischenablage.

- **Zeitreihen exportieren… (*Export Time Series…*)**: Verknüpfung, die den vollständigen Verlauf der 29 Zustände (plus abgeleitetem pH-Wert und Biogaszusammensetzung) in eine CSV-Datei schreibt.

Die Schaltflächen für Ergebnisse und Export sind deaktiviert, bis eine erfolgreiche Berechnung einen Verlauf befüllt hat.

- **ADM1-Regression… (*ADM1 Regression…*)**: öffnet einen modalen Dialog zur Parameteranpassung. Der Benutzer lädt (oder fügt ein) einen CSV-Datensatz gemessener Zeitreihenbeobachtungen, beliebige Kombinationen aus pH-Wert, Biogasstrom Q_gas, CH4-/CO2-/H2-Anteilen, einzelnen ADM1-Zuständen (z. B. S_ac, S_pro, X_ac) oder dem abgeleiteten Total_VFA, und wählt dann die anzupassenden ADM1-Parameter über ihren punktgetrennten Reflexionspfad aus (z. B. `Kinetics.k_m_ac`, `Kinetics.K_S_ac`, `Inhibition.K_I_nh3`, `GasTransfer.k_La`) mit unteren und oberen Schranken und einer optionalen Kennung für logarithmische Skalierung. Ein Nelder-Mead-Simplex (DotNumerics) minimiert die bereichsnormierte gewichtete Summe der quadrierten Residuen zwischen dem simulierten Verlauf (an den Messzeitpunkten linear interpoliert) und den Beobachtungen. Die Optimierung läuft in einem Hintergrundarbeiter mit einem Live-Konvergenzdiagramm der logarithmischen SSR und einem Protokoll je Iteration. Nach Abschluss zeigt die Registerkarte Ergebnisse eine Tabelle Initial / Fitted / Ratio und erlaubt es dem Benutzer, gemessene Punkte über der angepassten simulierten Kurve für jede Observable einzublenden. Anwenden (*Apply*) schreibt die angepassten Werte zurück in die `ADM1Params` des Faulbehälters (und in seinen JSON-Schnappschuss). Bericht exportieren (*Export Report*) schreibt eine CSV-Datei mit mehreren Abschnitten, die den Datensatz, die Parametertabelle, den RMSE je Reihe, den vollständigen Iterationsverlauf und den angepassten Verlauf enthält.

###### Beispiel-Parametersätze {#beispiel-parametersätze-.unnumbered}

Drei gebrauchsfertige JSON-Dateien werden zusammen mit dem Rechenkern unter` Reactors\ADM1\Samples` installiert und können im Dialog **ADM1-Parameter…** über **JSON laden** geladen werden:

- `ADM1_BSM2_Mesophilic.json`: der BSM2-Benchmark von Rosen & Jeppsson bei 35 °C (V $_{liq}$ = 3400 m $^{3}$ , V $_{gas}$ = 300 m $^{3}$ , Q $_{in}$ = 178.47 m $^{3}$ /d). Erwarteter stationärer Zustand: pH ≈ 7.47, Q $_{gas}$ ≈ 2955 Nm $^{3}$ /d, x $_{CH_{4}}$ ≈ 0.650.

- `ADM1_Thermophilic_55C.json`: gleiche Reaktorgeometrie, thermophiler Betrieb bei 55 °C. Temperaturkorrigierte Werte von K $_{w}$ , pK $_{a}$ (CO $_{2}$ /NH $_{3}$ ), Henry-Konstanten und P $_{gas,H_{2}O}$ ; kinetische Raten etwa das 1.75-Fache der mesophilen; niedrigeres K $_{I,NH_{3}}$ , um Effekte der Ammoniakhemmung auf Acetoklasten sichtbar zu machen.

- `ADM1_SwineManure_Mesophilic.json`: mesophiler Faulbehälter im Hofmaßstab mit hoher Belastung (V $_{liq}$ = 1000 m $^{3}$ , V $_{gas}$ = 100 m $^{3}$ , Q $_{in}$ = 50 m $^{3}$ /d, HRT ≈ 20 d) mit einem proteinreichen Zulauf mit hohem N-Gehalt, um die NH $_{3}$ -Hemmung der acetatabbauenden Population zu prüfen.

###### Ergebnisse von ADM1-Full {#ergebnisse-von-adm1-full-.unnumbered}

- Endgültiger Zustandsvektor mit 29 Zuständen (letzte Zeile des Verlaufs) plus abgeleitetem pH-Wert, Aufteilung in freies NH $_{3}$ / NH $_{4}^{+}$ , dissoziierte VFA-Spezies, HCO $_{3}^{-}$ und Biogaszusammensetzung (x $_{CH_{4}}$ , x $_{CO_{2}}$ , x $_{H_{2}}$ , Q $_{gas}$ in Nm $^{3}$ /d).

- Die vollständige Zeitreihe ist im Dialog ADM1-Ergebnisse & Diagramme und als CSV-Export verfügbar (standardmäßig etwa 500 Zeilen, konfigurierbar über den Parameter Operating.SimulationTime_d und das interne sampleInterval). Die COD-Bilanz (CSB des Zulaufs, COD des flüssigen Ablaufs, COD des Biogases) und die Wärmeführung verwenden dieselbe Maschinerie wie die Pfade BlackBox und ADM1-Lite.

###### ADM1-S-Modell (kinetische Sulfatreduktion) {#adm1-s-modell-kinetische-sulfatreduktion-.unnumbered}

Ein vierter Genauigkeitsmodus (**Digester Model = ADM1Sulfate**) führt das vollständige ADM1 des vorigen Abschnitts aus, wobei die Sulfatreduktion als kinetischer Prozess hinzugefügt ist, anstelle der stöchiometrischen Annahme, die die anderen drei Modelle treffen. Greifen Sie darauf zurück, wenn der Zulauf Sulfat statt nur organischen Schwefel enthält: Vinasse aus Zuckerrohrmelasse und Brennereischlempe, Abwasser aus Papierfabriken und Gerbereien, Wäscherabschlämmung oder jeden Strom, in dem Sulfat und Methanogenese um dieselben Elektronen konkurrieren.

###### Populationen und Reaktionen {#populationen-und-reaktionen-.unnumbered}

Vier sulfatreduzierende Populationen kommen zu den sieben ADM1-Gruppen hinzu, wobei jede von einem der Elektronendonoren lebt, die auch die Standardgruppen nutzen:



\[
\begin{aligned}4\,H_{2}+SO_{4}^{2-} & \longrightarrow HS^{-}+4\,H_{2}O\\
CH_{3}COO^{-}+SO_{4}^{2-} & \longrightarrow2\,HCO_{3}^{-}+HS^{-}\\
4\,CH_{3}CH_{2}COO^{-}+3\,SO_{4}^{2-} & \longrightarrow4\,CH_{3}COO^{-}+4\,HCO_{3}^{-}+3\,HS^{-}\\
2\,CH_{3}(CH_{2})_{2}COO^{-}+SO_{4}^{2-} & \longrightarrow4\,CH_{3}COO^{-}+HS^{-}
\end{aligned}
\]


Die Propionat- und Butyratreduzierer oxidieren unvollständig: Sie hören beim Acetat auf und geben die übrigen Elektronen weiter. Deshalb kann Sulfat die Acetatkonzentration erhöhen, statt sie zu senken. Die Stöchiometrie besteht ausschließlich darin, den CSB jedes Donors auf das Sulfid, das daraus entsteht, und auf das Acetat, das übrig bleibt, aufzuteilen, und beide Aufteilungen sind exakt. Von den 112 kg CSB je kmol Propionat verlassen 64 das System als Acetat und 48 gehen an das Sulfat; von den 160 je kmol Butyrat verlassen 128 das System als Acetat und 32 gehen an das Sulfat. Wasserstoff und Acetat werden vollständig oxidiert, und zwar mit den 64 kg CSB je kmol S, die ein Sulfat aufnimmt.

###### Raten und Inhibierung {#raten-und-inhibierung-.unnumbered}

Jede Aufnahme folgt einer doppelten Monod-Kinetik, bezogen auf den Elektronendonor und auf das Sulfat, unter denselben Hüllfunktionen für pH-Wert und anorganischen Stickstoff, die auch die ADM1-Gruppen haben, und unter der eigenen H $_{2}$ S-Inhibierung der Reduzierer. Der Sulfatterm gibt das Substrat an die Methanbildner zurück, sobald das Sulfat aufgebraucht ist. Ein Faulbehälter, der sulfatreich beginnt und sulfatlimitiert endet, durchläuft diesen Übergang daher von selbst.

Nicht das gesamte Sulfid, sondern das freie H $_{2}$ S schädigt die Zellen, weil nur die undissoziierte Säure die Membran durchdringt. Das Modell inhibiert deshalb über den undissoziierten Anteil, den die Ladungsbilanz nach der Speziierung übrig lässt, sodass der gesamte Effekt mit dem pH-Wert schwankt. Die Inhibierung gilt für die Acetogenen, für beide Methanbildnergruppen und für die Reduzierer selbst, bei diesen mit einer etwa dreimal größeren Konstante. Die Standardwerte betragen 0.003 kmol/m $^{3}$ für die ADM1-Gruppen, das sind etwa 96 mg S/L und die Mitte des berichteten IC $_{50}$ -Bereichs für acetoklastische Methanbildner, und 0.009 kmol/m $^{3}$ für die Reduzierer.

###### Was sich gegenüber den anderen drei Modellen ändert {#was-sich-gegenüber-den-anderen-drei-modellen-ändert-.unnumbered}

BlackBox, ADM1-Lite und ADM1-Full ziehen die Elektronen des Sulfats vom CSB des Zulaufs ab, bevor die Rechnung beginnt, und gehen davon aus, dass jedes zugeführte Sulfat reduziert wird. Wenn der Abzug nicht passt, begrenzen sie ihn und geben eine Warnung aus. ADM1-S führt das Sulfat als Sulfat zu und lässt die Reduzierer ihre Elektronen selbst aus dem Donorpool beziehen. Daraus folgen drei Dinge: Der Methanverlust ergibt sich aus der Konkurrenz, statt angenommen zu werden; Sulfat, das die Reduzierer nicht erreichen konnten, bleibt bis zum Ablauf erhalten und wird ausgewiesen; und ein sulfatlimitierter Faulbehälter wird zu einem Zustand, den das Modell tatsächlich erreichen kann.

Das Sulfat im Zulauf kommt mit seinen Gegenkationen an, sodass der Zulauf ladungsneutral ist und der Anstieg der Alkalinität aus der Reduktion selbst stammt, bei der ein zweiwertiges Sulfat zu einem einwertigen Bisulfid wird. Würde man das Anion allein laden, käme das dem Zuführen von Schwefelsäure gleich.

Wenn die Population eines Sulfatreduzierers genau bei null beginnt, bleibt sie dort, weil ihr Wachstum proportional zur eigenen Biomasse ist. Der Faulbehälter impft deshalb jede der vier Gruppen mit 0.01 kg CSB/m $^{3}$ an, wenn alle vier in den Anfangsbedingungen auf null stehen, und überschreibt niemals ein bewusst gesetztes Inokulum. Die Impfung bestimmt das Ergebnis nicht: Im stationären Zustand ergibt sich die vorhandene Population aus der Sulfatfracht, dem Ertrag und der Summe der Verdünnungs- und Zerfallsraten.

###### Parameter und Ergebnisse von ADM1-S {#parameter-und-ergebnisse-von-adm1-s-.unnumbered}

- **Parameter**: Ein Reiter „Sulfate Reduction“ im Dialog „ADM1-Parameter“ (*ADM1 Parameters*) enthält die maximalen Aufnahmeraten und die Halbsättigungskonstanten der Donoren der vier Gruppen, ihre Sulfat-Halbsättigungskonstanten, Erträge und Zerfallsraten, die beiden H $_{2}$ S-Inhibierungskonstanten und das Sulfat im Zulauf. Die kinetischen Standardwerte sind die mesophilen Werte von Fedorovich et al.

- **Ergebnisse** (*Results*): Zusätzlich zu den H $_{2}$ S-Ausgaben, die sie mit den anderen Modellen teilt, weist ADM1-S Residual Sulfate (kg S/m $^{3}$ ), Sulfate Reduction (den Anteil des Zulaufsulfats, der tatsächlich veratmet wurde) und SRB Biomass (kg CSB/m $^{3}$ ) aus.

- **Sulfat im Ablauf**: Nicht reduziertes Sulfat verlässt das System über die Komponentenrolle des Sulfatträgers. Wenn keine ausgewählt ist, warnt der Faulbehälter, dass der Schwefel das Fließbild unbilanziert verlässt. Das kann nur ADM1-S, da die anderen drei Modelle eine vollständige Reduktion voraussetzen.

#### Zentrifuge

###### Überblick {#überblick-29-.unnumbered}

Die Zentrifuge ist ein Fest-Flüssig-Trenner, der typischerweise als erster nachgeschalteter Schritt nach einem Bioreaktor (Zellernte) oder zur Schlammentwässerung nach einem anaeroben Faulbehälter eingesetzt wird. Es stehen drei Technologievorgaben zur Verfügung: Tellerseparator (kontinuierliche Klärung), Dekanter (Entwässerung bei hohem Feststoffgehalt) und Rohrzentrifuge (hohe G-Zahl, kleiner Maßstab).

###### Modell {#modell-.unnumbered}

Jede Komponente wird über einen Anteil **RecoveryToHeavy** je Komponente $r_{i}\in[0,1]$ auf einen Schwer- (Konzentrat) und einen Leichtaustritt (geklärt) aufgeteilt: $\dot{m}_{i,heavy}=r_{i}\,\dot{m}_{i,feed}$ . Die Standardwerte der Ausbeute werden aus der Molmasse abgeleitet: MW \> 10 kDa → 0.95 (Makromoleküle und Zellen gehen in die Schwerphase); 1–10 kDa → 0.60 (Kolloide); kleiner → benutzerdefinierter Standardwert (standardmäßig 0.05, d. h. gelöste Stoffe bleiben in der Leichtphase). Sie können jede Ausbeute für jede Komponente ausdrücklich überschreiben. Der Sigma-Faktor (Σ, äquivalente Absetzfläche) und die Trommeldrehzahl werden ausgewiesen, gehen aber nicht in die Aufteilung selbst ein; sie dienen als Eingaben für die Auslegung und das Scale-up.

###### Anschlüsse {#anschlüsse-13-.unnumbered}

- **Zulauf (Eintritt)**: Zellbrühe oder Suspension.

- **Schwerphase / Konzentrat (Austritt)**: Zellen, Feststoffe, Kuchen.

- **Leichtphase / Geklärte Phase (Austritt)**: Überstand / Zentrat.

###### Eingabeparameter {#eingabeparameter-17-.unnumbered}

- Technology, Bowl Speed (rpm), Sigma Factor Σ (m²), Default Recovery to Heavy, Tabelle „Recovery“ je Komponente.

###### Ergebnisse {#ergebnisse-11-.unnumbered}

- Massenströme von Zulauf, Schwer- und Leichtphase; Solids Recovery (Anteil der Komponenten mit MW \> 10 kDa, die in der Schwerphase abgeschieden werden).

#### Zellaufschluss / Hochdruckhomogenisator {#zellaufschluss-hochdruckhomogenisator}

###### Überblick {#überblick-30-.unnumbered}

Die Einheit „Zellaufschluss“ (*Cell Lysis*) bildet die Freisetzung intrazellulärer Produkte (rekombinante Proteine, PHB, Pigmente, DNA) durch mechanischen, chemischen oder enzymatischen Aufschluss von Zellen ab. Zur Berechnung der Freisetzung in Abhängigkeit von der Anzahl der Durchgänge und vom Betriebsdruck wird das Freisetzungsmodell erster Ordnung nach Hetherington verwendet:



\[
R=1-\exp\!\bigl(-k\,N\,P^{\alpha}\bigr)
\]


Dabei ist $N$ die Anzahl der Durchgänge und $P$ der Betriebsdruck. Die Geschwindigkeitskonstante $k$ und der Druckexponent $\alpha$ können vom Benutzer angepasst werden (die Standardwerte zielen auf die kommerzielle Homogenisierung von Hefe und E. coli bei 60–100 MPa).

###### Aufteilung der Ströme {#aufteilung-der-ströme-.unnumbered}

Jede Komponente wird auf einen Austritt „Lysat“ (zellfreier Überstand) und einen Austritt „Trümmer“ (unaufgeschlossene oder teilweise aufgeschlossene Zellen und Zellwände) aufgeteilt. Die Standardwerte werden aus der Molmasse abgeleitet: Makromoleküle (MW \> 5 kDa) folgen der Freisetzungskurve nach Hetherington; kleine gelöste Stoffe diffundieren frei und gehen vollständig in das Lysat; die als **Biomasse** gekennzeichnete Komponente wird vollständig in den Trümmerstrom geleitet. Sie können jeden Anteil ausdrücklich überschreiben.

###### Anschlüsse {#anschlüsse-14-.unnumbered}

- **Zellbrühe (Eintritt)**: Zellsuspension aus der Zentrifuge oder dem Bioreaktor.

- **Lysat (Austritt)**: zellfreie Fraktion mit dem freigesetzten intrazellulären Inhalt.

- **Trümmer (Austritt)**: ganze oder teilweise Zellen sowie nicht freigesetztes Material.

###### Eingabeparameter {#eingabeparameter-18-.unnumbered}

- Technology (HighPressureHomogenizer / BeadMill / Chemical / Enzymatic / Osmotic / Ultrasound), Anzahl der Durchgänge (*Number of Passes*), Betriebsdruck (*Operating Pressure*), Hetherington k und α, Biomassekomponente (*Biomass Compound*), Default Release Fraction, Tabelle „Release“ je Komponente.

- **Spezifisch für Ultraschall** (wenn Technology = Ultrasound): Acoustic Power Density P $_{a}$ (W/mL), Sonication Time t (s), Geschwindigkeitskonstante k $_{u}$ , Leistungsexponent β.

###### Ultraschallmodus {#ultraschallmodus-.unnumbered}

Wenn die Technologie auf **Ultraschall** (*Ultrasound*) gesetzt ist, wechselt die Freisetzungskurve von der Druck-Durchgangs-Korrelation nach Hetherington zu einem kinetischen Gesetz der akustischen Kavitation, das von der Beschallungsdauer und der akustischen Leistungsdichte bestimmt wird:



\[
R_{u}=1-\exp\!\bigl(-k_{u}\,P_{a}^{\beta}\,t\bigr)
\]


Dabei ist $P_{a}$ die akustische Leistungsdichte (W/mL), t die gesamte Beschallungsdauer (s), und k $_{u}$ , β sind empirische Anpassungsparameter (die Standardwerte 0.008 und 1.2 zielen auf die Sonde-Beschallung mäßig widerstandsfähiger mikrobieller Zellen im Labormaßstab). Alle übrigen Abläufe (Aufteilung der Ströme, molmassenbasierte Standardfreisetzung, Überschreibungen je Komponente und Leitung der Biomasse) sind mit den mechanischen Modi identisch, sodass dieselben Austritte „Lysat“ und „Trümmer“ und dieselbe Freisetzungstabelle gelten.

###### Ergebnisse {#ergebnisse-12-.unnumbered}

- Massenströme von Zulauf, Lysat und Trümmern; intrinsische Freisetzung R (%): bei den mechanischen Modi als *Hetherington R* und bei der Beschallung als *Ultrasound R* bezeichnet; gesamte Freisetzung der Makromoleküle (%).

#### Querstrom-Ultrafiltration / Diafiltration (UF/DF) {#querstrom-ultrafiltration-diafiltration-ufdf}

###### Überblick {#überblick-31-.unnumbered}

Die Einheit „Querstrom-UF/DF“ (*Crossflow UF/DF*) konzentriert einen flüssigen Strom oder tauscht dessen Puffer aus, und zwar mit einer Membran, die durch Siebkoeffizienten je Komponente $\sigma_{i}\in[0,1]$ beschrieben wird (0 = vollständig zurückgehalten, 1 = frei durchlässig). Es werden zwei Betriebsmodi unterstützt.

- **Konzentration**: Das Retentatvolumen wird um einen vom Benutzer gesetzten Volumenkonzentrationsfaktor VCF (Zulaufvolumen / Retentatvolumen) verringert. Für jede Komponente gilt $\dot{m}_{ret,i}/\dot{m}_{feed,i}=VCF^{-\sigma_{i}}$ .

- **Diafiltration bei konstantem Volumen**: N Diavolumina Puffer werden bei konstantem Retentatvolumen ausgetauscht. $\dot{m}_{ret,i}/\dot{m}_{in,i}=\exp\!\bigl(-N\cdot(1-\sigma_{i})\bigr)$ .

###### Standardwerte der Siebkoeffizienten {#standardwerte-der-siebkoeffizienten-.unnumbered}

Die vorgeschlagenen σ-Werte richten sich nach der Molmasse: MW \< 200 Da → σ = 1 (frei durchlässig); 200–1000 Da → σ = 0.5 (mittlere Molmasse); \> 1000 Da → σ = 0 (zurückgehalten). Sie können jeden Wert für jede Komponente überschreiben.

###### Anschlüsse {#anschlüsse-15-.unnumbered}

- **Zulauf (Eintritt)**.

- **Diafiltrationspuffer (Eintritt, optional)**: nur im DF-Modus sinnvoll; seine Zusammensetzung wird dem Retentatpool hinzugefügt, bevor das Siebgesetz angewendet wird.

- **Retentat (Austritt)**: konzentriertes Produkt.

- **Permeat (Austritt)**: durch die Membran getretene Flüssigkeit und entfernte gelöste Stoffe.

###### Eingabeparameter {#eingabeparameter-19-.unnumbered}

- Betriebsmodus (*Operating Mode*), VCF, Diavolumes, Default σ, Permeate Flux (kg/m²/s), Transmembrandruck (*Transmembrane Pressure*); Tabelle der σ-Werte je Komponente.

###### Ergebnisse {#ergebnisse-13-.unnumbered}

- Massenströme von Zulauf, Puffer, Retentat und Permeat; Effective VCF; Required Membrane Area (aus dem Fluss berechnet).

###### Dynamische Modi für Konzentration und Diafiltration {#dynamische-modi-für-konzentration-und-diafiltration-.unnumbered}

Zwei zusätzliche Betriebsmodi, **ConcentrationDynamic** und **DiafiltrationDynamic**, integrieren die Chargenbilanz im Zeitbereich mit einem Abfall des Flusses nach der Kuchenfiltration von Hermia, J(t) = J $_{0}$ / (1 + t/τ), wobei der einzige Foulingparameter` FoulingHalfLife_s` den Wert τ festlegt (bei 0 ist das Fouling deaktiviert, und man erhält eine Integration mit konstantem Fluss). Eine vom Benutzer gesetzte` MembraneArea_m2` schließt die Bilanz dV/dt = −J·A/ρ; die Retentatmasse jeder Komponente folgt dm $_{i}$ /dt = −σ $_{i}$ ·J·A·c $_{i}$ und nähert sich für t → ∞ dem klassischen analytischen Grenzwert VCF $^{1-\sigma_{i}}$ . In der dynamischen Diafiltration wird V $_{ret}$ konstant gehalten, während frischer Puffer das Permeat ersetzt, bis die Zielgröße` Diavolumes` erreicht ist. Wenn einer der beiden dynamischen Modi aktiv ist, zeigt der Reiter „Parameter“ die Schaltflächen **Ergebnisse und Diagramme…** und **Zeitreihen exportieren…** (*Export Time Series…*), die einen OxyPlot-Dialog öffnen, mit Reitern für Fluss und Volumen, VCF und Diavolumina, Konzentrationen je Komponente, einem freien Reiter „Benutzerdefiniert“ zum Auswählen und Darstellen sowie einem Raster „Datentabelle“ (*Data Table*), dazu den Export als CSV und PNG. Die älteren Modi **Concentration** und **DiafiltrationConstantVolume** bleiben unverändert erhalten und liefern dieselben Austrittsströme wie frühere Versionen.

#### Chromatographie

###### Überblick {#überblick-32-.unnumbered}

Die Einheit „Chromatographie“ bildet eine Festbettsäule mit Bindung nach Langmuir ab. Es stehen zwei Betriebsmodi und fünf Chemievorgaben zur Verfügung.

- **Bind-Elute**: Die Zielstoffe binden bei der Beladung an das Harz und werden bei der Elution im Produkt gewonnen.

- **Flow-Through**: Die Verunreinigungen binden; das Produkt fließt unzurückgehalten hindurch.

- **Chemievorgaben**: IonExchange, Affinity, HIC (hydrophobe Interaktion), SizeExclusion, MixedMode.

###### Modell {#modell-1-.unnumbered}

Jeder Komponente wird ein Anteil **RecoveryToProduct** zugewiesen. Die molmassenbasierten Standardwerte kehren sich mit dem Betriebsmodus um: Bei Bind-Elute binden Makromoleküle und eluieren in das Produkt; bei Flow-Through binden Makromoleküle und bleiben auf der Säule, während das Produkt hindurchfließt. Eine **dynamische Bindungskapazität** (g/L Harz) ergibt zusammen mit dem Säulenvolumen die insgesamt bindbare Masse je Zyklus. Das Beladungsverhältnis = Masse der Makromoleküle im Zulauf ÷ (DBC × CV) wird ausgewiesen, und die Einheit setzt **Saturated = YES**, wenn es 1.0 übersteigt. Damit wird der Benutzer darauf hingewiesen, dass die Säulenkapazität überschritten wurde und die Ausbeuteberechnungen zu optimistisch sind.

###### Anschlüsse {#anschlüsse-16-.unnumbered}

- **Zulauf (Eintritt)**: Beladungsstrom.

- **Produkt (Austritt)**: Eluat (BindElute) oder Durchlauf (FlowThrough).

- **Abfall (Austritt)**: Durchlauf-, Strip- und Regenerationsfraktionen zusammengefasst.

###### Eingabeparameter {#eingabeparameter-20-.unnumbered}

- Betriebsmodus (*Operating Mode*), Chemistry, Column Volume, Dynamic Binding Capacity, Default Recovery to Product, Tabelle „Recovery“ je Komponente.

###### Ergebnisse {#ergebnisse-14-.unnumbered}

- Massenströme von Zulauf, Produkt und Abfall; Target Recovery (%), Load Ratio, Kennzeichen Saturated.

###### Thomas-Durchbruchskurve (dynamischer Modus) {#thomas-durchbruchskurve-dynamischer-modus-.unnumbered}

Ein dritter Betriebsmodus, **BindElute_Dynamic**, ersetzt die Prüfung des Beladungsverhältnisses im Gleichgewicht durch eine analytische Thomas-Durchbruchskurve für den Beladungsschritt:


\[
\frac{C}{C_{0}}=\frac{1}{1+\exp\left(\frac{k_{Th}}{Q}\left(q_{max}\,m_{resin}-C_{0}\,Q\,t\right)\right)}
\]


Dabei ist k $_{Th}$ die Thomas-Geschwindigkeitskonstante (`ThomasRateConstant_Lgs`, L/(g·s)), q $_{max}$ verwendet den Eintrag` DynamicBindingCapacity_gL` erneut, m $_{resin}$ = V $_{col}$ ·ρ $_{resin}$ (mit` ResinDensity_gL`), und Q sowie C $_{0}$ werden aus dem Zulauf der Zielkomponente (MW \> 5 kDa) abgeleitet.` LoadingTime_s` = 0 wählt automatisch eine Dauer, die ≈ 99 % Sättigung erreicht. Die Routine erzeugt 500 Stützstellen für t, Bettvolumina Q·t/V $_{col}$ , C/C $_{0}$ , die kumulierte Beladung q $_{loaded}$ (t) und den Durchbruchanteil. Der Reiter „Parameter“ zeigt die Schaltflächen **Ergebnisse und Diagramme…** und **Zeitreihen exportieren…** (*Export Time Series…*), die einen OxyPlot-Dialog öffnen, mit einem Reiter „Durchbruchskurve“ (C/C $_{0}$ über den Bettvolumina), einem Reiter „Kumulierte Beladung“, den Reitern „Benutzerdefiniert“ und „Datentabelle“ (*Data Table*) sowie dem Export als CSV und PNG. Die älteren Modi **BindElute** und **FlowThrough** bleiben unverändert.

#### Kristallisator

###### Überblick {#überblick-33-.unnumbered}

Der Kristallisator teilt einen flüssigen Strom anhand der Löslichkeit eines ausgewählten gelösten Stoffs in einem ausgewählten Lösungsmittel auf einen Austritt „Kristalle“ und einen Austritt „Mutterlauge“ auf. Es stehen drei Betriebsmodi zur Verfügung.

- **Kühlungskristallisation**: Die Austrittstemperatur wird vom Benutzer vorgegeben (typischerweise deutlich unter der Zulauftemperatur).

- **Verdampfungskristallisation**: Ein vom Benutzer gesetzter Verdampfungsanteil des Lösungsmittels wird entfernt, bevor die Löslichkeitsprüfung angewendet wird.

- **Antisolvent-Kristallisation**: Ein zweiter Eintritt (Antisolvent) wird mit dem Zulauf gemischt; die effektive Löslichkeit wird um den vom Benutzer gesetzten Faktor der Löslichkeitsminderung verringert.

###### Löslichkeit und Ausbeute {#löslichkeit-und-ausbeute-.unnumbered}

Die Löslichkeit des gelösten Stoffs im Lösungsmittel bei der Temperatur $T$ (in K) folgt der modifizierten Form nach Van’t Hoff und Apelblat



\[
C_{sat}(T)=A+B\,(T-298)+C\,(T-298)^{2}\quad[\mathrm{g\,solute/g\,solvent}]
\]


Die kristallisierte Masse ist $\max(0,\,\dot{m}_{solute,in}-C_{sat}\cdot\dot{m}_{solvent,eff})$ , wobei $\dot{m}_{solvent,eff}$ gegebenenfalls die Verdampfung berücksichtigt. Die mittlere Kristallgröße wird als Eingabe für die Auslegung nachgeschalteter Apparate ausgewiesen, geht aber nicht in die Berechnung der Ausbeute ein.

###### Löslichkeit aus dem Stoffdatenpaket {#löslichkeit-aus-dem-stoffdatenpaket-.unnumbered}

Wenn Solubility Source auf Stoffdatenpaket (*Property Package*) gesetzt ist, wird die obige Korrelation nicht verwendet. Die Sättigung ergibt sich dann aus dem Fest-Flüssig-Gleichgewicht des Stoffdatenpakets in der Lösung, so wie sie ist, mit allen Komponenten des Zulaufs und des Antisolvents:



\[
\ln\left(x_{1}\gamma_{1}\right)=-\frac{\Delta H_{fus}}{R\,T}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta C_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)
\]


Dabei sind $x_{1}$ und $\gamma_{1}$ der Stoffmengenanteil und der Aktivitätskoeffizient des gelösten Stoffs in der gesättigten Lösung, $T_{f}$ sein Schmelzpunkt, $\Delta H_{fus}$ seine Schmelzenthalpie und $\Delta C_{p}$ die Differenz der Wärmekapazitäten von Flüssigkeit und Feststoff am Schmelzpunkt. Für den gelösten Stoff werden ein Schmelzpunkt und eine Schmelzenthalpie benötigt.

Bei dieser Option laufen die drei Modi bei der Betriebstemperatur (*Operating Temperature*), der Faktor Antisolvent Solubility Reduction wird nicht gelesen, und die Lösungsmittelkomponente (*Solvent Compound*) wird nur im Verdampfungsmodus benötigt. Es kristallisiert nur der ausgewählte gelöste Stoff; wenn eine andere Komponente in der Mutterlauge über ihrer eigenen Löslichkeit liegt, wird eine Warnung angezeigt. Der Austritt „Kristalle“ wird als feste Phase geschrieben, sodass die Wärmeleistung (*Heat Duty*) die Kristallisationswärme enthält. Das Werkzeug „Löslichkeit und Lösungsmittel-Screening“ (*Solubility and Solvent Screening*) verwendet dieselbe Berechnung.

Wenn der gelöste Stoff eine Liste fester Formen (Polymorphe) besitzt, die in der Gruppe „Feststoff“ des Komponenteneditors eingegeben wird, wählt das Feld Crystal Form die Form, die kristallisiert; das kann auch eine metastabile sein. Bleibt das Feld leer, werden die Schmelzdaten der Komponente verwendet. Die Ergebnisse nennen die Form, die bei der Betriebstemperatur stabil ist. Die Wärmeleistung verwendet in beiden Fällen die Schmelzdaten der Komponente.

###### Anschlüsse {#anschlüsse-17-.unnumbered}

- **Zulauf (Eintritt)**: übersättigte oder sättigbare Lösung.

- **Antisolvent (Eintritt, optional)**: wird nur im Antisolvent-Modus verwendet.

- **Kristalle (Austritt)**: kristallines festes Produkt.

- **Mutterlauge (Austritt)**: gesättigter Rest mit restlichem gelösten Stoff, Lösungsmittel und Verunreinigungen.

###### Eingabeparameter {#eingabeparameter-21-.unnumbered}

- Mode, Solubility Source (Correlation oder Stoffdatenpaket), Crystal Form, Gelöste Komponente (*Solute Compound*), Lösungsmittelkomponente, Betriebstemperatur, Apelblat-Konstanten A/B/C, Evaporation Fraction, Antisolvent Solubility Reduction, Mean Crystal Size.

###### Ergebnisse {#ergebnisse-15-.unnumbered}

- C $_{sat}$ bei der Betriebstemperatur, gelöster Stoff im Zulauf, kristallisierte Masse, Masse der Mutterlauge, Kristallisationsausbeute (%), Übersättigungsverhältnis des Zulaufs, Kristalle in der Suspension (Gew.-%), Wärmeleistung und, wenn das Stoffdatenpaket die Löslichkeitsquelle ist, der Stoffmengenanteil und der Aktivitätskoeffizient des gelösten Stoffs bei Sättigung sowie die Sättigungstemperatur der Lösung.

#### Biogasaufbereitung

###### Überblick {#überblick-34-.unnumbered}

Die Biogasaufbereitung (*Biogas Upgrader*) verarbeitet einen Rohbiogasstrom (typischerweise 50–65 % CH $_{4}$ , 35–50 % CO $_{2}$ , Spuren von H $_{2}$ S und Wasser) zu erneuerbarem Erdgas (RNG) in Einspeisequalität. Es stehen vier Aufbereitungstechnologien zur Auswahl, die jeweils typische Abscheidegrade und CH $_{4}$ -Schlupfverluste vorbelegen: WaterScrubbing, Aminabsorption, Druckwechseladsorption (PSA) und MembraneSeparation.

###### Modell {#modell-2-.unnumbered}

Ein zweistufiges algebraisches Modell teilt jede Komponente auf einen Austritt „Aufbereitetes Gas (RNG)“ und einen Austritt „Abgas“ auf:

- **H $_{2}$ S-Feinreinigung**: ZnO-Bett oder Laugenwäsche; Standardabscheidegrad 99 %.

- **CO $_{2}$ -Grobabscheidung**: technologiespezifischer Abscheidegrad; der damit verbundene CH $_{4}$ -Verlust wird in das Abgas geleitet.

- **H $_{2}$ O-Feinreinigung**: optionaler Trocknungsschritt; Standardabscheidegrad 98 %.

- Inertgase (N $_{2}$ , O $_{2}$ ) werden standardmäßig in den aufbereiteten Strom mitgeführt.

###### Anschlüsse {#anschlüsse-18-.unnumbered}

- **Biogas (Eintritt)**: Rohbiogas, typischerweise aus dem Anaeroben Faulbehälter.

- **Aufbereitetes Gas / RNG (Austritt)**: Methan in Einspeisequalität (typischerweise \> 95 % CH $_{4}$ ).

- **Abgas (Austritt)**: CO $_{2}$ , H $_{2}$ S, Wasser und verlorenes CH $_{4}$ .

###### Eingabeparameter {#eingabeparameter-22-.unnumbered}

- Technology, H $_{2}$ S Removal, CO $_{2}$ Removal, CH $_{4}$ Loss, H $_{2}$ O Removal, Target CH $_{4}$ Purity (nur zur Ausgabe), Komponentenrollen für CH $_{4}$ , CO $_{2}$ , H $_{2}$ S, H $_{2}$ O, N $_{2}$ .

###### Ergebnisse {#ergebnisse-16-.unnumbered}

- Massenströme von Zulauf, aufbereitetem Gas und Abgas; Massenanteil von CH $_{4}$ im aufbereiteten Gas; CH $_{4}$ -Ausbeute (%).

###### Praktische Hinweise {#praktische-hinweise-6-.unnumbered}

- Die Aminabsorption bietet die höchste CO $_{2}$ -Abscheidung (\> 99 %) bei minimalem CH $_{4}$ -Schlupf (\< 0.2 %), hat aber die höchsten Kosten für die thermische Regeneration. PSA- und Membransysteme sind einfacher und im Betrieb günstiger, lassen aber 2–3 % CH $_{4}$ in das Abgas durch; dieses wird oft verbrannt oder zu einem nachgeschalteten Oxidator zurückgeführt.

#### Alkoholfermenter {#sec:alcoholic_fermenter}

##### Überblick {#überblick-35}

Der **Alkoholfermenter** (*Alcoholic Fermenter*) bildet die Fermentation von Zuckerrohrmost in einer brasilianischen Destillerie über Ausbeuten ab, so wie die Anlage selbst sie bilanziert. Er invertiert die Saccharose, verbraucht einen vorgegebenen Anteil der gesamten reduzierenden Zucker (ART, *açúcares redutores totais*) und leitet den verbrauchten Zucker in vorgegebenen Anteilen zu Ethanol, Glycerin, Hefe, Essigsäure und höheren Alkoholen, während der Rest des verbrauchten Zuckers zu Milchsäure geht, die für die bakterielle Kontamination steht. Die Maische und das Gas verlassen den Block bei der Gärtemperatur, und die Wärme, die die Gärbottiche abgeben müssen, um bei dieser Temperatur zu bleiben, geht in einen Energiestrom.

Der Block gehört zur Patreon-Edition für Premium+-Mitglieder, und die Objektpalette führt ihn unter Zucker und Ethanol (*Sugar and Ethanol*) auf.

##### Anschlüsse







| **Anschluss** | **Typ** | **Beschreibung** |
|:---|:---|:---|
| Must | Stoffstrom-Eintritt | Der Zuckerrohrmost (Saft, Melasse oder eine Mischung) |
| Nutrients or Yeast | Stoffstrom-Eintritt | Optional: Ammoniak, Nährstoffe oder die aufbereitete Hefe, die zurückkommt |
| Wine | Stoffstrom-Austritt | Die vergorene Flüssigkeit |
| Gas (CO2) | Stoffstrom-Austritt | Das Kohlendioxid mit dem Ethanol und Wasser, das es mitführt |
| Abgeführte Wärme (*Heat Removed*) | Energiestrom-Austritt | Optional: die Kühlleistung der Gärbottiche |



##### Komponenten

Der Block findet jede Komponente über ihre CAS-Nummer und, wenn die CAS-Nummer nicht passt, über ihren Namen: Wasser, Saccharose, Glucose, Fructose, Ethanol, Kohlendioxid, Ammoniak, Glycerin, Essigsäure und Milchsäure. Eine Komponente, deren Name “yeast” enthält (oder deren CAS-Nummer mit BIO-YEAST beginnt), ist die Hefe, und die höheren Alkohole sind eine einzige Komponente, die für das Fuselöl steht. Wenn Sie die Komponente für höhere Alkohole (*Higher Alcohol Compound*) auf automatisch lassen, nimmt der Block die erste, die er unter Isoamylalkohol, 2-Methyl-1-butanol, Isobutanol und 1-Propanol findet.

Die Simulation muss Wasser, Ethanol, Kohlendioxid und Glucose oder Fructose enthalten. Jedes Produkt mit einem Anteil über null muss ebenfalls in der Simulation sein, wenn Sie also ein Produkt nicht wollen, setzen Sie seinen Anteil auf null. Der Stickstoff der Hefe (und jedes Produkts mit Stickstoff) stammt aus Ammoniak. Wenn die Simulation kein Ammoniak enthält, aber die organischen Nichtzuckerstoffe des Zuckerrohrs aus dem Zuckerpaket, nimmt der Block den Stickstoff der Hefe massebezogen aus den Nichtzuckerstoffen.

##### Modell

###### Inversion:

Der vorgegebene Anteil der Saccharose nimmt Wasser auf und wird zu Glucose und Fructose:


\[
\mathrm{C_{12}H_{22}O_{11} + H_2O \rightarrow C_6H_{12}O_6\ (glucose) + C_6H_{12}O_6\ (fructose)}
\]


###### Verbrauch:

Der Block verbraucht den vorgegebenen Anteil der Glucose und Fructose im Verhältnis ihrer Ströme. Das zugeführte ART ist die Hexose des Zulaufs nach der Inversion, auf Hexosebasis (C$_6$H$_{12}$O$_6$).

###### Verbleib des verbrauchten Zuckers:

Jedes Produkt $p$ erhält seinen Anteil $s_p$ der verbrauchten Hexose, und die Milchsäure nimmt das, was die anderen Anteile übrig lassen:


\[
s_{\mathrm{lactic}} = 1 - s_{\mathrm{ethanol}} - s_{\mathrm{glycerol}} - s_{\mathrm{yeast}} - s_{\mathrm{acetic}} - s_{\mathrm{higher\ alcohols}}
\]


Jeder Reaktionsweg wandelt die Hexose nur mit Kohlendioxid und Wasser (und Ammoniak für den Stickstoff) in sein Produkt um, ohne Sauerstoff, wie es bei einer anaeroben Fermentation geschieht. Die Mole Produkt pro Mol Hexose bewahren die Elektronen des Zuckers:


\[
\gamma_p = 4C + H - 2O - 3N, \qquad
\nu_p = \frac{24}{\gamma_p}, \qquad
\nu_{\mathrm{CO_2}} = 6 - \nu_p C, \qquad
\nu_{\mathrm{H_2O}} = \frac{12 + 3\nu_p N - \nu_p H}{2}
\]


wobei $C$, $H$, $O$ und $N$ die Atome des Produkts sind und 24 der Reduktionsgrad der Hexose ist. Ethanol ergibt die Gleichung von Gay-Lussac, C$_6$H$_{12}$O$_6$ $\rightarrow$ 2 C$_2$H$_5$OH + 2 CO$_2$; Glycerin ergibt 7 C$_6$H$_{12}$O$_6$ + 6 H$_2$O $\rightarrow$ 12 C$_3$H$_8$O$_3$ + 6 CO$_2$; Essigsäure nimmt 3 Mol und Milchsäure 2 Mol pro Mol Hexose, ohne Kohlendioxid. Die Hefe folgt ihrer Formel in der Komponentendatenbank, mit ihrem Stickstoff aus Ammoniak oder aus den Nichtzuckerstoffen.

###### Maische und Gas:

Der Block führt mit den Produkten einen Flash bei der Gärtemperatur und beim Eintrittsdruck abzüglich des Druckverlusts durch. Der Dampf geht zum Gasaustritt, sodass das Gas das Ethanol und das Wasser mitführt, die das Kohlendioxid mitnimmt, und die Flüssigkeit geht zur Maische.

###### Abgeführte Wärme:

Die Wärme, die die Gärbottiche verlässt, ist die Enthalpie des Zulaufs abzüglich der Enthalpie der Maische und des Gases, abzüglich der Reaktionswärme bei 25 $^\circ$C:


\[
Q_{\mathrm{removed}} = H_{\mathrm{in}} - H_{\mathrm{wine}} - H_{\mathrm{gas}} - \sum_i (n_i^{\mathrm{out}} - n_i^{\mathrm{in}})\,\Delta H_{f,i}
\]


Die Bildungsenthalpien der Zucker in Wasser und der flüssigen Produkte stammen aus den NBS-Tabellen der chemischen thermodynamischen Eigenschaften (Wagman et al., 1982), weil die Werte für das ideale Gas aus den Komponentendatenbanken aus Schätzungen stammen, die die Gärungswärme der Zucker verfehlen. Der Block bezieht jeden Wert auf den Referenzzustand des Stoffdatenpakets, sodass das Ergebnis mit den Enthalpien der Ströme übereinstimmt.

###### Größe der Bottiche:

Nach jeder Berechnung schätzt der Block die Bottiche für die CAD-Werkzeuge und die Kostenschätzung: Die Maische bleibt 8 Stunden in Bottichen, die zu 85 % gefüllt sind, mit bis zu 1500 m$^3$ je Bottich und einer Höhe von 1.2 Durchmessern.

##### Eingaben







| **Eingang** | **Standard** | **Beschreibung** |
|:---|:---|:---|
| Fermentation Temperature | 34 $^\circ$C | Temperatur der Maische und des Gases |
| Druckverlust (*Pressure Drop*) | 0 | Vom niedrigsten Eintrittsdruck |
| Sucrose Inversion | 100 % | Anteil der invertierten Saccharose |
| Consumption of the Total Reducing Sugars (ART) | 99.5 % | Anteil der verbrauchten Hexose |
| Ethanol (Fermentation Efficiency) | 90 % des ART | Anteil des verbrauchten ART, der zu Ethanol geht |
| Glycerol | 4 % des ART |  |
| Yeast Growth | 1.5 % des ART |  |
| Essigsäure | 0.4 % des ART |  |
| Higher Alcohols | 0.3 % des ART |  |
| Komponente für höhere Alkohole | automatisch | Die Komponente, die für das Fuselöl steht |



Mit den Standardwerten gehen 3.8 % des verbrauchten ART zu Milchsäure.

##### Ergebnisse

Ergebnisse anzeigen (*View Results*) zeigt das zugeführte, verbrauchte und in der Maische verbliebene ART; den Anteil, der zu Milchsäure ging; das erzeugte Ethanol, das theoretische Ethanol des zugeführten ART (0.511 kg pro kg ART) und die Gärausbeute, die das Verhältnis der beiden ist; den Ethanolgehalt der Maische und den Anteil des Ethanols, den das Gas mitführt; das Kohlendioxid und jedes gebildete Nebenprodukt; die abgeführte Wärme, pro kg verbrauchtes ART und pro kg erzeugtes Ethanol; und den Fehler der Massenbilanz. Das Diagramm Destination of the Consumed Sugars zeigt die Anteile auf einer logarithmischen Skala.

##### Einschränkungen

- Der Block arbeitet mit Ausbeuten. Er bildet weder die Kinetik, die Hemmung durch Ethanol noch das Wachstum der Hefe über die Zeit ab, sodass Sie die Ausbeuten aus der Anlage oder aus der Literatur vorgeben.

- Die Hefe, die aus den Zentrifugen zurückkommt, tritt über den zweiten Eintritt ein und verlässt den Block in der Maische. Der Block trennt sie nicht ab.

