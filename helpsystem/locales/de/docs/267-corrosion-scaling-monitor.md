# Corrosion & Scaling Monitor

Der *Corrosion & Scaling Monitor* (CSM) bewertet Korrosions- und Belagsrisiken in Rohren, Wärmeübertragern und metallischen Apparaten anhand eines wässrigen DWSIM-Stoffstroms. Er ist eine Erweiterung einer Grundoperation: Er wird an ein Rohrsegment (*Pipe Segment*), einen Wärmeübertrager (*Heat Exchanger*) oder einen erweiterten Rohrbündel-Wärmeübertrager (*Advanced Shell-and-Tube Heat Exchanger*) über **Werkzeuge** $\rightarrow$ **Verwaltung der Grundoperationserweiterungen** (*Tools \> Unit Operation Extension Manager*) angehängt und läuft jedes Mal, wenn die Host-Grundoperation berechnet wird. Er liest den Eintrittsstrom des Hosts und dessen berechnete Temperatur-, Druck- und Geschwindigkeitsprofile und lässt jeden Strom unverändert. Die Ergebnisse werden als zusätzliche Eigenschaften der Host-Grundoperation geschrieben (Schlüssel, die mit `CSA_` beginnen) und als Markdown-Bericht in `CSA_MarkdownReport`, der in der Markdown-Berichtsanzeige (*Markdown Report Viewer*) geöffnet wird.

Die Berechnung ist in vier aufeinanderfolgende Module gegliedert: (1) Ionenspeziation; (2) Korrosionsraten; (3) Belagsindizes; (4) Restnutzungsdauer und Inhibitordosierung.

#### Ionenspeziation {#sec:csm:speciation}

Die Ionenspeziation bestimmt die Konzentrationen und Aktivitäten der Ionen in Lösung aus der analytischen (Gesamt-)Zusammensetzung des Stroms (Gesamtkohlenstoff, Sulfid, Sulfat und Metallkationenkonzentrationen) und den Betriebsbedingungen $T$ und $P$.

##### Ionenstärke {#ionenstärke-2-.unnumbered}

Die Ionenstärke $I$ (mol kg$^{-1}$) wird berechnet als:


<a id="eq:ionic_strength"></a>

\[
I = \frac{1}{2}\sum_{i} m_i z_i^2\tag{1}
\]


wobei $m_i$ die Molalität des Ions $i$ (mol kg$^{-1}$) und $z_i$ seine Ladungszahl ist.

##### Aktivitätskoeffizienten {#aktivitätskoeffizienten-2-.unnumbered}

Es wird das erweiterte Debye–Hückel-Modell (EDHE) mit individuellen Ionengrößenparametern $a_i$ verwendet:


<a id="eq:edhe"></a>

\[
\log_{10}\gamma_i
    = -\frac{A\,z_i^2\,\sqrt{I}}{1 + B\,a_i\,\sqrt{I}}\tag{2}
\]


Die Debye–Hückel-Parameter $A$ und $B$ ändern sich mit der Temperatur nach den Korrelationen von :


<a id="eq:A_DH"></a><a id="eq:B_DH"></a>

\[
\begin{align}
  A(T) &= 1.131 + 1.335\times10^{-3}(T-298.15)
            + 1.164\times10^{-5}(T-298.15)^2
  \tag{3} \\
  B(T) &= 3.281 + 5.793\times10^{-3}(T-298.15)
  \tag{4}
\end{align}
\]


wobei $T$ die Temperatur in Kelvin ist. Für Ionenstärken über 0.5 mol kg$^{-1}$ wird alternativ das Davies-Modell verwendet:


<a id="eq:davies"></a>

\[
\log_{10}\gamma_i
    = -A\,z_i^2
      \left(\frac{\sqrt{I}}{1+\sqrt{I}} - 0.3\,I\right)\tag{5}
\]


##### Gleichgewichtskonstanten {#gleichgewichtskonstanten-.unnumbered}

Alle Gleichgewichtskonstanten werden auf die Temperatur korrigiert. Die Ionisationskonstante von Wasser folgt :


<a id="eq:Kw"></a>

\[
\ln K_w(T)
    = -\frac{4808.1}{T} - 7.077\ln T + 26.88\tag{6}
\]


Für das Carbonatsystem sind die erste und die zweite Dissoziationskonstante der Kohlensäure:


<a id="eq:Ka1"></a><a id="eq:Ka2"></a>

\[
\begin{align}
  \log_{10}K_{a1,\mathrm{CO_{2}}}(T)
    &\approx -6.35 + 5.0\times10^{-3}(T-298.15)
  \tag{7} \\
  \log_{10}K_{a2,\mathrm{CO_{2}}}(T)
    &\approx -10.33 - 1.4\times10^{-2}(T-298.15)
  \tag{8}
\end{align}
\]


und für das Sulfidsystem :


<a id="eq:Ka1H2S"></a>

\[
\log_{10}K_{a1,\mathrm{H_{2}S}}(T)
    \approx -6.99 - 6.0\times10^{-3}(T-298.15)\tag{9}
\]


##### Lösungsverfahren {#lösungsverfahren-5-.unnumbered}

Die elektrische Ladungsbilanz der Lösung lautet:


<a id="eq:charge_balance"></a>

\[
\sum_{\mathrm{cations}} z_i m_i
    = \sum_{\mathrm{anions}} |z_j| m_j\tag{10}
\]


Der pH-Wert wird iterativ mit dem Newton–Raphson-Verfahren bestimmt, bis $|\Delta\mathrm{pH}| < 10^{-8}$ und $|\Delta I| < 10^{-6}$ gilt, wobei die Aktivitätskoeffizienten in jeder Iteration neu berechnet werden. Die Aktivität jeder Spezies ist dann:


<a id="eq:activity"></a>

\[
a_i = \gamma_i \, m_i\tag{11}
\]


Tabelle [1](#tab:ion_params) listet die Ionengrößenparameter $a_i$ und die Ladungen $z_i$ auf, die im EDHE-Modell verwendet werden.



<a id="tab:ion_params"></a>



| Ion              | Formel          | $z_i$ | $a_i$ (Å) |
|:-----------------|:----------------|:-------:|:-----------:|
| Wasserstoff      | H$^{+}$       |    1    |     9.0     |
| Hydroxid         | OH$^{-}$      |   -1    |     3.5     |
| Calcium          | Ca$^{2+}$     |    2    |     6.0     |
| Magnesium        | Mg$^{2+}$     |    2    |     8.0     |
| Barium           | Ba$^{2+}$     |    2    |     5.0     |
| Strontium        | Sr$^{2+}$     |    2    |     5.0     |
| Eisen(II)        | Fe$^{2+}$     |    2    |     6.0     |
| Eisen(III)       | Fe$^{3+}$     |    3    |     9.0     |
| Natrium          | Na$^{+}$      |    1    |     4.0     |
| Kalium           | K$^{+}$       |    1    |     3.0     |
| Chlorid          | Cl$^{-}$      |   -1    |     3.0     |
| Sulfat           | SO$_{4}^{2-}$ |   -2    |     4.0     |
| Hydrogencarbonat | HCO$_{3}^{-}$ |   -1    |     4.0     |
| Carbonat         | CO$_{3}^{2-}$ |   -2    |     4.5     |
| Hydrogensulfid   | HS$^{-}$      |   -1    |     3.5     |
| Sulfid           | S$^{2-}$      |   -2    |     5.0     |

Tabelle 1: Ionenparameter für das erweiterte Debye–Hückel-Modell .



#### Modelle der Korrosionsrate {#sec:csm:corrosion}

Drei Korrosionsmechanismen werden unabhängig voneinander bewertet. Die gesamte Korrosionsrate wird konservativ als Summe der einzelnen Beiträge abgeschätzt:


<a id="eq:CR_total"></a>

\[
\mathrm{CR}_{\mathrm{total}} = \mathrm{CR}_{\mathrm{CO_{2}}}
                               + \mathrm{CR}_{\mathrm{O_{2}}}
                               + \mathrm{CR}_{\mathrm{H_{2}S}}\tag{12}
\]


Das Risiko wird nach den Schwellenwerten von NACE SP0775 (Tabelle [2](#tab:corr_risk)) klassifiziert.



<a id="tab:corr_risk"></a>



| Klassifizierung  | $\mathrm{CR}_{\mathrm{total}}$ (mm/yr) |
|:-----------------|:----------------------------------------:|
| Vernachlässigbar |                $<0.025$                |
| Niedrig          |            $0.025$–$0.1$             |
| Mäßig            |             $0.1$–$0.25$             |
| Hoch             |             $0.25$–$1.0$             |
| Schwer           |                 $>1.0$                 |

Tabelle 2: Klassifizierung des Korrosionsrisikos .



##### CO$_{2}$-Korrosion: Modell von de Waard & Milliams {#sec:csm:co2}

Die CO$_{2}$-Korrosionsrate wird mit dem Modell von de Waard & Milliams berechnet, das für Öl- und Gassysteme umfassend validiert wurde:


<a id="eq:CR_CO2_base"></a>

\[
\log_{10}\mathrm{CR}_{\mathrm{base}}
    = 5.8 - \frac{1710}{T} + 0.67\,\log_{10}p_{\mathrm{CO_{2}}}\tag{13}
\]


wobei $T$ die Temperatur in Kelvin und $p_{\mathrm{CO_{2}}}$ der CO$_{2}$-Partialdruck in bar ist. Dies ist die Gleichung hinter dem Nomogramm von de Waard–Milliams. Das Ergebnis ist in mm/yr für blanken Kohlenstoffstahl im Bezugszustand ($\mathrm{pH} \approx 3.8$, ohne schützenden Film) angegeben.

Die korrigierte Rate ist:


<a id="eq:CR_CO2"></a>

\[
\mathrm{CR}_{\mathrm{CO_{2}}}
    = \mathrm{CR}_{\mathrm{base}}\;
      f_{T}\; f_{\mathrm{pH}}\; f_{m}\; f_{\mathrm{mat}}\tag{14}
\]


**Temperaturfaktor** $f_{T}$: Oberhalb von etwa 60 °C wird eine ausgefallene FeCO$_{3}$-Schicht schützend und verringert die Korrosionsrate. Die Werte beruhen auf NORSOK M-506 (Tabelle [3](#tab:fT)).



<a id="tab:fT"></a>



| Temperatur (°C) | $f_{T}$ |
|:---------------:|:---------:|
|     $<60$     |   1.00    |
|      60–80      |   0.80    |
|     80–100      |   0.60    |
|     100–120     |   0.30    |
|    $>120$     |   0.15    |

Tabelle 3: Temperaturfaktor $f_{T}$ für die CO$_{2}$-Korrosion .



**pH-Faktor** $f_{\mathrm{pH}}$: Korrektur bezogen auf den Referenz-pH-Wert einer reinen CO$_{2}$-Lösung (ohne zugesetzte Alkalinität):


<a id="eq:f_pH"></a>

\[
f_{\mathrm{pH}}
    = \min\!\left(10,\;
        10^{0.317\,(\mathrm{pH}_{\mathrm{ref}} - \mathrm{pH})}\right)\tag{15}
\]


Die Obergrenze von 10 verhindert, dass der pH-Wert die Rate um mehr als eine Größenordnung unter den Referenzwert senkt.

**Stofftransportfaktor** $f_{m}$: Die Reaktion an der Stahloberfläche und der Transport von gelöstem CO$_{2}$ zur Wand wirken als in Reihe geschaltete Widerstände :


<a id="eq:resistances"></a><a id="eq:Vm"></a><a id="eq:fm"></a>

\[
\begin{align}
  \frac{1}{\mathrm{CR}} &= \frac{1}{V_{r}} + \frac{1}{V_{m}} \tag{16} \\
  V_{m} &= 2.45\,\frac{U^{0.8}}{d^{0.2}}\,p_{\mathrm{CO_{2}}} \tag{17} \\
  f_{m} &= \frac{V_{m}}{V_{r} + V_{m}} \tag{18}
\end{align}
\]


wobei $V_{r} = \mathrm{CR}_{\mathrm{base}}\,f_{\mathrm{pH}}$ die reaktionskontrollierte Rate (mm/yr) ist, $V_{m}$ die durch den Stofftransport begrenzte Rate (mm/yr), $U$ die Flüssigkeitsgeschwindigkeit (m s$^{-1}$), $d$ der Innendurchmesser (m) und $p_{\mathrm{CO_{2}}}$ in bar angegeben ist. Der Faktor nähert sich 1, wenn der Stofftransport schnell ist ($V_{m} \gg V_{r}$), und fällt, wenn die Strömung langsamer wird. Wenn keine Geschwindigkeit verfügbar ist, ist der Faktor 1.

**Materialfaktor** $f_{\mathrm{mat}}$: Korrosionsbeständige Legierungen zeigen deutlich niedrigere Raten als Kohlenstoffstahl (Tabelle [4](#tab:fmat)).



<a id="tab:fmat"></a>



| Werkstoff                                  | $f_{\mathrm{mat}}$ |
|:-------------------------------------------|:--------------------:|
| Kohlenstoffstahl (API 5L X52/X65)          |        1.000         |
| Martensitischer legierter Stahl mit 13% Cr |        0.050         |
| Duplex-Edelstahl 2205                      |        0.010         |
| Inconel 625                                |        0.001         |
| Titan Gr. 2                                |        0.000         |

Tabelle 4: Materialfaktor $f_{\mathrm{mat}}$ für die CO$_{2}$-Korrosion.



##### Korrosion durch gelösten O$_{2}$ {#sec:csm:o2}

Die Sauerstoffkorrosion wird durch den kathodischen Grenzstrom der O$_{2}$-Reduktion bestimmt:


<a id="eq:iL_O2"></a>

\[
i_{L} = 4F\,k_{m,\mathrm{O_{2}}}\,[\mathrm{O_{2}}]\tag{19}
\]


wobei $F = 96485$ C mol$^{-1}$ ist, $k_{m,\mathrm{O_{2}}}$ der Stofftransportkoeffizient von O$_{2}$ (m s$^{-1}$) und $[\mathrm{O_{2}}]$ die Stoffmengenkonzentration (mol L$^{-1}$) ist. Umrechnung in die Korrosionsrate (Faktor nach NACE RP0176 für Eisen, $n=2$):


<a id="eq:CR_O2"></a>

\[
\mathrm{CR}_{\mathrm{O_{2}}}
    = i_{L}\,f_{T}\,f_{\mathrm{Cl}}\,f_{\mathrm{mat}}
      \times 1.16\times10^{-3}\tag{20}
\]


Der Chloridfaktor berücksichtigt den Zusammenbruch des Passivfilms:


<a id="eq:f_Cl"></a>

\[
f_{\mathrm{Cl}}
    = 1 + 0.5\,\log_{10}\!\left(1 + \frac{m_{\mathrm{Cl^{-}}}}{0.1}\right)\tag{21}
\]


##### H$_{2}$S-Korrosion und SSC-Bewertung {#sec:csm:h2s}

Die gleichmäßige H$_{2}$S-Korrosionsrate folgt :


<a id="eq:CR_H2S"></a>

\[
\mathrm{CR}_{\mathrm{H_{2}S}}
    = 0.1\,p_{\mathrm{H_{2}S}}^{0.36}\,
      \exp\!\left[-3200\!\left(\frac{1}{T}-\frac{1}{298.15}\right)\right]
      f_{v}\,f_{\mathrm{pH}}\,f_{\mathrm{mat}}\tag{22}
\]


wobei $p_{\mathrm{H_{2}S}}$ in kPa angegeben ist und:


<a id="eq:fv_H2S"></a>

\[
f_{v} = 1 + 0.15\,v^{1.2}\tag{23}
\]


mit $v$ der Fluidgeschwindigkeit in m s$^{-1}$.

Die **Bewertung der Sulfid-Spannungsrisskorrosion (SSC)** folgt NACE MR0175 / ISO 15156 . Der Schweregradindex ist:


<a id="eq:SSC_IS"></a><a id="eq:pH_lim"></a>

\[
\begin{align}
  \mathrm{IS} &= \mathrm{pH}_{\mathrm{lim}} - \mathrm{pH}
  \tag{24} \\
  \mathrm{pH}_{\mathrm{lim}}
    &= 3.5 + 0.5\,\log_{10}\!\left(\frac{p_{\mathrm{H_{2}S}}}{100}\right)
  \tag{25}
\end{align}
\]


Das SSC-Risiko wird gemeldet, wenn IS $>0$ und $p_{\mathrm{H_{2}S}} \geq 0.3$ kPa gelten, wenn die Härte 250 HB (22 HRC) oder die Betriebsspannung 450 MPa übersteigt und wenn der Werkstoff anfällig ist (Kohlenstoffstahl oder 13% Cr).

#### Belagsindizes {#sec:csm:scaling}

Der allgemeine Sättigungsindex $\mathrm{SI}_{i}$ für die Mineralspezies $i$ ist:


<a id="eq:SI"></a>

\[
\mathrm{SI}_{i} = \log_{10}\!\frac{Q_{i}}{K_{\mathrm{sp},i}(T)}\tag{26}
\]


wobei $Q_{i}$ das aus den Ionenaktivitäten berechnete Ionenprodukt und $K_{\mathrm{sp},i}(T)$ das Löslichkeitsprodukt ist. $\mathrm{SI} > 0$ weist auf Übersättigung hin (Ausfällungsrisiko); $\mathrm{SI} < 0$ weist auf Untersättigung hin.

##### Löslichkeitsprodukte {#löslichkeitsprodukte-.unnumbered}

Temperaturabhängige $K_{\mathrm{sp}}$-Werte sind in Tabelle [5](#tab:Ksp) angegeben.



<a id="tab:Ksp"></a>



| Mineral | Formel | $\log_{10}K_{\mathrm{sp}}(T)$ |
|:---|:---|:---|
| Calcit | CaCO$_{3}$ | $-171.91 - 0.0780\,T + 2839.3/T + 71.60\log_{10}T$ |
| Gips | CaSO$_{4}{\cdot}2$H$_{2}$O | $-4.481 + 9.516\times10^{-3}T_{C} - 1.077\times10^{-4}T_{C}^{2}$ |
| Anhydrit | CaSO$_{4}$ | $-4.268 - 1.869\times10^{-3}T_{C} + 2.577\times10^{-7}T_{C}^{2}$ |
| Baryt | BaSO$_{4}$ | $-9.90 - 1.24\times10^{-2}T_{C} + 5.9\times10^{-5}T_{C}^{2}$ |
| Coelestin | SrSO$_{4}$ | $-6.63 - 6.7\times10^{-3}T_{C}$ |
| Siderit | FeCO$_{3}$ | $-10.89 + 3.0\times10^{-3}(T-298.15)$ |
| Mackinawit | FeS | $-3.60 - 8.0\times10^{-3}(T-298.15)$ |

Tabelle 5: Korrelationen der Löslichkeitsprodukte für die wichtigsten Mineralphasen.



$T$ in Kelvin; $T_{C} = T - 273.15$ in °C.

##### Langelier-Sättigungsindex (LSI) {#langelier-sättigungsindex-lsi-.unnumbered}

Der LSI quantifiziert die Neigung zur CaCO$_{3}$-Ausfällung:


<a id="eq:LSI"></a>

\[
\mathrm{LSI} = \mathrm{pH} - \mathrm{pH}_{s}\tag{27}
\]




<a id="eq:pHs"></a>

\[
\mathrm{pH}_{s}
    = \log_{10}\!\frac{K_{a2}}{K_{\mathrm{sp,calcite}}}
      - \log_{10}(a_{\mathrm{Ca^{2+}}})
      - \log_{10}(a_{\mathrm{HCO_{3}^{-}}})\tag{28}
\]


LSI $> 0$: belagbildend; LSI $< 0$: korrosiv (untersättigt).

##### Ryznar-Stabilitätsindex (RSI) {#ryznar-stabilitätsindex-rsi-.unnumbered}

Der RSI liefert eine bessere Korrelation mit der Praxis als der LSI:


<a id="eq:RSI"></a>

\[
\mathrm{RSI} = 2\,\mathrm{pH}_{s} - \mathrm{pH}\tag{29}
\]


Die Interpretation ist in Tabelle [6](#tab:RSI) angegeben.



<a id="tab:RSI"></a>



|   RSI    | Tendenz                                    |
|:--------:|:-------------------------------------------|
| $<4.5$ | Schwere Belagsbildung                      |
| 4.5–5.5  | Starke Belagsbildung                       |
| 5.5–6.5  | Etwas Belagsbildung                        |
| 6.5–7.0  | Stabil / leichte Neigung zur Belagsbildung |
| 7.0–8.0  | Stabil / leicht korrosiv                   |
| 8.0–9.0  | Korrosiv                                   |
| $>9.0$ | Stark korrosiv                             |

Tabelle 6: Interpretation des Ryznar-Stabilitätsindex .



##### Stiff–Davis-Index (SDI) {#stiffdavis-index-sdi-.unnumbered}

Für Lösungen mit hoher Ionenstärke ($I > 0.5$ mol kg$^{-1}$, z. B. Meerwasser und Förderwasser-Solen) korrigiert der SDI den Einfluss des Salzgehalts auf die Löslichkeit von Calcit:


<a id="eq:SDI"></a>

\[
\mathrm{SDI} = \mathrm{pH} - (p\mathrm{Ca} + p\mathrm{Alk} + K')\tag{30}
\]




<a id="eq:Kprime_SD"></a>

\[
K'(T,I)
    = \bigl[1.845 + 8.0\times10^{-3}\,T_{C}
            - 1.0\times10^{-4}\,T_{C}^{2}\bigr]
      - 0.45\,\sqrt{I} - 0.06\,I\tag{31}
\]


#### Restnutzungsdauer {#sec:csm:rul}

Die Analyse der Restnutzungsdauer (RUL) folgt API570 und API 579-1 / ASME FFS-1 .

##### Grenzwanddicke {#grenzwanddicke-.unnumbered}

Die erforderliche Mindestwanddicke nach ASME B31.3 §304.1.2 ist:


<a id="eq:t_req"></a>

\[
t_{\mathrm{req}}
    = \frac{P\,D}{2(SE + PY)}\tag{32}
\]


wobei $P$ der Auslegungsdruck (MPa), $D$ der Außendurchmesser (mm), $S$ die zulässige Spannung (MPa), $E$ der Schweißnahtfaktor ist und $Y = 0.4$ für Kohlenstoffstahl und legierten Stahl unterhalb von 482 °C gilt. Die Grenzwanddicke ist $t_{\mathrm{ret}} = \max(t_{\min}, t_{\mathrm{req}})$.

##### Auslegungs-Korrosionsrate {#auslegungs-korrosionsrate-.unnumbered}

Die Auslegungsrate ist die konservativere aus dem mechanistischen Modell und der aus Inspektionen abgeleiteten Rate:


<a id="eq:CR_design"></a>

\[
\mathrm{CR}_{\mathrm{design}}
    = \max(\mathrm{CR}_{\mathrm{model}},\;\mathrm{CR}_{\mathrm{measured}})\tag{33}
\]




<a id="eq:CR_measured"></a>

\[
\mathrm{CR}_{\mathrm{measured}}
    = \frac{t_{\mathrm{prev}} - t_{\mathrm{last}}}
           {\Delta t_{\mathrm{insp}}}\tag{34}
\]


##### RUL-Berechnung (API 570 Gleichung 6.1) {#rul-berechnung-api-570-gleichung-6.1-.unnumbered}

Die geschätzte aktuelle Dicke ist:


<a id="eq:t_current"></a>

\[
t_{\mathrm{current}}
    = t_{\mathrm{last}} - \mathrm{CR}_{\mathrm{design}}\,\Delta t\tag{35}
\]


und die Restnutzungsdauer:


<a id="eq:RUL"></a>

\[
\mathrm{RUL}
    = \frac{t_{\mathrm{current}} - t_{\mathrm{ret}}}
           {\mathrm{CR}_{\mathrm{design}}}\tag{36}
\]


Die prognostizierte Lebensdauer ist auf 100 Jahre begrenzt, da eine Korrosionsrate nahe null einen unbegrenzten Wert ergibt.

##### Komponentenbasis im Erweiterungslauf {#komponentenbasis-im-erweiterungslauf-.unnumbered}

Wenn der Monitor als Erweiterung läuft, wird die Restlebensdauer dort bewertet, wo die Korrosionsrate am höchsten ist: im Rohrabschnitt mit der höchsten Rate oder im Segment des Wärmeübertragers mit der höchsten Rate. Die Wand wird mit ihrer Nenndicke als neu angenommen, da das Fließbild keine Inspektionshistorie führt, und der Auslegungsdruck ist der Eintrittsdruck des Rohrs oder der Prozessseite des Wärmeübertragers. Für ein Rohr ist $t_{\min}$ ein konstruktives Minimum je Rohrgröße (1.8 mm bis NPS 2, 2.0 mm für NPS 3, 2.3 mm für NPS 4, 2.8 mm für NPS 6 bis 18 und 3.1 mm darüber), begrenzt auf die Hälfte der Nennwand. Für ein Rohr eines Wärmeübertragers ist $t_{\min}$ 60 % der Nennwand, was dem üblichen Kriterium für das Verschließen von Rohren bei 40 % Wandverlust entspricht. Wenn der Wärmeübertrager keine Rohrbündel-Geometrie hat, wird ein Rohr von 19.05 mm $\times$ 2.11 mm angenommen.

##### MAWP und Inspektionsintervall {#mawp-und-inspektionsintervall-.unnumbered}

Der maximal zulässige Betriebsdruck bei der aktuellen Dicke (ASME B31.3) ist:


<a id="eq:MAWP"></a>

\[
\mathrm{MAWP}
    = \frac{2\,S\,E\,t_{\mathrm{current}}}{D - 2\,Y\,t_{\mathrm{current}}}\tag{37}
\]


Wenn $\mathrm{MAWP} < P_{\mathrm{design}}$ gilt, wird eine Herabstufungswarnung erzeugt.

Das Inspektionsintervall wird auf den kleineren Wert aus dem Maximum der Risikokategorie und der Hälfte der RUL gesetzt:


<a id="eq:t_insp"></a>

\[
t_{\mathrm{insp}}
    = \min\!\bigl(t_{\mathrm{max,cat}},\;\tfrac{1}{2}\,\mathrm{RUL}\bigr)\tag{38}
\]




<a id="tab:insp_intervals"></a>



| Korrosionsrisiko | $t_{\mathrm{max,cat}}$ (Jahre) |
|:-----------------|:--------------------------------:|
| Vernachlässigbar |                15                |
| Niedrig          |                10                |
| Mäßig            |                5                 |
| Hoch             |                2                 |
| Schwer           |                1                 |

Tabelle 7: Maximale Inspektionsintervalle nach Risikokategorie .



#### Dosierung chemischer Inhibitoren {#sec:csm:inhibitors}

Im Erweiterungslauf wird der Korrosionsinhibitor an der Stelle mit der höchsten Korrosionsrate und werden die Belagsinhibitoren an der Stelle mit dem höchsten LSI dimensioniert. Die Einspritzmengen verwenden den Flüssigkeitsvolumenstrom des Eintrittsstroms des Hosts, mit den Standardzielwerten aus Tabelle [9](#tab:params).

##### Korrosionsinhibitor {#korrosionsinhibitor-.unnumbered}

Die Inhibitionswirkung filmbildender Amine und Phosphate folgt dem Langmuir-Adsorptionsmodell :


<a id="eq:IE"></a>

\[
\eta = 100\,\bigl[1 - e^{-k_{\mathrm{ads}}\,C_{\mathrm{inh}}}\bigr]\tag{39}
\]




<a id="eq:kads"></a>

\[
k_{\mathrm{ads}}(T)
    = k_{\mathrm{ads}}^{0}\,
      \exp\!\left[-E_{a}\!\left(\frac{1}{T}-\frac{1}{298.15}\right)\right]\tag{40}
\]


Die Parameter je Inhibitorfamilie sind in Tabelle [8](#tab:inh_params) aufgeführt.



<a id="tab:inh_params"></a>



| Typ | Anwendung | $k_{\mathrm{ads}}^{0}$ (L mg$^{-1}$) | $E_{a}$ (K) |
|:---|:--:|:--:|:--:|
| Imidazolin + Amid | CO$_{2}$ | 0.060 | 1200 |
| Quartäres Imidazolin | CO$_{2}$/H$_{2}$S | 0.055 | 1500 |
| Zinksalz + Phosphat | O$_{2}$ | 0.040 | — |
| Zinkphosphat-Filmbildner | Allgemein | 0.050 | — |

Tabelle 8: Adsorptionsparameter der wichtigsten Familien von Korrosionsinhibitoren .



Die erforderliche Dosis und das tägliche Produktvolumen sind:


<a id="eq:C_inh"></a>

\[
C_{\mathrm{inh}}
    = -\frac{1}{k_{\mathrm{ads}}}\,
       \ln(1 - \eta^{*}), \qquad
  \eta^{*} = 1 - \frac{\mathrm{CR}^{*}}{\mathrm{CR}_{\mathrm{total}}}\tag{41}
\]




<a id="eq:V_prod"></a>

\[
V_{\mathrm{prod}}
    = \frac{C_{\mathrm{inh}}\,Q}{1000\,\chi_{\mathrm{active}}}\tag{42}
\]


wobei $Q$ der Fluiddurchsatz (m$^{3}$ day$^{-1}$) und $\chi_{\mathrm{active}}$ der Massenanteil des Wirkstoffs im Handelsprodukt ist.

##### Belagsinhibitoren: Schwellenwertmodell {#belagsinhibitoren-schwellenwertmodell-.unnumbered}

Die Schwellenwert-Inhibition beruht auf unterstöchiometrischen Konzentrationen von Phosphonaten oder Polymeren, die das Kristallwachstum blockieren . Die Schwellendosis für CaCO$_{3}$ ist:


<a id="eq:Cth_CaCO3"></a>

\[
C_{\mathrm{th,CaCO_{3}}}
    = A\,
      \sqrt{\frac{c_{\mathrm{Ca^{2+}}}}{1000}
            \cdot
            \frac{c_{\mathrm{HCO_{3}^{-}}}}{1000}}\;
      (\mathrm{LSI})^{0.6}\;
      e^{0.02(T_{C} - 25)}\;
      (1 + 0.3\sqrt{I})\tag{43}
\]


wobei $c$ in mg L$^{-1}$ angegeben ist und $A = 0.8$ für HEDP (LSI $< 1.5$) oder $A = 1.8$ für DTPMP (LSI $\geq 1.5$) gilt.

Für BaSO$_{4}$ :


<a id="eq:Cth_BaSO4"></a>

\[
C_{\mathrm{th,BaSO_{4}}}
    = 0.45\,
      \sqrt{c_{\mathrm{Ba^{2+}}}}\;
      \mathrm{SI}_{\mathrm{Barite}}^{0.7}\;
      e^{0.025(T_{C} - 25)}\;
      (1 + 0.5\sqrt{I})\tag{44}
\]


Wenn $\mathrm{SI}_{\mathrm{Barite}} > 2.0$ gilt, kann die Schwellenwert-Inhibition allein unzureichend sein; die Sulfatentfernung durch Nanofiltration oder die Verdünnung mit Förderwasser sollte geprüft werden.

Für CaSO$_{4}$ (Gips / Anhydrit) werden Mischungen aus ATMP und Polyacrylat bevorzugt:


<a id="eq:Cth_CaSO4"></a>

\[
C_{\mathrm{th,CaSO_{4}}}
    = 1.5\,
      \sqrt{\frac{c_{\mathrm{Ca^{2+}}}}{1000}
            \cdot
            \frac{c_{\mathrm{SO_{4}^{2-}}}}{1000}}\;
      (\mathrm{SI}_{\mathrm{max}} + 1)^{0.7}\;
      e^{0.015(T_{C} - 25)}\tag{45}
\]


Die geschätzten täglichen Chemikalienkosten sind:


<a id="eq:cost"></a>

\[
C_{\mathrm{chem}}
    = c_{\mathrm{unit}}\,
      \sum_{j} V_{\mathrm{prod},j}\tag{46}
\]


wobei $c_{\mathrm{unit}}$ die Produktkosten pro Einheit ist (USD L$^{-1}$; Standard: 3.50 USD L$^{-1}$).

#### Inkrementelle Analyse in Wärmeübertragern {#sec:csm:hx}

Der Temperaturgradient entlang eines Wärmeübertragers verändert die lokalen Gleichgewichtskonstanten, Sättigungsindizes und Korrosionsraten. Der CSM teilt den Wärmeübertrager in $N$ Segmente (standardmäßig $N = 20$) mit linearer Interpolation:


<a id="eq:T_segment"></a><a id="eq:Tw_segment"></a>

\[
\begin{align}
  T_{\mathrm{fluid},i}
    &= T_{\mathrm{in}} + \frac{i}{N-1}\,(T_{\mathrm{out}} - T_{\mathrm{in}})
  \tag{47} \\
  T_{\mathrm{wall},i}
    &= T_{w,\mathrm{in}} + \frac{i}{N-1}\,(T_{w,\mathrm{out}} - T_{w,\mathrm{in}})
  \tag{48}
\end{align}
\]


In jedem Segment $i$ wird die Speziation bei der lokalen Temperatur neu berechnet, wobei die analytischen Eintrittskonzentrationen beibehalten werden (keine akkumulierte Ausfällung), und alle Korrosions- und Belagsmodule werden bei der lokalen Wandtemperatur $T_{\mathrm{wall},i}$ ausgewertet.

Die Ausfällungsfront ist als relative axiale Position $x_{f}$ definiert, an der der LSI null kreuzt und den Beginn der CaCO$_{3}$-Ablagerung entlang des Rohrbündels anzeigt.

#### Konfigurationsparameter {#sec:csm:params}

Alle konfigurierbaren Parameter und ihre Standardwerte sind in Tabelle [9](#tab:params) aufgeführt. Wenn der Monitor als Erweiterung läuft, stammen Geometrie, Geschwindigkeit, Druck und Durchfluss aus der Host-Grundoperation (Abschnitte [Restnutzungsdauer](#sec:csm:rul) und [Dosierung chemischer Inhibitoren](#sec:csm:inhibitors)), und die übrigen Einträge behalten ihre Standardwerte.



<a id="tab:params"></a>



<table>
<caption>Tabelle 9: Konfigurationsparameter des Corrosion &amp; Scaling Monitor.</caption>
<thead>
<tr>
<th style="text-align: left;">Parameter</th>
<th style="text-align: center;">Einheit</th>
<th style="text-align: center;">Standard</th>
<th style="text-align: left;">Beschreibung</th>
</tr>
</thead>
<tbody>
<tr>
<td colspan="4" style="text-align: center;">Table <a href="#tab:params" data-reference-type="ref" data-reference="tab:params">85</a> (Fortsetzung)</td>
</tr>
<tr>
<td style="text-align: left;">Parameter</td>
<td style="text-align: center;">Einheit</td>
<td style="text-align: center;">Standard</td>
<td style="text-align: left;">Beschreibung</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;">Fortsetzung auf der nächsten Seite…</td>
</tr>
<tr>
<td style="text-align: left;">Innendurchmesser</td>
<td style="text-align: center;">m</td>
<td style="text-align: center;">0.1016</td>
<td style="text-align: left;">Innendurchmesser des Rohrs</td>
</tr>
<tr>
<td style="text-align: left;">Fluidgeschwindigkeit</td>
<td style="text-align: center;">m s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">1.0</td>
<td style="text-align: left;">Mittlere Strömungsgeschwindigkeit</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(p_{\mathrm{CO_{2}}}\)</span></td>
<td style="text-align: center;">bar</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">CO<span class="math inline">\(_{2}\)</span>-Partialdruck (0 = berechnen)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(p_{\mathrm{H_{2}S}}\)</span></td>
<td style="text-align: center;">kPa</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">H<span class="math inline">\(_{2}\)</span>S-Partialdruck (0 = berechnen)</td>
</tr>
<tr>
<td style="text-align: left;">Gelöster O<span class="math inline">\(_{2}\)</span></td>
<td style="text-align: center;">ppb</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Gelöster Sauerstoff</td>
</tr>
<tr>
<td style="text-align: left;">Werkstoff</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">C-Stahl</td>
<td style="text-align: left;">Werkstoffgüte</td>
</tr>
<tr>
<td style="text-align: left;">Betriebsspannung</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">200</td>
<td style="text-align: left;">Spannung im Betrieb</td>
</tr>
<tr>
<td style="text-align: left;">Härte</td>
<td style="text-align: center;">HB</td>
<td style="text-align: center;">200</td>
<td style="text-align: left;">Brinell-Härte</td>
</tr>
<tr>
<td style="text-align: left;">Nenndicke</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">9.53</td>
<td style="text-align: left;">Nennwanddicke</td>
</tr>
<tr>
<td style="text-align: left;">Mindestdicke</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">3.0</td>
<td style="text-align: left;">Minimal zulässige Dicke</td>
</tr>
<tr>
<td style="text-align: left;">Außendurchmesser</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">114.3</td>
<td style="text-align: left;">Außendurchmesser</td>
</tr>
<tr>
<td style="text-align: left;">Auslegungsdruck</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">5.0</td>
<td style="text-align: left;">Auslegungsdruck</td>
</tr>
<tr>
<td style="text-align: left;">Zulässige Spannung</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">138.0</td>
<td style="text-align: left;">Zulässige Werkstoffspannung</td>
</tr>
<tr>
<td style="text-align: left;">Letzte gemessene Dicke</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Dicke der letzten UT-Inspektion</td>
</tr>
<tr>
<td style="text-align: left;">Datum der letzten Messung</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Datum der letzten UT-Inspektion</td>
</tr>
<tr>
<td style="text-align: left;">Vorherige Dicke</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Dicke der vorherigen Inspektion</td>
</tr>
<tr>
<td style="text-align: left;">Datum vorherige Messung</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Datum der vorherigen Inspektion</td>
</tr>
<tr>
<td style="text-align: left;">Installationsdatum</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Installationsdatum der Komponente</td>
</tr>
<tr>
<td style="text-align: left;">Fluiddurchsatz</td>
<td style="text-align: center;">m<span class="math inline">\(^{3}\)</span> day<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">100</td>
<td style="text-align: left;">Gesamt-Volumenstrom</td>
</tr>
<tr>
<td style="text-align: left;">Ziel-Korrosionsrate</td>
<td style="text-align: center;">mm/yr</td>
<td style="text-align: center;">0.10</td>
<td style="text-align: left;">Zielwert der Korrosionsrate nach der Inhibition</td>
</tr>
<tr>
<td style="text-align: left;">Ziel-LSI</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">0.0</td>
<td style="text-align: left;">Zielwert des Langelier-Index</td>
</tr>
<tr>
<td style="text-align: left;">Chemikalienkosten</td>
<td style="text-align: center;">USD L<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">3.50</td>
<td style="text-align: left;">Kosten des Chemieprodukts pro Einheit</td>
</tr>
</tbody>
</table>



#### Ausgabeeigenschaften {#sec:csm:outputs}

Nach der Berechnung stehen die Ergebnisse als `ExtraProperties` der Host-Grundoperation zur Verfügung, zugänglich über den DWSIM-Objekteditor, die IronPython-Konsole und die CAPE-OPEN-API (Tabelle [10](#tab:outputs)). Ein Rohrsegment trägt außerdem Schlüssel pro Abschnitt (`CSA_Sec{n}_…`) und Profile pro Inkrement (`CSA_Inc…`); ein Wärmeübertrager trägt die Bedingungen seiner ungünstigsten Korrosions- und Belagssegmente (`CSA_WorstCR_…`, `CSA_WorstLSI_…`).



<a id="tab:outputs"></a>



| Eigenschaft                  | Einheit | Beschreibung                       |
|:-----------------------------|:--------|:-----------------------------------|
| `CSA_MaxCR_mmyr`             | mm/yr   | Höchste Gesamtkorrosionsrate       |
| `CSA_MaxLSI`                 | —       | Höchster Langelier-Sättigungsindex |
| `CSA_MaxSI_Barite`           | —       | Höchster Sättigungsindex von Baryt |
| `CSA_MaxSI_Gypsum`           | —       | Höchster Sättigungsindex von Gips  |
| `CSA_HasSSCRisk`             | —       | 1 = SSC-Risiko; 0 = kein Risiko    |
| `CSA_RUL_yr`                 | yr      | Restnutzungsdauer                  |
| `CSA_CurrentThickness_mm`    | mm      | Geschätzte aktuelle Dicke          |
| `CSA_RetirementThickness_mm` | mm      | Grenzwanddicke                     |
| `CSA_MAWP_MPa`               | MPa     | MAWP bei aktueller Dicke           |
| `CSA_IntegrityStatus`        | —       | Integritätsstatus (API 570)        |
| `CSA_NextInspection`         | —       | Datum der nächsten Inspektion      |
| `CSA_CorrInhib_Dose_ppm`     | ppm     | Dosis des Korrosionsinhibitors     |
| `CSA_ChemCost_USD_day`       | USD/day | Tägliche Chemikalienkosten         |
| `CSA_TreatmentStrategy`      | —       | Primäre Behandlungsstrategie       |
| `CSA_MarkdownReport`         | —       | Vollständiger Bericht (Markdown)   |

Tabelle 10: Wichtigste Ausgabeeigenschaften des Corrosion & Scaling Monitor.



