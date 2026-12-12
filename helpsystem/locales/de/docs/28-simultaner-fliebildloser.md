# Simultaner Fließbildlöser

#### Überblick {#überblick-51}

Der sequenziell-modulare Löser konvergiert ein Fließbild Block für Block: Jede Rückführung iteriert auf ihrem eigenen Schnittstrom (mit sukzessiver Substitution, Wegstein- oder Broyden-Beschleunigung), und jede Anpassung führt ihre eigene Schleife aus, die in den sie umgebenden Rückführungsschleifen verschachtelt ist. Bei Fließbildern, in denen mehrere Rückführungen Komponenten teilen oder in denen eine Anpassung auf eine Variable innerhalb einer Rückführung wirkt, beeinflussen sich die verschachtelten Schleifen gegenseitig und können viele Durchgänge brauchen oder nicht konvergieren.

Der **Simultane Fließbildlöser** (*Simultaneous Flowsheet Solver*, Patreon Edition) konvergiert alle Rückführungen, Energierückführungen (*Energy Recycle*) und Anpassungen des Fließbilds gleichzeitig. Die Grundoperationen werden genau wie bisher mit ihren eigenen Modellen berechnet; nur die äußere Iteration ändert sich.

Die Patreon Edition hat außerdem einen **gleichungsorientierten Löser** (Abschnitt [Gleichungsorientierter Löser](#sec:equation_oriented)), der die Gleichungen der Grundoperationen selbst zusammen mit den Rückführungen und Anpassungen als ein System löst. Abschnitt [Wahl eines Lösers](#sec:choosing_solver) vergleicht die drei.

#### Auswahl der Strategie des Lösers

Die Strategie ist eine Eigenschaft des Fließbilds und wird mit ihm gespeichert:







| **Oberfläche** | **Wo** |
|:---|:---|
| Klassisch (Windows) | Schaltfläche `Solver:` in der Symbolleiste des Fließbilds, neben der Schaltfläche für die simultane Anpassung |
| Plattformübergreifend | Menü `Solver > Solver Strategy` |



###### Sequenziell-modular

Die Voreinstellung und die Strategie, mit der jede mit einer früheren Version gespeicherte Datei geöffnet wird. Rückführungen und Anpassungen werden von ihren eigenen Blöcken konvergiert.

###### Simultan

Jede stationäre Berechnung des Fließbilds wird an den simultanen Löser übergeben.

###### Auto

Der simultane Löser übernimmt das Fließbild, wenn er es bereits einmal gelöst hat (er behält die Lösung der vorherigen Berechnung, siehe unten) oder wenn eine Anpassung innerhalb einer Rückführung wirkt, wo der sequenzielle Löser seine Schleifen verschachtelt; andernfalls läuft der sequenzielle Löser.

Ohne eine Patreon-Mitgliedschaft weist das Protokoll darauf hin, und der sequenzielle Löser läuft. Dynamische Simulationen werden immer sequenziell gelöst, mit einem Durchgang pro Zeitschritt.

#### Methode

##### Unbekannte und Gleichungen

Die Unbekannten $\mathbf{x}$ sind der Zustand jedes Schnittstroms (Temperatur, Druck und der Massenstrom jeder Komponente), jeder zurückgeführte Energiestrom und jede Stellgröße einer Anpassung. Ein Schnittstrom, den DWSIM aus seinem Druck und seiner Enthalpie berechnet, nimmt anstelle der Temperatur seine Massenenthalpie auf: Eine Temperatur, die in ihn geschrieben würde, würde ignoriert, und in zwei Phasen legt sie den Zustand nicht fest. Das sind die Ströme einer einzigen Komponente und alle Ströme eines Stoffdatenpakets, das seine Gemische als ein einziges Fluid behandelt (die inkompressiblen Gemische von CoolProp, darunter eine Lithiumbromidlösung). Die Funktion $\mathbf{g}(\mathbf{x})$ ist ein sequenzieller Durchgang des Fließbilds ohne die Blöcke der Rückführungen und Anpassungen: Der Löser schreibt $\mathbf{x}$ in die Schnittströme und die Stellgrößen, die Grundoperationen werden in der üblichen Reihenfolge berechnet, und der Durchgang gibt die neu berechneten Schnittströme und die geregelten Größen zurück. Die Residuen sind


<a id="eq:simultaneous_residuals"></a>

\[
\mathbf{r}(\mathbf{x}) =
\begin{bmatrix}
\mathbf{g}_{\mathrm{tear}}(\mathbf{x}) - \mathbf{x}_{\mathrm{tear}} \\
y_{\mathrm{adjust}}(\mathbf{x}) - y_{\mathrm{target}}
\end{bmatrix} = \mathbf{0}\tag{1}
\]


und eine Rückführung oder Anpassung gilt mit den in ihrem eigenen Block gesetzten Toleranzen als konvergiert, nach denselben Regeln, die der Block anwendet.

##### Newton-Iteration

Das System wird mit einem gedämpften Newton-Verfahren gelöst,


<a id="eq:simultaneous_newton"></a>

\[
\mathbf{J}\,\Delta\mathbf{x} = -\mathbf{r}(\mathbf{x}_k), \qquad
\mathbf{x}_{k+1} = \mathbf{x}_k + \lambda\,\Delta\mathbf{x}\tag{2}
\]


mit einer Rückwärts-Liniensuche auf $\lambda$, Grenzen für die Änderung jeder Variablen in einem Schritt und nichtnegativ gehaltenen Strömen. Die erste Matrix ist die negative Einheitsmatrix für die Schnittvariablen, sodass der erste Schritt ein einfacher Schritt der sukzessiven Substitution ist, plus eine Finite-Differenzen-Spalte für jede Anpassung. Broyden-Updates formen die Matrix dann aus den Durchgängen, die die Iteration ohnehin macht. Eine vollständige Jacobi-Matrix aus finiten Differenzen wird nur aufgebaut, wenn die Liniensuche mit der aktualisierten Matrix scheitert oder wenn die Matrix singulär ist, was passiert, wenn die geregelte Variable einer Anpassung stromaufwärts ihrer Stellgröße über einen Schnittstrom hinweg liegt (die Spalten der negativen Einheitsmatrix enthalten keine Ableitung danach). Ihre Spalten werden parallel auf Kopien des Fließbilds im Speicher ausgewertet; mit einer CAPE-OPEN-Grundoperation in der Schleife werden sie nacheinander auf dem Fließbild selbst ausgewertet, weil die Komponente nur einen Aufruf nach dem anderen beantwortet und eine Kopie von ihr bei der ersten Berechnung scheitert. Wenn die Jacobi-Matrix in derselben Berechnung erneut aufgebaut werden muss, werden die Spalten, die im ersten Aufbau disjunkte Mengen von Residuen bewegen, gemeinsam gestört, ein Durchgang pro Gruppe.

##### Warmstart

Die Lösung und, falls eine aufgebaut wurde, die Jacobi-Matrix werden mit dem Fließbild gespeichert. Die nächste Berechnung, in derselben Sitzung oder nachdem die Datei erneut geöffnet wurde, startet von ihnen, und eine kleine Änderung eines Zulaufs konvergiert in der Regel in einer oder zwei Iterationen. Wenn der aktuelle Punkt nicht ausgewertet werden kann (eine Grundoperation scheitert), versucht der Löser die gespeicherte Lösung, dann Punkte auf halbem Weg und auf einem Viertel des Wegs dorthin.

##### Bestätigung

Wenn die Berechnung konvergiert, liest der Löser die Schnittströme aus dem Fließbild zurück und führt einen weiteren Durchgang aus. Ein Ergebnis, das bei diesem Durchgang nicht schließt (eine Grundoperation, die einen Zustand von einem Durchgang zum nächsten mitführt), wird von dort aus erneut gelöst und an den sequenziellen Löser übergeben, wenn es immer noch nicht schließt.

##### Wenn die Berechnung nicht konvergiert

###### Neustart

Eine Berechnung, die von der Substitutionsmatrix gestartet ist und am Rauschniveau (siehe unten) stoppt, startet erneut vom selben Punkt mit einer Jacobi-Matrix aus finiten Differenzen. Die beiden Starts nehmen verschiedene Wege, und das Rauschen einer Spalte kann einen von ihnen vor den Toleranzen stoppen lassen und den anderen nicht. Wenn der Neustart ebenfalls nicht schließt, geht das Fließbild zum ersten Ergebnis zurück.

###### Rückfall

Eine Berechnung, die nicht konvergiert, wird an den sequenziellen Löser übergeben, und das Protokoll weist darauf hin.

###### Rauschniveau

Kolonnen und andere Grundoperationen, die intern iterieren, liefern Ergebnisse mit einem kleinen Rauschen. Wenn die Liniensuche keinen Fortschritt mehr macht, nachdem eine Jacobi-Matrix aus finiten Differenzen aufgebaut wurde, und jeder Fehler innerhalb des Zehnfachen seiner Toleranz liegt, stoppt der Löser am besten Punkt, ohne das Fließbild an den sequenziellen Löser zu übergeben, und das Protokoll gibt an, um das Wievielfache die Toleranz überschritten wurde; lockern Sie die Toleranzen der Rückführungen oder Anpassungen, oder verschärfen Sie die Konvergenztoleranzen der Kolonnen. Eine Matrix, die durch Broyden-Updates aus dem Substitutionsstart geformt wurde und keinen Fortschritt mehr macht, wird zuerst durch eine Jacobi-Matrix aus finiten Differenzen ersetzt.

###### Spezifikationen ohne stationären Zustand

Wenn die Jacobi-Matrix aus finiten Differenzen fast singulär ist (Konditionszahl über $10^{8}$), legen die Spezifikationen möglicherweise keinen stationären Zustand fest oder viele (ein geschlossener Kreis, dessen Bestand nichts festlegt). Das Protokoll weist darauf hin und nennt die Variablen der Rückführungen oder Anpassungen entlang der singulären Richtung, die zu prüfen sind.

#### Meldungen

Eine konvergierte Berechnung schreibt eine Zeile ins Protokoll mit der Zahl der Newton-Iterationen, den Durchgängen im Fließbild, den aufgebauten Spalten der Jacobi-Matrix (falls vorhanden), der Angabe, ob sie mit Warmstart begann, und der benötigten Zeit. Nicht konvergierte Berechnungen geben eine Warnung mit dem Grund und dem, was zu ändern ist.

#### Leistung

Die Zahl der Durchgänge hängt davon ab, wie stark die Rückführungen einander beeinflussen. Bei engen Toleranzen (0.01 K, 0.1 Pa und $10^{-4}$ kg/s bei jeder Rückführung):







| **Fall** | **Sequenziell** | **Simultan** |
|:---|---:|---:|
| Cavett-Problem, Schnittströme halbiert und 10 K heißer | 25 Durchgänge | 11 Durchgänge |
| Biodieselherstellung (Anpassung innerhalb einer Rückführung), Zuläufe $\times$ 1.2 | nicht konvergiert | 8 Durchgänge |



Bei 59 Fließbildern aus den Beispielen und der Fallbibliothek, die wie gespeichert und erneut nach einer Änderung der Zuläufe gelöst wurden, schlossen beide Löser jede Rückführung und Anpassung und stimmten innerhalb der Toleranzen überein; die einzige Ausnahme war ein Fließbild, das fast keinen stationären Zustand hat, bei dem beide an verschiedenen Punkten innerhalb der Toleranz stoppten. Bei Fließbildern mit einer einzigen, lose gekoppelten Rückführung ist der sequenzielle Löser genauso schnell.

#### Einschränkungen

- Spec-Blöcke, die so gesetzt sind, dass sie nach dem Fließbild laufen, werden nicht in jedem Durchgang wiederholt; Spec-Blöcke, die an einem Objekt hängen, werden wiederholt.

- Rückführungen und Anpassungen, die nur für die Dynamik markiert sind, bleiben außerhalb des stationären Systems, wie im sequenziellen Löser.

- Wenn die Stellgröße einer Anpassung im stationären Zustand die geregelte Variable nicht beeinflusst, wird das System singulär, und keiner der beiden Löser schließt es.

- Eine Toleranz unterhalb des Rauschens der Grundoperationen, die intern iterieren, wird von keinem der beiden Löser erreicht.

- Bei einer CAPE-OPEN-Grundoperation (einer ChemSep-Kolonne) in einer Schleife wird die Jacobi-Matrix Spalte für Spalte aufgebaut, und eine Berechnung kann einige Male oberhalb der Toleranzen stoppen, mit der Auflösung der eigenen Konvergenz der Kolonne.

#### Auslegungsspezifikationen, Optimierung und Datenabgleich

Mit dem simultanen Löser ist das konvergierte Fließbild ein Modell, das auf Zielwerte hin gelöst, optimiert und an Anlagendaten angepasst werden kann (Patreon Edition). Die drei Aufgaben werden in einem Fenster eingerichtet, **Auslegungsspezifikationen, Optimierung und Abgleich** (*Design Specifications, Optimization and Reconciliation*), das in der klassischen Oberfläche über das Menü `Flowsheet Analysis` und in der plattformübergreifenden über das Menü `Tools` geöffnet wird. Jede Zeile seiner Tabellen wählt aus Listen ein Objekt und eine seiner Eigenschaften aus; die Zahlen werden in den Einheiten des Fließbilds eingegeben und angezeigt. Die Aufgabe wird mit den Ergebnissen ihres letzten Laufs in der Datei gespeichert.

Die folgenden Abbildungen stammen von einer Flash-Anlage: zwei Kohlenwasserstoff-Zuläufe, die gemischt, gekühlt und in Dampf und Flüssigkeit getrennt werden.

##### Auslegungsspezifikationen



<a id="fig:simultaneous_specifications"></a>
![Auslegungsspezifikationen: der Stoffmengenanteil von Methan im Dampf, der durch die Austrittstemperatur des Kühlers auf seinen Zielwert gebracht wird.](images/screens_simultaneous/editor_specifications.png)

*Abbildung 1: Auslegungsspezifikationen: der Stoffmengenanteil von Methan im Dampf, der durch die Austrittstemperatur des Kühlers auf seinen Zielwert gebracht wird.*



Eine Auslegungsspezifikation verlangt, dass eine Eigenschaft einen Zielwert erreicht; der Löser erreicht ihn, indem er die unter **Manipulated variables** aufgeführten Eigenschaften innerhalb ihrer Grenzen verändert, so viele von ihnen, wie es Spezifikationen gibt (Abbildung [1](#fig:simultaneous_specifications)). Sie leistet die Arbeit eines Anpassungsblocks ohne den Block: Jede Spezifikation fügt die Gleichung


<a id="eq:simultaneous_specification"></a>

\[
y_{\mathrm{spec}}(\mathbf{x}) - y_{\mathrm{target}} = 0\tag{3}
\]


zu den Residuen von Gleichung [1](#eq:simultaneous_residuals) hinzu, und jede Stellgröße eine Unbekannte, sodass die Spezifikationen gemeinsam erfüllt werden, und gemeinsam mit den Rückführungen, statt eine Schleife in der anderen. Sie werden den Variablen als Menge zugeordnet; eine Spezifikation ist nicht an eine Variable gebunden.

###### Zielwert und Toleranz

Der Zielwert steht in den angezeigten Einheiten. Eine leere Toleranz steht für $10^{-6}$ des Zielwerts oder von 1, wenn der Zielwert kleiner ist.

###### Wann sie erfüllt werden

Bei jeder stationären Berechnung mit der Löserstrategie Simultaneous oder Auto (Auto nimmt den simultanen Löser, sobald es aktive Spezifikationen gibt), solange **Meet the specifications on every solve of the simultaneous solver** angehakt ist. Die Zeile unter dem Kontrollkästchen sagt, ob sie erfüllt werden, und warum nicht, wenn sie es nicht werden. Eine Berechnung mit Spezifikationen, die nicht konvergiert, wird als gescheitert gemeldet: Der sequenzielle Löser kennt sie nicht, sodass das Fließbild nicht an ihn übergeben wird. Der übliche Grund ist ein Zielwert, der innerhalb der Grenzen der Variablen nicht erreichbar ist, und die Meldung nennt die Variable, die an ihrer Grenze gehalten wird. Wenn **Solve the flowsheet as one system of equations (equation-oriented)** angehakt ist, sind die Spezifikationen Gleichungen des gleichungsorientierten Lösers (Abschnitt [Gleichungsorientierter Löser](#sec:equation_oriented)).

##### Optimierung



<a id="fig:simultaneous_optimization"></a>
![Optimierung: das flüssige Produkt abzüglich der Hälfte des schweren Zulaufs, aus dem es entsteht, maximiert über den Strom des schweren Zulaufs, mit einer oberen Grenze für die Flüssigkeit.](images/screens_simultaneous/editor_optimization.png)

*Abbildung 2: Optimierung: das flüssige Produkt abzüglich der Hälfte des schweren Zulaufs, aus dem es entsteht, maximiert über den Strom des schweren Zulaufs, mit einer oberen Grenze für die Flüssigkeit.*



Die Optimierung verändert Eigenschaften von Zuläufen und Einheiten, die **Variablen** (*Variables*), innerhalb ihrer Grenzen, um eine Zielfunktion des konvergierten Fließbilds zu maximieren oder zu minimieren, mit Grenzen für andere Eigenschaften als **Randbedingungen** (*Constraints*):


<a id="eq:simultaneous_optimization"></a>

\[
\max_{\mathbf{u}}\ \mathrm{or}\ \min_{\mathbf{u}}\ f\left(\mathbf{y}(\mathbf{u})\right)
\quad \mathrm{subject\ to} \quad
\mathbf{u}_{L} \le \mathbf{u} \le \mathbf{u}_{U}, \qquad
\mathbf{c}_{L} \le \mathbf{c}(\mathbf{u}) \le \mathbf{c}_{U}\tag{4}
\]


wobei $\mathbf{y}$ und $\mathbf{c}$ Eigenschaften des Fließbilds sind, das bei $\mathbf{u}$ gelöst wird, mit geschlossenen Rückführungen und erfüllten Auslegungsspezifikationen. Gleiche Grenzen bei einer Randbedingung machen daraus eine Gleichheitsbedingung.

###### Zielfunktion

Jede Zeile der **Zielterme** (*Objective terms*) ist eine Eigenschaft. Wenn das Feld für den Ausdruck leer ist, ist die Zielfunktion die Summe der Terme mal ihrer Gewichte, wobei ein Gewicht pro angezeigter Einheit gilt. Bei einem Ausdruck geht jeder Term über seinen Namen (**Name**) ein, in den Einheiten seiner Zeile (den Einheiten, in denen die Eigenschaft beim Auswählen angezeigt wurde), und die Gewichte werden nicht verwendet: `50.0*L - 0.02*Q`, `(x - 0.95)^2`, `max(a, b)`. Der Ausdruck wird in der Sprache des Spec-Blocks geschrieben. Zwei seiner Regeln ändern eine Zahl ohne Fehlermeldung, und die Zeile unter dem Feld weist darauf hin: Ein führendes Minus bindet stärker als die Potenz, sodass `-x^2` $(-x)^2$ ist (schreiben Sie `0.0 - x^2`), und zwei ganze Zahlen werden als ganze Zahlen dividiert, sodass `1/2` gleich 0 ist (schreiben Sie `1.0/2.0`). Abbildung [2](#fig:simultaneous_optimization) maximiert `L - 0.5*F`, das flüssige Produkt abzüglich der Hälfte des schweren Zulaufs, beide in kg/h.

###### Verfahren

Sequenzielle quadratische Programmierung mit einem Vertrauensbereich. An jedem Punkt stammen der Gradient der Zielfunktion und die linearisierten Randbedingungen aus den Sensitivitäten der Grundoperationen, wo diese es erlauben, und sonst aus finiten Differenzen; ein quadratisches Modell, dessen Krümmung durch BFGS-Updates aufgebaut wird, wird mit dem Innere-Punkte-Verfahren gelöst, ohne das Fließbild zu lösen, und das Fließbild wird einmal bei dem Schritt gelöst, den es vorschlägt. Ein Schritt, der die Zielfunktion und die Randbedingungen zusammen nicht genug verbessert, wird abgelehnt, und der Vertrauensbereich schrumpft.

###### Einstellungen und Ergebnisse

**Maximale Iterationszahl** (*Maximum iterations*); **Toleranz** (*Tolerance*), die relative Änderung der Zielfunktion, unterhalb der die Optimierung stoppt; **Constraint tolerance**, die zulässige relative Verletzung; und ob die Ableitungen aus den Sensitivitäten stammen. **Ausführen** (*Run*) startet die Optimierung, und **Anhalten** (*Stop*) beendet sie vor ihrer nächsten Iteration. Die Zeile unter den Schaltflächen gibt die Iterationen, die Berechnungen des Fließbilds, die Zeit, die Zielfunktion am Ende und am Anfang und die größte Verletzung der Randbedingungen an; das Protokoll listet jeden Term, jede Variable und jede Randbedingung in den Einheiten des Fließbilds auf. Das Fließbild bleibt am besten gefundenen Punkt stehen. Eine quadratische Zielfunktion, etwa eine Abweichung von einem Zielwert, erfüllt die Toleranz nur mit ihrer Quadratwurzel für die Abweichung selbst: Verschärfen Sie die Toleranz (etwa auf $10^{-10}$), um die Abweichung auf $10^{-5}$ zu senken.

##### Datenabgleich



<a id="fig:simultaneous_reconciliation"></a>
![Datenabgleich: fünf gemessene Massenströme mit einer Standardabweichung von 1 %, wobei der Flüssigkeitsstrom 12 Standardabweichungen daneben liegt, abgeglichen durch Verändern der beiden Zulaufströme.](images/screens_simultaneous/editor_reconciliation.png)

*Abbildung 3: Datenabgleich: fünf gemessene Massenströme mit einer Standardabweichung von 1 %, wobei der Flüssigkeitsstrom 12 Standardabweichungen daneben liegt, abgeglichen durch Verändern der beiden Zulaufströme.*



Der Abgleich bringt das Fließbild so nah an Anlagenmessungen heran, wie deren Unsicherheiten es erlauben. Er verändert die **Adjusted inputs**, die Zuläufe und Parameter von Einheiten, die nicht genau bekannt sind, innerhalb ihrer Grenzen, um


<a id="eq:simultaneous_reconciliation"></a>

\[
\sum_{i} \left( \frac{m_i - y_i(\mathbf{u})}{\sigma_i} \right)^2\tag{5}
\]


zu minimieren, wobei $m_i$ ein gemessener Wert ist, $\sigma_i$ die Standardabweichung seines Messgeräts und $y_i$ dieselbe Eigenschaft des konvergierten Fließbilds. Da das Fließbild das Modell ist, gelten seine Massen- und Energiebilanzen an jedem besuchten Punkt. **Randbedingungen** (*Constraints*) begrenzen andere Eigenschaften am abgeglichenen Punkt.

###### Messungen

Das Auswählen einer Eigenschaft füllt den Messwert mit dem Wert, den das Fließbild hat, der durch den der Anlage zu ersetzen ist; die Standardabweichung in den angezeigten Einheiten muss angegeben werden. Nach einem Lauf zeigt die Tabelle den abgeglichenen Wert und das normierte Residuum jeder Messung, und die Tabelle der Eingänge ihre abgeglichenen Werte und Standardabweichungen.

###### Verfahren

**Automatisch** (*Auto*) verwendet Levenberg-Marquardt ohne Randbedingungen und die sequenzielle quadratische Programmierung nach Gauss-Newton mit ihnen; das Innere-Punkte-Verfahren kann ebenfalls gewählt werden. Die Ableitungen stammen aus den Sensitivitäten der Grundoperationen, wo diese es erlauben, und sonst aus finiten Differenzen.

###### Tests

Die Redundanz ist die Zahl der Messungen abzüglich der Zahl der veränderten Eingänge (ein Eingang, der an einer Grenze endet, zählt als fest). Bei Redundanz vergleicht der globale Test die gewichtete Quadratsumme mit dem Chi-Quadrat-Quantil beim Konfidenzniveau: Liegt sie darüber, stimmen die Messungen nicht innerhalb ihrer Standardabweichungen mit dem Modell überein. Das normierte Residuum einer Messung ist ihre Anpassung geteilt durch ihre eigene Standardabweichung; das größte Residuum über dem Normalquantil kennzeichnet die verdächtige Messung, die in der Tabelle hervorgehoben wird. In Abbildung [3](#fig:simultaneous_reconciliation) beträgt die Quadratsumme 101.6 bei einem kritischen Wert von 7.81, und der Flüssigkeitsstrom wird mit einem normierten Residuum von 10.07 gegenüber 1.96 hervorgehoben. Bei weniger Messungen kann ein grober Fehler unter Umständen nicht lokalisiert werden: Wenn nur die beiden Zuläufe, der Dampf und die Flüssigkeit gemessen werden, kommen die Flüssigkeit und der schwere Zulauf, der den größten Teil davon liefert, mit nahezu demselben Residuum heraus.

###### Ergebnisse

Die Zeile unter den Schaltflächen gibt die Iterationen, die Berechnungen des Fließbilds, das Verfahren, die Quadratsumme, die Redundanz, den globalen Test und die verdächtige Messung an; das Protokoll listet jede Messung und jeden Eingang in den Einheiten des Fließbilds auf. Das Fließbild bleibt bei den abgeglichenen Eingängen stehen.

#### Gleichungsorientierter Löser {#sec:equation_oriented}

Der gleichungsorientierte Löser (Patreon Edition) löst das gesamte Fließbild als ein Gleichungssystem. Seine Unbekannten sind die Temperatur, der Druck und der Molenstrom jeder Komponente jedes Stoffstroms; jede Grundoperation schreibt die Gleichungen, die ihre Austritte mit ihren Eintritten verknüpfen, und ein gedämpftes Newton-Verfahren löst alle zugleich, ohne einen Durchgang der Grundoperationen innerhalb der Iteration. Es wird mit **Solve the flowsheet as one system of equations (equation-oriented)** im Register **Auslegungsspezifikationen** (*Design Specifications*) des obigen Fensters eingeschaltet (Abbildung [1](#fig:simultaneous_specifications)), und die Wahl wird mit der Datei gespeichert. Von da an geht jede stationäre Berechnung mit der Löserstrategie Simultaneous oder Auto zuerst an ihn; Auto nimmt ihn, sobald das Kästchen angehakt ist.

##### Gleichungen

Jedes Residuum wird durch die Toleranz seiner Art geteilt: $10^{-3}$ K für eine Temperatur, 1 Pa für einen Druck, $10^{-7}$ des Molenstroms des Stroms für den Strom einer Komponente und $10^{-4}$ kW pro mol/s für eine Energiebilanz. Das System ist konvergiert, wenn


<a id="eq:eo_converged"></a>

\[
\max_i \frac{\left|r_i(\mathbf{x})\right|}{\varepsilon_i} \le 1\tag{6}
\]


Das Phasengleichgewicht ist ein Teilmodell: der PT-Flash des Stoffdatenpakets, mit der Enthalpie und der Entropie jeder Phase. Die Ableitungen der Phasenaufteilung, der Enthalpie und der Entropie nach Temperatur, Druck und den Molen stammen aus dem Satz über implizite Funktionen für die Gleichheit der Fugazitäten, sodass die folgenden Grundoperationen ihre Jacobi-Matrix analytisch liefern:







| **Grundoperation** | **Modi mit eigenen Gleichungen** |
|:---|:---|
| Mischer | ohne Energieeintritt: Ströme, Druck nach seiner Regel, Energiebilanz |
| Teiler | Teilungsverhältnisse oder der Molen- bzw. Massenstrom der ersten Austritte, wobei der letzte den Rest nimmt |
| Erhitzer, Kühler | Austrittstemperatur, Temperaturänderung oder die Wärmeleistung (mit dem Wirkungsgrad skaliert, wie es die Einheit tut) |
| Ventil | Druckverlust oder Austrittsdruck (isenthalp) |
| Pumpe | Druckerhöhung oder Austrittsdruck: Die Flüssigkeit nimmt das $\Delta P/(\rho_L\,\eta)$-Fache ihres Massenstroms auf |
| Verdichter | adiabatischer Pfad, mit Druckerhöhung, Austrittsdruck oder Druckverhältnis: der isentrope Enthalpieanstieg geteilt durch den Wirkungsgrad |
| Expander | adiabatischer Pfad, mit Druckverlust, Austrittsdruck oder Druckverhältnis: der Wirkungsgrad mal dem isentropen Enthalpieabfall, der isentrope Austritt durch den PS-Flash des Pakets |
| Komponententrenner (*Component Separator*) | jede Komponente mit einer Spezifikation: beide Austritte bei Temperatur und Druck des Eintritts, der spezifizierte Austritt mit dem vorgegebenen Strom oder Anteil jeder Komponente |
| Gas-Flüssigkeit-Abscheider (*Gas-Liquid Separator*) | adiabatisch oder bei einer vorgegebenen Temperatur, beim Druck seiner Eintritte, zwei Austritte |
| Wärmeübertrager (*Heat Exchanger*) | Austrittstemperatur einer Seite, Wärmelast, $U$ und $A$ mit $Q = U A F\,\Delta T_{\mathrm{lm}}$ oder der Dampfanteil eines Austritts: seine Temperatur, bei der seine Komponenten bei seinem Druck auf diesen Anteil flashen (der Blasenpunkt bei 0, der Taupunkt bei 1) |
| Umsatzreaktor (*Conversion Reactor*) | Reaktionen im Gemisch; adiabatisch mit einer Gruppe von Reaktionen, isotherm oder bei einer Austrittstemperatur |
| Gleichgewichtsreaktor (*Equilibrium Reactor*) | Reaktionen im Dampf oder in der Flüssigkeit, mit Aktivität, Fugazität, Stoffmengenanteil oder Partialdruck als Basis |
| Gibbs-Reaktor (*Gibbs Reactor*) | Reaktion im Dampf, in der Flüssigkeit oder in den Phasen, die der Flash ergibt |
| CSTR | ein Austritt; isotherm, adiabatisch oder bei einer Austrittstemperatur; kinetische und katalytische Reaktionen mit Ausdrücken für die Geschwindigkeiten |
| Destillationskolonne (*Distillation Column*), Absorber | der eigene Löser der Kolonne mit den Ableitungen der Gleichungen von Naphtali-Sandholm (siehe unten) |



Zuläufe behalten ihren Zustand, und ein Rückführungsblock setzt seinen Austritt gleich seinem Eintritt.

###### Gleichgewichts- und Gibbs-Reaktoren

Beide schreiben dieselben Gleichungen. Die gesamten Mole $\mathbf{z}$ der beiden Austritte unterscheiden sich von denen des Eintritts durch eine Kombination der Spalten einer stöchiometrischen Matrix $\mathbf{S}$, und jede Spalte ist im Gleichgewicht:


<a id="eq:eo_chemical_equilibrium"></a>

\[
\sum_i S_{ir} \ln b_i = \ln K_r\tag{7}
\]


Beim Gleichgewichtsreaktor sind die Spalten seine Reaktionen, $K_r$ ist die Konstante der Reaktion bei der Temperatur plus ihrer Annäherung, und die Basen $b_i$ sind die des Reaktors selbst, bei der Gesamtzusammensetzung genommen. Beim Gibbs-Reaktor sind die Spalten eine Basis der Reaktionen, die die Elemente der reagierenden Komponenten erlauben, $\ln K_r = -\sum_i S_{ir}\,\Delta G_{f,i}/RT$, und $b_i$ ist die Fugazität geteilt durch 1 atm in der reagierenden Phase, sodass die Gleichungen am Minimum der Gibbs-Energie gelten. Die Austritte teilen sich nach dem Flash von $\mathbf{z}$ auf, und ein adiabatischer Reaktor trägt die Reaktionswärme in seiner Energiebilanz.

###### CSTR

Die Mole des Austritts sind die des Eintritts plus das, was die Reaktionen im Reaktor beim Zustand des Austritts bilden, den stationären Zustand, dem sich die Zeitschritte des Reaktors selbst nähern; die Konzentrationen, das reagierende Volumen und die Umsatzfaktoren werden aus dem Austrittsstrom so bestimmt, wie der Reaktor sie aus seinem Inhalt bestimmt.

###### Kolonnen

Eine Destillationskolonne oder ein Absorber (ohne ratenbasierte Wirkungsgrade, sekundäre Spezifikationen, ein freies Wasserprodukt oder einen externen Löser) liefert ihre Produkte aus ihren Zuläufen mit ihrem eigenen Löser, warm gestartet von der letzten Lösung, und ihre Ableitungen aus dem Naphtali-Sandholm-Löser, der bei dieser Lösung gestartet wird: die Ableitungen der Ströme, Temperaturen und Zusammensetzungen jeder Stufe nach den Molen und Enthalpien der Zuläufe und nach den beiden Spezifikationen, durch den Satz über implizite Funktionen für die MESH-Gleichungen. Finite Differenzen würden zwei Kolonnenberechnungen pro Zulaufvariable kosten.

###### Spec-Blöcke

Ein aktiver Spec-Block ist eine Gleichung: Seine Zieleigenschaft wird zu einer Unbekannten, gleich dem Ausdruck des Blocks aus der Quelle (X) und aus dem Ziel selbst (Y) in den Einheiten des Fließbilds, zwischen den Grenzen des Blocks gehalten, wenn er beide hat.

###### Black Boxes

Eine Grundoperation in einem anderen Modus, ein Tank, eine Shortcut-Kolonne, ein PFR (dessen Integration über seine Länge seine eigene ist) oder eine Kolonne, die die obigen Ableitungen nicht abdecken (sekundäre Spezifikationen, ratenbasierte Wirkungsgrade, ein externer Löser) oder eine CAPE-OPEN-Grundoperation (ein Aufruf nach dem anderen, wie es eine ChemSep-Kolonne braucht) geht über ihre eigene Berechnung ein: Ihre Eintritte werden auf ihre Variablen gesetzt und dort geflasht, die Einheit wird berechnet, und ihre Residuen sind


<a id="eq:eo_blackbox"></a>

\[
\mathbf{r} = \mathbf{x}_{\mathrm{out}} - \mathbf{f}_{\mathrm{unit}}(\mathbf{x}_{\mathrm{in}})\tag{8}
\]


mit Ableitungen durch zentrale Differenzen von 0.1 %, einseitig dort, wo der eigene Löser der Einheit auf der anderen Seite scheitert (und keine, wo er auf beiden scheitert, wie es eine ChemSep-Kolonne bei einer Komponente tut, die in einem Zulauf fehlt). Das Konvergenzrauschen der Einheit macht diese langsamer als die Einheiten mit Gleichungen. Eine CAPE-OPEN-Einheit, deren Löser an einem Meldungsfenster stoppt, wird noch einmal berechnet; ein zweites Scheitern ist ein Fehler. Die Blöcke der Jacobi-Matrix der Black Boxes werden nur bei der ersten Iteration durch Differenzen bestimmt und mit der Formel von Broyden aus jedem folgenden Schritt aktualisiert; sie werden erneut durch Differenzen bestimmt, wenn die Liniensuche scheitert oder einen mit ihnen genommenen Schritt kürzt, oder die Iterationen stocken. Bei der ersten Iteration wird der Block einer Black Box, die trennt, ohne zu reagieren (eine Kolonne), wenn ihre Differenzen länger als zwei Sekunden dauern würden und ihre Zuläufe sechs oder mehr Komponenten führen, stattdessen abgeschätzt: Jeder Austritt behält seine Aufteilung jeder Komponente, die Temperaturen der Zuläufe und die Parameter der Einheit werden durch Differenzen bestimmt, und der Block wird entlang des Stroms jedes Zulaufs korrigiert. Das sind vier Berechnungen der Einheit pro Zulauf.

###### Energierückführungen

Die Leistung des Energiestroms, den eine Energierückführung schreibt, wird zu einer Unbekannten, die die nachgeschaltete Einheit (ein von einem Expander angetriebener Verdichter) über ihre eigene Berechnung liest, und die Gleichung der Rückführung setzt sie gleich der Leistung, die die vorgeschaltete Einheit über ihre eigene Berechnung in den Strom schreibt, den die Rückführung liest; ein Expander mit eigenen Gleichungen schreibt die Enthalpie, die sein Fluid abgibt.

###### Anpassungen und Auslegungsspezifikationen

Jede aktive Anpassung und jede aktive Auslegungsspezifikation fügt eine Unbekannte hinzu, die Eigenschaft, die sie verändert, und eine Gleichung, die geregelte Eigenschaft bei ihrem Zielwert geteilt durch die Toleranz (die eigene Toleranz der Anpassung). Die veränderte Eigenschaft ist eine Zahl, die die Gleichungen der Einheit lesen (eine Austrittstemperatur, ein Druckverlust, ein Teilungsverhältnis, der Strom eines Zulaufs) oder, bei einer Black Box, eine Eigenschaft, die vor der Berechnung in die Einheit geschrieben wird.

###### Gesättigte Ströme

Ein Strom aus einer Komponente oder aus einem Azeotrop, in zwei Phasen oder an seinem Blasen- oder Taupunkt, hat unabhängig von seiner Enthalpie seine Sättigungstemperatur, sodass seine Temperatur, sein Druck und seine Ströme seinen Zustand nicht bestimmen. Ein solcher Strom nimmt seinen Dampfanteil $\beta$ als eine weitere Unbekannte auf: jeder Strom aus einer Komponente unterhalb von 95 % ihres kritischen Drucks, in jeder Phase, weil die Lösung ihn in zwei Phasen bringen kann, und ein Gemisch, dessen Blasen- und Taupunkt innerhalb von 0.5 K voneinander liegen, mit einer Temperatur dazwischen. $\beta$ ist eine Unbekannte, und seine Temperatur wird zu einer Gleichung von ihr: die Temperatur, bei der seine Komponenten bei seinem Druck auf $\beta$ flashen (die Sättigungstemperatur der Komponente; bei einem Gemisch der PVF-Flash des Pakets). Seine Enthalpie ergibt sich aus den Phasen dieses Zustands. Ein gesättigter Zulauf hält seinen Dampfanteil anstelle seiner Temperatur, eine Rückführung setzt die beiden Dampfanteile gleich, ein gesättigter Austritt einer Black Box wird durch den Dampfanteil angepasst, den die Einheit berechnet, und eine Einheit mit eigenen Gleichungen neben einem gesättigten Strom wird als Black Box behandelt. $\beta$ ist ein erweiterter Dampfanteil: Unterhalb von 0 ist der Strom eine Flüssigkeit, 100 K pro Einheit unter ihrem Blasenpunkt, oberhalb von 1 ein Dampf, 100 K pro Einheit über seinem Taupunkt, mit der Enthalpie dieser einen Phase. Die Temperaturgleichung ist in den drei Bereichen dieselbe und über 0 und 1 hinweg stetig, sodass ein gesättigter Strom, den die Lösung aus den zwei Phasen heraus oder in sie zurück führt, keine Änderung der Formulierung braucht.

###### Der simultane Löser übernimmt

Ein Fließbild mit einem Strom eines Pakets, das jeden Strom als ein Fluid behandelt (Dampftafeln, CoolProp, Meerwasser), einer Grundoperation außerhalb der Tabelle und der Liste der Black Boxes (etwa eine Python-Skript-Einheit), zwei flüssigen Phasen in einem Flash oder einer Newton-Iteration, die nicht konvergiert (oder stockt: fünf Iterationen, die die Summe der quadrierten Residuen nicht halbieren), wird an den simultanen Löser übergeben, mit einer Meldung, die den Grund nennt. Eine Schleife ohne Ersatz dessen, was sie verliert (eine Glykolschleife, deren einzige Verluste in die Produkte gehen), hat im stationären Zustand keinen wohldefinierten Bestand, und die Newton-Schritte stocken dort.

###### Nach der Berechnung

Die Lösung wird in die Ströme geschrieben, und ein Durchgang der Grundoperationen läuft darauf, sodass jede Einheit ihre Ergebnisse hält. Das Protokoll listet das größte Residuum jeder Iteration mit seiner Gleichung auf, und die letzte Zeile gibt die Iterationen, die Gleichungen, die Flashes, die Berechnungen der Black Boxes und die Zeit an.

###### Leistung

Beim Cavett-Problem (vier Flash-Behälter bei vorgegebenen Temperaturen, drei Verdichter, ein Mischer und drei Rückführungen) schließt der Löser 360 Gleichungen in 3 Newton-Iterationen und 1.1 s, mit auf $3\times10^{-10}$ kg/s geschlossenen Rückführungen; der simultane Löser über Durchgänge braucht für dieselbe Datei 14 s. Bei Fließbildern mit ChemSep-Kolonnen (CAPE-OPEN), jeweils wie gespeichert gelöst:







| **Fließbild** | **Gleichungen** | **Sequenziell** | **Gleichungsorientiert** |
|:---|---:|---:|---:|
| Methanolsynthese (Reaktorschleife, eine Kolonne) | 253 | 119 s | 4.9 s |
| Gestapelte Kolonnen (drei Kolonnen) | 61 | 19.5 s | 13.2 s |
| Methanol und Chloroform, Druckwechsel | 26 | 2.8 s | 6.6 s |
| Erdgasaufbereitung mit Turboexpansion (drei Kolonnen) | 1576 | 5.8 s | 38 s |



Der gleichungsorientierte Löser gewinnt, wo der sequenzielle Löser viele Durchgänge um wechselwirkende Schleifen braucht, und verliert, wo er seine Zeit in den eigenen Lösern der Kolonnen innerhalb der Newton-Iterationen verbringt und der sequenzielle Löser in ein oder zwei Durchgängen schließt.

###### Einschränkungen

- Ein Umsatz, den die Edukte nicht tragen können, wird nicht so begrenzt wie vom eigenen Löser des Umsatzreaktors.

- Der letzte Durchgang berechnet die Einheiten neu, deren Druck-Enthalpie-Flashes bis zu ihrer eigenen Toleranz schließen: Eine Austrittstemperatur kann sich von der Lösung des gleichungsorientierten Lösers um einige Tausendstel Kelvin unterscheiden.

- Die eigene Iteration des Wärmeübertragers auf $U$ und $A$ stoppt, wenn sich die Last um weniger als 0.1 % bewegt; der gleichungsorientierte Löser schließt $Q = U A F\,\Delta T_{\mathrm{lm}}$, sodass sich die beiden um diesen Betrag unterscheiden.

- Der eigene Löser des Gleichgewichtsreaktors stoppt, wenn die Quadrate von $\ln(\prod b_i^{\nu_i}/K)$ sich zu $10^{-3}$ summieren, und die Minimierung des Gibbs-Reaktors innerhalb einer ähnlichen Marge; Gleichung [7](#eq:eo_chemical_equilibrium) ist auf $10^{-6}$ geschlossen, sodass sich ihre Ergebnisse darum unterscheiden.

- Eine Schleife, deren Bestand die Spezifikationen frei lassen, lässt die Newton-Schritte stocken: eine Glykolschleife ohne Ersatz oder zwei Kolonnen um eine Rückführung, die beide ihren Sumpfstrom vorgeben, sodass der Zulauf allein die Gesamtbilanz schließt.

- Einheiten mit eigenen Gleichungen neben einem Strom aus einer Komponente werden als Black Boxes behandelt, sodass Fließbilder eines reinen Fluids langsamer gelöst werden.

#### Wahl eines Lösers {#sec:choosing_solver}







|  | **Sequenziell-modular** | **Simultan** | **Gleichungsorientiert** |
|:---|:---|:---|:---|
| Unbekannte | der Schnittstrom jeder Rückführung, die Variable jeder Anpassung, eine nach der anderen | alle Schnittströme und Variablen der Anpassungen auf einmal | T, P und Ströme jedes Stroms und die Variablen der Anpassungen |
| Grundoperationen | ihre eigenen Modelle, Durchgang um Durchgang | ihre eigenen Modelle, ein Durchgang pro Auswertung | ihre Gleichungen, mit analytischen Ableitungen; die übrigen über ihre eigenen Modelle |
| Iteration | Substitution, Wegstein oder Broyden pro Rückführung; verschachtelte Schleifen der Anpassungen | gedämpftes Newton-Verfahren über Durchgänge | gedämpftes Newton-Verfahren über alle Gleichungen |
| Ableitungen | keine | finite Differenzen von Durchgängen oder die Sensitivitäten der Einheiten | analytisch (Flash durch den Satz über implizite Funktionen), Differenzen für Black Boxes |
| Rückführungen geschlossen auf | die Toleranzen der Rückführungen | die Toleranzen der Rückführungen | $10^{-7}$ des Stroms jedes Stroms |
| Am besten für | lose gekoppelte Fließbilder, eine Rückführung | wechselwirkende Rückführungen, Anpassungen innerhalb von Rückführungen, wiederholte Berechnungen | eng gekoppelte Fließbilder aus Einheiten mit Gleichungen; Auslegungsspezifikationen |
| Schwach bei | wechselwirkenden Schleifen, Anpassungen innerhalb von Rückführungen | Fließbildern mit langsamen Durchgängen (Kolonnen), da eine Jacobi-Matrix Durchgänge braucht | Fließbildern, die von Black Boxes dominiert werden (CAPE-OPEN-Kolonnen); Schleifen mit freiem Bestand |



Alle drei liefern innerhalb ihrer Toleranzen dieselbe Antwort. Jeder fällt auf den vorherigen zurück: der gleichungsorientierte Löser auf den simultanen Löser und der simultane Löser auf den sequenziellen.

