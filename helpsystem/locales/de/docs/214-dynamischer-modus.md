# Dynamischer Modus

Jeder Abwasserblock läuft im dynamischen Modus von DWSIM. Eine stationäre Lösung löscht den dynamischen Zustand, sodass ein dynamischer Lauf von der letzten stationären Lösung ausgeht. Jeder Schritt hält den Zulauf konstant und führt einen TR-BDF2-Schritt der Länge $h$ aus: eine Trapezstufe bis $t_{n}+\gamma h$ und eine BDF2-Stufe über $t_{n}$, $t_{n}+\gamma h$ und $t_{n+1}$,


\[
\begin{align}
y_{\gamma}-\frac{\gamma h}{2}f\left(y_{\gamma}\right) & =y_{n}+\frac{\gamma h}{2}f\left(y_{n}\right),\\
y_{n+1}-\frac{1-\gamma}{2-\gamma}\,h\,f\left(y_{n+1}\right) & =\frac{y_{\gamma}-\left(1-\gamma\right)^{2}y_{n}}{\gamma\left(2-\gamma\right)},
\end{align}
\]


mit $\gamma=2-\sqrt{2}$, sodass beide Stufen denselben Faktor $\gamma h/2$ haben und sich die Newton-Matrix teilen. Das Verfahren ist zweiter Ordnung und L-stabil, und es verwendet keinen Zustand vor dem Schritt, sodass ein Zulauf, der sich bei jedem Schritt ändert, wie es ein gemessener Zulauf tut, seine Ordnung nicht verringert. Wenn Newton beim ganzen Schritt scheitert, überbrückt der Block ihn mit Teilschritten, die klein beginnen und sich verdoppeln. Der Belebtschlamm-Bioreaktor (*Activated Sludge Bioreactor*) und das Nachklärbecken (*Secondary Clarifier*) integrieren die Becken und die Klärschichten; im Klärbecken tragen zehn Schichten auch jede lösliche Fraktion mit den Hauptströmen, wie in BSM1, sodass die Löslichen des Ablaufs und des Rücklaufschlamms verzögert und gemischt werden. Die Schlammfaulung und der kinetische UASB integrieren ADM1. Das Ausgleichsbecken (*Equalization Tank*) hält ein Flüssigkeitsvolumen und die Masse jeder Komponente: Mit einem Überlauf- ausgang bleibt es voll, und mit einem gepumpten Ausgang folgt sein Füllstand dem Zufluss abzüglich des Abflusses. Das Vorklärbecken (*Primary Clarifier*), der Abwasserteich (*Stabilization Pond*), der API-Abscheider, der Chlorkontakt (*Chlorine Contact*) und der empirische UASB verzögern ihre Ausgänge um die Verweilzeit ihres Volumens,


\[
C_{n+1}=\frac{C_{n}+\left(\Delta t/\tau\right)C_{ss}}{1+\Delta t/\tau},
\]


und die übrigen Blöcke folgen bei jedem Schritt ihrem Zulauf.

