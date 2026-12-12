# Reaktoren

Die Reaktormodelle von DWSIM lösen Systeme chemischer Reaktionen, die mit Stoff- und Energiebilanzen gekoppelt sind. Es stehen sechs Reaktortypen zur Verfügung, die jeweils für unterschiedliche Reaktionsklassen und Modellierungsanforderungen geeignet sind:

- Kontinuierlicher Rührkesselreaktor (CSTR)

- Strömungsrohrreaktor (PFR)

- Gibbs-Minimierungsreaktor

- Gleichgewichtsreaktor (*Equilibrium Reactor*)

- Umsatzreaktor (*Conversion Reactor*)

- Bioreaktor

Um die Simulation eines Reaktors auszuführen, müssen Sie die chemischen Reaktionen definieren, die im Reaktor ablaufen. Dazu verwenden Sie die **Reaktionsverwaltung** (*Reactions Manager*). Sie erreichen sie in der Klassischen Oberfläche (*Classic UI*) über den Bereich **Simulationseinstellungen** (*Simulation Settings*) und in der Plattformübergreifenden Oberfläche (*Cross-Platform UI*) über **Extras \> Reaktionsverwaltung** (*Tools \> Reaction Manager*). Sie entspricht auch der Registerkarte **Reaktionen** (*Reactions*) des Fensters Simulationseinstellungen.

Reaktionen können vom Typ Gleichgewicht, Umsatz, Kinetik oder Heterogen katalytisch (*Heterogeneous Catalytic*) sein. Eine oder mehrere Reaktionen werden zu einem Reaktionssatz (*Reaction Set*) zusammengefasst, der dann einem Reaktorblock zugewiesen wird. Ein Reaktor löst nur die Reaktionen, die in dem ihm zugewiesenen Reaktionssatz enthalten sind.

Gleichgewichtsreaktionen werden durch eine Gleichgewichtskonstante $K$ beschrieben. Die Gleichgewichtskonstante kann aus der freien Standardreaktionsenthalpie, aus einem benutzerdefinierten Ausdruck (z. B. einem Polynom in der Temperatur) oder als fester Zahlenwert ermittelt werden. Gleichgewichtsreaktionen werden im Gleichgewichtsreaktor und im Gibbs-Reaktor verwendet.

Umsatzreaktionen werden durch den Umsatzgrad einer festgelegten Basiskomponente definiert. Der Umsatz kann ein fester Wert oder eine Funktion der Systemtemperatur sein. Umsatzreaktionen werden ausschließlich im Umsatzreaktor verwendet.

Kinetische Reaktionen werden durch Geschwindigkeitsausdrücke definiert (typischerweise in Potenzansatz- oder Arrhenius-Form). Diese Reaktionen werden vom CSTR und vom PFR unterstützt.

Heterogen katalytische Reaktionen müssen in DWSIM dem Langmuir–Hinshelwood-Mechanismus folgen, bei dem Komponenten an einer festen Katalysatoroberfläche reagieren. In diesem Modell sind die Reaktionsgeschwindigkeiten eine Funktion der Katalysatormenge (d. h. mol/kg cat.s). Diese Reaktionen werden vom PFR und vom CSTR unterstützt.

#### Kinetische Reaktoren

DWSIM stellt zwei kinetische Reaktormodelle bereit, um Systeme zu simulieren, die durch Geschwindigkeitsausdrücke bestimmt werden: den kontinuierlichen Rührkesselreaktor (CSTR) und den Strömungsrohrreaktor (PFR). Beide unterstützen kinetische und heterogen katalytische Reaktionen und können in mehreren thermischen Modi arbeiten.

##### Überblick {#überblick-21}

###### Unterstützte Reaktionstypen {#unterstützte-reaktionstypen-.unnumbered}

Sowohl der CSTR als auch der PFR unterstützen die folgenden Reaktionstypen:

- Kinetische Reaktionen: definiert durch Geschwindigkeitskonstanten für Hin- und Rückreaktion und durch Potenzansätze der Konzentrationsabhängigkeit.

- Heterogen katalytische Reaktionen: definiert durch einen Langmuir–Hinshelwood-Geschwindigkeitsausdruck (in Zähler-/Nennerform), wobei die Geschwindigkeiten proportional zur Katalysatormasse sind.

- Skriptbasierte Kinetik: benutzerdefinierte IronPython-Skripte, die bei gegebenen Konzentrationen und gegebener Temperatur die Reaktionsgeschwindigkeit zurückgeben.

Gleichgewichts- und Umsatzreaktionen werden von diesen beiden Reaktormodellen nicht unterstützt. Sie werden von den Grundoperationen Gleichgewichtsreaktor, Gibbs-Reaktor und Umsatzreaktor behandelt.

###### Ausdrücke für die Reaktionsgeschwindigkeit {#ausdrücke-für-die-reaktionsgeschwindigkeit-.unnumbered}

###### Kinetische Reaktionen {#kinetische-reaktionen-.unnumbered}

Für eine kinetische Reaktion mit der Basiskomponente B beträgt die volumetrische Netto-Reaktionsgeschwindigkeit



\[
r=k_{f}\prod_{i}\bigl(C_{i}\,\alpha_{i}\bigr)^{n_{f,i}}-k_{r}\prod_{i}\bigl(C_{i}\,\alpha_{i}\bigr)^{n_{r,i}}
\]


wobei $C_{i}$ die molare Konzentration der Komponente $i$ in der Reaktionsphase (mol/m³), $alpha_{i}$ ein Einheitenumrechnungsfaktor (siehe Konzentrationsbasis und Umrechnungsfaktoren), $n_{f,i}$ und $n_{r,i}$ die kinetischen Ordnungen der Hin- und der Rückreaktion und $k_{f}$ , $k_{r}$ die Geschwindigkeitskonstanten der Hin- und der Rückreaktion sind.







Arrhenius Ansatz Wenn die Arrhenius-Option ausgewählt ist, wird die Geschwindigkeitskonstante berechnet als





\[
k=A\exp\!\left(-\frac{E_{a}}{R\,T}\right)
\]


wobei $A$ der präexponentielle Faktor, $E_{a}$ die Aktivierungsenergie (J/mol), $R$ = 8.314 J/(mol·K) die universelle Gaskonstante und $T$ die Reaktionstemperatur (K) ist.







Benutzerdefinierter Ausdruck Alternativ können $k_{f}$ oder $k_{r}$ als beliebiger analytischer Ausdruck der Temperatur $T$ angegeben werden, der zur Laufzeit kompiliert und ausgewertet wird.

Grenzen der Temperatur Gilt $T<T_{min}$ oder $T>T_{max}$ (benutzerdefinierte Grenzen), so werden beide Geschwindigkeitskonstanten auf null gesetzt, wodurch die Reaktion außerhalb des gültigen Bereichs faktisch deaktiviert wird.



###### Heterogen katalytische Reaktionen {#heterogen-katalytische-reaktionen-.unnumbered}

Für Reaktionen nach dem Langmuir–Hinshelwood-Mechanismus wird die Geschwindigkeit ausgedrückt als



\[
r=\frac{f_{\text{num}}(R_{1},R_{2},\ldots,P_{1},P_{2},\ldots,T)}{f_{\text{den}}(R_{1},R_{2},\ldots,P_{1},P_{2},\ldots,T)}
\]


wobei $R_{j}$ und $P_{j}$ die Konzentrationen des j-ten Reaktanten bzw. des j-ten Produkts und $T$ die Temperatur sind. Sowohl der Zähler als auch der Nenner sind vom Benutzer vorgegebene analytische Ausdrücke. Die Variablen $R_{1}$ , $R_{2}$ , ... und $P_{1}$ , $P_{2}$ , ... werden in der Reihenfolge vergeben, in der die Komponenten in der Reaktionsdefinition erscheinen.

###### Bildungsgeschwindigkeiten der Komponenten {#bildungsgeschwindigkeiten-der-komponenten-.unnumbered}

Sobald die Basisreaktionsgeschwindigkeit r bestimmt und in SI-Einheiten umgerechnet ist, beträgt die molare Bildungsgeschwindigkeit (oder Verbrauchsgeschwindigkeit) jeder an Reaktion j beteiligten Komponente i



\[
R_{i,j}=\begin{cases}
\dfrac{\nu_{i}}{|\nu_{B}|}\;r_{j}\;V_{r} & \text{(kinetic reaction)}\\[10pt]
\dfrac{\nu_{i}}{|\nu_{B}|}\;r_{j}\;W_{\text{cat}} & \text{(heterogeneous catalytic)}
\end{cases}
\]


wobei $\nu_{i}$ der stöchiometrische Koeffizient der Komponente $i$ (negativ für Edukte, positiv für Produkte), $\nu_{B}$ der stöchiometrische Koeffizient der Basiskomponente, $V_{r}$ das Volumen der Reaktionsphase (m³) und $W_{cat}$ die Katalysatormasse (kg) ist.

###### Reaktionswärme {#reaktionswärme-.unnumbered}

Die von jeder Reaktion freigesetzte oder aufgenommene Wärme wird berechnet als



\[
\dot{Q}_{\text{rxn},j}=\Delta H_{\text{rxn},j}\;\dot{\xi}_{j}\times10^{-3}
\]


wobei $\Delta H_{rxn,j}$ die vom Benutzer vorgegebene Reaktionswärme (kJ/kmol) und $\xi_{j}$ der molare Umsatz der Reaktion j (mol/s) ist. Der Faktor $10^{-3}$ rechnet von der Basis kmol auf die Basis mol um.

###### Konzentrationsbasis und Umrechnungsfaktoren {#konzentrationsbasis-und-umrechnungsfaktoren-.unnumbered}

Intern werden Konzentrationen stets als molare Konzentrationen (mol/m³) gespeichert. Der Benutzer kann Ausdrücke für die Reaktionsgeschwindigkeit jedoch auf einer anderen Basis definieren. Der auf die Komponente $i$ angewendete Umrechnungsfaktor $\alpha_{i}$ überführt die interne molare Konzentration gemäß der folgenden Tabelle in die vom Benutzer gewählte Basis.



<a id="tab:convfactors"></a>



| **Basis** | **Dampf** | **Flüssigkeit** | **Gemisch** |
|:---|:---|:---|:---|
| Molare Konzentration | $1$ | $1$ | $1$ |
| Stoffmengenanteil | $\dfrac{ZRT}{P}$ | $\dfrac{\bar{M}}{1000\,\rho}$ | $\dfrac{\bar{M}}{1000\,\rho}$ |
| Massenkonzentration | $\dfrac{1000}{\bar{M}}$ | $\dfrac{1000}{\bar{M}}$ | $\dfrac{1000}{\bar{M}}$ |
| Massenanteil | $\dfrac{ZRT}{P}\,\dfrac{1000}{\bar{M}}$ | $\dfrac{1000\,\rho}{\bar{M}}$ | $\dfrac{1000\,\rho}{\bar{M}}$ |
| Aktivität | — | $\dfrac{\gamma_i \bar{M}}{1000\,\rho}$ | — |
| Fugazität | $\gamma_i Z R T$ | $\dfrac{\gamma_i \bar{M}\,P}{1000\,\rho}$ | $\dfrac{\gamma_i \bar{M}\,P}{1000\,\rho}$ |
| Partialdruck | $ZRT$ | — | — |

Tabelle 1: Umrechnungsfaktoren $\alpha_i$ der Konzentration für verschiedene Reaktionsbasen. $Z$: Kompressibilitätsfaktor; $\bar{M}$: mittlere Molmasse der Phase (kg kmol$^{-1}$); $\rho$: Phasendichte (kg m$^{-3}$); $\gamma_i$: Aktivitäts-/Fugazitätskoeffizient der Komponente $i$; $P$: Druck (Pa).



###### Reaktionsphasen und Reaktionsvolumen {#reaktionsphasen-und-reaktionsvolumen-.unnumbered}

Jeder Reaktion wird eine Reaktionsphase zugewiesen, die das Volumen, in dem die Reaktion stattfindet, und die Quelle der Komponentenkonzentrationen bestimmt.



<a id="tab:rxn_phases"></a>



| **Phase** | **Reaktionsvolumen $V_r$** | **Konzentrationsquelle** |
|:---|:---|:---|
| Flüssigkeit | $\dfrac{Q_L}{Q_L + Q_S}\,V$ $\dfrac{Q_L}{Q}\,V$ | Molarität der Flüssigphase |
| Dampf | $V_h$ $\dfrac{Q_V}{Q}\,V$ | Molarität der Dampfphase |
| Gemisch | $V + V_h$ | $C_i = \dot{n}_i / Q$ |
| Feststoff | $\dfrac{Q_S}{Q_L + Q_S}\,V$ $\dfrac{Q_S}{Q}\,V$ | $C_i = \dot{n}_{i,S} / Q_S$ |
| Dampf–Feststoff | $\dfrac{Q_S}{Q_L + Q_S}\,V$ $\dfrac{Q_S}{Q}\,V$ | $C_i = (\dot{n}_{i,V} + \dot{n}_{i,S}) / (Q_V + Q_S)$ |
| Flüssigkeit–Feststoff | $V$ | $C_i = (\dot{n}_{i,L} + \dot{n}_{i,S}) / (Q_L + Q_S)$ |

Tabelle 2: Reaktionsvolumen $V_r$ und Konzentrationsquelle für jede Reaktionsphase. $V$: Flüssigkeitsvolumen des Reaktors; $V_h$: Kopfraumvolumen; $Q_L, Q_V, Q_S, Q$: Volumenströme von Flüssigkeit, Dampf, Feststoff und Gesamtgemisch.



Im Modus mit einem Austritt ist das Reaktionsvolumen der anteilige Teil des gesamten Reaktorvolumens $V$ (mit dem Gesamtstrom $Q$ als Nenner). Im Modus mit zwei Austritten wird das Flüssigkeitsvolumen $V$ anhand ihrer Stromanteile auf Flüssigkeit und Feststoff aufgeteilt, und die Dampfreaktion findet im Kopfraum $V_{h}$ statt.

##### Kontinuierlicher Rührkesselreaktor (CSTR)

Der CSTR bildet einen ideal durchmischten Reaktor ab, in dem Zusammensetzung und Temperatur im Behälter gleichmäßig und gleich den Austrittsbedingungen sind. In DWSIM wird die stationäre Lösung mit einem pseudo-transienten Algorithmus gewonnen, der die instationäre Molbilanz zeitlich vorwärts integriert, bis der stationäre Zustand erreicht ist.

###### Eingabeparameter {#eingabeparameter-12-.unnumbered}



<a id="tab:cstr_params"></a>



<table>
<caption>Tabelle 3: Eingabeparameter des CSTR.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Parameter</strong></th>
<th style="text-align: left;"><strong>Symbol</strong></th>
<th style="text-align: left;"><strong>Einheit</strong></th>
<th style="text-align: left;"><strong>Beschreibung</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Reaktorvolumen</td>
<td style="text-align: left;"><span class="math inline">\(V\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Aktives Reaktionsvolumen von Flüssigkeit und Feststoff</td>
</tr>
<tr>
<td style="text-align: left;">Kopfraum</td>
<td style="text-align: left;"><span class="math inline">\(V_h\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volumen der Dampfphase (oberhalb des Flüssigkeitsspiegels)</td>
</tr>
<tr>
<td style="text-align: left;">Katalysatormenge</td>
<td style="text-align: left;"><span class="math inline">\(W_{\text{cat}}\)</span></td>
<td style="text-align: left;">kg</td>
<td style="text-align: left;">Katalysatormasse für heterogen katalytische Reaktionen</td>
</tr>
<tr>
<td style="text-align: left;">Druckverlust</td>
<td style="text-align: left;"><span class="math inline">\(\Delta P\)</span></td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">Vorgegebener Druckverlust über den Reaktor</td>
</tr>
<tr>
<td style="text-align: left;">Austrittstemperatur</td>
<td style="text-align: left;"><span class="math inline">\(T_{\text{out}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Vorgegebene Austrittstemperatur (nur im Modus Austrittstemperatur)</td>
</tr>
<tr>
<td style="text-align: left;">Konvergenztoleranz</td>
<td style="text-align: left;"><span class="math inline">\(\varepsilon\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Konvergenzkriterium der Zusammensetzung (Standard <span class="math inline">\(10^{-5}\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Max. Iterationen</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Maximale Anzahl der Konvergenziterationen (Standard 1000)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Nur im Modus Wärmeübertragung (siehe Abschnitt <a href="#eq:cstr_hx" data-reference-type="ref" data-reference="eq:cstr_hx">[eq:cstr_hx]</a>)</em></td>
</tr>
<tr>
<td style="text-align: left;">Gesamt-HTC</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Gesamtwärmedurchgangskoeffizient (Standard 500)</td>
</tr>
<tr>
<td style="text-align: left;">Wärmeübertragungsfläche</td>
<td style="text-align: left;"><span class="math inline">\(A\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span></td>
<td style="text-align: left;">Vom Benutzer vorgegebene Wärmeübertragungsfläche</td>
</tr>
<tr>
<td style="text-align: left;">Kühlmitteleintrittstemperatur</td>
<td style="text-align: left;"><span class="math inline">\(T_{c,\text{in}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Eintrittstemperatur des Kühlmittels</td>
</tr>
<tr>
<td style="text-align: left;">Kühlmittelmassenstrom</td>
<td style="text-align: left;"><span class="math inline">\(\dot{m}_c\)</span></td>
<td style="text-align: left;">kg s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Massenstrom des Kühlmittels (Modi mit variablem <span class="math inline">\(T_c\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Spezifische Wärmekapazität des Kühlmittels</td>
<td style="text-align: left;"><span class="math inline">\(c_{p,c}\)</span></td>
<td style="text-align: left;">J kg<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Spezifische Wärmekapazität des Kühlmittels (Standard 4180, Wasser)</td>
</tr>
<tr>
<td style="text-align: left;">Kühlmittelströmungsrichtung</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Konstante Temperatur, Gleichstrom oder Gegenstrom</td>
</tr>
<tr>
<td style="text-align: left;">Modus der Flächenberechnung</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Automatisch aus der Geometrie (<span class="math inline">\(A=4V/D\)</span>) oder vom Benutzer vorgegeben</td>
</tr>
<tr>
<td style="text-align: left;">Betriebsmittelstrom verwenden</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Kühlmitteleigenschaften aus dem angeschlossenen Betriebsmittel-Stoffstrom lesen</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Thermischer Wandwiderstand (optional)</em></td>
</tr>
<tr>
<td style="text-align: left;">Wandeigenschaften verwenden</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Berechnung des Wandwiderstands für <span class="math inline">\(U\)</span> aktivieren</td>
</tr>
<tr>
<td style="text-align: left;">Wandwerkstoff</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Stahl, Kohlenstoffstahl, Gusseisen, Edelstahl, PVC oder Kupfer</td>
</tr>
<tr>
<td style="text-align: left;">Wanddicke</td>
<td style="text-align: left;"><span class="math inline">\(\delta_w\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Dicke der Reaktorwand (Standard 0.005)</td>
</tr>
<tr>
<td style="text-align: left;">Innerer HTC</td>
<td style="text-align: left;"><span class="math inline">\(h_i\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Prozessseitiger Wärmeübergangskoeffizient (vom Benutzer oder automatisch)</td>
</tr>
<tr>
<td style="text-align: left;">Äußerer HTC</td>
<td style="text-align: left;"><span class="math inline">\(h_o\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Kühlmittelseitiger Wärmeübergangskoeffizient (vom Benutzer oder automatisch)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Automatische HTC-Berechnung (optional, erfordert Wandeigenschaften)</em></td>
</tr>
<tr>
<td style="text-align: left;">Rührerdurchmesser</td>
<td style="text-align: left;"><span class="math inline">\(d_{imp}\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Rührerdurchmesser für den Rührkessel <span class="math inline">\(h_i\)</span> (Standard 0.05)</td>
</tr>
<tr>
<td style="text-align: left;">Rührerdrehzahl</td>
<td style="text-align: left;"><span class="math inline">\(N\)</span></td>
<td style="text-align: left;">RPM</td>
<td style="text-align: left;">Drehzahl des Rührers (Standard 100)</td>
</tr>
<tr>
<td style="text-align: left;">Rührertyp</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Auswahl des Rührertyps (Flachblatt, Rushton, Schrägblatt, Propeller, Anker, Wendelband); legt die Nusselt-Konstante <span class="math inline">\(C\)</span> automatisch fest</td>
</tr>
<tr>
<td style="text-align: left;">Manteldurchmesser</td>
<td style="text-align: left;"><span class="math inline">\(D_j\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Außendurchmesser des ringförmigen Mantels (Standard 0.15)</td>
</tr>
<tr>
<td style="text-align: left;">Kühlmitteldichte</td>
<td style="text-align: left;"><span class="math inline">\(\rho_c\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Dichte des Kühlmittels (Standard 998, oder aus dem Betriebsmittelstrom)</td>
</tr>
<tr>
<td style="text-align: left;">Kühlmittelviskosität</td>
<td style="text-align: left;"><span class="math inline">\(\mu_c\)</span></td>
<td style="text-align: left;">Pa s</td>
<td style="text-align: left;">Dynamische Viskosität des Kühlmittels (Standard 0.001, oder aus dem Betriebsmittelstrom)</td>
</tr>
<tr>
<td style="text-align: left;">Wärmeleitfähigkeit des Kühlmittels</td>
<td style="text-align: left;"><span class="math inline">\(k_c\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Wärmeleitfähigkeit des Kühlmittels (Standard 0.6, oder aus dem Betriebsmittelstrom)</td>
</tr>
</tbody>
</table>



###### Bestimmende Gleichungen {#bestimmende-gleichungen-.unnumbered}

Im stationären Zustand lautet die Molbilanz für jede Komponente i im Reaktor



<a id="eq:cstr_balance"></a>

\[
\dot{n}_{i,\text{out}}=\dot{n}_{i,\text{in}}+\sum_{j}R_{i,j}\tag{1}
\]


wobei $n_{i,in}$ und $n_{i,out}$ die Molenströme am Eintritt und am Austritt sind und $R_{i,j}$ die Bildungsgeschwindigkeit der Komponente $i$ in Reaktion $j$ ist, die sich aus dem Geschwindigkeitsausdruck der Reaktion über das Reaktionsvolumen ergibt.

###### Verweilzeit {#verweilzeit-.unnumbered}

Die Verweilzeiten von Flüssigkeit und Dampf sind definiert als



<a id="eq:cstr_restime"></a>

\[
\tau_{L}=\frac{V}{Q_{L}+Q_{S}},\qquad\tau_{V}=\frac{V_{h}}{Q_{V}}\tag{2}
\]


Im Modus mit einem Austritt (kein separater Dampfaustritt) gilt $tau_{L}=tau_{V}=V/Q$ .

###### Betriebsmodi und Energiebilanz {#betriebsmodi-und-energiebilanz-.unnumbered}

###### Isothermer Modus {#isothermer-modus-.unnumbered}

Die Reaktortemperatur wird auf der Eintrittstemperatur $T_{0}$ konstant gehalten. Die erforderliche Wärmeleistung beträgt



<a id="eq:cstr_iso"></a>

\[
\dot{Q}=\sum_{i}\Delta H_{f,i}^{\circ}\,M_{i}\,\frac{\dot{n}_{i,\text{out}}-\dot{n}_{i,\text{in}}}{1000}+\dot{H}_{\text{out}}-\dot{H}_{\text{in}}\tag{3}
\]


wobei <span class="roman">$\Delta H_{f,i}^{\circ}$</span> die Standardbildungsenthalpie bei 25 °C (kJ/kmol), $M_{i}$ die molare Masse (kg/kmol) und <span class="roman">$\mathring{H}$</span> den Enthalpiestrom (kW) bezeichnet.

###### Adiabater Modus {#adiabater-modus-.unnumbered}

Die mit der Umgebung ausgetauschte Wärme ist null (Q = 0). Die Austrittstemperatur wird durch einen Enthalpie-Druck-Flash bestimmt. In jeder Iteration der Konvergenzschleife wird die Produktenthalpie berechnet aus



<a id="eq:cstr_adiabatic"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\dot{Q}_{\text{rxn}}\tag{4}
\]


wobei $\dot{Q}_{\text{rxn}}=\sum_{j}\dot{Q}_{\text{rxn},j}$ die gesamte von den Reaktionen freigesetzte Wärme ist. Anschließend wird ein Druck-Enthalpie-Flash durchgeführt, um die neue Temperatur zu erhalten.

###### Modus Austrittstemperatur {#modus-austrittstemperatur-.unnumbered}

Die Austrittstemperatur $T_{out}$ wird vom Benutzer vorgegeben. Die Wärmeleistung wird aus Gleichung  [3](#eq:cstr_iso) berechnet, wobei die Austrittsenthalpie bei $T_{out}$ ausgewertet wird.

###### Modus Wärmeübertragung {#modus-wärmeübertragung-.unnumbered}

In diesem Modus tauscht der Reaktor Wärme mit einem Betriebsmittelfluid (Mantel oder externer Wärmeübertrager) aus. Der Wärmestrom wird nach dem Newtonschen Abkühlungsgesetz berechnet:



<a id="eq:cstr_hx"></a>

\[
\dot{Q}=U\,A\,(T_{c}-T)\tag{5}
\]


wobei $U$ der Gesamtwärmedurchgangskoeffizient (W/m $^{2}$ /K), $A$ die Wärmeübertragungsfläche (m $^{2}$ ), $T_{c}$ die effektive Kühlmitteltemperatur und $T$ die Reaktortemperatur ist (gleich der Austrittstemperatur, da der CSTR ideal durchmischt ist). Die Produktenthalpie wird in jeder Iteration zu



<a id="eq:cstr_hx_balance"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\dot{Q}_{\text{rxn}}+\frac{\dot{Q}}{1000}\tag{6}
\]


Es werden drei Kühlmittelströmungskonfigurationen unterstützt:

- **Konstante Temperatur (*Constant Temperature*)**: Die Kühlmitteltemperatur ist auf $T_{c,in}$ festgelegt (z. B. siedendes oder kondensierendes Betriebsmittel oder sehr großer Kühlmittelstrom).

- **Gleichstrom (*Co-current*)** oder **Gegenstrom (*Counter-current*)**: Die Kühlmitteltemperatur ändert sich, während das Kühlmittel Wärme aufnimmt oder abgibt. Da der CSTR ideal durchmischt ist (einheitliche Temperatur auf der Prozessseite), liefern Gleichstrom und Gegenstrom dasselbe Ergebnis. Die effektive Kühlmitteltemperatur ist das arithmetische Mittel:



<a id="eq:cstr_Tc_eff"></a>

\[
T_{c,\text{eff}}=\frac{T_{c,\text{in}}+T_{c,\text{out}}}{2},\qquad T_{c,\text{out}}=T_{c,\text{in}}+\frac{\dot{Q}}{\dot{m}_{c}\,c_{p,c}}\tag{7}
\]


wobei $\dot{m}_{c}$ der Kühlmittelmassenstrom (kg/s) und $c_{p,c}$ die spezifische Wärmekapazität des Kühlmittels (J/kg/K) ist. Die Kühlmittelaustrittstemperatur $T_{c,out}$ wird iterativ gemeinsam mit der Reaktortemperatur berechnet.

Die Kühlmitteleigenschaften können als einfache Parameter (Eintrittstemperatur, Massenstrom, spezifische Wärmekapazität) vorgegeben oder aus einem angeschlossenen Betriebsmittel-Stoffstrom gelesen werden. Wenn ein Betriebsmittelstrom verwendet wird, bestimmen die Phaseneigenschaften des Stroms $c_{p,c}$ und $\dot{m}_{c}$ , und der Austritts-Betriebsmittelstrom wird mit der berechneten Kühlmittelaustrittstemperatur aktualisiert.

Wenn der Modus der Flächenberechnung auf **Automatisch aus der Geometrie** eingestellt ist, wird die Wärmeübertragungsfläche aus der Mantelfläche des zylindrischen Behälters berechnet:



<a id="eq:cstr_hx_area"></a>

\[
A=\pi\,D\,H=\frac{4\,V}{D}\tag{8}
\]


wobei $D$ der Reaktordurchmesser und $V$ das Reaktorvolumen ist. Alternativ kann der Benutzer die Fläche direkt vorgeben.

###### Thermischer Widerstand der Wand {#thermischer-widerstand-der-wand-.unnumbered}

Wenn **Wandeigenschaften verwenden (*Use Wall Properties*)** aktiviert ist, wird der Gesamtwärmedurchgangskoeffizient $U$ aus den Einzelwiderständen des inneren Films, der Reaktorwand und des äußeren Films berechnet:



<a id="eq:cstr_wall_resistance"></a>

\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{\delta_{w}}{k_{w}}+\frac{1}{h_{o}}\tag{9}
\]


wobei $h_{i}$ der prozessseitige (innere) Wärmeübergangskoeffizient, $h_{o}$ der kühlmittelseitige (äußere) Wärmeübergangskoeffizient, $\delta_{w}$ die Wanddicke und $k_{w}$ die Wärmeleitfähigkeit der Wand ist. Die Wärmeleitfähigkeit der Wand ist temperaturabhängig und wird aus dem gewählten Wandwerkstoff bestimmt (mit denselben Korrelationen wie in der Grundoperation Rohr). Die unterstützten Werkstoffe sind Stahl, Kohlenstoffstahl (*Carbon Steel*), Gusseisen (*Cast Iron*), Edelstahl (*Stainless Steel*), PVC und Handelsübliches Kupfer (*Commercial Copper*).

###### Automatische HTC-Berechnung {#automatische-htc-berechnung-.unnumbered}

Wenn die Wandeigenschaften aktiviert sind, kann DWSIM den inneren und den äußeren Wärmeübergangskoeffizienten optional automatisch aus den Eigenschaften des Prozessfluids und des Kühlmittels berechnen.

**Innerer HTC (*Internal HTC*) (Prozessseite):** Es wird eine Nusselt-Korrelation für Rührkessel verwendet:



<a id="eq:cstr_stirred_htc"></a>

\[
\text{Nu}=C\,\text{Re}_{imp}^{2/3}\,\text{Pr}^{1/3},\qquad h_{i}=\frac{\text{Nu}\,k}{D}\tag{10}
\]


wobei die Reynolds-Zahl des Rührers $\text{Re}_{imp}=\rho\,N\,d_{imp}^{2}/\mu$ ist, $N$ die Rührerdrehzahl (U/s), $d_{imp}$ der Rührerdurchmesser, $C$ die rührerabhängige Nusselt-Konstante (die automatisch aus dem gewählten Rührertyp bestimmt wird) und $\rho$ , $\mu$ , $k$ , $D$ die Dichte, die Viskosität, die Wärmeleitfähigkeit des Prozessfluids bzw. der Reaktordurchmesser sind.

**Äußerer HTC (*External HTC*) (Kühlmittelseite):** Es wird eine Dittus–Boelter-Korrelation für Ringspaltmäntel verwendet:



<a id="eq:cstr_jacket_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{0.4},\qquad h_{o}=\frac{\text{Nu}\,k_{c}}{D_{h}}\tag{11}
\]


wobei $D_{h}=D_{j}-D_{o}$ der hydraulische Durchmesser des ringförmigen Mantels, $D_{j}$ der Manteldurchmesser, $D_{o}=D+2\delta_{w}$ der Außendurchmesser der Wand ist und die Reynolds-Zahl aus Kühlmittelstrom, Dichte und Viskosität im ringförmigen Querschnitt $A_{ann}=\tfrac{\pi}{4}(D_{j}^{2}-D_{o}^{2})$ berechnet wird. Die Kühlmitteleigenschaften (Dichte, Viskosität, Wärmeleitfähigkeit, spezifische Wärmekapazität) können manuell vorgegeben oder aus einem angeschlossenen Betriebsmittelstrom gelesen werden.

###### Lösungsalgorithmus {#lösungsalgorithmus-1-.unnumbered}

Da die Austrittszusammensetzung von den Reaktionsgeschwindigkeiten abhängt, die ihrerseits (über die Annahme idealer Durchmischung) von der Austrittszusammensetzung abhängen, wird die stationäre Bilanz (Gleichung  [1](#eq:cstr_balance) ) iterativ mit einem pseudo-transienten Ansatz gelöst. Der Algorithmus verfolgt den molaren Bestand $N_{i}$ (mol) jeder Komponente im Reaktor und schreitet in diskreten Zeitschritten voran, bis die Zusammensetzung den stationären Zustand erreicht.







Schritt 1: Initialisierung Der Reaktorbestand wird aus dem Eintrittsstrom und der Verweilzeit initialisiert:





<a id="eq:cstr_init"></a>

\[
N_{i}^{(0)}=\dot{n}_{i,\text{in}}\;\tau\tag{12}
\]


Der anfängliche Zeitschritt ist $\Delta t=0.2\,\tau_{L}$ , mit einem Ersatzwert von 1 s, wenn $\tau_{L}=0$ gilt.







Schritt 2: Molare Bilanz In jeder Iteration $k$ werden die Reaktionsgeschwindigkeiten $R_{i}$ bei der aktuellen Zusammensetzung und Temperatur ausgewertet. Das Residuum der Molbilanz (mol/s) ist





<a id="eq:cstr_residual"></a>

\[
b_{i}=\dot{n}_{i,\text{in}}+R_{i}-\dot{n}_{i,\text{out}}\tag{13}
\]








Schritt 3: Anpassung des Zeitschritts. Der Zeitschritt wird zu Beginn jeder Iteration auf $\Delta t=0.2\,\tau_{L}$ zurückgesetzt und dann begrenzt, damit keine Komponente um mehr als 80% verbraucht wird:





<a id="eq:cstr_dt_limit"></a>

\[
\Delta t\leq\min_{i}\left\{ \frac{0.8\,N_{i}^{(k)}}{|b_{i}|}\;\bigg|\;b_{i}<0,\;N_{i}^{(k)}>0\right\}\tag{14}
\]


Das Zurücksetzen des Zeitschritts in jeder Iteration (statt ihn nur zu verkleinern) erlaubt große Schritte, wenn die Reaktionen langsam sind, und kleine Schritte, wenn sie schnell sind.







Schritt 4: Aktualisierung des Bestands Der Bestand wird aktualisiert und auf nicht negative Werte begrenzt:





<a id="eq:cstr_update"></a>

\[
N_{i}^{(k+1)}=\max\!\left(0,\;N_{i}^{(k)}+b_{i}\,\Delta t\right)\tag{15}
\]


Aus den aktualisierten Stoffmengenanteilen $y_{i}=N_{i}^{(k+1)}/\sum N_{j}^{(k+1)}$ werden Massenanteile berechnet, und die Austrittsmolenströme werden neu berechnet.







Schritt 5: Dämpfung von Schwingungen Wenn der Zusammensetzungsfehler $E^{(k)}$ gegenüber der vorherigen Iteration $E^{(k-1)}$ zunimmt, wird die Lösung gedämpft, indem sie mit der vorherigen Zusammensetzung gemischt wird:





<a id="eq:cstr_damping"></a>

\[
y_{i}^{(k+1)}\leftarrow(1-\lambda)\,y_{i}^{(k+1)}+\lambda\,y_{i}^{(k)},\qquad\lambda=\max\!\left(0.3,\;0.5^{n_{\text{osc}}}\right)\tag{16}
\]


wobei $n_{osc}$ die Anzahl aufeinanderfolgender oszillierender Iterationen ist. Dadurch wird verhindert, dass der Algorithmus unbegrenzt zwischen zwei Zuständen hin- und herspringt.







Schritt 6: Flash Berechnung Die Stromeigenschaften werden aktualisiert. In den Modi isotherm und Austrittstemperatur wird ein Temperatur-Druck-Flash durchgeführt. In den Modi adiabat und Wärmeübertragung bestimmt ein Druck-Enthalpie-Flash die neue Temperatur. Um die Rechenzeit zu verkürzen, werden Flash-Berechnungen in manchen Iterationen übersprungen, wenn in nicht adiabaten Modi die Konvergenz noch weit entfernt ist (in den Modi adiabat und Wärmeübertragung wird der Flash immer durchgeführt, weil die Temperatur eine gekoppelte Variable ist).

Schritt 7: Prüfung der Konvergenz Der Zusammensetzungsfehler ist





<a id="eq:cstr_comperr"></a>

\[
E^{(k)}=\sum_{i}\left|y_{i}^{(k+1)}-y_{i}^{(k)}\right|\tag{17}
\]


Die Schleife endet, wenn $E^{(k)}<\epsilon$ gilt. In den Modi adiabat und Wärmeübertragung wird zusätzlich die relative Temperaturänderung geprüft:



<a id="eq:cstr_temperr"></a>

\[
\frac{\left|T^{(k+1)}-T^{(k)}\right|}{T^{(k)}}<\varepsilon\tag{18}
\]


Beide Bedingungen müssen gleichzeitig erfüllt sein, damit der Algorithmus in den Modi adiabat und Wärmeübertragung konvergiert.

###### Umsätze der Komponenten {#umsätze-der-komponenten-.unnumbered}

Nach der Konvergenz wird der Umsatz jeder Komponente berechnet als



<a id="eq:cstr_conversion"></a>

\[
X_{i}=\frac{|\dot{n}_{i,\text{in}}-\dot{n}_{i,\text{out}}|}{\dot{n}_{i,\text{in}}},\qquad\dot{n}_{i,\text{in}}>0\tag{19}
\]


###### Austrittsmodi {#austrittsmodi-.unnumbered}

- Ein Austritt: Alle Phasen verlassen den Reaktor über einen einzigen Strom; die Austrittszusammensetzung entspricht der Gesamtzusammensetzung des Gemisches im Reaktor.

- Zwei Austritte: Dampf verlässt den Reaktor über Austritt 2; Flüssigkeit und Feststoff verlassen ihn über Austritt 1. Reaktionen in der Dampfphase finden im Kopfraumvolumen V_h statt; Reaktionen von Flüssigkeit und Feststoff finden im Reaktorvolumen V statt.

###### Dynamischer Modus {#dynamischer-modus-5-.unnumbered}

Im dynamischen Modus führt der CSTR pro Integrationsschritt eine einzige Iteration durch (der Zeitschritt wird vom Integrator des Fließbildes festgelegt). Der Akkumulationsstrom verfolgt den Reaktorinhalt über die Zeit, und Temperatur und Druck werden in jedem Schritt durch Flash-Berechnungen aktualisiert.

##### Strömungsrohrreaktor (PFR)

Der PFR bildet einen Rohrreaktor ab, in dem das Fluid ohne axiale Durchmischung durch das Rohr strömt. Zusammensetzung und Temperatur ändern sich entlang der Reaktorlänge. Die bestimmenden Gleichungen sind ein System gewöhnlicher Differentialgleichungen (ODEs), das über das Reaktorvolumen integriert wird.

###### Eingabeparameter {#eingabeparameter-13-.unnumbered}



<a id="tab:pfr_params"></a>



<table>
<caption>Tabelle 4: Eingabeparameter des PFR.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Parameter</strong></th>
<th style="text-align: left;"><strong>Symbol</strong></th>
<th style="text-align: left;"><strong>Einheit</strong></th>
<th style="text-align: left;"><strong>Beschreibung</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Reaktorvolumen</td>
<td style="text-align: left;"><span class="math inline">\(V\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Gesamtes aktives Volumen aller Rohre</td>
</tr>
<tr>
<td style="text-align: left;">Länge</td>
<td style="text-align: left;"><span class="math inline">\(L\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Rohrlänge</td>
</tr>
<tr>
<td style="text-align: left;">Durchmesser</td>
<td style="text-align: left;"><span class="math inline">\(D\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Rohrinnendurchmesser</td>
</tr>
<tr>
<td style="text-align: left;">Anzahl der Rohre</td>
<td style="text-align: left;"><span class="math inline">\(N_t\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Anzahl paralleler Rohre</td>
</tr>
<tr>
<td style="text-align: left;">Volumenschritt</td>
<td style="text-align: left;"><span class="math inline">\(\delta V\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Relativer Volumenschritt für die Integration (Standard 0.01)</td>
</tr>
<tr>
<td style="text-align: left;">Katalysatorbeladung</td>
<td style="text-align: left;"><span class="math inline">\(w_{\text{cat}}\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Katalysatormasse pro Reaktorvolumeneinheit</td>
</tr>
<tr>
<td style="text-align: left;">Lückengrad des Katalysators</td>
<td style="text-align: left;"><span class="math inline">\(\varepsilon_b\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Lückengrad der Schüttung</td>
</tr>
<tr>
<td style="text-align: left;">Durchmesser der Katalysatorpartikel</td>
<td style="text-align: left;"><span class="math inline">\(d_p\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Durchmesser der Katalysatorpartikel (für den Druckverlust)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Nur im Modus Wärmeübertragung (siehe Abschnitt <a href="#eq:pfr_hx" data-reference-type="ref" data-reference="eq:pfr_hx">[eq:pfr_hx]</a>)</em></td>
</tr>
<tr>
<td style="text-align: left;">Gesamt-HTC</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Gesamtwärmedurchgangskoeffizient (Standard 500)</td>
</tr>
<tr>
<td style="text-align: left;">Wärmeübertragungsfläche</td>
<td style="text-align: left;"><span class="math inline">\(A\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span></td>
<td style="text-align: left;">Vom Benutzer vorgegebene Wärmeübertragungsfläche (oder automatisch aus der Geometrie)</td>
</tr>
<tr>
<td style="text-align: left;">Modus der Flächenberechnung</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Automatisch aus der Rohrgeometrie oder vom Benutzer vorgegeben</td>
</tr>
<tr>
<td style="text-align: left;">Kühlmitteleintrittstemperatur</td>
<td style="text-align: left;"><span class="math inline">\(T_{c,\text{in}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Eintrittstemperatur des Kühlmittels</td>
</tr>
<tr>
<td style="text-align: left;">Kühlmittelmassenstrom</td>
<td style="text-align: left;"><span class="math inline">\(\dot{m}_c\)</span></td>
<td style="text-align: left;">kg s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Massenstrom des Kühlmittels (Modi mit variablem <span class="math inline">\(T_c\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Spezifische Wärmekapazität des Kühlmittels</td>
<td style="text-align: left;"><span class="math inline">\(c_{p,c}\)</span></td>
<td style="text-align: left;">J kg<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Spezifische Wärmekapazität des Kühlmittels (Standard 4180, Wasser)</td>
</tr>
<tr>
<td style="text-align: left;">Kühlmittelströmungsrichtung</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Konstante Temperatur, Gleichstrom oder Gegenstrom</td>
</tr>
<tr>
<td style="text-align: left;">Betriebsmittelstrom verwenden</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Kühlmitteleigenschaften aus dem angeschlossenen Betriebsmittel-Stoffstrom lesen</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Thermischer Wandwiderstand (optional)</em></td>
</tr>
<tr>
<td style="text-align: left;">Wandeigenschaften verwenden</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Berechnung des Wandwiderstands für <span class="math inline">\(U\)</span> aktivieren</td>
</tr>
<tr>
<td style="text-align: left;">Wandwerkstoff</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Stahl, Kohlenstoffstahl, Gusseisen, Edelstahl, PVC oder Kupfer</td>
</tr>
<tr>
<td style="text-align: left;">Wanddicke</td>
<td style="text-align: left;"><span class="math inline">\(\delta_w\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Rohrwanddicke (Standard 0.005)</td>
</tr>
<tr>
<td style="text-align: left;">Innerer HTC</td>
<td style="text-align: left;"><span class="math inline">\(h_i\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Prozessseitiger Wärmeübergangskoeffizient (vom Benutzer oder automatisch)</td>
</tr>
<tr>
<td style="text-align: left;">Äußerer HTC</td>
<td style="text-align: left;"><span class="math inline">\(h_o\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Kühlmittelseitiger Wärmeübergangskoeffizient (vom Benutzer oder automatisch)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Automatische HTC-Berechnung (optional, erfordert Wandeigenschaften)</em></td>
</tr>
<tr>
<td style="text-align: left;">Manteldurchmesser</td>
<td style="text-align: left;"><span class="math inline">\(D_j\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Außendurchmesser des ringförmigen Mantels (Standard 0.15)</td>
</tr>
<tr>
<td style="text-align: left;">Kühlmitteldichte</td>
<td style="text-align: left;"><span class="math inline">\(\rho_c\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Dichte des Kühlmittels (Standard 998, oder aus dem Betriebsmittelstrom)</td>
</tr>
<tr>
<td style="text-align: left;">Kühlmittelviskosität</td>
<td style="text-align: left;"><span class="math inline">\(\mu_c\)</span></td>
<td style="text-align: left;">Pa s</td>
<td style="text-align: left;">Dynamische Viskosität des Kühlmittels (Standard 0.001, oder aus dem Betriebsmittelstrom)</td>
</tr>
<tr>
<td style="text-align: left;">Wärmeleitfähigkeit des Kühlmittels</td>
<td style="text-align: left;"><span class="math inline">\(k_c\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Wärmeleitfähigkeit des Kühlmittels (Standard 0.6, oder aus dem Betriebsmittelstrom)</td>
</tr>
</tbody>
</table>



Die Reaktorgeometrie erfüllt



<a id="eq:pfr_geometry"></a>

\[
V=N_{t}\cdot\frac{\pi D^{2}}{4}\cdot L\tag{20}
\]


und entweder $L$ oder $D$ kann aus den beiden anderen Größen berechnet werden.

###### Bestimmende Gleichungen {#bestimmende-gleichungen-1-.unnumbered}

Der Molenstrom jeder Komponente i ändert sich entlang des Reaktorvolumens gemäß



<a id="eq:pfr_ode"></a>

\[
\frac{d\dot{n}_{i}}{dV}=-R_{i}\tag{21}
\]


wobei $R_{i}$ die Netto-Verbrauchsgeschwindigkeit der Komponente $i$ (mol/(m³·s)) ist, ausgewertet aus den Ausdrücken für die Reaktionsgeschwindigkeit. Das System wird von $V=0$ (Eintritt) bis $V=V_{total}$ (Austritt) integriert.

###### Verweilzeit {#verweilzeit-1-.unnumbered}



<a id="eq:pfr_restime"></a>

\[
\tau=\frac{V}{Q}\tag{22}
\]


wobei $Q$ der gesamte Volumenstrom am Eintritt ist.

###### Betriebsmodi und Energiebilanz {#betriebsmodi-und-energiebilanz-1-.unnumbered}

###### Isothermer Modus {#isothermer-modus-1-.unnumbered}

Die Temperatur ist entlang des Reaktors konstant: $T(V)=T_{0}$ . Die Wärmeleistung, die erforderlich ist, um diesen Zustand aufrechtzuerhalten, beträgt



<a id="eq:pfr_iso"></a>

\[
\dot{Q}=\sum_{i}\Delta H_{f,i}^{\circ}\,M_{i}\,\frac{\dot{n}_{i,\text{out}}-\dot{n}_{i,\text{in}}}{1000}+\dot{H}_{\text{out}}-\dot{H}_{\text{in}}\tag{23}
\]


###### Adiabater Modus {#adiabater-modus-1-.unnumbered}

Der Wärmeaustausch ist null ( $Q=0$ ). In jedem Volumenschritt wird die Temperatur aus der Enthalpiebilanz aktualisiert:



<a id="eq:pfr_adiabatic"></a>

\[
H_{\text{out}}(V+\Delta V)=H_{\text{in}}(V)-\Delta H_{\text{rxn}}(V)\tag{24}
\]


Ein Druck-Enthalpie-Flash in jedem Schritt liefert die neue Temperatur T(V + Delta V).

###### Nicht isothermer, nicht adiabater Modus {#nicht-isothermer-nicht-adiabater-modus-.unnumbered}

Ein externer Energiestrom liefert eine Wärmeleistung $Q_{ext}$ . In jedem Volumenschritt enthält der Enthalpiezuwachs die externe Wärme proportional zum Volumenanteil:



<a id="eq:pfr_noniso"></a>

\[
H_{\text{out}}=H_{\text{in}}-\Delta H_{\text{rxn}}+\dot{Q}_{\text{ext}}\cdot\delta V\tag{25}
\]


###### Modus Austrittstemperatur {#modus-austrittstemperatur-1-.unnumbered}

Die Temperatur wird linear von $T_{0}$ am Eintritt bis $T_{out}$ am Austritt interpoliert:



<a id="eq:pfr_outletT"></a>

\[
T(V)=T_{0}+(T_{\text{out}}-T_{0})\cdot\frac{V}{V_{\text{total}}}\tag{26}
\]


Die erforderliche Wärmeleistung wird nach der Integration aus der Gesamtenthalpiebilanz berechnet.

###### Modus Wärmeübertragung {#modus-wärmeübertragung-1-.unnumbered}

In diesem Modus tauscht der Reaktor Wärme mit einem Betriebsmittelfluid aus, das durch einen Mantel oder die Mantelseite strömt. In jedem Volumenschritt $\delta V$ beträgt der lokale Wärmestrom



<a id="eq:pfr_hx"></a>

\[
\delta\dot{Q}=U\,\delta A\,(T_{c}-T)\tag{27}
\]


wobei $U$ der Gesamtwärmedurchgangskoeffizient (W/m $^{2}$ /K), $T_{c}$ die lokale Kühlmitteltemperatur und $T$ die lokale Reaktortemperatur ist. Die lokale Wärmeübertragungsfläche $\delta A$ kann automatisch aus der Rohrgeometrie berechnet werden:



<a id="eq:pfr_dA"></a>

\[
\delta A=\pi\,D\,L\,\delta V\,N_{t}\tag{28}
\]


oder als vom Benutzer vorgegebener Anteil der Gesamtfläche: $\delta A=A_{\text{user}}\cdot\delta V$ . Die Enthalpiebilanz in jedem Volumenschritt wird zu



<a id="eq:pfr_hx_balance"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\Delta H_{\text{rxn}}+\frac{\delta\dot{Q}}{1000}\tag{29}
\]


Es werden drei Kühlmittelströmungskonfigurationen unterstützt:

- **Konstante Temperatur (*Constant Temperature*)**: Die Kühlmitteltemperatur $T_{c}$ ist über die gesamte Reaktorlänge konstant.

- **Gleichstrom (*Co-current*)**: Das Kühlmittel strömt in derselben Richtung wie das Prozessfluid. Die Kühlmitteltemperatur wird in jedem Volumenschritt aktualisiert:



<a id="eq:pfr_cocurrent"></a>

\[
T_{c}(V+\delta V)=T_{c}(V)-\frac{\delta\dot{Q}}{\dot{m}_{c}\,c_{p,c}}\tag{30}
\]


- **Gegenstrom (*Counter-current*)**: Das Kühlmittel strömt in der entgegengesetzten Richtung. Dies erfordert ein iteratives Schießverfahren: Die Kühlmittelaustrittstemperatur (am Eintrittsende des Reaktors) wird geschätzt, der Reaktor wird vorwärts integriert, wobei Prozess- und Kühlmitteltemperatur verfolgt werden, und die Kühlmitteleintrittstemperatur am Reaktoraustritt wird mit dem vorgegebenen Wert verglichen. Die Schätzung wird mit Relaxation aktualisiert, bis Konvergenz erreicht ist (Toleranz 0.1 K, Relaxationsfaktor 0.5, bis zu 50 Iterationen).

Die Kühlmitteleigenschaften können als einfache Parameter (Eintrittstemperatur, Massenstrom, spezifische Wärmekapazität) vorgegeben oder aus einem angeschlossenen Betriebsmittel-Stoffstrom gelesen werden. Wenn ein Betriebsmittelstrom angeschlossen ist, werden dessen Phaseneigenschaften für $c_{p,c}$ und $\dot{m}_{c}$ verwendet, und der Austritts-Betriebsmittelstrom wird mit den berechneten Austrittsbedingungen des Kühlmittels aktualisiert.

###### Thermischer Widerstand der Wand {#thermischer-widerstand-der-wand-1-.unnumbered}

Wenn **Wandeigenschaften verwenden (*Use Wall Properties*)** aktiviert ist, wird der Gesamtwärmedurchgangskoeffizient $U$ in jedem Volumenschritt aus den Einzelwiderständen berechnet:



<a id="eq:pfr_wall_resistance"></a>

\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{\delta_{w}}{k_{w}}+\frac{1}{h_{o}}\tag{31}
\]


wobei $h_{i}$ der rohrseitige (innere) Wärmeübergangskoeffizient, $h_{o}$ der mantelseitige (äußere) Wärmeübergangskoeffizient, $\delta_{w}$ die Rohrwanddicke und $k_{w}$ die Wärmeleitfähigkeit der Wand ist. Die Wärmeleitfähigkeit der Wand ist temperaturabhängig und wird aus dem gewählten Wandwerkstoff bestimmt (mit denselben Korrelationen wie in der Grundoperation Rohr). Die unterstützten Werkstoffe sind Stahl, Kohlenstoffstahl (*Carbon Steel*), Gusseisen (*Cast Iron*), Edelstahl (*Stainless Steel*), PVC und Handelsübliches Kupfer (*Commercial Copper*). Da $U$ über $k_{w}(T)$ von der Temperatur abhängt, wird es in jedem Volumenschritt neu berechnet.

###### Automatische HTC-Berechnung {#automatische-htc-berechnung-1-.unnumbered}

Wenn die Wandeigenschaften aktiviert sind, kann DWSIM den inneren und den äußeren Wärmeübergangskoeffizienten in jedem Volumenschritt optional automatisch aus den lokalen Eigenschaften des Prozessfluids und des Kühlmittels berechnen.

**Innerer HTC (*Internal HTC*) (Rohrseite):** Es wird die Dittus–Boelter-Korrelation verwendet:



<a id="eq:pfr_tube_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{n},\qquad h_{i}=\frac{\text{Nu}\,k}{D}\tag{32}
\]


wobei $n=0.4$ beim Heizen ( $T_{c}>T$ ) und $n=0.3$ beim Kühlen gilt, die Reynolds-Zahl $\text{Re}=\rho\,v\,D/\mu$ mit der Geschwindigkeit $v=\dot{m}/(\rho\,N_{t}\,\pi D^{2}/4)$ pro Rohr ist und für laminare Strömung eine minimale Nusselt-Zahl von 3.66 erzwungen wird. Die Eigenschaften des Prozessfluids (Dichte $\rho$ , Viskosität $\mu$ , Wärmekapazität $c_{p}$ , Wärmeleitfähigkeit $k$ ) werden in jedem Schritt dem Prozessstrom entnommen.

**Äußerer HTC (*External HTC*) (Mantelseite):** Es wird eine Dittus–Boelter-Korrelation für Ringspaltmäntel verwendet:



<a id="eq:pfr_jacket_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{0.4},\qquad h_{o}=\frac{\text{Nu}\,k_{c}}{D_{h}}\tag{33}
\]


wobei $D_{h}=D_{j}-D_{o}$ der hydraulische Durchmesser des ringförmigen Mantels, $D_{j}$ der Manteldurchmesser, $D_{o}=D+2\delta_{w}$ der Rohraußendurchmesser ist und die Reynolds-Zahl aus dem Kühlmittelstrom im ringförmigen Querschnitt $A_{ann}=\tfrac{\pi}{4}(D_{j}^{2}-D_{o}^{2})$ berechnet wird. Die Kühlmitteleigenschaften (Dichte, Viskosität, Wärmeleitfähigkeit) können manuell vorgegeben oder aus einem angeschlossenen Betriebsmittelstrom gelesen werden.

###### Integrationsverfahren für die ODEs {#integrationsverfahren-für-die-odes-.unnumbered}

DWSIM stellt fünf numerische Integratoren für den PFR bereit, die über die Löser-Option ausgewählt werden können:



<a id="tab:pfr_solvers"></a>



| **Index** | **Methode** | **Hinweise** |
|:--:|:---|:---|
| 0 | Implizites Runge–Kutta (5. Ordnung) | Empfohlen für steife Systeme |
| 1 | Explizites Runge–Kutta 4(5) | Für nicht steife Probleme |
| 2 | Adams–Moulton | Mehrschritt-Prädiktor–Korrektor |
| 3 | Gears BDF | Für sehr steife Systeme |
| 4 | OSLO RK4(5) | Adaptives Runge–Kutta mit integrierter Schrittweitensteuerung |

Tabelle 5: Verfügbare ODE-Löser für den PFR.



###### Adaptive Schrittweitensteuerung {#adaptive-schrittweitensteuerung-.unnumbered}

Der PFR verwendet eine zweistufige adaptive Strategie, um physikalisch gültige Lösungen sicherzustellen (nicht negative Molenströme).







Äußere Ebene Werden nach der Integration mit dem Standard-Volumenschritt delta V negative Molenströme festgestellt, wird die gesamte Berechnung mit einem kleineren Anteil wiederholt:





<a id="eq:pfr_outer_adapt"></a>

\[
\delta V\;\longrightarrow\;0.1\,\delta V\;\longrightarrow\;0.05\,\delta V\tag{34}
\]








Innere Ebene Werden in einem Volumenschritt negative Konzentrationen gefunden, wird der Schritt wiederholt halbiert:





<a id="eq:pfr_inner_adapt"></a>

\[
\delta V\;\leftarrow\;\frac{\delta V}{2}\tag{35}
\]


bis zu 30-mal. Negative Konzentrationen, die unterhalb des Schwellenwerts $|C_{i}|<10^{-6}$ mol/m³ liegen, werden auf null gesetzt, statt eine Schrittverkleinerung auszulösen.

###### Berechnung des Druckverlusts {#berechnung-des-druckverlusts-.unnumbered}

Der PFR unterstützt zwei Korrelationen für den Druckverlust, die automatisch danach ausgewählt werden, ob ein Katalysatorbett vorhanden ist.

###### Schüttung: Ergun-Gleichung {#schüttung-ergun-gleichung-.unnumbered}

Für Reaktoren mit einem Katalysatorbett beträgt der Druckverlust pro Längeneinheit



<a id="eq:ergun"></a>

\[
-\frac{dP}{dL}=\frac{150\,\mu\,(1-\varepsilon_{b})^{2}}{\varepsilon_{b}^{3}\,d_{p}^{2}}\,u+\frac{1.75\,\rho\,(1-\varepsilon_{b})}{\varepsilon_{b}^{3}\,d_{p}}\,u^{2}\tag{36}
\]


wobei $\mu$ die Fluidviskosität (Pa·s), $\epsilon_{b}$ der Lückengrad der Schüttung, $d_{p}$ der Partikeldurchmesser (m), $\rho$ die Fluiddichte (kg/m³) und $u$ die Leerrohrgeschwindigkeit (m/s) ist.

###### Leeres Rohr: Korrelation nach Beggs & Brill {#leeres-rohr-korrelation-nach-beggs-brill-.unnumbered}

Für leere Rohre (ohne Katalysator) wird die Mehrphasenströmungskorrelation nach Beggs & Brill verwendet, die den Flüssigkeitsanteil (Holdup), die Strömungsform und die Reibung für Gas-Flüssigkeits-Systeme berücksichtigt.

###### Umsätze der Komponenten {#umsätze-der-komponenten-1-.unnumbered}



<a id="eq:pfr_conversion"></a>

\[
X_{i}=\frac{|\dot{n}_{i,\text{in}}-\dot{n}_{i,\text{out}}|}{\dot{n}_{i,\text{in}}}\tag{37}
\]


###### Ausgabeprofile {#ausgabeprofile-.unnumbered}

Der PFR zeichnet Konzentration, Temperatur und Druck in jedem Volumenschritt auf und erzeugt so axiale Profile, die in der grafischen Oberfläche von DWSIM dargestellt werden können.

##### Vergleich von CSTR und PFR



<a id="tab:comparison"></a>



| **Merkmal** | **CSTR** | **PFR** |
|:---|:---|:---|
| Annahme zur Durchmischung | Ideal durchmischt | Ohne axiale Durchmischung |
| Lösungsverfahren | Pseudo-transiente Iteration | ODE-Integration über das Volumen |
| Räumliche Variation | Ohne (einheitlich) | Entlang der Reaktorlänge |
| Optionen für ODE-Löser | entfällt | 5 Löser verfügbar |
| Zwei Austritte (Aufteilung Dampf/Flüssigkeit) | Ja | Nein |
| Kopfraumvolumen | Ja | Nein |
| Dynamischer Modus | Ja | Nein |
| Druckverlust | Vom Benutzer vorgegeben | Ergun / Beggs & Brill |
| Katalysatorvorgabe | Gesamtmasse (kg) | Beladung (kg m$^{-3}$) |
| Axiale Profile | entfällt | T, P, Zusammensetzung über dem Volumen |
| Wärmeübertragung | $U\!\cdot\!A\!\cdot\!(T_c-T)$ | $U\!\cdot\!\delta A\!\cdot\!(T_c-T)$ pro Schritt |
| Kühlmittelströmungskonfigurationen | Konst. $T_c$, Gleich-/Gegenstrom | Konst. $T_c$, Gleich-/Gegenstrom |
| Betriebsmittelstrom | Optional | Optional |
| Thermischer Wandwiderstand | $1/U = 1/h_i +\delta_w/k_w + 1/h_o$ | Gleich |
| Automatischer innerer HTC | Rührkessel (Nu $= C\,\text{Re}_{imp}^{2/3}\,\text{Pr}^{1/3}$) | Dittus–Boelter (Rohrseite) |
| Automatischer äußerer HTC | Ringspaltmantel (Dittus–Boelter) | Ringspaltmantel (Dittus–Boelter) |

Tabelle 6: Zusammenfassender Vergleich der Modelle CSTR und PFR in DWSIM.



#### Allgemeine Reaktoren

##### Umsatzreaktor (*Conversion Reactor*)

###### Überblick {#überblick-22-.unnumbered}

Der Umsatzreaktor (*Conversion Reactor*) ist das einfachste in DWSIM verfügbare Reaktionsmodell. Der Benutzer gibt den Umsatzgrad einer oder mehrerer Reaktionen direkt vor, und das Modell berechnet die resultierende Austrittszusammensetzung und die Energiebilanz. Es benötigt weder kinetische Ausdrücke noch Gleichgewichtsdaten und eignet sich daher ideal für Vorstudien, die Überprüfung von Massenbilanzen oder Situationen, in denen nur der Gesamtumsatz bekannt ist.

###### Funktionsprinzip {#funktionsprinzip-.unnumbered}

Für jede dem Reaktor zugewiesene Reaktion definiert der Benutzer einen Umsatzwert zwischen 0 und 1 (oder einen temperaturabhängigen Ausdruck). Das Modell verbraucht die Basiskomponente entsprechend diesem Umsatz und passt alle übrigen Spezies über die Reaktionsstöchiometrie an.

Sind mehrere Reaktionen vorhanden, werden sie nach Rang (Priorität) gruppiert. Alle Reaktionen desselben Rangs werden gleichzeitig mit einem Simplex-Optimierungsalgorithmus gelöst, der die Menge der Reaktionsumsätze findet, die die vorgegebenen Umsätze erfüllen. Reaktionen unterschiedlichen Rangs werden nacheinander vom niedrigsten zum höchsten Rang gelöst, sodass die Produkte einer Gruppe zu den Edukten der nächsten werden.

###### Definition des Umsatzes {#definition-des-umsatzes-.unnumbered}

Der Umsatz der Basiskomponente von Reaktion \$j\$ ist definiert als:



<a id="eq:conv_def"></a>

\[
X_{j}=\frac{n_{0,j}-n_{f,j}}{n_{0,j}}\tag{38}
\]


wobei $n_{0,j}$ der anfängliche Molenstrom der Basiskomponente und $n_{f,j}$ ihr endgültiger Molenstrom ist. Der Umsatz kann ein fester Wert oder eine Funktion der Temperatur $T$ (in Kelvin) sein, die als mathematischer Ausdruck in den Reaktionseinstellungen eingegeben wird.

###### Berechnung der Molenströme {#berechnung-der-molenströme-.unnumbered}

Für eine Reaktion mit den stöchiometrischen Koeffizienten $\nu_{i}$ (negativ für Edukte, positiv für Produkte) und der Basiskomponente $b$ ist der Molenstrom jeder Spezies am Austritt:



<a id="eq:conv_moles"></a>

\[
n_{i,\text{out}}=n_{i,\text{in}}+\frac{\nu_{i}}{\left|\nu_{b}\right|}\cdot X_{j}\cdot n_{b,\text{in}}\tag{39}
\]


###### Parallele Reaktionen und Simplex-Optimierung {#parallele-reaktionen-und-simplex-optimierung-.unnumbered}

Haben zwei oder mehr Reaktionen desselben Rangs gemeinsame Edukte, werden ihre Umsätze gleichzeitig bestimmt. Das Modell baut eine Zielfunktion auf, die die Summe der quadrierten Differenzen zwischen den berechneten und den Zielumsätzen minimiert:



<a id="eq:conv_simplex"></a>

\[
\min_{\xi_{1},\dots,\xi_{m}}\sum_{j=1}^{m}\left(X_{j}^{\text{calc}}-X_{j}^{\text{target}}\right)^{2}\tag{40}
\]


Dieses Problem wird mit dem Simplex-Verfahren nach Nelder und Mead gelöst.

###### Energiebilanz {#energiebilanz-2-.unnumbered}

Nachdem die Austrittszusammensetzung bestimmt ist, liefert eine thermodynamische Flash-Berechnung (T-P oder P-H, je nach Betriebsmodus) die endgültige Phasenverteilung und die Eigenschaften. Die Reaktionswärme $\Delta H_{r}$ jeder Reaktion wird aus den Enthalpien der Komponenten berechnet.

Im isothermen Modus berechnet der Reaktor die Wärmeleistung $Q$ , die erforderlich ist, um die vorgegebene Temperatur zu halten:



<a id="eq:conv_energy"></a>

\[
Q=H_{\text{out}}-H_{\text{in}}\tag{41}
\]


Im adiabaten Modus ( $Q=0$ ) wird die Austrittstemperatur iterativ mit einem P-H-Flash bestimmt.

###### Unterstützte Betriebsmodi {#unterstützte-betriebsmodi-.unnumbered}



<a id="tab:conv_modes"></a>



| **Modus**                    | **Vorgegeben**            | **Berechnet**      |
|:-----------------------------|:--------------------------|:-------------------|
| Isotherm                     | $T_{\text{out}}$, $P$ | $Q$              |
| Adiabat                      | $P$ ($Q=0$)           | $T_{\text{out}}$ |
| Nicht isotherm/nicht adiabat | $Q$, $P$              | $T_{\text{out}}$ |

Tabelle 7: Betriebsmodi des Umsatzreaktors



###### Praktische Hinweise {#praktische-hinweise-.unnumbered}

- Stellen Sie sicher, dass der vorgegebene Umsatz die Begrenzung durch die limitierende Komponente nicht überschreitet, da das Modell sonst negative Molenströme erzeugen kann.

- Bei temperaturabhängigen Umsätzen muss der Ausdruck $T$ als Variable verwenden (Temperatur in Kelvin). Beispiel: `0.5 + 0.001*(T - 300)` .

- Verwenden Sie Reaktionsränge, um aufeinanderfolgende Reaktionsschritte zu modellieren (z. B. A → B → C), und weisen Sie dem ersten Schritt den niedrigeren Rang zu.

##### Gleichgewichtsreaktor (*Equilibrium Reactor*)

###### Überblick {#überblick-23-.unnumbered}

Der Gleichgewichtsreaktor (*Equilibrium Reactor*) berechnet die Austrittszusammensetzung auf Basis des chemischen Gleichgewichts. Statt vorzugeben, wie schnell oder wie weit eine Reaktion abläuft, definiert der Benutzer die Gleichgewichtsbeziehung, und das Modell findet die Menge der Reaktionsumsätze, die diese Gleichgewichtsbedingungen gleichzeitig erfüllen.

Dieses Modell ist geeignet, wenn die Reaktionen so schnell sind, dass sich der Austrittsstrom dem thermodynamischen Gleichgewicht nähert, was bei Hochtemperaturprozessen wie Reformierung, Wassergas-Shift und Verbrennung üblich ist.

###### Funktionsprinzip {#funktionsprinzip-1-.unnumbered}

Für jede Gleichgewichtsreaktion benötigt das Modell die Gleichgewichtskonstante \$K\_{eq}\$ als Funktion der Temperatur. Anhand der Gleichgewichtsausdrücke und der Zulaufzusammensetzung löst das Modell ein System nichtlinearer Gleichungen, um die Reaktionsumsätze \$\xi_j\$ zu finden, die alle Gleichgewichtsbedingungen gleichzeitig erfüllen.

###### Gleichgewichtskonstante {#gleichgewichtskonstante-.unnumbered}

Die Gleichgewichtskonstante kann auf mehrere Arten vorgegeben werden:



<a id="tab:eq_Ke_bases"></a>



| **Basis**            | **Ausdruck**                        |
|:---------------------|:------------------------------------|
| Aktivität            | $K_a = \prod_i a_i^{\nu_i}$       |
| Fugazität            | $K_f = \prod_i \hat{f}_i^{\nu_i}$ |
| Molare Konzentration | $K_c = \prod_i C_i^{\nu_i}$       |
| Stoffmengenanteil    | $K_x = \prod_i x_i^{\nu_i}$       |
| Partialdruck         | $K_p = \prod_i p_i^{\nu_i}$       |

Tabelle 8: Verfügbare Basen für die Gleichgewichtskonstante



Die Temperaturabhängigkeit von $K_{eq}$ kann in drei Formen vorgegeben werden:

1.  Konstanter Wert: eine einzelne Zahl.

2.  Ausdruck: eine mathematische Formel mit \$T\$ (in Kelvin).

3.  Aus Gibbs-Energie: automatisch berechnet aus der freien Standardbildungsenthalpie der Spezies:



<a id="eq:eq_Ke_gibbs"></a>

\[
\ln K_{eq}(T)=-\frac{\Delta G_{r}^{\circ}(T)}{RT}\tag{42}
\]


wobei $\Delta G_{r}^{\circ}=\sum_{i}\nu_{i},G_{f,i}^{\circ}$ die freie Standardreaktionsenthalpie ist.

###### Gleichgewichtsgleichung {#gleichgewichtsgleichung-.unnumbered}

Für jede Reaktion $j$ lautet die Gleichgewichtsbedingung in logarithmischer Form:



<a id="eq:eq_condition"></a>

\[
f_{j}(\boldsymbol{\xi})=\sum_{i}\nu_{i,j}\ln\!\left(\frac{n_{i}(\boldsymbol{\xi})}{n_{\text{total}}(\boldsymbol{\xi})}\right)-\ln K_{eq,j}(T)=0\tag{43}
\]


wobei $n_{i}(\boldsymbol{\xi})$ die Molenströme als Funktionen aller Reaktionsumsätze und $n_{\text{total}}$ der gesamte Molenstrom ist. Die genaue Form hängt von der gewählten Basis ab (Aktivität, Fugazität usw.).

###### Lösungsverfahren {#lösungsverfahren-2-.unnumbered}

Das System aus \$m\$ nichtlinearen Gleichungen (eine je Reaktion) mit $m$ Unbekannten (den Reaktionsumsätzen $\xi_{1},\dots,\xi_{m}$ ) wird mit einem Newton-Raphson-Verfahren gelöst. Die Jacobi-Matrix wird numerisch geschätzt, und die Umsätze werden iterativ aktualisiert:



<a id="eq:eq_newton"></a>

\[
\boldsymbol{\xi}^{(k+1)}=\boldsymbol{\xi}^{(k)}-\mathbf{J}^{-1}\cdot\mathbf{f}\!\left(\boldsymbol{\xi}^{(k)}\right)\tag{44}
\]


Die Iteration läuft, bis die Residuen unterhalb der vorgegebenen Toleranz liegen (Standard: $10^{-6}$ ). Um die Robustheit zu verbessern, begrenzt das Modell die Schrittweite jeder Aktualisierung der Umsätze, damit das Verfahren nicht in nicht physikalische Bereiche (negative Molenströme) hineinschießt.

###### Energiebilanz {#energiebilanz-3-.unnumbered}

Die Energiebilanz funktioniert genauso wie beim Umsatzreaktor (*Conversion Reactor*):

- **Isothermer Modus:** Das Modell berechnet die Wärmeleistung $Q$ , die erforderlich ist, um die vorgegebene Temperatur zu halten.

- **Adiabater Modus:** Die Austrittstemperatur wird iterativ bestimmt (das Gleichgewicht muss bei jeder Kandidatentemperatur neu gelöst werden, bis $Q=0$ gilt).

###### Praktische Hinweise {#praktische-hinweise-1-.unnumbered}

- Wenn Sie die Option „Aus Gibbs-Energie“ für $K_{eq}$ verwenden, hängt die Genauigkeit von der Qualität der Daten zur freien Bildungsenthalpie in der Komponentendatenbank ab.

- Bei Reaktionen mit sehr großen oder sehr kleinen Gleichgewichtskonstanten hilft die logarithmische Formulierung, einen numerischen Überlauf zu vermeiden.

- Der Newton-Raphson-Löser kann gute Startwerte erfordern. Versuchen Sie bei schwierigen Fällen, zunächst eine näher liegende Starttemperatur oder einen einfacheren Reaktionssatz vorzugeben.

##### Gibbs-Reaktor

###### Überblick {#überblick-24-.unnumbered}

Der Gibbs-Reaktor (*Gibbs Reactor*) findet die Austrittszusammensetzung, die die gesamte Gibbs-Energie des Systems unter den Nebenbedingungen der Elementbilanz minimiert. Anders als beim Gleichgewichtsreaktor (*Equilibrium Reactor*) muss der Benutzer nicht angeben, welche Reaktionen ablaufen. Das Modell bestimmt die Gleichgewichtszusammensetzung automatisch anhand thermodynamischer Prinzipien.

Dies ist das allgemeinste verfügbare Gleichgewichtsmodell. Es ist besonders nützlich, wenn das Reaktionsnetzwerk komplex oder unbekannt ist, da nur die Liste der möglichen Produktspezies definiert werden muss.

###### Thermodynamische Grundlage {#thermodynamische-grundlage-.unnumbered}

Bei konstanter Temperatur und konstantem Druck erreicht ein geschlossenes System das Gleichgewicht, wenn seine gesamte Gibbs-Energie ein Minimum hat. Die gesamte Gibbs-Energie des Gemisches ist:



<a id="eq:gibbs_total"></a>

\[
G_{\text{total}}=\sum_{i=1}^{N}n_{i}\,\mu_{i}=\sum_{i=1}^{N}n_{i}\left[G_{f,i}^{\circ}+RT\ln\!\left(\frac{n_{i}}{\sum_{k}n_{k}}\right)\right]\tag{45}
\]


wobei $n_{i}$ die Stoffmenge der Spezies \$i\$, \$\mu_i\$ ihr chemisches Potenzial, $G_{f,i}^{\circ}$ die freie Standardbildungsenthalpie, $R$ die Gaskonstante und $T$ die absolute Temperatur ist.

###### Optimierungsproblem {#optimierungsproblem-.unnumbered}

Das Modell löst die folgende Minimierung unter Nebenbedingungen:



<a id="eq:gibbs_min"></a>

\[
\min_{\mathbf{n}}\;G_{\text{total}}(\mathbf{n})\tag{46}
\]


unter den Nebenbedingungen der Elementbilanz:



<a id="eq:gibbs_elem"></a>

\[
\sum_{i=1}^{N}a_{e,i}\,n_{i}=b_{e},\quad e=1,\dots,E\tag{47}
\]


und der Nichtnegativität:



<a id="eq:gibbs_nonneg"></a>

\[
n_{i}\geq0,\quad i=1,\dots,N\tag{48}
\]


wobei $a_{e,i}$ die Anzahl der Atome des Elements $e$ in der Spezies $i$ , $b_{e}$ die Gesamtmenge des Elements $e$ im Zulauf (erhalten) und $E$ die Anzahl der verschiedenen Elemente ist.

###### Lösungsverfahren {#lösungsverfahren-3-.unnumbered}

DWSIM verwendet den Löser IPOPT (Interior Point OPTimizer), einen modernen Algorithmus der nichtlinearen Programmierung. Die wichtigsten Merkmale der Implementierung sind:

- **Aufbau der Elementmatrix:** Das Modell baut die Matrix $\mathbf{A}=[a_{e,i}]$ automatisch aus den Summenformeln aller vorhandenen Spezies auf.

- **Startschätzung durch lineare Programmierung:** Vor dem Aufruf von IPOPT löst das Modell ein vereinfachtes LP-Problem, um einen zulässigen Startpunkt zu erhalten, was die Zuverlässigkeit der Konvergenz deutlich verbessert.

- **Mehrphasenunterstützung:** Die Gibbs-Energie enthält Beiträge der Dampf-, der Flüssig- und der Feststoffphase, jeweils mit geeigneten Fugazitätsmodellen.

###### Betriebsmodi {#betriebsmodi-4-.unnumbered}

Der Gibbs-Reaktor unterstützt zwei unterschiedliche Berechnungsansätze:



<a id="tab:gibbs_modes"></a>



| **Modus** | **Beschreibung** |
|:---|:---|
| Direkte Minimierung | Minimiert die gesamte Gibbs-Energie, ohne dass Reaktionsdefinitionen erforderlich sind. Der Benutzer wählt nur aus, welche Spezies vorhanden sein dürfen. |
| Reaktionsumsätze | Verwendet vorgegebene Reaktionen und minimiert $G$ bezüglich der Reaktionsumsätze $\xi_j$, ähnlich wie der Gleichgewichtsreaktor, jedoch durch Optimierung statt durch Nullstellensuche. |

Tabelle 9: Berechnungsmodi des Gibbs-Reaktors



Bei den thermischen Modi gelten dieselben Optionen wie bei den anderen Reaktoren (isotherm, adiabat und vorgegebene Wärmeleistung).

###### Praktische Hinweise {#praktische-hinweise-2-.unnumbered}

- Im Modus der direkten Minimierung bestimmt die Menge der aufgenommenen Spezies die Lösung. Fehlt eine mögliche Produktspezies in der Liste, kann sie im Austritt nicht auftreten. Umgekehrt führt die Aufnahme zu vieler thermodynamisch vernachlässigbarer Spezies in der Regel nicht zu Problemen; ihre Gleichgewichtsmengen sind dann einfach sehr klein.

- Der Gibbs-Reaktor ist tendenziell rechenaufwendiger als der Gleichgewichtsreaktor, weil er ein vollständiges nichtlineares Optimierungsproblem löst. Für einfache, klar definierte Reaktionssysteme kann der Gleichgewichtsreaktor effizienter sein.

- Der adiabate Modus erfordert eine äußere Iterationsschleife über die Temperatur, was die Rechenzeit erhöht. Ein vernünftiger Startwert für die Temperatur unterstützt die Konvergenz.

- Wenn der Löser Unlösbarkeit meldet, prüfen Sie, ob die Elementbilanzen konsistent sind (d. h. ob alle im Zulauf vorhandenen Elemente in den gewählten Produktspezies untergebracht werden können).

##### Gibbs-Reaktor (Reaktoro)




![Modell des Gibbs-Reaktors (Reaktoro)](images/screens80/reaktorogibbs.png)

*Modell des Gibbs-Reaktors (Reaktoro)*



Die Reaktoro-Version des Gibbs-Reaktors (*Gibbs Reactor*) ist ein isothermer Reaktor für allgemeine Zwecke, bei dem die Produktspezies im laufenden Betrieb bestimmt werden. Der Benutzer definiert die reaktiven Komponenten, die aktiven Elemente und weitere Parameter. Die entstehenden Produkte ergeben sich aus der freien Gibbs-Energie (*Gibbs Free Energy*) des Gesamtsystems entsprechend den gewählten Edukten und Elementen.

###### Anleitung zu Einrichtung und Berechnung {#anleitung-zu-einrichtung-und-berechnung-4-.unnumbered}

1.  Richten Sie die Reaktoranschlüsse ein.

2.  Phasen: Wählen Sie die aktiven Phasen (wässrig, gasförmig, flüssig und mineralisch) im Reaktoraustritt aus. Sie müssen mindestens eine Phase auswählen.

3.  Druckverlust (*Pressure Drop*): Legen Sie den Druckverlust über den Reaktor fest.

4.  Komponentendatenbank (*Component Database*): Wählen Sie die zu verwendende Komponentendatenbank aus.

5.  Stoffdatenpaket (*Property Package*): Wählen Sie das zu verwendende Stoffdatenpaket aus.

6.  Komponenten: Wählen Sie die Komponenten aus, die dem Reaktor zugeführt werden.

7.  Elemente: Wählen Sie die aktiven Elemente im Reaktor aus.

8.  Komponentennamen: Sie können die Zuordnungen der Komponentennamen ändern, damit sie bestimmten Komponenten in der aktuell gewählten Datenbank entsprechen.

9.  Führen Sie die Berechnung einmal aus, um eine Liste der Produktspezies zu erhalten.

10. Gehen Sie zurück zum Editor und ordnen Sie die Produktspezies wieder den DWSIM-Komponenten zu. Wenn mehr als eine Spezies derselben Komponente zugeordnet ist, ist der Austrittsstrom der Komponente die Summe der Ströme der zugeordneten Spezies.

11. Führen Sie die Berechnung erneut aus, um die korrekten Produktströme zu erhalten.

