# Ökobilanz (LCA)

#### Überblick

Die Erweiterung **Ökobilanz** (*Life Cycle Assessment*, LCA) führt die Bewertung der Umweltwirkungen chemischer Prozesse nach dem Rahmenwerk der ISO 14040/14044  durch. Sie automatisiert den Aufbau einer Sachbilanz (Life Cycle Inventory, LCI) aus dem konvergierten Fließbild von DWSIM, wendet die Charakterisierungsmethode CML 2001 baseline midpoint an  und normiert die Ergebnisse auf eine vom Benutzer definierte funktionelle Einheit.

#### Methodik der LCA {#sec:lca_method}

Das Rahmenwerk der ISO 14040 mit vier Phasen ist wie folgt umgesetzt:

##### Phase 1: Festlegung von Ziel und Untersuchungsrahmen

Wird im linken Bereich des LCA-Fensters konfiguriert:

- **Funktionelle Einheit**: Der Benutzer wählt einen Produktstrom und eine Menge (standardmäßig: 1 kg des größten Produktstroms).

- **Systemgrenze** (*System boundary*): von der Wiege bis zum Werkstor (schließt die vorgelagerte Herstellung der Rohstoffe ein) oder vom Werkstor bis zum Werkstor (nur der Prozess vor Ort).

- **Allokation** (*Allocation*): massenbasiert, wirtschaftlich oder energiebasiert bei Systemen mit mehreren Produkten.

- **Strommix** (*Electricity grid mix*): wählbar aus 20 Profilen von Ländern bzw. Regionen.

##### Phase 2: Sachbilanz (LCI)

Die Sachbilanz wird automatisch aus dem Graphen des Fließbilds aufgebaut. Die folgenden Arten von Strömen werden erkannt:









Grundoperationen ohne Wärmeleistung (Ventile, Mischer, Teiler, Feststoff- bzw. Komponentenabscheider, Blenden, Produktmischer usw.) werden automatisch übersprungen.

###### Zuordnung der Komponenten

Jede Komponente eines Zulaufstroms wird der eingebetteten Datenbank mit Emissionsfaktoren (etwa 50 gängige Prozesschemikalien) zugeordnet, wobei die CAS-Nummer der primäre Schlüssel und der Name der Komponente der Ersatz ist. Die Emissionsfaktoren stellen die Wirkungen von der Wiege bis zum Werkstor je Kilogramm hergestellter Substanz dar und stammen aus ecoinvent 3.9  und GREET 2023 .

###### Emissionen der Betriebsmittel

Emissionsfaktoren für Strom liegen für 20 Strommixe von Ländern bzw. Regionen auf Basis von IEA-Daten  vor. Für das Heizen wird ein erdgasbefeuerter Industriekessel mit einem thermischen Wirkungsgrad von 85 % angenommen ($0.217$ kg CO$_2$-eq/kWh$_{\mathrm{th}}$ einschließlich der vorgelagerten Wirkungen). Die Emissionen des Kühlens werden aus dem Stromverbrauch von Zugkühltürmen abgeleitet ($\sim$<!-- -->0.02 kWh$_e$/kWh$_{\mathrm{th}}$).

###### Raffineriegrundoperationen {#sec:lca_refinery}

Die 11 Shortcut-Raffineriegrundoperationen aus dem Paket *Refining Unit Operations* emittieren oder verbrauchen Betriebsmittel, die beim Aufbau der Sachbilanz automatisch erfasst werden:

- **Wasserstoffverbraucher**: Die Einheiten HDS und Hydrocracker melden ihren Wasserstoffverbrauch über `Results.H2Consumption­KgPerS`. Dieser wird als Eintrag der Sachbilanz vom Typ *Rohstoff* mit CAS 1333-74-0 hinzugefügt, sodass die Umweltbelastung der industriellen H$_2$-Herstellung von der Wiege bis zum Werkstor diesen Einheiten zugerechnet werden kann.

- **Endotherme Reaktoren mit befeuerten Erhitzern**: Der katalytische Reformer, die Isomerisierung und der Delayed Coker melden eine Wärmeleistung des Zulauferhitzers über `Results.HeaterDuty`. Diese wird als Eintrag der Sachbilanz vom Typ *Heizen* hinzugefügt und verwendet den Emissionsfaktor des Erdgaskessels.

- **Direkte Emissionen des FCC-Regenerators**: Der Fluid-Catalytic-Cracker verbrennt Koks auf dem regenerierten Katalysator. Die CO$_2$-Emissionen werden aus $m_{\mathrm{coke}} \times 0.85 \times (44/12)$ berechnet (unter der Annahme, dass der Koks $\sim$<!-- -->85 Gew.- % Kohlenstoff enthält) und die SO$_2$-Emissionen aus $m_{\mathrm{coke}} \times w_{\mathrm{S,coke}} \times (64/32)$. Beide werden als Einträge vom Typ *DirectEmission* gekennzeichnet.

- **Restgas der Claus-Anlage**: Der nicht zurückgewonnene Anteil des zugeführten H$_2$S wird als abgefackelt angenommen und erzeugt SO$_2$. Das SO$_2$ im Restgas wird berechnet als $m_{\mathrm{H_2S}}(1 - \eta_{\mathrm{rec}}) \times (64/34)$.

- **Kühlung bei Alkylierung und Hydrocracker**: Die exotherme Reaktionswärme wird als Bedarf an Kühlmedium behandelt (Emissionsfaktor eines Zugkühlturms).

- **Aminumwälzpumpe**: Der Strombedarf wird mit $\sim$<!-- -->2 kW/(L/s) des Aminvolumenstroms geschätzt, der von `Results.AmineCirculationLPerS` gemeldet wird.

- **Rohölofen der Shortcut-CDU**: Die Wärmeleistung des befeuerten Erhitzers wird mit $\sim$<!-- -->300 kJ/kg Rohölzulauf angenähert (ein typischer Wärmebedarf der atmosphärischen Destillation) und als Eintrag für Heizmedium behandelt.

- **Passive Einheiten**: Der Produktmischer hat keinen Energie- oder Emissionsbeitrag und wird übersprungen.

###### Sensitivität der Sachbilanz bei PNA-Berücksichtigung

Die oben genannten Einträge für Wasserstoff, Koks und befeuerte Erhitzer werden aus den Ergebnissen des Raffinerieblocks berechnet und übernehmen daher jede durch PNA bedingte Modulation der zugrunde liegenden Ausbeuten (siehe den Unterabschnitt *PNA-Aware Yield Modulation* im Kapitel zu den Refining Unit Operations). Insbesondere erhöht ein aromatenreicher Zulauf zum Hydrocracker oder zur HDS `H2ConsumptionKgPerS` und damit die Belastung durch den Rohstoff H$_2$ im Vergleich zu einem paraffinischen Zulauf bei gleichem Durchsatz. Ein aromatenreicher Zulauf zum Coker oder zum FCC erhöht die Koksausbeute und die damit verbundenen Emissionen des Regenerators oder der Kokshandhabung. Es ist keine zusätzliche Konfiguration erforderlich: Die Sachbilanz der LCA wird bei jedem Lauf aus den aktuellen `Results` jedes Blocks neu aufgebaut.

###### Bio-Grundoperationen {#sec:lca_bio}

Die sechs Grundoperationen der Bio- bzw. Biotechnologie werden am Klassennamen erkannt (unabhängig von `ObjectType`, da sie von allgemeinen Basisklassen für Reaktoren bzw. Grundoperationen erben) und an einen eigenen Handler für Bioprozesse weitergeleitet. Ihre Emissionen und ihr Bedarf an Betriebsmitteln werden wie folgt erfasst:

- **Bioreaktor**: Die Netto-Wärmeleistung `Result_Q_duty_kW` (berechnet aus der Wärmebilanz des Stoffwechsels und der thermischen Betriebsart) wird je nach Vorzeichen entweder als Eintrag *Heizen* oder *Kühlen* hinzugefügt. Bei aerober Fermentation ist das typischerweise Kühlen, weil die Oxidation im Stoffwechsel exotherm ist ($\sim$<!-- -->450 kJ/mol O$_2$). Der Strom für Rühren und Belüftung wird mit $\sim$<!-- -->1 kW/m$^3$ Arbeitsvolumen geschätzt (übliche Auslegungsbasis für Rührkessel-Bioreaktoren).

- **Anaerober Faulbehälter**: Die Wärmeleistung, um die mesophile ($\sim$<!-- -->35 °C) oder thermophile ($\sim$<!-- -->55 °C) Betriebstemperatur zu halten, wird aus `Result_Q_duty_kW` entnommen. Die Ausgabe von biogenem CO$_2$ (`Result_CO2_kgs`) wird als *DirectEmission* mit CAS 124-38-9 gekennzeichnet. Der Charakterisierungsfaktor für Biogenes ist nach ISO 14067 üblicherweise null, aber der Strom wird aus Gründen der Transparenz aufgeführt. Der Strom für das Mischen wird mit $\sim$<!-- -->0.2 kW/m$^3$ geschätzt.

- **Biomasse-Vorbehandlung**: Die Wärmeleistung skaliert mit dem Massenstrom des Zulaufs über eine technologiespezifische spezifische Energie (DiluteAcid 500 kJ/kg, SteamExplosion 1500 kJ/kg, Alkaline 300 kJ/kg, Organosolv 800 kJ/kg). Der Chemikalienverbrauch wird als Eingang vom Typ *Rohstoff* mit seinem vorgelagerten Emissionsfaktor von der Wiege bis zum Werkstor hinzugefügt: 1 Gew.- % H$_2$SO$_4$ bei DiluteAcid (CAS 7664-93-9), 2 Gew.- % NaOH bei Alkaline (CAS 1310-73-2) oder 5 % von 0.5 kg/kg Ethanol als Ergänzung bei Organosolv (CAS 64-17-5).

- **Zellaufschluss**: Der Strombedarf hängt von der Technologie ab: Der Hochdruckhomogenisator verbraucht $0.0005 \times\mathrm{passes}\times
      p_{\mathrm{MPa}}$ kWh/kg (das ergibt $\sim$<!-- -->0.08 kWh/kg bei 2 Durchgängen und 80 MPa), die Perlmühle $\sim$<!-- -->0.1 kWh/kg, und Ultraschall verbraucht `Ultrasound_PowerDensity_WmL` direkt skaliert mit dem Durchfluss. Die chemischen, enzymatischen und osmotischen Betriebsarten haben einen vernachlässigbaren direkten Energiebedarf.

- **Biogasaufbereitung**: Strom und Wärme in Abhängigkeit von der Technologie (je kg Rohbiogas):

  - *WaterScrubbing*: 0.25 kWh$_e$/kg, keine Wärme.

  - *Amine*: 0.15 kWh$_e$/kg + 0.6 kWh$_{\mathrm{th}}$/kg (Regenerator).

  - *PSA*: 0.30 kWh$_e$/kg.

  - *MembraneSeparation*: 0.20 kWh$_e$/kg.

  Der CH$_4$-Schlupf (aus `CH4LossFraction`) wird als *DirectEmission* mit CAS 74-82-8 hinzugefügt, um seine Wirkung von GWP$_{100}$ = 28 zu erfassen, die der Hotspot einer LCA der Biogasaufbereitung ist.

- **CFB-Schnellpyrolyse**: Die Sachbilanz wird nach der Betriebsart der Sandzufuhr (`SandMode`) aufgeteilt:

  - Im Modus *External* wird die Netto-Pyrolyseleistung `Result_PyrolysisDuty_kW` von einer externen Wärmequelle geliefert (Erdgaskessel oder Hochtemperatur-Betriebsmittel- Sand) und als Eintrag *Heizen* hinzugefügt.

  - Im Modus *InternalCharCombustor* ist der Reaktor autotherm: Der Koks wird vor Ort verbrannt, um heißen Sand zu regenerieren. Es wird keine externe Wärme verbraucht, aber die Verbrennung erzeugt eine direkte Emission von biogenem CO$_2$, geschätzt mit $m_{\mathrm{CO_2}} = 3.12 \, m_{\mathrm{char}}$ (aus $m_{\mathrm{char}} = m_{\mathrm{biomass}} \times
            w_{\mathrm{char,yield}}$, unter der Annahme von $\sim$<!-- -->85 % Kohlenstoff im Koks und vollständiger Umsetzung zu CO$_2$). Biogenes CO$_2$ hat einen Charakterisierungsfaktor von 0 nach ISO 14067, wird aber aus Gründen der Transparenz aufgeführt.

  Beide Betriebsarten haben gemeinsam: den Strom für das Trägergasgebläse für den Fluidisierungsstrom aus N$_2$ ($\sim$<!-- -->0.05 kWh pro kg Biomassezulauf) und den Strom für die pneumatische Sandförderung ($\sim$<!-- -->0.02 kWh pro kg umgewälzter Sand, mit `Result_SandCirculation_kgps`). Der Reaktor wird ebenfalls vom Schutz gegen Doppelzählung erfasst.

Um eine Doppelzählung zu verhindern, überspringt der Scanner für Emissionen an den Reaktoraustritten im Aufbau der Sachbilanz jedes Objekt, dessen Klassenname zu einer Bio-Grundoperation passt. Deren Emissionen sind oben bereits ausdrücklich erfasst.

##### Phase 3: Wirkungsabschätzung (LCIA)

Die LCIA wendet die Methode CML 2001 baseline midpoint an . Für jede Wirkungskategorie $j$ wird die gesamte Wirkung berechnet als:


<a id="eq:lcia"></a>

\[
I_j = \sum_{i} m_i \times \mathrm{CF}_{i,j}\tag{1}
\]


wobei $m_i$ die jährliche Masse der Substanz $i$ (kg/Jahr) und $\mathrm{CF}_{i,j}$ der Charakterisierungsfaktor der Substanz $i$ in der Wirkungskategorie $j$ ist.

Die sieben Wirkungskategorien sind:







| **Kategorie** | **Abkürzung** | **Einheit** | **Referenzsubstanz** |
|:---|:---|:---|:---|
| Treibhauspotenzial | GWP$_{100}$ | kg CO$_2$-eq | CO$_2$ ($\mathrm{CF}=1$) |
| Versauerungspotenzial | AP | kg SO$_2$-eq | SO$_2$ ($\mathrm{CF}=1$) |
| Eutrophierungspotenzial | EP | kg PO$_4$-eq | PO$_4^{3-}$ |
| Ozonabbaupotenzial | ODP | kg CFC-11-eq | CFC-11 ($\mathrm{CF}=1$) |
| Photochemische Ozonbildung | POCP | kg C$_2$H$_4$-eq | Ethylen ($\mathrm{CF}=1$) |
| Humantoxizitätspotenzial | HTP | kg DCB-eq | 1,4-Dichlorbenzol |
| Abiotischer Ressourcenverbrauch (fossile Brennstoffe) | ADP$_{\mathrm{fossil}}$ | MJ | Energie fossiler Brennstoffe |



###### Treibhauspotenzial

Die Werte für GWP$_{100}$ folgen dem IPCC AR5 : CO$_2 = 1$, CH$_4 = 28$, N$_2$O $= 265$, CFC-11 $= 4660$, CFC-12 $= 10200$, HCFC-22 $= 1760$, CO $= 1.57$.

###### Normierung auf die funktionelle Einheit

Die gesamten jährlichen Wirkungen werden auf die funktionelle Einheit normiert:


<a id="eq:norm"></a>

\[
I_j^{\mathrm{FU}} = I_j \times \frac{m_{\mathrm{FU}}}{m_{\mathrm{product,annual}}}\tag{2}
\]


wobei $m_{\mathrm{FU}}$ die Masse der funktionellen Einheit (z. B. 1 kg) und $m_{\mathrm{product,annual}}$ die gesamte Jahresproduktion ist.

##### Phase 4: Auswertung

Die Form für die gesamte Anlage bietet:

- **Beitragsanalyse**: Aufschlüsselung aller Wirkungskategorien (GWP, AP, EP, ADP) je Grundoperation, mit prozentualen Beiträgen und Bestimmung der dominierenden Kategorie.

- **Bestimmung von Hotspots**: automatische Hervorhebung der 3 größten Beiträge für *jede* Wirkungskategorie.

- **Sensitivität gegenüber dem Strommix**: Benutzer können die Region des Strommixes ändern und erneut ausführen, um die Auswirkung auf die Ergebnisse zu beurteilen.

- **KI-gestützte Auswertung**: von einem LLM erzeugte fachkundige Analyse der Ergebnisse mit Empfehlungen zur Verbesserung.

#### Normierung und Gewichtung {#sec:lca_normweight}

Charakterisierte Wirkungen können normiert und zu einem einzigen Wert aggregiert werden.

###### Normierung

Normierte Wirkungen werden berechnet als:


<a id="eq:lca_norm"></a>

\[
I_j^{\mathrm{norm}} = \frac{I_j^{\mathrm{FU}}}{R_j}\tag{3}
\]


wobei $R_j$ der Weltreferenzwert nach CML 2001 für die Wirkungskategorie $j$ ist (weltweite Gesamtsumme, Jahr 2000):







| **Kategorie** | **Referenzwert**        | **Einheit**              |
|:--------------|:------------------------|:-------------------------|
| GWP           | $4.22 \times 10^{13}$ | kgCO$_2$-eq/Jahr       |
| AP            | $2.39 \times 10^{11}$ | kgSO$_2$-eq/Jahr       |
| EP            | $1.58 \times 10^{11}$ | kgPO$_4$-eq/Jahr       |
| ODP           | $2.27 \times 10^{8}$  | kgCFC-11-eq/Jahr         |
| POCP          | $3.68 \times 10^{10}$ | kgC$_2$H$_4$-eq/Jahr |
| HTP           | $2.58 \times 10^{12}$ | kgDCB-eq/Jahr            |
| ADP           | $3.80 \times 10^{14}$ | MJ/Jahr                  |



###### Gewichtung

Der gewichtete Einzelwert ist:


<a id="eq:lca_single"></a>

\[
S = \sum_j I_j^{\mathrm{norm}} \times \frac{w_j}{100}\tag{4}
\]


wobei $w_j$ die vom Benutzer vergebene Gewichtung (%) für die Kategorie $j$ ist. Die Standardgewichtungen sind: GWP = 30, HTP = 20, AP/EP/ODP/POCP/ADP = jeweils 10. Die Gewichtungen sind auf der Registerkarte Normierung und Gewichtung bearbeitbar, werden mit der Studie gespeichert, und **Standardgewichtungen** (*Default weights*) stellt sie wieder her.

#### Systemgrenze {#sec:lca_boundary}

Es stehen zwei Optionen für die Systemgrenze zur Verfügung :

###### Von der Wiege bis zum Werkstor

Umfasst die Umweltbelastung durch die Herstellung aller Rohstoffe (vorgelagerte Wirkungen aus der Datenbank der Emissionsfaktoren) sowie die Wirkungen des Prozesses vor Ort (Betriebsmittel, direkte Emissionen).

###### Vom Werkstor bis zum Werkstor

Umfasst nur die Wirkungen des Prozesses vor Ort. Die vorgelagerten Wirkungen der Rohstoffe sind ausgeschlossen. Die Rohstoffströme werden zum Zweck der Massenbilanz weiterhin in der Sachbilanz aufgeführt, tragen aber keine Umweltbelastung.

#### Datenbank der Charakterisierungsfaktoren

Die eingebettete Datenbank der Charakterisierungsfaktoren enthält die Faktoren CML 2001 baseline midpoint für 15 gängige Substanzen mit direkter Emission (in das Kompartiment Luft). Wichtige Einträge sind:







| **Substanz** | **GWP** | **AP** | **EP** | **ODP** | **POCP** |
|:-------------|:-------:|:------:|:------:|:-------:|:--------:|
| CO$_2$     |   1.0   |   —    |   —    |    —    |  0.006   |
| CH$_4$     |   28    |   —    |   —    |    —    |  0.006   |
| N$_2$O     |   265   |   —    |   —    |  0.017  |    —     |
| SO$_2$     |    —    |  1.0   |   —    |    —    |  0.048   |
| NO$_x$     |    —    |  0.7   |  0.13  |    —    |  0.028   |
| NH$_3$     |    —    |  1.88  |  0.35  |    —    |    —     |



#### Datenbank der Strommixe

Werte der Kohlenstoffintensität (kg CO$_2$-eq/kWh) liegen für 20 Regionen auf Basis von Daten der IEA und nationaler Netze vor :







| **Region** | **kg CO$_2$/kWh** | **Region** | **kg CO$_2$/kWh** |
|:---|:--:|:---|:--:|
| Weltweiter Durchschnitt | 0.475 | Frankreich | 0.052 |
| Vereinigte Staaten | 0.386 | Vereinigtes Königreich | 0.193 |
| Europäische Union | 0.231 | Norwegen | 0.017 |
| China | 0.555 | Schweden | 0.013 |
| Indien | 0.708 | Brasilien | 0.074 |



#### Benutzeroberfläche {#sec:lca_ui}

Die LCA der gesamten Anlage wird in der klassischen Oberfläche über das Menü **Analyse** (*Flowsheet Analysis*) des Fließbildfensters gestartet und in der plattformübergreifenden Oberfläche über das Menü **Extras** (*Tools*), und zwar unter **Ökobilanz $\rightarrow$ Ökobilanz der gesamten Anlage** (*Plant-Wide Life Cycle Assessment*). Das Fenster folgt dem Aufbau des TEA-Fensters (§[Benutzeroberfläche](18-techno-okonomische-analyse-tea.md#sec:tea_ui)):

- **Linker Bereich**: Oben stehen **Fall laden...** (*Load case...*) und **Fall speichern...** (*Save case...*). Darunter folgen Name und Beschreibung der Studie, Produktstrom (oder das erkannte Hauptprodukt), Menge der funktionellen Einheit, Systemgrenze (von der Wiege bis zum Werkstor oder vom Werkstor bis zum Werkstor), Allokationsmethode, Region des Strommixes, Betriebsstunden pro Jahr, Satz der Kohlenstoffsteuer und Schalter für den Einschluss (vorgelagerte, direkte und Betriebsmittel-Emissionen). Unten stehen **Ausführen** (*Run*) und **CSV exportieren...** (*Export CSV...*) über einer Statuszeile, die die funktionelle Einheit und die Jahresproduktion anzeigt.

- **Rechter Bereich**: oben die sieben Wirkungskategorien je funktioneller Einheit und je Jahr sowie der Einzelwert, unter einem Teiler die unten aufgeführten Registerkarten.

<!-- -->

- **Sachbilanz** (*Inventory*): alle Material- und Energieströme, welche die Systemgrenze überschreiten, mit Durchflüssen, Jahresmengen, den Quell-Grundoperationen und der Angabe, ob ein Emissionsfaktor zugeordnet wurde, sowie mit der Anzahl jeder Art von Strom.

- **Beitrag** (*Contribution*): Wirkungen je Grundoperation in allen sieben Kategorien, mit dem Anteil der oberhalb des Diagramms gewählten Kategorie und der dominierenden Kategorie. Das Diagramm zeigt die zwölf größten Beiträge und fasst den Rest in einem Balken zusammen (Abbildung [1](#fig:lca_contribution)).

- **Hotspots**: die 3 größten Beiträge je Wirkungskategorie.

- **Normalisierung und Gewichtung** (*Normalization and weighting*): normierte Werte mit den Weltreferenzwerten nach CML 2001, mit bearbeitbaren Gewichtungen je Kategorie und dem aggregierten Einzelwert (siehe §[Normierung und Gewichtung](#sec:lca_normweight)). Eine geänderte Gewichtung aktualisiert den Wert sofort. **Standardgewichtungen** (*Default weights*) stellt die Standardwerte wieder her.

- **Bericht** (*Report*): die gesamte Bewertung als ein Dokument (Wirkungsergebnisse, Beitragsanalyse, Hotspots je Kategorie, vollständige Sachbilanz und Ergebnisse der Normierung und Gewichtung). **Bericht kopieren** (*Copy report*) legt ihn als Markdown in die Zwischenablage.



<a id="fig:lca_contribution"></a>
![Das Fenster der Ökobilanz in der klassischen Oberfläche: oben die Wirkungen je funktioneller Einheit und darunter die Registerkarte Beitrag.](images/screens_tealca/lca_contribution.png)

*Abbildung 1: Das Fenster der Ökobilanz in der klassischen Oberfläche: oben die Wirkungen je funktioneller Einheit und darunter die Registerkarte Beitrag.*





<a id="fig:lca_norm"></a>
![Die Registerkarte Normalisierung und Gewichtung.](images/screens_tealca/lca_normalization_and_weighting.png)

*Abbildung 2: Die Registerkarte Normalisierung und Gewichtung.*



##### Falldateien

Die Studie (Name, Beschreibung, Einstellungen und Gewichtungen) wird im Fließbild gespeichert und zusammen mit ihm abgelegt. Wenn das Fenster in einem Fließbild geöffnet wird, das eine Studie enthält, läuft die Bewertung von selbst. **Fall speichern...** und **Fall laden...** schreiben und lesen dieselbe Studie als Datei `.dwlca`.

##### KI-gestützte Analyse

Die Schaltfläche “Mit KI analysieren” (*Analyze with AI*) auf der Registerkarte Bericht sendet den vollständigen Bericht an den KI-Assistenten von DWSIM, der fachkundige Einschätzungen zu den wichtigsten Umwelt-Hotspots, zu Verbesserungsmöglichkeiten, zum Benchmarking gegenüber typischen Werten, zur Bewertung der Datenqualität und zu priorisierten Empfehlungen liefert. Die Antwort der KI wird in Echtzeit übertragen und an den Bericht angehängt.

##### CSV-Export

Die Schaltfläche “CSV exportieren...” (*Export CSV...*) exportiert die vollständige Analyse in eine durch Semikolons getrennte Datei, die die Wirkungsergebnisse, die Sachbilanz, die Aufschlüsselung nach Grundoperationen und die Tabelle der Normierung und Gewichtung enthält.

##### Simulationsbericht

Wenn das Fließbild eine gespeicherte Ökobilanz enthält und das Abonnement Premium+ ist, bietet das Berichtsfenster des Menüs Ergebnisse den Abschnitt **Ökobilanz** an. Er schreibt die Wirkungskategorien je funktioneller Einheit und je Jahr, den Beitrag jeder Grundoperation zu einer von Ihnen gewählten Kategorie mit dem zugehörigen Diagramm, die Hotspots, die Sachbilanz sowie die Normierung und Gewichtung. Mit den Optionen des Abschnitts lassen sich die Teile weglassen, die Sie nicht möchten. Der Abschnitt berechnet die Bewertung aus dem gespeicherten Fall neu und lässt das Fließbild unverändert.

##### Plattformübergreifende Oberfläche

Die plattformübergreifende Oberfläche hat dasselbe Fenster mit denselben Eingaben, Registerkarten und demselben Diagramm (Abbildung [3](#fig:lca_av)). Ihre Registerkarte Bericht zeigt den Bericht als Markdown-Text.



<a id="fig:lca_av"></a>
![Das Fenster der Ökobilanz in der plattformübergreifenden Oberfläche.](images/screens_tealca/av_lca_contribution.png)

*Abbildung 3: Das Fenster der Ökobilanz in der plattformübergreifenden Oberfläche.*



#### Schlüssel von ExtraProperties

Die LCA-Ergebnisse je Apparat werden in den `ExtraProperties` jeder Grundoperation mit den folgenden Schlüsseln abgelegt:







| **Schlüssel** | **Beschreibung** |
|:---|:---|
| `LCA_{Tag}_GWP_kgCO2eq` | Treibhauspotenzial (kg CO$_2$-eq/Jahr) |
| `LCA_{Tag}_AP_kgSO2eq` | Versauerungspotenzial (kg SO$_2$-eq/Jahr) |
| `LCA_{Tag}_EP_kgPO4eq` | Eutrophierungspotenzial (kg PO$_4$-eq/Jahr) |
| `LCA_{Tag}_ODP_kgCFC11eq` | Ozonabbaupotenzial (kg CFC-11-eq/Jahr) |
| `LCA_{Tag}_POCP_kgC2H4eq` | Photochemische Ozonbildung (kg C$_2$H$_4$-eq/Jahr) |
| `LCA_{Tag}_HTP_kgDCBeq` | Humantoxizitätspotenzial (kg DCB-eq/Jahr) |
| `LCA_{Tag}_ADP_MJ` | Abiotischer Ressourcenverbrauch, fossil (MJ/Jahr) |
| `LCA_{Tag}_DominantCategory` | Name der dominierenden Wirkungskategorie |
| `LCA_{Tag}_MarkdownReport` | Wirkungsbericht je Apparat (Markdown) |



###### Ergebnisse der gesamten Anlage

Wenn die Analyse der gesamten Anlage oder die API ausgeführt wird, werden die folgenden Schlüssel in den `ExtraProperties` *auf Ebene des Fließbilds* abgelegt:









#### Programmierschnittstelle {#sec:lca_api}

Die statische Klasse `LCAApi` bietet eine programmgesteuerte Schnittstelle, um eine vollständige Ökobilanz aus Code auszuführen.

##### Grundlegende Verwendung

    using DWSIM.Extensions.LifeCycleAssessment;

    // Run LCA with default settings
    LCAApiResult result = LCAApi.Analyze(flowsheet);

    // Access key impacts (per functional unit)
    double gwp = result.GWP;   // kg CO2-eq per FU
    double ap  = result.AP;    // kg SO2-eq per FU
    double ep  = result.EP;    // kg PO4-eq per FU

    // Access annual totals
    double gwpAnnual = result.GWP_Annual;

    // Identify hotspots
    foreach (string hotspot in result.Hotspots)
        Console.WriteLine($"Hotspot: {hotspot}");

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### Eigene Einstellungen

    var settings = new LCASettings
    {
        SystemBoundary = SystemBoundaryType.CradleToGate,
        ElectricityGridRegion = "European Union",
        OperatingHoursPerYear = 8000,
        IncludeUpstreamEmissions = true,
        IncludeDirectEmissions = true,
        IncludeUtilityEmissions = true
    };
    LCAApiResult result = LCAApi.Analyze(flowsheet, settings);

##### Struktur des Ergebnisses

Die Klasse `LCAApiResult` enthält:

- **Umfang** (*Scope*): `FunctionalUnit` (Zeichenfolge der Beschreibung), `AnnualProductionFU` (Jahresproduktion in funktionellen Einheiten).

- **Wirkungen je funktioneller Einheit**: `GWP`, `AP`, `EP`, `ODP`, `POCP`, `HTP`, `ADP`.

- **Jährliche Wirkungen**: `GWP_Annual`, `AP_Annual`, `EP_Annual`, `ODP_Annual`, `POCP_Annual`, `HTP_Annual`, `ADP_Annual`.

- **Detaillierte Aufschlüsselung**: `Impacts`, `Contributions`, `Hotspots` (Namen der 3 größten Beiträge).

- **Sachbilanz** (*Inventory*): `InventorySummary` (Anzahl je Art des Stroms) und `Inventory` (vollständige Liste der Einträge der Sachbilanz).

- **Bericht**: `MarkdownReport`, die vollständige Analyse im Markdown-Format.

Die API legt alle Ergebnisse automatisch in den `ExtraProperties` des Fließbilds ab (siehe Tabelle oben), sodass sie anderen Erweiterungen, Skripten und dem KI-Assistenten von DWSIM zur Verfügung stehen.

