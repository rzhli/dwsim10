# Techno-ökonomische Analyse (TEA)

#### Überblick

Die Erweiterung **Techno-ökonomische Analyse** (*Techno-Economic Analysis*, TEA) bietet eine wirtschaftliche Bewertung der gesamten Anlage direkt in der Simulationsumgebung von DWSIM. Sie schätzt die Investitionskosten (CAPEX) und die Betriebskosten (OPEX) aller Grundoperationen eines Fließbilds und führt dann eine Analyse der diskontierten Zahlungsströme (DCF) durch, um die wichtigsten Kennzahlen der Rentabilität zu berechnen: den Kapitalwert (NPV), den internen Zinsfuß (IRR), die Amortisationsdauer und die Kapitalrendite (ROI).

Die Berechnung der Apparatekosten implementiert die korrelationsbasierte Methodik von Towler & Sinnott  mit der Skalierung über den Chemical Engineering Plant Cost Index (CEPCI) . Die Datenbank der Korrelationen enthält mehr als 150 Einträge für Verdichter, Wärmeübertrager, Pumpen, Behälter, Kolonnen, Reaktoren und Filter.

#### Korrelationen für Apparatekosten {#sec:tea_correlations}

Jede Grundoperation wird einer veröffentlichten Kostenkorrelation der Form  zugeordnet:


<a id="eq:tea_cost"></a>

\[
C_{\mathrm{p}}^{0} = a + b\,S^{n}\tag{1}
\]


wobei $C_{\mathrm{p}}^{0}$ die Anschaffungskosten des Apparats (in einem Referenzjahr) sind, $S$ der Kapazitäts- oder Größenparameter ist und $a$, $b$, $n$ korrelationsspezifische Konstanten sind.

##### Bestimmung des Kapazitätsparameters

Der Kapazitätsparameter $S$ wird automatisch aus den Eigenschaften der konvergierten Grundoperation in DWSIM entnommen:









Für Erhitzer und Kühler, bei denen keine Fläche direkt verfügbar ist, wird die Wärmeübertragungsfläche aus der Wärmeleistung geschätzt:


\[
A = \frac{|\Delta Q|}{U \, \Delta T}
\]


mit einem standardmäßigen Gesamtwärmedurchgangskoeffizienten $U = 0.3$ kW/(m$^2$ K).

##### Korrektur mit dem Kostenindex

Die Apparatekosten werden mit dem CEPCI  vom Basisjahr der Korrelation auf das aktuelle Jahr hochgerechnet:


<a id="eq:cepci"></a>

\[
C_{\mathrm{p}} = C_{\mathrm{p}}^{0} \times
    \frac{\mathrm{CEPCI}_{\mathrm{current}}}{\mathrm{CEPCI}_{\mathrm{base}}}\tag{2}
\]


Der standardmäßige Basisindex ist $\mathrm{CEPCI}_{2010} = 550.8$. Standortfaktoren und Korrekturfaktoren für den Werkstoff können multiplikativ angewendet werden .

##### Überschreiben der Apparatekosten

Jeder Apparat unterstützt einen optionalen *Überschreibungspreis* (*Override Price*). Wenn dieser gesetzt ist, umgeht er die korrelationsbasierten Kosten vollständig:


<a id="eq:effective_price"></a>

\[
C_{\mathrm{effective}} =
  \begin{cases}
    C_{\mathrm{override}} & \text{if override is set,}\\
    C_{\mathrm{base}} \times f_{\mathrm{correction}} & \text{otherwise.}
  \end{cases}\tag{3}
\]


Das ist nützlich, wenn für bestimmte Apparate Angebote von Herstellern oder Katalogpreise vorliegen. Alle nachgelagerten Berechnungen (CAPEX, Zahlungsstrom, NPV) verwenden den effektiven Preis.

##### Apparate aus mehreren Teilen {#sec:tea_multiitem}

Einige Grundoperationen enthalten mehrere kostenrelevante Apparateteile. Statt sie in einem einzigen Kosteneintrag zusammenzufassen, zerlegt die Erweiterung sie in getrennte Zeilen im Raster der Apparatezuordnung (*Equipment Mapping*), jeweils mit eigenem Dimensionierungsparameter und eigener Korrelation.

###### Destillations- und Absorptionskolonnen

Alle Kolonnentypen (Destillation, Absorption, Absorber mit Rücklauf, Absorber mit Sumpfverdampfer, Shortcut-Kolonne) werden in bis zu drei Apparateteile aufgeteilt:







| **Element** | **Parameter $S$** | **Einheit** | **Korrelation** |
|:------------|:--------------------|:------------|:----------------|
| Mantel      | Mantelgewicht       | kg          | Abscheider      |
| Kondensator | Geschätzte Fläche   | m$^2$     | Wärmeübertrager |
| Verdampfer  | Geschätzte Fläche   | m$^2$     | Wärmeübertrager |



Die Flächen von Kondensator und Verdampfer werden aus der konvergierten Wärmeleistung mit typischen Gesamtwärmedurchgangskoeffizienten geschätzt ($U \cdot \Delta T \approx 15$ kW/m$^2$ für Kondensatoren, $\approx 10$ kW/m$^2$ für Verdampfer). Der Benutzer sollte diese Werte im Raster der Apparatezuordnung anhand detaillierter Auslegungsrechnungen verfeinern. Teile mit einer Wärmeleistung von null oder einer vernachlässigbaren Wärmeleistung werden automatisch weggelassen.

###### Luftkühler

Der Luftkühler wird in zwei Teile aufgeteilt:







| **Element** | **Parameter $S$**  | **Einheit** | **Korrelation** |
|:------------|:---------------------|:------------|:----------------|
| Kühler      | Wärmelast            | kW          | Luftkühler      |
| Ventilator  | Elektrische Leistung | kW          | Verdichter      |



Im Raster der Apparatezuordnung sind die Zeilen von Apparaten aus mehreren Teilen mit einem Zusatz in Klammern beschriftet, zum Beispiel, “Destillationskolonne – DC-001 (Shell)”, “Destillationskolonne – DC-001 (Condenser)”.

##### Raffineriegrundoperationen {#sec:tea_refinery}

Die 11 Shortcut-Raffineriegrundoperationen aus dem Paket *Refining Unit Operations* werden mit den folgenden Korrelationen und Größenparametern berechnet:

###### Katalytische Festbettreaktoren

Hydrodesulfurierung (HDS), Hydrocracker (HCR), katalytischer Reformer, Isomerisierung und Alkylierung werden mit der Korrelation für *Reaktoren* berechnet, wobei das Reaktorvolumen aus der Raumgeschwindigkeit  geschätzt wird:


<a id="eq:reactor_volume"></a>

\[
V_{\mathrm{reactor}} = \frac{\dot V_{\mathrm{feed}}}{\mathrm{LHSV}}\tag{4}
\]


wobei $\dot V_{\mathrm{feed}}$ der Eintrittsvolumenstrom (m$^3$/h) und LHSV die Flüssigkeits-Raumgeschwindigkeit (1/h) aus der Konfiguration der Grundoperation ist. Wenn $\dot V_{\mathrm{feed}}$ oder LHSV nicht verfügbar sind, wird ein Standardwert von 1 m$^3$ verwendet.

###### Großreaktoren mit Skalierung nach dem Durchsatz

Der FCC und der Delayed Coker werden mit der Korrelation für *Reaktoren* berechnet, wobei der Massendurchsatz des Zulaufs (kg/h) als Kapazitätsparameter dient, entsprechend der industriellen Skalierung für die Dimensionierung von Steigrohren und Trommeln.

###### Aminwäscher und Shortcut-CDU

Diese Grundoperationen in Kolonnenbauweise werden mit der Korrelation für *Abscheider* berechnet, und zwar mit einem geschätzten Mantelgewicht (kg). Beim Aminabsorber wird das Kolonnenvolumen aus dem Eintrittsvolumenstrom bei einer Verweilzeit von 2 Minuten bestimmt, und das Mantelgewicht ergibt sich dann aus $\sim$<!-- -->2 % Stahl nach Volumen ($\rho_{\mathrm{steel}} = 7850$ kg/m$^3$). Bei der Shortcut-CDU wird das Mantelgewicht näherungsweise als $W \approx 2 \times \dot m_{\mathrm{crude,kg/h}}$ angesetzt, was typische industrielle Skalierungsdaten für CDUs widerspiegelt.

###### Claus-Anlage zur Schwefelrückgewinnung

Wird mit der Korrelation für *Reaktoren* berechnet, wobei die Schwefelproduktionsrate (Tonnen/Tag) als Kapazitätsparameter dient, entsprechend den Angeboten von SRU-Herstellern, die mit dem Durchsatz an elementarem Schwefel korrelieren.

###### Produktmischer

Wird mit der Korrelation für *Tanks* (mit der Korrelation für *Abscheider* als Ersatz) berechnet, und zwar mit dem gesamten Massendurchsatz der Mischung. Der Mischer hat unter den Raffineriegrundoperationen die geringste Kapitalintensität, da er nur Rohrleitungen, Ventile und einen Ausgleichstank enthält.

##### Bio-Grundoperationen {#sec:tea_bio}

Die fünf Grundoperationen der Bio- bzw. Biotechnologie (Bioreaktor, Anaerober Faulbehälter, Biomasse-Vorbehandlung, Zellaufschluss, Biogasaufbereitung) werden am Klassennamen erkannt und an einen eigenen Handler für Biokosten weitergeleitet. Dieser umgeht die Verzweigung über `ObjectType`, weil die Bio-Grundoperationen von der allgemeinen Klasse `Reactor` oder `UnitOpBaseClass` erben, ohne einen eigenen Wert in der Aufzählung `ObjectType` zu haben.

###### Bioreaktor

Wird mit der Korrelation für *Reaktoren* berechnet, wobei das *Arbeitsvolumen* (m$^3$) für alle Betriebsarten (kontinuierlicher CSTR, Batch, Fed-Batch) als Kapazitätsparameter dient. Die Betriebsart und das kinetische Modell (Monod, Contois, Moser, Haldane, UserScript, EnzymaticHydrolysis) werden in den Kommentaren des Kostenberichts festgehalten, ändern aber die Basiskorrelation nicht. Passen Sie den Werkstofffaktor für 316L oder für eine Ausführung nach pharmazeutischem cGMP-Standard an.

###### Anaerober Faulbehälter

Wird mit der Korrelation für *Reaktoren* berechnet, wobei das Behältervolumen (m$^3$) dient. Der Modelltyp (BlackBox, ADM1Lite, ADM1Full) wird in den Kommentaren festgehalten. Die Kapitalintensität ist typischerweise niedriger als bei einem aeroben Bioreaktor, weil kein Rührwerk mit Begasung, keine Sauerstoffversorgung und kein Sterilisationssystem benötigt werden. Für Faulbehälter in der Landwirtschaft oder in der Abwasserbehandlung können Benutzer einen Korrekturfaktor von 0.6–0.8 anwenden.

###### Biomasse-Vorbehandlung

Wird mit der Korrelation für *Reaktoren* berechnet, wobei das Reaktorvolumen (m$^3$) dient. Die Vorbehandlungstechnologie (DiluteAcid, SteamExplosion, Alkaline, Organosolv) wird in den Kommentaren festgehalten. Benutzer sollten den Werkstoffkorrekturfaktor für säurebeständige Legierungen (Hastelloy, Duplex-Edelstahl) anpassen, die bei aggressiver chemischer Vorbehandlung verwendet werden.

###### Zellaufschluss

Die mechanischen Betriebsarten (HighPressureHomogenizer, BeadMill) werden mit der Korrelation für *Verdichter* berechnet, und zwar mit dem Massendurchsatz des Zulaufs (kg/h). Die anderen Betriebsarten (Chemical, Enzymatic, Osmotic, Ultrasound) fallen auf die Korrelation für *Tanks* zurück. Benutzer können die Zuordnung der Korrelation über den Korrekturfaktor verfeinern.

###### Biogasaufbereitung

Wird mit der Korrelation für *Abscheider* (Absorptions-/Trennanlage auf einem Skid) berechnet, und zwar mit dem Massendurchsatz des Zulaufs (kg/h). Die Wahl der Technologie (WaterScrubbing, Amine, PSA, MembraneSeparation) wird in den Kommentaren festgehalten. Die Werkstofffaktoren unterscheiden sich zwischen Systemen mit wässrigem Lösungsmittel und Membransystemen.

###### CFB-Schnellpyrolyse

Das Steigrohr ist ein senkrechter zylindrischer Druckbehälter. Der Kapazitätsparameter ist das Innenvolumen des Steigrohrs, das aus dem vom Benutzer angegebenen Durchmesser und der Höhe berechnet wird ($V_\mathrm{riser} = \pi (D/2)^2 H$) und der Korrelation für *Reaktoren* zugeordnet wird. Wenn die Betriebsart für die Sandzufuhr `InternalCharCombustor` ist, wird das effektive Volumen mit einem Faktor von $1.3$ multipliziert, um den zusätzlichen Behälter für die Verbrennung des Kokses, den Zyklon und das Fallrohr abzudecken. In der Betriebsart `External` wird keine Skalierung angewendet, und nur das Steigrohr wird berechnet (der externe Erhitzer und der Sandkreislauf werden als OPEX-Heizmedium im LCI erfasst, siehe §[Bio-Grundoperationen](19-okobilanz-lca.md#sec:lca_bio)).

#### Dimensionierung von Behältern {#sec:tea_vessel}

Für Behälter, Abscheider und Destillationskolonnen dimensioniert die Erweiterung den Mantel nach den üblichen Auslegungsregeln für Zweiphasenabscheider :

###### Stehender Behälter

Die zulässige Dampfgeschwindigkeit ist :


<a id="eq:souders_brown"></a>

\[
u_{\mathrm{v}} = K \sqrt{\frac{\rho_L - \rho_V}{\rho_V}}\tag{5}
\]


wobei $K$ die Souders-Brown-Konstante ist (standardmäßig $K = 0.0305$ m/s für stehende Behälter). Der minimale Behälterdurchmesser ergibt sich aus dem Dampfvolumenstrom:


\[
D = \sqrt{\frac{4\,Q_V}{\pi\,u_{\mathrm{v}}}}
\]


Die Verweilzeit der Flüssigkeit (standardmäßig $t_h = 300$ s) legt die Flüssigkeitshöhe fest:


\[
h_L = \frac{Q_L \times t_h}{\tfrac{1}{4}\pi D^2}
\]


Die gesamte Behälterhöhe enthält Zuschläge für die Dampfabscheidung und für Schwankungen.

###### Liegender Behälter

Das Verfahren folgt Arnold  mit einem Flüssigkeitsstand von 50 % des Durchmessers.

###### Mantelgewicht

Das Mantelgewicht wird aus den Abmessungen des Behälters, der Wanddicke (nach den ASME-Regeln für Druckbehälter) und der Dichte von Stahl ($\rho_{\mathrm{steel}} = 7850$ kg/m$^3$) geschätzt:


<a id="eq:shell_weight"></a>

\[
W = \rho_{\mathrm{steel}} \left[
    \pi\,D\,t\,L + 2 \times \tfrac{\pi}{4}D^2 \times t
  \right]\tag{6}
\]


wobei $t$ die Wanddicke und $L$ die Länge von Tangentenlinie zu Tangentenlinie ist.

#### Schätzung der Investitionskosten {#sec:tea_capex}

Die gesamte Kapitalinvestition (TCI) wird aus den Anschaffungskosten der Apparate mit dem Faktorenverfahren (Lang) aufgebaut :

##### Direkte Investitionen







| **Element**           | **Standardanteil der Apparatekosten in %** |
|:----------------------|:------------------------------------------:|
| Montage der Apparate  |                    45 %                    |
| Rohrleitungen         |                    70 %                    |
| Mess- & Regeltechnik  |                    20 %                    |
| Elektrotechnik        |                    12 %                    |
| Tiefbau / Tragwerke   |                    10 %                    |
| Gebäude & Bauwerke    |                    20 %                    |
| Isolierung & Anstrich |                    5 %                     |





<a id="eq:direct_capital"></a>

\[
C_{\mathrm{DC}} = C_{\mathrm{equip}} \left(1 + \sum_{i} f_{i}^{\mathrm{direct}}\right)\tag{7}
\]


##### Indirekte Investitionen







| **Element** | **Standardanteil der direkten Investitionen in %** |
|:---|:--:|
| Planung & Engineering | 25 % |
| Honorar des Auftragnehmers | 5 % |
| Reserve | 10 % |





<a id="eq:tci"></a>

\[
\mathrm{TCI} = C_{\mathrm{DC}} \left(1 + \sum_{j} f_{j}^{\mathrm{indirect}}\right) + C_{\mathrm{WC}}\tag{8}
\]


wobei $C_{\mathrm{WC}}$ das Betriebskapital ist (standardmäßig 15 % der TCI).

Alle prozentualen CAPEX-Faktoren und die Modi für absolute bzw. prozentuale Werte können auf der Registerkarte Investitionskosten (*Capital cost*) bearbeitet werden.

#### Schätzung der Betriebskosten {#sec:tea_opex}

Die jährlichen Betriebskosten werden in feste, variable und sonstige Kostenarten unterteilt :

###### Feste Kosten

Personal, Instandhaltung (standardmäßig 6 % des CAPEX), Versicherung (1.5 %), Gemeinkosten der Anlage und Kapitalkosten (Abschreibung + Zinsen).

###### Variable Kosten

Rohstoffkosten (aus den Massenströmen der Zuläufe und den vom Benutzer angegebenen Preisen), Kosten für Betriebsmittel (Strom, Dampf, Kühlwasser, aus den Wärmeleistungen der Energieströme) und Abfallentsorgung.

###### Gesamte Betriebskosten



<a id="eq:opex"></a>

\[
C_{\mathrm{OPEX}} = C_{\mathrm{fixed}} + C_{\mathrm{variable}} + C_{\mathrm{misc}}\tag{9}
\]


#### Analyse der Zahlungsströme {#sec:tea_cashflow}

Die Erweiterung führt über die Lebensdauer der Anlage  eine Analyse der diskontierten Zahlungsströme Jahr für Jahr durch.

##### Kapitalwert

Der jährliche Nettozahlungsstrom im Betriebsjahr $k$ ist:


<a id="eq:ncf"></a>

\[
\mathrm{NCF}_k = (R - C_{\mathrm{OPEX}} - D)(1 - t) + D\tag{10}
\]


wobei $R$ der Jahresumsatz, $D$ die jährliche Abschreibung (linear) und $t$ der Körperschaftsteuersatz ist. Während der Bauphase sind die Zahlungsströme negative Bruchteile der TCI.

Der NPV ist:


<a id="eq:npv"></a>

\[
\mathrm{NPV} = \sum_{k=0}^{N} \frac{\mathrm{NCF}_k}{(1 + r)^k}\tag{11}
\]


wobei $r$ der Diskontsatz und $N$ die gesamte Projektlaufzeit einschließlich der Bauzeit ist.

##### Interner Zinsfuß

Der IRR ist der Diskontsatz $r^{*}$, für den $\mathrm{NPV} = 0$ gilt:


<a id="eq:irr"></a>

\[
\mathrm{NPV}(r^{*}) = 0\tag{12}
\]


##### Amortisationsdauer

Die Amortisationsdauer ist das kleinste Jahr $k$, für das der kumulierte undiskontierte Zahlungsstrom positiv wird:


<a id="eq:pbp"></a>

\[
\mathrm{PBP} = \min\left\{k : \sum_{i=0}^{k} \mathrm{NCF}_i \geq 0 \right\}\tag{13}
\]


##### Kapitalrendite



<a id="eq:roi"></a>

\[
\mathrm{ROI} = \frac{\overline{\mathrm{NCF}}}{\mathrm{TCI}}\tag{14}
\]


wobei $\overline{\mathrm{NCF}}$ der durchschnittliche jährliche Nettozahlungsstrom während der Betriebsphase ist.

#### Herstellkosten

Die Herstellkosten je Produkteinheit sind:


<a id="eq:prod_cost"></a>

\[
c_{\mathrm{prod}} = \frac{C_{\mathrm{OPEX}} + C_{\mathrm{capital\,charge}}}{m_{\mathrm{product}}}\tag{15}
\]


wobei $m_{\mathrm{product}}$ die jährlich produzierte Masse (kg/Jahr) ist und $C_{\mathrm{capital\,charge}}$ den auf ein Jahr umgelegten CAPEX enthält (Kapitalrückflussfaktor $\times$ TCI).

#### Break-even-Analyse {#sec:tea_breakeven}

Die Break-even-Analyse bestimmt drei kritische Schwellen, bei denen NPV = 0 gilt:

1.  **Break-even-Verkaufspreis**: minimaler Produktpreis (\$/kg), bei dem das Projekt über die Lebensdauer der Anlage die Gewinnschwelle erreicht.

2.  **Break-even-Produktionsrate**: minimale jährliche Produktion (kg/Jahr) beim aktuellen Verkaufspreis.

3.  **Break-even-CAPEX**: maximale gesamte Kapitalinvestition (TCI), die das Projekt tragen kann und dabei noch NPV $\geq$ 0 erreicht.

Jede Schwelle wird durch Bisektion der NPV-Funktion mit 100 Iterationen gefunden.

#### Sensitivitätsanalyse {#sec:tea_sensitivity}

Die Sensitivitätsanalyse mit jeweils einer Variablen verändert jeden von sieben Schlüsselparametern um den Sensitivitätsbereich (standardmäßig $\pm 20\%$) gegenüber seinem Basiswert und zeichnet den resultierenden NPV auf. Die analysierten Parameter sind:

- Gesamte Kapitalinvestition (TCI)

- Jahresumsatz

- Jährlicher OPEX

- Diskontsatz

- Steuersatz

- Lebensdauer der Anlage (Jahre)

- Betriebsstunden pro Jahr

Die Ergebnisse werden in absteigender Reihenfolge der NPV-Schwankung ($|\text{NPV}_{\mathrm{high}} - \text{NPV}_{\mathrm{low}}|$) sortiert und als Tornadodiagramm dargestellt, wobei die größte Schwankung oben steht.

#### Monte-Carlo-Unsicherheitsanalyse {#sec:tea_montecarlo}

Die Monte-Carlo-Analyse führt eine festgelegte Anzahl stochastischer Iterationen der DCF-Analyse durch (standardmäßig 1000). Jede Iteration zieht TCI, Jahresumsatz und jährlichen OPEX unabhängig voneinander aus symmetrischen Dreiecksverteilungen, deren Grenzen die Monte-Carlo-Streuung um den Wert des Basisfalls sind (standardmäßig $\pm 15\%$; der Basisfall ist der Modalwert). Die Anzahl der Stichproben und die Streuung werden im linken Bereich des Fensters eingestellt. Die Ausgaben sind:

- Mittelwert und Standardabweichung des NPV

- Perzentile P10, P50 (Median) und P90

- Wahrscheinlichkeit eines positiven NPV (%)

- Mittlerer IRR und mittlere Amortisationsdauer

- Histogramm der Häufigkeitsverteilung des NPV (20 Klassen)

#### Szenariovergleich {#sec:tea_scenarios}

Benutzer können das aktuelle Analyseergebnis als benanntes Szenario speichern. Mehrere Szenarien werden in einem Vergleichsraster mit Spalten für Apparatekosten, CAPEX, TCI, OPEX, Umsatz, NPV, IRR, Amortisationsdauer, ROI und Herstellkosten angezeigt. Das erleichtert den schnellen Vergleich von Entwurfsalternativen, Parametervariationen oder Prozesskonfigurationen.

#### Ökoeffizienz-Index {#sec:tea_ecoeff}

Wenn sowohl TEA als auch LCA ausgeführt wurden, verbindet der Ökoeffizienz-Index die wirtschaftliche Leistung (Herstellkosten pro kg) mit der Umweltwirkung (GWP pro kg):


<a id="eq:ecoeff"></a>

\[
\text{EEI} = \frac{1}{c_{\mathrm{prod}} \times \text{GWP}_{\mathrm{per\,kg}}}
  \quad [\text{kg}/(\$ \cdot \text{kgCO}_2\text{eq})]\tag{16}
\]


Höhere Werte bedeuten eine bessere Ökoeffizienz. Diese Kennzahl wird in der Ergebniszusammenfassung des TEA-Fensters angezeigt und setzt voraus, dass die LCA zuvor ausgeführt wurde.

#### Benutzeroberfläche {#sec:tea_ui}

Die TEA der gesamten Anlage wird in der klassischen Oberfläche über das Menü **Analyse** (*Flowsheet Analysis*) des Fließbildfensters gestartet und in der plattformübergreifenden Oberfläche über das Menü **Extras** (*Tools*), und zwar unter **Techno-ökonomische Analyse $\rightarrow$ Techno-ökonomische Analyse der gesamten Anlage** (*Plant-Wide Techno-Economic Analysis*). Das Fenster hat in beiden Oberflächen und in den anderen Studienwerkzeugen von DWSIM, zum Beispiel dem Werkzeug zur Druckentlastung von Behältern, denselben Aufbau (Abbildung [1](#fig:tea_window)):

- **Linker Bereich**: die Eingaben der Studie. Oben stehen **Fall laden...** (*Load case...*) und **Fall speichern...** (*Save case...*). Darunter folgen die Daten der Studie (Name, Beschreibung, Basisdatum, Kostenindex CEPCI oder IPC und sein aktueller Wert, Währung und Basisstandort), die wirtschaftlichen Parameter (Diskontsatz, Steuersatz, Lebensdauer der Anlage, Bau- und Abschreibungszeiträume, Betriebskapital, Restwert, Betriebsstunden), das Produkt (Verkaufspreis, Jahresproduktion, Kohlenstoffsteuer) und die Einstellungen der Sensitivitätsanalyse und der Monte-Carlo-Analyse. Unten stehen über einer Statuszeile **Ausführen** (*Run*), **Zuordnung zurücksetzen** (*Reset mapping*) und **CSV exportieren...** (*Export CSV...*).

- **Rechter Bereich**: oben die Ergebniszusammenfassung (Kapitalinvestition, Kapital- und Apparatekosten, Betriebskosten, Umsatz, NPV, IRR, Amortisationsdauer, ROI, Herstellkosten, die drei Break-even-Werte, die Wahrscheinlichkeit eines positiven NPV und, nach einer LCA, das GWP pro kg und der Ökoeffizienz-Index) und unter einem Teiler die unten aufgeführten Registerkarten.

**Ausführen** ordnet das Fließbild zu und berechnet alles. Nach dem ersten Lauf wird jede Änderung in einer Tabelle des rechten Bereichs sofort übernommen: Kapital- und Betriebskosten, Zahlungsstrom, Diagramme, Zusammenfassung und Bericht folgen ihr. **Ausführen** behält die Preise, Überschreibungen, Werkstoff- und Betriebsmittelwahlen sowie Kommentare bei, die auf den Registerkarten der Zuordnung eingegeben wurden, und liest Durchflüsse und Größen neu ein. **Zuordnung zurücksetzen** verwirft diese Änderungen und ordnet das Fließbild erneut anhand der Preisdatenbanken zu.



<a id="fig:tea_window"></a>
![Das Fenster der Techno-ökonomischen Analyse in der klassischen Oberfläche am Beispiel der Methanolsynthese: links die Eingaben, rechts die Ergebniszusammenfassung und die Registerkarte Gerät.](images/screens_tealca/tea_equipment.png)

*Abbildung 1: Das Fenster der Techno-ökonomischen Analyse in der klassischen Oberfläche am Beispiel der Methanolsynthese: links die Eingaben, rechts die Ergebniszusammenfassung und die Registerkarte Gerät.*



Die Registerkarten des rechten Bereichs sind:

- **Gerät** (*Equipment*): alle Grundoperationen mit den zugeordneten Korrelationen. Jede Zeile zeigt den Apparatetyp, die Größeneigenschaft, einen bearbeitbaren Größenwert, die Einheiten, den berechneten Basispreis, einen bearbeitbaren Korrekturfaktor, den korrigierten Preis, einen optionalen Überschreibungspreis (einen festen Preis, der die Korrelation umgeht) und den effektiven Preis. Mit **Aktiv** (*Active*) wird eine Einheit aus der Schätzung genommen. Apparate aus mehreren Teilen (Kolonnen, Luftkühler) erzeugen für jedes Teil eine eigene Zeile (siehe §[Apparate aus mehreren Teilen](#sec:tea_multiitem)).

- **Werkstoffe** (*Materials*): Zulauf- und Produktströme mit Massenströmen und jährlichen Kosten. Jede Zeile enthält den Typ des Materials (Raw Material oder Product), das aus der Kostendatenbank gewählte Material, die Hauptkomponente, den Stückpreis pro Kilogramm und einen bearbeitbaren Korrekturfaktor. Ein eingegebener Preis wird als aktueller Geldwert behandelt, sodass der Kostenindex nicht auf ihn angewendet wird.

- **Hilfsprogramme** (*Utilities*): Energieströme (Preis pro kJ) und Stoffströme, die als Betriebsmittel abgerechnet werden (Preis pro kg), mit Typ des Betriebsmittels, Stückpreis, jährlichen Kosten und Korrekturfaktor. Die Zeilen der Stoffströme sind standardmäßig inaktiv.

- **Kapitalkosten** (*Capital cost*) und **Betriebskosten** (*Operating cost*): die Kostenpositionen aus §[Schätzung der Investitionskosten](#sec:tea_capex) und §[Schätzung der Betriebskosten](#sec:tea_opex). Jeder Faktor ist ein Prozentsatz oder ein absoluter Wert (Spalte **Basis**). Die Spalte **Prozentsatz von** nennt seine Bezugsgröße, und die Summen folgen jeder Änderung.

- **Cashflow** (*Cash flow*): Tabelle der diskontierten Zahlungsströme Jahr für Jahr und ein Diagramm des Nettozahlungsstroms jedes Jahres mit dem kumulierten und dem kumulierten diskontierten Zahlungsstrom (Abbildung [3](#fig:tea_cashflow)).

- **Sensitivität** (*Sensitivity*): die Ergebnisse aus §[Sensitivitätsanalyse](#sec:tea_sensitivity) als Tabelle und als Tornadodiagramm (Abbildung [4](#fig:tea_tornado)).

- **Monte Carlo**: die Statistik aus §[Monte-Carlo-Unsicherheitsanalyse](#sec:tea_montecarlo) und das Histogramm des NPV, wobei der NPV von null und der Median markiert sind (Abbildung [5](#fig:tea_mc)).

- **Szenarien** (*Scenarios*): **Aktuelle Ergebnisse speichern** (*Save current results*) hält die wichtigsten Ergebnisse unter einem Namen fest, um Entwurfsalternativen nebeneinander zu vergleichen (§[Szenariovergleich](#sec:tea_scenarios)).

- **Bericht** (*Report*): die gesamte Analyse als ein Dokument (Kennzahlen, Apparatekosten, Werkstoffe, Betriebsmittel, Aufschlüsselung von CAPEX und OPEX, Tabelle der Zahlungsströme, Sensitivität, Zusammenfassung der Monte-Carlo-Analyse und Szenarien), die nach jeder Änderung neu erzeugt wird. **Bericht kopieren** (*Copy report*) legt ihn als Markdown in die Zwischenablage.



<a id="fig:tea_capital"></a>
![Die Registerkarte Kapitalkosten: Kostenfaktoren, ihre Bezugsgrößen und die resultierenden Kosten.](images/screens_tealca/tea_capital_cost.png)

*Abbildung 2: Die Registerkarte Kapitalkosten: Kostenfaktoren, ihre Bezugsgrößen und die resultierenden Kosten.*





<a id="fig:tea_cashflow"></a>
![Die Registerkarte Cashflow.](images/screens_tealca/tea_cash_flow.png)

*Abbildung 3: Die Registerkarte Cashflow.*





<a id="fig:tea_tornado"></a>
![Das Tornadodiagramm der Registerkarte Sensitivität.](images/screens_tealca/tea_sensitivity.png)

*Abbildung 4: Das Tornadodiagramm der Registerkarte Sensitivität.*





<a id="fig:tea_mc"></a>
![Die Verteilung des NPV auf der Registerkarte Monte Carlo.](images/screens_tealca/tea_monte_carlo.png)

*Abbildung 5: Die Verteilung des NPV auf der Registerkarte Monte Carlo.*



##### Falldateien

Die Studie (Einrichtung, wirtschaftliche Parameter, Kostenfaktoren und jede Änderung auf den Registerkarten der Zuordnung) wird im Fließbild gespeichert und zusammen mit ihm abgelegt. Wenn das Fenster in einem Fließbild geöffnet wird, das eine Studie enthält, läuft die Analyse von selbst. **Fall speichern...** und **Fall laden...** schreiben und lesen dieselbe Studie als Datei `.dwtea`, mit der sie von einem Fließbild in ein anderes übertragen werden kann.

##### KI-gestützte Analyse

Die Schaltfläche “Mit KI analysieren” (*Analyze with AI*) auf der Registerkarte Bericht sendet den vollständigen Bericht an den KI-Assistenten von DWSIM, der fachkundige Einschätzungen zur Wirtschaftlichkeit, zu den Kostentreibern, zur Sensitivität, zu Optimierungsmöglichkeiten, zum Benchmarking und zur Risikobewertung liefert. Die Antwort der KI wird in Echtzeit übertragen und an den Bericht angehängt.

##### CSV-Export

Die Schaltfläche “CSV exportieren...” (*Export CSV...*) exportiert die vollständige Analyse in eine durch Semikolons getrennte Datei: Zusammenfassung, Apparatekosten (einschließlich der Überschreibungspreise und der effektiven Preise), Rohstoffe und Produkte, Betriebsmittel, Positionen der Kapital- und Betriebskosten, Tabelle der Zahlungsströme sowie die Ergebnisse der Sensitivitäts- und der Monte-Carlo-Analyse.

##### Simulationsbericht

Wenn das Fließbild eine gespeicherte techno-ökonomische Studie enthält und das Abonnement Premium+ ist, bietet das Berichtsfenster des Menüs Ergebnisse den Abschnitt **Techno-ökonomische Analyse** an. Er schreibt die wirtschaftlichen Kennzahlen, die Tabellen der Apparate, Werkstoffe und Betriebsmittel, die Kapital- und Betriebskosten, den diskontierten Zahlungsstrom mit seinem Diagramm, die Sensitivitätsanalyse und die Monte-Carlo-Verteilung des Kapitalwerts. Mit den Optionen des Abschnitts lassen sich die Teile weglassen, die Sie nicht möchten. Der Abschnitt berechnet die Studie aus dem gespeicherten Fall neu und lässt das Fließbild unverändert.

##### Plattformübergreifende Oberfläche

Die plattformübergreifende Oberfläche hat dasselbe Fenster mit denselben Eingaben, Registerkarten und Diagrammen (Abbildung [6](#fig:tea_av)). Ihre Registerkarte Bericht zeigt den Bericht als Markdown-Text.



<a id="fig:tea_av"></a>
![Das Fenster der Techno-ökonomischen Analyse in der plattformübergreifenden Oberfläche.](images/screens_tealca/av_tea_capital_cost.png)

*Abbildung 6: Das Fenster der Techno-ökonomischen Analyse in der plattformübergreifenden Oberfläche.*



#### Schlüssel von ExtraProperties

Die Ergebnisse je Apparat werden in den `ExtraProperties` jeder Grundoperation mit den folgenden Schlüsseln abgelegt (wobei `{Tag}` die grafische Bezeichnung der Grundoperation ist):







| **Schlüssel** | **Beschreibung** |
|:---|:---|
| `TEA_{Tag}_Price_USD` | Mit dem CEPCI korrigierte Anschaffungskosten (USD) |
| `TEA_{Tag}_BasePrice_USD` | Anschaffungskosten im Basisjahr (USD) |
| `TEA_{Tag}_EquipmentType` | Name der zugeordneten Korrelation |
| `TEA_{Tag}_CapacityParam` | Entnommener Kapazitätswert |
| `TEA_{Tag}_CapacityUnit` | Einheit der Kapazität (kW, m$^2$, kg usw.) |
| `TEA_{Tag}_MarkdownReport` | Aufschlüsselung der Kosten je Apparat (Markdown) |



###### Ergebnisse der gesamten Anlage

Wenn die Analyse der gesamten Anlage oder die API ausgeführt wird, werden die folgenden Schlüssel in den `ExtraProperties` *auf Ebene des Fließbilds* abgelegt:









#### Programmierschnittstelle {#sec:tea_api}

Die statische Klasse `TEAApi` bietet eine programmgesteuerte Schnittstelle, um eine vollständige techno-ökonomische Analyse aus Code auszuführen (z. B. aus IronPython-Skripten, Automatisierungsabläufen oder externen Anwendungen).

##### Grundlegende Verwendung

    using DWSIM.Extensions.TechnoEconomicAnalysis;

    // Run TEA with default settings
    TEAApiResult result = TEAApi.Analyze(flowsheet);

    // Access key indicators
    double npv = result.NPVUSD;
    double irr = result.IRR;
    double payback = result.PaybackPeriodYears;
    double roi = result.ROI;
    double costPerKg = result.ProductionCostPerKg;

    // Access CAPEX/OPEX
    double capex = result.TotalCapitalInvestmentUSD;
    double opex = result.AnnualOperatingCostsUSD;
    double revenue = result.AnnualRevenueUSD;

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### Eigene Einstellungen

    var settings = new TEASettings
    {
        DiscountRate = 0.10,
        PlantLifeYears = 25,
        TaxRate = 0.25,
        OperatingHoursPerYear = 8000
    };
    TEAApiResult result = TEAApi.Analyze(flowsheet, settings);

##### Struktur des Ergebnisses

Die Klasse `TEAApiResult` enthält:

- **Wichtige Kennzahlen**: `NPVUSD`, `IRR`, `PaybackPeriodYears`, `ROI`, `ProductionCostPerKg`, `ProductionCostPerTonne`.

- **Aufschlüsselung des CAPEX**: `TotalEquipmentCostUSD`, `TotalDirectCapitalUSD`, `TotalIndirectCapitalUSD`, `TotalCapitalCostUSD`, `WorkingCapitalUSD`, `TotalCapitalInvestmentUSD`.

- **Aufschlüsselung des OPEX**: `AnnualFixedCostsUSD`, `AnnualVariableCostsUSD`, `AnnualMiscCostsUSD`, `AnnualOperatingCostsUSD`, `AnnualRevenueUSD`.

- **Detaillierte Listen**: `Equipment`, `Materials`, `Utilities`, `CashFlow`.

- **Bericht**: `MarkdownReport`, die vollständige Analyse im Markdown-Format.

Die API legt alle Ergebnisse automatisch in den `ExtraProperties` des Fließbilds ab (siehe Tabelle oben), sodass sie anderen Erweiterungen, Skripten und dem KI-Assistenten von DWSIM zur Verfügung stehen.

