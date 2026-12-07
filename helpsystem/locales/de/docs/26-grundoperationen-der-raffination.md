# Grundoperationen der Raffination

Dieser Abschnitt beschreibt eine Reihe von Shortcut-Modellen für Grundoperationen, die für den konzeptionellen Entwurf, den Abschluss von Massen- und Energiebilanzen und das techno-ökonomische Screening von Erdölraffinerien gedacht sind. Jedes Modell ist eine stationäre, explizite Berechnung, die die wesentlichen Ausbeuten, den Umsatz und die Verteilung der Verunreinigungen ihres Referenzprozesses erfasst, ohne dass detaillierte kinetische Parameter abgestimmt werden müssen. Alle Modelle teilen einen gemeinsamen Vektor der Verunreinigungen (Schwefel, Stickstoff, Mercaptan-Schwefel, Ni/V/Fe, CCR, Asphaltene, TAN), der über massengewichtete Aufteilung der Pseudokomponenten durch das Fließbild getragen wird.

#### Shortcut-Rohöldestillationsanlage (CDU)

##### Überblick {#überblick-36}

Die **Shortcut-CDU** (*Shortcut CDU*) bildet eine atmosphärische (optional mit Vakuum gekoppelte) Rohöldestillationskolonne als eine Reihe von Trennungen an TBP-Schnittpunkten ab. Das Rohölassay des Zulaufs wird durch eine Reihe von Pseudokomponenten charakterisiert, die aus der TBP-Kurve des Gesamtprodukts nach der Methode von Riazi und Daubert erzeugt werden. Es wird keine Berechnung Boden für Boden durchgeführt; die Kolonne wird als idealisierte Folge scharfer Schnitte behandelt, mit vom Benutzer vorgegebener Überlappung, die durch ein Unsicherheitsband der Schnittpunkte ausgedrückt wird.

##### Topologie der Ströme







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Crude In | Eintritt (Stoffstrom) | Vorgewärmtes Rohöl (nach dem Entsalzer) |
| LPG / OffGas | Austritt (Stoffstrom) | Leichte Kopfprodukte der Kolonne |
| Naphtha | Austritt (Stoffstrom) | Kombinierter Schnitt aus leichtem und schwerem Naphtha |
| Kerosene | Austritt (Stoffstrom) | Kerosin- bzw. Jet-Seitenabzug |
| Diesel | Austritt (Stoffstrom) | Seitenabzug aus leichtem und schwerem Diesel (AGO) |
| AR / Bottoms | Austritt (Stoffstrom) | Atmosphärischer Rückstand |



##### Verteilung auf die Schnittpunkte

Jede Pseudokomponente $c$ im Zulauf wird dem Produktschnitt zugeordnet, dessen TBP-Fenster ihren Normalsiedepunkt $T_{b,c}$ enthält:


<a id="eq:cdu_cutweight"></a>

\[
w_{c \rightarrow k}
      = \tfrac{1}{2}\!\left[
          \mathrm{erf}\!\left(\frac{T_{b,c} - T_{k-1}}{\sigma\sqrt{2}}\right)
        - \mathrm{erf}\!\left(\frac{T_{b,c} - T_{k}}{\sigma\sqrt{2}}\right)
        \right]\tag{1}
\]


wobei $T_{k-1}$ und $T_{k}$ die untere und obere TBP-Schnittgrenze des Produkts $k$ sind und $\sigma$ (K) die Unsicherheit der Schnittpunkte ist. Wenn $\sigma \rightarrow 0$ ist, geht [1](#eq:cdu_cutweight) in eine Zuordnung mit scharfem Schnitt über.

Der Massenstrom des Produkts ergibt sich, indem man die Schnittanteile über alle Pseudokomponenten summiert:


<a id="eq:cdu_mprod"></a>

\[
\dot m_k = \sum_{c} w_{c \rightarrow k}\, \dot m_c\tag{2}
\]


##### Aufteilung der Verunreinigungen

Verunreinigungen (S, N, Ni, V, Fe, CCR, Asphaltene) werden nach vom Benutzer vorgegebenen, siedepunktabhängigen Konzentrationskurven verteilt oder, alternativ, mit den Standardkorrelationen von Gary, Handwerk & Kaiser . Metalle und CCR reichern sich im Rückstand an, gemäß


<a id="eq:cdu_contam"></a>

\[
x_k^{\mathrm{cont}} = f_{\mathrm{cont}}(T_{b,k})\tag{3}
\]


mit einem Schritt zum Schließen der Massenbilanz, der die Verteilung so renormiert, dass die gesamte Masse der Verunreinigungen über alle Produkte hinweg mit dem Zulauf übereinstimmt.

#### Hydrodesulfurierungsreaktor (HDS)

##### Überblick {#überblick-37}

Das Modell **Shortcut-HDS** bildet einen Festbett-Hydrierreaktor ab, der mit Mitteldestillat-Zuläufen arbeitet. Der Schwefelumsatz folgt einem Potenzgesetz der Ordnung $n$ mit ausdrücklicher Abhängigkeit vom Wasserstoffpartialdruck , ausgewertet bei der Raumgeschwindigkeit der Flüssigkeit (LHSV). Die Stickstoffentfernung wird optional mit einem unabhängigen Arrhenius-Gesetz berechnet.

##### Topologie der Ströme







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Feed In | Eintritt (Stoffstrom) | Kohlenwasserstoff-Zulauf |
| H$_2$ Make-up | Eintritt (Stoffstrom) | Wasserstoff-Zulauf |
| Product Out | Austritt (Stoffstrom) | Entschwefelter Kohlenwasserstoff |
| Sour Gas Out | Austritt (Stoffstrom) | H$_2$S + NH$_3$ + nicht umgesetztes H$_2$ |



##### Kinetik

Die pseudohomogene Umsatzrate des Schwefels ist


<a id="eq:hds_rate"></a>

\[
r_{\mathrm{S}} = k(T)\, C_{\mathrm{S}}^{\,n}\, P_{\mathrm{H_2}}^{\,m}\tag{4}
\]


mit


<a id="eq:hds_arrhenius"></a>

\[
k(T) = k_0\, \exp\!\left(-\frac{E_a}{R T}\right)\tag{5}
\]


wobei $n$ die Reaktionsordnung bezüglich Schwefel ist (typisch 1.5–2), $m$ die Ordnung bezüglich des Wasserstoffpartialdrucks, $k_0$ der Stoßfaktor, $E_a$ die scheinbare Aktivierungsenergie, $T$ die Reaktortemperatur und $C_{\mathrm{S}}$ die Massenkonzentration des Schwefels in der Flüssigphase.

Die Integration von [4](#eq:hds_rate) über die Verweilzeit im Reaktor $\tau = 1/\mathrm{LHSV}$ für $n \ne 1$ ergibt den Schwefelumsatz:


<a id="eq:hds_conversion"></a>

\[
X_{\mathrm{S}} = 1 - \left[\,1 + (n-1)\, k\, P_{\mathrm{H_2}}^m
          \, C_{\mathrm{S,0}}^{\,n-1}\, \tau\,\right]^{-1/(n-1)}\tag{6}
\]


Mercaptan-Schwefel wird mit einem vom Benutzer vorgegebenen Anteil $X_{\mathrm{RSH}}$ entfernt, und der entfernte Schwefel wird dem Sauergasstrom als H$_2$S zugerechnet.

##### Wasserstoffbilanz

Der chemische Wasserstoffverbrauch ist proportional zur Masse des entfernten Schwefels und (optional) Stickstoffs:


<a id="eq:hds_h2cons"></a>

\[
\dot n_{\mathrm{H_2}}^{\mathrm{chem}}
        = \alpha_{\mathrm{S}}\, \dot m_{\mathrm{S,rem}}
        + \alpha_{\mathrm{N}}\, \dot m_{\mathrm{N,rem}}\tag{7}
\]


mit den stöchiometrischen Koeffizienten $\alpha_{\mathrm{S}}$ (mol H$_2$ / kg S) und $\alpha_{\mathrm{N}}$ (mol H$_2$ / kg N).

#### Anlage zum katalytischen Cracken (FCC)

##### Überblick {#überblick-38}

Das **Shortcut-FCC** unterstützt zwei Methoden für die Ausbeuten: eine empirische *Ausbeutetabelle*, die nach der Qualität des Zulaufs (CCR) angepasst wird, und ein vereinfachtes *kinetisches Weekman-Modell* mit drei Lumps . Die Einheit bildet das Paar aus Riser und Regenerator als ein einziges Umsatzvolumen ab, das bei einer vorgegebenen Temperatur, einem vorgegebenen Druck und einem vorgegebenen Katalysator-Öl-Verhältnis arbeitet.

##### Topologie der Ströme







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Feed In | Eintritt (Stoffstrom) | VGO- bzw. Gasöl-Zulauf |
| Dry Gas | Austritt (Stoffstrom) | C$_2^-$-Spaltgas |
| LPG | Austritt (Stoffstrom) | C$_3$–C$_4$-Schnitt, reich an Olefinen |
| Gasoline | Austritt (Stoffstrom) | FCC-Benzin (Naphtha-Bereich) |
| LCO | Austritt (Stoffstrom) | Leichtes Kreislauföl |
| Slurry | Austritt (Stoffstrom) | Schweres Kreislauföl bzw. Slurry |
| Flue Gas | Austritt (Stoffstrom) | Abgas des Regenerators (CO$_2$, O$_2$, N$_2$) |



##### Kinetik mit drei Lumps nach Weekman

Die klassische Formulierung mit drei Lumps nach Weekman & Nace verfolgt Gasöl ($A$), Benzin ($B$) und Koks plus Gas ($C$):


<a id="eq:fcc_lumps"></a>

\[
\begin{align}
    A \xrightarrow{k_1} B, \qquad
    A \xrightarrow{k_3} C, \qquad
    B \xrightarrow{k_2} C
    \tag{8}
\end{align}
\]


Bei Annahme eines Crackens des Gasöls zweiter Ordnung und eines Überspaltens des Benzins erster Ordnung lauten die Lump-Bilanzen entlang des Risers


<a id="eq:fcc_odes"></a>

\[
\begin{align}
    \frac{\mathrm d A}{\mathrm d\tau} &= -(k_1 + k_3)\, A^2 \\
    \frac{\mathrm d B}{\mathrm d\tau} &= k_1\, A^2 - k_2\, B
    \tag{9}
\end{align}
\]


wobei $\tau$ die Verweilzeit im Riser ist. Alle Geschwindigkeitskonstanten werden durch eine Funktion der Katalysatordeaktivierung $\phi(t_c)$ moduliert, die von der Zeit des Katalysators im Betrieb $t_c$ abhängt. Der Umsatz $X = 1 - A/A_0$ ergibt sich durch explizite Integration.

##### Methode der Ausbeutetabelle

Wenn die Methode *Tabelle* gewählt ist, werden die Produktausbeuten $Y_i^0$ bei einem Referenz-CCR tabelliert und für den CCR des Zulaufs nach


<a id="eq:fcc_cokeccr"></a>

\[
Y_{\mathrm{coke}} = Y_{\mathrm{coke}}^0 + \beta_{\mathrm{CCR}}
                        \left(\mathrm{CCR}_{\mathrm{feed}}
                            - \mathrm{CCR}_{\mathrm{ref}}\right)\tag{10}
\]


korrigiert, wobei alle übrigen Ausbeuten neu verteilt werden, damit die Massenbilanz geschlossen ist.

##### Wärmefreisetzung im Regenerator

Die Verbrennungsleistung des Kokses im Regenerator ist


<a id="eq:fcc_regenduty"></a>

\[
\dot Q_{\mathrm{regen}} = \dot m_{\mathrm{coke}}\,
                              \Delta H_{\mathrm{coke}}^{\mathrm{comb}}\tag{11}
\]


mit $\Delta H_{\mathrm{coke}}^{\mathrm{comb}}$ als vom Benutzer editierbarer Verbrennungswärme des Kokses (Standardwert 32 500 kJ kg$^{-1}$).

#### Hydrocracker (HCR)

##### Überblick {#überblick-39}

Das **Shortcut-HCR** wandelt VGO bzw. atmosphärischen Rückstand in Leichtsieder, Naphtha, Kerosin, Diesel und nicht umgesetztes Öl (UCO) um, entsprechend einem Zielumsatz und einer Ausbeutetabelle, die angepasst wird, wenn sich der Umsatz vom Referenzpunkt entfernt. Der Wasserstoffverbrauch wird aus dem Umsatz und der Reaktionswärme abgeleitet.

##### Topologie der Ströme







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Feed In | Eintritt (Stoffstrom) | VGO- bzw. DAO-Zulauf |
| H$_2$ Make-up | Eintritt (Stoffstrom) | Wasserstoff |
| Leichtsieder (*Light Ends*) | Austritt (Stoffstrom) | C$_1$–C$_4$ |
| Naphtha | Austritt (Stoffstrom) | C$_5$–C$_{11}$ |
| Kerosene | Austritt (Stoffstrom) | C$_{11}$–C$_{14}$ |
| Diesel | Austritt (Stoffstrom) | C$_{14}$–C$_{20}$ |
| UCO | Austritt (Stoffstrom) | Nicht umgesetztes Öl |
| Sour Gas | Austritt (Stoffstrom) | H$_2$S + NH$_3$ + nicht umgesetztes H$_2$ |



##### Ausbeutemodell

Beim Zielumsatz $X$ ist die Ausbeute jedes leichten Schnitts


<a id="eq:hcr_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
         \left( 1 + \gamma_i \left( X - X_{\mathrm{base}} \right) \right)\tag{12}
\]


wobei $Y_i^{\mathrm{base}}$ die tabellierte Ausbeute beim Referenzumsatz $X_{\mathrm{base}}$ ist und $\gamma_i$ die Umsatzempfindlichkeit. Die UCO-Ausbeute ergibt sich aus dem Schließen der Massenbilanz. Schwefel und Stickstoff werden mit vom Benutzer vorgegebenen Anteilen $X_{\mathrm{S}}$ und $X_{\mathrm{N}}$ entfernt, wobei die entfernte Masse als H$_2$S und NH$_3$ ausgewiesen wird.

##### Reaktionswärme

Die Netto-Exothermie des Reaktors ist


<a id="eq:hcr_duty"></a>

\[
\dot Q_{\mathrm{rxn}} = - \dot m_{\mathrm{feed}}\, X\,
                              \Delta H_{\mathrm{conv}}\tag{13}
\]


mit $\Delta H_{\mathrm{conv}}$ als der pro kg umgesetztem Gasöl freigesetzten Enthalpie.

#### Delayed Coker

##### Überblick {#überblick-40}

Der **Shortcut-Coker** bildet eine Delayed-Coking-Trommel bei einer vorgegebenen Austrittstemperatur des Ofens und einem vorgegebenen Trommeldruck ab. Die Produktausbeuten werden aus empirischen, CCR-basierten Korrelationen im Stil von Gary, Handwerk & Kaiser berechnet, mit ausdrücklicher Aufteilung des Trockengases vom Gesamtgas und des LGO vom Gesamtgasöl.

##### Topologie der Ströme







| **Anschluss** | **Richtung**          | **Beschreibung**  |
|:--------------|:----------------------|:------------------|
| Feed In       | Eintritt (Stoffstrom) | Vakuumrückstand   |
| Dry Gas       | Austritt (Stoffstrom) | C$_2^-$         |
| LPG           | Austritt (Stoffstrom) | C$_3$–C$_4$   |
| Naphtha       | Austritt (Stoffstrom) | Coker-Naphtha     |
| LGO           | Austritt (Stoffstrom) | Leichtes Gasöl    |
| HGO           | Austritt (Stoffstrom) | Schweres Gasöl    |
| Coke Out      | Austritt (Stoffstrom) | Petrolkoks (fest) |



##### Ausbeutekorrelationen

Die Koksausbeute ist eine lineare Funktion des Conradson-Kohlenstoffrückstands (CCR) des Zulaufs:


<a id="eq:coker_cokeyield"></a>

\[
Y_{\mathrm{coke}} = f_{\mathrm{coke}}\,\mathrm{CCR}_{\mathrm{feed}}\tag{14}
\]


Das Gesamtgas und das gesamte Naphtha werden ausgedrückt als


<a id="eq:coker_gasnph"></a>

\[
\begin{align}
    Y_{\mathrm{gas}} &= a_{\mathrm{gas}}
                     + b_{\mathrm{gas}}\,\mathrm{CCR}_{\mathrm{feed}} \\
    Y_{\mathrm{nph}} &= a_{\mathrm{nph}}
                     + b_{\mathrm{nph}}\,\mathrm{CCR}_{\mathrm{feed}}
    \tag{15}
\end{align}
\]


Das Gesamtgas wird über den Anteil $\phi_{\mathrm{dg}}$ in Trockengas und LPG aufgeteilt; das gesamte Gasöl (durch Schließen der Massenbilanz erhalten) wird über $\phi_{\mathrm{LGO}}$ in LGO und HGO aufgeteilt. Metalle (Ni, V, Fe) reichern sich quantitativ im Koks an. Die Leistung des befeuerten Ofens ist $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$.

#### Katalytischer Reformer

##### Überblick {#überblick-41}

Der **Shortcut-Reformer** bildet einen Festbett-Reformer ab, der mit schwerem Naphtha als Zulauf arbeitet. Die Produktausbeuten (H$_2$, Leichtsieder, Reformat) hängen von der Ziel-Schärfe der Oktanzahl (RON) ab; mit den Koeffizienten der RON-Empfindlichkeit kann der Benutzer das Modell auf eine bestimmte Katalysatorgeneration (semiregenerativ, zyklisch oder CCR) abstimmen.

##### Topologie der Ströme







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Feed In | Eintritt (Stoffstrom) | Hydriertes schweres Naphtha |
| H$_2$ Rich | Austritt (Stoffstrom) | Netto-Wasserstoffgas |
| Leichtsieder | Austritt (Stoffstrom) | C$_1$–C$_4$ |
| Reformate | Austritt (Stoffstrom) | Aromatenreiches Produkt mit hoher Oktanzahl |



##### Korrelation zwischen Ausbeute und Schärfe

Es sei $R$ die Ziel-RON des Reformats und $R_{\mathrm{base}}$ die Referenz-Schärfe. Die Produktausbeuten sind


<a id="eq:reformer_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
        + s_i\,(R - R_{\mathrm{base}}),\qquad i \in \{\mathrm{H_2, LE, Reformate}\}\tag{16}
\]


wobei $s_i$ die RON-Empfindlichkeit ist (typisch $s_{\mathrm{H_2}}>0$, $s_{\mathrm{LE}}>0$, $s_{\mathrm{Reformate}}<0$). Die Ofenleistung ist $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$.

#### Aminwäscher

##### Überblick {#überblick-42}

Der **Vereinfachte Aminwäscher** (*Shortcut Amine Treater*) trennt H$_2$S und CO$_2$ aus einem Sauergas mit einem wässrigen Alkanolamin-Lösungsmittel ab. Statt das Dampf-Flüssigkeits-Gleichgewicht des reaktiven Systems H$_2$S/CO$_2$/Amin zu lösen, verwendet die Einheit vom Benutzer vorgegebene Abtrennanteile, die an rigorosen Kolonnensimulationen oder Betriebsdaten kalibriert wurden.

##### Topologie der Ströme







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Sour Gas In | Eintritt (Stoffstrom) | H$_2$S- bzw. CO$_2$-haltiges Gas |
| Sweet Gas | Austritt (Stoffstrom) | Behandeltes Gas |
| Acid Gas | Austritt (Stoffstrom) | Kopfprodukt des Strippers (H$_2$S + CO$_2$) |



##### Abtrennung der Komponenten

Für jede Sauergaskomponente $i \in \{\mathrm{H_2S, CO_2}\}$ gilt


<a id="eq:amine_removal"></a>

\[
\begin{align}
    \dot n_{i}^{\mathrm{acid}} &= X_i^{\mathrm{rem}}\,
                                  \dot n_{i}^{\mathrm{feed}}\\
    \dot n_{i}^{\mathrm{sweet}} &= (1 - X_i^{\mathrm{rem}})\,
                                   \dot n_{i}^{\mathrm{feed}}
    \tag{17}
\end{align}
\]


Ein kleiner Kohlenwasserstoff-Schlupf $\phi_{\mathrm{HC}}$ (Molanteil der Kohlenwasserstoffe im Süßgas) wird mit absorbiert und gelangt in den Sauergasstrom. Die Umlaufmenge des Amins wird berechnet aus


<a id="eq:amine_circ"></a>

\[
\dot V_{\mathrm{amine}} = \lambda\, \dot n_{\mathrm{H_2S}}^{\mathrm{acid}}\tag{18}
\]


wobei $\lambda$ die vom Benutzer vorgegebene Aminumlaufmenge ist (L Aminlösung pro mol absorbiertem H$_2$S, typisch 25–50 für MDEA).

#### Claus-Schwefelrückgewinnungsanlage

##### Überblick {#überblick-43}

Das **Shortcut-Claus** bildet eine zwei- oder dreistufige modifizierte Claus-Anlage (SRU) als konzentrierten Umsatzreaktor ab. Die Einheit nimmt Sauergas auf (H$_2$S + CO$_2$, typischerweise aus dem Amin-Regenerator) und wandelt H$_2$S mit einem vorgegebenen Rückgewinnungsanteil in elementaren Schwefel um, der die gesamten Gleichgewichts- und kinetischen Grenzen der Claus-Reaktoren und Kondensatoren widerspiegelt.

##### Topologie der Ströme







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Acid Gas In | Eintritt (Stoffstrom) | H$_2$S-reicher Zulauf |
| Sulfur Out | Austritt (Stoffstrom) | Elementarer Schwefel (Ersatzstoff S$_n$) |
| Tail Gas Out | Austritt (Stoffstrom) | Nicht umgesetztes H$_2$S + SO$_2$ + Inertstoffe |
| Abwärme (*Waste Heat*) | Austritt (Energiestrom) | Leistung des Dampferzeugers |



##### Stöchiometrie der Reaktion

Die Gesamtreaktion nach Claus ist


<a id="eq:claus_overall"></a>

\[
3\,\mathrm{H_2S} + \tfrac{3}{2}\,\mathrm{O_2}
        \rightarrow \tfrac{3}{n}\,\mathrm{S}_n + 3\,\mathrm{H_2O}\tag{19}
\]


Die umgesetzten Mole H$_2$S sind


<a id="eq:claus_hsrxn"></a>

\[
\dot n_{\mathrm{H_2S}}^{\mathrm{rxn}} = X_{\mathrm{rec}}\,
                                            \dot n_{\mathrm{H_2S}}^{\mathrm{feed}}\tag{20}
\]


wobei $X_{\mathrm{rec}}$ der Anteil der Schwefelrückgewinnung ist (typisch 0.95–0.99). Der erzeugte Schwefel wird mit einem vom Benutzer gewählten Ersatzstoff für elementaren Schwefel ausgewiesen (Standard S$_1$).

##### Abwärme

Die Reaktion setzt eine vom Benutzer einstellbare Wärme pro mol umgesetztem H$_2$S frei, $\Delta H_{\mathrm{rxn}}$ (Standardwert 220 kJ/mol):


<a id="eq:claus_whb"></a>

\[
\dot Q_{\mathrm{WHB}} = \dot n_{\mathrm{H_2S}}^{\mathrm{rxn}}\,
                             \Delta H_{\mathrm{rxn}}\tag{21}
\]


#### Produktmischer

##### Überblick {#überblick-44}

Der **Produktmischer** (*Product Blender*) führt mehrere Stoffstrom-Eintritte zu einem einzigen Austritt zusammen und aggregiert dabei Masse, Energie, Zusammensetzung und Belastung durch Verunreinigungen. Er wird am häufigsten vor einem Lagertank oder zur Bildung eines kombinierten externen Zulaufs beim Schließen von TEA/LCA-Fließbildern verwendet.

##### Topologie der Ströme

Der Mischer hat eine variable Anzahl von Eintritten ($n_{\mathrm{inlets}} \ge 2$) und einen einzigen Austritt.

##### Mischungsgleichungen

Die Masse und die Enthalpie am Austritt folgen einfachen Erhaltungssätzen:


<a id="eq:blender_mass"></a>

\[
\begin{align}
    \dot m_{\mathrm{out}} &= \sum_{j=1}^{n_{\mathrm{inlets}}} \dot m_j \\
    \dot H_{\mathrm{out}} &= \sum_{j=1}^{n_{\mathrm{inlets}}} \dot H_j
    \tag{22}
\end{align}
\]


Der Austrittsdruck ist entweder


<a id="eq:blender_pressure"></a>

\[
\begin{align}
    P_{\mathrm{out}} &= \min_{j}\, P_j
        \qquad\text{(mode \textit{Min}, conservative)} \\
    P_{\mathrm{out}} &= \frac{\sum_j \dot m_j\, P_j}{\sum_j \dot m_j}
        \qquad\text{(mode \textit{Average}, mass-weighted)}
    \tag{23}
\end{align}
\]


Die Austrittstemperatur ist der mit den Massenströmen gewichtete Mittelwert der Eintrittstemperaturen. Die Konzentrationen der Verunreinigungen im Pool sind massengewichtet:


<a id="eq:blender_contam"></a>

\[
x_{\mathrm{out}}^{\mathrm{cont}}
        = \frac{\displaystyle\sum_{j} \dot m_j\, x_j^{\mathrm{cont}}}
               {\displaystyle\sum_{j} \dot m_j}\tag{24}
\]


##### Mischen von Oktanzahl und RVP

Wenn ein Benzinpool gemischt wird, kann der Mischer auch die Oktanzahlen und den Reid-Dampfdruck (RVP) des Produkts aus den Werten je Eintritt abschätzen, nach den Korrelationen in Gary und Handwerk (Kapitel 12). Jeder Eintritt $j$ trägt eine Research-Oktanzahl $r_j$, eine Motor-Oktanzahl $m_j$, einen RVP sowie die Gehalte an Olefinen und Aromaten $O_j$, $A_j$ (Vol.-%). Die Werte werden aus den zusätzlichen Eigenschaften des Eintrittsstroms (`RON`, `MON`, `RVP` in Pa, `OlefinsVolPct`, `AromaticsVolPct`) gelesen, wenn sie vorhanden sind, und andernfalls aus der Konfiguration je Anschluss. Ein Eintritt ohne Wert wird von diesem Mischen ausgenommen, und der Anteil des Pools, den er darstellt, wird als nicht abgedeckt ausgewiesen. Wenn keine MON angegeben ist, wird $m_j = r_j$ angenommen. Wenn kein Aromatengehalt angegeben ist und der Eintritt PNA-Daten trägt, wird der Massenanteil der Aromaten des Zulaufs verwendet.

Die Mischungsanteile $f_j$ sind die Volumenströme der Eintritte bei den Bedingungen des Stroms (Basis *Volumen* (*Volume*), der Standard) oder die Massenströme der Eintritte (Basis *Masse*); die Volumenbasis fällt auf die Masse zurück, wenn kein Volumenstrom verfügbar ist. Wenn Überstreichungen anteilsgewichtete Mittelwerte bezeichnen, $\bar r = \sum_j f_j r_j$, $\bar m = \sum_j f_j m_j$, $\overline{rs} = \sum_j f_j r_j s_j$ und so weiter, wobei $s_j = r_j - m_j$ die Empfindlichkeit ist, lauten die Methoden für die Oktanzahl:

- *Linear*: $R = \bar r$, $M = \bar m$.

- *Ethyl* (Wechselwirkungsmethode Ethyl RT-70):


<a id="eq:blender_ethyl"></a>

\[
\begin{align}
          R &= \bar r + a_1 \left(\bar r\,\bar s - \overline{rs}\right)
                      + a_2 \left(\bar O^2 - \overline{O^2}\right)
                      + a_3 \left(\bar A^2 - \overline{A^2}\right) \
          M &= \bar m + b_1 \left(\bar m\,\bar s - \overline{ms}\right)
                      + b_2 \left(\bar O^2 - \overline{O^2}\right)
                      + b_3 \left[\frac{\bar A^2 - \overline{A^2}}{100}\right]^2
          \tag{25}
  \end{align}
\]


  mit $a_1 = 0.03324$, $a_2 = 0.00085$, $a_3 = 0$, $b_1 = 0.04285$, $b_2 = 0.00066$ und $b_3 = -0.00632$.

- *User Coefficients*: Gleichung [25](#eq:blender_ethyl) mit den sechs vom Benutzer eingegebenen Koeffizienten (sie haben als Standardwerte den veröffentlichten Satz).

Der Antiklopfindex $(R + M)/2$, die Empfindlichkeit $R - M$ und die linearen Mittelwerte werden neben den Mischwerten ausgewiesen.

Die Methoden für den RVP sind *Linear*, $\mathrm{RVP} = \sum_j f_j\,
\mathrm{RVP}_j$, und *Chevron Index*, der den Chevron-Mischungsindex $\mathrm{RVPBI} = \mathrm{RVP}^{1.25}$ linear mischt:


<a id="eq:blender_rvp"></a>

\[
\mathrm{RVP}_{\mathrm{blend}}
        = \left(\sum_j f_j\, \mathrm{RVP}_j^{1.25}\right)^{1/1.25}\tag{26}
\]


Das Potenzgesetz ist skaleninvariant, sodass die Druckeinheit keine Rolle spielt.

Die gemischten Werte für RON, MON, Olefine, Aromaten und RVP werden unter denselben Schlüsseln in die zusätzlichen Eigenschaften des Austrittsstroms geschrieben, sodass ein nachfolgender Mischer sie automatisch übernimmt.

#### Isomerisierungsanlage

##### Überblick {#überblick-45}

Die Einheit **Shortcut-Isomerisierung** wandelt leichtes Straight-Run-Naphtha (C$_5$–C$_6$) durch Umlagerung von $n$-Paraffin zu Isoparaffin an einem Pt/Al$_2$O$_3$-Cl- oder zeolithischen Katalysator in ein Isomerat mit hoher Oktanzahl um. Die Ausbeuten werden als Funktion der Oktanzahl-Steigerung von der RON des Zulaufs zur RON des Isomerats parametriert.

##### Topologie der Ströme







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Feed In | Eintritt (Stoffstrom) | Leichtes Straight-Run-Naphtha |
| Isomerate | Austritt (Stoffstrom) | Produkt iC$_5$/iC$_6$ mit hoher Oktanzahl |
| Leichtsieder | Austritt (Stoffstrom) | Nebenprodukte C$_1$–C$_4$ |



##### Ausbeutemodell

Es seien $R_{\mathrm{iso}}$ und $R_{\mathrm{feed}}$ die RON des Isomerats und des Zulaufs. Die Ausbeuten sind


<a id="eq:isom_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
        + s_i\,(R_{\mathrm{iso}} - R_{\mathrm{feed}}),\qquad i \in
        \{\mathrm{Isomerate, LightEnds}\}\tag{27}
\]


Die Ofenleistung ist $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$. Schwefel und Stickstoff im Zulauf verteilen sich auf die Produkte nach vom Benutzer vorgegebenen Anteilen ($\mathrm{SFrac}_{\mathrm{iso}}$, $\mathrm{SFrac}_{\mathrm{LE}}$, $\mathrm{NFrac}_{\mathrm{iso}}$, $\mathrm{NFrac}_{\mathrm{LE}}$).

#### Alkylierungsanlage

##### Überblick {#überblick-46}

Die Einheit **Shortcut-Alkylierung** bildet die säurekatalysierte Alkylierung von Isobutan mit leichten Olefinen (Propylen und Butenen) zu einem Alkylat mit hoher Oktanzahl und niedrigem Schwefelgehalt ab. Das Modell ist eine konzentrierte Berechnung der Ausbeute aus dem Olefinumsatz bei einer vorgegebenen Reaktortemperatur, einem vorgegebenen Druck, einem Molverhältnis iC$_4$/Olefin und einem Olefinumsatz.

##### Topologie der Ströme







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Olefin Feed | Eintritt (Stoffstrom) | Propylen- bzw. Butylen-Schnitt |
| iC$_4$ Feed | Eintritt (Stoffstrom) | Isobutan (frisch + Rückführung) |
| Alkylate | Austritt (Stoffstrom) | Alkylat mit hoher Oktanzahl |
| Purge | Austritt (Stoffstrom) | Purge aus nC$_4$ + Schwersiedern |
| Cooler Duty | Austritt (Energiestrom) | Leistung zur Wärmeabfuhr aus dem Reaktor |



##### Ausbeute und Leistung

Es sei $\dot m_{\mathrm{ol}}$ der Massenstrom der Olefine und $X_{\mathrm{ol}}$ der Olefinumsatz. Die Masse des Alkylats ist


<a id="eq:alk_mass"></a>

\[
\dot m_{\mathrm{alk}} = y_{\mathrm{alk}}\, X_{\mathrm{ol}}\,
                            \dot m_{\mathrm{ol}}\tag{28}
\]


wobei $y_{\mathrm{alk}}$ (typisch 1.7–2.2) die Ausbeute an Alkylat pro kg umgesetztem Olefin ist. Nicht umgesetzte Olefine plus jedes nC$_4$, das in den Purge gelangt, bilden den Purge-Strom. Die Exothermie des Reaktors ist


<a id="eq:alk_duty"></a>

\[
\dot Q_{\mathrm{cool}} = -\, X_{\mathrm{ol}}\, \dot m_{\mathrm{ol}}\,
                              \Delta H_{\mathrm{alk}}\tag{29}
\]


mit $\Delta H_{\mathrm{alk}}$ als der pro kg umgesetztem Olefin freigesetzten Wärme (typisch 1350–1500 kJ kg$^{-1}$).

#### Gemeinsamer Vektor der Verunreinigungen

Alle oben genannten Raffinationsblöcke führen einen **gemeinsamen Vektor der Verunreinigungen** mit und aktualisieren ihn; er wandert mit jedem Stoffstrom:







| **Eigenschaft**                | **Symbol**            | **Einheit** |
|:-------------------------------|:----------------------|:------------|
| Gesamtschwefel                 | $x_{\mathrm{S}}$    | Ma.-%       |
| Gesamtstickstoff               | $x_{\mathrm{N}}$    | Ma.-%       |
| Mercaptan-Schwefel             | $x_{\mathrm{RSH}}$  | Ma.-%       |
| Nickel                         | $x_{\mathrm{Ni}}$   | Massen-ppm  |
| Vanadium                       | $x_{\mathrm{V}}$    | Massen-ppm  |
| Eisen                          | $x_{\mathrm{Fe}}$   | Massen-ppm  |
| Conradson-Kohlenstoff          | $x_{\mathrm{CCR}}$  | Ma.-%       |
| Asphaltene (C$_7$-unlöslich) | $x_{\mathrm{asph}}$ | Ma.-%       |
| Gesamtsäurezahl                | $\mathrm{TAN}$      | mg KOH/g    |



In jeder Grundoperation wird der Vektor der Verunreinigungen im Austrittsstrom durch massengewichtete Aufteilung mit vom Benutzer editierbaren oder voreingestellten Aufteilungsanteilen berechnet; entfernte Verunreinigungen (z. B. Schwefel, der als H$_2$S ausgewiesen wird) werden in den entsprechenden molekularen Ersatzstoff umgerechnet und im Nebenproduktstrom ausgewiesen.

#### Berücksichtigung der PNA bei der Modulation der Ausbeuten {#sec:refining_pna}

Zusätzlich zum Vektor der Verunreinigungen kann jede Pseudokomponente ein Tripel der Zusammensetzung aus Paraffinen, Naphthenen und Aromaten (PNA) $(x_{\mathrm{P}}, x_{\mathrm{N}}, x_{\mathrm{A}})$ tragen, das bei der Charakterisierung aus der TBP-Kurve und der Gesamt-Dichte (SG) abgeschätzt wird (siehe den Abschnitt zur Charakterisierung von Erdöl) oder vom Benutzer überschrieben wird. Die mittlere PNA-Zusammensetzung des Zulaufs wird als massengewichteter Mittelwert über die Pseudokomponenten des Zulaufs aggregiert, für die ein PNA-Tripel gesetzt ist:


<a id="eq:pna_agg"></a>

\[
\bar{x}_{i} \;=\;
        \frac{\displaystyle\sum_{c \in \mathcal{C}_{\mathrm{PF}}}
              \dot m_{c}\, x_{i,c}}
             {\displaystyle\sum_{c \in \mathcal{C}_{\mathrm{PF}}} \dot m_{c}},
        \qquad i \in \{\mathrm{P}, \mathrm{N}, \mathrm{A}\}\tag{30}
\]


wobei $\mathcal{C}_{\mathrm{PF}}$ die Menge der Pseudokomponenten der Erdölfraktion ist, für die mindestens eines von $x_{\mathrm{P}},\,x_{\mathrm{N}},\,
x_{\mathrm{A}}$ definiert ist. Wenn $\mathcal{C}_{\mathrm{PF}} = \varnothing$ gilt, ist die PNA-Maschinerie inaktiv, und es werden die Standardausbeuten (unabhängig von der PNA) verwendet. Die Tripel werden vor der Verwendung so renormiert, dass ihre Summe eins ergibt. Das PNA-Tripel des Zulaufs wird von jeder PNA-berücksichtigenden Grundoperation ausgewiesen (Ausgabeeigenschaften `Feed xP`, `Feed xN`, `Feed xA`).

Jede PNA-berücksichtigende Einheit wendet eine multiplikative Modulation der Form


<a id="eq:pna_mod"></a>

\[
y'_{j} \;=\; y_{j}\,\bigl(1 + \alpha_{j}\,(\bar{x}_{i} - \bar{x}^{\mathrm{ref}}_{i})\bigr),
    \qquad
    \bar{x}^{\mathrm{ref}}_{i} \;\text{user-configurable}\tag{31}
\]


auf eine Basisausbeute oder einen Basisverbrauch $y_{j}$ an (wobei die modulierte Ausbeutemenge renormiert wird, wenn $j$ eine vollständige Produkttabelle indiziert). Der Empfindlichkeitskoeffizient $\alpha_{j}$ und der PNA-Referenzanteil $\bar{x}^{\mathrm{ref}}_{i}$ sind einheitenspezifische Konfigurationsparameter. Das von der PNA abhängige Verhalten jedes Blocks ist im Folgenden zusammengefasst:







| **Einheit** | **Wirkung der PNA des Zulaufs** |
|:---|:---|
| Reformer | Die Ausbeuten an H$_2$ und Leichtsiedern skalieren mit $(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}})$, sodass paraffinreiche Naphthas zu Aromaten dehydrocyclisieren und dabei H$_2$ und Gas freisetzen. |
| Isomerization | Aromaten sind bei der C$_5$/C$_6$-Isomerisierung inert; ein Aromatenanteil über $\bar{x}^{\mathrm{ref}}_{\mathrm{A}}$ verringert die Ausbeute an Isomerat linear und erhöht den Schlupf an Leichtsiedern. |
| FCC | Der Ziel-Umsatz im Riser wird mit $(1 + \alpha_{X}(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}}))$ skaliert (paraffinreiche Gasöle cracken leichter); die Koksausbeute wird um $(1 + \alpha_{\mathrm{coke}}(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}}))$ über der durch den CCR bestimmten Basis angehoben. |
| HCR | Der Umsatz pro Durchgang wird durch $(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}})$ von Paraffinen beschleunigt; der chemische H$_2$-Verbrauch pro kg Zulauf wird durch $(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}})$ von Aromaten beschleunigt, um die Ringsättigung zu berücksichtigen. |
| HDS | Ein Term für die Aromatensättigung addiert $\dot m_{\mathrm{feed}}\,\bar{x}_{\mathrm{A}}\,f_{\mathrm{sat}}\,(\mathrm{H}_2/\mathrm{kg~Ar})$ zum Wasserstoffbedarf, der aus der Schwefel-/Stickstoff-Kinetik der HDS/HDN berechnet wird. |
| Coker | Die Koksausbeute wird um $(1 + \alpha_{\mathrm{coke}}(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}}))$ über den CCR-Anker hinaus angehoben; die Ausbeuten an Gas und Naphtha werden um $(1 + \alpha_{\mathrm{gas}}(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}}))$ angehoben. Die Ausbeuten werden so renormiert, dass $\sum_j y_j + y_{\mathrm{coke}} = 1$ gilt. |



Die Berücksichtigung der PNA kann je Einheit über das Flag `UseFeedPNA` abgeschaltet werden; sie ist ebenfalls inaktiv, wenn dem Zulauf keine PNA-Daten zugeordnet sind, sodass die Korrelation bezogen auf die Basis-Ausbeutetabellen streng additiv ist.

#### Gemeinsame Annahmen und Grenzen

1.  **Stationärer Zustand:** Alle Blöcke werden als stationäre Erhaltungsmodelle gelöst; dynamische Bestände oder Anfahreffekte werden nicht erfasst.

2.  **Konzentriertes Umsatzvolumen:** Reaktoren werden als ein einziger Lump behandelt; Temperatur-, Druck- oder Zusammensetzungs- profile innerhalb des Reaktors werden nicht aufgelöst. LHSV und Verweilzeit gehen nur über ihre integrale Wirkung auf den Gesamtumsatz ein.

3.  **Basis der Pseudokomponenten:** Zuläufe werden mit der Standardmaschinerie der Pseudokomponenten von DWSIM charakterisiert; die Genauigkeit des Modells hängt daher von der Qualität des Assays des Zulaufs ab (TBP-Kurve, Gesamtschwefel, Stickstoff, CCR, Metalle).

4.  **Kein detailliertes Dampf-Flüssigkeits-Gleichgewicht für reaktive Systeme:** Reaktive Systeme (Amin, Claus) werden über vom Benutzer kalibrierte Abtrenn- bzw. Rückgewinnungsanteile abgebildet und nicht über ein rigoroses reaktives Gleichgewicht. Das reicht für den konzeptionellen Entwurf aus, sollte aber vor der Detailplanung an rigorosen Kolonnen- bzw. Reaktorsimulationen überprüft werden.

5.  **Die Aufteilungsanteile der Verunreinigungen sind Daten des Benutzers:** Die voreingestellten Aufteilungskoeffizienten sind nur Richtwerte und müssen für jede Raffinerie an Betriebsdaten kalibriert werden.

6.  **Schließen der Energiebilanz:** Exothermien bzw. Endothermien der Reaktoren werden als Nebenströme zurückgegeben (Energieanschlüsse oder Ergebnisse der Wärmeleistung). Der Benutzer ist dafür verantwortlich, die entsprechenden Utility-Ströme (befeuerter Ofen, Kühler, Dampferzeuger) im Fließbild zu setzen, damit die gesamte Wärmebilanz geschlossen wird.

#### Numerisches Lösungsverfahren

Alle Grundoperationen der Raffination folgen demselben expliziten Berechnungsmuster:

1.  Die angeschlossenen Stoff- und Energieströme am Eintritt auflösen; Temperatur, Druck, Zusammensetzung und den Vektor der Verunreinigungen lesen.

2.  Die Liste der Pseudokomponenten aus der Sammlung `SelectedCompounds` des Zulaufs initialisieren.

3.  Die Umsatz- bzw. Ausbeutegleichungen der Einheit als Funktion der konfigurierten Betriebsbedingungen auswerten ([6](#eq:hds_conversion), [8](#eq:fcc_lumps), [12](#eq:hcr_yield), [16](#eq:reformer_yield), [20](#eq:claus_hsrxn) usw.).

4.  Die Masse des Zulaufs auf die Austrittsströme verteilen; die Massenbilanz schließen, indem der Strom des Rückstands, des UCO bzw. des Purge angepasst wird.

5.  Den Vektor der Verunreinigungen jedes Austritts aktualisieren, indem die vom Benutzer vorgegebenen Aufteilungsanteile angewendet und die im Reaktor umgesetzten Verunreinigungen berücksichtigt werden (S $\rightarrow$ H$_2$S, N $\rightarrow$ NH$_3$, S $\rightarrow$ S$_n$).

6.  Temperatur und Druck der Austrittsströme setzen; wenn sie nicht unabhängig vorgegeben sind, wird die Austrittstemperatur aus einem $(P, H)$-Flash berechnet, der die Exothermie des Reaktors widerspiegelt.

7.  Die Leistungen aus der Energiebilanz in jeden angeschlossenen Energiestrom-Austritt schreiben (Erhitzer, Kühler, Abhitzekessel).

8.  Die Kennzahlen jeder Einheit (Umsatz, Schärfe, Rückgewinnung, CCR, RON) im Ergebnisobjekt sammeln, damit sie im Editor angezeigt und von TEA/LCA im weiteren Verlauf verwendet werden können.

Für kein Shortcut-Modell der Raffination ist eine Iteration erforderlich; alle Gleichungen lassen bei gegebenen Bedingungen der Eintrittsströme und Konfigurationsparametern eine explizite geschlossene Lösung oder eine Auswertung in einem Durchgang zu.

#### Typischer Arbeitsablauf

1.  Das Rohölassay aufbauen, indem Pseudokomponenten aus einer TBP- Kurve hinzugefügt werden (siehe *Characterise Crude Assay* im Hauptmenü Werkzeuge), und die Eigenschaften der Gesamtverunreinigungen des Zulauf- Stoffstroms setzen.

2.  Die *Shortcut-CDU* (*Shortcut CDU*) auf das Fließbild ziehen und den Rohölzulauf anschließen; prüfen, dass die Produktschnitte die Massenbilanz des Zulaufs und die Verteilung der Verunreinigungen schließen.

3.  Die nachfolgende Raffinerie aufbauen, indem die übrigen Grundoperationen der Raffination (HDS, FCC, HCR, Coker, Reformer, Isomerisierung, Alkylierung) je nach Bedarf mit den Schnitten der CDU verkettet werden.

4.  Einen *Aminwäscher* an jeden Sauergasstrom anschließen, der eine Entfernung von H$_2$S braucht, und das Sauergas zur *Claus-SRU* leiten.

5.  *Produktmischer* verwenden, um Ströme vor der Lagerung zu Pools für Benzin, Diesel und Heizöl zusammenzuführen.

6.  Das Register **Ergebnisse** (*Results*) jeder Einheit auf Umsatz, Ausbeute, Schärfe und Zusammenfassungen des Vektors der Verunreinigungen prüfen und die resultierenden Qualitäten der Pools in die TEA/LCA-Erweiterungen von DWSIM für die wirtschaftliche und ökologische Bewertung übernehmen.

