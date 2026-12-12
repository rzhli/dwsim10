# Belebtschlamm-Bioreaktor (*Activated Sludge Bioreactor*)

#### Becken und Kinetik

Der Block enthält ein bis zehn hintereinandergeschaltete, vollständig durchmischte Becken. Jedes Becken $t$ folgt


<a id="eq:ww-tank"></a>

\[
\frac{dC_{t}}{dt}=\frac{Q_{t}}{V_{t}}\left(C_{t,in}-C_{t}\right)+r\left(C_{t}\right)+K_{L}a_{t}\left(S_{O}^{*}-S_{O,t}\right)\tag{1}
\]


wobei der Transferterm nur für den Sauerstoff gilt. Ein Becken ist anoxisch, wird mit einem festgelegten $K_{L}a$ belüftet oder auf einem Sollwert für den gelösten Sauerstoff gehalten; bei einem Sollwert bestimmt der Block den Transfer, der ihn hält,


\[
K_{L}a=\frac{Q\left(S_{O}-S_{O,in}\right)+\mathrm{OUR}\,V}{V\left(S_{O}^{*}-S_{O}\right)}.
\]


Der interne Rücklauf führt Mischwasser vom letzten Becken zu einem gewählten Becken (dem ersten anoxischen Becken einer Anlage zur Nährstoffentfernung), und der Rücklaufschlamm tritt in das erste Becken ein.

Die Raten $r$ stammen aus ASM1 (Henze et al. 1987, in der Form von BSM1, mit den BSM-Parametern bei 15 C oder dem Henze-Satz bei 20 C, korrigiert mit dem BSM-Temperaturgesetz) oder aus ASM2d (Henze et al. 2000, STR 9), mit biologischer Phosphorentfernung und der Fällung von Phosphat an Metallhydroxid. Der Block baut die ASM2d-Stöchiometrie aus der Kontinuität von CSB, N, P und Ladung auf, sodass eine kalibrierte Ausbeute oder ein kalibrierter Gehalt die Bilanzen geschlossen hält, und er schreibt die anoxischen Raten der Phosphororganismen mit dem Schalter $K_{O}/(K_{O}+S_{O})$, der in einem anaeroben Becken endlich bleibt. Die Nitrifikanten können durch Phenol und Sulfid im Zulauf mit nichtkompetitiven Hemmtermen verlangsamt werden ($K_{I}$ 7 mg/L für Phenol, sodass 3 mg/L die Nitrifikation um 30 % senken, wie das CWW-BREF angibt, und 5 mg S/L für Sulfid).

#### Klärbecken

Mit dem eingebauten Klärbecken enthält der Block das Klärbecken mit zehn Schichten von Takacs et al. (1991), wie es in BSM1 verwendet wird. Die Sinkgeschwindigkeit ist


\[
v_{s}=\max\left[0,\min\left(v_{0}',\,v_{0}\left(e^{-r_{h}\left(X-X_{min}\right)}-e^{-r_{p}\left(X-X_{min}\right)}\right)\right)\right],\qquad X_{min}=f_{ns}X_{f}
\]


und die Schichten oberhalb des Zulaufs tragen den Klärfluss nur, solange die Schicht darunter weniger als den Schwellenwert $X_{t}$ enthält. Der Block glättet diesen Schalter über 2 g/m3 und das Minimum zweier Flüsse über 0.05 g/(m$^{2}$ d), was eine Schicht fern vom Schwellenwert nicht verändert und die Newton-Iterationen am Flattern hindert. Die partikulären Fraktionen des Unterlaufs und des Ablaufs behalten die Proportionen des Zulaufs, wie in BSM1. Ein ideales Klärbecken mit festgelegten löslichen, partikulären und Abfallanteilen ist die andere Möglichkeit.

#### Belüftung, Energie und Emissionen

Der Luftstrom ergibt sich aus dem übertragenen Sauerstoff, der Standard-Sauerstoffübertragungs- effizienz je Meter Einblastiefe, $\alpha$, $\beta$, dem Verschmutzungsfaktor und der Temperatur, und die Gebläseleistung aus der adiabaten Verdichtung auf die Einblastiefe plus dem Verlust des Diffusors,


\[
P=\frac{\dot m_{air}RT_{1}}{0.283\,M_{air}\,\eta}\left[\left(\frac{p_{2}}{p_{1}}\right)^{0.283}-1\right].
\]


Der Leistungsanschluss trägt die Gebläseleistung plus die BSM-Pumpenenergie. Der Block gibt außerdem die Belüftungs- und Pumpenenergien von BSM, den Ablaufqualitätsindex, das Schlammalter, das F/M-Verhältnis und die Schlammproduktion an, und er schätzt die Treibhausgase mit den Tier-1-Faktoren des IPCC 2019, die der Benutzer ersetzen kann:


\[
\dot m_{N_{2}O}=EF\cdot\frac{44}{28}\,N_{in},\qquad\dot m_{CH_{4}}=MCF\cdot B_{o}\left(\mathrm{COD}_{in}-\mathrm{COD}_{sludge}\right)
\]


mit $EF=0.016$ kg $\ce{N2O}$-N/kg N, $MCF=0.03$ für eine zentrale aerobe Anlage und $B_{o}=0.25$ kg $\ce{CH4}$/kg CSB.

#### Lösung

Der stationäre Zustand ergibt sich aus einer Pseudo-Transient-Fortsetzung: implizite Euler-Schritte mit wachsender Zeitschrittweite, jeder mit Newton und einer Jacobi-Matrix aus finiten Differenzen gelöst, und eine letzte Newton-Lösung der stationären Gleichungen. Die Schritte folgen dem Anfahren der Anlage, sodass die Lösung auf dem Zweig mit Biomasse bleibt. Wenn eine Biomasse auf dem Weg ausgewaschen wird, setzt der Block sie wieder ein, falls ein Impfwert von ihr bei der Lösung wachsen würde. Der Block behält seinen letzten Zustand in der Datei, sodass eine spätere Lösung von ihm ausgeht.

