# Logikblöcke

#### Rückführung

Funktionsprinzip

Bei jeder Iteration k liest der Rückführungsblock die Eigenschaften des Eintrittsstroms (der von stromabwärts kommt) und vergleicht sie mit den Eigenschaften des Austrittsstroms (der stromaufwärts geht). Die Konvergenzfehler sind wie folgt definiert:



\[
\varepsilon_{T}^{(k)}=T_{\mathrm{in}}^{(k)}-T_{\mathrm{out}}^{(k)}
\]




\[
\varepsilon_{P}^{(k)}=P_{\mathrm{in}}^{(k)}-P_{\mathrm{out}}^{(k)}
\]




\[
\varepsilon_{W}^{(k)}=\sum_{i=1}^{N_{c}}\left|\dot{m}_{i,\mathrm{in}}^{(k)}-\dot{m}_{i,\mathrm{out}}^{(k)}\right|
\]


Dabei ist $T$ die Temperatur, $P$ der Druck, $m_{i}$ der Massenstrom der Komponente i und $N_{c}$ die Anzahl der Komponenten.

Die Konvergenz ist erreicht, wenn alle Fehler gleichzeitig unter ihren jeweiligen Toleranzen liegen:



\[
\left|\varepsilon_{T}^{(k)}\right|\leq\delta_{T}\quad\wedge\quad\left|\varepsilon_{P}^{(k)}\right|\leq\delta_{P}\quad\wedge\quad\left|\varepsilon_{W}^{(k)}\right|\leq\delta_{W}
\]


##### Glättung (nicht-veralteter Modus)

Wenn der veraltete Modus (*Legacy Mode*) deaktiviert ist, wendet der Rückführungsblock einen Glättungsfaktor alpha an, um Schwingungen zu dämpfen:



\[
T_{\mathrm{out}}^{(k+1)}=\alpha\,T_{\mathrm{in}}^{(k)}+(1-\alpha)\,T_{\mathrm{in}}^{(k-1)}
\]




\[
P_{\mathrm{out}}^{(k+1)}=\alpha\,P_{\mathrm{in}}^{(k)}+(1-\alpha)\,P_{\mathrm{in}}^{(k-1)}
\]




\[
\dot{m}_{i,\mathrm{out}}^{(k+1)}=\alpha\,\dot{m}_{i,\mathrm{in}}^{(k)}+(1-\alpha)\,\dot{m}_{i,\mathrm{out}}^{(k)}
\]


Dabei liegt alpha in (0, 1\] (Standardwert alpha = 1.0, entspricht der direkten Substitution).

##### Parameter

| **Parameter**             | **Symbol**     | **Standard** | **Einheit** |
|:--------------------------|:---------------|:-------------|:------------|
| Temperaturtoleranz        | $\delta_{T}$ | 0.1          | K           |
| Drucktoleranz             | $\delta_{P}$ | 0.1          | Pa          |
| Toleranz des Massenstroms | $\delta_{W}$ | 0.01         | kg/s        |
| Maximale Iterationszahl   | $N_{\max}$   | 50           | –           |
| Glättungsfaktor           | $\alpha$     | 1.0          | –           |

Parameter des Rückführungsblocks

| **Parameter** | **Standard** | **Beschreibung** |
|:---|:---|:---|
| Acceleration Frequency | 4 | Beschleunigung alle $n$ Iterationen anwenden |
| Beschleunigungsverzögerung | 2 | Anfangsiterationen, bevor die Beschleunigung beginnt |
| $q_{\max}$ | 0 | Obere Grenze des Wegstein-Faktors $q$ |
| $q_{\min}$ | $-20$ | Untere Grenze des Wegstein-Faktors $q$ |

Parameter der Wegstein-Beschleunigung

| **Eigenschaft**           | **Beschreibung**                                |
|:--------------------------|:------------------------------------------------|
| Temperaturfehler          | $\left|\varepsilon_{T}\right|$ bei Konvergenz |
| Druckfehler               | $\left|\varepsilon_{P}\right|$ bei Konvergenz |
| Fehler des Massenstroms   | $\left|\varepsilon_{W}\right|$ bei Konvergenz |
| Durchgeführte Iterationen | Anzahl der Iterationen bis zur Konvergenz       |

Ausgabeeigenschaften des Rückführungsblocks

#### Energierückführung

##### Überblick {#überblick-47}

Der Logikblock „Energierückführung“ (*Energy Recycle*) entspricht dem Rückführungsblock, arbeitet aber mit Energieströmen statt mit Stoffströmen. Er wird verwendet, wenn ein Energiestrom einer nachgeschalteten Einheit zu einer vorgeschalteten Einheit zurückgeführt werden muss.

##### Funktionsprinzip

Der Block vergleicht die Energieströme des Eintritts- und des Austritts-Energiestroms. Der Konvergenzfehler ist:



\[
\varepsilon_{E}^{(k)}=\dot{E}_{\mathrm{in}}^{(k)}-\dot{E}_{\mathrm{out}}^{(k-1)}
\]


Die Konvergenz ist erreicht, wenn gilt:



\[
\left|\varepsilon_{E}^{(k)}\right|\leq\delta_{E}
\]


##### Wegstein-Beschleunigung

Das Wegstein-Beschleunigungsverfahren steht zur Verfügung und wird genauso angewendet wie bei der Rückführung von Stoffströmen, nur auf die einzelne Variable des Energiestroms:



\[
s_{E}^{(k)}=\frac{\varepsilon_{E}^{(k)}-\varepsilon_{E}^{(k-1)}}{\dot{E}^{(k)}-\dot{E}^{(k-1)}}
\]




\[
q_{E}^{(k)}=\frac{s_{E}^{(k)}}{s_{E}^{(k)}-1}
\]




\[
\dot{E}_{\mathrm{out}}^{(k+1)}=\varepsilon_{E}^{(k)}\left(1-q_{E}^{(k)}\right)+\dot{E}^{(k)}\,q_{E}^{(k)}
\]


Es gelten dieselben Begrenzungen für $q_{E}$ sowie dieselben Verzögerungs- und Häufigkeitsparameter wie beim Rückführungsblock für Stoffströme.

##### Parameter

| **Parameter**           | **Symbol**     | **Standard** | **Einheit** |
|:------------------------|:---------------|:-------------|:------------|
| Energy Tolerance        | $\delta_{E}$ | 0.1          | kW          |
| Maximale Iterationszahl | $N_{\max}$   | 100          | –           |

Parameter des Energie-Rückführungsblocks

#### Anpassung

##### Überblick {#überblick-48}

Der Logikblock „Anpassung“ (*Adjust*) implementiert einen Rückkopplungsregler, der eine Variable in einem Objekt verändert, um eine geregelte Variable in einem anderen Objekt auf einen gewünschten Sollwert zu bringen. Er entspricht konzeptionell einem Einschleifenregler und kann zum Beispiel verwendet werden, um die Leistung eines Erhitzers so lange anzupassen, bis ein Strom eine Zieltemperatur erreicht.

Definitionen

Der Anpassungsblock umfasst drei Objekte:

| **Rolle** | **Beschreibung** |
|:---|:---|
| Stellgröße (MV) | Die Variable, die der Löser verändert (z. B. die Wärmeleistung) |
| Regelgröße (CV) | Die Variable, die auf den Zielwert gebracht wird (z. B. die Austrittstemperatur) |
| Reference Variable (RV) | Optional. Wenn sie referenziert wird, ist der Zielwert $\mathrm{RV}+\Delta$ |

Objektrollen des Anpassungsblocks

##### Zielsetzung

Der Löser versucht, CV = Sollwert zu erfüllen, wobei der Sollwert (*Set Point*) wie folgt definiert ist:



\[
\mathrm{Set\;Point}=\begin{cases}
V_{\mathrm{adj}} & \text{if no reference object is used}\\
\mathrm{RV}+V_{\mathrm{adj}} & \text{if a reference object is used}
\end{cases}
\]


und $V_{a}dj$ ist der vom Benutzer vorgegebene Anpassungswert.

Parameter

| **Parameter** | **Standard** | **Beschreibung** |
|:---|:---|:---|
| Adjust Value ($V_{\mathrm{adj}}$) | 1.0 | Zielwert oder Abstand zum Referenzwert |
| Schrittweite | 0.1 | Störungsschritt für numerische Ableitungen |
| Tolerance | 0.0001 | Konvergenztoleranz für $\left|\mathrm{CV}-\mathrm{Set\;Point}\right|$ |
| Maximale Iterationszahl | 10 | Maximale Iterationen des Lösers |
| Minimalwert | – | Optionale untere Grenze der Stellgröße |
| Maximalwert | – | Optionale obere Grenze der Stellgröße |

Parameter des Anpassungsblocks

##### Modus „Gleichzeitige Anpassung“

Wenn dieser Modus aktiviert ist, werden mehrere Anpassungsblöcke gleichzeitig als Gleichungssystem gelöst, statt nacheinander. Das wird empfohlen, wenn die Stellgrößen verschiedener Anpassungsblöcke einander beeinflussen (z. B. zwei Regler, die auf dieselbe Grundoperation wirken).

#### Spezifikation (Spec)

##### Überblick {#überblick-49}

Der Logikblock „Spezifikation“ (Spec) stellt mit einem benutzerdefinierten mathematischen Ausdruck eine algebraische Beziehung zwischen einer Quellvariablen und einer Zielvariablen her. Anders als der Anpassungsblock (der iteriert) berechnet der Spec-Block den Wert der Zielvariablen direkt aus dem Ausdruck und weist ihn zu. Ein Objekt kann die Quelle oder das Ziel mehrerer Spec-Blöcke sein, zum Beispiel ein Energiestrom, der sowohl eine Schätzung der Elektrizität als auch eine der zurückgewonnenen Wärme speist; jeder Block läuft an seinem eigenen Berechnungspunkt.

##### Auswertung des Ausdrucks

Der Benutzer definiert einen Ausdruck f(X, Y), wobei X der aktuelle Wert der Quellvariablen (nur lesbar) und Y der aktuelle Wert der Zielvariablen (vor der Zuweisung) ist. Die Zielvariable wird dann gesetzt auf:



\[
Y_{\mathrm{new}}=f(X,Y)
\]


Der Ausdruck unterstützt alle üblichen mathematischen Funktionen aus System.Math, darunter Abs, Sqrt, Log, Log10, Exp, Sin, Cos, Tan, Pow, Min und Max.

##### Beispielausdrücke {#beispielausdrücke}

| **Ausdruck** | **Bedeutung** |
|:---|:---|
| `X` | Das Ziel entspricht direkt der Quelle |
| `X ``*`` 1.05` | Das Ziel liegt 5% über der Quelle |
| `X + 10` | Das Ziel ist die Quelle plus 10 (in Anzeigeeinheiten) |
| `Sqrt(X ``*`` Y)` | Das Ziel ist das geometrische Mittel aus der Quelle und dem vorherigen Ziel |
| `Max(X, 300)` | Das Ziel beträgt mindestens 300 |

Beispiele für Spec-Ausdrücke

##### Begrenzung von Werten

Optional können eine untere und eine obere Grenze angegeben werden. Wenn die Grenzen aktiv sind, wird der zugewiesene Wert begrenzt:



\[
Y_{\mathrm{new}}=\begin{cases}
Y_{\min} & \text{if }f(X,Y)<Y_{\min}\\
Y_{\max} & \text{if }f(X,Y)>Y_{\max}\\
f(X,Y) & \text{otherwise}
\end{cases}
\]


##### Parameter

| **Parameter** | **Beschreibung** |
|:---|:---|
| Quellobjekt / Eigenschaft | Das Objekt und die Eigenschaft, die als $X$ gelesen werden |
| Zielobjekt / Eigenschaft | Das Objekt und die Eigenschaft, die als $Y$ geschrieben werden |
| Ausdruck | Mathematischer Ausdruck $f(X,Y)$ |
| Minimalwert ($Y_{\min}$) | Optionale untere Grenze des Ziels |
| Maximalwert ($Y_{\max}$) | Optionale obere Grenze des Ziels |

Parameter des Spec-Blocks

#### Informationsträger

##### Überblick {#überblick-50}

Der Logikblock „Informationsträger“ (*Information Carrier*) überträgt den Wert einer Eigenschaft von einem Quellobjekt auf bis zu drei Zielobjekte. Er dient dazu, Informationen im Fließbild weiterzugeben, ohne dass eine physische Stromverbindung nötig ist, und ermöglicht so nicht standardmäßige Datenflüsse zwischen Grundoperationen.

##### Konfiguration

| **Parameter** | **Beschreibung** |
|:---|:---|
| Quellobjekt / Eigenschaft | Das Objekt und die Eigenschaft, die gelesen werden |
| Zielobjekt 1 / Eigenschaft | Erstes Ziel: das Objekt und die Eigenschaft, die geschrieben werden |
| Zielobjekt 2 / Eigenschaft | Zweites Ziel (optional) |
| Zielobjekt 3 / Eigenschaft | Drittes Ziel (optional) |

Konfiguration des Informationsträger-Blocks

##### Verhalten

Der Informationsträger liest die angegebene Eigenschaft des Quellobjekts und schreibt sie direkt in die entsprechende Eigenschaft jedes konfigurierten Zielobjekts. Dabei wird keine mathematische Transformation angewendet. Dieser Block unterstützt sowohl die stationäre als auch die dynamische Simulation.

##### Zusammenfassung

| **Block** | **Stromtyp** | **Zweck** | **Dynamische Unterstützung** |
|:---|:---|:---|:---|
| Rückführung | Stoff | Konvergenz von Stoffrückführungen | Ja |
| Energierückführung | Energie | Konvergenz von Energierückführungen | Ja |
| Anpassung | – | Rückkopplungsregelung (MV $\to$ CV) | Nein |
| Spec | – | Algebraische Variablenzuweisung | Ja |
| Informationsträger | – | Weitergabe einer Eigenschaft an mehrere Ziele | Ja |

Zusammenfassung der Logikblöcke von DWSIM

