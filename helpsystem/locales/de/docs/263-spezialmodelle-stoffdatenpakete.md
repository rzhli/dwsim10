# Spezialmodelle / Stoffdatenpakete

#### Dampftafeln IAPWS-IF97

Wasser wird als Kühlmedium oder Wärmeträger verwendet und spielt für die Klimatisierung eine wichtige Rolle. Zur Konservierung oder um gewünschte Eigenschaften zu erreichen, muss Stoffen Wasser entzogen werden (Trocknung). In anderen Fällen muss Wasser zugegeben werden (Befeuchtung). Außerdem laufen viele chemische Reaktionen in wasserhaltigen Lösungen ab. Deshalb wurde im Lauf der Jahre viel Arbeit in die Untersuchung und Messung der Eigenschaften von Wasser investiert. Die thermodynamischen, Transport- und sonstigen Eigenschaften von Wasser sind besser bekannt als die jedes anderen Stoffs. Genaue Daten werden besonders für die Auslegung von Apparaten in Dampfkraftwerken (Kessel, Turbinen, Kondensatoren) benötigt. Auf diesem Gebiet ist es auch wichtig, dass alle Beteiligten, etwa Unternehmen, die für Apparate eines neuen Dampfkraftwerks Angebote abgeben, ihre Berechnungen auf dieselben Stoffdatenwerte stützen, weil kleine Unterschiede spürbare Abweichungen hervorrufen können.

Ein Standard für die thermodynamischen Eigenschaften von Wasser über einen weiten Temperatur- und Druckbereich wurde in den 1960er-Jahren entwickelt, die IFC-Formulierung von 1967 für den industriellen Gebrauch (IFC-67). Seit 1967 wird IFC-67 für „offizielle“ Berechnungen verwendet, etwa Berechnungen zur Leistungsgarantie von Kraftwerksprozessen.

1997 wurde IFC-67 durch eine neue Formulierung ersetzt, die IAPWS Industrial Formulation 1997 for the Thermodynamic Properties of Water and Steam, oder **IAPWS-IF97** kurz. IAPWS-IF97 wurde in einem internationalen Forschungsprojekt entwickelt, das von der International Association for the Properties of Water and Steam (IAPWS) koordiniert wurde. Die Formulierung ist in einem Aufsatz von W. Wagner et al., „The IAPWS Industrial Formulation 1997 for the Thermodynamic Properties of Water and Steam“, ASME J. Eng. Gas Turbines and Power, Vol. 122 (2000), pp. 150-182, und in mehreren Dampftafelbüchern beschrieben, unter anderem ASME Steam Tables und Properties of Water and Steam von W. Wagner, Springer 1998.

IAPWS-IF97 teilt die thermodynamische Fläche in fünf Bereiche auf:

- Bereich 1 für den flüssigen Zustand von niedrigen bis zu hohen Drücken,

- Bereich 2 für den Dampf- und den idealen Gaszustand,

- Bereich 3 für den thermodynamischen Zustand um den kritischen Punkt,

- Bereich 4 für die Sättigungskurve (Dampf-Flüssigkeits-Gleichgewicht),

- Bereich 5 für hohe Temperaturen über 1073.15 K (800 °C) und Drücke bis zu 10 MPa (100 bar).

Für die Bereiche 1, 2, 3 und 5 haben die Autoren von IAPWS-IF97 Fundamentalgleichungen von sehr hoher Genauigkeit entwickelt. Die Bereiche 1, 2 und 5 werden durch Fundamentalgleichungen für die freie Gibbs-Energie g(T,p) abgedeckt, der Bereich 3 durch eine Fundamentalgleichung für die freie Helmholtz-Energie f(T,v). Aus diesen Fundamentalgleichungen lassen sich dann mit den passenden thermodynamischen Beziehungen alle thermodynamischen Eigenschaften berechnen. Für den Bereich 4 wurde eine Gleichung für den Sättigungsdruck entwickelt.

In verfahrenstechnischen Anwendungen sind hauptsächlich die Bereiche 1, 2, 4 und in gewissem Maß auch der Bereich 3 von Interesse. Der Gültigkeitsbereich dieser Bereiche, die Gleichungen zur Berechnung der thermodynamischen Eigenschaften und die Literaturangaben sind in Anhang 1 zusammengefasst. Die Gleichungen des Hochtemperaturbereichs 5 sind in der Literatur nachzuschlagen. Für die Bereiche 1 und 2 sind die thermodynamischen Eigenschaften als Funktion von Temperatur und Druck angegeben, für den Bereich 3 als Funktion von Temperatur und Dichte. Für andere unabhängige Variablen ist üblicherweise eine iterative Berechnung erforderlich. In IAPWS-IF97 sind sogenannte Rückwärtsgleichungen enthalten, die die direkte Berechnung von Eigenschaften als Funktion einiger anderer Variablensätze erlauben (siehe Literatur).

Die Genauigkeit der Gleichungen und die Konsistenz an den Bereichsgrenzen sind für technische Anwendungen mehr als ausreichend.

Weitere Informationen zur Formulierung der Dampftafeln IAPWS-IF97 (*IAPWS-IF97 Steam Tables*) finden Sie unter <http://www.thermo.ruhr-uni-bochum.de/en/prof-w-wagner/software/iapws-if97.html?id=172>.

#### IAPWS-08-Meerwasser

Das Stoffdatenpaket IAPWS-08-Meerwasser (*IAPWS-08 Seawater*) beruht auf der Bibliothek **Seawater-Ice-Air (SIA)**. Die Bibliothek Seawater-Ice-Air (SIA) enthält die **TEOS-10**-Unterprogramme zur Berechnung einer breiten Palette thermodynamischer Eigenschaften von reinem Wasser (mit IAPWS-95), Meerwasser (mit IAPWS-08 für den Salzanteil), Eis Ih (mit IAPWS-06) und feuchter Luft (mit Feistel et al. (2010a), IAPWS (2010)).

**TEOS-10** beruht auf einer Formulierung als Gibbs-Funktion, aus der sich alle thermodynamischen Eigenschaften von Meerwasser (Dichte, Enthalpie, Entropie, Schallgeschwindigkeit usw.) thermodynamisch konsistent ableiten lassen. TEOS-10 wurde von der Zwischenstaatlichen Ozeanographischen Kommission auf ihrer 25. Versammlung im Juni 2009 angenommen, um EOS-80 als offizielle Beschreibung der Eigenschaften von Meerwasser und Eis in der Meereskunde zu ersetzen.

Eine wesentliche Änderung gegenüber der bisherigen Praxis ist, dass TEOS-10 den Salzgehalt von Meerwasser mit dem absoluten Salzgehalt SA (Massenanteil des Salzes im Meerwasser) beschreibt und nicht mit dem praktischen Salzgehalt SP (der im Wesentlichen ein Maß für die Leitfähigkeit von Meerwasser ist). Salzgehalte der Ozeane haben nun die Einheit g/kg.

Der absolute Salzgehalt (g/kg) ist eine SI-Einheit der Konzentration. Die thermodynamischen Eigenschaften von Meerwasser, etwa Dichte und Enthalpie, werden nun korrekt als Funktionen des absoluten Salzgehalts ausgedrückt und nicht mehr als Funktionen der Leitfähigkeit des Meerwassers. Weil sich die Zusammensetzung des Meerwassers räumlich unterscheidet, ist der absolute Salzgehalt nicht einfach proportional zum praktischen Salzgehalt. TEOS-10 enthält Verfahren, um diese Effekte zu korrigieren.

Weitere Informationen zur SIA-Bibliothek finden Sie unter <http://www.teos-10.org/software.htm>.

#### Black-Oil

Wenn Fluide aus einer Erdöllagerstätte an die Oberfläche strömen, sinken Druck und Temperatur. Das beeinflusst das Gas-Flüssigkeits-Gleichgewicht und die Eigenschaften der Gas- und der Flüssigphase. Das Black-Oil-Modell erlaubt es, diese mit einem Minimum an Eingabedaten abzuschätzen.

Das Black-Oil-Modell verwendet zwei Pseudokomponenten:

1.  Öl, das üblicherweise als gefördertes Öl unter Lagertankbedingungen definiert ist.

2.  Gas, das dann als gefördertes Gas unter atmosphärischen Standardbedingungen definiert ist.

Die grundlegende Modellannahme ist, dass sich Gas in der flüssigen Kohlenwasserstoffphase lösen kann, aber kein Öl in der Gasphase. Das bedeutet, dass die Zusammensetzung der Gasphase bei allen Drücken und Temperaturen als gleich angenommen wird.

Die Annahme des Black-Oil-Modells ist für Gemische aus schweren und leichten Komponenten vernünftig, wie viele Lagerstättenöle. Die Annahme wird schlechter für Gemische mit einem hohen Anteil an Zwischenkomponenten (Propan, Butan) und ist für Gemische aus leichten und mittleren Komponenten, wie sie typischerweise in Kondensatlagerstätten vorkommen, direkt irreführend.

In DWSIM berechnet ein Satz von Modellen die Eigenschaften für ein Black-Oil-Fluid, sodass es in einer Prozesssimulation verwendet werden kann. Black-Oil-Fluide werden in DWSIM über einen minimalen Satz von Eigenschaften definiert:

- relative Dichte des Öls (SGo) bei Standardbedingungen

- relative Dichte des Gases (SGg) bei Standardbedingungen

- Gas-Öl-Verhältnis (GOR) bei Standardbedingungen

- Basisches Sediment und Wasser (%)

Black-Oil-Fluide werden mit dem Werkzeug **Komponenten-Editor** (*Compound Creator*) definiert und erstellt. Wenn einer Simulation mehrere Black-Oil-Fluide hinzugefügt werden, wird ein einzelnes Fluid berechnet (anhand gemittelter Black-Oil-Eigenschaften) und zur Berechnung der Gleichgewichtsbedingungen und Phaseneigenschaften der Ströme verwendet.

Das Black-Oil-Stoffdatenpaket ist ein vereinfachtes Paket für schnelle Prozessberechnungen mit den oben beschriebenen Black-Oil-Fluiden. Alle Eigenschaften, die die Grundoperationen benötigen, werden aus dem Satz der vier Grundeigenschaften (SGo, SGg, GOR und BSW) berechnet, sodass die Berechnungsergebnisse in keiner Weise als genau gelten können. Sie können im Vergleich zu realen Daten Fehler von mehreren Größenordnungen aufweisen.

Für genauere Simulationen von Erdölfluiden verwenden Sie die in DWSIM verfügbaren Werkzeuge zur Charakterisierung von Erdöl zusammen mit einem Zustandsgleichungsmodell wie Peng-Robinson oder Soave-Redlich-Kwong.

#### CoolProp

CoolProp ist eine C++-Bibliothek, die Zustandsgleichungen und Transporteigenschaften für reine und pseudoreine Fluide für 114 Komponenten implementiert.

Die CoolProp-Bibliothek stellt derzeit thermophysikalische Daten für 114 reine und pseudoreine Arbeitsfluide bereit. Die Literaturquellen für die thermodynamischen Eigenschaften und die Transporteigenschaften jedes Fluids sind in einer Tabelle in den Supporting Information zusammengefasst, die in der oben genannten Referenz verfügbar sind.

Für das CoolProp-Stoffdatenpaket implementiert DWSIM einfache Mischungsregeln auf Basis von Massenanteil-Mittelwerten, um Enthalpie, Entropie, Wärmekapazitäten und Dichte des Gemischs (und als Folge den Kompressibilitätsfaktor) zu berechnen. Für Gleichgewichtsberechnungen benötigt DWSIM Werte der Fugazitätskoeffizienten bei Temperatur und Druck des Systems. Im CoolProp-Stoffdatenpaket werden die Dampf- und die Flüssigphase als ideal betrachtet.

Weitere Informationen zu CoolProp finden Sie unter <http://www.coolprop.org>.

#### Elektrolyt-NRTL (eNRTL) {#sec:enrtl}

##### Überblick {#überblick-76}

Das Elektrolyt-NRTL-Modell (eNRTL, *Electrolyte Non-Random Two-Liquid*) berechnet Aktivitätskoeffizienten für wässrige Elektrolytlösungen, indem es die Excess-Gibbs-Energie in zwei additive Beiträge aufteilt :


<a id="eq:enrtl_split"></a>

\[
\ln\gamma_{i} = \ln\gamma_{i}^{\mathrm{LR}} + \ln\gamma_{i}^{\mathrm{SR}}\tag{1}
\]


wobei der langreichweitige (LR) Term die elektrostatischen Ion–Ion-Wechselwirkungen über die Pitzer–Debye–Hückel-Gleichung erfasst und der kurzreichweitige (SR) Term die Effekte der lokalen Zusammensetzung über das NRTL-Konzept beschreibt.

##### Langreichweitiger Term: Pitzer–Debye–Hückel

Die Ionenstärke auf Molenbruchbasis ist


\[
I_{x} = \tfrac{1}{2}\sum_{i} x_{i} z_{i}^{2}
\]


wobei $x_{i}$ der Molenbruch und $z_{i}$ die Ladungszahl der Spezies $i$ ist.

Für ein *Ion* $i$ ist der langreichweitige Beitrag 


<a id="eq:pdh_ion"></a>

\[
\ln\gamma_{i}^{\mathrm{PDH}} = -A_{\varphi}\, z_{i}^{2}
    \left[
      \frac{\sqrt{I_{x}}}{1+\rho\sqrt{I_{x}}}
      + \frac{2}{\rho}\ln\!\left(1+\rho\sqrt{I_{x}}\right)
    \right]\tag{2}
\]


wobei $\rho = 14.9$ Å der Parameter des kleinsten Abstands ist (Standardwert).

Für ein *Lösungsmittel* $s$:


\[
\ln\gamma_{s}^{\mathrm{PDH}} =
    \frac{2\,A_{\varphi}\,M_{s}}{\rho^{3}}
    \left[
      1 + \rho\sqrt{I_{x}}
      - \frac{1}{1+\rho\sqrt{I_{x}}}
      - 2\ln\!\left(1+\rho\sqrt{I_{x}}\right)
    \right]
\]


mit $M_{s} = 0.018015$ kg/mol für Wasser.

Der Debye–Hückel-Parameter $A_{\varphi}$ (mol$^{1/2}$ kg$^{-1/2}$) hängt von der Temperatur und den Eigenschaften des Lösungsmittels ab:


\[
A_{\varphi} = \frac{1}{3}
    \left(\frac{2\pi N_{\mathrm{A}}\rho_{s}}{1000}\right)^{\!1/2}
    \left(\frac{e^{2}}{\varepsilon\, k_{\mathrm{B}}\, T}\right)^{\!3/2}
\]


wobei $N_{\mathrm{A}}$ die Avogadro-Konstante, $\rho_{s}$ die Massendichte des Lösungsmittels (kg/m$^{3}$), $e$ die Elementarladung, $\varepsilon$ die Dielektrizitätskonstante und $k_{\mathrm{B}}$ die Boltzmann-Konstante ist.

##### Kurzreichweitiger Term: NRTL der lokalen Zusammensetzung

Der kurzreichweitige Beitrag folgt der Zwei-Flüssigkeiten-Theorie von Renon & Prausnitz , die von Chen & Evans  auf Elektrolyte erweitert wurde. Dabei werden zwei Grundannahmen getroffen: (1) lokale Elektroneutralität um jede Zentralspezies und (2) Abstoßung gleichartiger Ionen (gleich geladene Ionen sind keine unmittelbaren Nachbarn).

Das NRTL-$G$-Matrixelement ist


\[
G_{ij} = \exp\!\left(-\alpha\,\tau_{ij}\right)
\]


wobei $\alpha = 0.2$ (Standardwert für Molekül–Ion-Paare) der Parameter der Nicht-Zufälligkeit und $\tau_{ij}$ der binäre Wechselwirkungsenergieparameter ist.

###### Wasser–Elektrolyt-Parameter

Für ein einzelnes Salz $\ce{C_{\nu+}A_{\nu-}}$, das in Wasser gelöst ist, werden zwei asymmetrische $\tau$-Parameter benötigt: $\tau_{w,ca}$ (Wasser um das Kation–Anion-Paar) und $\tau_{ca,w}$ (Ionenpaar um Wasser). Die Temperaturabhängigkeit wird über die Gibbs–Helmholtz-Form mit drei Parametern von Hossain, Bhattacharia und Chen  ausgedrückt:


<a id="eq:tau_T"></a>

\[
\tau_{ij}(T) = \Delta g_{ij}
                + \Delta h_{ij}\!\left(\frac{1}{T} - \frac{1}{T_\mathrm{ref}}\right)
                + \Delta c_{p,ij}\!\left(\frac{T_\mathrm{ref}-T}{T} + \ln\frac{T}{T_\mathrm{ref}}\right)\tag{3}
\]


mit $T_\mathrm{ref} = 298.15$ K. $\tau_{ij}$, $\Delta g_{ij}$ und $\Delta c_{p,ij}$ sind dimensionslos; $\Delta h_{ij}$ hat die Einheit K. Bei $T = T_\mathrm{ref}$ geht der Ausdruck in $\tau_{ij} = \Delta g_{ij}$ über, sodass die $\Delta g$-Koeffizienten zahlenmäßig mit den $\tau_{w,ca}$- und $\tau_{ca,w}$-Werten bei der Referenztemperatur übereinstimmen.

###### Aktivitätskoeffizient eines Lösungsmittels



\[
\ln\gamma_{m}^{\mathrm{SR}}
  = \sum_{c,a} \left(x_{c} + x_{a}\right)
    \left(
      \frac{x_{m}\,G_{m,c}\,\delta\tau_{m,c}}{D_{c}}
      +\frac{x_{m}\,G_{m,a}\,\delta\tau_{m,a}}{D_{a}}
    \right)
\]


wobei $\delta\tau_{m,c} = \tau_{m,c} - \sum_{j} x_{j} G_{j,c}\tau_{j,c} / D_{c}$, $D_{c} = x_{m} G_{m,c} + x_{a} G_{a,c}$ und analog für das Anion.

###### Aktivitätskoeffizient eines Kations



\[
\ln\gamma_{c}^{\mathrm{SR}}
  = \sum_{m,a} \frac{G_{m,c}}{D}
    \left(\tau_{m,c} - \frac{\sum_{j} x_{j} G_{j,c}\tau_{j,c}}{D}\right),
  \qquad
  D = \sum_{m} x_{m} G_{m,c} + \sum_{a'} x_{a'} G_{a',c}
\]


Der Ausdruck für ein Anion ist symmetrisch, wobei die Rollen von Kationen und Anionen vertauscht sind.

##### Mittlerer ionischer Aktivitätskoeffizient

Der mittlere ionische Aktivitätskoeffizient für das Salz $\mathrm{C}_{\nu_{+}}\mathrm{A}_{\nu_{-}}$ ist


\[
\ln\gamma_{\pm} =
    \frac{\nu_{+}\ln\gamma_{c} + \nu_{-}\ln\gamma_{a}}{\nu_{+} + \nu_{-}}
\]


##### Parameter

| Symbol | Beschreibung | Standardwert |
|:---|:---|:---|
| $\alpha$ | Parameter der Nicht-Zufälligkeit (Molekül–Ion) | 0.2 |
| $\varepsilon$ | Dielektrizitätskonstante des Lösungsmittels | 78.54 |
| $\rho_{s}$ | Massendichte des Lösungsmittels (kg/m$^{3}$) | 997.0 |
| $\rho$ | Pitzer–DH-Parameter des kleinsten Abstands (Å) | 14.9 |
| $\tau_{w,ca}$ | Energieparameter Wasser–Elektrolyt | angepasst |
| $\tau_{ca,w}$ | Energieparameter Elektrolyt–Wasser | angepasst |
| $\Delta g_{ij}$ | Gibbs-Energie-Koeffizient von $\tau_{ij}(T)$ | angepasst |
| $\Delta h_{ij}$ | Enthalpie-Koeffizient von $\tau_{ij}(T)$ (K) | angepasst |
| $\Delta c_{p,ij}$ | Wärmekapazitätskoeffizient von $\tau_{ij}(T)$ | angepasst |
| $T_\mathrm{ref}$ | Referenztemperatur für $\tau_{ij}(T)$ | 298.15 K |

Parameter des eNRTL-Modells

##### Gültigkeitsbereich und Validierung {#sec:enrtl_validity}

| Eigenschaft | Empfohlener Bereich |
|:---|:---|
| Temperatur | 273–473 K (0–200 $^{\circ}$C) für den Basisparametersatz |
| Ionenstärke | 0–6 mol/kg für angepasste Salze; bis zur Sättigung, wenn validiert |
| Druck | 1–500 bar (keine expliziten Druckparameter; verwendet ideales Gas als Dampf) |
| Lösungsmittel | Nur Wasser (Erweiterung auf gemischte Lösungsmittel nicht implementiert) |
| Säure–Base-Gleichgewichte | Werden über im Fließbild definierte Gleichgewichtsreaktionen behandelt |

Empfohlener Betriebsbereich von eNRTL

###### Parameterdatenbank

Die eNRTL-Implementierung von DWSIM wird mit der JSON-Parameterdatei `enrtl_parameters.json` ausgeliefert, die **137 Wasser–Elektrolyt-Paare für $\tau$** enthält: 45 aus der ursprünglichen Anpassung von Chen & Evans  (NaCl, KCl, LiCl, HCl, NaBr, KBr, NaI, NaOH, KOH, NaNO$_3$, KNO$_3$, NH$_4$Cl, Na$_2$SO$_4$, K$_2$SO$_4$, CaCl$_2$, MgCl$_2$, BaCl$_2$, MgSO$_4$, CaSO$_4$, H$_2$SO$_4$, dazu 25 weitere 1–1-, 1–2-, 2–1-, 3–1-Paare) und 92 automatisch angepasste Einträge, die aus den Pitzer-Parametern einzelner Salze von Kim & Frederick  abgeleitet wurden (Übergangsmetallhalogenide, Perchlorate, Nitrate, Sulfate und ausgewählte 1–1-Oxoanionensalze). Die Temperaturabhängigkeit wird mit der Form mit drei Parametern aus Gl. [3](#eq:tau_T) abgebildet, wenn kalorimetrische Messdaten verfügbar sind; andernfalls sind die Koeffizienten $\Delta h$ und $\Delta c_{p}$ standardmäßig null.

###### Anwendungsgebiete

- **Kühlwasser- und Prozesswasserchemie:** verdünnte gemischte Elektrolytlösungen für die Analyse von pH-Wert, Leitfähigkeit und Korrosionsvorläufern.

- **Solebehandlung und geothermische Prozesse:** konzentrierte Na/K/Ca/Mg-Chlorid- und Sulfatströme bis zur Gültigkeitsgrenze von $\sim$<!-- -->6 mol/kg.

- **Sauergasbehandlung mit starken Elektrolyten:** Sauerwasser- und Ammoniak–Carbonat-Systeme, in denen Dissoziationsreaktionen dem Reaktionssatz des Fließbildes hinzugefügt werden.

- **Salzkristallisation:** Fließbilder zur fraktionierten Kristallisation, die mit dem Gleichgewichtslöser gekoppelt sind und Fällungsreaktionen mit $\Delta G^{\circ}$ bereitstellen.

###### Validierung gegen experimentelle $\gamma_{\pm}$-Daten

Für die Salze im Satz `water_electrolyte_pairs` reproduziert die Implementierung die veröffentlichten Korrelationen von Chen–Evans im Rahmen der numerischen Genauigkeit. Für die automatisch angepasste Teilmenge nach Kim–Frederick liegen die Residuen gegenüber den zugrunde liegenden isopiestischen / EMK-Daten von Robinson & Stokes  typischerweise bei $\chi^{2} < 10^{-2}$ über $m = 0.05\,m_{\max}$ bis $0.95\,m_{\max}$ ($m_{\max}$ ist die jeweils dokumentierte Sättigungsmolalität des Salzes), wobei die größten Abweichungen auf den Bereich hoher $m$ bei stark ionengepaarten Systemen beschränkt sind (insbesondere FeCl$_3$, ZnBr$_2$, ZnI$_2$).

###### Pitzer-Rückgriff für nicht parametrierte Paare

Wenn für ein Salz, auf das zur Laufzeit zugegriffen wird, kein Eintrag $\tau$ in `enrtl_parameters.json` existiert, aber ein Pitzer-Parametersatz für einzelne Salze in der Begleitdatei `pitzer_parameters.json` verfügbar ist (siehe Abschnitt [Pitzer-Parameterdatenbank für einzelne Salze (`pitzer_parameters.json`)](#sec:pitzer_database)), gibt das Stoffdatenpaket eine Warnung im Protokoll des Fließbildes aus, die das Paar nennt und die verfügbaren Pitzer-Werte $\beta^{0}$, $\beta^{1}$ und $C^{\varphi}$ angibt. Das unbekannte Paar trägt andernfalls $\tau = 0$ zum kurzreichweitigen Term bei (ideal-residualer Beitrag; dann ist nur der langreichweitige Term nach Pitzer–Debye–Hückel aktiv).

#### Erweitertes UNIQUAC {#sec:exuniquac}

##### Überblick {#überblick-77}

Das Erweiterte UNIQUAC-Modell von Thomsen et al.  berechnet Aktivitätskoeffizienten für Wasser und ionische Spezies in wässrigen Elektrolyt­lösungen. Es ergänzt den üblichen UNIQUAC-Ausdruck  um einen erweiterten elektrostatischen Term nach Debye–Hückel:


<a id="eq:uniquac_split"></a>

\[
\ln\gamma_{i} =
    \ln\gamma_{i}^{\mathrm{comb}}
    + \ln\gamma_{i}^{\mathrm{res}}
    + \ln\gamma_{i}^{\mathrm{DH}}\tag{4}
\]


##### Kombinatorischer Term

Der kombinatorische (entropische) Term hat die übliche UNIQUAC-Form:


\[
\ln\gamma_{i}^{\mathrm{comb}}
  = \ln\frac{\Phi_{i}}{x_{i}}
    + 1 - \frac{\Phi_{i}}{x_{i}}
    - \frac{Z}{2}\,q_{i}
      \left[\ln\frac{\Theta_{i}}{\Phi_{i}} + 1 - \frac{\Theta_{i}}{\Phi_{i}}\right]
\]


wobei $Z = 10$ die Gitter-Koordinationszahl ist,


\[
\Phi_{i} = \frac{r_{i}\,x_{i}}{\displaystyle\sum_{j} r_{j}\,x_{j}},
  \qquad
  \Theta_{i} = \frac{q_{i}\,x_{i}}{\displaystyle\sum_{j} q_{j}\,x_{j}}
\]


und $r_{i}$ und $q_{i}$ die UNIQUAC-Parameter für Volumen bzw. Oberfläche sind.

###### Korrektur für unendliche Verdünnung bei Ionen

Für Ionen gilt die unsymmetrische Referenzkonvention (McInnes). Der kombinatorische Term bei unendlicher Verdünnung wird bei $x_{\mathrm{w}} = 1$ ausgewertet:


\[
\ln\gamma_{i}^{\mathrm{comb},\infty}
  = \ln\frac{r_{i}}{r_{\mathrm{w}}}
    + 1 - \frac{r_{i}}{r_{\mathrm{w}}}
    - \frac{Z}{2}\,q_{i}
      \left[
        \ln\frac{q_{i}/q_{\mathrm{w}}}{r_{i}/r_{\mathrm{w}}}
        + 1 - \frac{q_{i}/q_{\mathrm{w}}}{r_{i}/r_{\mathrm{w}}}
      \right]
\]


##### Residualer Term

Der residuale (enthalpische) Term ist


\[
\ln\gamma_{i}^{\mathrm{res}} = q_{i}
    \left[
      1 - \ln\!\left(\sum_{j}\Theta_{j}\,\psi_{ji}\right)
        - \sum_{j}\frac{\Theta_{j}\,\psi_{ij}}{\sum_{k}\Theta_{k}\,\psi_{kj}}
    \right]
\]


wobei der UNIQUAC-Segmentwechselwirkungsparameter


\[
\psi_{ji}(T) = \exp\!\left(-\frac{u_{ji}(T) - u_{ii}(T)}{T}\right)
\]


mit einer linearen Temperaturabhängigkeit der Wechselwirkungsenergien lautet:


<a id="eq:uT"></a>

\[
u_{ij}(T) = u_{ij}^{0} + u_{ij}^{T}\,(T - 298.15)\tag{5}
\]


Dieselbe Korrektur für unendliche Verdünnung wird auf Ionen angewendet: $\ln\gamma_{i}^{\mathrm{res},*} =
 \ln\gamma_{i}^{\mathrm{res}} - \ln\gamma_{i}^{\mathrm{res},\infty}$.

##### Elektrostatischer Term nach Debye–Hückel

Nach der erweiterten Formulierung von Debye–Hückel von Sander et al.  lautet der elektrostatische Beitrag:

Für ein *Ion* $i$:


<a id="eq:dh_ion"></a>

\[
\ln\gamma_{i}^{\mathrm{DH}}
  = -\frac{A(T)\,z_{i}^{2}\,\sqrt{I_{x}}}{1 + b\sqrt{I_{x}}}\tag{6}
\]


Für *Wasser*:


<a id="eq:dh_water"></a>

\[
\ln\gamma_{\mathrm{w}}^{\mathrm{DH}}
  = \frac{2\,A(T)\,M_{\mathrm{w}}}{b^{3}}
    \left[
      1 + b\sqrt{I_{x}}
      - \frac{1}{1+b\sqrt{I_{x}}}
      - 2\ln\!\left(1+b\sqrt{I_{x}}\right)
    \right]\tag{7}
\]


wobei $b = 1.5$ (kg/mol)$^{1/2}$ und $M_{\mathrm{w}} = 0.018015$ kg/mol.

Der Debye–Hückel-Parameter $A(T)$ ergibt sich aus der Polynomanpassung, die von 240 K bis 540 K gültig ist :


<a id="eq:A_T"></a>

\[
A(T) = 1.131 + 1.335\times10^{-3}(T-273.15) + 1.164\times10^{-5}(T-273.15)^{2}\tag{8}
\]


Die Ionenstärke auf Molenbruchbasis ist


\[
I_{x} = \tfrac{1}{2}\sum_{i} x_{i}\,z_{i}^{2}
\]


##### Referenzkonvention für Ionen

Für ionische Spezies verwendet der gesamte Aktivitätskoeffizient die unsymmetrische Normierung (unendliche Verdünnung):


\[
\ln\gamma_{i}^{*} =
    \bigl(\ln\gamma_{i}^{\mathrm{comb}} - \ln\gamma_{i}^{\mathrm{comb},\infty}\bigr)
    + \bigl(\ln\gamma_{i}^{\mathrm{res}} - \ln\gamma_{i}^{\mathrm{res},\infty}\bigr)
    + \ln\gamma_{i}^{\mathrm{DH}}
\]


Wasser verwendet die symmetrische Konvention (Raoult): $\ln\gamma_{\mathrm{w}} =
 \ln\gamma_{\mathrm{w}}^{\mathrm{comb}}
 + \ln\gamma_{\mathrm{w}}^{\mathrm{res}}
 + \ln\gamma_{\mathrm{w}}^{\mathrm{DH}}$.

##### Parameter

| Symbol | Beschreibung | Standardwert / Quelle |
|:---|:---|:---|
| $Z$ | Koordinationszahl | 10 |
| $r_{i}$ | UNIQUAC-Volumenparameter | Thomsen (1997) |
| $q_{i}$ | UNIQUAC-Oberflächenparameter | Thomsen (1997) |
| $u_{ij}^{0}$ | Basis-Wechselwirkungsenergie (K) | angepasst |
| $u_{ij}^{T}$ | Temperaturkoeffizient von $u_{ij}$ | angepasst |
| $b$ | Debye–Hückel-Parameter $b$ (kg/mol)$^{1/2}$ | 1.5 |
| $A_{0},A_{1},A_{2}$ | Polynomkoeffizienten von $A(T)$ | Gl. [8](#eq:A_T) |

Parameter des Erweiterten UNIQUAC-Modells

##### Gültigkeitsbereich und Validierung {#sec:exuniquac_validity}

| Eigenschaft | Empfohlener Bereich |
|:---|:---|
| Temperatur | 273–473 K (0–200 $^{\circ}$C) für den Basissatz von Thomsen 1997 |
|  | bis 523 K (250 $^{\circ}$C) für Systeme, die García 2005–2006 abdeckt |
| Ionenstärke | 0–6 mol/kg für den Basissatz mit 12 Ionen |
|  | 0–3 mol/kg für Übergangsmetalle (wenn aus Hashemi 2017 ergänzt) |
| Druck | 1–1000 bar (druckabhängige $K_{sp}$ nach García 2006 Tabelle 5) |
| Lösungsmittel | Wasser + Methanol + Ethanol + 1-/2-Propanol + 1-/2-Butanol |
|  | \+ i-/t-Butanol + MEA + MDEA |

Empfohlener Betriebsbereich von Erweitertes UNIQUAC

###### Umfang der Parameterdatenbank

Die mitgelieferte JSON-Parameterdatei `ExtendedUNIQUAC_Parameters.json` enthält:

- **31 Spezies mit vollständigen Werten $r,q$:** den Basissatz mit 12 Ionen nach Thomsen 1997 (H$_2$O, H$^{+}$, Na$^{+}$, K$^{+}$, NH$_4^{+}$, Cl$^{-}$, SO$_4^{2-}$, HSO$_4^{-}$, NO$_3^{-}$, OH$^{-}$, CO$_3^{2-}$, HCO$_3^{-}$, S$_2$O$_8^{2-}$); die Erweiterung um Erdalkalimetalle Ca$^{2+}$, Ba$^{2+}$, Sr$^{2+}$, Mg$^{2+}$ (García 2005, 2006); Cs$^{+}$ (Pereda 2000); die sieben Alkohole Methanol, Ethanol, 1-/2-Propanol, 1-/2-/i-/t-Butanol (Thomsen 2004B ); CO$_2$(aq) und H$_2$NCOO$^{-}$ (Faramarzi 2009 ); und die fünf Alkanolaminspezies MEA, MEAH$^{+}$, MEA-Carbamat, MDEA, MDEAH$^{+}$.

- **$\sim$<!-- -->120 binäre Wechselwirkungsparameter** ($u_{ij}^{0},
          u_{ij}^{T}$): Kation–Anion-, Kation–Neutral-, Anion–Neutral-, Ion–Lösungsmittel- und Selbstwechselwirkungsterme, die die Spezieskombinationen abdecken, die in den Quellpublikationen tatsächlich angepasst wurden.

- **Druckabhängigkeitsparameter** ($\alpha$, $\beta$ in $\ln K_{sp}(P)/K_{sp}(P_{0}) = \alpha\,(P{-}P_{0}) +
          \beta\,(P{-}P_{0})^{2}$) für BaSO$_4$, SrSO$_4$, CaSO$_4$, CaSO$_4{\cdot}2$H$_2$O, NaCl und CaCO$_3$ aus García 2006 Tabelle 5.

- **Thermodynamische Daten des Standardzustands** ($\Delta G_{f}^{\circ}$, $\Delta H_{f}^{\circ}$, $C_{p}^{\circ}(T)$) für jede Spezies, konsistent mit den ursprünglichen NBS-Tabellen von Wagman .

###### Anwendungsgebiete

- **Vorhersage von Ablagerungen in der Geothermie:** Sättigungsindizes von CaSO$_4$, BaSO$_4$, SrSO$_4$, CaCO$_3$, MgCO$_3$ in geförderten Wässern bei den $T,P$ des Feldes (García 2005, 2006).

- **Industrielle Kristallisation:** fraktionierte Kristallisation von Na$_2$SO$_4{\cdot}10$H$_2$O, K$_2$SO$_4$, NaHCO$_3$ und anderen Hydraten nach Thomsen 1997 mit rigoroser Fest–Flüssig–Dampf-Gleichgewichtsrechnung.

- **Salzprozesse mit gemischten Lösungsmitteln:** Systeme aus Methanol-, Ethanol- und Butanol-Wasser-Salz für die Verdrängungskristallisation durch Lösungsmittel (Iliuta 2000 , Thomsen 2004B ).

- **CO$_2$-Abscheidung nach der Verbrennung:** Modellierung von Absorber und Stripper mit wässrigem MEA und MDEA mit expliziter Speziation des MEA-Carbamats (Faramarzi 2009 ).

- **Sauergasbehandlung in gemischten Aminen:** MEA–MDEA-Mischungen für die selektive Entfernung von H$_2$S/CO$_2$.

###### Kreuzvalidierung gegen Primärquellen

Der mitgelieferte Parametersatz wurde Zeile für Zeile mit den Originalpublikationen abgeglichen: Die Werte $r,q$ für den Basissatz mit 12 Ionen stimmen mit Tabelle 1 der Dissertation von Thomsen 1997 wörtlich überein (z. B. $r_{\mathrm{Na^{+}}} = 1.4034$, $q_{\mathrm{Cl^{-}}} = 10.197$); die Werte $u_{ij}^{0}$ reproduzieren die Tabellen 2 und 3 der Dissertation in allen angegebenen Dezimalstellen (z. B. $u^{0}(\mathrm{H_2O,Na^{+}}) = 733.286$, $u^{0}(\mathrm{Na^{+},Cl^{-}}) = 1443.23$); die Erweiterungen für Alkohole und Alkanolamine stimmen im Rahmen der Rundung mit Thomsen 2004B und Faramarzi 2009 überein.

###### Hinweis zur Konvention: Übergangsmetalle

Für Fe$^{2+/3+}$, Cu$^{2+}$, Zn$^{2+}$, Ni$^{2+}$, Co$^{2+}$, Mn$^{2+}$, Cd$^{2+}$, Pb$^{2+}$, Ag$^{+}$, Al$^{3+}$, Cr$^{3+}$ und ähnliche Schwermetallkationen enthält die JSON-Datei **keine** Parameter nach der Konvention von Thomsen (die einzigen veröffentlichten Anpassungen des Erweiterten UNIQUAC für diese Spezies stehen in Hashemi 2017 , die eine nicht standardmäßige H$^{+}$-Konvention verwendet, die mit dem Rest des Parametersatzes unvereinbar ist). Zur Laufzeit werden fehlende Werte $u_{ij}$ auf null gesetzt, sodass Übergangsmetalle nur über den langreichweitigen Term nach Pitzer–Debye–Hückel und den kombinatorischen Rückgriff $r{=}q{=}1$ beitragen. Verwenden Sie für diese Ionen stattdessen das eNRTL-Modell, in dem die aus Pitzer abgeleiteten Werte $\tau$ verfügbar sind.

#### Saures Wasser (Edwards-Modell) {#sec:sourwater}

##### Überblick {#überblick-78}

Das Modell Saures Wasser (*Sour Water*) beruht auf dem fugazitätsbasierten VLE-Ansatz von Edwards, Maurer, Newman und Prausnitz . Es zielt auf wässrige Systeme, die $\ce{H2S}$, $\ce{NH3}$, $\ce{CO2}$ und $\ce{HCN}$ in Wasser gelöst enthalten. Die Aktivitätskoeffizienten der gelösten molekularen Spezies werden mit einem vereinfachten Margules–Pitzer-Ausdruck berechnet. Das Stoffdatenpaket findet die fünf Komponenten über ihren Namen (`Water`, `Hydrogen sulfide`, `Ammonia`, `Carbon dioxide`, `Hydrogen cyanide`); ein Strom kann eine beliebige Teilmenge davon in beliebiger Reihenfolge zusammen mit anderen Komponenten enthalten.

##### Dampf–Flüssig-Gleichgewicht

Die VLE-Beziehung für jede flüchtige molekulare Spezies lautet


<a id="eq:sw_vle"></a>

\[
p_{i} = H_{i}(T)\,c_{i}\,\gamma_{i}\tag{9}
\]


wobei $H_{i}(T)$ die Henry-Konstante (Pa$\cdot$m$^{3}$/mol), $c_{i}$ (mol/m$^{3}$) die Konzentration der molekularen (nicht dissoziierten) Form der Spezies und $\gamma_{i}$ der Aktivitätskoeffizient ist. Die Gesamtkonzentration wird aus den Molenbrüchen der Flüssigkeit als $55\,500\,x_{i}/x_{w}$ mol/m$^{3}$ (verdünnte Lösung) bestimmt, und die molekulare Form ist der Anteil $\alpha_{0}$ davon, den das nachfolgende Speziationsmodell liefert. Wasser folgt seinem Dampfdruck.

##### Aktivitätskoeffizienten

Nach Edwards et al.  hängt der Aktivitätskoeffizient jeder gelösten molekularen Spezies über einen vereinfachten Pitzer-Ausdruck von der Ionenstärke ab:


<a id="eq:beta_I"></a>

\[
\ln\gamma_{i} = \beta_{i}\,I\tag{10}
\]


wobei $I$ (mol/kg) die Ionenstärke und $\beta_{i}$ ein empirischer Wechselwirkungsparameter Molekül–Ion ist. Werte von Edwards et al.  sind in Tabelle [1](#tab:beta) aufgeführt.



<a id="tab:beta"></a>



| Spezies      | $\beta_{i}$ |
|:-------------|:-------------:|
| $\ce{H2S}$ |  $-0.324$   |
| $\ce{NH3}$ |  $-0.190$   |
| $\ce{CO2}$ |  $-0.292$   |
| $\ce{HCN}$ |  $-0.160$   |

Tabelle 1: Wechselwirkungsparameter Molekül–Ion $\beta_{i}$ (kg/mol)



##### Ionenstärke

Die Ionenstärke in der flüssigen Phase ist


<a id="eq:ionic_strength"></a>

\[
I = \tfrac{1}{2}\sum_{i} c_{i}\,z_{i}^{2}\tag{11}
\]


wobei die Summe über alle ionischen Spezies läuft. Für das System Saures Wasser ($\ce{HS-}$, $\ce{S^{2-}}$, $\ce{NH4+}$, $\ce{HCO3-}$, $\ce{CO3^{2-}}$, $\ce{CN-}$, $\ce{H+}$, $\ce{OH-}$):


\[
I = \tfrac{1}{2}\!\left(
      c_{\ce{HS-}}
    + 4\,c_{\ce{S^{2-}}}
    + c_{\ce{NH4+}}
    + c_{\ce{HCO3-}}
    + 4\,c_{\ce{CO3^{2-}}}
    + c_{\ce{CN-}}
    + c_{\ce{H+}}
    + c_{\ce{OH-}}
  \right)
\]


##### Speziationsmodell

Die Ionenkonzentrationen werden aus den Gesamtkonzentrationen der gelösten Gase und dem pH-Wert der Lösung über Dissoziationsanteile berechnet. Mit $h = 10^{-\mathrm{pH}}$ mol/L:

###### System $\ce{H2S}$:



\[
\alpha_{0}^{\ce{H2S}} = \frac{1}{D_{\ce{H2S}}},
  \quad
  \alpha_{1}^{\ce{H2S}} = \frac{K_{a1}/h}{D_{\ce{H2S}}},
  \quad
  \alpha_{2}^{\ce{H2S}} = \frac{K_{a1}\,K_{a2}/h^{2}}{D_{\ce{H2S}}}
\]


mit $D_{\ce{H2S}} = 1 + K_{a1}/h + K_{a1}\,K_{a2}/h^{2}$. Analoge Ausdrücke gelten für die Systeme $\ce{CO2}$ und $\ce{HCN}$.

###### System $\ce{NH3}$:



\[
\alpha_{\ce{NH3}} = \frac{1}{1 + h/K_{a}^{\ce{NH4+}}},
  \qquad
  \alpha_{\ce{NH4+}} = \frac{h/K_{a}^{\ce{NH4+}}}{1 + h/K_{a}^{\ce{NH4+}}}
\]


##### Temperaturabhängigkeit der Gleichgewichtskonstanten

Alle Gleichgewichtskonstanten werden über die van’t-Hoff-Gleichung auf die Temperatur korrigiert:


\[
K(T) = K_{25}\exp\!\left[
    -\frac{\Delta H_{\mathrm{rxn}}}{R}
    \left(\frac{1}{T} - \frac{1}{298.15}\right)
  \right]
\]


Tabelle [2](#tab:sw_keq) listet die Referenzkonstanten aus Edwards et al.  sowie die Reaktionsenthalpien mit ihren Quellen auf.



<a id="tab:sw_keq"></a>



| Reaktion | $K_{25}$ | $\Delta H_{\mathrm{rxn}}$ (J/mol) | Quelle von $\Delta H_{\mathrm{rxn}}$ |
|:---|:---|:---|:---|
| $\ce{H2S <=> H+ + HS-}$ | $1.02\times10^{-7}$ | $+22{,}100$ |  |
| $\ce{HS- <=> H+ + S^{2-}}$ | $1.30\times10^{-14}$ | $+50{,}600$ |  |
| $\ce{NH3 + H2O <=> NH4+ + OH-}$ | $1.80\times10^{-5}$ | $+3{,}860$ |  |
| $\ce{CO2 + H2O <=> H+ + HCO3-}$ | $4.30\times10^{-7}$ | $+9{,}150$ |  |
| $\ce{HCO3- <=> H+ + CO3^{2-}}$ | $4.70\times10^{-11}$ | $+14{,}900$ |  |
| $\ce{HCN <=> H+ + CN-}$ | $6.20\times10^{-10}$ | $+43{,}500$ |  |
| $\ce{H2O <=> H+ + OH-}$ | $1.01\times10^{-14}$ | $+55{,}800$ |  |

Tabelle 2: Gleichgewichtskonstanten und Reaktionsenthalpien bei 25 °C



Die Enthalpie von $\ce{NH3}$ ist $\Delta H(K_{w}) - \Delta H(\ce{NH4+ <=> NH3 + H+})
= 55.81 - 51.95$ kJ/mol: $K_{b}$ wächst zwischen 25 und 100 °C um etwa den Faktor 1.2.

Die Henry-Konstanten folgen $H_{i}(T) = H_{i,25}\exp\!\left[-C_{H,i}\left(1/T - 1/298.15\right)\right]$, mit den Werten aus Tabelle [3](#tab:sw_henry). $H_{25}$ von $\ce{H2S}$ und $\ce{CO2}$ ergibt sich aus ihren Löslichkeiten bei 25 °C und 1 atm (0.10 bzw. 0.034 mol/L).



<a id="tab:sw_henry"></a>



| Spezies | $H_{25}$ (Pa$\cdot$m$^{3}$/mol) | $C_{H}$ (K) | Quelle |
|:---|:---|:---|:---|
| $\ce{H2S}$ | $1013$ | 2100 | Löslichkeit; $C_{H}$ |
| $\ce{NH3}$ | $1.76$ | 4100 | ; $C_{H}$ |
| $\ce{CO2}$ | $2980$ | 2400 | Löslichkeit; $C_{H}$ |
| $\ce{HCN}$ | $8.4$ | 5000 | ; $C_{H}$ |

Tabelle 3: Henry-Konstanten bei 25 °C für das Modell Saures Wasser



##### Flash-Berechnungen

Die $K$-Werte hängen über die Speziation von der Zusammensetzung der Flüssigkeit ab, sodass die Flash-Routinen des Pakets diese Abhängigkeit berücksichtigen:

- **PT-Flash:** sukzessive Substitution mit den $K$-Werten und der Rachford–Rice-Gleichung. Die Einphasentests verwenden die Flüssigkeit, mit der jede Phase im Gleichgewicht stünde: beim Siedepunkt den Zulauf selbst, beim Taupunkt die beginnende Flüssigkeit $z/K$.

- **Siede- und Taupunkte:** Nullstellen von $\sum_{i} z_{i}K_{i}(\boldsymbol{z}) = 1$ und $\sum_{i} z_{i}/K_{i}(\boldsymbol{x}_{\mathrm{dew}}) = 1$, wobei die beginnende Flüssigkeit $\boldsymbol{x}_{\mathrm{dew}}$ durch sukzessive Substitution gefunden wird. Beide Summen sind monoton in $T$ und in $\ln P$; jede Nullstelle wird vom Startwert aus eingeschlossen und durch Intervallhalbierung bestimmt.

- **PV- und TV-Flash:** Für einen Dampfanteil zwischen 0 und 1 wird die Temperatur (oder der Druck) zwischen dem Siede- und dem Taupunkt am Dampfanteil von PT-Flashes durch Intervallhalbierung bestimmt.

Für einen Stripperzulauf mit 0.6 mol/kg $\ce{NH3}$ und 0.45 mol/kg $\ce{H2S}$ beträgt der Siededruck bei 40 °C 0.22 bar und die Siedetemperatur bei 1 atm 72 °C.

#### Konvention für die Fugazität der Dampfphase {#sec:vapor_fugacity_mode}

Jedes Elektrolyt-Stoffdatenpaket erbt die Einstellung `VaporPhaseFugacityCalculationMode` von der Basisklasse `PropertyPackage` des DWSIM-Kerns. Es stehen zwei Modi zur Verfügung:

| Modus | $\varphi_{i}^{V}(T,P,\boldsymbol{y})$ | Empfohlener Druckbereich |
|:---|:---|:---|
| `Ideal` (Standard) | $1$ für Nicht-Ionen, $10^{10}$ für Ionen/Salze | $\lesssim 10$ bar |
| `PengRobinson` | ausgewertet über die Zustandsgleichung `ThermoPlugs.PR` | bis $\sim$<!-- -->200 bar |

Auswahl des Fugazitätskoeffizienten der Dampfphase

##### Verhalten der Modi je Paket

| Stoffdatenpaket | Verhalten der Dampffugazität |
|:---|:---|
| Elektrolyt-NRTL | Schaltet über die Hilfsroutine zwischen Ideal und PR um |
| Extended UNIQUAC | Schaltet über die Hilfsroutine zwischen Ideal und PR um |
| Saures Wasser (Edwards) | Schaltet über die Hilfsroutine zwischen Ideal und PR um |
| H$_2$O–HCl (Pitzer) | Schaltet über die Hilfsroutine zwischen Ideal und PR um |
|  | \+ Poynting-Korrektur für $p_{\mathrm{HCl}}$ unabhängig vom Modus |
| Glykol (TEG/MEG/DEG) | Erbt die Weiterleitung von `ActivityCoefficientPropertyPackage` (standardmäßig PR) |
| CO$_2$ Capture | Peng–Robinson-Zustandsgleichung (immer reales Gas) |
| CO$_2$ Storage | Peng–Robinson-Zustandsgleichung mit $k_{ij}(\ce{CO2}\text{--}\ce{H2O}) = 0.193$ (immer reales Gas) |

Wie jedes Elektrolyt-Stoffdatenpaket den Modus der Dampffugazität berücksichtigt

###### Wann umzuschalten ist

Der Standardmodus `Ideal` eignet sich für die weitaus meisten Elektrolytanwendungen, in denen die Dampfphase Wasserdampf und Spuren gelöster Sauergase ($\ce{CO2}$, $\ce{H2S}$, $\ce{HCl}$, $\ce{NH3}$) bei einem Gesamtdruck nahe dem Atmosphärendruck enthält. Das Umschalten auf `PengRobinson` wird empfohlen, wenn:

- der Gesamtdruck $\sim$<!-- -->30 bar übersteigt (Sauergasbehandlung, geothermische Bohrlochchemie, Injektion in große Wassertiefen).

- der Dampf einen erheblichen Molenbruch an CO$_2$, N$_2$, Methan oder anderen Gasen enthält, deren Abweichung von der Idealität nicht vernachlässigbar ist.

- die Kreuzvalidierung mit Prozessmessungen bei hohem Druck zeigt, dass die Annahme eines idealen Gases die Verteilung der Sauergase auf die Gasphase um mehr als $\sim$<!-- -->5 % unterschätzt.

Die Einstellung ist in der Standardregisterkarte der Einstellungen des Stoffdatenpakets verfügbar (der plattformübergreifende Editor verwendet `EditPP.PopulateCrossPlatformEditor`); sie wird über die geerbte Methode `SaveData` unter dem Element `<VaporPhaseFugacityCalculationMode>` in der XML-Datei des Fließbildes gespeichert.

###### Hinweis zur Implementierung

Die gemeinsame Hilfsroutine `DWSIM.Extensions.PropertyPackages.Electrolytes.PropertyPackages.VaporFugacityHelper.Calculate` kapselt die Weiterleitung: Wenn der Modus `Ideal` ist, gibt sie $\varphi = 1$ zurück; wenn der Modus `PengRobinson` ist, erzeugt sie `DWSIM.Thermodynamics.PropertyPackages.ThermoPlugs.PR` und ruft deren Routine `CalcLnFug` mit den Feldern $T_{c}$, $P_{c}$, $\omega$ und $k_{ij}$ des Stoffdatenpakets auf. Ionen und Salze erhalten unabhängig vom Modus immer einen Platzhalterwert $10^{10}$, was ausreicht, um sie in jedem üblichen Flash-Algorithmus aus der Dampfphase auszuschließen.

#### Excess-Enthalpie und Wärmekapazität {#sec:gE_deriv}

Alle drei Aktivitätskoeffizientenmodelle (eNRTL, Extended UNIQUAC und das Edwards-Modell) implementieren eine gemeinsame Schnittstelle und liefern abgeleitete Excess-Eigenschaften über numerische Differentiation.

Die molare Excess-Enthalpie ergibt sich aus der Gibbs–Helmholtz-Gleichung:


\[
H^{\mathrm{E}} = -RT^{2} \sum_{i} x_{i}\,\frac{\partial\ln\gamma_{i}}{\partial T}
  \approx -RT^{2} \sum_{i} x_{i}\,
    \frac{\gamma_{i}(T+\varepsilon) - \gamma_{i}(T)}{\varepsilon}
\]


und die molare Excess-Wärmekapazität durch eine zweite numerische Differentiation:


\[
C_{p}^{\mathrm{E}} = \frac{\partial H^{\mathrm{E}}}{\partial T}
  \approx \frac{H^{\mathrm{E}}(T+\varepsilon) - H^{\mathrm{E}}(T)}{\varepsilon}
\]


mit $\varepsilon = 0.001$ K in beiden Fällen.

#### Transporteigenschaften der wässrigen Phase {#sec:transport}

Gelöste Ionen verändern die Transporteigenschaften des wässrigen Lösungsmittels. Die folgenden ionenadditiven Korrelationen werden als multiplikative Korrekturfaktoren auf die Viskosität und die Wärmeleitfähigkeit des ionenfreien Lösungsmittels angewendet: Die zugrunde liegenden Mischungsregeln (`AUX_LIQVISCm` und `AUX_CONDTL`) werden über die Komponenten ausgewertet, die weder Ionen noch Salze sind (Wasser und die molekularen gelösten Stoffe), wobei ihre Anteile neu normiert werden. Eine Flüssigkeit ohne Ionen behält die Werte der Mischungsregeln.

##### Viskosität: Jones–Dole-Gleichung {#sec:jones_dole}

Die Jones–Dole-Gleichung  setzt mit der Erweiterung von Kaminsky  die Viskosität einer Elektrolytlösung zum Wert $\eta_{0}$ des reinen Lösungsmittels ins Verhältnis:


<a id="eq:jones_dole"></a>

\[
\frac{\eta}{\eta_{0}}
  = 1
    + A\sqrt{I}
    + \sum_{i} B_{i}(T)\,c_{i}
    + D\,c^{2}\tag{12}
\]


wobei $I$ (mol/L) die Ionenstärke, $c_{i}$ (mol/L) die molare Konzentration des Ions $i$, $c = \tfrac{1}{2}\sum_{i} c_{i}$ die Elektrolytkonzentration (die Salzkonzentration eines 1:1-Elektrolyten), $A$ der elektrostatische Koeffizient nach Falkenhagen, $B_{i}$ der ionenspezifische *B-Koeffizient* nach Jones–Dole und $D$ der empirische quadratische Koeffizient nach Kaminsky ist. Für 1 mol/kg NaCl bei 25 °C liefert das Paket 0.979 mPa$\cdot$s, gegenüber gemessenen 0.974 mPa$\cdot$s.

###### Koeffizient nach Falkenhagen

Es wird ein näherungsweiser temperaturabhängiger Ausdruck verwendet: $A \approx 0.005\sqrt{298.15/T}$. Für typische 1:1-Elektrolyte bei 25 °C trägt der Term $A\sqrt{I}$ weniger als 0.5% bei und ist nur bei sehr niedrigen Konzentrationen von Bedeutung .

###### Koeffizient nach Kaminsky

Für alle Elektrolyte wird ein globaler Mittelwert $D = 0.007$ L$^{2}$/mol$^{2}$ verwendet. Dieser quadratische Term wird oberhalb von $\sim\!1$ mol/L Elektrolyt relevant.

###### B-Koeffizienten

Der $B$-Koeffizient nach Jones–Dole ist ionenspezifisch und gibt an, ob das Ion ein *Strukturbildner* ($B > 0$, erhöht die Viskosität) oder *Strukturbrecher* ($B < 0$, senkt die Viskosität) in Bezug auf das Wasserstoffbrückennetz des Wassers ist. $B$ hat eine schwache lineare Temperaturabhängigkeit :


\[
B_{i}(T) = B_{i}^{25} + \frac{dB_{i}}{dT}\,(T - 298.15)
\]


Repräsentative Werte von Marcus  und Jenkins & Marcus  sind in Tabelle [4](#tab:jones_dole_B) aufgeführt.



<a id="tab:jones_dole_B"></a>



| Kation           | $B^{25}$ | Anion             | $B^{25}$ |
|:-----------------|-----------:|:------------------|-----------:|
| $\ce{H+}$      |  $0.068$ | $\ce{Cl-}$      | $-0.007$ |
| $\ce{Li+}$     |  $0.150$ | $\ce{OH-}$      |  $0.112$ |
| $\ce{Na+}$     |  $0.086$ | $\ce{F-}$       |  $0.107$ |
| $\ce{K+}$      | $-0.007$ | $\ce{Br-}$      | $-0.032$ |
| $\ce{NH4+}$    | $-0.007$ | $\ce{I-}$       | $-0.068$ |
| $\ce{Ca^{2+}}$ |  $0.285$ | $\ce{HCO3-}$    |  $0.032$ |
| $\ce{Mg^{2+}}$ |  $0.385$ | $\ce{CO3^{2-}}$ |  $0.294$ |
| $\ce{Ba^{2+}}$ |  $0.220$ | $\ce{SO4^{2-}}$ |  $0.208$ |
| $\ce{Fe^{2+}}$ |  $0.428$ | $\ce{HS-}$      |  $0.030$ |
| $\ce{Al^{3+}}$ |  $0.744$ | $\ce{NO3-}$     | $-0.046$ |
| $\ce{Fe^{3+}}$ |  $0.690$ | $\ce{CN-}$      |  $0.030$ |

Tabelle 4: Jones–Dole-$B$-Koeffizienten bei 25 °C (L/mol)



###### Implementierung

Bei den Stoffdatenpaketen eNRTL und Extended UNIQUAC, die ionische Spezies explizit im Stoffstrom führen, wird der Korrekturfaktor direkt aus der Phasenzusammensetzung berechnet. Beim Paket Saures Wasser (*Sour Water*), das die Speziation in modifizierten $K$-Werten enthält, werden die Ionenkonzentrationen zuerst mit seinem Speziationsmodell bestimmt (Abschnitt [Saures Wasser (Edwards-Modell)](#sec:sourwater)) und dann in Gl. [12](#eq:jones_dole) eingesetzt.

Die Korrektur wird auf den Bereich $[0.5,\;5.0]$ begrenzt, um eine Extrapolation über den gültigen Konzentrationsbereich der Korrelation hinaus zu vermeiden.

##### Wärmeleitfähigkeit: Riedel-Gleichung {#sec:riedel}

Die Riedel-Gleichung  liefert eine analoge ionenadditive Korrektur der Wärmeleitfähigkeit wässriger Elektrolytlösungen:


<a id="eq:riedel"></a>

\[
\frac{\lambda}{\lambda_{0}}
  = 1 - \sum_{i} \alpha_{i}\,c_{i}\tag{13}
\]


wobei $\lambda_{0}$ die Wärmeleitfähigkeit des ionenfreien Lösungsmittels und $\alpha_{i}$ (L/mol) der ionenspezifische Koeffizient der Abnahme der Wärmeleitfähigkeit ist. Für 1 mol/kg NaCl bei 25 °C liefert das Paket 0.604 W/(m$\cdot$K).

Die meisten Ionen *senken* die Wärmeleitfähigkeit ($\alpha > 0$), indem sie das Wasserstoffbrückennetz stören, das Wasser zu einem ungewöhnlich guten Wärmeleiter macht. Bemerkenswerte Ausnahmen sind $\ce{H+}$ und $\ce{OH-}$ ($\alpha < 0$), die $\lambda$ über den Grotthuss-Mechanismus des Protonensprungs *erhöhen* .

Repräsentative Werte $\alpha$, die aus Horvath  zusammengestellt wurden, sind in Tabelle [5](#tab:riedel_alpha) aufgeführt.



<a id="tab:riedel_alpha"></a>



| Kation           | $\alpha$ | Anion             | $\alpha$ |
|:-----------------|-----------:|:------------------|-----------:|
| $\ce{H+}$      | $-0.030$ | $\ce{Cl-}$      | $0.0053$ |
| $\ce{Li+}$     |  $0.023$ | $\ce{OH-}$      | $-0.016$ |
| $\ce{Na+}$     | $0.0044$ | $\ce{F-}$       | $-0.002$ |
| $\ce{K+}$      | $-0.010$ | $\ce{Br-}$      |  $0.019$ |
| $\ce{NH4+}$    | $-0.007$ | $\ce{I-}$       |  $0.035$ |
| $\ce{Ca^{2+}}$ | $0.0045$ | $\ce{HCO3-}$    |  $0.010$ |
| $\ce{Mg^{2+}}$ |  $0.003$ | $\ce{CO3^{2-}}$ |  $0.005$ |
| $\ce{Ba^{2+}}$ |  $0.013$ | $\ce{SO4^{2-}}$ | $-0.003$ |
| $\ce{Fe^{2+}}$ |  $0.009$ | $\ce{HS-}$      |  $0.008$ |
| $\ce{Al^{3+}}$ |  $0.012$ | $\ce{NO3-}$     |  $0.011$ |

Tabelle 5: Riedel-$\alpha$-Koeffizienten bei 25 °C (L/mol)



Die Implementierung folgt derselben Strategie mit zwei Pfaden wie die Viskositätskorrektur. Das Ergebnis wird auf $[0.5,\;1.5]$ begrenzt (ein engerer Bereich als bei der Viskosität, da der Effekt auf die Wärmeleitfähigkeit typischerweise kleiner ist).

#### pH-Wert und Ionenstärke der wässrigen Phase {#sec:ph_ionic}

Alle Elektrolyt-Stoffdatenpakete berechnen nach jeder Flash-Berechnung die folgenden Eigenschaften der wässrigen Phase und speichern sie im Stoffstrom:

##### pH

Bei den Paketen eNRTL und Extended UNIQUAC ergibt sich der pH-Wert aus dem Speziationsergebnis des Gleichgewichtslösers, das alle Dissoziations- und Assoziationsreaktionen und die Korrekturen der Aktivitätskoeffizienten berücksichtigt:


\[
\mathrm{pH} = -\log_{10}[\ce{H+}]
\]


Das Wasserstoffion ist die Komponente `Hydron` ($\ce{H+}$) oder `Hydronium` ($\ce{H3O+}$).

Beim Paket Saures Wasser (*Sour Water*) wird der pH-Wert vom `PHSolver` des Edwards-Modells berechnet, der die gekoppelte Ladungsbilanz für das System $\ce{H2S}$–$\ce{NH3}$–$\ce{CO2}$–$\ce{HCN}$–$\ce{H2O}$ löst (Abschnitt [Saures Wasser (Edwards-Modell)](#sec:sourwater)).

Beim Paket CO$_2$ Capture mit einem Amin stammt der pH-Wert aus der Speziation des Aminmodells (Abschnitt [Kohlenstoffabscheidung (eNRTL)](#sec:ccus_capture)); beim Paket CO$_2$ Storage aus seiner Carbonatspeziation (Abschnitt [CO$_2$-Speicherung (Duan–Sun)](#sec:ccus_storage)).

Wenn noch keine Gleichgewichtsrechnung durchgeführt wurde (z. B. bei der Initialisierung), wird mit dem Hilfsrechner für Elektrolyte ein näherungsweiser pH-Wert aus der Zusammensetzung abgeschätzt.

##### Osmotischer Koeffizient und Gefrierpunkt

Der osmotische Koeffizient und der Gefrierpunkt ergeben sich aus der Wasseraktivität des eigenen Modells des Pakets, $a_{w} = x_{w}\gamma_{w}$, wobei $\gamma_{w}$ aus dem Fugazitätskoeffizienten des Wassers in der Flüssigkeit bestimmt wird. Die Gefrierpunkterniedrigung ist


\[
\Delta T_{f} = -\frac{R\,T_{f}^{2}}{\Delta H_{\mathrm{fus}}}\,\ln a_{w},
  \qquad T_{f}' = T_{f} - \Delta T_{f}
\]


Für 1 mol/kg NaCl liefert das Paket Elektrolyt-NRTL (*Electrolyte NRTL*) einen osmotischen Koeffizienten von 0.933 (0.936 bei Robinson und Stokes ) und einen Gefrierpunkt von $-3.48$ °C.

##### Ionenstärke

Die Ionenstärke der wässrigen Phase wird berechnet als


\[
I = \tfrac{1}{2}\sum_{i} c_{i}\,z_{i}^{2}
\]


Bei den Paketen eNRTL und Extended UNIQUAC wird die Summe über alle ionischen Spezies gebildet, die der Gleichgewichtslöser liefert. Beim Paket Saures Wasser (*Sour Water*) werden die Ionenkonzentrationen aus seinem Speziationsmodell bestimmt, das eine zum berechneten pH-Wert konsistente Ionenstärke liefert.

#### H$_2$O–HCl (Pitzer) {#sec:hcl_pitzer}

##### Überblick {#überblick-79}

Das Stoffdatenpaket H$_2$O–HCl implementiert das binäre Pitzer-Ionenwechselwirkungsmodell mit der Hochtemperatur-Parameteranpassung von Ruaya & Seward , die experimentell bis 350 $^{\circ}$C und 3 mol/kg HCl validiert wurde. HCl wird als vollständig dissoziierter starker 1–1-Elektrolyt behandelt ($\ce{HCl(aq) -> H+ + Cl-}$); das Modell liefert mittlere ionische und ionenindividuelle Aktivitätskoeffizienten, die Wasseraktivität, den osmotischen Koeffizienten, den pH-Wert der Lösung, den HCl-Partialdruck sowie die integrale Lösungswärme und die scheinbare molare Wärmekapazität von HCl.

Das Paket bietet zusätzlich:

- **Verfolgung kristalliner Hydratphasen** für HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O und HCl$\cdot$<!-- -->3H$_2$O bei Temperaturen unter dem Gefrierpunkt.

- **Poynting-Korrektur** für den HCl-Partialdruck bei hohem Systemdruck.

- **Mischungsregeln nach Harvie–Møller–Weare 1984**  für HCl in Solen mit Begleitelektrolyten (HCl + NaCl, KCl, Na$_2$SO$_4$).

##### Aktivitätskoeffizient nach Pitzer

Für einen 1–1-Elektrolyten mit der Ionenstärke $I = m_{\mathrm{HCl}}$ auf der Molalitätsskala gilt:


\[
\ln\gamma_{\pm} = f^{\gamma}(I,T) + m\,B^{\gamma}(I,T) + m^{2}\,C^{\gamma}(T)
\]


mit dem Pitzer–Debye–Hückel-Kern


\[
f^{\gamma}(I,T) = -A_{\varphi}(T)\!\left[\frac{\sqrt{I}}{1+b\sqrt{I}}
                    + \frac{2}{b}\ln\!\left(1+b\sqrt{I}\right)\right]
\]


wobei $b = 1.2$ kg$^{1/2}$/mol$^{1/2}$ die universelle Pitzer-Konstante und $A_{\varphi}(T)$ die Debye–Hückel-Steigung ist (Anpassung nach Pitzer 1991, Tabelle B.1, die $A_{\varphi}(298.15) = 0.39150$ reproduziert).

Der zweite Virialkoeffizient folgt der kanonischen Form nach Pitzer , Gl. 32:


\[
B^{\gamma}(I,T) = 2\beta^{0}(T)
    + \frac{2\beta^{1}(T)}{\alpha_{1}^{2}I}
      \left[1 - \left(1 + \alpha_{1}\sqrt{I} - \tfrac{1}{2}\alpha_{1}^{2}I\right)e^{-\alpha_{1}\sqrt{I}}\right]
\]


mit $\alpha_{1} = 2.0$. Der dritte Virialkoeffizient ist $C^{\gamma}(T) = \tfrac{3}{2}C^{\varphi}(T)$.

###### Temperaturabhängigkeit nach Ruaya–Seward 1987

Die temperaturabhängigen Pitzer-Parameter $\beta^{0}(T)$ und $\beta^{1}(T)$ folgen Ruaya & Seward, Gl. 20 (Parameter, die bei $T_{\mathrm{ref}} =
298.15$ K verankert sind):


\[
P(T) = q_{1} + q_{2}\left(\frac{1}{T} - \frac{1}{T_{\mathrm{ref}}}\right)
       + q_{3}\ln\!\left(\frac{T}{T_{\mathrm{ref}}}\right)
       + q_{4}\,(T - T_{\mathrm{ref}})
       + q_{5}\,(T^{2} - T_{\mathrm{ref}}^{2})
\]


mit den Koeffizienten $q$ aus Ruaya & Seward, Tabelle 2 (wiedergegeben in Tabelle [6](#tab:hcl_pitzer_params)). $C^{\varphi}$ wird in dieser Anpassung absichtlich auf null gesetzt; für Systeme, die bei $m > 3$ und $T < 100~^{\circ}$C eine Genauigkeit des dritten Virialkoeffizienten erfordern, ist der Wert $C^{\varphi}(298) = 8.0\times10^{-4}$ von Pitzer & Mayorga 1973  die Standardreferenz.



<a id="tab:hcl_pitzer_params"></a>



| Parameter | $q_{1}$ | $q_{2}$ | $q_{3}$ | $q_{4}$ | $q_{5}$ |
|:---|---:|---:|---:|---:|---:|
| $\beta^{0}$ | 0.17416 | $-773.62$ | $-4.5174$ | $8.1556\!\times\!10^{-3}$ | $-2.8525\!\times\!10^{-6}$ |
| $\beta^{1}$ | 0.28799 | $-374.50$ | $-4.1319$ | $1.0855\!\times\!10^{-2}$ | $-9.2990\!\times\!10^{-7}$ |

Tabelle 6: Koeffizienten der Pitzer-Parameter von HCl nach Ruaya & Seward (1987)



##### HMW-Mischungsregeln für Solen mit Begleitelektrolyten

Wenn der Strom weitere Elektrolyte enthält (NaCl, KCl, Na$_2$SO$_4$, …), wird der binäre Wert $\gamma_{\pm}$ über die Mischungsterme von Harvie–Møller–Weare 1984  korrigiert:


\[
\begin{align}
  \Delta\ln\gamma_{\mathrm{H^{+}}} &= \sum_{M} m_{M}\!\left[2\,\theta_{\mathrm{H,M}}
                                     + \sum_{X} m_{X}\,\psi_{\mathrm{H,M,X}}\right]  \\
                                  &\quad + \sum_{X<X'} m_{X}m_{X'}\,\psi_{X,X',\mathrm{H}} \\
  \Delta\ln\gamma_{\mathrm{Cl^{-}}} &= \sum_{X} m_{X}\!\left[2\,\theta_{\mathrm{Cl,X}}
                                      + \sum_{M} m_{M}\,\psi_{M,\mathrm{Cl},X}\right]  \\
                                  &\quad + \sum_{M<M'} m_{M}m_{M'}\,\psi_{M,M',\mathrm{Cl}} \\
  \Delta\ln\gamma_{\pm}(\mathrm{HCl}) &= \tfrac{1}{2}\!\left(\Delta\ln\gamma_{\mathrm{H^{+}}} + \Delta\ln\gamma_{\mathrm{Cl^{-}}}\right)
\end{align}
\]


Die DWSIM-Implementierung wird mit Werten $\theta$ und $\psi$ geliefert, die aus der Primärliteratur zusammengestellt wurden; Paare, die nicht in der Datenbank stehen, erhalten standardmäßig $\theta = \psi = 0$, und die Implementierung fällt kontrolliert auf die Vorhersage des binären Pitzer-Modells mit Abschirmung bei der gesamten Ionenstärke zurück.



<a id="tab:hmw_db"></a>



| Typ | Paar / Tripel | Wert | Quelle |
|:---|:---|:---|---:|
| $\theta$ (Kation–Kation) | H$^{+}$ $|$ Na$^{+}$ | $+0.03416$ | Pierrot 1997  |
| $\theta$ (Kation–Kation) | H$^{+}$ $|$ K$^{+}$ | $+0.005$ | Pitzer 1991  |
| $\theta$ (Anion–Anion) | HSO$_4^{-}$ $|$ SO$_4^{2-}$ | $+0.07$ | Clegg 1994  |
| $\psi$ (K–K–A) | H$^{+}$ $|$ Na$^{+}$ $|$ Cl$^{-}$ | $+0.0002$ | Pierrot 1997 |
| $\psi$ (K–K–A) | H$^{+}$ $|$ K$^{+}$ $|$ Cl$^{-}$ | $-0.011$ | Pitzer 1991 |
| $\psi$ (K–A–A) | H$^{+}$ $|$ Cl$^{-}$ $|$ SO$_4^{2-}$ | $-0.006$ | Harvie 1984  |
| $\psi$ (K–A–A) | Na$^{+}$ $|$ Cl$^{-}$ $|$ SO$_4^{2-}$ | $-0.009$ | Møller 1988  |

Tabelle 7: HMW-Mischungsparameter im Stoffdatenpaket H$_2$O–HCl



##### Phasengleichgewicht kristalliner Hydrate

Drei Hydrate HCl$\cdot n$H$_2$O werden verfolgt, wenn die zugehörigen Schalter im Editor des Stoffdatenpakets aktiviert sind (Standard: *aus*, da die meisten industriellen Ströme oberhalb von 0 $^{\circ}$C betrieben werden):

| Hydrat | Peritektikum ($^{\circ}$C) | $m_{\mathrm{sat}}$ am Peritektikum (mol/kg) | Stabil unterhalb von |
|:---|---:|---:|---:|
| HCl$\cdot$H$_2$O | $-15.4$ | $\sim$<!-- -->18.0 | 258 K |
| HCl$\cdot$<!-- -->2H$_2$O | $-17.7$ | $\sim$<!-- -->19.2 | 255 K |
| HCl$\cdot$<!-- -->3H$_2$O | $-24.4$ | $\sim$<!-- -->19.5 | 249 K |

HCl$\cdot n$H$_2$O-Hydrate (Linke & Seidell 1965 )

Das Löslichkeitsprodukt wird am Peritektikum an das experimentelle Phasendiagramm angepasst und nach van’t Hoff mit den Literaturwerten $\Delta H_{\mathrm{diss}}$ extrapoliert:


\[
\ln K_{sp}(T) = \ln K_{sp}(T_{\mathrm{anchor}})
    - \frac{\Delta H_{\mathrm{diss}}}{R}\!\left(\frac{1}{T} - \frac{1}{T_{\mathrm{anchor}}}\right)
\]


mit $K_{sp} = (\gamma_{\pm}m)^{2}\,a_{w}^{n}$. Der Flash des Pakets ist ein Dampf–Flüssig-Flash: Die Hydrate bilden darin keine feste Phase, und ihre Sättigung wird über das Sättigungsverhältnis $(\gamma_{\pm}m)^{2}a_{w}^{n}/K_{sp}(T)$ angegeben. Oberhalb des Peritektikums gilt $K_{sp} \to \infty$, und das Hydrat ist nie gesättigt.

##### HCl-Partialdruck

Der HCl-Partialdruck über der Lösung ist $p_{\mathrm{HCl}} = K_{H}(T)\,m^{2}\gamma_{\pm}^{2}$, wobei $K_{H}$ der Kehrwert der Gleichgewichtskonstante von $\ce{HCl(g) <=> H+(aq) + Cl-(aq)}$ auf der Molalitätsskala ist. Sie wird ab 298.15 K mit einer konstanten Wärmekapazität der Reaktion integriert:


\[
\ln\frac{1}{K_{H}} = \frac{\Delta_{r}G^{\circ}}{RT_{0}}
    + \frac{\Delta_{r}H^{\circ}}{R}\left(\frac{1}{T} - \frac{1}{T_{0}}\right)
    - \frac{\Delta_{r}C_{p}^{\circ}}{R}\left(\ln\frac{T}{T_{0}} + \frac{T_{0}}{T} - 1\right)
\]


mit $\Delta_{r}G^{\circ} = -35.929$ kJ/mol, $\Delta_{r}H^{\circ} =
-74.852$ kJ/mol und $\Delta_{r}C_{p}^{\circ} = -165.52$ J/(mol$\cdot$K) aus den NBS-Tabellen  ($K_{H}$ in bar$\cdot$kg$^{2}$/mol$^{2}$, multipliziert mit $10^{5}$ für Pa). $K_{H}(298.15~\mathrm{K}) =
0.0508$ Pa$\cdot$kg$^{2}$/mol$^{2}$. Die Wärmekapazität wird als konstant angenommen, was oberhalb von etwa 110 °C nicht überprüft ist.

##### Poynting-Korrektur

Bei Systemdrücken oberhalb der Wassersättigung enthält der HCl-Partialdruck einen Poynting-Term:


\[
p_{\mathrm{HCl}}(T,P) = K_{H}(T)\,m^{2}\,\gamma_{\pm}^{2}
    \cdot \exp\!\left[\frac{\bar{V}_{\mathrm{HCl}}(P-P_{\mathrm{sat}})}{RT}\right]
\]


mit dem partiellen molaren Volumen $\bar{V}_{\mathrm{HCl}} = 17.8\times10^{-6}$ m$^{3}$/mol (Söhnel & Novotný 1985 ). Die Korrektur ist bei 1 atm vernachlässigbar ($<0.01\,\%$), erreicht bei 100 bar $\sim$<!-- -->7 % und bei 1000 bar $\sim$<!-- -->2$\times$.

##### Dichte der Flüssigkeit

In der Flüssigkeitsdichte nimmt HCl sein scheinbares molares Volumen in Wasser an, während der Rest der Flüssigkeit das Volumen des Elektrolytmodells behält:


\[
\phi_{V} = 17.8164 + 0.021512\,\Delta T - 4.9124\times10^{-4}\,\Delta T^{2}
    + \left(0.8850 + 0.005858\,\Delta T\right)\sqrt{m} - 0.00842\,m
\]


in cm$^{3}$/mol, mit $\Delta T = T - 298.15$ K. Die Korrelation ist eine Anpassung nach der Methode der kleinsten Quadrate an die Dichten aus Perry, Tabelle 2-57  (1 bis 30 Gew.-%, 0 bis 100 °C, 112 Punkte, innerhalb von 0.28 %).

##### Enthalpie der Flüssigkeit

Gelöstes HCl nimmt seine scheinbare molare Enthalpie auf der Idealgas-Referenz des Dampfes an, sodass sich die Absorptionswärme aus der Enthalpiebilanz ergibt:


\[
H_{\mathrm{HCl}}^{\mathrm{app}}(m,T) = \Delta_{\mathrm{sol}}H^{\infty}
    + \phi_{L}(m) + \phi_{C_p}(m)\,(T - 298.15~\mathrm{K})
\]


mit $\Delta_{\mathrm{sol}}H^{\infty} = \Delta_{f}H^{\circ}(\ce{Cl-},\mathrm{aq})
- \Delta_{f}H^{\circ}(\ce{HCl},\mathrm{g}) = -74.852$ kJ/mol und der relativen scheinbaren molaren Enthalpie $\phi_{L}$ aus den NBS-Tabellen  ($\Delta_{f}H$ von HCl in $n$ $\ce{H2O}$, $n$ = 1 bis 50 000) und der scheinbaren molaren Wärmekapazität $\phi_{C_p}$ aus Parker  bei 25 °C, beide in $\sqrt{m}$ interpoliert. Wasser und die anderen Komponenten behalten die Enthalpie des Elektrolytmodells; die Wärmekapazität der Flüssigkeit erhält zusätzlich $n_{\mathrm{HCl}}\,\phi_{C_p}(m)$. Oberhalb von 55.5 mol/kg (ein HCl je Wasser) geht der Term linear in reines flüssiges HCl über.



<a id="tab:hcl_enthalpy"></a>



| Fall | Modell | Referenz |
|:---|---:|---:|
| Integrale Lösungswärme, 5.55 mol/kg, 25 °C (kJ/mol) | $-69.011$ | $-69.011$ (NBS) |
| Integrale Lösungswärme, 15 mol/kg, 25 °C (kJ/mol) | $-59.48$ | $-59.46$ (Parker) |
| HCl(g) + Wasser auf 1 mol/kg ab 25 °C, Austritt (°C) | 43.07 | 42.96 |
| HCl(g) + Wasser auf 3 mol/kg ab 25 °C, Austritt (°C) | 79.12 | 79.65 |
| Verdünnung von 15 auf 4 mol/kg bei 25 °C, Austritt (°C) | 36.46 | 36.40 |
| Flüssigkeit $C_{p}$, 5.55 mol/kg, 25 °C (kJ/(kg$\cdot$K)) | 3.163 | 3.153 |

Tabelle 8: H$_2$O–HCl (Pitzer): Lösungswärme und adiabatische Mischung bei 1 atm



Die Referenztemperaturen der Mischer sind Handrechnungen aus den NBS- und Parker-Tabellen.

##### Flash-Berechnungen

Die Partialdrücke von Wasser und HCl hängen nur von der HCl-Molalität der Flüssigkeit ab, sodass sich die $K$-Werte mit der Zusammensetzung der Flüssigkeit stark ändern ($K_{\mathrm{HCl}}$ steigt von 0.57 auf 0.98 zwischen $x_{\mathrm{HCl}} = 0.100$ und 0.111 am Azeotrop). Das Paket hat deshalb einen eigenen Flash:

- **PT-Flash:** Die Unbekannte ist der HCl-Anteil $s$ von Wasser plus HCl in der Flüssigkeit. Er legt die Molalität fest und damit die Dampfanteile $y_{w}(s)$ und $y_{\mathrm{HCl}}(s)$; die Bilanzen von Wasser und HCl liefern den Dampfanteil in geschlossener Form, und jede andere Komponente verteilt sich nach ihrem eigenen $K$-Wert. Das Residuum $\sum y - 1$ wird vom Zulauf aus in Richtung der fernen Seite des Azeotrops, auf der er liegt, eingeschlossen und mit dem Verfahren von Brent gelöst.

- **Siede- und Taupunkte:** Nullstellen der Logarithmen von $\sum z_{i}K_{i}(\boldsymbol{z})$ und der Taupunktsumme, in $T$ oder in $\ln P$; die Taupunktflüssigkeit ist die, deren Dampf das HCl-zu-Wasser-Verhältnis des Zulaufs hat.

- **PV-, TV-, PH- und PS-Flash:** Die Spezifikation wählt den Bereich (unterkühlt, zweiphasig oder überhitzt), und die Temperatur oder der Druck wird darin gelöst.

- Ströme ohne Wasser oder ohne HCl verwenden den Standard-Flash.

Tabelle [9](#tab:hcl_txy) gibt die Siede- und Taupunkte bei 1 atm an. Die Konoden der PT-Flashes liegen innerhalb von $5\times10^{-10}$ K auf diesen Kurven.



<a id="tab:hcl_txy"></a>



| Gew.-% HCl | $T_{\mathrm{bubble}}$ Modell (°C) | $T_{\mathrm{dew}}$ Modell (°C) | $T_{\mathrm{bubble}}$ Perry (°C) |
|---:|---:|---:|---:|
| 6 | 101.87 | 106.62 | 101.65 |
| 10 | 103.69 | 107.31 | 103.12 |
| 14 | 105.91 | 107.64 | 104.98 |
| 18 | 107.67 | 107.75 | 107.50 |
| 20 | 107.51 | 107.74 | 108.19 |
| 22 | 105.72 | 107.71 | 108.10 |
| 26 | 94.13 | 107.54 | 103.34 |
| 30 | 71.73 | 107.28 | 90.33 |

Tabelle 9: H$_2$O–HCl (Pitzer): Siede- und Taupunkte bei 1 atm im Vergleich mit Perry, Tabellen 2-9 und 2-10



Ein Absorber, der 10 mol/s HCl-Gas in 1 kg/s Wasser bei 25 °C und 1 atm aufnimmt, siedet bei 103.95 °C mit einem Dampfanteil von 0.109, und seine Austrittsenthalpie entspricht der der Zuläufe; um ihn wieder auf 25 °C abzukühlen, sind 646.07 kW nötig (646.1 kW nach den NBS-Tabellen).

##### Gültigkeitsbereich und Validierung {#gültigkeitsbereich-und-validierung}

| Eigenschaft | Empfohlener Bereich |
|:---|:---|
| Temperatur | 273–623 K (0–350 $^{\circ}$C) für binäres HCl–H$_2$O |
|  | 273–373 K (0–100 $^{\circ}$C) bei $m > 3$ mol/kg |
| Molalität | 0–6 mol/kg (gut validiert) |
|  | 6–16 mol/kg (durch Extrapolation auf $\pm 5$ % validiert; oberhalb von 16 wird eine Warnung ausgegeben) |
| Druck | 1–1000 bar mit Poynting-Korrektur |
| Begleitelektrolyte | NaCl, KCl, Na$_2$SO$_4$ (HMW $\theta/\psi$ verfügbar); andere Ionen führen zu einer allmählichen Verschlechterung |
| Hydrate | HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O, HCl$\cdot$<!-- -->3H$_2$O bei $T <$ dem jeweiligen Peritektikum |

Empfohlener Betriebsbereich von H$_2$O–HCl (Pitzer)

###### Validierung gegen Robinson & Stokes 1959 bei 25 $^{\circ}$C {#validierung-gegen-robinson-stokes-1959-bei-25-circc}

| $m$ (mol/kg) | $\gamma_{\pm}$ (Modell) | $\gamma_{\pm}$ (R&S ) | Abweichung |
|---:|---:|---:|---:|
| 0.1 | 0.794 | 0.796 | $-0.3\,\%$ |
| 0.5 | 0.755 | 0.757 | $-0.3\,\%$ |
| 1.0 | 0.804 | 0.809 | $-0.6\,\%$ |
| 3.0 | 1.280 | 1.316 | $-2.7\,\%$ |
| 6.0 | 3.040 | 3.22 | $-5.6\,\%$ |
| 10.0 | 10.65 | 10.4 | $+2.4\,\%$ |

Mittlerer ionischer Aktivitätskoeffizient von HCl, Modell gegenüber Experiment

###### Validierung gegen die Tabellen von Perry

Tabelle [10](#tab:hcl_perry) vergleicht den HCl-Partialdruck bei 25 °C (Perry, Tabelle 2-10) und die Dichte bei 20 °C (Tabelle 2-57) . Bei 1 atm ergibt sich das Siedemaximum-Azeotrop bei 18.9 Gew.-% HCl und 107.75 °C, gegenüber gemessenen 20.22 Gew.-% und 108.58 °C.



<a id="tab:hcl_perry"></a>



| Gew.-% HCl | $m$ (mol/kg) | $p_{\mathrm{HCl}}$ Modell (Pa) | $p_{\mathrm{HCl}}$ Perry (Pa) | $\rho$ Modell (kg/m$^{3}$) | $\rho$ Perry (kg/m$^{3}$) |
|---:|---:|---:|---:|---:|---:|
| 4 | 1.14 | 0.045 | 0.059 | 1017.5 | 1018.1 |
| 10 | 3.05 | 0.79 | 0.89 | 1047.4 | 1047.4 |
| 18 | 6.02 | 17.2 | 19.7 | 1087.6 | 1087.8 |
| 24 | 8.66 | 184 | 199 | 1118.0 | 1118.7 |
| 30 | 11.75 | 2472 | 2013 | 1148.6 | 1149.3 |

Tabelle 10: H$_2$O–HCl (Pitzer): HCl-Partialdruck bei 25 °C und Dichte bei 20 °C, Modell gegenüber Perry



###### Einschränkungen

- Der HCl-Partialdruck liegt bei 6 Gew.-% und darunter etwa 22 % unter den tabellierten Werten und bei 30 Gew.-% 23 % darüber.

- Oberhalb von etwa 22 Gew.-% liegen die berechneten Siedepunkte unter den gemessenen (26 Gew.-%: 94.1 gegenüber 103.3 °C bei 1 atm; Tabelle [9](#tab:hcl_txy)).

- $\phi_{C_p}$ wird auf seinem Wert bei 25 °C gehalten; Lösungswärmen weit entfernt von 25 °C, insbesondere oberhalb von etwa 110 °C, sind Extrapolationen.

- Oberhalb von 16 mol/kg wird die Molalität begrenzt, und jede konzentriertere Flüssigkeit verhält sich wie 36.8 Gew.-% Säure.

- Ein Begleitsalz senkt die Wasseraktivität nur über die Ionenstärke. Bei Salz in der Säure springt der Dampfanteil nahe dem Punkt, an dem das flüssige Wasser verdampft (20 Gew.-% HCl mit 1 mol/kg NaCl bei 1 atm: von 0.234 auf 0.969 innerhalb von 0.006 K); eine Spezifikation innerhalb dieses Sprungs bricht mit einem Fehler ab.

- Ein Zulauf mit einem gelösten Permanentgas hat keinen Siedepunkt; seine Siedepunkt-Spezifikationen verwenden den Standard-Flash.

###### Anwendungsgebiete

- **Korrosion in Raffineriekopfsystemen:** HCl-Partialdruck und pH-Wert des Kondensats in Kopfströmen der Rohöldestillation, wo die Chloridkondensation am Taupunkt die Korrosion der Ausrüstung antreibt.

- **HCl-Gasabsorber / -Stripper:** VLE-basierte Auslegung von HCl-Rückgewinnungskolonnen aus Sauergasströmen.

- **Kryogene HCl-Lagerung:** Hydrat-Phasengleichgewicht für die Prozesssicherheitsanalyse bei Temperaturen unter dem Gefrierpunkt.

- **Aufkonzentrieren von Salzsäure:** azeotrope Destillation und Druckwechsel-Aufkonzentrierung von wässrigem HCl.

- **Ansäuern von Sole in der Chlor-Alkali-Elektrolyse:** HCl + NaCl + Na$_2$SO$_4$ Chemie gemischter Elektrolyte über HMW-Mischungsregeln.

#### Stoffdatenbank für Elektrolyte (`electrolyte.xml`) {#sec:electrolyte_db}

Die Elektrolyt-Stoffdatenpakete von DWSIM teilen sich eine einzige XML-Komponentendatenbank unter `Assets/Databases/electrolyte.xml` mit 214 Einträgen, die durch die vier booleschen Kennzeichen `<Ion>`, `<Salt>`, `<HydratedSalt>` und die ganze Zahl `<HydrationNumber>` klassifiziert sind. Jede Komponente enthält die thermodynamischen Standarddaten ($\Delta G_{f}^{\circ}$, $\Delta H_{f}^{\circ}$, $C_{p}^{\circ}$, Schmelzpunkt $T_{f}$, Schmelzenthalpie $\Delta H_{\mathrm{fus}}$, Feststoffdichte $\rho_{S}$) sowie die stöchiometrische Zerlegung in positive und negative Ionen.

##### Kategorien von Komponenten

| Kategorie | Anzahl | Beispiele |
|:---|---:|:---|
| Kationen | 38 | Na$^{+}$, K$^{+}$, NH$_4^{+}$, Ca$^{2+}$, Fe$^{3+}$, Al$^{3+}$, Cu$^{2+}$, Pb$^{2+}$ |
| Anionen | 41 | Cl$^{-}$, SO$_4^{2-}$, HCO$_3^{-}$, PO$_4^{3-}$, F$^{-}$, CN$^{-}$, MnO$_4^{-}$ |
| Wasserfreie Salze | 87 | NaCl, K$_2$SO$_4$, FeCl$_3$, ZnSO$_4$, BaSO$_4$, CaCO$_3$, AgNO$_3$ |
| Hydratisierte Salze | 45 | Na$_2$SO$_4{\cdot}10$H$_2$O, MgCl$_2{\cdot}6$H$_2$O, K$_2$CO$_3{\cdot}1.5$H$_2$O |
| Kristalline HCl-Hydrate | 3 | HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O, HCl$\cdot$<!-- -->3H$_2$O |

Kategorien in `electrolyte.xml`

###### Neuere Erweiterungen (Release-Zyklus 2026)

Die Datenbank wurde um $\sim$<!-- -->110 neue ionische Spezies erweitert, um die Hydrometallurgie und breitere Analysen von Korrosion und Ablagerungen zu ermöglichen:

- **Kationen:** Ca$^{2+}$, Ba$^{2+}$, Sr$^{2+}$, Fe$^{2+}$, Fe$^{3+}$, Cu$^{+}$, Cu$^{2+}$, Zn$^{2+}$, Mn$^{2+}$, Ni$^{2+}$, Co$^{2+}$, Cd$^{2+}$, Hg$^{2+}$, Pb$^{2+}$, Ag$^{+}$, Al$^{3+}$, Cr$^{3+}$, Rb$^{+}$.

- **Anionen:** F$^{-}$, PO$_4^{3-}$, HPO$_4^{2-}$, H$_2$PO$_4^{-}$, CN$^{-}$, SCN$^{-}$, ClO$_3^{-}$, BrO$_3^{-}$, IO$_3^{-}$, NO$_2^{-}$, SO$_3^{2-}$, HSO$_3^{-}$, S$_2$O$_3^{2-}$, MnO$_4^{-}$, CrO$_4^{2-}$, Cr$_2$O$_7^{2-}$, CH$_3$COO$^{-}$ (Acetat), HCOO$^{-}$ (Formiat), C$_2$O$_4^{2-}$ (Oxalat).

- **Salze:** $\sim$<!-- -->75 neue Kombinationen (Chloride, Sulfate, Nitrate, Perchlorate, Fluoride, Phosphate, Cyanide, Acetate und Chromate von Ca/Ba/Sr/Fe/Cu/Zn/Mn/Al/Ni/Pb/Ag) sowie Ergänzungseinträge Na$_2$CO$_3$, NaHCO$_3$, K$_2$CO$_3$ und die vollständige Rubidium-Reihe.

##### XML-Schema

    <compound>
      <Name>Hydrogen Chloride Monohydrate</Name>
      <Formula>HCl.H2O</Formula>
      <MW>54.479</MW>
      <Ion>False</Ion>
      <Salt>True</Salt>
      <HydratedSalt>True</HydratedSalt>
      <PositiveIon>H+</PositiveIon>
      <NegativeIon>Cl-</NegativeIon>
      <HydrationNumber>1</HydrationNumber>
      <PositiveIonStoichCoeff>1</PositiveIonStoichCoeff>
      <NegativeIonStoichCoeff>1</NegativeIonStoichCoeff>
      <StoichSum>2</StoichSum>
      <Charge>0</Charge>
      <DelGF_kJ_mol>-403.30</DelGF_kJ_mol>
      <DelHf_kJ_mol>-481.60</DelHf_kJ_mol>
      <Cp_J_mol_K>97.0</Cp_J_mol_K>
      <Tf_C>-15.4</Tf_C>
      <Hfus_at_Tf_kJ_mol>14.6</Hfus_at_Tf_kJ_mol>
      <DenS_T_C>-25</DenS_T_C>
      <DenS_g_mL>1.49</DenS_g_mL>
    </compound>

#### Pitzer-Parameterdatenbank für einzelne Salze (`pitzer_parameters.json`) {#sec:pitzer_database}

Neben `enrtl_parameters.json` wird eine begleitende JSON-Datei mit **107 Pitzer-Parametersätzen einzelner Elektrolyte** aus Kim & Frederick , Tabellen I–VI, ausgeliefert, die bei 25 $^{\circ}$C gültig sind. Diese Datenbank erfüllt zwei Zwecke:

1.  **Direkte Berechnung von $\gamma_{\pm}$** für jede wässrige Zusammensetzung eines einzelnen Salzes über die üblichen Pitzer-Gleichungen (Pitzer & Mayorga 1973 , Form nach Harvie & Weare 1980 ).

2.  **Quelle für stapelweise angepasste eNRTL-Parameter $\tau$** über das mitgelieferte Kommandozeilenwerkzeug `PitzerToENRTLBatch`, das $\gamma_{\pm}(m)$ aus Pitzer bei mehreren Molalitätspunkten erzeugt und den vorhandenen Minimierer `FittingCoreENRTL` nach Nelder–Mead ausführt, um ein Paar $(\tau_{w,ca}, \tau_{ca,w})$ im Stil von Chen–Evans zu erzeugen (107 $\to$ 92 erfolgreiche Anpassungen, die in die eNRTL-Datenbank übernommen wurden).

##### Abdeckung

| Ladungstyp | Anzahl | Bemerkenswerte Salze |
|:---|---:|:---|
| 1–1 | 23 | NaSCN, KSCN, NaH$_2$PO$_4$, KCH$_3$COO, AgNO$_3$, RbCl, LiNO$_2$ |
| 2–1 | 53 | MgBr$_2$, CaBr$_2$, SrCl$_2$, BaCl$_2$, FeCl$_2$, MnCl$_2$, NiCl$_2$, CoCl$_2$, |
|  |  | CuCl$_2$, ZnCl$_2$, CdCl$_2$, PbCl$_2$, UO$_2$Cl$_2$, Mg(NO$_3$)$_2$ usw. |
| 1–2 | 12 | Na$_2$CO$_3$, Na$_2$SO$_3$, K$_2$CrO$_4$, Cs$_2$SO$_4$, (NH$_4$)$_2$HPO$_4$ |
| 2–2 | 11 | ZnSO$_4$, CdSO$_4$, NiSO$_4$, MnSO$_4$, CuSO$_4$, MgSO$_4$, BeSO$_4$ |
| 3–1 | 8 | AlCl$_3$, ScCl$_3$, CrCl$_3$, FeCl$_3$, Na$_3$PO$_4$, K$_3$PO$_4$, Cr(NO$_3$)$_3$ |

Salzfamilien in `pitzer_parameters.json`

##### JSON-Schema

    {
      "salts_2_1": [
        {
          "id": "ZnCl2",
          "cation": "Zn2+",
          "anion": "Cl-",
          "beta0": 0.08887,
          "beta1": 2.94869,
          "Cphi": 0.00095,
          "m_max": 10.0,
          "table": "III"
        }, ...
      ]
    }

Für 2–2-Elektrolyte ist ein vierter Koeffizient $\beta^{2}$ mit $\alpha_{1} = 1.4$ und $\alpha_{2} = 12.0$ nach Pitzer & Mayorga 1974 enthalten.

#### Kohlenstoffabscheidung (eNRTL) {#sec:ccus_capture}

##### Überblick {#überblick-80}

Das Stoffdatenpaket CO$_2$ Capture beschreibt wässrige Aminlösungsmittel, die mit $\ce{CO2}$ beladen sind, wie sie in den Absorbern und Strippern von Anlagen zur Abscheidung nach der Verbrennung und zur Gasbehandlung vorkommen. Es deckt fünf Lösungsmittel ab: Monoethanolamin (MEA), Diethanolamin (DEA), Methyldiethanolamin (MDEA), Piperazin (PZ) und die Mischung aus MDEA mit Piperazin.

Der Flash arbeitet mit den scheinbaren Komponenten des Stoffstroms: Wasser, dem Amin, $\ce{CO2}$ und allen anderen Gasen. Immer wenn der Flash die Fugazitäten einer Flüssigkeit braucht, zerlegt das Paket diese Flüssigkeit in ihre wahren Spezies (die Moleküle und Ionen im chemischen Gleichgewicht) und berechnet deren Aktivitätskoeffizienten mit einem verallgemeinerten Elektrolyt-NRTL-Modell. Im chemischen Gleichgewicht ist das chemische Potenzial einer scheinbaren Komponente gleich dem ihrer molekularen Form, sodass die Fugazität von scheinbarem $\ce{CO2}$ gleich der Fugazität von $\ce{CO2(aq)}$ in der speziierten Flüssigkeit ist, und dasselbe gilt für Wasser und das Amin. Die Stromzusammensetzungen bleiben auf scheinbarer Basis, und das Phasengleichgewicht trägt die Chemie. Alle Parameter sind in das Paket einkompiliert; es liest keine Datendateien.

##### Wahre Spezies

Tabelle [11](#tab:cap_species) listet die wahren Spezies jedes Lösungsmittels auf. MDEA ist ein tertiäres Amin und bildet kein Carbamat. Piperazin ist ein Diamin: Neben dem Carbamat bildet es das protonierte Carbamat $\mathrm{H^{+}PZCOO^{-}}$, ein Zwitterion, das das Modell als molekularen gelösten Stoff behandelt, und das Dicarbamat $\mathrm{PZ(COO^{-})_2}$. Das zweifach protonierte Ion $\mathrm{PZH_2^{2+}}$ wird wie in den Modellen von Hilliard  und Frailie  weggelassen; unterhalb von 0.5 mol $\ce{CO2}$ je mol Alkalinität ist seine Menge vernachlässigbar. Die Mischung MDEA + PZ enthält die Spezies und Reaktionen beider Amine in einer Flüssigkeit, mit einer Massenbilanz für jedes Amin.



<a id="tab:cap_species"></a>



| Lösungsmittel | Wahre Spezies |
|:---|:---|
| MEA | $\mathrm{H_2O}$, MEA, $\mathrm{CO_2(aq)}$, $\mathrm{MEAH^{+}}$, $\mathrm{MEACOO^{-}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| DEA | $\mathrm{H_2O}$, DEA, $\mathrm{CO_2(aq)}$, $\mathrm{DEAH^{+}}$, $\mathrm{DEACOO^{-}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| MDEA | $\mathrm{H_2O}$, MDEA, $\mathrm{CO_2(aq)}$, $\mathrm{MDEAH^{+}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| PZ | $\mathrm{H_2O}$, PZ, $\mathrm{CO_2(aq)}$, $\mathrm{PZH^{+}}$, $\mathrm{PZCOO^{-}}$, $\mathrm{H^{+}PZCOO^{-}}$, $\mathrm{PZ(COO^{-})_2}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| MDEA + PZ | $\mathrm{H_2O}$, MDEA, PZ, $\mathrm{CO_2(aq)}$, $\mathrm{MDEAH^{+}}$, $\mathrm{PZH^{+}}$, $\mathrm{PZCOO^{-}}$, $\mathrm{H^{+}PZCOO^{-}}$, $\mathrm{PZ(COO^{-})_2}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |

Tabelle 11: Wahre Spezies des Pakets CO$_2$ Capture



##### Chemische Gleichgewichte

Die Flüssigkeit enthält die folgenden Reaktionen, wobei Am für das Amin steht:


<a id="rxn:cap_r1"></a><a id="rxn:cap_r2"></a><a id="rxn:cap_r3"></a><a id="rxn:cap_r4"></a><a id="rxn:cap_r5"></a><a id="rxn:cap_r6"></a><a id="rxn:cap_r7"></a>

\[
\begin{alignat}
{2}
  \mathrm{H_2O}                     &\;\rightleftharpoons\; \mathrm{OH^{-} + H^{+}}
    &&\qquad \tag{14} \\
  \mathrm{CO_2(aq) + H_2O}          &\;\rightleftharpoons\; \mathrm{HCO_3^{-} + H^{+}}
    &&\qquad \tag{15} \\
  \mathrm{HCO_3^{-}}                &\;\rightleftharpoons\; \mathrm{CO_3^{2-} + H^{+}}
    &&\qquad \tag{16} \\
  \mathrm{AmH^{+}}                  &\;\rightleftharpoons\; \mathrm{Am + H^{+}}
    &&\qquad \text{(each amine)} \tag{17} \\
  \mathrm{AmCOO^{-} + H_2O}         &\;\rightleftharpoons\; \mathrm{Am + HCO_3^{-}}
    &&\qquad \text{(MEA, DEA, PZ)} \tag{18} \\
  \mathrm{H^{+}PZCOO^{-}}           &\;\rightleftharpoons\; \mathrm{PZCOO^{-} + H^{+}}
    &&\qquad \text{(PZ)} \tag{19} \\
  \mathrm{PZ(COO^{-})_2 + H_2O}     &\;\rightleftharpoons\; \mathrm{PZCOO^{-} + HCO_3^{-}}
    &&\qquad \text{(PZ)} \tag{20}
\end{alignat}
\]


Die Gleichgewichtskonstanten sind thermodynamische Konstanten auf der Molenbruchskala:


<a id="eq:cap_keq"></a>

\[
\ln K_{x,r}(T) = \sum_{i} \nu_{i,r}\,\ln\!\left(x_{i}\,\gamma_{i}\right)\tag{21}
\]


wobei $\nu_{i,r}$ der stöchiometrische Koeffizient der wahren Spezies $i$ in Reaktion $r$ ist. Wasser und das Amin beziehen sich auf die reine Flüssigkeit; $\ce{CO2(aq)}$, $\mathrm{H^{+}PZCOO^{-}}$ und die Ionen beziehen sich auf unendliche Verdünnung in Wasser ($\gamma_{i}^{*} \to 1$ mit $x_{\ce{H2O}} \to 1$).

Die meisten veröffentlichten Konstanten gelten auf der Molalitätsskala mit jedem gelösten Stoff bei unendlicher Verdünnung. Das Paket rechnet sie um mit


<a id="eq:cap_kx_km"></a>

\[
\ln K_{x} = \ln K_{m} + \Delta\nu_{s}\,\ln M_{w}\tag{22}
\]


wobei $\Delta\nu_{s}$ die Zahl der gebildeten gelösten Spezies abzüglich der verbrauchten (ohne Wasser) ist und $M_{w} = 0.018015$ kg/mol. Für die Protonierungskonstanten der Amine, Reaktion [17](#rxn:cap_r4), wird das Amin dann auf seinen Referenzzustand der reinen Flüssigkeit umgestellt:


<a id="eq:cap_k4"></a>

\[
\ln K_{x,4} = \ln K_{m,4} + \ln M_{w} + \ln\gamma_{\mathrm{Am}}^{\infty}\tag{23}
\]


wobei $\gamma_{\mathrm{Am}}^{\infty}$ der Aktivitätskoeffizient des Amins in Wasser bei unendlicher Verdünnung aus dem NRTL-Paar Wasser–Amin des Modells selbst ist, sodass die Konstante und die binären Parameter konsistent bleiben. Tabelle [12](#tab:cap_constants) listet die Konstanten und ihre Quellen auf.

Die drei Carbamatkonstanten von Piperazin stammen aus den $^{1}$H-NMR-Messungen von Ermatchkov, Pérez-Salado Kamps und Maurer  (283 bis 333 K), wie sie von Cullinane  auf der Molenbruchskala tabelliert wurden, mit jedem gelösten Stoff bei unendlicher Verdünnung in Wasser. Sie sind bei 313.15 K mit einer Temperaturabhängigkeit nach van ’t Hoff angegeben:


<a id="eq:cap_vanthoff"></a>

\[
\ln K(T) = \ln K(313.15\,\mathrm{K})
    - \frac{\Delta H}{R}\left(\frac{1}{T} - \frac{1}{313.15\,\mathrm{K}}\right)\tag{24}
\]


Die Werte bei 313.15 K sind die der Quelle. Die Reaktionsenthalpien wurden bei der Anpassung der Paarparameter an die $\ce{CO2}$-Partialdrücke und Wärmen bis 150 °C um kleine Beträge verschoben, da die NMR-Daten bei 333 K enden. Die Reaktionen [18](#rxn:cap_r5) und [20](#rxn:cap_r7) für PZ ergeben sich durch Kombination dieser Konstanten mit Reaktion [15](#rxn:cap_r2), und PZ wird mit $\ln\gamma_{\mathrm{PZ}}^{\infty}$ wie in Gl. [23](#eq:cap_k4) auf seinen Referenzzustand der reinen Flüssigkeit umgestellt.



<a id="tab:cap_constants"></a>



| Reaktion | Korrelation | Quelle |
|:---|:---|:---|
| [14](#rxn:cap_r1) | $\ln K_{m} = 140.932 - 13445.9/T - 22.4773\ln T$ | Edwards et al.  |
| [15](#rxn:cap_r2) | $\ln K_{m} = 235.482 - 12092.1/T - 36.7816\ln T$ | Edwards et al.  |
| [16](#rxn:cap_r3) | $\ln K_{m} = 220.067 - 12431.7/T - 35.4819\ln T$ | Edwards et al.  |
| [17](#rxn:cap_r4), MEA | $\mathrm{p}K_{m} = 2677.91/T + 0.3869 + 0.0004277\,T$ | Bates und Pinching , Gl. 10 |
| [17](#rxn:cap_r4), DEA | $\ln K_{m} = -26.5 - 4035/T + 3.44\ln T$ | Posey , Tabelle 5.8 |
| [17](#rxn:cap_r4), MDEA | $\ln K_{m} = -59.55 - 1709/T + 8.01\ln T$ | Posey , Tabelle 5.8 |
| [17](#rxn:cap_r4), PZ | $\mathrm{p}K_{m} = 9.86$ bei 20 °C, Dissoziationsenthalpie 42.87 kJ/mol bei 25 °C, $\Delta C_{p} = 75$ J/(mol K) | Hetzer, Robinson und Bates , zusammengefasst von Cullinane , Tabelle 5.9 |
| [18](#rxn:cap_r5), MEA | $\ln K_{x} = 2.8898 - 3635.09/T$ | Austgen , Tabelle 4.1 (25 bis 120 °C) |
| [18](#rxn:cap_r5), DEA | $\ln K_{x} = 4.5146 - 3417.34/T$ | Austgen , Tabelle 4.1 (25 bis 120 °C) |
| $\mathrm{PZ + CO_2(aq)} \rightleftharpoons \mathrm{PZCOO^{-} + H^{+}}$ | $K_{x}(313.15\,\mathrm{K}) = 9.24\times10^{-6}$; $\Delta H = -26.64$ kJ/mol (Quelle $-25.3$) | Ermatchkov et al. , über Cullinane , Tabelle 5.12 |
| [19](#rxn:cap_r6) | $K_{x}(313.15\,\mathrm{K}) = 1.13\times10^{-11}$; $\Delta H = +33.72$ kJ/mol (Quelle $+29.0$) | wie oben |
| $\mathrm{PZCOO^{-} + CO_2(aq)} \rightleftharpoons \mathrm{PZ(COO^{-})_2 + H^{+}}$ | $K_{x}(313.15\,\mathrm{K}) = 8.86\times10^{-7}$; $\Delta H = -7.12$ kJ/mol (Quelle $-6.2$) | wie oben |

Tabelle 12: Gleichgewichtskonstanten des Pakets CO$_2$ Capture ($T$ in K). $K_{m}$: Molalitätsskala, umgerechnet mit den Gl. [22](#eq:cap_kx_km) und [23](#eq:cap_k4); $K_{x}$: Molenbruchskala.



##### Aktivitätskoeffizienten

Die Aktivitätskoeffizienten der wahren Spezies stammen aus dem Elektrolyt-NRTL-Modell in der verallgemeinerten Form von Chen und Song , geschrieben für ein gemischtes Lösungsmittel. Die Excess-Gibbs-Energie ist die Summe eines langreichweitigen und eines kurzreichweitigen Terms:


<a id="eq:cap_gex"></a>

\[
\frac{G^{\mathrm{ex}}}{RT} = \frac{G^{\mathrm{ex,PDH}}}{RT} + \frac{G^{\mathrm{ex,lc}}}{RT}\tag{25}
\]


###### Langreichweitiger Term

Der Term nach Pitzer–Debye–Hückel ist der des Pakets eNRTL (Abschnitt [Elektrolyt-NRTL (eNRTL)](#sec:enrtl)), mit Wasser als Lösungsmittel:


<a id="eq:cap_pdh"></a>

\[
\frac{G^{\mathrm{ex,PDH}}}{RT} = -\Big(\sum_{k} n_{k}\Big)
    \left(\frac{1}{M_{w}}\right)^{1/2}
    \frac{4A_{\varphi}I_{x}}{\rho}\,\ln\!\left(1 + \rho I_{x}^{1/2}\right),
  \qquad
  I_{x} = \frac{1}{2}\sum_{i} x_{i} z_{i}^{2}\tag{26}
\]


mit dem Parameter des kleinsten Abstands $\rho = 14.9$ und dem Debye–Hückel-Parameter $A_{\varphi}$, der aus der Dielektrizitätskonstante und der Dichte von Wasser bei der Systemtemperatur berechnet wird. Der Born-Term für die Änderung der Permittivität zwischen Wasser und dem gemischten Lösungsmittel ist nicht enthalten.

###### Kurzreichweitiger Term

Der Term der lokalen Zusammensetzung hat eine Zelle für jede molekulare Spezies $m$ (Wasser, das Amin, $\ce{CO2(aq)}$ und, für PZ, $\mathrm{H^{+}PZCOO^{-}}$) und eine für jedes Ion. Mit $X_{j} = x_{j}C_{j}$ ($C_{j} = |z_{j}|$ für Ionen und 1 für Moleküle) liefern die molekularen Zellen den Beitrag


<a id="eq:cap_lc_mol"></a>

\[
\frac{G^{\mathrm{ex,lc}}_{\mathrm{mol}}}{RT} = \sum_{m} n_{m}\,
    \frac{\sum_{j} X_{j}G_{jm}\tau_{jm}}{\sum_{j} X_{j}G_{jm}}\tag{27}
\]


wobei $j$ über alle Spezies läuft. Für ein Molekül–Molekül-Paar gilt $G_{jm} = \exp(-\alpha\tau_{jm})$. Für ein Ion um ein Molekül sind die Parameter Mittelwerte über die Ionenpaare: $G_{cm} = \sum_{a} Y_{a}G_{ca,m}$ und $\tau_{cm} = -\ln(G_{cm})/\alpha$, mit $Y_{a}$ als Ladungsanteil des Anions $a$ unter den Anionen (und ebenso für Anionen mit den Anteilen der Kationen). Die Kationen- und Anionenzellen folgen Chen und Song ; für ein Kation $c$ gilt


<a id="eq:cap_lc_cat"></a>

\[
\frac{G^{\mathrm{ex,lc}}_{c}}{RT} = z_{c}n_{c}\sum_{a'} Y_{a'}\,
    \frac{\sum_{m} X_{m}G_{m c,a'c}\tau_{m c,a'c}}
         {\sum_{m} X_{m}G_{m c,a'c} + \sum_{a} X_{a}},
  \qquad
  \tau_{m c,a'c} = \tau_{cm} - \tau_{ca',m} + \tau_{m,ca'}\tag{28}
\]


und die Anionenzellen werden ebenso geschrieben. Der Faktor der Nicht-Zufälligkeit ist $\alpha = 0.2$ für jedes Paar. Die Ionen, $\ce{CO2(aq)}$ und $\mathrm{H^{+}PZCOO^{-}}$ beziehen sich auf unendliche Verdünnung in Wasser, indem von $G^{\mathrm{ex}}$ der Anteil abgezogen wird, der bei unendlicher Verdünnung in reinem Wasser linear in ihren Mengen ist. Die Aktivitätskoeffizienten sind die Ableitungen $\ln\gamma_{i} = \partial(G^{\mathrm{ex}}/RT)/\partial n_{i}$, die in einem Durchgang exakt über die wahren Mengen gebildet werden, sodass sie die Gibbs–Duhem-Gleichung erfüllen.

Jeder Paarparameter hat die Form


<a id="eq:cap_tau"></a>

\[
\tau = a + b\left(\frac{1}{T} - \frac{1}{298.15\,\mathrm{K}}\right)\tag{29}
\]


außer dem Paar Wasser–PZ, das $\tau = a + d\,T$ wie von Hilliard  veröffentlicht verwendet. Tabelle [13](#tab:cap_tau) listet die Parameter und die Daten auf, an die jeder Satz angepasst wurde. Die Paare Wasser–Amin von MEA und MDEA wurden an das Dampf–Flüssig-Gleichgewicht von Amin + Wasser angepasst; die Paare Wasser–DEA und Wasser–PZ sind veröffentlichte Werte, die unverändert verwendet werden. Die Parameter der Paare Molekül–Ionenpaar wurden gemeinsam an die $\ce{CO2}$-Partialdrücke und die kalorimetrischen Absorptionswärmen angepasst. Jedes nicht aufgeführte Paar erhält die Standardwerte von Chen und Evans : $\tau_{m,ca} = 8$ und $\tau_{ca,m} = -4$ für Paare Molekül–Ion, null für Paare Molekül–Molekül (einschließlich Wasser–$\ce{CO2}$ und Amin–$\ce{CO2}$).



<a id="tab:cap_tau"></a>



<table>
<caption>Tabelle 13: Elektrolyt-NRTL-Parameter des Pakets CO<span class="math inline">\(_2\)</span> Capture, <span class="math inline">\(\tau = a + b\,(1/T - 1/298.15\,\mathrm{K})\)</span>. “Wasser, (MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>)” ist <span class="math inline">\(\tau_{m,ca}\)</span> von Wasser um das Ionenpaar; die umgekehrte Reihenfolge ist <span class="math inline">\(\tau_{ca,m}\)</span>.</caption>
<thead>
<tr>
<th style="text-align: left;">Paar</th>
<th style="text-align: right;"><span class="math inline">\(a\)</span></th>
<th style="text-align: right;"><span class="math inline">\(b\)</span> (K)</th>
<th style="text-align: left;">Angepasst an</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Paar</td>
<td style="text-align: right;"><span class="math inline">\(a\)</span></td>
<td style="text-align: right;"><span class="math inline">\(b\)</span> (K)</td>
<td style="text-align: left;">Angepasst an</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Wasser, MEA (Wasser um MEA)</td>
<td style="text-align: right;"><span class="math inline">\(0.8270\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1616.5\)</span></td>
<td style="text-align: left;">Gesamtdruck von MEA + Wasser, 283–363 K <span class="citation" data-cites="Belabbaci2009"></span>; Gesamtdruck und MEA im Dampf, 313–373 K <span class="citation" data-cites="KimSvendsen2008"></span></td>
</tr>
<tr>
<td style="text-align: left;">MEA, Wasser</td>
<td style="text-align: right;"><span class="math inline">\(-1.6974\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1422.8\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">Wasser, (MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.6390\)</span></td>
<td style="text-align: right;"><span class="math inline">\(4330.6\)</span></td>
<td style="text-align: left;"><span class="math inline">\(\ce{CO2}\)</span>-Partialdrücke <span class="citation" data-cites="Jou1995 Wagner2013"></span>; integrale Lösungswärmen <span class="citation" data-cites="Arcis2011"></span></td>
</tr>
<tr>
<td style="text-align: left;">(MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>), Wasser</td>
<td style="text-align: right;"><span class="math inline">\(-4.3474\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1619.4\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">Wasser, (MEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(6.6966\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-3457.6\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">(MEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), Wasser</td>
<td style="text-align: right;"><span class="math inline">\(-3.2317\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1691.2\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Wasser, DEA (Wasser um DEA)</td>
<td style="text-align: right;"><span class="math inline">\(4.7593\)</span></td>
<td style="text-align: right;"><span class="math inline">\(175.1\)</span></td>
<td style="text-align: left;">übernommen aus Posey <span class="citation" data-cites="Posey1996"></span>, Tabelle 3.8 (<span class="math inline">\(\tau = 4.172 + 175.1/T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">DEA, Wasser</td>
<td style="text-align: right;"><span class="math inline">\(-3.4116\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-546.4\)</span></td>
<td style="text-align: left;">übernommen aus Posey <span class="citation" data-cites="Posey1996"></span>, Tabelle 3.8 (<span class="math inline">\(\tau = -1.579 - 546.4/T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Wasser, (DEAH<span class="math inline">\(^{+}\)</span>, DEACOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(11.5183\)</span></td>
<td style="text-align: right;"><span class="math inline">\(554.4\)</span></td>
<td style="text-align: left;"><span class="math inline">\(\ce{CO2}\)</span>-Partialdrücke <span class="citation" data-cites="Ghalib2016 Suleman2016"></span>; integrale Lösungswärmen <span class="citation" data-cites="Arcis2012"></span></td>
</tr>
<tr>
<td style="text-align: left;">(DEAH<span class="math inline">\(^{+}\)</span>, DEACOO<span class="math inline">\(^{-}\)</span>), Wasser</td>
<td style="text-align: right;"><span class="math inline">\(-5.4626\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-458.2\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">Wasser, (DEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.2991\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-4494.8\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">(DEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), Wasser</td>
<td style="text-align: right;"><span class="math inline">\(-4.0348\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1674.2\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Wasser, MDEA (Wasser um MDEA)</td>
<td style="text-align: right;"><span class="math inline">\(-2.8375\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-2679.1\)</span></td>
<td style="text-align: left;">Gesamtdruck, 313–373 K <span class="citation" data-cites="KimSvendsen2008"></span>; Siedetemperatur und MDEA im Dampf, 5 bis 40 kPa <span class="citation" data-cites="Soames2018"></span></td>
</tr>
<tr>
<td style="text-align: left;">MDEA, Wasser</td>
<td style="text-align: right;"><span class="math inline">\(2.5972\)</span></td>
<td style="text-align: right;"><span class="math inline">\(2415.3\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">Wasser, (MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.3416\)</span></td>
<td style="text-align: right;"><span class="math inline">\(3958.8\)</span></td>
<td style="text-align: left;"><span class="math inline">\(\ce{CO2}\)</span>-Partialdrücke <span class="citation" data-cites="Dey2018 Najafloo2015 Xiao2018 Shokouhi2015"></span>; integrale Lösungswärmen <span class="citation" data-cites="Arcis2008 Arcis2009"></span></td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), Wasser</td>
<td style="text-align: right;"><span class="math inline">\(-4.0854\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1532.9\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">MDEA, (MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(14.6616\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), MDEA</td>
<td style="text-align: right;"><span class="math inline">\(3.9382\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Wasser, PZ (Wasser um PZ)</td>
<td colspan="2" style="text-align: left;"><span class="math inline">\(-7.68 + 0.0107\,T\)</span></td>
<td style="text-align: left;">übernommen aus Hilliard <span class="citation" data-cites="Hilliard2008"></span>, Tabelle 9.3-4</td>
</tr>
<tr>
<td style="text-align: left;">PZ, Wasser</td>
<td colspan="2" style="text-align: left;"><span class="math inline">\(-6.42 + 0.0249\,T\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">Wasser, (PZH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(6.7270\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;"><span class="math inline">\(\ce{CO2}\)</span>-Partialdrücke <span class="citation" data-cites="Dugas2011 Ermatchkov2006 Xu2011"></span>; differenzielle Absorptionswärmen, gemessen von Kim (2007) und tabelliert von Hilliard <span class="citation" data-cites="Hilliard2008"></span>; gemeinsam angepasst mit den drei Verschiebungen der Carbamatenthalpien</td>
</tr>
<tr>
<td style="text-align: left;">(PZH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>), Wasser</td>
<td style="text-align: right;"><span class="math inline">\(-3.8619\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">Wasser, (PZH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.3952\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">(PZH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>), Wasser</td>
<td style="text-align: right;"><span class="math inline">\(-5.0428\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">MDEA, PZ (MDEA um PZ)</td>
<td style="text-align: right;"><span class="math inline">\(-0.0629\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;"><span class="math inline">\(\ce{CO2}\)</span>-Partialdrücke über 7 m MDEA/2 m PZ und 5 m MDEA/5 m PZ <span class="citation" data-cites="ChenX2011"></span>; Partialdrücke von PZ und MDEA über denselben Mischungen <span class="citation" data-cites="Nguyen2013"></span></td>
</tr>
<tr>
<td style="text-align: left;">PZ, MDEA</td>
<td style="text-align: right;"><span class="math inline">\(-5.7042\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">Wasser, (MDEAH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(7.0549\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>), Wasser</td>
<td style="text-align: right;"><span class="math inline">\(-4.6114\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">Wasser, (MDEAH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(10.3464\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>), Wasser</td>
<td style="text-align: right;"><span class="math inline">\(-5.3367\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">wie oben</td>
</tr>
</tbody>
</table>



###### Hinweise zu den binären Paaren

Das Paar Wasser–PZ von Hilliard reproduziert die PZ-Partialdrücke über unbeladenem PZ, die Hilliard  gemessen hat (0.9 bis 5 mol/kg, 33 bis 63 °C), innerhalb von 24 % und die von Nguyen  innerhalb von 12 und 21 %, wobei keine dieser Messungen zur Anpassung verwendet wurde. Offene Daten zum Dampf–Flüssig-Gleichgewicht von DEA + Wasser im Bereich des Modells lagen nicht vor: Austgen  und Posey  haben ihre Paare Wasser–DEA hauptsächlich an unveröffentlichte Gesamtdrücke angepasst. Das Paar von Posey reproduziert die von Li et al.  gemessenen Excess-Enthalpien von DEA + Wasser im Mittel auf 5.2 % und liefert eine bessere Anpassung von $\ce{CO2}$ als das Paar von Austgen, weshalb das Paket es verwendet.

##### Phasengleichgewicht und Flash

Die Fugazitäten der scheinbaren Komponenten in der Flüssigkeit sind die ihrer molekularen Spezies in der speziierten Flüssigkeit:


<a id="eq:cap_fw"></a><a id="eq:cap_fa"></a><a id="eq:cap_fc"></a>

\[
\begin{align}
  f_{\ce{H2O}}^{L} &= x_{\ce{H2O}}\,\gamma_{\ce{H2O}}\,P_{\ce{H2O}}^{\mathrm{sat}}(T)
    \tag{30} \\
  f_{\mathrm{Am}}^{L} &= x_{\mathrm{Am}}\,\gamma_{\mathrm{Am}}\,P_{\mathrm{Am}}^{\mathrm{sat}}(T)
    \tag{31} \\
  f_{\ce{CO2}}^{L} &= x_{\ce{CO2(aq)}}\,\gamma_{\ce{CO2(aq)}}^{*}\,H_{\ce{CO2}}(T)\,
    \exp\!\left[\frac{\bar{v}_{\ce{CO2}}^{\infty}\,(P - P_{\ce{H2O}}^{\mathrm{sat}})}{RT}\right]
    \tag{32}
\end{align}
\]


wobei $x_{i}$ und $\gamma_{i}$ der wahre Molenbruch und der Aktivitätskoeffizient sind. $P^{\mathrm{sat}}$ ist der Dampfdruck der reinen Flüssigkeit; bei den Aminen ist es der Dampfdruck der Flüssigkeit auch unterhalb des Schmelzpunkts (Piperazin schmilzt bei 106 °C, DEA bei 28 °C). Die Henry-Konstante von $\ce{CO2}$ in Wasser ist die von Carroll, Slupsky und Mather ,


<a id="eq:cap_henry"></a>

\[
\ln\frac{H_{\ce{CO2}}}{\mathrm{MPa}} = -6.8346 + \frac{1.2817\times10^{4}}{T}
    - \frac{3.7668\times10^{6}}{T^{2}} + \frac{2.997\times10^{8}}{T^{3}}\tag{33}
\]


und $\bar{v}_{\ce{CO2}}^{\infty} = 34$ cm$^{3}$/mol ist das partielle molare Volumen von $\ce{CO2}$ bei unendlicher Verdünnung in Wasser. Der Fugazitätskoeffizient, den der Flash verwendet, ist $\varphi_{i}^{L} = f_{i}^{L}/(x_{i}^{\mathrm{app}}P)$, wobei $x_{i}^{\mathrm{app}}$ der scheinbare Molenbruch ist. Die Dampfphase folgt der Peng–Robinson-Zustandsgleichung .

Die Speziation löst die Gleichgewichtsgleichungen [21](#eq:cap_keq) zusammen mit den Bilanzen jedes Amins, von Kohlenstoff und Sauerstoff und der Elektroneutralität mit dem Newton-Verfahren auf den Logarithmen der wahren Mengen (8 bis 13 Unbekannte), wobei die Ableitungen der Aktivitätskoeffizienten in die Jacobi-Matrix eingehen, mit einer Liniensuche. Jede Speziation startet von der nächstgelegenen der letzten. Andere Gase als $\ce{CO2}$ ($\ce{N2}$, $\ce{O2}$, $\ce{H2S}$ und so weiter) nehmen an keiner Reaktion teil: Sie lösen sich physikalisch (Henry-Gesetz für $\ce{H2S}$ und die überkritischen Gase) und verdünnen nur die wahren Spezies. Das Paket beschreibt daher keine $\ce{H2S}$-Behandlung.

Der PT-Flash löst $\ln K_{i} = \ln\varphi_{i}^{L}(\boldsymbol{x})
- \ln\varphi_{i}^{V}(\boldsymbol{y})$ mit dem Newton-Verfahren auf $\ln K$ nach einigen gedämpften Substitutionsschritten. Nahe einer Beladung von 0.5 mol/mol steigt der $\ce{CO2}$-Partialdruck innerhalb weniger Hundertstel Beladung um das Zehnfache, und die einfache sukzessive Substitution oszilliert dort. Die Rachford–Rice-Gleichung wird als negativer Flash gelöst, sodass die PV- und TV-Flashes den Siede- oder Taupunkt durch Einschließen auf einem stetigen Dampfanteil bestimmen. Die PH- und PS-Flashes rufen den PT-Flash auf; für MDEA + PZ schließen sie die Temperatur direkt ein, weil die steile Siedekurve der Mischung nahe ihrem Siedepunkt den Standard-PH-Algorithmus bei einer falschen Temperatur anhalten könnte. Eine Probeflüssigkeit, in der $\ce{CO2}$ mehr als die Hälfte von Wasser + Amin + $\ce{CO2}$ ausmacht, liegt außerhalb des Modells und erhält die weiter unten beschriebenen molekularen Fugazitäten für Ströme ohne Amin.

##### Enthalpie und Entropie

Die partielle molare Enthalpie einer Komponente relativ zu ihrem idealen Gas ergibt sich aus der Temperaturabhängigkeit ihrer Fugazität in der Flüssigkeit:


<a id="eq:cap_hbar"></a>

\[
\bar{H}_{i} - H_{i}^{\mathrm{ig}} = -RT^{2}
    \left(\frac{\partial\ln f_{i}^{L}}{\partial T}\right)_{P,\boldsymbol{x}^{\mathrm{app}}}\tag{34}
\]


Für $\ce{CO2}$, das auf seiner Idealgas-Referenz gehalten wird, enthält dieser Term die Wärme der physikalischen Lösung, die Enthalpien der Reaktionen (über die Temperatursteigungen ihrer Konstanten) und die Excess-Enthalpie des Elektrolyt-NRTL-Modells, sodass sich die Absorptionswärme aus der Enthalpiebilanz jeder Grundoperation ergibt. Wasser und das Amin behalten die Verdampfungswärme des Pakets für den Anteil $\partial\ln P^{\mathrm{sat}}/\partial T$ und fügen $-RT^{2}\,\partial\ln(x\gamma)/\partial T$ ihrer wahren Spezies hinzu. Die Ableitungen sind zentrale Differenzen aus Speziationen bei $T \pm 0.01$ K. Die Entropie ist über $G^{R} = RT\sum_{i} x_{i}^{\mathrm{app}}\ln(f_{i}/f_{i}^{\mathrm{ref}})$ mit denselben Referenzfugazitäten mit der Enthalpie konsistent.

Eine Flüssigkeit ohne Amin erhält die Enthalpie der Elektrolyt-Pakete (ideales Gas abzüglich der Verdampfungswärme), dazu die Excess-Enthalpie der Sole, wenn diese Option aktiviert ist (Abschnitt [CO$_2$-Speicherung (Duan–Sun)](#sec:ccus_storage)). Die Enthalpie und Entropie des Dampfes sind die Werte des idealen Gases plus das Residuum der Dampfwurzel nach Peng–Robinson, mit denselben $k_{ij}$ wie bei den Dampffugazitäten: Für $\ce{CO2}$ bei 40 °C und 30 bar beträgt die Residualenthalpie $-28.9$ kJ/kg (CoolProp $-28.1$), und ein $\ce{CO2}$-Verdichter von 1.5 auf 30 bar bei einem Wirkungsgrad von 75 % benötigt 1425.4 kW (CoolProp 1423.8 kW).

##### Dichte der Flüssigkeit

Die Dichte der Flüssigkeit ergibt sich aus einem molaren Volumen auf der Basis scheinbarer Molenbrüche:


<a id="eq:cap_density"></a>

\[
V = x_{W}V_{W}(T) + x_{A}V_{A}(T) + x_{W}x_{A}(k_{0} + k_{1}\theta)
      + x_{C}(k_{2} + k_{3}\theta),
  \qquad \theta = T - 298.15\,\mathrm{K},
  \qquad \rho = M/V\tag{35}
\]


wobei W, A und C für Wasser, das Amin und $\ce{CO2}$ stehen, $V_{A} = A_{0} + A_{1}\theta$ und $V_{W}$ eine quadratische Anpassung an die IAPWS-95-Dichte von Wasser bei 0.1 MPa ist . Das scheinbare molare Volumen von $\ce{CO2}$ liegt nahe null (etwa 0.4 cm$^{3}$/mol bei MEA): Das Carbamat und das Bicarbonat, die es bildet, beanspruchen fast keinen Raum, weshalb ein beladenes Lösungsmittel dichter ist als ein armes. Die Parameter wurden an Amundsen, Øi und Eimer  für MEA, Han et al.  für DEA und MDEA sowie Freeman und Rochelle  mit Samanta und Bandyopadhyay  für PZ angepasst. Für Piperazin sind $V_{A}$ und $k_{0}$ angepasste Konstanten der wässrigen Lösung und geben nicht das Volumen von flüssigem Piperazin wieder. Die Mischung MDEA + PZ übernimmt die Terme jedes Amins, wobei der Term $\ce{CO2}$ mit den Molenbrüchen der Amine gewichtet wird, und einen Kreuzterm $x_{\mathrm{MDEA}}x_{\mathrm{PZ}}k_{MP}$, der an arme Mischungen angepasst wurde . Jede andere gelöste Komponente fügt ihr eigenes molares Flüssigkeitsvolumen hinzu.

##### pH-Wert und Ionenstärke

Der pH-Wert und die Ionenstärke einer Flüssigkeit ergeben sich aus ihrer Speziation. Der pH-Wert bezieht sich auf die Molalitätsskala,


<a id="eq:cap_ph"></a>

\[
\mathrm{pH} = -\log_{10}\!\left(\frac{x_{\ce{H+}}\,\gamma_{\ce{H+}}^{*}}{M_{w}}\right)\tag{36}
\]


wobei der Aktivitätskoeffizient des Modells von der Molenbruchskala auf die Molalitätsskala umgerechnet wird.

##### Anwendungsbereich und Einschränkungen

Das Paket erkennt das Amin an seiner CAS-Nummer, dann an seinem Namen (Groß- und Kleinschreibung, Leerzeichen und Satzzeichen werden ignoriert). Je nach Komponentenliste nimmt es einen von drei Pfaden:

- Wasser mit MEA, DEA, MDEA, PZ oder MDEA mit PZ (keine Ionen oder Salze): das oben beschriebene Elektrolyt-NRTL-Modell mit chemischem Gleichgewicht.

- Wasser und Gase ohne Amin: ein molekularer Flash mit dem Dampfdruck für Wasser, dem Henry-Gesetz für $\ce{CO2}$ und $\ce{H2S}$ (auch unterhalb ihrer kritischen Temperatur, wenn Wasser vorhanden ist) und Peng–Robinson für den Dampf.

- Wasser mit Ionen oder Salzen und ohne Amin: die Elektrolytspeziation des Basis-Elektrolytpakets.

Das Paket lehnt mit einer Meldung im Flash AMP und jede Aminmischung außer MDEA + PZ sowie jedes Amin zusammen mit Ionen oder Salzen ab (hitzestabile Salze, $\ce{Na+}$, $\ce{Cl-}$ und so weiter). Das Modell hat keine Parameter für andere Ionen, und die Ionenspeziation des Basispakets enthält keine dazu passende Aminchemie.

Die wichtigsten Einschränkungen sind:

- **Angepasste Bereiche:** MEA: 15 und 30 Massen-% (2.8 bis 7.3 mol/kg), 313 bis 393 K. DEA: 2 und 4 M, 303 bis 353 K. MDEA: 298 bis 363 K, mit den Wärmen bei 322.5 und 372.9 K; oberhalb von 100 °C beruht die Löslichkeit auf der Protonierungskonstante von Posey (Daten bis 150 °C) und auf den Wärmen. PZ: 1 bis 12 mol/kg, 313 bis 423 K. MDEA + PZ: Die Kreuzparameter beruhen auf zwei Zusammensetzungen (7 m/2 m und 5 m/5 m) von 40 bis 100 °C; oberhalb von 100 °C liegt die Mischung 7/2 etwa um den Faktor 2 unter Xu . $\ce{CO2}$-Partialdrücke bis 1.2 MPa (MEA bis 500 kPa). Oberhalb von 120 °C werden die Carbamatkonstanten von MEA und DEA nach Austgen extrapoliert.

- **Festes Piperazin:** Das feste PZ-Hexahydrat (und, in sehr reichen Lösungen, das Hydrat von $\mathrm{H^{+}PZCOO^{-}}$) wird nicht modelliert. Freeman  stellt fest, dass 8 bis 10 mol/kg PZ unterhalb von etwa 0.22 bis 0.25 mol $\ce{CO2}$ je mol Alkalinität bei 21 °C und unterhalb von etwa 0.05 bei 40 °C unlöslich sind. Ein Flash in diesen Bereichen liefert eine Flüssigkeit, die tatsächlich ausfallen würde.

- **Absorptionswärme von PZ bei 120 °C:** Die differenziellen Wärmen von Kim (2007) bei 393 K liegen 25 bis 35 kJ/mol über dem Modell, während seine Wärmen bei 313 und 353 K und die Temperatursteigung der Löslichkeitsdaten die Wärme bei etwa 70 bis 82 kJ/mol ansetzen. Die Modellwärme von 8 mol/kg PZ bei 0.5 mol/mol beträgt 80, 73, 67 und 63 kJ/mol bei 40, 80, 120 und 150 °C.

- **Kinetik von MDEA:** Der Flash ist ein Gleichgewichts-Flash. Die langsame Reaktion von $\ce{CO2}$ mit MDEA in einem realen Absorber wird nicht modelliert; ein ratenbasiertes Kolonnenmodell muss sie liefern.

- **Paar Wasser–DEA:** Das Paar stammt von Posey, der es an unveröffentlichte Gesamtdrücke angepasst hat; die einzige offene Prüfung ist die Excess-Enthalpie von DEA + Wasser. Die Gesamtdrücke von Shin und Kim  bei 393 K ergeben einen Aktivitätskoeffizienten von Wasser von 2.5 bei $x_{\ce{H2O}} = 0.23$, wo beide veröffentlichten Paare Wasser–DEA 0.48 bis 0.5 liefern, und wurden nicht verwendet.

- **Wärmen von MEA:** Die differenzielle Wärme bei 313 K ist um bis zu 13 kJ/mol stärker exotherm als die Kalorimetrie von Mondal et al.  zwischen 0.2 und 0.45 mol/mol, während die integralen Wärmen von Arcis et al. bei 322.5 K, denen die Anpassung folgt, bei $-88$ bis $-97$ kJ/mol liegen.

- **Flüchtigkeit des Amins:** Es lag keine gemessene MEA-Flüchtigkeit über beladenen Lösungen vor; MEA im Dampf ergibt sich aus den Parametern Wasser–MEA und der Speziation (etwa 1.9 Pa über 30 Massen-% MEA bei 0.4 mol/mol und 40 °C). MDEA im Dampf über MDEA-reichen Mischungen liegt etwa 50 % über den Daten von Soames et al. (Tabelle [16](#tab:capture_amine_volatility)).

- **Rechengeschwindigkeit:** Die PZ-Speziation mit elf wahren Spezies benötigt etwa die doppelte Zeit wie MEA; die Mischung MDEA + PZ mit dreizehn etwa das Dreifache von MDEA allein.

##### Validierung

Die Tabellen [14](#tab:capture_co2_solubility) bis [17](#tab:capture_density) vergleichen das Paket mit experimentellen Daten. Sie wurden mit dem Skript `validate.py` im Ordner Fitting des Paketquelltextes (`Capture/Fitting`) erzeugt, das das ausgelieferte Paket für jeden Datenpunkt aufruft: Fugazitäten der Flüssigkeit, Enthalpien und Dichten bei der scheinbaren Zusammensetzung jedes Punktes, ohne Flash. Derselbe Ordner enthält die Datendateien (eine je Quelle, mit Zitat, DOI und der Verwendung jeder Zeile), die Anpassungsskripte und die Ergebnisse Punkt für Punkt.

Die Spalte *Verwendung* gibt an, wie jeder Datensatz in das Paket eingegangen ist: *angepasst* bedeutet, dass die Parameter daran regressiert wurden, *geprüft* bedeutet, dass er nur verglichen wurde. Der gemessene $\ce{CO2}$-Partialdruck wird mit dem zweiten Virialkoeffizienten von $\ce{CO2}$ in eine Fugazität umgerechnet und mit der $\ce{CO2}$-Fugazität der Flüssigkeit verglichen; bei Datensätzen, die den Gesamtdruck angeben, ist der $\ce{CO2}$-Partialdruck der Gesamtdruck abzüglich des Wasserpartialdrucks nach dem Raoultschen Gesetz. Die Spalte der Beladung gibt die mittlere Differenz zwischen der gemessenen Beladung und der Beladung an, bei der das Paket den gemessenen Partialdruck erreicht. Die integrale Lösungswärme ist die Enthalpie der beladenen Flüssigkeit abzüglich der der armen Flüssigkeit und des $\ce{CO2}$-Gases bei $T$ und $P$, je mol $\ce{CO2}$; die differenzielle Wärme ist dasselbe über einen Beladungsschritt von 0.02 mol/mol.

Einige Punkte wurden weggelassen: die Daten von Wagner et al. oberhalb von 500 kPa $\ce{CO2}$, die anderen $\ce{CO2}$-Daten oberhalb von 1.2 MPa, die Daten von PZ und MDEA + PZ oberhalb von 150 °C und die Wärmen von Arcis et al. jenseits der Löslichkeitsgrenze jedes Laufs (mit den MEA-Läufen bei etwa 5 MPa und 372.9 K).

Mehrere Datensätze widersprechen den anderen, und die Anpassung folgt der Mehrheit:

- MDEA: Die Datensätze von Dey et al., Zoghi et al. und Harris et al. liegen bei gleicher Konzentration und Temperatur um den Faktor 2 bis 8 von den anderen entfernt. Bei 313 K und etwa 0.47 mol/mol geben Dey et al. 8 kPa in 30 Massen-% MDEA an, wo Leontiadis et al. 20 kPa in 23.4 Massen-% angeben.

- PZ: Die Datensätze von Bougie und Iliuta, Dash et al. und Suleman et al. weichen von den Daten der University of Texas und von Maurer beim $\ce{CO2}$-Partialdruck bei gleicher Beladung um ein bis drei Größenordnungen ab (bei 4.35 mol/kg PZ bei 0.77 mol/mol und 308 K 1048 kPa gegenüber etwa 3 kPa vom Modell, das dort Dugas und Rochelle folgt).

- DEA: Ghalib et al. und Suleman et al. widersprechen einander zwischen 0.5 und 0.8 mol/mol bei 313 K; das Modell liegt bis zu 70 % über dem ersten und bis zu 30 % unter dem zweiten. Die Punkte von Han und Wee, gelesen als Gramm $\ce{CO2}$ je kg Lösungsmittel, liegen 0.1 bis 0.15 mol/mol unter dem Modell oberhalb von 20 Massen-% DEA.

- MEA: Nahe 0.5 mol/mol widersprechen sich Jou et al. und Wagner et al. um etwa den Faktor 2 bei 313 K; das Modell liegt dazwischen.

Die Kurzbezeichnungen in den Tabellen beziehen sich auf die folgenden Quellen. Löslichkeit von $\ce{CO2}$: Jou 1995 , Tong 2012 , Wagner 2013 , Dugas 2011 , Li 2015 , Bernhardsen 2019 , Ghalib 2016 , Suleman 2016 , Dash 2011 (DEA) , Han 2017 , Dey 2018 , Najafloo 2015 , Xiao 2018 , Shokouhi 2015 , Leontiadis 2019 , Zoghi 2012 , Shirazizadeh 2019 , Harris 2009 , Sairi 2015 , Arcis 2008, 2009 , Ermatchkov 2006 , Xu 2011 , Hilliard 2008 , Bougie 2011 , Dash 2011 (PZ) , Chen 2011 . Wärmen: Arcis 2008 bis 2012 , Mondal 2017 , Ojala 2014  und Kim 2007, tabelliert von Hilliard . Amin und Wasser: Belabbaci 2009 , Kim 2008 , Soames 2018 , Barreau 2007 , Li 2015 , Shin 2023 , Hilliard 2008 , Nguyen 2013 . Dichte: Amundsen 2009 , Han 2012 , Jayarathna 2012 , Freeman 2011 , Samanta 2006 , Muhammad 2009 , Derks 2005 , Derks 2008 , Speyer 2010 , Paul 2006 , Böttger 2009 , Kessler 2019 , Frailie 2014 .



<a id="tab:capture_co2_solubility"></a>



| System | Quelle | Bedingungen | Verwendung | $n$ | $p_{\mathrm{CO_2}}$ AAD (%) | Bias (%) | $|\ln|$ | Beladung AAD (mol/mol) |
|:---|:---|:---|:--:|---:|---:|---:|---:|---:|
| MEA | Jou 1995 | mol/kg, 313-393 K | angepasst | $17$ | $41$ | $+34$ | $0.31$ | $0.013$ |
| MEA | Tong 2012 | mol/kg, 313-393 K | geprüft | $17$ | $35$ | $+7$ | $0.30$ | $0.019$ |
| MEA | Wagner 2013 | -7.3 mol/kg, 313-393 K | angepasst | $59$ | $14$ | $-8$ | $0.15$ | $0.008$ |
| MEA | Dugas 2011 | -13.0 mol/kg, 313-373 K | geprüft | $50$ | $18$ | $+3$ | $0.19$ | $0.009$ |
| MEA | Li 2015 | mol/kg, 313-393 K | geprüft | $31$ | $18$ | $-12$ | $0.21$ | $0.013$ |
| MEA | Bernhardsen 2019 | mol/kg, 313-393 K | geprüft | $50$ | $20$ | $+3$ | $0.18$ | $0.009$ |
| DEA | Ghalib 2016 | mol/kg, 313-353 K | angepasst | $15$ | $29$ | $+8$ | $0.29$ | $0.025$ |
| DEA | Suleman 2016 | -6.4 mol/kg, 303-343 K | angepasst | $18$ | $15$ | $-4$ | $0.15$ | $0.016$ |
| DEA | Dash 2011 | mol/kg, 323 K | geprüft | $11$ | $12$ | $-7$ | $0.13$ | $0.011$ |
| DEA | Han 2017 | -9.7 mol/kg, 298 K | geprüft | $5$ | $65$ | $-64$ | $1.69$ | $0.111$ |
| MDEA | Dey 2018 | mol/kg, 313 K | angepasst | $9$ | $97$ | $+97$ | $0.67$ | $0.102$ |
| MDEA | Najafloo 2015 | -5.4 mol/kg, 313-358 K | angepasst | $29$ | $12$ | $-7$ | $0.13$ | $0.019$ |
| MDEA | Najafloo 2015, Gesamtdruck | mol/kg, 298-348 K | geprüft | $25$ | $15$ | $-13$ | $0.18$ | $0.019$ |
| MDEA | Xiao 2018 | mol/kg, 298-313 K | angepasst | $20$ | $20$ | $-19$ | $0.24$ | $0.044$ |
| MDEA | Shokouhi 2015 | mol/kg, 303-363 K | angepasst | $23$ | $12$ | $-2$ | $0.14$ | $0.017$ |
| MDEA | Leontiadis 2019 | -2.6 mol/kg, 298-333 K | geprüft | $69$ | $14$ | $-13$ | $0.15$ | $0.019$ |
| MDEA | Suleman 2016 | -7.1 mol/kg, 303-343 K | geprüft | $18$ | $40$ | $-6$ | $0.44$ | $0.065$ |
| MDEA | Zoghi 2012 | -8.1 mol/kg, 313-343 K | geprüft | $17$ | $71$ | $-71$ | $1.40$ | $0.230$ |
| MDEA | Shirazizadeh 2019 | mol/kg, 313 K | geprüft | $5$ | $6$ | $-5$ | $0.07$ | $0.008$ |
| MDEA | Harris 2009 | mol/kg, 313 K | geprüft | $3$ | $83$ | $-83$ | $1.99$ | $0.285$ |
| MDEA | Sairi 2015 | mol/kg, 303 K | geprüft | $3$ | $18$ | $-11$ | $0.20$ | $0.038$ |
| MDEA | Arcis 2008, 2009, Löslichkeitsgrenzen | -3.6 mol/kg, 322-373 K | geprüft | $8$ | $17$ | $+7$ | $0.16$ | $0.026$ |
| PZ | Dugas 2011 | -12.0 mol/kg, 313-373 K | angepasst | $43$ | $32$ | $+26$ | $0.26$ | $0.028$ |
| PZ | Ermatchkov 2006 | -4.4 mol/kg, 313-393 K | angepasst | $52$ | $16$ | $-9$ | $0.20$ | $0.015$ |
| PZ | Xu 2011 | -9.9 mol/kg, 354-423 K | angepasst | $123$ | $28$ | $+6$ | $0.27$ | $0.034$ |
| PZ | Hilliard 2008 | -5.2 mol/kg, 313-333 K | geprüft | $62$ | $28$ | $+20$ | $0.25$ | $0.024$ |
| PZ | Bougie 2011 | -2.0 mol/kg, 287-313 K | geprüft | $56$ | $61$ | $-38$ | $1.59$ | $0.125$ |
| PZ | Suleman 2016 | -6.0 mol/kg, 303-343 K | geprüft | $15$ | $60$ | $-18$ | $0.78$ | $0.056$ |
| PZ | Dash 2011 | -7.2 mol/kg, 298-328 K | geprüft | $293$ | $55$ | $-52$ | $1.42$ | $0.113$ |
| MDEA + PZ | Chen 2011 | m MDEA/2 m PZ, 313-373 K | angepasst | $13$ | $19$ | $-16$ | $0.24$ | $0.011$ |
| MDEA + PZ | Chen 2011 | m MDEA/5 m PZ, 313-373 K | angepasst | $13$ | $20$ | $+17$ | $0.18$ | $0.017$ |
| MDEA + PZ | Xu 2011 | m MDEA/2 m PZ, 373-423 K | geprüft | $14$ | $51$ | $-51$ | $0.74$ | $0.111$ |
| MDEA + PZ | Xu 2011 | m MDEA/5 m PZ, 373-423 K | geprüft | $10$ | $23$ | $-23$ | $0.28$ | $0.055$ |

Tabelle 14: CO$_2$-Partialdruck über wässrigen Aminen, beladen mit CO$_2$: das Paket CO$_2$ Capture im Vergleich mit experimentellen Daten. pCO$_2$: 100 (ber./exp. - 1) bei der gemessenen Beladung; $|\ln|$: Mittelwert von $|\ln(\mathrm{calc}/\mathrm{exp})|$; Beladung: Mittelwert von \|ber. - exp.\| der Beladung, bei der das Paket den gemessenen pCO$_2$ erreicht. Beladungen in mol CO$_2$ je mol Amin (MDEA + PZ: je mol MDEA + PZ).



angepasst: Die Parameter des Pakets wurden an diese Daten regressiert; geprüft: nur verglichen. pCO$_2$ der Datensätze mit Gesamtdruck ist der Gesamtdruck abzüglich des Wasserpartialdrucks (Raoult).



<a id="tab:capture_heat"></a>



| System | Quelle | Wärme | Bedingungen | Verwendung | $n$ | AAD (kJ/mol) | Bias (kJ/mol) | Max (kJ/mol) |
|:---|:---|:---|:---|:--:|---:|---:|---:|---:|
| MEA | Arcis 2011 | integral | 2.9-7.0 mol/kg, 322.5 K | angepasst | $46$ | $3.2$ | $+0.5$ | $11.2$ |
| MEA | Arcis 2011 | integral | 2.9-7.0 mol/kg, 372.9 K | angepasst | $90$ | $3.9$ | $-1.3$ | $13.0$ |
| MEA | Mondal 2017 | differenziell | 7.0 mol/kg, 313.1 K | geprüft | $10$ | $7.9$ | $-7.3$ | $12.4$ |
| MEA | Ojala 2014 | integral | 1.8-4.1 mol/kg, 298.0 K | geprüft | $8$ | $2.1$ | $+2.0$ | $3.7$ |
| DEA | Arcis 2012 | integral | 1.7-4.1 mol/kg, 322.5 K | angepasst | $75$ | $3.3$ | $-0.1$ | $8.4$ |
| DEA | Arcis 2012 | integral | 1.7-4.1 mol/kg, 372.9 K | angepasst | $52$ | $4.3$ | $-1.2$ | $11.2$ |
| MDEA | Arcis 2008 | integral | 1.5-3.6 mol/kg, 322.5 K | angepasst | $61$ | $3.2$ | $+2.8$ | $6.5$ |
| MDEA | Arcis 2009 | integral | 1.5-3.6 mol/kg, 372.9 K | angepasst | $70$ | $3.8$ | $-3.6$ | $13.4$ |
| PZ | Kim 2007 | differenziell | 2.4 mol/kg, 313.1 K | angepasst | $17$ | $6.0$ | $-5.1$ | $9.5$ |
| PZ | Kim 2007 | differenziell | 2.4 mol/kg, 353.1 K | angepasst | $16$ | $7.1$ | $+6.7$ | $13.2$ |
| PZ | Kim 2007 | differenziell | 2.4 mol/kg, 393.1 K | geprüft | $14$ | $32.8$ | $+32.8$ | $45.8$ |

Tabelle 15: Absorptionswärme von CO$_2$ in wässrigen Aminen: das Paket CO$_2$ Capture (Enthalpie der beladenen Flüssigkeit abzüglich der der armen Flüssigkeit und des CO$_2$-Gases) im Vergleich mit kalorimetrischen Daten, ber. - exp. in kJ/mol CO$_2$.



Integrale Wärme: von der Beladung null bis zur gemessenen Beladung; differenzielle Wärme: partielle molare Absorptionsenthalpie bei der gemessenen Beladung.



<a id="tab:capture_amine_volatility"></a>



| System | Größe | Quelle | Bedingungen | Verwendung | $n$ | AAD | Bias | Max | Einheit |
|:---|:---|:---|:---|:---|:--:|---:|---:|---:|:---|
| MEA + Wasser | Gesamtdruck | Belabbaci 2009 | -363 K | angepasst | $72$ | $2.7$ | $-0.3$ | $6.4$ | % |
| MEA + Wasser | Gesamtdruck | Kim 2008 | -373 K | angepasst | $86$ | $1.2$ | $-0.5$ | $5.3$ | % |
| MEA + Wasser | MEA-Dampfanteil | Kim 2008 | -373 K | angepasst | $56$ | $13.7$ | $+1.4$ | $59.6$ | % |
| MDEA + Wasser | Gesamtdruck | Kim 2008 | -373 K | angepasst | $58$ | $0.7$ | $+0.1$ | $3.0$ | % |
| MDEA + Wasser | Siedetemperatur | Soames 2018 | -40 kPa | angepasst | $33$ | $0.8$ | $+0.2$ | $2.7$ | K |
| MDEA + Wasser | MDEA-Dampfanteil | Soames 2018 | -40 kPa | angepasst | $25$ | $46.9$ | $+46.9$ | $105.1$ | % |
| MDEA + Wasser | Siedetemperatur | Barreau 2007 | -90 kPa | geprüft | $9$ | $1.6$ | $-0.3$ | $4.2$ | K |
| DEA + Wasser | Excess-Enthalpie | Li 2015 | K | geprüft | $8$ | $5.2$ | $-4.5$ | $7.2$ | % |
| DEA + Wasser | Gesamtdruck | Shin 2023 | K | nicht verwendet | $18$ | $35.4$ | $-35.4$ | $80.9$ | % |
| PZ | PZ-Partialdruck | Hilliard 2008 | -5.0 mol/kg, 306-337 K | geprüft | $46$ | $23.8$ | $-22.5$ | $47.6$ | % |
| PZ | PZ-Partialdruck | Nguyen 2013 | mol/kg, 313-343 K | geprüft | $7$ | $12.2$ | $+2.3$ | $24.6$ | % |
| PZ | PZ-Partialdruck | Nguyen 2013, Aktivität | -10.0 mol/kg, 333 K | geprüft | $4$ | $21.4$ | $-8.0$ | $34.4$ | % |
| MDEA + PZ | MDEA-Partialdruck | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | angepasst | $28$ | $23.0$ | $+21.0$ | $55.5$ | % |
| MDEA + PZ | PZ-Partialdruck | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | angepasst | $28$ | $43.1$ | $-43.1$ | $57.9$ | % |
| MDEA + PZ | CO$_2$-Partialdruck | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | geprüft | $14$ | $10.4$ | $+3.9$ | $24.1$ | % |

Tabelle 16: Dampf–Flüssig-Gleichgewicht von Amin und Wasser: das Paket CO$_2$ Capture im Vergleich mit experimentellen Daten (Amin + Wasser ohne CO$_2$ sowie die Partialdrücke der Amine über unbeladenen und beladenen Lösungsmitteln).



DEA und PZ: Die Paare Wasser-Amin werden wie veröffentlicht übernommen (Posey 1996; Hilliard 2008). Shin 2023 wird angegeben und nicht verwendet (siehe die README der Anpassungsdaten).



<a id="tab:capture_density"></a>



| System | Quelle | Bedingungen | Verwendung | $n$ | AAD (kg/m$^3$) | Bias (kg/m$^3$) | Max (kg/m$^3$) |
|:---|:---|:---|:---|:--:|---:|---:|---:|
| MEA | Amundsen 2009 | arm und beladen, 298-353 K | angepasst | $103$ | $2.6$ | $+0.1$ | $7.2$ |
| DEA | Han 2012 | arm und beladen, 298-393 K | angepasst | $278$ | $1.2$ | $-0.2$ | $4.6$ |
| DEA | Jayarathna 2012 | arm und beladen, 293-423 K | geprüft | $304$ | $3.8$ | $+3.8$ | $10.8$ |
| MDEA | Han 2012 | arm und beladen, 298-393 K | angepasst | $271$ | $2.0$ | $-0.4$ | $8.2$ |
| MDEA | Jayarathna 2012 | arm und beladen, 293-423 K | geprüft | $247$ | $2.8$ | $+2.1$ | $11.5$ |
| PZ | Freeman 2011 | arm und beladen, 293-333 K | angepasst | $147$ | $3.7$ | $+0.1$ | $17.4$ |
| PZ | Samanta 2006 | arm, 298-333 K | angepasst | $32$ | $0.9$ | $-0.9$ | $2.5$ |
| PZ | Muhammad 2009 | arm, 298-338 K | geprüft | $27$ | $0.7$ | $-0.4$ | $1.0$ |
| PZ | Derks 2005 | arm, 293-323 K | geprüft | $19$ | $0.4$ | $-0.1$ | $0.7$ |
| PZ | Speyer 2010 | arm, 293 K | geprüft | $6$ | $0.2$ | $+0.2$ | $0.6$ |
| MDEA + PZ | Paul 2006 | arm, 288-333 K | angepasst | $40$ | $1.7$ | $-1.4$ | $3.3$ |
| MDEA + PZ | Muhammad 2009 | arm, 298-338 K | angepasst | $54$ | $2.4$ | $+1.7$ | $9.7$ |
| MDEA + PZ | Derks 2008 | arm, 293-323 K | angepasst | $78$ | $1.4$ | $-1.4$ | $2.9$ |
| MDEA + PZ | Böttger 2009 | arm, 289-303 K | angepasst | $24$ | $1.0$ | $-1.0$ | $2.1$ |
| MDEA + PZ | Kessler 2019 | arm, 293-353 K | angepasst | $7$ | $3.9$ | $-3.9$ | $4.6$ |
| MDEA + PZ | Speyer 2010 | arm, 293 K | angepasst | $37$ | $1.1$ | $-0.5$ | $3.1$ |
| MDEA + PZ | Frailie 2014 | arm und beladen, 293-333 K | geprüft | $16$ | $2.0$ | $-1.9$ | $4.9$ |

Tabelle 17: Dichte wässriger Amine, arm und beladen mit CO$_2$: das Paket CO$_2$ Capture im Vergleich mit experimentellen Daten, ber. - exp. in kg/m$^3$.



MDEA + PZ: die Parameter jedes Amins plus ein MDEA-PZ-Term, der an die armen Mischungen angepasst wurde.

###### Anwendungsgebiete

- **CO$_2$-Abscheidung nach der Verbrennung:** Auslegung von Absorber und Stripper mit MEA, PZ oder MDEA + PZ, einschließlich der Heizleistung des Verdampfers über die Absorptionswärme.

- **CO$_2$-Entfernung aus Erdgas und Synthesegas:** Lösungsmittel MDEA und MDEA + PZ (nur Gleichgewicht; $\ce{H2S}$ ist nicht Teil der Chemie).

- **Vergleich von Lösungsmitteln:** $\ce{CO2}$-Kapazität, Partialdruckkurven und Regenerationswärme der fünf Lösungsmittel.

#### CO$_2$-Transport (Span-Wagner / PR) {#sec:ccus_transport}

##### Überblick {#überblick-81}

Das Stoffdatenpaket CO$_2$ Transport liefert hochgenaue thermodynamische Eigenschaften und Transporteigenschaften für CO$_2$-reiche Ströme in Rohrleitungs- und Schiffstransportanwendungen. Je nach Reinheit des Stroms werden zwei Bereiche der Zustandsgleichung verwendet:

- **Reines CO$_2$** ($x_{\ce{CO2}} > 0.9999$): die Mehrparameter-Zustandsgleichung von Span–Wagner , eine Formulierung der freien Helmholtz-Energie mit 42 Termen, die der Referenzstandard von IUPAC/NIST für CO$_2$ ist.

- **CO$_2$ mit Verunreinigungen** ($x_{\ce{CO2}} \leq 0.9999$): die Peng–Robinson-Zustandsgleichung  mit transportspezifischen binären Wechselwirkungsparametern ($k_{ij}$).

##### Zustandsgleichung von Span–Wagner

Die dimensionslose freie Helmholtz-Energie wird ausgedrückt als


<a id="eq:sw_helmholtz"></a>

\[
\frac{a(\rho,T)}{RT} = \alpha(\delta,\tau) = \alpha^{0}(\delta,\tau) + \alpha^{r}(\delta,\tau)\tag{37}
\]


wobei $\delta = \rho/\rho_{c}$ und $\tau = T_{c}/T$ die reduzierte Dichte und die inverse reduzierte Temperatur sind, mit den kritischen Parametern $T_{c} = 304.1282$ K, $P_{c} = 73.773$ bar, $\rho_{c} = 467.6$ kg/m$^{3}$.

Der Residualanteil $\alpha^{r}$ enthält 42 Terme : 7 polynomiale, 27 exponentielle, 5 glockenförmige Gauß-Terme und 3 nichtanalytische Terme:


<a id="eq:sw_residual"></a>

\[
\begin{multline}
  \alpha^{r}(\delta,\tau) =
    \sum_{i=1}^{7} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}
    + \sum_{i=8}^{34} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}\,
      e^{-\delta^{c_{i}}} \\
    + \sum_{i=35}^{39} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}\,
      e^{-\alpha_{i}(\delta-\varepsilon_{i})^{2} - \beta_{i}(\tau-\gamma_{i})^{2}}
    + \sum_{i=40}^{42} n_{i}\,\Delta^{b_{i}}\,\delta\,\psi
  \tag{38}
\end{multline}
\]


mit $\Delta = \theta^{2} + B_{i}[(\delta-1)^{2}]^{a_{i}}$, $\theta = (1-\tau) + A_{i}[(\delta-1)^{2}]^{1/(2\beta_{i})}$ und $\psi = e^{-C_{i}(\delta-1)^{2} - D_{i}(\tau-1)^{2}}$. Alle thermodynamischen Eigenschaften (Druck, Enthalpie, Entropie, Wärmekapazität, Schallgeschwindigkeit, Fugazitätskoeffizient) ergeben sich als analytische Ableitungen von $\alpha(\delta,\tau)$. Die Dichte wird durch iterative Lösung von $P = \rho RT(1 + \delta\,\partial\alpha^{r}/\partial\delta)$ bestimmt.

Das Paket entnimmt Dichte, Enthalpie, Entropie, Fugazität, Wärmekapazitäten und Schallgeschwindigkeit der Gleichung von Span–Wagner (reines $\ce{CO2}$) oder der von Peng–Robinson mit den Transport-$k_{ij}$ (Mischungen, exakte $C_{p}$ und $C_{v}$ der Zustandsgleichung). Für reines $\ce{CO2}$ stimmen die Wärmekapazitäten und die Schallgeschwindigkeit mit der Referenzimplementierung (CoolProp) auf 0.00 % bei 12 Punkten des Gas-, Flüssigkeits-, dichten und nahkritischen Bereichs überein; bei 25 °C und 110 bar zeigt der Strom $C_{p} = 2.694$ kJ/(kg$\cdot$K), $C_{v} = 0.937$ kJ/(kg$\cdot$K) und $w = 456.4$ m/s, die NIST-Werte. Für 95 % $\ce{CO2}$ mit 5 % $\ce{N2}$ liegt $C_{p}$ nach Peng–Robinson innerhalb von 1 bis 9 %, $C_{v}$ 5 bis 10 % zu niedrig und die Schallgeschwindigkeit innerhalb von 4 % eines Mehrparameter-Mischungsmodells.

##### Transporteigenschaften

###### Viskosität

Die Korrelation von Fenghour–Vesovic–Wakeham  zerlegt die Viskosität in Beiträge des verdünnten Gases, der Anfangsdichte und einen Residualbeitrag:


<a id="eq:co2_visc"></a>

\[
\eta(\rho,T) = \eta_{0}(T) + \Delta\eta_{\mathrm{excess}}(\rho,T)\tag{39}
\]


Gültig für 200–1500 K, 0–300 MPa, mit einer Unsicherheit von $< 5$% über den größten Teil des Bereichs.

###### Wärmeleitfähigkeit

Die Korrelation von Vesovic et al.  folgt einer analogen Zerlegung:


<a id="eq:co2_cond"></a>

\[
\lambda(\rho,T) = \lambda_{0}(T) + \Delta\lambda_{\mathrm{excess}}(\rho,T) + \Delta\lambda_{\mathrm{crit}}(\rho,T)\tag{40}
\]


wobei $\Delta\lambda_{\mathrm{crit}}$ die kritische Überhöhung ist. Das Paket lässt diesen Term weg, sodass die berechnete Leitfähigkeit nahe dem kritischen Punkt, wo er bedeutsam ist, zu niedrig ist. Die Viskosität wird ebenfalls ohne kritische Überhöhung berechnet.

##### Mischungsmodus: Peng–Robinson mit Transport-$k_{ij}$

Für unreine CO$_2$-Ströme wird die Peng–Robinson-Zustandsgleichung  mit binären Wechselwirkungsparametern aus der Literatur für die üblichen Verunreinigungen in Rohrleitungen verwendet; der Editor des Pakets zeigt die Quelle jedes Paars. Tabelle [18](#tab:transport_kij) listet die ausgelieferten Werte $k_{ij}$ auf.



<a id="tab:transport_kij"></a>



| Paar                      |  $k_{ij}$ |
|:--------------------------|------------:|
| $\ce{CO2}$–$\ce{N2}$  |  $0.0070$ |
| $\ce{CO2}$–$\ce{O2}$  |  $0.1140$ |
| $\ce{CO2}$–$\ce{Ar}$  |  $0.1150$ |
| $\ce{CO2}$–$\ce{H2S}$ |  $0.0974$ |
| $\ce{CO2}$–$\ce{H2O}$ |  $0.1896$ |
| $\ce{CO2}$–$\ce{SO2}$ |  $0.0440$ |
| $\ce{CO2}$–$\ce{CH4}$ |  $0.0919$ |
| $\ce{CO2}$–$\ce{H2}$  |  $0.0920$ |
| $\ce{CO2}$–$\ce{CO}$  |  $0.0490$ |
| $\ce{CO2}$–$\ce{NO2}$ |  $0.0500$ |
| $\ce{N2}$–$\ce{O2}$   | $-0.0119$ |
| $\ce{N2}$–$\ce{Ar}$   | $-0.0060$ |
| $\ce{N2}$–$\ce{H2}$   | $-0.0200$ |

Tabelle 18: Binäre Wechselwirkungsparameter von CO$_2$ Transport



##### Gültigkeitsbereich und Validierung {#gültigkeitsbereich-und-validierung-1}

| Eigenschaft | Empfohlener Bereich |
|:---|:---|
| Temperatur | 216–1100 K (Gültigkeitsbereich von Span–Wagner) |
| Druck | 0–800 MPa (Span–Wagner) |
| CO$_2$-Reinheit | $> 90$ mol% für Rohrleitungsanwendungen |
| Verunreinigungen | N$_2$, O$_2$, Ar, H$_2$S, H$_2$O, SO$_2$, CH$_4$, H$_2$, CO, NO$_2$ |

Empfohlener Betriebsbereich des Stoffdatenpakets CO$_2$ Transport

###### Validierung gegen NIST

Die Dichte von reinem CO$_2$ nach Span–Wagner stimmt mit den Referenzdaten des NIST WebBook auf $< 0.01$% über den gesamten Fluidbereich überein. Konkrete Testpunkte: 228.8 kg/m$^{3}$ bei 350 K / 100 bar (überkritisch, Abweichung $+0.003$%); 938.2 kg/m$^{3}$ bei 280 K / 100 bar (flüssig, Abweichung $+0.001$%).

###### Anwendungsgebiete

- **Auslegung von CO$_2$-Rohrleitungen:** Berechnung der Phasenhüllkurve, Transporteigenschaften der dichten Phase, Erkennung von Zweiphasigkeit für die Sicherheitsanalyse.

- **CO$_2$-Verdichterstränge:** isentrope und polytrope Verdichterrechnungen mit Realgas-Abweichungsfunktionen.

- **Schiffstransport:** Eigenschaften von verflüssigtem CO$_2$ bei tiefer Temperatur und mittlerem Druck.

- **Bewertung des Einflusses von Verunreinigungen:** Wirkung von N$_2$, O$_2$, H$_2$S auf das Phasenverhalten und die Transporteigenschaften.

#### CO$_2$-Speicherung (Duan–Sun) {#sec:ccus_storage}

##### Überblick {#überblick-82}

Das Stoffdatenpaket CO$_2$ Storage beschreibt $\ce{CO2}$ mit Wasser und Chloridsolen unter den Bedingungen der geologischen Speicherung: Injektion in salzhaltige Aquifere, CO$_2$-gestützte Erdölförderung und die Chemie der Sole, die zur Mineralbindung führt. Die scheinbaren Komponenten sind Wasser, $\ce{CO2}$, andere Gase und die Ionen oder Salze der Sole. Ionen und Salze sind nichtflüchtig und bleiben in der Flüssigkeit.

Das Phasengleichgewicht kombiniert vier Teile:

- $\ce{CO2}$ in der wässrigen Phase aus dem Modell von Duan und Sun , bezogen auf eine wassergesättigte $\ce{CO2}$-Phase, die mit Peng–Robinson berechnet wird;

- Wasser nach IAPWS-IF97 , mit der Poynting-Korrektur und dem Raoultschen Gesetz für die gelösten Teilchen;

- die $\ce{CO2}$-reiche Phase mit der Peng–Robinson-Zustandsgleichung  mit einem Parameter $k_{ij}$ für $\ce{CO2}$–Wasser, das an den Wassergehalt des Modells von Spycher, Pruess und Ennis-King  angepasst wurde;

- $\ce{H2S}$ und die überkritischen Gase nach dem Henry-Gesetz.

Der Flash ist der Standardalgorithmus von DWSIM für Dampf–Flüssig-Gleichgewichte bei einem molekularen Paket, der mit diesen Fugazitätskoeffizienten ausgeführt wird. Ein PT-Ergebnis mit weniger als $10^{-5}$ Dampf, dessen Zulauf unter seinem Siedepunkt liegt, wird als vollständig flüssig zurückgegeben. Alle Parameter sind in das Paket einkompiliert; es liest keine Datendateien.

##### CO$_2$ in der wässrigen Phase

Duan und Sun  schreiben die Löslichkeit von $\ce{CO2}$ in einer Sole als


<a id="eq:duansun"></a>

\[
\ln m_{\ce{CO2}} = \ln\!\left(y_{\ce{CO2}}\,\varphi_{\ce{CO2}}\,P\right)
    - \frac{\mu_{\ce{CO2}}^{l(0)}}{RT} - \ln\gamma_{\ce{CO2}}\tag{41}
\]


wobei $m_{\ce{CO2}}$ die Molalität von gelöstem $\ce{CO2}$ (mol/kg $\ce{H2O}$) ist, $P$ in bar angegeben wird, $\mu^{l(0)}/RT$ das chemische Standardpotenzial von gelöstem $\ce{CO2}$ ist (eine Funktion mit 11 Termen in $T$ und $P$, die Duan und Sun an Löslichkeitsdaten angepasst haben) und $\gamma_{\ce{CO2}}$ der Aktivitätskoeffizient von gelöstem $\ce{CO2}$ auf der Molalitätsskala ist, aus ihrer Gl. 9:


<a id="eq:duansun_gamma"></a>

\[
\ln\gamma_{\ce{CO2}} = 2\lambda\left(m_{\ce{Na+}} + m_{\ce{K+}}
      + 2m_{\ce{Ca^{2+}}} + 2m_{\ce{Mg^{2+}}}\right)
    + \zeta\,m_{\ce{Cl-}}\left(m_{\ce{Na+}} + m_{\ce{K+}}
      + m_{\ce{Ca^{2+}}} + m_{\ce{Mg^{2+}}}\right)
    - 0.07\,m_{\ce{SO4^{2-}}}\tag{42}
\]


mit $\lambda$ und $\zeta$ den Wechselwirkungsparametern $\ce{CO2}$–$\ce{Na+}$ bzw. $\ce{CO2}$–$\ce{Na+}$–$\ce{Cl-}$, Funktionen von $T$ und $P$ von derselben Form. Ionen außerhalb dieser Klassen werden nach der Ladung eingeordnet: Ein einwertiges Kation zählt als $\ce{Na+}$, ein zweiwertiges Kation als $\ce{Ca^{2+}}$, ein Kation der Ladung $z > 2$ als $z$ $\ce{Na+}$, ein zweiwertiges Anion als $\ce{SO4^{2-}}$ und jedes andere Anion als $|z|$ $\ce{Cl-}$.

Duan und Sun haben $\mu^{l(0)}/RT$ mit der Phase $\ce{CO2}$ angepasst, die als reines $\ce{CO2}$ angenommen wird, verdünnt durch Wasser bei seinem Dampfdruck, $y_{\ce{CO2}} =
(P - P_{w}^{\mathrm{sat}})/P$, und mit dem Fugazitätskoeffizienten von reinem $\ce{CO2}$ aus der Zustandsgleichung von Duan, Møller und Weare . Der reale Wassergehalt einer Phase $\ce{CO2}$ bei Lagerstättenbedingungen ist mehrfach so hoch wie $P_{w}^{\mathrm{sat}}/P$, und Peng–Robinson gibt $\ce{CO2}$ einen eigenen Fugazitätskoeffizienten. Das Paket schreibt die Fugazität von $\ce{CO2}$ in der Flüssigkeit daher als


<a id="eq:storage_fco2"></a>

\[
f_{\ce{CO2}}^{L} = m_{\ce{CO2}}\,\gamma_{\ce{CO2}}\,
    \exp\!\left(\frac{\mu_{\ce{CO2}}^{l(0)}}{RT}\right) C(T,P),
  \qquad
  C(T,P) = \frac{f_{\ce{CO2}}^{\mathrm{PR}}(T,P)}
               {(P - P_{w}^{\mathrm{sat}})\,\varphi_{\ce{CO2}}^{\mathrm{Duan}}(T,P)}\tag{43}
\]


wobei $f_{\ce{CO2}}^{\mathrm{PR}}$ die Fugazität von $\ce{CO2}$ in einer mit Wasser gesättigten Phase $\ce{CO2}$ ist, berechnet mit der eigenen Peng–Robinson-Phase des Pakets über reinem Wasser. Unter einer Phase $\ce{CO2}$ liefert der Flash dann die Löslichkeit nach Duan–Sun (innerhalb von 0.25 % in reinem Wasser), und $C$ geht im Grenzfall des idealen Gases gegen eins. Der Fugazitätskoeffizient, den der Flash verwendet, ist $\varphi_{\ce{CO2}}^{L} = f_{\ce{CO2}}^{L}/(x_{\ce{CO2}}P)$, wobei $x_{\ce{CO2}}$ der scheinbare Molenbruch ist. Eine Flüssigkeit, die kein Wasser enthält (dichtes $\ce{CO2}$), erhält die Fugazität von reinem $\ce{CO2}$ aus der Zustandsgleichung von Span–Wagner .

##### Wasser

Die Fugazität von Wasser in der Flüssigkeit ist


<a id="eq:storage_fw"></a>

\[
f_{\ce{H2O}}^{L} = a_{w}\,P_{w}^{\mathrm{sat}}\,\varphi_{w}^{\mathrm{sat}}
    \exp\!\left[\frac{V_{w}\,(P - P_{w}^{\mathrm{sat}})}{RT}\right],
  \qquad
  a_{w} = \frac{1}{1 + M_{w}\sum_{i} m_{i}}\tag{44}
\]


mit $P_{w}^{\mathrm{sat}}$ und dem Flüssigkeitsvolumen $V_{w}$ nach IAPWS-IF97 , $\varphi_{w}^{\mathrm{sat}}$ aus der Zustandsgleichung des Dampfes bei Sättigung, und der Summe über jedes gelöste Teilchen (die Ionen eines Salzes einzeln gezählt, gelöstes $\ce{CO2}$ und andere gelöste Stoffe). Der Fugazitätskoeffizient ist $\varphi_{\ce{H2O}}^{L} =
f_{\ce{H2O}}^{L}/(x_{\ce{H2O}}P)$, sodass die Verdünnung von Wasser durch die gelösten Stoffe einmal gezählt wird. Das Raoultsche Gesetz enthält keinen osmotischen Koeffizienten: Der Wasserdampfdruck über 3.6 mol/kg NaCl liegt 2.2 % zu hoch (Tabelle [24](#tab:storage_brine_vapour_pressure)).

##### CO$_2$-reiche Phase

Der Dampf oder die dichte $\ce{CO2}$-reiche Phase folgt Peng–Robinson für die molekularen Komponenten. Der binäre Parameter $\ce{CO2}$–Wasser $k_{ij} = 0.193$ wurde an den Wassergehalt der Phase $\ce{CO2}$ nach Spycher, Pruess und Ennis-King  von 288 bis 373 K und 75 bis 500 bar angepasst (2.6 % mittlere Abweichung); mit $k_{ij} = 0$ war der Wassergehalt unterhalb von 310 K drei- bis viermal zu hoch. Es wird die Wurzel mit der niedrigeren Gibbs-Energie genommen, außer bei einer wasserreichen Phase, die auf der Dampfwurzel bleibt: Unterhalb der kritischen Temperatur von $\ce{CO2}$ und oberhalb seines Dampfdrucks ist die $\ce{CO2}$-reiche Phase eine Flüssigkeit, und ihre Dampfwurzel wäre ein metastabiler Zustand mit einer um etwa 50 % zu hohen Fugazität. Die Residualenthalpie und -entropie dieser Phase stammen aus denselben Peng–Robinson-Fugazitäten.

##### Dichte der Flüssigkeit

Die Dichte einer wässrigen Flüssigkeit wird je Kilogramm Wasser berechnet:


<a id="eq:storage_density"></a>

\[
V = \frac{1}{\rho_{w}(T,P)} + \sum_{s} m_{s}\,V_{\varphi,s}(T,P,m^{*})
      + m_{\ce{CO2}}\,V_{\varphi,\ce{CO2}}(T,P),
  \qquad
  \rho = \frac{1 + \sum_{s} m_{s}M_{s} + m_{\ce{CO2}}M_{\ce{CO2}}}{V}\tag{45}
\]


wobei $\rho_{w}$ die Dichte von Wasser nach IAPWS-IF97 ist. Die Sole wird als die Chloride ihrer Kationen behandelt (Regel von Young), wobei jedes scheinbare molare Volumen $V_{\varphi,s}$ bei der Ionenstärke der gesamten Sole ausgewertet wird. Die scheinbaren molaren Volumina von NaCl, KCl, $\ce{CaCl2}$ und $\ce{MgCl2}$ sind Polynome mit 13 Termen in $T$, $P$ und $\sqrt{m}$, die an die Dichten von Al Ghafri, Maitland und Trusler  angepasst wurden (283 bis 473 K, bis 68 MPa und 6 mol/kg). Das scheinbare molare Volumen von gelöstem $\ce{CO2}$ wurde an McBride-Wright, Maitland und Trusler  angepasst (274 bis 449 K, bis 70 MPa). Andere Ionen werden nach der Ladung zugeordnet: Ein einwertiges Kation außer $\ce{Na+}$ und $\ce{K+}$ zählt als $\ce{Na+}$, ein zweiwertiges als $\ce{Ca^{2+}}$, ein dreiwertiges als drei $\ce{Na+}$; ein Anion außer $\ce{Cl-}$ wird als die Chloride seiner Ladung mit seiner eigenen Masse behandelt. Innerhalb von $V_{\varphi}$ werden Temperatur, Druck und Molalität auf die angepassten Bereiche begrenzt. Andere molekulare gelöste Stoffe fügen ihr eigenes molares Flüssigkeitsvolumen hinzu.

##### Enthalpie und Lösungswärme

Gelöstes $\ce{CO2}$ liegt auf seiner Idealgas-Referenz, dazu kommt seine partielle molare Lösungsenthalpie aus der Temperatursteigung des chemischen Potenzials nach Duan–Sun:


<a id="eq:storage_hsol"></a>

\[
\bar{H}_{\ce{CO2}} - H_{\ce{CO2}}^{\mathrm{ig}} = -RT^{2}
    \left[\frac{\partial}{\partial T}\left(\frac{\mu_{\ce{CO2}}^{l(0)}}{RT}
      + \ln\gamma_{\ce{CO2}}\right)\right]_{P,m}\tag{46}
\]


Der Rest der Flüssigkeit erhält die Enthalpie der Elektrolyt-Pakete (ideales Gas abzüglich der Verdampfungswärme). Die Excess-Enthalpie der Sole ist eine Option, die standardmäßig aus ist: Wenn sie aktiviert ist, wird $H^{E} = -RT^{2}\sum_{i}x_{i}\,\partial\ln\gamma_{i}/\partial T$ aus dem Elektrolyt-NRTL-Modell über die wahren Spezies (Wasser, die Ionen der Salze und die gelösten Gase) berechnet, wobei jedes Paar Kation–Anion die NaCl-Parameter erhält, deren Enthalpieterme an die relative scheinbare molare Enthalpie von NaCl-Lösungen nach Pitzer, Peiper und Busey  angepasst wurden (Effektivwert 119 J/mol bei 25 °C, 151 bei 60 °C und 169 bei 100 °C). Nur NaCl ist validiert, und KCl liegt innerhalb von 260 J/mol der Daten von Parker  bis 2.5 mol/kg. Bei aktivierter Option entfernt sich die Wärmekapazität der Sole vom Messwert (5 mol/kg NaCl bei 20 °C: 3.550 gegenüber 3.345 kJ/(kg$\cdot$K), 3.197 bei ausgeschalteter Option), weshalb sie ausgeschaltet bleibt. Der Dampf ist das ideale Gas plus die Residualenthalpie seiner Peng–Robinson-Fugazitäten. Eine Flüssigkeit ohne Wasser (dichtes $\ce{CO2}$, das ein Flash als flüssig kennzeichnet) erhält die Enthalpie der Zustandsgleichung des Dampfes, damit ihre Kennzeichnung ihre Enthalpie nicht ändert.

##### pH-Wert und Carbonatspeziation

Der pH-Wert und die Ionenstärke einer Flüssigkeit ergeben sich aus einer Carbonatspeziation beim gesamten gelösten Kohlenstoff. Die erste und die zweite Dissoziationskonstante der Kohlensäure und das Ionenprodukt von Wasser sind die von Edwards et al. ; die Ladungsbilanz mit den starken Ionen der Sole legt $m_{\ce{H+}}$ fest. Die Ionen erhalten Aktivitätskoeffizienten nach Davies ,


<a id="eq:storage_davies"></a>

\[
\log_{10}\gamma_{i} = -A\,z_{i}^{2}\left(\frac{\sqrt{I}}{1 + \sqrt{I}}
    - 0.3\,I\right),
  \qquad A = 0.51,\tag{47}
\]


gelöstes $\ce{CO2}$ erhält den Koeffizienten von Duan–Sun aus Gl. [42](#eq:duansun_gamma), und die Wasseraktivität ist die aus Gl. [44](#eq:storage_fw). Der pH-Wert ist $-\log_{10}(\gamma_{\ce{H+}}
m_{\ce{H+}})$. Die Gleichung von Davies verliert oberhalb einer Ionenstärke von etwa 0.5 mol/kg an Genauigkeit, sodass der pH-Wert konzentrierter Solen nur ein Richtwert ist.

##### Mineralbindung

Das Paket gibt den Sättigungsindex von Carbonatmineralen in der Sole an,


<a id="eq:storage_si"></a>

\[
\mathrm{SI} = \log_{10}\frac{\mathrm{IAP}}{K_{sp}(T)}\tag{48}
\]


wobei IAP das Ionenaktivitätsprodukt aus der Speziation ist (Koeffizienten nach Davies). $\mathrm{SI} > 0$ bedeutet, dass die Sole übersättigt ist und das Mineral ausfallen kann; $\mathrm{SI} < 0$ bedeutet, dass es sich lösen kann. Die Löslichkeitsprodukte sind auf der Basis $\ce{CO3^{2-}}$ geschrieben:


\[
\begin{alignat}
{2}
  $\ce{CaCO3}$             &\;$\ce{<=>}$\; $\ce{Ca^{2+} + CO3^{2-}}$
    &&\qquad \text{calcite~[Plummer1982]} \\
  $\ce{MgCO3}$             &\;$\ce{<=>}$\; $\ce{Mg^{2+} + CO3^{2-}}$
    &&\qquad \text{magnesite~[Benezeth2011]} \\
  $\ce{FeCO3}$             &\;$\ce{<=>}$\; $\ce{Fe^{2+} + CO3^{2-}}$
    &&\qquad \text{siderite~[Benezeth2009]} \\
  $\ce{CaMg(CO3)2}$        &\;$\ce{<=>}$\; $\ce{Ca^{2+} + Mg^{2+} + 2 CO3^{2-}}$
    &&\qquad \text{dolomite~[Benezeth2018]} \\
  $\ce{NaAlCO3(OH)2}$      &\;$\ce{<=>}$\; $\ce{Na+ + Al^{3+} + CO3^{2-} + 2 OH-}$
    &&\qquad \text{dawsonite~[ParkhurstAppelo2013]}
\end{alignat}
\]


mit $\log_{10}K_{sp} = a + bT + c/T + d\log_{10}T + eT^{2} + f/T^{2}$. Calcit folgt Plummer und Busenberg  (0 bis 90 °C), Magnesit, Siderit und Dolomit den Messungen von Benezeth et al. (50 bis 200, 25 bis 250 und 50 bis 253 °C) und Dawsonit der Datenbank `llnl.dat` von PHREEQC , umgerechnet auf diese Basis mit der zweiten Dissoziationskonstante der Kohlensäure von Plummer und Busenberg und dem Ionenprodukt von Wasser aus `llnl.dat`. Außerhalb dieser Bereiche werden die Korrelationen extrapoliert. Das Paket enthält keine Aluminiumspezies, sodass Dawsonit ein Löslichkeitsprodukt, aber keinen Sättigungsindex hat. Tabelle [25](#tab:storage_ksp) vergleicht die Korrelationen mit `llnl.dat`.

##### Gültigkeitsbereich und Einschränkungen



<a id="tab:storage_envelope"></a>



| Eigenschaft | Empfohlener Bereich |
|:---|:---|
| Temperatur | 273–533 K (Duan–Sun); Dichten angepasst an 283–473 K |
| Druck | bis 2000 bar (Duan–Sun); Dichten angepasst bis 700 bar |
| Salzgehalt | NaCl bis etwa 6 mol/kg; für KCl, $\ce{CaCl2}$, $\ce{MgCl2}$ siehe die Einschränkungen |
| CO$_2$-Gehalt | Spuren bis Sättigung |
| Minerale | Calcit, Magnesit, Siderit, Dolomit (Dawsonit: nur $K_{sp}$) |

Tabelle 19: Empfohlener Betriebsbereich des Stoffdatenpakets CO$_2$ Storage



- Duan und Sun zählen $\ce{K+}$ als $\ce{Na+}$ und $\ce{Mg^{2+}}$ als $\ce{Ca^{2+}}$ (Gl. [42](#eq:duansun_gamma)). In Solen mit KCl, $\ce{CaCl2}$ und $\ce{MgCl2}$ salzt das Modell mehr $\ce{CO2}$ aus als gemessen, am stärksten bei hoher Molalität und niedriger Temperatur: im Mittel 18 % zu niedrig bei KCl, 11 % bei $\ce{CaCl2}$ und 10 % bei $\ce{MgCl2}$ (Tabelle [20](#tab:storage_co2_solubility)) und bis zu 24 % bei 6 mol/kg $\ce{CaCl2}$ und 15 % bei 5 mol/kg $\ce{MgCl2}$.

- Der Flash bildet keine feste Salzphase. Bei 473 K und 1 bar kann eine Sole vollständig austrocknen, und das Paket lässt das Salz nicht ausfallen.

- Der Wassergehalt der Phase $\ce{CO2}$ folgt Spycher und Pruess und den Taupunkten von Kim et al. ; die Raman-Daten von Wang et al.  liegen deutlich über beiden (Tabelle [23](#tab:storage_water_in_co2)).

- Der pH-Wert und die Sättigungsindizes verwenden Aktivitätskoeffizienten nach Davies und sind oberhalb einer Ionenstärke von etwa 0.5 mol/kg nur Richtwerte.

##### Validierung

Die Tabellen [20](#tab:storage_co2_solubility) bis [25](#tab:storage_ksp) vergleichen das Paket mit experimentellen Daten. Sie wurden mit dem Skript `validate.py` im Ordner Fitting des Paketquelltextes (`Storage/Fitting`) erzeugt, das etwa 3000 Flashes des ausgelieferten Pakets ausführt, einen oder mehrere je Datenpunkt; derselbe Ordner enthält die Datendateien mit ihren Zitaten und DOIs, die Anpassungsskripte und die Ergebnisse Punkt für Punkt. In der Spalte *Verwendung* bedeutet *angepasst*, dass die Parameter an den Datensatz regressiert wurden, und *geprüft*, dass er nur verglichen wurde. Kein Parameter wurde an die Löslichkeitsdaten von $\ce{CO2}$ angepasst: Die Parameter von Duan–Sun sind die veröffentlichten. Die Datensätze von Song et al., Hebach et al., Kim et al. und Nasirzadeh et al. wurden in keiner Anpassung verwendet.

Der NaCl-Datensatz von Mohammadian et al. liegt weit von den anderen NaCl-Datensätzen entfernt (im Mittel 24 % über dem Modell und bei einzelnen Punkten bis zu 240 %, gegenüber 1.5 bis 5 % bei den anderen) und wird aus der NaCl-Gesamtsumme ausgeschlossen. Ebenfalls weggelassen: die Punkte von McBride-Wright et al. bei 100 MPa (die Anpassung endet bei 70 MPa), die Punkte von Kamps et al. ohne $\ce{CO2}$, die Datensätze zu KI und $\ce{AlCl3}$ von Al Ghafri et al. und Datensatz 5 von Song et al., der die $\ce{CO2}$-freien Punkte der Datensätze 1 bis 4 wiederholt und einmal als Solenprüfung verwendet wird.

Die Kurzbezeichnungen in den Tabellen beziehen sich auf die folgenden Quellen. Löslichkeit von $\ce{CO2}$: Messabeb 2016 , Koschel 2006 , Qin 2008 , Lucile 2012 , Tong 2013 , Messabeb 2017 , Wang 2019 , Mohammadian 2015 , Carvalho 2015 , Guo 2016 , Kamps 2007 . Dichte: Al Ghafri 2012 , Song 2013 , McBride-Wright 2015 , Hebach 2004 . Lösungswärme: Koschel 2006 . Wasser in der Phase $\ce{CO2}$: Kim 2012 , Wang 2018 . Dampfdruck der Sole: Nasirzadeh 2004 .



<a id="tab:storage_co2_solubility"></a>



| System | Quelle | Verwendung | $n$ | AAD (%) | Bias (%) | Max (%) |
|:---|:---|:---|---:|---:|---:|---:|
| Wasser | Messabeb 2016 | geprüft | $4$ | $1.6$ | $-1.6$ | $2.8$ |
| Wasser | Koschel 2006 | geprüft | $8$ | $2.5$ | $+1.1$ | $5.4$ |
| Wasser | Qin 2008 | geprüft | $7$ | $4.1$ | $-4.1$ | $8.4$ |
| Wasser | Lucile 2012 | geprüft | $30$ | $3.0$ | $-0.8$ | $8.4$ |
| Wasser | Tong 2013 | geprüft | $5$ | $0.1$ | $0.0$ | $0.2$ |
| Wasser | Messabeb 2017 | geprüft | $8$ | $2.5$ | $-2.5$ | $3.8$ |
| Wasser | Wang 2019 | geprüft | $198$ | $1.6$ | $-0.7$ | $5.4$ |
| Wasser | Mohammadian 2015 | geprüft | $20$ | $1.0$ | $+0.7$ | $4.1$ |
| Wasser | Carvalho 2015 | geprüft | $66$ | $6.3$ | $-2.5$ | $30.8$ |
| Wasser | Alle Datensätze | geprüft | $346$ | $2.6$ | $-1.0$ | $30.8$ |
| NaCl | Messabeb 2016 | geprüft | $36$ | $3.7$ | $-3.2$ | $10.2$ |
| NaCl | Koschel 2006 | geprüft | $14$ | $5.1$ | $-0.9$ | $13.7$ |
| NaCl | Wang 2019 | geprüft | $306$ | $1.5$ | $-0.4$ | $7.7$ |
| NaCl | Mohammadian 2015 (nicht in der Summe) | geprüft | $49$ | $24.2$ | $+24.2$ | $237.8$ |
| NaCl | Carvalho 2015 | geprüft | $44$ | $5.2$ | $-3.3$ | $13.8$ |
| NaCl | Guo 2016 | geprüft | $180$ | $3.3$ | $-1.4$ | $11.0$ |
| NaCl | Alle Datensätze | geprüft | $580$ | $2.6$ | $-1.1$ | $13.8$ |
| KCl | Kamps 2007 | geprüft | $98$ | $17.6$ | $-17.6$ | $35.6$ |
| CaCl$_2$ | Tong 2013 | geprüft | $36$ | $8.3$ | $-7.9$ | $24.8$ |
| CaCl$_2$ | Messabeb 2017 | geprüft | $36$ | $14.0$ | $-13.9$ | $39.7$ |
| CaCl$_2$ | Alle Datensätze | geprüft | $72$ | $11.1$ | $-10.9$ | $39.7$ |
| MgCl$_2$ | Tong 2013 | geprüft | $39$ | $10.2$ | $-9.3$ | $33.5$ |

Tabelle 20: Löslichkeit von CO$_2$ in Wasser und Chloridsolen: Flash des Pakets CO$_2$ Storage im Vergleich mit experimentellen Daten (Abweichung 100 (ber./exp. - 1)). Kein Parameter des Pakets wurde an diese Daten angepasst.



Mohammadian 2015 (NaCl) liegt weit von den anderen NaCl-Datensätzen entfernt und wird aus der NaCl-Summe ausgeschlossen. Duan und Sun zählen K+ als Na+ und Mg2+ als Ca2+ (ihre Gl. 9): Das Modell salzt in Solen mit KCl, CaCl$_2$ und MgCl$_2$ mehr CO$_2$ aus als gemessen, am stärksten bei hoher Molalität und niedriger Temperatur.



<a id="tab:storage_density"></a>



| Flüssigkeit | Quelle | Verwendung | $n$ | AAD (kg/m$^3$) | Bias (kg/m$^3$) | Max (kg/m$^3$) |
|:---|:---|:---|---:|---:|---:|---:|
| NaCl-Sole | Al Ghafri 2012 | Anpassung | $189$ | $0.39$ | $-0.01$ | $2.10$ |
| KCl-Sole | Al Ghafri 2012 | Anpassung | $189$ | $0.37$ | $0.00$ | $1.84$ |
| CaCl$_2$-Sole | Al Ghafri 2012 | Anpassung | $197$ | $0.63$ | $-0.02$ | $3.10$ |
| MgCl$_2$-Sole | Al Ghafri 2012 | Anpassung | $204$ | $0.65$ | $0.00$ | $3.30$ |
| NaCl+KCl-Sole | Al Ghafri 2012 | Prüfung | $260$ | $0.45$ | $-0.33$ | $2.44$ |
| NaCl-Sole | Song 2013 | Prüfung | $100$ | $1.36$ | $-0.39$ | $3.83$ |
| CO$_2$ + Wasser | McBride-Wright 2015 | Anpassung | $74$ | $0.21$ | $-0.04$ | $0.66$ |
| CO$_2$ + NaCl-Sole | Song 2013 | Prüfung | $300$ | $1.59$ | $-1.46$ | $4.61$ |
| CO$_2$-gesättigtes Wasser | Hebach 2004 | Prüfung | $205$ | $1.01$ | $-0.63$ | $2.14$ |

Tabelle 21: Flüssigkeitsdichte von Solen und von CO$_2$-Lösungen: Stoffdatenpaket CO$_2$-Speicherung im Vergleich zu experimentellen Daten (Abweichung ber. - exp.).





<a id="tab:storage_heat_of_solution"></a>



| Lösungsmittel | $T$ | Verwendung | $n$ | AAD (kJ/mol) | Bias (kJ/mol) | Max (kJ/mol) |
|:---|:---|:---|---:|---:|---:|---:|
| Wasser | 323.1 K | Prüfung | $5$ | $0.33$ | $+0.05$ | $0.54$ |
| NaCl 1 mol/kg | 323.1 K | Prüfung | $4$ | $0.41$ | $+0.41$ | $1.23$ |
| NaCl 3 mol/kg | 323.1 K | Prüfung | $4$ | $0.12$ | $-0.10$ | $0.22$ |
| Wasser | 373.1 K | Prüfung | $3$ | $0.30$ | $+0.30$ | $0.49$ |
| NaCl 1 mol/kg | 373.1 K | Prüfung | $3$ | $0.40$ | $+0.40$ | $0.57$ |
| NaCl 3 mol/kg | 373.1 K | Prüfung | $3$ | $0.23$ | $+0.23$ | $0.33$ |
| Gesamt |  | Prüfung | $22$ | $0.30$ | $+0.20$ | $1.23$ |

Tabelle 22: Lösungswärme von CO$_2$ in Wasser und NaCl-Sole bei unendlicher Verdünnung: Stoffdatenpaket CO$_2$-Speicherung (Mischer und Erhitzer zurück auf die Zulauftemperatur) im Vergleich zu Koschel et al. (2006), angegeben als Mittelwert $H_{mix}/x$(CO$_2$) der drei am stärksten verdünnten Punkte jeder Isotherme und Isobare (Abweichung ber. - exp.).





<a id="tab:storage_water_in_co2"></a>



| Quelle    | Verwendung |  $n$ |  AAD (%) |  Bias (%) |  Max (%) |
|:----------|:-----------|-------:|---------:|----------:|---------:|
| Kim 2012  | Prüfung    | $25$ |  $7.3$ |  $-7.3$ | $12.1$ |
| Wang 2018 | Prüfung    | $45$ | $34.1$ | $-34.1$ | $48.0$ |

Tabelle 23: Wassergehalt der CO$_2$-reichen Phase über Wasser: Flash des Stoffdatenpakets CO$_2$-Speicherung im Vergleich zu experimentellen Daten (Abweichung 100 (ber./exp. - 1)). Der kij von CO$_2$-Wasser von 0.193 wurde an die Korrelation von Spycher, Pruess und Ennis-King (2003) angepasst, nicht an diese Daten.



Kim 2012: Taupunkttemperaturen bei 8.1, 10.1 und 20.1 MPa, 283 bis 312 K. Wang 2018: In-situ-Raman, 313 bis 473 K, 10 bis 50 MPa.



<a id="tab:storage_brine_vapour_pressure"></a>



| Sole               | Verwendung |  $n$ | AAD (%) | Bias (%) | Max (%) |
|:-------------------|:-----------|-------:|--------:|---------:|--------:|
| NaCl 1.0684 mol/kg | Prüfung    | $14$ | $0.1$ |  $0.0$ | $0.4$ |
| NaCl 2.195 mol/kg  | Prüfung    | $14$ | $0.4$ | $+0.4$ | $0.6$ |
| NaCl 3.5714 mol/kg | Prüfung    | $14$ | $2.2$ | $+2.2$ | $2.6$ |
| Gesamt             | Prüfung    | $42$ | $0.9$ | $+0.9$ | $2.6$ |

Tabelle 24: Dampfdruck von Wasser über NaCl-Sole, 298 bis 363 K: Blasendruck der Sole mit dem Stoffdatenpaket CO$_2$-Speicherung im Vergleich zu Nasirzadeh et al. (2004) (Abweichung 100 (ber./exp. - 1)).



Das Paket wendet das Raoultsche Gesetz auf die gelösten Ionen an (ohne osmotischen Koeffizienten).



<a id="tab:storage_ksp"></a>



| Mineral | Quelle | Bereich ($^\circ$C) | 0 $^\circ$C | 25 $^\circ$C | 50 $^\circ$C | 100 $^\circ$C | 150 $^\circ$C |
|:---|:---|:---|---:|---:|---:|---:|---:|
| Calcit | Plummer und Busenberg 1982 | 0 bis 90 | $-8.38$ | $-8.48$ | $-8.66$ | ($-9.27$) | ($-10.16$) |
|  | llnl.dat (PHREEQC) | 0 bis 300 | $-8.37$ | $-8.53$ | $-8.73$ | $-9.28$ | $-10.06$ |
| Magnesit | Benezeth et al. 2011 | 50 bis 200 | ($-7.40$) | ($-7.80$) | $-8.26$ | $-9.35$ | $-10.57$ |
|  | llnl.dat (PHREEQC) | 0 bis 300 | $-7.62$ | $-8.08$ | $-8.53$ | $-9.46$ | $-10.51$ |
| Siderit | Benezeth et al. 2009 | 25 bis 250 | ($-10.73$) | $-10.90$ | $-11.18$ | $-11.93$ | $-12.81$ |
|  | llnl.dat (PHREEQC) | 0 bis 300 | $-10.30$ | $-10.57$ | $-10.86$ | $-11.55$ | $-12.43$ |
| Dolomit | Benezeth et al. 2018 | 50 bis 253 | ($-16.77$) | ($-17.19$) | $-17.82$ | $-19.52$ | $-21.63$ |
|  | llnl.dat (PHREEQC) | 0 bis 300 | $-17.78$ | $-18.23$ | $-18.74$ | $-20.01$ | $-21.66$ |
| Dawsonit | llnl.dat, K2 von Plummer und Busenberg | 0 bis 200 | $-34.91$ | $-34.02$ | $-33.42$ | $-32.91$ | $-33.10$ |
|  | llnl.dat (PHREEQC) | 0 bis 200 | $-34.89$ | $-34.04$ | $-33.44$ | $-32.83$ | $-32.89$ |

Tabelle 25: Löslichkeitsprodukte der Carbonatminerale, $\log_{10} K_{sp}$ auf der CO$_3^{2-}$-Basis (MineralTrapping.cs), wobei die LLNL-Datenbank von PHREEQC zum Vergleich auf dieselbe Basis umgerechnet wurde. Werte in Klammern liegen außerhalb des Temperaturbereichs der Quelle.



Die erste Zeile jedes Minerals ist das Paket. Die Werte aus llnl.dat werden mit K2 und Kw aus llnl.dat auf die CO$_3^{2-}$-Basis umgerechnet; der Dawsonit des Pakets verwendet K2 von Plummer und Busenberg (1982). Dolomit im Vergleich zu den 14 gemessenen Konstanten von Benezeth et al. (2018), Tabelle 6: mittlere Abweichung 0.35, Bias -0.02, größte Abweichung 1.03 log-Einheiten.

###### Anwendungsbereiche

- **Injektion in salinare Aquifere:** $\ce{CO2}$-Löslichkeit, Solendichte und Wassergehalt der $\ce{CO2}$-Phase bei den Lagerstättenwerten $T$, $P$ und Salzgehalt.

- **CO$_2$-EOR und Injektionsbohrungen:** Phasenverhalten von $\ce{CO2}$ und Sole sowie die Lösungswärme in der Energiebilanz.

- **Langzeitspeicherung:** Sättigungsindizes von Carbonatmineralen als Vorabprüfung der mineralischen Bindung (nur Gleichgewicht, ohne Ausfällungskinetik).

- **Bohrlochintegrität:** pH-Wert und Carbonatchemie der Sole in der Nähe des Bohrlochs.

#### PC-SAFT für Polymere {#sec:pcsaft_polymers}

##### Überblick {#überblick-83}

Die Perturbed-Chain-SAFT-Zustandsgleichung  schreibt die residuelle Helmholtz-Energie einer Mischung als Summe aus einem Hartketten-Referenzterm, einem Dispersionsbeitrag und, für wasserstoffbrückenbildende Komponenten, einem Assoziationsterm :


<a id="eq:pcsaft_ares"></a>

\[
\tilde{a}^{\mathrm{res}} = \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}}
    + \tilde{a}^{\mathrm{assoc}}\tag{49}
\]


wobei jedes Molekül eine Kette aus $m$ tangierenden Kugeln mit dem Durchmesser $\sigma$ und der Dispersionsenergie $\varepsilon/k$ ist. DWSIM erweitert das Modell auf Polymere, indem es die Segmentzahl mit der Molmasse skaliert, numerische Schutzmaßnahmen hinzufügt, die die Lösung bei den sehr großen Segmentzahlen eines Makromoleküls stabil halten, den Flüssig–flüssig-Flash so initialisiert, dass sich eine Polymerlösung ohne manuelle Schätzung entmischt, und Transporteigenschaften für polymerhaltige Phasen bereitstellt. Die Behandlung der Polymere folgt Tumakaka et al.  und den Parameterarbeiten von Tihic et al.  sowie Kontogeorgis und Folas .

##### Segmentzahl und Reinstoffparameter

Ein Polymer mit der zahlenmittleren Molmasse $M_n$ ist eine Kette, deren Segmentzahl linear mit der Molmasse wächst. DWSIM speichert pro Wiederholungseinheit ein molmassenspezifisches Verhältnis $(m/M)$ und berechnet


<a id="eq:pcsaft_msegment"></a>

\[
m = \left(\frac{m}{M}\right) M_n\tag{50}
\]


sodass eine einzelne Parameterzeile jede Kettenlänge abdeckt; kleine Moleküle behalten ihr tabelliertes absolutes $m$. Pro Polymer sind nur drei Reinstoffparameter nötig: das Verhältnis $(m/M)$ sowie die Segmentgröße $\sigma$ und die Energie $\varepsilon/k$, jeweils bezogen auf die Wiederholungseinheit. Tabelle [26](#tab:pcsaft_polymers) listet die eingebauten Polymere auf. Die kritischen Konstanten der eingespeisten Pseudokomponente dienen nur als Startwerte; die PC-SAFT-Fugazität verwendet ausschließlich $(m/M)$, $\sigma$ und $\varepsilon/k$.



<a id="tab:pcsaft_polymers"></a>



| Polymer | $m/M$ (mol/g) | $\sigma$ (Å) | $\varepsilon/k$ (K) | Assoziation |
|:---|:--:|:--:|:--:|:---|
| Polyethylen (HDPE) | 0.0263 | 4.0217 | 252.0 | keine |
| Polyethylen (LDPE) | 0.0263 | 4.0217 | 249.5 | keine |
| Polypropylen | 0.02305 | 4.1000 | 217.0 | keine |
| Polybuten | 0.0140 | 4.2000 | 230.0 | keine |
| Polyisobuten | 0.02350 | 4.1000 | 265.5 | keine |
| Polystyrol | 0.0190 | 4.1071 | 267.0 | keine |
| Poly(vinylacetat) | 0.03211 | 3.3972 | 204.65 | keine |
| Polydimethylsiloxane | 0.0324 | 3.5310 | 204.9 | keine |
| Poly(n-butylmethacrylat) | 0.0241 | 3.8840 | 264.7 | keine |
| Polybutadien | 0.0245 | 4.0970 | 288.84 | keine |
| Poly($\alpha$-methylstyrol) | 0.0204 | 4.2040 | 354.05 | keine |
| Poly(methylmethacrylat) | 0.0270 | 3.5530 | 264.60 | keine |
| Poly(methylacrylat) | 0.0292 | 3.5110 | 268.3 | keine |
| Poly(ethylenglykol) | 0.0192 | 4.0890 | 322.2 | 4C/ether |

Tabelle 26: Eingebaute PC-SAFT-Polymerparameter (pro Wiederholungseinheit)



Bei den meisten Polymeren werden $\sigma$ und $\varepsilon/k$ als asymptotische Werte für hohe Molmassen angesetzt, was im makromolekularen Bereich genau ist. Bei den Glykolen sind $\sigma$ und $\varepsilon/k$ tatsächlich molmassenabhängig, sodass der Oligomerbereich molmassenspezifische Parameter erfordert und nicht die einzelne mitgelieferte Zeile.

##### Assoziation mit Multiplizität der Bindungsstellen

Für ein wasserstoffbrückenbildendes Polymer verwendet der Assoziationsterm das Stellenmodell von Chapman und Huang–Radosz . Die Assoziationsstärke zwischen der Stelle $A$ am Molekül $i$ und der Stelle $B$ am Molekül $j$ beträgt


<a id="eq:pcsaft_delta"></a>

\[
\Delta^{A_i B_j} = d_{ij}^{3}\, g_{ij}^{\mathrm{hs}}\, \kappa^{A_i B_j}
    \left[ \exp\!\left(\frac{\varepsilon^{A_i B_j}}{kT}\right) - 1 \right]\tag{51}
\]


wobei $\kappa$ und $\varepsilon$ das Assoziationsvolumen und die Assoziationsenergie sind und $g_{ij}^{\mathrm{hs}}$ die radiale Verteilungsfunktion harter Kugeln. Kreuzassoziationen zwischen ungleichen Komponenten verwenden die üblichen Kombinationsregeln, $\varepsilon^{A_i B_j} = \tfrac{1}{2}(\varepsilon^{A_i}+\varepsilon^{B_j})$ und ein geometrisches Mittel $\kappa$, skaliert mit den Segmentgrößen.

Der Anteil $X^{A_i}$ der Stellen des Typs $A$ am Molekül $i$, die *nicht* gebunden sind, folgt aus der Massenwirkungsbilanz


<a id="eq:pcsaft_xa"></a>

\[
X^{A_i} = \left[ 1 + \sum_{j} \rho\, x_j \sum_{B_j}
    n_{B_j}\, X^{B_j}\, \Delta^{A_i B_j} \right]^{-1}\tag{52}
\]


wobei $\rho$ die Teilchendichte, $x_j$ der Stoffmengenanteil und $n_{B_j}$ die *Multiplizität* des Stellentyps $B$ ist, das heißt, wie viele identische Stellen dieses Typs jedes Molekül trägt. Der Assoziationsbeitrag zur Helmholtz-Energie lautet dann


<a id="eq:pcsaft_aassoc"></a>

\[
\tilde{a}^{\mathrm{assoc}} = \sum_i x_i \sum_{A_i} n_{A_i}
    \left[ \ln X^{A_i} - \frac{X^{A_i}}{2} + \frac{1}{2} \right] .\tag{53}
\]


Die Multiplizität $n$ erlaubt es, dass ein einzelner Donor- und ein einzelner Akzeptor-Stellentyp für viele identische Stellen stehen, wodurch eine lange assoziierende Kette handhabbar wird: Ohne sie bräuchte ein Molekül mit Hunderten von Bindungsstellen ein ebenso großes System von Stellenanteilen. Drei Schemata werden unterstützt: *2B* (ein Donor und ein Akzeptor), *4C* (zwei Donoren und zwei Akzeptoren) und *4C/ether*, das Poly(ethylenglykol)-Modell von Kontogeorgis und Folas . Im 4C/ether-Schema ergeben die beiden Hydroxyl-Endgruppen zwei Donor- und zwei Akzeptorstellen, und jeder Ether-Sauerstoff entlang des Rückgrats fügt eine Akzeptorstelle hinzu, wobei die Anzahl mit der Molmasse wächst gemäß


<a id="eq:peg_ether"></a>

\[
N_{\mathrm{ether}} = 0.022\, M_n - 1.409 .\tag{54}
\]


Poly(ethylenglykol) wird daher mit zwei Donorstellen und $2 + N_{\mathrm{ether}}$ Akzeptorstellen dargestellt, die alle dasselbe Assoziationsvolumen $\kappa = 0.0235$ und dieselbe Energie $\varepsilon/k = 2080$ K tragen.

##### Numerische Behandlung bei hohen Segmentzahlen

Drei Schutzmaßnahmen halten die Berechnung stabil, wenn $m$ groß ist.

###### Logarithmische Fugazität

Der Fugazitätskoeffizient eines Makromoleküls läuft in doppelter Genauigkeit auf null unter, weil $\ln\varphi_i$ in der Größenordnung der Segmentzahl liegt und im Betrag mehrere Hundert bis einige Tausend erreichen kann. DWSIM führt daher durchgehend den *Logarithmus* des Fugazitätskoeffizienten mit und erhält das Verhältnis der Phasenaufspaltung als


<a id="eq:pcsaft_kvalue"></a>

\[
K_i = \exp\!\left( \ln\varphi_i^{\,L} - \ln\varphi_i^{\,V} \right)\tag{55}
\]


und nicht als Verhältnis $\varphi_i^{L}/\varphi_i^{V}$ zweier Zahlen, die beide auf null gerundet werden.

###### Eingegrenzte Dichtewurzel

Die reduzierte Dichte (Packungsanteil $\eta$) wird gefunden, indem die Vorzeichenwechsel von $P - P_{\mathrm{calc}}(\eta)$ über den physikalischen Bereich $(0,\,0.7405)$ eingegrenzt werden und die flüssige (höchstes $\eta$) oder die dampfförmige (niedrigstes $\eta$) Wurzel ausgewählt wird. Dadurch werden die unechten Wurzeln bei niedriger Dichte und die Singularität bei dichtester Packung vermieden, in die ein Minimierer mit quadratischer Zielfunktion bei einer polymerreichen Phase geraten kann.

###### Beschränkte Lösung der Stellenanteile

Die Stellenanteile aus Gleichung [52](#eq:pcsaft_xa) werden mit gedämpfter sukzessiver Substitution gelöst, die jeden Anteil konstruktionsbedingt in $(0,1]$ hält. Ein unbeschränkter Minimierer kann einen negativen Anteil liefern und die $\ln X^{A_i}$-Terme in eine Nichtzahl verwandeln, besonders bei einer assoziierenden Kette mit vielen Segmenten.

##### Flüssig–flüssig-Gleichgewicht

Eine Polymerlösung entmischt sich bei extremer Verdünnung auf Molbasis (der Stoffmengenanteil des Polymers an der Phasengrenze kann in der Größenordnung $10^{-5}$ liegen), die die gewöhnliche Stabilitätssuche mit Schätzwerten aus Reinstoffen nicht erreicht. DWSIM initialisiert die Aufspaltung aus der *Spinodalen* der Zustandsgleichung: Die Grenze der intrinsischen Stabilität wird aus der analytischen Zusammensetzungsableitung des logarithmischen Fugazitätskoeffizienten bestimmt, und die beiden Schätzwerte für die Flüssigkeiten werden knapp außerhalb dieses Fensters platziert. Die Aufspaltung wird dann konvergiert, indem die Gibbs-Energie der beiden Phasen direkt minimiert wird, wodurch sich die Rechnung von der trivialen (einphasigen) Lösung entfernt, in die ein einfacher Schritt der sukzessiven Substitution oder des Residuen-Newton-Verfahrens fällt. Die Phasenidentität wird auf *Massenbasis* beurteilt, da sich die beiden Flüssigkeiten eines Polymersystems nach Stoffmengenanteil kaum unterscheiden, nach Massenanteil aber gut getrennt sind. Mit dieser Initialisierung wird die Mischungslücke automatisch erreicht, sowohl vom dedizierten Simple LLE-Flash als auch vom allgemeinen Nested-Loops-(VLLE-)Flash, den ein Stoffstrom verwendet, ohne manuelle Phasenschätzung.

##### Eigenschaften polymerhaltiger Phasen

Die Dichte einer Polymerphase stammt aus der Zustandsgleichung, $\rho = PM/(ZRT)$ mit der Kompressibilität $Z$ aus PC-SAFT, und nicht aus einer Korrelation für niedrige Molmassen. Transporteigenschaften verwenden die vom Benutzer angegebenen Daten jeder Komponente, wenn sie vorhanden sind. Wenn für ein Polymer keine Daten vorliegen, wird stattdessen eine polymerspezifische Schätzung verwendet und keine Korrelation nach dem Theorem der korrespondierenden Zustände, da diese auf den kritischen Konstanten des Polymers beruht, die nur Platzhalter sind: die Wärmeleitfähigkeit der Flüssigkeit aus einer reduzierten Van Krevelen-Kurve, verankert am Wert bei 298 K, und die Oberflächenspannung aus einem Referenzwert bei 293 K mit linearer Temperatursteigung. Transporteigenschaften von Mischungen werden auf Basis der Massenanteile kombiniert, logarithmisch (Arrhenius) für die Viskosität, deren Werte mehrere Größenordnungen überspannen, und linear für Wärmeleitfähigkeit und Oberflächenspannung. Ein Mittelwert nach Stoffmengenanteilen würde dazu führen, dass der geringe Stoffmengenanteil des Polymers dessen Beitrag auslöscht.

##### Polydispersität

Ein reales Polymer ist ein Gemisch aus Kettenlängen und keine einzelne Molmasse. Das Werkzeug Polymer-Charakterisierung (*Polymer Characterization*) (im Menü Werkzeuge, *Tools*) diskretisiert eine Molmassenverteilung in eine kleine Anzahl von Pseudokomponenten gleicher Chemie und unterschiedlicher Molmasse, sodass eine polydisperse Probe direkt modelliert werden kann. Es stehen zwei Verteilungen zur Verfügung, Schulz-Zimm (eine Gamma-Verteilung) und logarithmische Normalverteilung; beide werden über die zahlenmittlere Molmasse $M_n$ und den Polydispersitätsindex $M_w/M_n$ eingegeben. Die Molmassen und Stoffmengenanteile der Schnitte werden so gewählt, dass die zahlenmittlere und die gewichtsmittlere Molmasse der Schnitte den Zielwerten entsprechen. Die Schnitte haben die Parameter des Basispolymers gemeinsam und unterscheiden sich nur in der Molmasse (und damit in der Segmentzahl), und der Flüssig–flüssig-Flash trennt sie in eine verdünnte und eine konzentrierte Phase auf, wobei die Kettenlängen zwischen beiden fraktioniert werden.

##### Copolymere

PC-SAFT modelliert auch statistische und alternierende Copolymere nach Gross, Spuhl, Tumakaka und Sadowski . Ein Copolymer wird auf der Ebene seiner *Segmente* der Wiederholungseinheiten behandelt: Die Hartketten- und Dispersionsterme werden über Segmenttypen statt über ganze Moleküle summiert, sodass ein Copolymer aus den Wiederholungseinheiten R und S die Reinstoffparameter der beiden Homopolymere wiederverwendet. Es wird durch die beiden Wiederholungseinheiten, die Copolymerzusammensetzung (den Massenanteil jeder Wiederholungseinheit) und die zahlenmittlere Molmasse definiert; die Segmentzahl jedes Typs folgt aus $m_{iR} = w_{iR}\,M\,(m/M)_R$, und der Anteil der Bindungen zwischen gleichen und ungleichen Segmenten ist durch die Zusammensetzung festgelegt. Die Wechselwirkungen zwischen ungleichen Segmenten verwenden dieselben Kombinationsregeln wie die Homopolymere, wobei die binären Segment–Segment-Wechselwirkungsparameter, einschließlich einer internen Korrektur der Wiederholungseinheit, anhand der CAS-Nummern der Segmente aus der Tabelle der Wechselwirkungsparameter gelesen werden (zum Beispiel die Ethylen–Propylen-Korrektur $k_{ij} = -0.009$ von Poly(ethylen-co-propylen)). Ein Copolymer wird mit dem Werkzeug Polymer-Charakterisierung (*Polymer Characterization*) erstellt, indem die beiden Wiederholungseinheiten, der Massenanteil und die Sequenz gewählt werden, und nimmt dann wie jede andere Komponente an Dampf–Flüssig- und Flüssig–flüssig-Gleichgewichten teil.

##### Validierung

###### Nicht assoziierende Polymerlösungen (flüssig–flüssig)

Tabelle [27](#tab:pcsaft_polymer_val) vergleicht das Modell mit Literaturdaten zu Trübungspunkten. Die Trübungsdrücke von Polypropylen/$n$-Pentan und von Polyethylen hoher Dichte/Ethylen geben die Messungen von Tumakaka et al.  auf wenige bar beziehungsweise einige zehn bar genau wieder, und die obere kritische Lösungstemperatur von Poly(methylmethacrylat)/1-Chlorbutan stimmt mit der Entmischungskuppel von Kontogeorgis und Folas  auf etwa zwei Kelvin überein.



<a id="tab:pcsaft_polymer_val"></a>



| System | Größe | Experiment | Modell |
|:---|:---|:---|:---|
| PP/$n$-Pentan ($M_w$ 50.4 kg/mol) | Trübungspunkt $P$, 5 Gew.-%, 177/187/197 °C | 47/59/73 bar | 48/62/72 bar |
| HDPE/Ethylen ($M_w$ 118 kg/mol) | Trübungspunkt $P$, 5 Gew.-%, 140/150/170 °C | 1850/1780/1650 bar | 1850/1750/1650 bar |
| PMMA/1-Chlorbutan ($M_w$ 36.5 kg/mol) | UCST ($k_{ij} = -0.0032$) | $\approx 281$ K | $\approx 283$ K |

Tabelle 27: Validierung des PC-SAFT-Polymer-LLE



###### Assoziierende Systeme (Kreuzassoziation)

Der Assoziationsterm bestimmt jede Mischung, in der zwei Komponenten Wasserstoffbrücken bilden, einschließlich der wässrigen Polymerlösungen, und wird gesondert validiert. Ungleiche Stellen assoziieren nur zwischen einem Donor und einem Akzeptor, und das chemische Potenzial der Assoziation folgt aus der Assoziations-Helmholtz-Energie, sobald zwei oder mehr Komponenten assoziieren, sodass das Modell die Gibbs-Duhem-Beziehung erfüllt. Tabelle [28](#tab:pcsaft_assoc_val) vergleicht Siedepunkte von Wasser mit Methanol und Ethanol, berechnet mit dem Wasser–Alkohol-$k_{ij}$ aus der Parametertabelle (Methanol $-0.06$, Ethanol $-0.035$, 1-Propanol $-0.04$), mit isobaren Daten von Yang et al.  und Kamihama et al. . Die Siedetemperaturen stimmen auf 0.7 K überein und die Dampfzusammensetzungen auf 0.03 im Stoffmengenanteil. Mit diesen $k_{ij}$ bleiben die drei Alkohole bei 298 K über den gesamten Zusammensetzungsbereich mit Wasser mischbar, wie sie es sind. Das Zwei-Stellen-Wasser der Parametertabelle kann nicht gleichzeitig das Dampf–Flüssig-Gleichgewicht und die Aktivitätskoeffizienten bei unendlicher Verdünnung der Alkohole in Wasser wiedergeben; die $k_{ij}$ folgen den Dampf–Flüssig-Daten. Dieselbe Kreuzassoziation liefert für Poly(ethylenglykol) in Wasser das richtige *Vorzeichen* der Abweichung vom Raoultschen Gesetz: Die Wasseraktivität wird bei jeder Zusammensetzung und Molmasse unter den idealen Wert gedrückt, also die negative Abweichung, die das Polymer wasserlöslich macht.



<a id="tab:pcsaft_assoc_val"></a>



| System | $x_w$ | $T$ exp. (K) | $T$ Modell (K) | $y_w$ exp. | $y_w$ Modell |
|:---|---:|---:|---:|---:|---:|
| Methanol + Wasser, 37.5 kPa | 0.181 | 316.24 | 316.48 | 0.078 | 0.071 |
|  | 0.550 | 322.68 | 322.63 | 0.231 | 0.218 |
|  | 0.926 | 337.78 | 337.72 | 0.596 | 0.623 |
| Ethanol + Wasser, 101.3 kPa | 0.099 | 351.26 | 350.56 | 0.100 | 0.083 |
|  | 0.430 | 352.39 | 352.75 | 0.312 | 0.312 |
|  | 0.910 | 359.70 | 360.01 | 0.559 | 0.589 |

Tabelle 28: Validierung der PC-SAFT-Kreuzassoziation: Siedepunkte von Wasser + Alkohol (Stoffmengenanteil Wasser in der Flüssigkeit $x_w$, in der Dampfphase $y_w$)



###### Copolymere

Das Copolymermodell auf Segmentebene gibt die beiden Homopolymer-Grenzfälle wieder und interpoliert zwischen ihnen. Eine Lösung von Poly(ethylen-co-propylen) in $n$-Pentan entmischt sich in eine polymerreiche Phase, deren Zusammensetzung bei gleicher Temperatur und gleichem Druck zwischen denen der Polyethylen- und der Polypropylenlösung liegt, wobei der mitgelieferte interne Ethylen–Propylen-Parameter und die Homopolymer–Lösungsmittel-Parameter verwendet werden.

##### Gültigkeitsbereich und Einschränkungen

Das Polymermodell ist genau für nicht assoziierende und schwach wechselwirkende Polymer–Lösungsmittel-Systeme, bei denen ein einzelner kleiner binärer Wechselwirkungsparameter $k_{ij}$ die Mischung erfasst, und für das Dampf–Flüssig-Gleichgewicht solcher Systeme. Einige Einschränkungen sollten beachtet werden. Stark wasserstoffbrückenbildende wässrige Systeme werden nur halbquantitativ wiedergegeben. Die Kreuzassoziation ist enthalten und liefert das richtige Vorzeichen der Abweichung von der Idealität, aber die arithmetische Kombinationsregel setzt die Kreuzassoziationsenergie auf den Mittelwert der beiden Selbstassoziationsenergien, der schwächer ist als die Selbstassoziation von Wasser; deshalb braucht der wasserreiche Dampf–Flüssig-Ast von Poly(ethylenglykol) in Wasser, den Herskowitz und Gottlieb  gemessen haben, für eine quantitative Übereinstimmung weiterhin ein angepasstes $k_{ij}$, das experimentelle geschlossene Flüssig–flüssig-Verhalten wird nicht wiedergegeben, und das Wasser–Alkohol-Dampf–Flüssig-Gleichgewicht braucht das für die gängigen Alkohole mitgelieferte kleine $k_{ij}$. Oligomere erfordern molmassenspezifische $\sigma$ und $\varepsilon/k$ statt der asymptotischen mitgelieferten Werte. Ein polydisperses Polymer wird als mehrere Pseudokomponenten eingegeben, die das Werkzeug Polymer-Charakterisierung (*Polymer Characterization*) aus einer Schulz-Zimm- oder logarithmischen Normalverteilung erzeugt, und die Copolymerbehandlung ist auf zwei Wiederholungseinheiten beschränkt.

#### Ionische Flüssigkeiten (PC-SAFT) {#sec:ionic_liquids}

##### Überblick {#überblick-84}

Das Stoffdatenpaket Ionische Flüssigkeiten (PC-SAFT) (*Ionic Liquids (PC-SAFT)*) (DWSIM Patreon) beschreibt ionische Flüssigkeiten, die als physikalische Lösungsmittel für $\ce{CO2}$, $\ce{H2S}$, $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$ und Wasser verwendet werden: die Entfernung von $\ce{CO2}$ aus Erdgas, Synthesegas oder Biogas, wobei sich das Gas in der Flüssigkeit löst, ohne zu reagieren, und durch Druckabsenkung oder mildes Erwärmen wieder freigesetzt wird . Es ist das PC-SAFT-Paket aus Abschnitt [PC-SAFT für Polymere](#sec:pcsaft_polymers) mit zwei eigenen Parametertabellen und einer Viskositätsregel für Phasen, die eine ionische Flüssigkeit enthalten. Die Zustandsgleichung, der Flash und die kalorischen Eigenschaften sind die des PC-SAFT-Pakets.

Jede ionische Flüssigkeit ist eine einzelne neutrale Komponente, das Ionenpaar, mit zwei Assoziationsstellen (Schema 2B: ein Donor und ein Akzeptor). Das Paket enthält 29 ionische Flüssigkeiten:

- Imidazolium-Tetrafluoroborate \[emim\], \[bmim\], \[hmim\] und \[omim\]\[BF$_4$\];

- Hexafluorophosphate \[bmim\], \[hmim\] und \[omim\]\[PF$_6$\];

- Bis(trifluormethylsulfonyl)imide \[emim\], \[bmim\], \[hmim\], \[omim\] und \[dmim\]\[Tf$_2$N\], \[bmpyrr\]\[Tf$_2$N\], \[N4111\]\[Tf$_2$N\] und \[P66614\]\[Tf$_2$N\];

- Trifluormethansulfonate \[emim\], \[bmim\] und \[hmim\]\[OTf\];

- Acetate \[emim\] und \[bmim\]\[Ac\];

- Dicyanamide, Thiocyanate und Tricyanomethanide von \[emim\] und \[bmim\] (\[DCA\], \[SCN\], \[TCM\]);

- , \[bmim\]\[MeSO$_4$\] und \[P66614\]\[Cl\].

Die Komponenten werden mit dem Paket installiert (je eine Komponentendatei, im Ordner `addcomps`) und erscheinen wie alle anderen in der Komponentenliste. Das Paket liefert außerdem PC-SAFT-Parameter für $\ce{H2}$, die der allgemeinen PC-SAFT-Tabelle fehlen.

Die Acetate absorbieren $\ce{CO2}$ und $\ce{H2S}$ chemisch, und das Paket bildet diese Reaktion nicht ab: Ihre Paare $\ce{CO2}$ und $\ce{H2S}$ haben keinen angepassten Parameter, und die vorhergesagten Löslichkeiten dieser beiden Gase in den Acetaten liegen weit unter den gemessenen. Die Acetate können mit den anderen gelösten Stoffen verwendet werden.

##### Reinstoffparameter

Die Segmentzahl $m$, der Segmentdurchmesser $\sigma$ und die Dispersionsenergie $\varepsilon/k$ jeder ionischen Flüssigkeit wurden an die Flüssigkeitsdichten der NIST-ILThermo-Datenbank  über Temperatur und Druck angepasst (bis zu 400 Punkte je ionische Flüssigkeit, 250–480 K und bis zu 300 MPa) und, mit geringem Gewicht, an die Verdampfungsenthalpien. Die Assoziationsenergie und das Assoziationsvolumen sind für jede ionische Flüssigkeit gleich, $\varepsilon^{AB}/k = 3134$ K und $\kappa^{AB} = 0.026$, die Mediane der Parameter, die Bülow et al. an zwölf ionische \[C$_2$mim\]-Flüssigkeiten angepasst haben .

Für die Imidazolium-Familien (\[BF$_4$\], \[PF$_6$\], \[Tf$_2$N\], \[OTf\], \[Ac\], \[DCA\], \[SCN\], \[TCM\]) erfolgt die Anpassung gemeinsam: $m$, $m\sigma^3$ und $m\varepsilon/k$ sind linear in der Molmasse, mit den Steigungen pro $\ce{CH2}$-Gruppe der $n$-Alkane von Gross und Sadowski , und nur die drei Achsenabschnitte jeder Familie werden regressiert. Die Parameter ändern sich dann gleichmäßig entlang einer homologen Reihe. Die anderen ionischen Flüssigkeiten wurden einzeln angepasst; \[emim\]\[EtSO$_4$\] und \[bmim\]\[MeSO$_4$\] wurden bei $\varepsilon/k \le 400$ K festgehalten, weil eine höhere Dispersionsenergie der Zustandsgleichung eine zweite, unechte dichte Flüssigkeitswurzel gibt. Tabelle (tab.) listet die Parameter und die Dichteabweichungen auf.

Wasserstoff ist ein einzelnes Segment ($m = 1$) mit $\sigma = 2.8183$ Å und $\varepsilon/k = 20.168$ K, angepasst an die Dichten von Normalwasserstoff aus dem NIST Chemistry WebBook (Zustandsgleichung von Leachman et al. ), 250–450 K und 1–30 MPa.

###### Komponentendateien

Die Temperaturkorrelationen der Komponentendateien (Flüssigkeitsdichte, Viskosität in der Vogel-Fulcher-Tammann-Form, Wärmekapazität, Wärmeleitfähigkeit und Oberflächenspannung) wurden an die ILThermo-Daten bei 0.1 MPa angepasst. In diesem Paket stammt die Flüssigkeitsdichte aus der Zustandsgleichung; die Dichtekorrelation dient anderen Stoffdatenpaketen. Die kritischen Konstanten, der azentrische Faktor, der Normalsiedepunkt und der Dampfdruck in den Dateien sind die des PC-SAFT-Modellfluids: Ionische Flüssigkeiten zersetzen sich lange vor dem Sieden, und diese Werte gehen nur in die Startschätzungen des Flash ein. Der Modelldampfdruck ist höher als der gemessene (um etwa zwei Größenordnungen bei \[emim\]\[Tf$_2$N\] bei 400 K ) und im Prozess dennoch vernachlässigbar: Das Lösungsmittel verlässt den Prozess nicht mit den Gasen. Die Wärmekapazität des idealen Gases ist die gemessene Wärmekapazität der Flüssigkeit abzüglich der residuellen Wärmekapazität aus PC-SAFT, sodass das Paket die Wärmekapazität der Flüssigkeit wiedergibt (Tabelle (tab.)).

###### Flüssigkeitsviskosität

Eine flüssige Phase, die eine ionische Flüssigkeit enthält, verwendet eine logarithmische Mischung der Komponentenviskositäten, gewichtet mit dem Massenanteil. Eine Mischung nach Stoffmengenanteil würde dazu führen, dass einige Prozent gelöstes Gas, das leicht und auf Molbasis reichlich vorhanden ist, die Viskosität des Lösungsmittels weit stärker senkt als gemessen. Phasen ohne ionische Flüssigkeit verwenden die Regel des PC-SAFT-Pakets.

##### Binäre Wechselwirkungsparameter

Der binäre Wechselwirkungsparameter kann von der Temperatur abhängen,


<a id="eq:il_kij"></a>

\[
k_{ij}(T) = k_{ij} + k_{ij,T}\,(T - 298.15~\mathrm{K})\tag{56}
\]


und wurde für jedes Paar aus einer ionischen Flüssigkeit mit $\ce{CO2}$, $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$, $\ce{H2S}$ und Wasser an die ILThermo-Gaslöslichkeiten (Stoffmengenanteil in der Flüssigkeit bei $T$ und $P$), Henry-Konstanten und Dampf–Flüssig-Daten von Wasser angepasst. Die Steigung $k_{ij,T}$ wurde angepasst, wenn ein Paar Daten über mindestens 30 K und 15 Punkte hatte; andernfalls ist $k_{ij}$ konstant. Etwa ein Viertel der Datensätze jedes Paares (ein Punkt von vier bei einem Paar mit nur einem Datensatz) wurde von der Anpassung zurückgehalten und nur zu ihrer Prüfung verwendet. Datensätze, die nach einer ersten Anpassung um mehr als einen Faktor 1.6 von den übrigen abwichen, wurden weggelassen; für $\ce{H2}$ wurden nur Drücke von 10 bar und darüber verwendet, weil sich die Henry-Konstanten bei niedrigem Druck verschiedener Labore um den Faktor zwei unterscheiden. Wasser assoziiert mit der ionischen Flüssigkeit über die Donor-Akzeptor-Kreuzassoziationsregel des PC-SAFT-Pakets .

Ein Paar aus $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$ oder $\ce{H2S}$ ohne Daten übernimmt den Median der angepassten Paare desselben Gases (der generische Parameter). Paare aus $\ce{CO2}$ und Wasser ohne Daten bleiben bei $k_{ij} = 0$. Tabelle (tab.) fasst die Paare zusammen; der Parameter jedes Paares mit seinen Abweichungen steht im Anpassungsordner des Paketquelltexts.

##### Validierung

Die Tabellen (tab.) bis [29](#tab:il_co2_heat) vergleichen das Paket mit experimentellen Daten. Sie wurden mit dem Skript `validate.py` im Anpassungsordner des Paketquelltexts (`Fitting`) erzeugt, das das mitgelieferte Paket über jeden Datenpunkt aufruft. Derselbe Ordner enthält die Datendateien (NIST-ILThermo-Datensätze mit ihrem Zitat, DOI und der Verwendung jeder Zeile), die Anpassungsskripte, die die mitgelieferten Parameter reproduzieren, und die Ergebnisse Punkt für Punkt.

###### Reine Flüssigkeiten

Über alle ionischen Flüssigkeiten liegt die Flüssigkeitsdichte innerhalb von 0.47 % der Daten, an die die Parameter angepasst wurden, und innerhalb von 0.52 % der zurückgehaltenen Daten; die mediane Abweichung beträgt 4.3 % bei der Viskosität, 1.1 % bei der Wärmekapazität, 1.7 % bei der Wärmeleitfähigkeit und 1.5 % bei der Oberflächenspannung. Die größten Viskositätsabweichungen, \[P66614\]\[Cl\] (21 %) und die Acetate, folgen der Streuung zwischen den Laboren und dem Wassergehalt der Proben. Ein Datensatz der Wärmekapazität von \[bmim\]\[MeSO$_4$\] liegt etwa 45 % unter den anderen, und die Korrelation dieser Komponente folgt ihm teilweise (10.7 % Abweichung).

###### Gase und Wasser

Die mediane Abweichung der $\ce{CO2}$-Löslichkeit beträgt 9.5 % bei den angepassten Daten und 16 % bei den zurückgehaltenen Daten; ein Teil des Unterschieds ist Uneinigkeit zwischen Laboren. $\ce{H2S}$ und $\ce{H2}$ werden auf wenige Prozent genau wiedergegeben, $\ce{CH4}$ und $\ce{N2}$ auf etwa 6 bis 14 %. Bei Wasser beträgt die mediane Abweichung des Partialdrucks 9.0 % bei den angepassten und 12.9 % bei den zurückgehaltenen Daten. Die gepoolte Wasserabweichung der zurückgehaltenen Daten (47.6 %) stammt von drei Datensätzen, die von den angepassten abweichen (\[bmim\]\[BF$_4$\] bis 448 K, \[emim\]\[Ac\] und \[emim\]\[EtSO$_4$\]).

Die Absorptionswärme von $\ce{CO2}$ folgt aus der Temperaturabhängigkeit der Henry-Konstante des Pakets (Tabelle [29](#tab:il_co2_heat)) und stimmt bei den meisten ionischen Flüssigkeiten auf 1 bis 2 kJ/mol mit den Daten überein. \[omim\]\[Tf$_2$N\] ist die Ausnahme: Sein $k_{ij,T}$ wurde allein an die Löslichkeit angepasst und ergibt eine zu schwache Temperaturabhängigkeit.



<a id="tab:il_co2_heat"></a>



| Ionische Flüssigkeit   | Paket | Daten: Sätze |  Daten: Bereich | Daten: Median |
|:-----------------------|------:|-------------:|----------------:|--------------:|
| \[emim\]\[BF$_4$\]   | -11.2 |            1 |           -13.3 |         -13.3 |
| \[bmim\]\[BF$_4$\]   | -14.5 |            4 |  -14.9 bis -9.7 |         -14.1 |
| \[omim\]\[BF$_4$\]   | -10.2 |            2 | -13.8 bis -10.9 |         -12.4 |
| \[bmim\]\[PF$_6$\]   | -13.9 |            6 | -15.5 bis -13.3 |         -14.2 |
| \[emim\]\[Tf$_2$N\]  | -13.9 |            5 | -16.7 bis -13.1 |         -14.1 |
| \[bmim\]\[Tf$_2$N\]  | -13.0 |            4 | -14.5 bis -11.3 |         -12.5 |
| \[hmim\]\[Tf$_2$N\]  | -12.2 |            1 |           -12.0 |         -12.0 |
| \[omim\]\[Tf$_2$N\]  |  -5.5 |            1 |           -12.0 |         -12.0 |
| \[emim\]\[EtSO$_4$\] | -13.6 |            1 |           -13.0 |         -13.0 |

Tabelle 29: Absorptionswärme von CO$_2$ (kJ/mol) aus der Temperaturabhängigkeit der Henry-Konstante: das Paket (293.15-323.15 K) gegenüber den NIST-ILThermo-Datensätzen der Henry-Konstante derselben ionischen Flüssigkeit (Bereich über die Datensätze).



##### Anwendungsbereich und Einschränkungen

- Nur physikalische Absorption. Die chemische Absorption von $\ce{CO2}$ und $\ce{H2S}$ durch die Acetate und durch andere basische Anionen wird nicht abgebildet.

- Unterhalb der kritischen Temperatur von $\ce{CO2}$ und oberhalb seines Dampfdrucks ist die $\ce{CO2}$-reiche Phase eine dichte Flüssigkeit, und der Dampf–Flüssig-Flash meldet sie als Dampf; die Zusammensetzung der Phase, die reich an ionischer Flüssigkeit ist, wird davon nicht beeinflusst. Oberhalb von etwa 190 bar kann das Modell eine einzige Phase ergeben, seinen eigenen kritischen Mischungsbereich.

- Das Flüssig–flüssig-Gleichgewicht von Wasser mit den hydrophoben ionischen Flüssigkeiten ist nicht angepasst. In der Nähe eines Wasser-Stoffmengenanteils von 0.4 bei hoher Temperatur kann das Modell zwei flüssige Phasen vorhersagen, wo die Daten eine zeigen.

- Die generischen Parameter von Paaren ohne Daten sind Schätzwerte. Ein Paar aus $\ce{CO2}$ oder Wasser ohne Daten hat $k_{ij} = 0$.

- Die Assoziationsenergie und das Assoziationsvolumen sind generisch, sodass die Ergebnisse für Wasser auf dem angepassten $k_{ij}$ beruhen; außerhalb des Bereichs der Wasserdaten wachsen die Abweichungen.

- Ionische Flüssigkeiten zersetzen sich weit oberhalb der Temperaturen eines physikalischen Absorptionsprozesses, aber ihre Langzeitstabilität liegt 100 bis 150 K unter dem durch Thermogravimetrie gemessenen Zersetzungsbeginn . Halten Sie die Regeneration unter etwa 150 °C.

##### Hinzufügen einer ionischen Flüssigkeit

Eine ionische Flüssigkeit, die das Paket nicht enthält, kann einer Simulation hinzugefügt werden. Ihre Parameter werden im Paketeditor eingegeben und mit dem Fließbild gespeichert; die Parametertabellen des Pakets selbst werden nicht bearbeitet.

1.  **Komponentendatei erstellen:** Am einfachsten beginnen Sie mit einer Kopie einer der Komponentendateien des Pakets (Ordner `addcomps` der DWSIM-Installation, Dateien `IL_*.json`). Ändern Sie den Namen und geben Sie der Komponente eine eigene CAS-Nummer: Das Paket findet jeden Parameter über die CAS-Nummer, daher darf sie keine bereits verwendete wiederholen. Behalten Sie das Tag `Ionic liquid` bei, das den flüssigen Phasen die Viskositätsregel nach Massenanteil zuweist. Geben Sie die Molmasse ein und, wenn Daten vorhanden sind, die Korrelationen (Flüssigkeitsdichte, Viskosität, Wärmekapazität, Wärmeleitfähigkeit, Oberflächenspannung, Wärmekapazität des idealen Gases). Der Komponentenersteller der klassischen Oberfläche kann außerdem eine neue Komponente in eine Datei dieser Art exportieren. Die PC-SAFT-Felder der Komponentendatei werden vom Paket nicht gelesen.

2.  **In die Simulation übernehmen:** Verwenden Sie in den Simulationseinstellungen die Option zum Importieren einer Komponente aus einer JSON-Datei (klassische und plattformübergreifende Oberfläche). Alternativ legen Sie die Datei im Ordner `addcomps` der Installation ab oder fügen sie (klassische Oberfläche) in den allgemeinen Optionen zur Liste der Komponentendateien hinzu und starten DWSIM neu; die Komponente erscheint dann in der Komponentenliste.

3.  **PC-SAFT-Parameter eingeben:** Öffnen Sie den Editor des Pakets Ionische Flüssigkeiten (PC-SAFT) (*Ionic Liquids (PC-SAFT)*). Die neue Komponente hat eine eigene Zeile mit Nullen. Geben Sie $m$, $\sigma$ (Å) und $\varepsilon/k$ (K) sowie das Assoziationsvolumen und die Assoziationsenergie ein; die Werte der mitgelieferten ionischen Flüssigkeiten, $\kappa^{AB} = 0.026$ und $\varepsilon^{AB}/k = 3134$ K, sind eine konsistente Wahl. Eine Komponente mit Nullparametern bricht die Berechnung mit einer Meldung über fehlende PC-SAFT-Parameter ab.

4.  **Binäre Parameter eingeben:** Geben Sie im selben Editor $k_{ij}$ für jedes Paar der neuen ionischen Flüssigkeit mit den anderen Komponenten ein und $k_{ij,T}$ (1/K), wenn der Parameter von der Temperatur abhängt (Gleichung [56](#eq:il_kij)). Leer gelassene Paare haben $k_{ij} = 0$. Ohne Daten sind die generischen Parameter des Pakets ein sinnvoller Anfang: $k_{ij} = -0.0615$ und $k_{ij,T} = 8.90\times10^{-4}$ K$^{-1}$ mit $\ce{CH4}$, $-0.0275$ und 0 mit $\ce{N2}$, $-0.380$ und $1.21\times10^{-3}$ K$^{-1}$ mit $\ce{H2}$, $-0.0151$ und $5.67\times10^{-5}$ K$^{-1}$ mit $\ce{H2S}$. Für $\ce{CO2}$ und Wasser schwanken die angepassten Werte von einer ionischen Flüssigkeit zur anderen zu stark für einen generischen Wert; übernehmen Sie die der nächstliegenden mitgelieferten ionischen Flüssigkeit.

5.  **Fließbild speichern:** Die Parameter liegen in der Simulationsdatei. Um sie wiederzuverwenden, bewahren Sie ein Vorlagen-Fließbild mit der Komponente und ihren Parametern auf.

Die Anpassung von $m$, $\sigma$ und $\varepsilon/k$ an Flüssigkeitsdichten über Temperatur und Druck, wie bei den mitgelieferten Komponenten, liefert die besten Ergebnisse; dafür können die Anpassungsskripte im Ordner `Fitting` des Paketquelltexts verwendet werden. Wenn die Assoziation auf den obigen Werten festgehalten wird, können die drei Parameter einer ionischen Flüssigkeit einer mitgelieferten Familie auch aus den Mitgliedern der Familie in Tabelle (tab.) interpoliert werden, die linear mit der Molmasse variieren.

#### Asphaltene (PC-SAFT) {#sec:asphaltenes_pcsaft}

##### Überblick {#überblick-85}

Das Stoffdatenpaket Asphaltene (PC-SAFT) (*Asphaltenes (PC-SAFT)*) (DWSIM Patreon) sagt vorher, wann und in welcher Menge Asphalten als eigene Phase aus einem Rohöl austritt, wenn sich dessen Druck, Temperatur oder Zusammensetzung ändern: die Druckabsenkung eines Lebendöls oberhalb seines Siedepunkts, die Injektion von $\ce{CO2}$, $\ce{N2}$ oder einem Kohlenwasserstoffgas und die Verdünnung eines Totöls mit einem paraffinischen Lösungsmittel. Es folgt dem Ansatz von Chapman und Mitarbeitern . Das Öl wird mit der PC-SAFT-Zustandsgleichung aus Abschnitt [PC-SAFT für Polymere](#sec:pcsaft_polymers) ohne den Assoziationsterm beschrieben. Das Asphalten ist eine einzelne Pseudokomponente aus voraggregierten Molekülen, standardmäßig 1700 g/mol, und seine Ausfällung ist eine Flüssig–flüssig-Aufspaltung des Öls in das verbleibende Öl und eine dichte, asphaltenreiche Phase. In diesem Bild ist die Ausfällung reversibel: Die asphaltenreiche Phase bildet sich unterhalb des oberen Onset-Drucks, wächst bis zum Siedepunkt an und löst sich wieder auf, wenn Gas das Öl verlässt, bis zum unteren Onset-Druck.

Das Paket ist das PC-SAFT-Paket mit drei Ergänzungen: einer Charakterisierung des Öls aus seiner SARA-Analyse, einer Tabelle binärer Wechselwirkungsparameter für die Pseudokomponenten und einem Flash, der die asphaltenreiche Phase zum Ergebnis des PC-SAFT-Flashs hinzufügt. Die asphaltenreiche Phase wird in der Feststoffphase des Stroms ausgewiesen, sodass die ausgefallene Menge als Feststoffdurchsatz des Stroms erscheint und ein Filter oder ein Feststoffabscheider sie aus dem Fließbild entnehmen kann.

##### Charakterisierung des Öls

Das Lebendfluid wird über seine leichten Gase (Datenbankkomponenten wie $\ce{N2}$, $\ce{CO2}$, $\ce{H2S}$, Methan, Ethan und Propan), optional eine Gruppe des schweren Gases C$_4$–C$_6$ mit ihrer Molmasse und das Stocktanköl mit seiner Molmasse $M_{\mathrm{oil}}$, seiner Dichte bei 15 °C und seiner SARA-Analyse (Saturate, Aromaten, Harze und Asphaltene, in Massenprozent) eingegeben. Ein Separatorgas und ein Stocktanköl können auch bei einem Gas–Öl-Verhältnis rekombiniert werden. Das Stocktanköl wird nach Panuganti et al.  zu drei Pseudokomponenten: Saturate (S), Aromaten + Harze (AR) und Asphaltene (A).

###### Molmassen

Das Asphalten übernimmt die vom Benutzer festgelegte Molmasse $M_A$ (standardmäßig 1700 g/mol). Die Molmassen der Saturate und der Aromaten + Harze folgen aus der Molmasse des Öls und einem festgelegten Verhältnis $r = M_{AR}/M_S$ (standardmäßig 1.4):


<a id="eq:asph_mw"></a>

\[
\frac{1}{M_{\mathrm{oil}}} = \frac{w_S}{M_S} + \frac{w_{AR}}{r\,M_S} + \frac{w_A}{M_A}\tag{57}
\]


wobei $w$ die Massenanteile der SARA-Analyse sind.

###### PC-SAFT-Parameter

Die Saturate und das schwere Gas übernehmen die Korrelationen der $n$-Alkane, mit $M$ in g/mol, $\sigma$ in Å und $\varepsilon/k$ in K:


<a id="eq:asph_sat"></a>

\[
m = 0.0257\,M + 0.8444, \qquad
  \sigma = 4.047 - 4.8013\,\frac{\ln M}{M}, \qquad
  \ln\frac{\varepsilon}{k} = 5.5769 - \frac{9.523}{M}\tag{58}
\]


Die Aromaten + Harze und das Asphalten mischen eine Korrelation für Benzolderivate (BD) und eine für mehrkernige Aromaten (PNA) über eine Aromatizität $\gamma$, jeder Parameter als $(1-\gamma)\,\theta_{BD} + \gamma\,\theta_{PNA}$:


<a id="eq:asph_bd"></a><a id="eq:asph_pna"></a>

\[
\begin{align}
  m_{BD} &= 0.0223\,M + 0.751, & \sigma_{BD} &= 4.1377 - \frac{38.1483}{M}, &
  (\varepsilon/k)_{BD} &= 0.00436\,M + 283.93 \tag{59}\\
  m_{PNA} &= 0.0101\,M + 1.7296, & \sigma_{PNA} &= 4.6169 - \frac{93.98}{M}, &
  (\varepsilon/k)_{PNA} &= 508 - \frac{234100}{M^{1.5}} \tag{60}
\end{align}
\]


Die Aromatizität der Aromaten + Harze wird durch Intervallhalbierung zwischen 0 und 1 so lange angepasst, bis die drei Pseudokomponenten die gemessene Dichte des Stocktanköls bei 15 °C und 1 atm ergeben; ohne gemessene Dichte nimmt sie den eingegebenen Wert an (standardmäßig 0.35). Die Aromatizität des Asphaltens (standardmäßig 0.5) ist der Parameter, der die Onset-Drücke festlegt, und sie soll an einen gemessenen Onset angepasst werden (Abschnitt [Werkzeuge](#sec:asph_tools)). Auch $m$, $\sigma$ und $\varepsilon/k$ des Asphaltens können direkt eingegeben werden.

###### Weitere Konstanten

Für die übrigen Eigenschaften des Pakets benötigen die Pseudokomponenten kritische Konstanten, einen Normalsiedepunkt und eine Wärmekapazität des idealen Gases. Diese stammen aus den Erdölkorrelationen des Komponentenerstellers (kritische Konstanten nach Riazi–Daubert, azentrischer Faktor nach Lee–Kesler) bei einer relativen Dichte, die aus der PC-SAFT-Dichte jeder Pseudokomponente berechnet wird. Der Siedepunkt kehrt die Molmassenkorrelation nach Riazi–Daubert um und ist beim Asphalten auf 1100 K begrenzt, das weit außerhalb des Gültigkeitsbereichs dieser Korrelation liegt. Die PC-SAFT-Parameter und die SARA-Klasse sind in der Komponente selbst gespeichert, sodass ein gespeichertes Fließbild sie behält.

##### Binäre Wechselwirkungsparameter

Die Standardwerte von $k_{ij}$ stammen von Panuganti et al. , wie von Arya  in Tabelle [30](#tab:asph_kij) zusammengestellt. Das Paket sucht ein Paar zuerst über die CAS-Nummern der beiden Komponenten und dann über die SARA-Klasse jeder Pseudokomponente, sodass sie für jedes mit dem Paket charakterisierte Öl gelten. Datenbankkomponenten von den Butanen bis zu den Hexanen übernehmen die Zeile des schweren Gases gegenüber den Pseudokomponenten; $n$-Heptan, das als Titrations-Fällungsmittel verwendet wird, hat eigene Paare mit dem Asphalten und den Aromaten + Harzen und folgt sonst den Saturaten. Die Gas–Gas-Paare der Tabelle ersetzen die des PC-SAFT-Pakets, sodass die Gasseite diejenige ist, mit der die Methode entwickelt wurde. Jedes Paar kann im Paketeditor geändert werden.



<a id="tab:asph_kij"></a>



|                  | Schweres Gas | Saturate | Aromaten + Harze | Asphaltene |
|:-----------------|-------------:|---------:|-----------------:|-----------:|
| $\ce{N2}$      |        0.075 |     0.14 |            0.158 |       0.16 |
| $\ce{CO2}$     |         0.12 |     0.13 |             0.10 |      0.191 |
| $\ce{H2S}$     |         0.07 |     0.09 |            0.015 |      0.015 |
| Methan           |         0.03 |     0.03 |            0.029 |       0.07 |
| Ethan            |         0.02 |    0.012 |            0.025 |       0.06 |
| Propan           |        0.015 |     0.01 |             0.01 |       0.01 |
| Schweres Gas     |              |    0.005 |            0.012 |       0.01 |
| Saturate         |              |          |            0.007 | $-0.004$ |
| Aromaten + Harze |              |          |                  |          0 |
| $n$-Heptan     |              |          |             0.01 |       0.01 |

Tabelle 30: Standard-Wechselwirkungsparameter $k_{ij}$ des Stoffdatenpakets Asphaltene (PC-SAFT) .



##### Flash-Berechnungen

Jeder Flash läuft in drei Schritten ab.

1.  Der PC-SAFT-Flash des Pakets berechnet die Dampf- und die Flüssigphase (und eine wasserreiche Flüssigkeit, wenn es eine gibt). Das Öl ist die Flüssigkeit, die den größten Teil des Asphaltens enthält.

2.  Ein Stabilitätstest  am Öl entscheidet, ob sich eine asphaltenreiche Phase bildet. Der Test beginnt mit zwei asphaltenreichen Probephasen (Asphalten-Stoffmengenanteile von 0.3 und 0.05) und minimiert den modifizierten Abstand zur Tangentialebene


<a id="eq:asph_tm"></a>

\[
tm^{*}(\mathbf{W}) = 1 + \sum_i W_i \left( \ln W_i + \ln\hat\varphi_i(\mathbf{W}) - d_i - 1 \right),
              \qquad d_i = \ln x_i + \ln\hat\varphi_i(\mathbf{x})\tag{61}
\]


    durch sukzessive Substitution, die jeden fünften Schritt mit der allgemeinen Methode des dominanten Eigenwerts  beschleunigt wird. Das Öl ist instabil, wenn $tm^{*} < -10^{-6}$ bei einer Probephase gilt, die reicher an Asphalten ist als das Öl (mehr als das Doppelte seines Asphalten-Stoffmengenanteils); eine Probephase, die in die Nähe der Ölzusammensetzung zurückfällt, wird verworfen, sodass das Rauschen der Dichtelösung ein stabiles Öl nie aufspaltet.

3.  Ein instabiles Öl wird durch sukzessive Substitution an einer Flüssig–flüssig-Rachford–Rice-Gleichung in das Öl und die asphaltenreiche Phase aufgespalten, abgeschlossen mit dem Newton-Verfahren an den Stoffmengen der asphaltenreichen Phase. Unterhalb des Blasenpunkts werden der Dampf, das Öl und die asphaltenreiche Phase gemeinsam gelöst, mit einer Rachford–Rice-Gleichung mit zwei Unbekannten und danach dem Newton-Verfahren, weil das Entfernen des Asphaltens aus dem Öl den Dampfanteil ändert und umgekehrt. Bei einer wasserreichen Flüssigkeit wird der Niederschlag aus dem Öl entfernt und der Rest des Fluids erneut geflasht.

Die Druck–Enthalpie- und die Druck–Entropie-Flashes iterieren mit diesem Druck–Temperatur-Flash über die Temperatur und gehen vom Ergebnis des PC-SAFT-Flashs aus; die Flashes mit vorgegebenem Volumen fügen die asphaltenreiche Phase bei der Temperatur und dem Druck hinzu, die sie finden.

###### Eigenschaften der asphaltenreichen Phase

Die asphaltenreiche Phase ist eine Flüssigkeit des Modells. Ihre Dichte stammt aus der Zustandsgleichung, und ihre Enthalpie und Entropie sind die einer Flüssigkeit derselben Zusammensetzung, ohne Schmelzwärme. Für das Fluid A aus Tabelle [31](#tab:asph_envelope) enthält sie etwa 52 Gew.-% Asphalten, der Rest sind überwiegend Aromaten + Harze.

##### Werkzeuge {#sec:asph_tools}

Drei Hilfsprogramme (im Menü Hilfsprogramme, *Utilities*, der klassischen und der plattformübergreifenden Oberfläche) arbeiten mit dem Paket zusammen:

- **Asphalten-Charakterisierung** (*Asphaltene Characterization*): übernimmt die Eingaben der obigen Charakterisierung des Öls, zeigt die Pseudokomponenten und ihre Parameter und fügt die Komponenten, das Paket (wenn das Fließbild keines hat) und einen Strom mit dem Lebendfluid zum Fließbild hinzu. Die Eingaben können in einer Fall-Datei (`.dwasph`) gespeichert und in ein anderes Fließbild geladen werden.

- **Asphalten-Hüllkurve** (*Asphaltene Envelope*): für einen Strom, der das Paket verwendet, die Blasenpunktlinie sowie der obere und der untere Onset-Druck über der Temperatur, optional für mehrere Anteile eines eingespeisten Gases aus einem anderen Strom; die ausgefallene Menge entlang einer Isotherme; und der Onset einer Titration des Totöls mit einem Fällungsmittel ($n$-Heptan, $n$-Pentan), in mL Fällungsmittel pro Gramm Öl. Beide Onsets werden vom Blasenpunkt aus gesucht, der obere aufwärts (bis 1500 bar) mit dem Stabilitätstest und der untere abwärts mit dem Flash, in Schritten, bis das Öl wieder stabil ist, und durch Intervallhalbierung verfeinert.

- **Asphalten-Anpassung** (*Asphaltene Tuning*): passt die Aromatizität des Asphaltens oder seine Dispersionsenergie $\varepsilon/k$ an gemessene Onset-Drücke an (oberer oder unterer, bei einer oder mehreren Temperaturen, mit oder ohne eingespeistes Gas). Ein Punkt wird durch Intervallhalbierung aus einem Intervall um den aktuellen Wert getroffen; mehrere Punkte durch eine Suche nach dem Goldenen Schnitt über die Summe der quadrierten Abweichungen. Ein gemessener oberer Onset, der unter dem Blasenpunkt des Modells liegt, kann nicht erreicht werden; das Werkzeug passt ihn am Blasenpunkt an und meldet das, weil es meist auf eine Gaszusammensetzung oder eine Charakterisierung hinweist, die den Sättigungsdruck des Fluids nicht wiedergibt. Der angepasste Wert kann in die Asphalten-Komponente und das Paket geschrieben werden.

Die Einstellungen der letzten Hüllkurvenstudie und die Onsets der letzten Anpassung werden mit dem Fließbild im Paket gespeichert und sind wieder da, wenn die Werkzeuge erneut geöffnet werden. Die Hüllkurvenpunkte, die Isothermendrücke und die Titration laufen parallel.

Dieselben Berechnungen sind aus Skripten verfügbar (`WithAsphalteneOil`, `AsphalteneEnvelope` und `TuneAsphaltene` des FluentAPI-Fließbilds). Der Flow-Assurance-Bericht des Rohrnetzes (*Pipe Network*) berechnet die ausgefallene Menge entlang eines Rohrs, dessen Fluid das Paket verwendet, anstelle der Vorabschätzung nach de Boer. Das Beispiel-Fließbild *Asphaltene Precipitation in a Choke* bringt Fluid A bei 400 K von 300 auf 200 bar, wobei 28 % seines Asphaltens ausfallen, und dann auf 170 bar, unterhalb des unteren Onsets, wo es sich wieder löst.

##### Validierung

Das Paket wurde mit einer unabhängigen Implementierung desselben Modells auf der PC-SAFT-Zustandsgleichung von ThermoPack  geprüft, für das Fluid A von Jamaluddin  mit den Parametern von Panuganti et al. nach Arya . Die Referenzskripte und Daten liegen im Anpassungsordner des Paketquelltexts (`Fitting`). Tabelle [31](#tab:asph_envelope) vergleicht die Hüllkurve und Tabelle [32](#tab:asph_amount) die ausgefallene Menge entlang der Isotherme bei 400 K. Die beiden Implementierungen stimmen bei den Drücken auf 0.05 % und bei den Mengen auf 0.01 Prozentpunkte überein. Bei 10 mol% eingespeistem $\ce{N2}$ beträgt der obere Onset bei 419 K in beiden 431.3 bar. Die Anpassung des Asphalten-$\varepsilon/k$ an den gemessenen Onset bei 361 K (373 bar) mit dem Anpassungswerkzeug ergibt 413.4 K, gegenüber den 413.2 K, die Panuganti et al. für dasselbe Fluid veröffentlicht haben. Die Titration des Totöls mit $n$-Heptan bei 25 °C ergibt einen Onset bei 0.61 mL/g; für dieses Öl gibt es keinen gemessenen Wert.



<a id="tab:asph_envelope"></a>



<table>
<caption>Tabelle 31: Fluid A: Drücke des unteren Onsets (LOP), des Blasenpunkts (<span class="math inline">\(P_b\)</span>) und des oberen Onsets (UOP) in bar, ThermoPack-Referenz und DWSIM, mit den gemessenen oberen Onsets <span class="citation" data-cites="Jamaluddin2002Asph"></span>.</caption>
<thead>
<tr>
<th style="text-align: right;"></th>
<th colspan="2" style="text-align: center;">LOP</th>
<th colspan="2" style="text-align: center;"><span class="math inline">\(P_b\)</span></th>
<th colspan="3" style="text-align: center;">UOP</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: right;"><span>2-3</span>(lr)<span>4-5</span>(lr)<span>6-8</span> <span class="math inline">\(T\)</span> (K)</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">gemessen</td>
</tr>
<tr>
<td style="text-align: right;">383</td>
<td style="text-align: right;">159.8</td>
<td style="text-align: right;">159.8</td>
<td style="text-align: right;">189.5</td>
<td style="text-align: right;">189.5</td>
<td style="text-align: right;">274.3</td>
<td style="text-align: right;">274.2</td>
<td style="text-align: right;">280</td>
</tr>
<tr>
<td style="text-align: right;">400</td>
<td style="text-align: right;">175.9</td>
<td style="text-align: right;">175.9</td>
<td style="text-align: right;">197.6</td>
<td style="text-align: right;">197.6</td>
<td style="text-align: right;">248.8</td>
<td style="text-align: right;">248.8</td>
<td style="text-align: right;">251</td>
</tr>
</tbody>
</table>





<a id="tab:asph_amount"></a>



| $P$ (bar) | ThermoPack |  DWSIM |
|------------:|-----------:|-------:|
|         300 |          0 |      0 |
|         240 |      5.572 |  5.573 |
|         220 |     17.506 | 17.506 |
|         200 |     28.495 | 28.495 |
|         190 |     21.358 | 21.357 |
|         180 |      6.844 |  6.844 |
|         170 |          0 |      0 |

Tabelle 32: Fluid A bei 400 K: ausgefallenes Asphalten in Prozent des Asphaltens im Zulauf.



Gegenüber den Messungen geben die veröffentlichten Parameter die oberen Onsets von 361 bis 400 K auf 2 % genau wieder (366.1, 274.3 und 248.8 bar gegenüber 373, 280 und 251 bar) und liegen bei 422 K um 8 % zu niedrig (240.2 gegenüber 262 bar). Der Blasenpunkt bei 397 K liegt in beiden Implementierungen um 6 % unter den gemessenen 209.9 bar; er hängt von den Gasparametern $k_{ij}$ der Methode ab, die an Onsets angepasst wurden. Die oberen Onsets mit 5 bis 20 mol% $\ce{N2}$ liegen um 13 bis 19 % zu niedrig. Diese Abweichungen gehören zur Charakterisierung. Die erwartete Verwendung des Pakets ist eine Anpassung des Asphaltens an einen gemessenen Onset und, wenn der Blasenpunkt bekannt ist, eine Prüfung der Gasparameter anhand dieses Blasenpunkts.

###### Gaseinspeisung

Das Fluid 1 von Arya , ein leichtes Öl, das AlHammadi et al.  untersucht haben, wurde mit 0 bis 30 mol% eines eingespeisten Kohlenwasserstoffgases gemessen (72 mol% Methan, 4 mol% $\ce{CO2}$). Die Parameter von Arya für dieses Öl wurden an die Onsets mit 5 mol% Gas angepasst, sodass die übrigen Stufen Vorhersagen sind. DWSIM und ThermoPack stimmen bei den zehn Blasenpunkten und den acht Onsets aus Tabelle [33](#tab:asph_fluid1) auf 0.03 % überein, und beide finden bei 0 mol% und 347 oder 394 K keinen Onset, wo das Öl an seinem Blasenpunkt stabil ist. Diese beiden gemessenen Onsets liegen unter dem Blasenpunkt des Modells. Die Vorhersagen mit mehr Gas liegen bei 347 K zu hoch und bei 394 K nahe an den Daten.



<a id="tab:asph_fluid1"></a>



<table>
<caption>Tabelle 33: Fluid 1 mit eingespeistem Gas: obere Onset-Drücke in bar, gemessen <span class="citation" data-cites="AlHammadi2015Asph Arya2017Asph"></span> und berechnet (DWSIM, gleich ThermoPack auf 0.03 %), mit den Parametern von Arya und mit dem aus seiner SARA-Analyse charakterisierten und an die Onsets bei 5 mol% angepassten Öl.</caption>
<thead>
<tr>
<th style="text-align: right;">Gas (mol%)</th>
<th style="text-align: right;"><span class="math inline">\(T\)</span> (K)</th>
<th style="text-align: right;">gemessen</th>
<th style="text-align: right;">Parameter von Arya</th>
<th style="text-align: right;">SARA, angepasst</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: right;">0</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">126</td>
<td style="text-align: right;">kein<span class="math inline">\(^a\)</span></td>
<td style="text-align: right;"></td>
</tr>
<tr>
<td style="text-align: right;">0</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">152</td>
<td style="text-align: right;">kein<span class="math inline">\(^a\)</span></td>
<td style="text-align: right;"></td>
</tr>
<tr>
<td style="text-align: right;">5</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">193</td>
<td style="text-align: right;">193.2</td>
<td style="text-align: right;">193.9<span class="math inline">\(^b\)</span></td>
</tr>
<tr>
<td style="text-align: right;">5</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">168</td>
<td style="text-align: right;">169.9</td>
<td style="text-align: right;">kein<span class="math inline">\(^c\)</span></td>
</tr>
<tr>
<td style="text-align: right;">15</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">296</td>
<td style="text-align: right;">362.2</td>
<td style="text-align: right;">362.5</td>
</tr>
<tr>
<td style="text-align: right;">15</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">257</td>
<td style="text-align: right;">271.4</td>
<td style="text-align: right;">270.6</td>
</tr>
<tr>
<td style="text-align: right;">30</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">630</td>
<td style="text-align: right;">835.5</td>
<td style="text-align: right;">811.6</td>
</tr>
<tr>
<td style="text-align: right;">30</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">481</td>
<td style="text-align: right;">471.9</td>
<td style="text-align: right;">472.6</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^a\)</span> das Öl ist an seinem Blasenpunkt stabil (132.7 und 147.1 bar).</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^b\)</span> angepasster Punkt.</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^c\)</span> der gemessene Onset liegt unter dem Blasenpunkt dieser Charakterisierung (178 bar).</td>
</tr>
</tbody>
</table>



###### Charakterisierung aus der SARA-Analyse und Anpassung

Die erwartete Verwendung des Pakets geht allein von der SARA-Analyse aus. Für Fluid A sagt die Charakterisierung des Pakets, mit der an den Onset bei 361 K angepassten Aromatizität des Asphaltens (Aromatizität 0.64), die Onsets bei 383, 400 und 422 K zu 286.5, 262.6 und 254.9 bar vorher (gemessen 280, 251 und 262 bar, innerhalb von 5 %) und die Onsets mit 5, 10 und 20 mol% $\ce{N2}$ bei 419 K zu 344.2, 446.4 und 703.8 bar (gemessen 379, 532 und 804 bar, 9 bis 16 % zu niedrig, gegenüber 13 bis 19 % bei den veröffentlichten Parametern). Für Fluid 1 ergibt die Charakterisierung aus der SARA-Analyse (66.26, 25.59, 5.35 und 2.8 Gew.-%, Stocktanköl von 193 g/mol und 823 kg/m$^3$) einen Blasenpunkt von 177.7 bar bei 394 K mit 5 mol% Gas, oberhalb des gemessenen Onsets von 168 bar; die Anpassung kennzeichnet diesen Punkt, folgt dem bei 347 K (Aromatizität 0.35), und die Vorhersagen mit 15 und 30 mol% Gas stimmen mit denen der Parameter von Arya auf 3 % überein (Tabelle [33](#tab:asph_fluid1)). Die Validierungsfälle x30 bis x34 der DWSIM-Validierungssuite führen alle diese Vergleiche aus.

##### Anwendungsbereich und Einschränkungen

- Nur thermodynamisches Gleichgewicht. Die Aggregationsgeschwindigkeit, die Ablagerung des Niederschlags an einer Wand und die Wirkung von Inhibitoren oder Dispergiermitteln werden nicht abgebildet. Die ausgewiesene Menge ist die Menge, die im Gleichgewicht ausfallen kann.

- Das Asphalten ist eine Pseudokomponente mit fester Molmasse. Die Onset-Drücke werden nach der Anpassung gut beschrieben; die ausgefallenen Mengen sind unsicherer, weil sie von der Molmasse des Asphaltens und von seiner Polydispersität abhängen.

- Kein Assoziationsterm. Die Wechselwirkung zwischen Harzen und Asphaltenen wird wie in der Methode von Panuganti et al. durch die Dispersionsenergie und das $k_{ij}$ getragen.

- Die Korrelationen und die Standard-$k_{ij}$ wurden an leichten und mittelschweren Ölen entwickelt. Passen Sie bei einem anderen Öl das Asphalten an einen gemessenen Onset an; ohne einen solchen sind die Onset-Drücke Schätzwerte.

- Der Niederschlag ist eine Flüssigkeit des Modells, die in der Feststoffphase ausgewiesen wird. Seine Enthalpie enthält keine Schmelzwärme, und seine Transporteigenschaften sind die einer Flüssigkeit seiner Zusammensetzung.

- Eine Titration mit einem anderen Fällungsmittel als $n$-Heptan verwendet für ihre Paare die Parameter der Saturate; passen Sie sie im Paketeditor an, wenn Titrationsdaten verfügbar sind.

#### Patel–Teja-Zustandsgleichung {#sec:pt}

##### Überblick {#überblick-86}

Die Patel–Teja-Zustandsgleichung (PT)  ist eine kubische Zustandsgleichung mit drei Parametern, die die Formen von Peng–Robinson und Soave–Redlich–Kwong verallgemeinert, indem sie einen zusätzlichen Volumentranslationsparameter $c$ einführt:


<a id="eq:pt_eos"></a>

\[
P = \frac{RT}{v - b}
    - \frac{a(T)}{v(v+b) + c(v-b)}\tag{62}
\]


Dieser zusätzliche Freiheitsgrad verbessert die Vorhersage der Flüssigkeitsdichte für polare und unpolare Fluide erheblich, ohne die Genauigkeit des Dampf–Flüssig-Gleichgewichts zu beeinträchtigen .

##### Temperaturabhängigkeit des Anziehungsparameters

Der temperaturabhängige Anziehungsparameter lautet


<a id="eq:pt_alpha"></a>

\[
a(T) = a(T_{\mathrm{c}})\,\alpha(T),
  \qquad
  \alpha(T) = \left[1 + F\!\left(1 - \sqrt{\frac{T}{T_{\mathrm{c}}}}\right)\right]^{2}\tag{63}
\]


wobei der stoffspezifische Parameter $F$ mit dem azentrischen Faktor $\omega$ korreliert ist:


<a id="eq:pt_F"></a>

\[
F = 0.452413 + 1.30982\,\omega - 0.295937\,\omega^{2}\tag{64}
\]


##### Kritische Randbedingungen

Die drei Konstanten $a(T_{\mathrm{c}})$, $b$ und $c$ ergeben sich aus den Bedingungen $(\partial P/\partial v)_{T_{\mathrm{c}}} = 0$ und $(\partial^{2} P/\partial v^{2})_{T_{\mathrm{c}}} = 0$, woraus folgt


<a id="eq:pt_abc"></a>

\[
a(T_{\mathrm{c}}) = \Omega_{a}\,\frac{R^{2}T_{\mathrm{c}}^{2}}{P_{\mathrm{c}}},
  \quad
  b = \Omega_{b}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}},
  \quad
  c = \Omega_{c}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}}\tag{65}
\]


Die dimensionslosen Parameter $\Omega_{b}$ und $\Omega_{a}$ erfüllen:


<a id="eq:pt_omega"></a>

\[
\Omega_{b}^{3} - (2 - 3\zeta_{\mathrm{c}})\Omega_{b}^{2}
  + 3\zeta_{\mathrm{c}}^{2}\Omega_{b} - \zeta_{\mathrm{c}}^{3} = 0,
  \quad
  \Omega_{c} = 1 - 3\zeta_{\mathrm{c}},
  \quad
  \Omega_{a} = 3\zeta_{\mathrm{c}}^{2} + 3(1-2\zeta_{\mathrm{c}})\Omega_{b}
             + \Omega_{b}^{2} + \Omega_{c}\tag{66}
\]


wobei $\zeta_{\mathrm{c}} = P_{\mathrm{c}} v_{\mathrm{c}} / (RT_{\mathrm{c}})$ der kritische Kompressibilitätsfaktor ist. Wenn $\zeta_{\mathrm{c}}$ nicht bekannt ist, wird er aus der verallgemeinerten Patel–Teja-Korrelation geschätzt:


\[
\zeta_{\mathrm{c}} = 0.329032 - 0.076799\,\omega + 0.0211947\,\omega^{2}
\]


##### Mischungsregeln

Für Mischungen werden die Ein-Fluid-Mischungsregeln von van der Waals angewendet:


\[
a = \sum_{i}\sum_{j} x_{i}\,x_{j}\,a_{ij},
  \quad a_{ij} = \sqrt{a_{i}\,a_{j}}\,(1 - k_{ij})
\]




\[
b = \sum_{i} x_{i}\,b_{i},
  \quad
  c = \sum_{i} x_{i}\,c_{i}
\]


wobei $k_{ij}$ der binäre Wechselwirkungsparameter ist.

##### Parameter

| Symbol | Beschreibung | Quelle |
|:---|:---|:---|
| $T_{\mathrm{c}},\,P_{\mathrm{c}}$ | Kritische Temperatur und kritischer Druck | Datenbank |
| $\omega$ | Azentrischer Faktor | Datenbank |
| $\zeta_{\mathrm{c}}$ | Kritischer Kompressibilitätsfaktor | Datenbank oder Gleichung (4) |
| $k_{ij}$ | Binärer Wechselwirkungsparameter | Angepasst oder 0 |

Parameter der Patel–Teja-Zustandsgleichung

#### Schmidt–Wenzel-Zustandsgleichung {#sec:sw}

##### Überblick {#überblick-87}

Die Schmidt–Wenzel-Zustandsgleichung (SW)  ist eine kubische Gleichung mit drei Parametern, die den azentrischen Faktor $\omega$ direkt in den abstoßenden/anziehenden Volumenterm einbezieht und so eine einzige, vom azentrischen Faktor abhängige Zustandsgleichung ergibt:


<a id="eq:sw_eos"></a>

\[
P = \frac{RT}{v - b}
    - \frac{a(T)}{v^{2} + (1 + 3\omega)\,b\,v - 3\omega\,b^{2}}\tag{67}
\]


Wenn $\omega = 1/3$ gilt, reduziert sich der Nenner auf $v(v+2b)$ und liefert die Peng–Robinson-Form; für $\omega = 0$ liefert er den Nenner von van der Waals .

##### Temperaturabhängigkeit und kritische Parameter

Die Funktion $\alpha$ hat die Soave-Form:


\[
a(T) = a_{c}\,\alpha(T),
  \quad
  \alpha(T) = \left[1 + m\!\left(1 - \sqrt{\frac{T}{T_{\mathrm{c}}}}\right)\right]^{2}
\]


mit


\[
m = 0.465 + 1.347\,\omega - 0.528\,\omega^{2}
\]


Die kritischen Konstanten sind:


\[
a_{c} = \Omega_{a}\,\frac{R^{2}T_{\mathrm{c}}^{2}}{P_{\mathrm{c}}},
  \quad
  b = \Omega_{b}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}}
\]


wobei $\Omega_{a}$ und $\Omega_{b}$ Wurzeln der Kritikalitätsbedingungen sind, die von $\omega$  abhängen.

##### Mischungsregeln

Es werden dieselben Ein-Fluid-Mischungsregeln von van der Waals wie in den Gleichungen [65](#eq:pt_abc)–[66](#eq:pt_omega) verwendet, wobei $\omega$ beim mittleren azentrischen Faktor der Mischung $\bar\omega = \sum_{i}x_{i}\omega_{i}$ ausgewertet wird.

#### Cubic-Plus-Association-Zustandsgleichung (CPA) {#sec:cpa}

##### Überblick {#überblick-88}

Die Zustandsgleichung Cubic-Plus-Association (CPA), die von Kontogeorgis et al.  vorgeschlagen wurde, kombiniert eine übliche kubische Zustandsgleichung mit dem Assoziationsterm aus der Störungstheorie erster Ordnung von Wertheim . Je nach zugrunde liegender kubischer Gleichung sind zwei Varianten verfügbar:

- **SRK-CPA**: kubische Gleichung von Soave–Redlich–Kwong 

- **PR-CPA**: kubische Gleichung von Peng–Robinson 

Der Druckausdruck lautet


<a id="eq:cpa_pressure"></a>

\[
P = P_{\mathrm{cubic}}(T,v) + P_{\mathrm{assoc}}(T,v,\mathbf{x})\tag{68}
\]


wobei $P_{\mathrm{cubic}}$ die SRK- oder PR-Gleichung ist und $P_{\mathrm{assoc}}$ der Assoziationsbeitrag.

##### Kubische Beiträge

Für SRK-CPA:


\[
P_{\mathrm{cubic}}^{\mathrm{SRK}} = \frac{RT}{v-b} - \frac{a(T)}{v(v+b)}
\]


Für PR-CPA:


\[
P_{\mathrm{cubic}}^{\mathrm{PR}} = \frac{RT}{v-b} - \frac{a(T)}{v(v+b)+b(v-b)}
\]


Der temperaturabhängige Anziehungsparameter verwendet die Soave-Funktion $\alpha$ mit stoffspezifischen Parametern $a_{0}$ und $b_{1}$ (die die üblichen, aus dem kritischen Punkt abgeleiteten Werte für assoziierende Komponenten ersetzen) .

##### Assoziationsbeitrag

Die residuelle Helmholtz-Energie aus der Assoziation ist :


<a id="eq:cpa_assoc"></a>

\[
\frac{A^{\mathrm{assoc}}}{NkT}
  = \sum_{i} x_{i} \sum_{A_{i}}
    \left[\ln X^{A_{i}} - \frac{X^{A_{i}}}{2} + \frac{1}{2}\right]\tag{69}
\]


wobei $X^{A_{i}}$ der Monomeranteil an der Assoziationsstelle $A$ der Spezies $i$ ist (der Anteil der Moleküle $i$, die an der Stelle $A$ *nicht* gebunden sind), erhalten durch Lösen der Massenwirkungsgleichung:


<a id="eq:cpa_XA"></a>

\[
X^{A_{i}} = \frac{1}{1 + \rho\displaystyle\sum_{j}x_{j}
                        \sum_{B_{j}} X^{B_{j}}\,\Delta^{A_{i}B_{j}}}\tag{70}
\]


##### Assoziationsstärke

Die Assoziationsstärke zwischen den Stellen $A_{i}$ und $B_{j}$ beträgt


<a id="eq:cpa_delta"></a>

\[
\Delta^{A_{i}B_{j}}
  = g^{\mathrm{hs}}(\bar{\sigma})\,b_{ij}\,\beta^{A_{i}B_{j}}
    \left[\exp\!\left(\frac{\varepsilon^{A_{i}B_{j}}}{kT}\right) - 1\right]\tag{71}
\]


wobei $g^{\mathrm{hs}}$ die radiale Verteilungsfunktion bei Kontakt für harte Kugeln ist (vereinfachter Carnahan–Starling-Ausdruck ), $\varepsilon^{AB}$ die Assoziationsenergie und $\beta^{AB}$ der Parameter des Assoziationsvolumens.

##### Assoziationsschemata

Übliche Assoziationsschemata und ihre Stellentypen sind in Tabelle [34](#tab:cpa_schemes) aufgeführt.



<a id="tab:cpa_schemes"></a>



| Schema | Positive Stellen | Negative Stellen |
|:-------|:-----------------|:-----------------|
| 2B     | 1 (H-Donor)      | 1 (H-Akzeptor)   |
| 3B     | 1                | 2                |
| 4C     | 2                | 2                |
| 1A     | 1                | 0 (inert)        |

Tabelle 34: Standard-Assoziationsschemata in CPA



##### Reinstoffparameter

Jede assoziierende Komponente benötigt fünf CPA-Parameter: $a_{0}$ (J$\cdot$m$^{3}$/mol$^{2}$), $b$ (m$^{3}$/mol), $b_{1}$ (Temperaturkoeffizient von $\alpha$), $\varepsilon^{AB}/k$ (K) und $\beta^{AB}$ (dimensionslos), angepasst an Daten zu Sättigungsdruck und Flüssigkeitsdichte.

#### Perturbed-Chain Statistical Associating Fluid Theory (PC-SAFT) {#sec:pcsaft}

##### Überblick {#überblick-89}

Die Zustandsgleichung Perturbed-Chain SAFT (PC-SAFT) von Gross & Sadowski  modelliert Moleküle als Ketten aus Segmenten harter Kugeln mit dispersiven (van der Waals) und assoziativen Wechselwirkungen. Die gesamte residuelle Helmholtz-Energie pro Mol beträgt


<a id="eq:pcsaft_ares"></a>

\[
\tilde{a}^{\mathrm{res}} =
    \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}} + \tilde{a}^{\mathrm{assoc}}\tag{49}
\]


Die in ThermoPack implementierte Variante ist PCP-SAFT , die einen polaren Beitrag für dipolare/quadrupolare Moleküle hinzufügt: $\tilde{a}^{\mathrm{res}} = \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}}
+ \tilde{a}^{\mathrm{assoc}} + \tilde{a}^{\mathrm{polar}}$.

##### Hartkettenterm

Der Hartkettenbeitrag ist :


\[
\tilde{a}^{\mathrm{hc}} =
    \bar{m}\,\tilde{a}^{\mathrm{hs}} - \sum_{i} x_{i}(m_{i}-1)\ln g_{ii}^{\mathrm{hs}}
\]


wobei $\bar{m} = \sum_{i} x_{i}\,m_{i}$ die mittlere Segmentzahl ist, $\tilde{a}^{\mathrm{hs}}$ die Helmholtz-Energie harter Kugeln nach Carnahan–Starling ist und $g_{ii}^{\mathrm{hs}}$ die radiale Verteilungsfunktion harter Kugeln bei Kontakt. Der Packungsanteil ist über den temperaturabhängigen Segmentdurchmesser $d_{i}(T)$ definiert:


\[
\eta = \frac{\pi}{6}\,\rho\sum_{i}x_{i}\,m_{i}\,d_{i}^{3}(T),
  \quad
  d_{i}(T) = \sigma_{i}\!\left[1 - 0.12\exp\!\left(-\frac{3\varepsilon_{i}}{kT}\right)\right]
\]


##### Dispersionsterm

Die Störungsentwicklung zweiter Ordnung nach Barker–Henderson ergibt :


\[
\tilde{a}^{\mathrm{disp}} =
    -2\pi\rho\,I_{1}(\eta,\bar{m})\,\overline{m^{2}\varepsilon\sigma^{3}}
    - \pi\rho\,\bar{m}\,C_{1}\,I_{2}(\eta,\bar{m})\,\overline{m^{2}\varepsilon^{2}\sigma^{3}}
\]


wobei $I_{1}$ und $I_{2}$ Potenzreihen in $\eta$ mit $\bar{m}$-abhängigen Koeffizienten sind, $C_{1}$ ein Kompressibilitätsfaktor ist und die Mischungsintegrale lauten:


\[
\overline{m^{2}\varepsilon^{n}\sigma^{3}} =
    \sum_{i}\sum_{j} x_{i}\,x_{j}\,m_{i}\,m_{j}
      \!\left(\frac{\varepsilon_{ij}}{kT}\right)^{\!n} \sigma_{ij}^{3}
\]


mit den Kombinationsregeln nach Lorentz–Berthelot $\sigma_{ij} = (\sigma_{i}+\sigma_{j})/2$ und $\varepsilon_{ij} = \sqrt{\varepsilon_{i}\varepsilon_{j}}(1-k_{ij})$.

##### Assoziationsterm

Der Assoziationsterm folgt den Gleichungen [69](#eq:cpa_assoc)–[71](#eq:cpa_delta), wobei die radiale Verteilungsfunktion der harten Ketten $g^{\mathrm{hc}}$ an die Stelle von $g^{\mathrm{hs}}$ tritt, und verwendet Kombinationsregeln vom SAFT-Typ für kreuzassoziierende Paare .

##### Reinstoffparameter

Jedes nicht assoziierende Molekül benötigt drei Reinstoffparameter: $m$ (Segmentzahl), $\sigma$ (Segmentdurchmesser, Å) und $\varepsilon/k$ (Dispersionsenergie, K). Assoziierende Moleküle benötigen zusätzlich $\varepsilon^{AB}/k$ (K) und $\kappa^{AB}$ (Assoziationsvolumen, dimensionslos).

#### Vereinfachtes Perturbed-Chain-SAFT (SPC-SAFT) {#sec:spcsaft}

##### Überblick {#überblick-90}

SPC-SAFT  behält die Ketten- und Assoziationsterme von PC-SAFT bei, ersetzt aber die vollständige Dispersion mit Störung zweiter Ordnung durch einen vereinfachten Ausdruck erster Ordnung auf Basis einer Mean-Field-Näherung. Die residuelle Helmholtz-Energie beträgt


\[
\tilde{a}^{\mathrm{res}} =
    \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp,simplified}} + \tilde{a}^{\mathrm{assoc}}
\]


##### Vereinfachter Dispersionsterm

Der vereinfachte Dispersionsterm verwendet das Mean-Field-Integral $J(\eta,\bar{m})$ mit einem reduzierten Parametersatz :


\[
\tilde{a}^{\mathrm{disp,simplified}}
  = -2\pi\rho\,\bar{m}^{2}\,\varepsilon_{m}\sigma_{m}^{3}\,J(\eta)
\]


Diese Formulierung senkt den Rechenaufwand und erhält die Genauigkeit für industrielle Dampf–Flüssig-Gleichgewichtsberechnungen mit kleineren Parametersätzen im Vergleich zum vollständigen PC-SAFT. Die Reinstoffparameter ($m$, $\sigma$, $\varepsilon/k$ und gegebenenfalls Assoziationsparameter) sind direkt von PC-SAFT übertragbar .

#### SAFT-VR-Mie-Zustandsgleichung {#sec:saftvrmie}

##### Überblick {#überblick-91}

Die SAFT-VR-Mie-Zustandsgleichung von Lafitte et al.  verwendet das verallgemeinerte Mie-Paarpotenzial anstelle der Potenziale harter Kugeln und der Kastenpotenziale früherer SAFT-Varianten. Das bietet einen zusätzlichen Freiheitsgrad bei der Modellierung der “Weichheit” des abstoßenden Kerns und der Reichweite der anziehenden Mulde.

##### Mie-Potenzial

Das Segment–Segment-Wechselwirkungspotenzial lautet


<a id="eq:mie_potential"></a>

\[
u(r) = C\,\varepsilon
  \left[
    \left(\frac{\sigma}{r}\right)^{\!\lambda_{r}}
    - \left(\frac{\sigma}{r}\right)^{\!\lambda_{a}}
  \right],
  \quad
  C = \frac{\lambda_{r}}{\lambda_{r}-\lambda_{a}}
      \left(\frac{\lambda_{r}}{\lambda_{a}}\right)^{\!\lambda_{a}/(\lambda_{r}-\lambda_{a})}\tag{72}
\]


wobei $\lambda_{r}$ und $\lambda_{a}$ der abstoßende beziehungsweise der anziehende Exponent sind. Das Lennard-Jones-12-6-Potenzial ergibt sich für $\lambda_{r}=12$, $\lambda_{a}=6$.

##### Residuelle Helmholtz-Energie

Die gesamte residuelle Helmholtz-Energie pro Mol beträgt


<a id="eq:saftvrmie_ares"></a>

\[
\tilde{a}^{\mathrm{res}}
  = \tilde{a}^{\mathrm{mono}} + \tilde{a}^{\mathrm{chain}} + \tilde{a}^{\mathrm{assoc}}\tag{73}
\]


Der Monomerterm wird mit einer Störungsentwicklung dritter Ordnung nach Barker–Henderson ausgewertet, die auf Mie-Referenzfluide angewendet wird :


\[
\tilde{a}^{\mathrm{mono}} = \tilde{a}^{\mathrm{hs}} + \tilde{a}_{1} + \tilde{a}_{2} + \tilde{a}_{3}
\]


Der Störungsterm erster Ordnung:


\[
\tilde{a}_{1} = 2\pi\rho\sum_{i}\sum_{j}x_{i}x_{j}m_{i}m_{j}
    \int_{0}^{\infty} u_{ij}(r)\,g_{ij}^{\mathrm{hs}}(r)\,r^{2}\,\mathrm{d}r
\]


Die Terme höherer Ordnung $\tilde{a}_{2}$ und $\tilde{a}_{3}$ erfassen lokale Dichteschwankungen und werden analytisch mit dem Mittelwertsatz und der Näherung der lokalen Kompressibilität ausgewertet .

Der Kettenterm:


\[
\tilde{a}^{\mathrm{chain}} = -\sum_{i} x_{i}(m_{i}-1)\ln\,y_{ii}^{\mathrm{Mie}}(\sigma_{ii})
\]


wobei $y_{ii}^{\mathrm{Mie}}$ die Hohlraum-Korrelationsfunktion ist.

##### Reinstoffparameter

| Symbol                 | Beschreibung                             | Einheit |
|:-----------------------|:-----------------------------------------|:--------|
| $m$                  | Anzahl der Segmente pro Kette            | –       |
| $\sigma$             | Segmentdurchmesser                       | Å       |
| $\varepsilon/k$      | Dispersionsenergie des Segments          | K       |
| $\lambda_{r}$        | Abstoßender Mie-Exponent                 | –       |
| $\lambda_{a}$        | Anziehender Mie-Exponent (oft 6)         | –       |
| $\varepsilon^{AB}/k$ | Assoziationsenergie (falls assoziierend) | K       |
| $\kappa^{AB}$        | Assoziationsvolumen (falls assoziierend) | –       |

Reinstoffparameter von SAFT-VR Mie

#### SAFT-VRQ-Mie-Zustandsgleichung {#sec:saftvrqmie}

##### Überblick {#überblick-92}

SAFT-VRQ Mie  erweitert SAFT-VR Mie um quantenmechanische Effekte, die für leichte Moleküle wie $\ce{H2}$, $\ce{D2}$, $\ce{He}$ und $\ce{Ne}$ relevant sind. Quantenkorrekturen werden über den Störungsansatz nach Feynman–Hibbs (FH) berücksichtigt .

##### Quantenkorrigiertes Paarpotenzial

Das effektive Paarpotenzial erster Ordnung in der thermischen de Broglie-Wellenlänge ist :


<a id="eq:fh1"></a>

\[
u^{\mathrm{FH1}}(r) = u^{\mathrm{Mie}}(r)
    + \frac{\hbar^{2}}{24\mu\,kT}\nabla^{2}u^{\mathrm{Mie}}(r)\tag{74}
\]


wobei $\mu = m_{1}m_{2}/(m_{1}+m_{2})$ die reduzierte Masse ist und der Laplace-Operator des Mie-Potenzials lautet:


\[
\nabla^{2}u^{\mathrm{Mie}}(r) = C\,\varepsilon\,\sigma^{2}
    \left[
      \frac{\lambda_{r}(\lambda_{r}+1)}{\sigma^{2}}
      \!\left(\frac{\sigma}{r}\right)^{\!\lambda_{r}+2}
      - \frac{\lambda_{a}(\lambda_{a}+1)}{\sigma^{2}}
      \!\left(\frac{\sigma}{r}\right)^{\!\lambda_{a}+2}
    \right]
\]


Eine Korrektur zweiter Ordnung $u^{\mathrm{FH2}}$ ist für die leichtesten Spezies ($\ce{H2}$, $\ce{He}$) verfügbar . Das korrigierte Potenzial wird dann in allen Störungsintegralen von SAFT-VR Mie anstelle von $u^{\mathrm{Mie}}$ verwendet.

##### Dimensionsloser Quantenparameter

Die Stärke der Quantenkorrektur wird durch den de Broglie-Parameter charakterisiert:


\[
Q^{2} = \frac{\hbar^{2}}{m\,\varepsilon\,\sigma^{2}\,k}
\]


Ein größeres $Q$ (kleinere Masse, kleinere Potenzialmulde) weist auf stärkere Quanteneffekte hin. Für $\ce{H2}$ bei 298 K übersteigt die Korrektur des zweiten Virialkoeffizienten 20% .

#### Modifizierte Benedict–Webb–Rubin-Gleichung (MBWR) {#sec:mbwr}

##### Überblick {#überblick-93}

Die Modifizierte Benedict–Webb–Rubin-Gleichung (MBWR) ist eine hochgenaue Mehrparameter-Zustandsgleichung, die als Potenzreihe in der molaren Dichte $\rho$ ausgedrückt wird. Zwei Varianten sind in der ThermoPack-Bibliothek verfügbar:

- **MBWR19** : Form mit 19 Termen, weit verbreitet für kryogene Fluide (N$_2$, O$_2$, Ar, CH$_4$ usw.)

- **MBWR32** : Erweiterung auf 32 Terme mit höherer Genauigkeit über weite Temperatur- und Druckbereiche

##### Form MBWR19

Der Druck ist :


<a id="eq:mbwr19"></a>

\[
P = \rho RT + \sum_{n=2}^{9} a_{n}(T)\,\rho^{n}
    + \exp\!\left(-\gamma\rho^{2}\right)
      \sum_{n=1}^{5} a_{n+9}(T)\,\rho^{2n-1}\tag{75}
\]


wobei $\gamma = 1/\rho_{\mathrm{c}}^{2}$ und die temperaturabhängigen Koeffizienten die allgemeine Form haben:


\[
a_{n}(T) = \sum_{k=1}^{K_{n}}
    \frac{c_{nk}}{T^{k-1}}
\]


mit empirischen Konstanten $c_{nk}$, die an PVT-, Sättigungs- und kalorische Daten angepasst wurden.

##### Form MBWR32

Die MBWR32-Gleichung von Younglove–Ely  verwendet 32 Terme:


<a id="eq:mbwr32"></a>

\[
P = \sum_{n=1}^{9} a_{n}(T)\,\rho^{n}
    + \exp\!\left(-\gamma\rho^{2}\right)
      \sum_{n=10}^{15} a_{n}(T)\,\rho^{2n-21}\tag{76}
\]


Die Koeffizienten $a_{n}$ sind Polynomfunktionen von $1/T$ mit bis zu fünf Termen je Koeffizient, was insgesamt 32 temperaturabhängige Parameter ergibt. Sowohl die MBWR19- als auch die MBWR32-Form liefern für Reinstoffe Dichten, Enthalpien, Entropien und Phasengrenzen mit nahezu experimenteller Genauigkeit.

##### Abgeleitete Eigenschaften

Alle thermodynamischen Eigenschaften werden aus den Gleichungen [75](#eq:mbwr19)–[76](#eq:mbwr32) analytisch über thermodynamische Standardbeziehungen abgeleitet. Die residuelle Helmholtz-Energie ergibt sich durch Integration:


\[
\frac{A^{\mathrm{res}}}{RT}
  = \int_{\infty}^{\rho} \frac{P/(\rho RT) - 1}{\rho}\,\mathrm{d}\rho
\]


#### Mehrparameter-Zustandsgleichung des NIST (NIST-MEOS) {#sec:nistmeos}

##### Überblick {#überblick-94}

Die Mehrparameter-Zustandsgleichungen des NIST, die überwiegend von Span, Lemmon, Wagner und Mitarbeitern  entwickelt wurden, stellen den Stand der Technik bei der thermodynamischen Genauigkeit für Reinfluide dar. Sie sind als explizite Funktionen der reduzierten Helmholtz-Energie $\alpha(\delta,\tau)$ formuliert:


<a id="eq:meos_alpha"></a>

\[
\frac{A(\rho,T)}{RT} = \alpha(\delta,\tau)
    = \alpha^{\mathrm{o}}(\delta,\tau) + \alpha^{\mathrm{r}}(\delta,\tau)\tag{77}
\]


wobei $\delta = \rho/\rho_{\mathrm{c}}$ und $\tau = T_{\mathrm{c}}/T$ die reduzierte Dichte und die inverse Temperatur sind.

##### Idealgasanteil

Der Helmholtz-Beitrag des idealen Gases ist :


<a id="eq:meos_ideal"></a>

\[
\alpha^{\mathrm{o}}(\delta,\tau)
  = \ln\delta + a_{1} + a_{2}\tau + a_{3}\ln\tau
  + \sum_{k=4}^{K} a_{k}\ln\!\left[1 - \exp(-\vartheta_{k}\tau)\right]\tag{78}
\]


Die logarithmischen Terme stellen quantenmechanische (Einstein-)Oszillatoren dar, die den Schwingungsmoden des Moleküls entsprechen.

##### Residualanteil

Die residuelle Helmholtz-Energie ist eine Funktion mit mehreren Termen der Form:


<a id="eq:meos_residual"></a>

\[
\alpha^{\mathrm{r}}(\delta,\tau)
  = \sum_{k=1}^{K_{1}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
  + \sum_{k=K_{1}+1}^{K_{2}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
    \exp(-\delta^{c_{k}})
  + \sum_{k=K_{2}+1}^{K_{3}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
    \exp\!\left[-\eta_{k}(\delta-\varepsilon_{k})^{2}-\beta_{k}(\tau-\gamma_{k})^{2}\right]\tag{79}
\]


Die dritte Gruppe der Gauß-Terme (“Bank”-Terme) dient zur Darstellung des Bereichs nahe dem kritischen Punkt .

##### Thermodynamische Eigenschaften aus den Ableitungen der Helmholtz-Energie

Alle Gleichgewichtseigenschaften folgen aus den partiellen Ableitungen von $\alpha$. Eine Auswahl wichtiger Beziehungen ist:


\[
Z = \frac{Pv}{RT} = 1 + \delta\,\alpha^{\mathrm{r}}_{\delta}
\]




\[
\frac{H - H^{\mathrm{ig}}}{RT}
  = \tau\!\left(\alpha^{\mathrm{o}}_{\tau} + \alpha^{\mathrm{r}}_{\tau}\right)
    + \delta\,\alpha^{\mathrm{r}}_{\delta} + 1
    - \frac{H^{\mathrm{ig}}}{RT}
  \quad\text{(simplified form)}
\]




\[
\frac{S - S^{\mathrm{ig}}}{R}
  = \tau\!\left(\alpha^{\mathrm{o}}_{\tau} + \alpha^{\mathrm{r}}_{\tau}\right)
    - \alpha^{\mathrm{o}} - \alpha^{\mathrm{r}}
  \quad\text{(simplified form)}
\]


wobei die Indizes partielle Ableitungen bezeichnen: $\alpha^{\mathrm{r}}_{\delta} = (\partial\alpha^{\mathrm{r}}/\partial\delta)_{\tau}$ usw.

##### Genauigkeit und Abdeckung der Komponenten

NIST-MEOS-Gleichungen sind für über 200 Fluide in der ThermoPack-Datenbank verfügbar, darunter Kältemittel, Kohlenwasserstoffe, kryogene Fluide und gängige Gase. Für Referenzfluide wie Wasser (IAPWS-IF97 ), Kohlendioxid  und Stickstoff  gelten die Gleichungen im gesamten Fluidbereich vom Tripelpunkt bis zum Mehrfachen der kritischen Temperatur, mit Unsicherheiten der Dichte typischerweise unter 0.1% und der Schallgeschwindigkeit unter 0.02%.

#### ThermoPack-Backend und gemeinsame Rechenfunktionen {#sec:thermopack_backend}

Alle Stoffdatenpakete in diesem Abschnitt verwenden die quelloffene ThermoPack-Bibliothek  als Rechen-Backend, auf das DWSIM über die Python .NET-Interoperabilitätsschicht zugreift. Gemeinsame Funktionen sind:

- **Fugazität und Phasengleichgewicht:** Fugazitätskoeffizienten $\ln\hat\phi_{i}$ werden analytisch aus der jeweiligen Ableitung der Helmholtz-Energie oder der druckexpliziten Gleichung gewonnen.

- **Kalorische Eigenschaften:** Abweichungen von Enthalpie und Entropie gegenüber dem Bezug des idealen Gases werden mit thermodynamischen Standardbeziehungen analytisch berechnet.

- **Poynting-Korrektur:** Partielle Molvolumina für kondensierte Phasen werden verwendet, um eine Poynting-Druckkorrektur auf die Fugazitäten der Flüssigkeit anzuwenden.

- **Wärmekapazitäten:** $C_{p}$ und $C_{v}$ werden über analytische residuelle Ableitungen ausgewertet, ergänzt durch Polynom- oder NASA-Korrelationen für das ideale Gas.

- **Transporteigenschaften:** Viskosität, Wärmeleitfähigkeit und Oberflächenspannung werden durch die Korrelation von Lee–Kesler und weitere eingebaute Korrelationen im Rahmen der Standardmodelle für Transporteigenschaften von DWSIM bereitgestellt.

