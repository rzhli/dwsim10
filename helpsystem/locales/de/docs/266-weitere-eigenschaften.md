# Weitere Eigenschaften

#### Echter kritischer Punkt

Die Gibbs-Kriterien für den echten kritischen Punkt eines Gemischs aus $n$ Komponenten lassen sich in verschiedenen Formen ausdrücken, aber die bei einer druckexpliziten kubischen Zustandsgleichung bequemste ist



<a id="eq:PC1"></a>

\[
L=\left|\begin{array}{cccc}
A_{11} & A_{12} & \ldots & A_{1n}\\
A_{21} & A_{22}\\
\vdots\\
A_{n1} & \ldots & \ldots & A_{nn}
\end{array}\right|=0\tag{1}
\]




<a id="eq:PC2"></a>

\[
M=\left|\begin{array}{cccc}
A_{11} & A_{12} & \ldots & A_{1n}\\
A_{21} & A_{22}\\
\vdots\\
A_{n-1,1} & \ldots & \ldots & A_{n-1,n}\\
\frac{\partial L}{\partial n_{1}} & \ldots & \ldots & \frac{\partial L}{\partial n_{n}}
\end{array}\right|=0,\tag{2}
\]


wobei



\[
A_{12}=\left(\frac{\partial^{2}A}{\partial n_{1}\partial n_{2}}\right)_{T,V}
\]


Alle Terme $A$ in den Gleichungen [1](#eq:PC1) und [2](#eq:PC2) sind die zweiten Ableitungen der gesamten Helmholtz-Energie $\underline{A}$ nach den Stoffmengen bei konstantem $T$ und $V$ . Die Determinanten, die durch [1](#eq:PC1) und [2](#eq:PC2) ausgedrückt werden, werden gleichzeitig nach dem kritischen Volumen und der kritischen Temperatur gelöst. Der kritische Druck wird dann mit der ursprünglichen Zustandsgleichung bestimmt.

DWSIM verwendet für die Berechnung des echten kritischen Punkts mit den Zustandsgleichungen *Peng-Robinson* und *Soave-Redlich-Kwong* das von Heidemann und Khalil beschriebene Verfahren.

#### Nachschlagetabelle der Phasenhüllkurve

DWSIM kann die Phasenhüllkurve eines Stoffstroms optional vorab berechnen und als Nachschlagetabelle speichern. Diese Tabelle dient zwei Zwecken: der schnellen Bestimmung des Phasenbereichs und der Schätzung der Starttemperatur für Flash-Berechnungen auf Basis von Enthalpie und Entropie.

###### Bestimmung des Phasenbereichs

Für einen gegebenen Abfragepunkt $(T,P)$ bestimmt die Nachschlagetabelle den Phasenbereich mit dem folgenden Algorithmus:

1.  Wenn Daten zum Fest-Flüssig-Gleichgewicht vorliegen, wird die Solidustemperatur $T_{\mathrm{sol}}(P)$ aus der SLE-Kurve interpoliert. Falls $T<T_{\mathrm{sol}}$ , liegt der Punkt im Feststoffbereich. Wenn außerdem eine Liquiduskurve vorhanden ist und $T_{\mathrm{sol}}\leq T\leq T_{\mathrm{liq}}$ gilt, handelt es sich um Feststoff+Flüssigkeit.

2.  Ein geschlossenes Polygon wird gebildet, indem die Siedekurve (nach aufsteigendem Druck sortiert) mit der Taukurve (in umgekehrter Reihenfolge) verkettet wird. Ein Punkt-in-Polygon-Test mit Strahlverfolgung bestimmt, ob $(T,P)$ im Bereich des Dampf-Flüssigkeits-Gleichgewichts liegt.

3.  Für Drücke oberhalb des kritischen Drucks $P_{c}$ wird die gemittelte Widom-Linie beim Abfragedruck interpoliert. Falls $T\leq T_{\mathrm{Widom}}(P)$ , wird das Fluid als flüssigkeitsähnlich eingestuft, sonst als dampfähnlich.

4.  Außerhalb der VLE-Hüllkurve bei unterkritischen Drücken: Falls $T\leq T_{c}$ , ist die Phase flüssig, sonst dampfförmig.

###### Startwerte für den Flash

Die Nachschlagetabelle speichert Werte der Enthalpie $H$ und der Entropie $S$ entlang der Siede- und der Taukurve. Für Flash-Berechnungen mit Druck und Enthalpie (PH) und mit Druck und Entropie (PS) interpoliert DWSIM entlang dieser Kurven, um eine Starttemperatur $T_{0}$ zu liefern, die den Standardwert ersetzt, der an den iterativen Löser übergeben wird.

Für einen PH-Flash bei vorgegebenem $(P,H)$ :

- Die Siede- und die Taukurve werden nach Abschnitten durchsucht, in denen die vorgegebene Enthalpie beim gegebenen Druck eingeschlossen ist.

- Wenn der Punkt zwischen der Siedeenthalpie $H_{\mathrm{bub}}(P)$ und der Tauenthalpie $H_{\mathrm{dew}}(P)$ liegt, wird die Temperatur durch lineare Interpolation geschätzt:



\[
T_{0}=T_{\mathrm{bub}}+\frac{H-H_{\mathrm{bub}}}{H_{\mathrm{dew}}-H_{\mathrm{bub}}}\left(T_{\mathrm{dew}}-T_{\mathrm{bub}}\right)
\]


- Wenn der Punkt außerhalb des Zweiphasenbereichs liegt, wird die Temperatur der nächstgelegenen Grenze (Siede- oder Taupunkt) als Startwert verwendet.

Dasselbe Verfahren gilt für PS-Flashes mit Entropiewerten. Diese Schätzwerte verbessern die Konvergenz im überkritischen und im nahkritischen Bereich erheblich, in dem die standardmäßigen Startwerte oft weit von der Lösung entfernt sind.

###### Konfiguration

Die Nachschlagetabelle wird durch zwei Eigenschaften des Stoffstroms gesteuert:

- **GeneratePhaseEnvelopeLookup** (Boolean, Standard False) - aktiviert oder deaktiviert die Erzeugung der Nachschlagetabelle. Wenn sie aktiviert ist, wird die Tabelle vor jeder Gleichgewichtsberechnung synchron erstellt.

- **PhaseEnvelopeLookupMode** - wählt zwischen *WidomOnly* (Siede-, Tau- und Widom-Kurven) und *FullEnvelope* (enthält zusätzlich die Kurven des Fest-Flüssig-Gleichgewichts).

Die Tabelle wird beim Speichern der Simulation zusammen mit dem Stoffstrom gespeichert, sodass sie beim Laden nicht neu berechnet werden muss. Eine Prüfung der Zusammensetzung stellt sicher, dass eine gespeicherte Tabelle nur wiederverwendet wird, wenn sich die Zusammensetzung des Stroms nicht geändert hat.

#### Kälteflusseigenschaften von Erdöl

##### Brechungsindex

###### API-Verfahren 2B5.1 {#api-verfahren-2b5.1-.unnumbered}



\[
\begin{eqnarray}
I & = & 0.02266\exp(0.0003905\times(1.8MeABP)+2.468SG-0.0005704(1.8MeABP)\times SG)\times \\
 &  & \times(1.8MeABP)^{0.0572}SG^{-0.72}
\end{eqnarray}
\]




\[
r=\left(\frac{1+2I}{1-I}\right)^{1/2}
\]


\
wobei







$r$ Brechungsindex

$SG$ relative Dichte

$MeABP$ mittlerer Siedepunkt (K)



##### Flammpunkt

###### API-Verfahren 2B7.1 {#api-verfahren-2b7.1-.unnumbered}



\[
PF=\left\{ \left[0.69\times((t_{10ASTM}-273.15)\times9/5+32)-118.2\right]-32\right\} \times5/9+273.15
\]


\
wobei







$PF$ Flammpunkt (K)

$t_{10ASTM}$ ASTM-D93-Temperatur bei 10 % Verdampfung (K)



##### Stockpunkt

###### API-Verfahren 2B8.1 {#api-verfahren-2b8.1-.unnumbered}



\[
PFL=\left[753+136(1-\exp(-0.15v_{100}))-572SG+0.0512v_{100}+0.139(1.8MeABP)\right]/1.8
\]


\
wobei







$PFL$ Stockpunkt (K)

$v_{100}$ Viskosität bei 100 °F (cSt)



##### Gefrierpunkt

###### API-Verfahren 2B11.1 {#api-verfahren-2b11.1-.unnumbered}



\[
PC=-2390.42+1826SG+122.49K-0.135\times1.8\times MeABP
\]


wobei







$PC$ Gefrierpunkt (K)

$K$ API-Charakterisierungsfaktor (API)



##### Trübungspunkt

###### API-Verfahren 2B12.1 {#api-verfahren-2b12.1-.unnumbered}



\[
PN=\left[10^{(-7.41+5.49\log(1.8MeABP)-0.712\times(1.8MeABP)^{0.315}-0.133SG)}\right]/1.8
\]


wobei







$PN$ Trübungspunkt (K)



##### Cetanindex

###### API-Verfahren 2B13.1 {#api-verfahren-2b13.1-.unnumbered}



\[
\begin{eqnarray}
IC & = & 415.26-7.673API+0.186\times(1.8MeABP-458.67)+3.503API\times \\
 &  & \times\log(1.8MeABP-458.67)-193.816\times\log(1.8MeABP-458.67)
\end{eqnarray}
\]


wobei







$IC$ Cetanindex

$API$ API-Grad des Öls



#### Destillationskurven und Eigenschaften von Erdölprodukten {#sec:distillation-curves}

Das Hilfsprogramm Destillationskurven (*Distillation Curves*) gibt die Destillationskurven jedes Stoffstroms (reale Komponenten, Pseudokomponenten oder beides) zusammen mit den Produkteigenschaften aus, die eine Prüfung gegen den Mischpool braucht: Flammpunkt, Dichten, Viskositäten, Kältefließpunkte und Cetanindex. Es ist für die Produkte von Rohöl- und Vakuumkolonnen gedacht, bei denen jeder Schnitt gegen den Pool geprüft werden muss, in den er geht (Naphtha, Jet-Kraftstoff, Diesel, Gasöl).

###### Wo es zu finden ist

In der Windows-Oberfläche öffnen Sie es über **Hilfsprogramme \> Destillationskurven** (*Utilities \> Distillation Curves*) oder hängen es über **Hilfsprogramme \> Medium hinzufügen** (*Utilities \> Add Utility*) an einen Strom an (Stoffstrom, Destillationskurven). In der plattformübergreifenden Oberfläche verwenden Sie **Hilfsprogramme \> Destillationskurven...** oder die Registerkarte Hilfsprogramme des Stromeditors. Das Fenster hat die Eingaben links und die Kurven (Diagramm und Tabelle) und die Produkteigenschaften rechts; **Daten kopieren** (*Copy data*) legt die Tabellen in die Zwischenablage.

###### Einstellungen

- **Nur die flüssige Phase verwenden** (*Liquid phase only*): berechnet die Kurven der flüssigen Phase des Stroms statt des ganzen Stroms.

- **TBP-Basis** (*TBP basis*): Flüssigvolumen (Standard), Masse oder Mol-Prozent destilliert für die TBP-Kurve. Die Kurven D86, D1160 und EFV beziehen sich immer auf das Flüssigvolumen und die Kurve D2887 auf die Masse, wie es ihre Prüfverfahren festlegen.

- **Abdestillierte Prozentsätze** (*Percents distilled*): die auszugebenden Punkte, durch Kommas getrennt, von 0 (Anfangssiedepunkt) bis 100 (Endsiedepunkt). Der Standard ist 0, 5, 10, 30, 50, 70, 90, 95 und 100.

- **Druck der D1160** (*D1160 pressure*): der Druck der D1160-Kurve (standardmäßig 10 mmHg).

- **Druck der EFV und Methode** (*EFV pressure and method*): der Druck der Gleichgewichtsverdampfungskurve und ob sie aus Flash-Berechnungen oder aus der Korrelation von Riazi-Daubert stammt.

##### TBP-Kurve aus der Stromzusammensetzung

Die Kurve der wahren Siedepunkte (TBP) wird aus den Komponenten selbst aufgebaut. Die Komponenten werden nach ihrem Normalsiedepunkt $T_{b,i}$ sortiert; jede nimmt auf der gewählten Basis ihren Anteil am Strom ein und siedet in der Mitte dieses Anteils bei ihrem Normalsiedepunkt. Auf Flüssigvolumenbasis ist der Anteil der Komponente $i$


\[
v_{i}=\frac{x_{i}M_{i}/\rho_{i}^{60}}{\sum_{k}x_{k}M_{k}/\rho_{k}^{60}}
\]


wobei $\rho_{i}^{60}$ die Standard-Flüssigkeitsdichte der Komponente bei 60°F ist (bei einer Pseudokomponente aus ihrer relativen Dichte). Mit dem kumulativen Anteil $V_{i}=\sum_{k\le i}v_{k}$ ergibt die Komponente $i$ den Punkt $\left(100\,(V_{i}-v_{i}/2),\;T_{b,i}\right)$, und die Kurve verläuft durch diese Punkte mit monotoner kubischer Interpolation (Fritsch-Carlson) und wird linear auf 0 und 100 % extrapoliert. Spuren von Komponenten, die auf dasselbe Prozent fallen, werden zu einem Punkt zusammengefasst. Eine Komponente, deren Anteil viel kleiner als der ihres Nachbarn ist, würde für sich allein das Ende der Kurve festlegen: Die Kurve würde über die Hälfte des Anteils des Nachbarn vom Punkt des Nachbarn bis zum Siedepunkt der Spur laufen, und eine schwere Komponente mit einem Stoffmengenanteil von $10^{-15}$ würde den Punkt bei 95 % um mehrere Grad verschieben. Von der Komponente mit dem größten Anteil nach außen gehend wird ein Punkt, dessen halber Anteil $h_{i}$ weniger als ein Zehntel des halben Anteils $h_{a}$ seines inneren Nachbarn beträgt, zur Temperatur $T_{ref}$ der Geraden durch die beiden Punkte innerhalb von ihm hingezogen,


\[
T_{i}=T_{ref}+\left(\frac{h_{i}}{0.1\,h_{a}}\right)^{2}\left(T_{b,i}-T_{ref}\right)
\]


sodass eine Spur die Kurve verlässt, während sie aus dem Strom verschwindet, und sich ein Kurvenpunkt, der als sekundäre Spezifikation einer Kolonne verwendet wird, gleichmäßig mit den Variablen der Kolonne ändert. Ein Strom, der aus einem Assay mit mehreren Pseudokomponenten geschnitten wurde, gibt die TBP-Kurve des Assays zurück; ein Strom mit wenigen Komponenten ergibt eine grobe Kurve.

##### ASTM D86

Die D86-Kurve ergibt sich aus der TBP-Kurve durch das API-Verfahren 3A1.1 in umgekehrter Richtung. Die Punkte bei 50 % hängen zusammen über


\[
T_{50}^{TBP}=0.87180\,\left(T_{50}^{D86}\right)^{1.0258}
\]


(Temperaturen in °F), und jedes Segment der Kurve über $\Delta T^{TBP}=A\,\left(\Delta T^{D86}\right)^{B}$, mit den Koeffizienten aus Tabelle [1](#tab:d86-tbp). Das Invertieren des Potenzgesetzes liefert die D86-Segmente. Das Verfahren endet bei 95 %: Sein letztes Segment ist 90–95 %, daher wird es auf den TBP-Punkt bei 95 % angewendet, und die D86-Kurve jenseits von 95 % wird mit der Steigung dieses Segments extrapoliert. Die EFV-Korrelation von Riazi-Daubert, die mit den D86-Punkten bis 100 % arbeitet, übernimmt den extrapolierten Endpunkt. Ein D86-Segment ist nie breiter als sein TBP-Segment: Darüber hinaus läuft das invertierte Potenzgesetz davon (einige wenige Leichtsieder in einem Seitenabzug legen den Anfangssiedepunkt der TBP weit unter ihren Punkt bei 10 %), sodass jedes D86-Segment auf das TBP-Segment begrenzt wird, aus dem es stammt.



<a id="tab:d86-tbp"></a>



| Segment (Vol.-%) |  $A$  |  $B$  |
|:-----------------|:-------:|:-------:|
| 95–90            | 0.11798 | 1.6606  |
| 90–70            | 3.0419  | 0.75497 |
| 70–50            | 2.5282  | 0.82002 |
| 50–30            | 3.0305  | 0.80076 |
| 30–10            | 4.9004  | 0.71644 |
| 10–0             | 7.4012  | 0.60244 |

Tabelle 1: Koeffizienten des API-Verfahrens 3A1.1



##### ASTM D2887 (Simulierte Destillation)

Die D2887-Kurve (Massenprozent) ergibt sich aus der TBP-Kurve durch das API-Verfahren 3A3.1 in umgekehrter Richtung: Die Punkte bei 50 % sind gleich, und jedes Segment folgt $\Delta T^{TBP}=C\,\left(\Delta T^{SD}\right)^{D}$ mit den Koeffizienten aus Tabelle [2](#tab:sd-tbp).



<a id="tab:sd-tbp"></a>



| Segment (%) |  $C$   | $D$  |
|:------------|:--------:|:------:|
| 100–95      | 0.02172  | 1.9733 |
| 95–90       | 0.97476  | 0.8723 |
| 90–70       | 0.31531  | 1.2938 |
| 70–50       | 0.19861  | 1.3975 |
| 50–30       | 0.05342  | 1.6988 |
| 30–10       | 0.011903 | 2.0253 |
| 10–5        | 0.15779  | 1.4296 |

Tabelle 2: Koeffizienten des API-Verfahrens 3A3.1



##### ASTM D1160

Die D1160-Kurve ist eine Vakuumdestillation. Die TBP-Kurve wird zuerst mit der Dampfdruckbeziehung von Maxwell-Bonnell (API-Verfahren 5A1.19) auf 10 mmHg gebracht, und die D1160-Kurve bei 10 mmHg folgt aus der Beziehung von Edmister-Okamoto aus API-Abbildung 3A2.1: Die Punkte bei 50 % sind gleich, die Segmente oberhalb von 50 % sind gleich, und die Segmente unterhalb von 50 % folgen den digitalisierten Kurven der Abbildung. Ein anderer Druck als 10 mmHg wird wieder über Maxwell-Bonnell erreicht.

##### Gleichgewichtsverdampfung (EFV)

Es werden zwei Methoden angeboten:

- **Flash:** Jeder EFV-Punkt ist die Temperatur, bei der der Dampf den gegebenen Anteil des Standard-Flüssigvolumens des Stroms enthält, beim EFV-Druck. Die Temperatur wird zwischen Blasenpunkt und Taupunkt mit dem Illinois-Verfahren gefunden, mit einer Flash-Berechnung des Stoffdatenpakets in jedem Schritt.

- **Korrelation von Riazi-Daubert:** Jeder EFV-Punkt ergibt sich aus dem D86-Punkt beim selben Prozentwert und der relativen Dichte ,


\[
T^{EFV}=a\,\left(T^{D86}\right)^{b}SG^{c}
\]


  mit Temperaturen in K und den Koeffizienten der Gleichung 3.16 von Riazi für jeden Prozentwert.

##### Produkteigenschaften

###### Relative Dichte, API-Dichte und Watson-K (*Watson K*)

Die relative Dichte ist die Masse des Stroms bezogen auf sein Standard-Flüssigvolumen bei 60°F, relativ zu Wasser. Der mittlere durchschnittliche Siedepunkt (MeABP) ist der Mittelwert der molaren und der kubischen mittleren Siedepunkte, und der Watson-Charakterisierungsfaktor ist $K_{W}=(1.8\,\mathrm{MeABP})^{1/3}/SG$.

###### Dichten und kinematische Viskositäten

Die Dichte bei 15°C ist an der Standard-Flüssigkeitsdichte der Komponenten verankert (ihrer relativen Dichte, die der Assay gemessen hat); das Stoffdatenpaket liefert nur, wie sich die Dichte mit der Temperatur ändert. Für jede Temperatur $T$ gilt


\[
\rho(T)=SG\,\rho_{w}^{60}\,\frac{\rho_{PP}(T)}{\rho_{PP}(60\,\text{\textdegree F})}
\]


Dadurch bleiben die Dichten schwerer Schnitte dort richtig, wo die Flüssigkeitsdichte einer kubischen Zustandsgleichung weit daneben liegt. Ausgegeben werden die Dichten bei 15 und 20°C und die kinematischen Viskositäten bei 40 und 100°C (die dynamische Viskosität des Stoffdatenpakets geteilt durch diese Dichte).

###### Flammpunkt

API-Verfahren 2B7.1, aus dem D86-Punkt bei 10 % (°F): geschlossener Tiegel $FP=0.69\,T_{10}^{D86}-118.2$, offener Tiegel $FP=0.68\,T_{10}^{D86}-109.6$.

###### Cetanindex

Es werden zwei Werte angegeben: der Index nach API-Verfahren 2B13.1 aus der API-Dichte und dem MeABP sowie der berechnete Cetanindex nach ASTM D4737 (Verfahren A) aus den D86-Punkten bei 10, 50 und 90 % (°C) und der Dichte bei 15°C (g/mL):


\[
\begin{eqnarray}
CCI & = & 45.2+0.0892\,T_{10N}+(0.131+0.901B)\,T_{50N}+(0.0523-0.420B)\,T_{90N}\\
 &  & +0.00049\,(T_{10N}^{2}-T_{90N}^{2})+107B+60B^{2}
\end{eqnarray}
\]


mit $T_{10N}=T_{10}-215$, $T_{50N}=T_{50}-260$, $T_{90N}=T_{90}-310$, $B=\exp(-3.5\,(\rho_{15}-0.85))-1$.

###### Weitere Eigenschaften

Der Anilinpunkt (API 2B9.1), der Rauchpunkt (API 2B10.1), der Brechungsindex, der Stockpunkt, der Trübungspunkt und der Gefrierpunkt sowie der Reid-Dampfdruck verwenden die Korrelationen des Hilfsprogramms Kälteflusseigenschaften von Erdöl (*Petroleum Cold Flow Properties*), gespeist mit der D86-Kurve und der hier berechneten relativen Dichte. Der Stockpunkt bleibt leer, wenn die kinematische Viskosität bei 100°F außerhalb des Bereichs liegt, an den die Korrelation angepasst wurde (bis etwa 1000 cSt). Der Schwefelgehalt ist der massengewichtete Schwefel der Komponenten, die ihn enthalten.

##### Verwendung der Ergebnisse

Jeder Kurvenpunkt und jede Eigenschaft eines angehängten Hilfsprogramms wird zu einer Eigenschaft seines Stroms, benannt wie in der Tabelle des Hilfsprogramms: zum Beispiel `D86 95%`, `TBP 10%`, `EFV 50%` oder `Flash Point (Closed Cup)`. Sie können aus dem Tabellenblatt gelesen, in einer Sensitivitätsstudie durchgefahren, von einer Anpassung verwendet und als sekundäre Spezifikationen der rigorosen Destillationskolonne (Abschnitt [Sekundäre Spezifikationen](23-grundoperationen.md#sec:column-secondary-specs)) eingesetzt werden. Das Hilfsprogramm rechnet immer neu, wenn sich sein Strom ändert, und seine Einstellungen werden mit der Simulation gespeichert.

##### Validierung

Die Umrechnungen geben die durchgerechneten Beispiele des API Technical Data Book wieder: Verfahren 3A1.1 (D86-Punkte bei 10/30/50/70/90 % von 350, 380, 404, 433 und 469°F ergeben eine TBP von 316.6, 372.6, 411.2, 451.2 und 496.7°F, und zurück), 3A2.1 (D1160 zu TBP bei 10 mmHg) und 3A3.1 (simulierte Destillation zu TBP); die EFV-Korrelation von Riazi-Daubert gibt Riazis Beispiel 3.2 wieder, und die Produktkorrelationen geben die Beispiele der Verfahren 2B7.1, 2B9.1, 2B10.1 und 2B13.1 wieder. Ein Strom aus Pseudokomponenten, die aus einer bekannten TBP-Kurve geschnitten wurden, gibt diese Kurve zurück.

##### Einschränkungen

- Die Kurven stammen aus den Komponenten und ihren Normalsiedepunkten: Ein Strom mit wenigen Komponenten ergibt eine grobe Kurve.

- Die Umrechnungen für D86, D1160 und D2887 sind die des API Technical Data Book, mit dessen Genauigkeit (einige °F bei glatten Kurven). Punkte außerhalb des Bereichs eines Prüfverfahrens, etwa die schweren D86-Punkte eines atmosphärischen Rückstands, sind Extrapolationen.

- Die Korrelationen der Produkteigenschaften wurden an Erdölfraktionen angepasst; für Ströme aus realen Komponenten, die weit von dieser Klasse entfernt sind, sind sie nur Richtwerte.

#### Chao-Seader-Parameter

Die Chao-Seader-Parameter, die die Modelle CS/GS benötigen, sind der modifizierte azentrische Faktor, der Löslichkeitsparameter und das molare Flüssigkeitsvolumen. Wenn er fehlt, wird der modifizierte azentrische Faktor als der normale azentrische Faktor angenommen, der entweder aus den Datenbanken gelesen oder mit den weiter vorn in diesem Dokument beschriebenen Verfahren berechnet wird. Der Löslichkeitsparameter ist gegeben durch



\[
\delta=\left(\frac{\Delta H_{v}-RT}{V_{L}}\right)^{1/2}
\]


wobei







$\Delta H_{v}$ molare Verdampfungswärme

$V_{L}$ molares Flüssigkeitsvolumen bei 20 °C



