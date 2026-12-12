# Fließbildblöcke der dynamischen Simulation

#### Analoganzeige

Zeigt im Fließbild eine Analoganzeige (*Analog Gauge*) an. Die Anzeige ist einer Eigenschaft eines Objekts im Fließbild zugeordnet.

#### Digitalanzeige

Zeigt im Fließbild eine Digitalanzeige (*Digital Gauge*) an. Die Anzeige ist einer Eigenschaft eines Objekts im Fließbild zugeordnet.

#### Füllstandanzeige

Zeigt im Fließbild eine Füllstandanzeige (*Level Gauge*) an. Die Anzeige ist einer Eigenschaft eines Objekts im Fließbild zugeordnet.

#### PID-Regler

Einleitender Text aus Wikipedia: <https://en.wikipedia.org/wiki/PID_controller>

##### Einführung

Ein Proportional-Integral-Differential-Regler (PID-Regler oder Dreiterm-Regler) ist ein Regelkreismechanismus mit Rückkopplung, der in industriellen Regelsystemen und in vielen anderen Anwendungen, die eine kontinuierlich modulierte Regelung erfordern, weit verbreitet ist. Ein PID-Regler berechnet fortlaufend einen Regelfehler ${\displaystyle e(t)}$ als Differenz zwischen einem gewünschten Sollwert (SP) und einer gemessenen Prozessgröße (PV) und wendet eine Korrektur an, die auf einem proportionalen, einem integralen und einem differentialen Anteil beruht (bezeichnet mit P, I bzw. D); daher der Name.

Praktisch gesehen wendet er automatisch eine genaue und schnell reagierende Korrektur auf eine Stellfunktion an. Ein alltägliches Beispiel ist der Tempomat eines Autos: Wenn bei einer Steigung nur eine konstante Motorleistung aufgebracht würde, würde die Geschwindigkeit sinken. Der PID-Algorithmus des Reglers bringt die gemessene Geschwindigkeit mit minimaler Verzögerung und minimalem Überschwingen wieder auf die gewünschte Geschwindigkeit zurück, indem er die Leistungsabgabe des Motors erhöht.

##### Grundlegende Funktionsweise

Das besondere Merkmal des PID-Reglers ist, dass er die drei Anteile proportional, integral und differential auf den Reglerausgang wirken lassen kann, um eine genaue und optimale Regelung zu erreichen. Das Blockschaltbild in ([1](#fig:dyn1-1)) zeigt, wie diese Anteile erzeugt und angewendet werden. Es zeigt einen PID-Regler, der fortlaufend einen Regelfehler $e(t)$ als Differenz zwischen einem gewünschten Sollwert $\textrm{SP}=r(t)$ und einer gemessenen Prozessgröße $\textrm{PV}=y(t)$ berechnet und eine Korrektur anwendet, die auf dem proportionalen, dem integralen und dem differentialen Anteil beruht. Der Regler versucht, den Fehler im Zeitverlauf zu minimieren, indem er eine Stellgröße $u(t)$ , etwa die Öffnung eines Regelventils, auf einen neuen Wert einstellt, der sich aus einer gewichteten Summe der Regelanteile ergibt.



<a id="fig:dyn1-1"></a>
![<span id="fig:dyn1-1" data-label="fig:dyn1-1"></span>Blockschaltbild eines PID-Reglers in einem Regelkreis mit Rückkopplung. r(t) ist der gewünschte Prozesswert bzw. Sollwert (SP), und y(t) ist der gemessene Prozesswert (PV). (Quelle: Wikipedia)](images/screens60/PID_en.png)

*Abbildung 1: <span id="fig:dyn1-1" data-label="fig:dyn1-1"></span>Blockschaltbild eines PID-Reglers in einem Regelkreis mit Rückkopplung. r(t) ist der gewünschte Prozesswert bzw. Sollwert (SP), und y(t) ist der gemessene Prozesswert (PV). (Quelle: Wikipedia)*



In diesem Modell gilt:

- Der Anteil **P** ist proportional zum aktuellen Wert des Fehlers PV − SP $e(t)$ . Wenn der Fehler beispielsweise groß und positiv ist, ist auch der Reglerausgang entsprechend groß und positiv, unter Berücksichtigung des Verstärkungsfaktors „K“. Die alleinige Verwendung der proportionalen Regelung führt zu einem Fehler zwischen dem Sollwert und dem tatsächlichen Prozesswert, weil ein Fehler nötig ist, um die proportionale Antwort zu erzeugen. Wenn es keinen Fehler gibt, gibt es auch keine korrigierende Antwort.

- Der Anteil **I** berücksichtigt vergangene Werte des Fehlers PV − SP und integriert sie über die Zeit, um den I-Anteil zu erzeugen. Wenn nach der Anwendung der proportionalen Regelung beispielsweise noch ein Restfehler PV − SP besteht, versucht der integrale Anteil, den Restfehler zu beseitigen, indem er einen Regeleffekt hinzufügt, der auf dem historischen kumulierten Wert des Fehlers beruht. Wenn der Fehler beseitigt ist, wächst der integrale Anteil nicht weiter. Dadurch nimmt der proportionale Effekt ab, wenn der Fehler kleiner wird, was aber durch den wachsenden integralen Effekt ausgeglichen wird.

- Der Anteil **D** ist eine bestmögliche Schätzung des künftigen Verlaufs des Fehlers PV − SP auf Grundlage seiner aktuellen Änderungsrate. Er wird manchmal „vorausschauende Regelung“ genannt, weil er versucht, die Wirkung des Fehlers SP − PV zu verringern, indem er einen Regeleinfluss ausübt, der aus der Änderungsrate des Fehlers erzeugt wird. Je schneller die Änderung ist, desto größer ist die regelnde oder dämpfende Wirkung.







Abstimmung Das Gleichgewicht dieser Effekte wird durch die Abstimmung des Regelkreises erreicht, um die optimale Regelfunktion zu erhalten. Die Abstimmungskonstanten sind als „K“ dargestellt und müssen für jede Regelungsanwendung bestimmt werden, weil sie von den Antworteigenschaften des gesamten Regelkreises außerhalb des Reglers abhängen. Diese hängen vom Verhalten des Messfühlers, des Stellglieds (etwa eines Regelventils), von eventuellen Verzögerungen des Stellsignals und vom Prozess selbst ab. Näherungswerte der Konstanten lassen sich normalerweise zunächst eingeben, wenn man die Art der Anwendung kennt, aber üblicherweise werden sie verfeinert oder abgestimmt, indem man den Prozess in der Praxis „anstößt“, das heißt eine Sollwertänderung vornimmt und die Systemantwort beobachtet.

Wirkungsrichtung des Reglers Das mathematische Modell und der praktische Regelkreis oben verwenden für alle Anteile eine „direkte“ Wirkungsrichtung, das heißt, ein wachsender positiver Fehler führt zu einem wachsenden positiven Reglerausgang, damit die Summe der Anteile die Korrektur anwendet. Der Ausgang heißt aber „invers“ wirkend, wenn eine negative Korrektur angewendet werden muss. Das ist zum Beispiel der Fall, wenn das Ventil im Durchflussregelkreis bei einem Reglerausgang von 0–100 % zu 100–0 % geöffnet ist, sodass die Wirkungsrichtung des Reglers umgekehrt werden muss. Manche Regelkonzepte und Stellglieder erfordern diese inverse Wirkung. Ein Beispiel ist ein Ventil für Kühlwasser, dessen sichere Stellung bei Signalverlust die vollständige Öffnung ist; deshalb muss ein Reglerausgang von 0 % eine Ventilöffnung von 100 % bewirken.

Wind-up des Integralanteils Das Integral-Wind-up, auch Integrator-Wind-up oder Reset-Wind-up genannt, bezeichnet die Situation in einem PID-Rückkopplungsregler, in der eine große Sollwertänderung auftritt (etwa eine positive) und der Integralanteil während des Anstiegs einen erheblichen Fehler aufsummiert (Wind-up). Dadurch schwingt die Regelgröße über und steigt weiter, während dieser aufsummierte Fehler abgebaut wird (durch Fehler in der Gegenrichtung ausgeglichen). Das eigentliche Problem ist das übermäßige Überschwingen. Dieses Problem lässt sich beheben, indem man verhindert, dass der Integralanteil über oder unter vorgegebene Grenzen anwächst (Anti-Windup-Schutz).



##### Mathematische Form

Die gesamte Regelfunktion


\[
{\displaystyle u(t)=K_{\text{p}}e(t)+K_{\text{i}}\int_{0}^{t}e(t')\,dt'+K_{\text{d}}{\frac{de(t)}{dt}},}
\]


wobei ${\displaystyle K_{\text{p}}}$ , ${\displaystyle K_{\text{i}}}$ und ${\displaystyle K_{\text{d}}}$ , alle nicht negativ, die Koeffizienten des proportionalen, des integralen bzw. des differentialen Anteils bezeichnen (manchmal mit P, I und D bezeichnet).

##### Gezielte Verwendung der Regelanteile

Obwohl ein PID-Regler drei Regelanteile hat, benötigen manche Anwendungen nur einen oder zwei Anteile, um eine geeignete Regelung zu erreichen. Dazu setzt man die nicht benötigten Parameter auf null, und der Regler heißt dann PI-, PD-, P- oder I-Regler, je nachdem, welche der anderen Regelwirkungen fehlen. PI-Regler sind in Anwendungen recht verbreitet, in denen die differentiale Wirkung empfindlich auf Messrauschen reagieren würde, während der Integralanteil oft nötig ist, damit das System seinen Zielwert erreicht.

##### Überblick über Abstimmungsverfahren

Es gibt mehrere Verfahren, einen PID-Regelkreis abzustimmen. Die wirksamsten Verfahren beruhen in der Regel darauf, zunächst eine Form von Prozessmodell zu entwickeln und dann P, I und D anhand der Parameter des dynamischen Modells zu wählen. Manuelle Abstimmungsverfahren können relativ zeitaufwendig sein, besonders bei Systemen mit langen Regelkreiszeiten.

Die Wahl des Verfahrens hängt weitgehend davon ab, ob der Regelkreis zur Abstimmung außer Betrieb genommen werden kann, und von der Ansprechzeit des Systems. Wenn das System außer Betrieb genommen werden kann, besteht das beste Abstimmungsverfahren oft darin, das System mit einer Sprungänderung am Eingang zu beaufschlagen, den Ausgang als Funktion der Zeit zu messen und diese Antwort zu verwenden, um die Reglerparameter zu bestimmen.

###### Manuelle Abstimmung

Wenn das System in Betrieb bleiben muss, besteht ein Abstimmungsverfahren darin, zuerst die Werte $K_{i}$ und $K_{d}$ auf null zu setzen. Erhöhen Sie $K_{p}$ , bis der Ausgang des Regelkreises schwingt, und setzen Sie dann $K_{p}$ auf etwa die Hälfte dieses Werts, um eine Antwort vom Typ „Viertel-Amplituden-Abklingen“ zu erhalten. Erhöhen Sie anschließend $K_{i}$ , bis jede bleibende Abweichung in ausreichender Zeit für den Prozess korrigiert wird. Ein zu großes $K_{i}$ führt jedoch zu Instabilität. Erhöhen Sie schließlich bei Bedarf $K_{d}$ , bis der Regelkreis nach einer Laststörung akzeptabel schnell seinen Sollwert erreicht. Ein zu großes $K_{d}$ führt jedoch zu einer übermäßigen Antwort und zu Überschwingen. Eine schnelle PID-Abstimmung schwingt in der Regel leicht über, um den Sollwert schneller zu erreichen; manche Systeme können jedoch kein Überschwingen zulassen, und dann ist ein überdämpfter geschlossener Regelkreis erforderlich, der eine Einstellung von $K_{p}$ verlangt, die deutlich unter der Hälfte der Einstellung von $K_{p}$ liegt, die die Schwingung verursacht hat.




![Zusammenfassung der manuellen PID-Abstimmung.](images/screens60/table2_pid.png)

*Zusammenfassung der manuellen PID-Abstimmung.*



###### Verfahren nach Ziegler und Nichols

Ein weiteres heuristisches Abstimmungsverfahren ist als Verfahren nach Ziegler und Nichols bekannt, das John G. Ziegler und Nathaniel B. Nichols in den 1940er Jahren eingeführt haben. Wie beim obigen Verfahren werden zunächst die Verstärkungen $K_{i}$ und $K_{d}$ auf null gesetzt. Die proportionale Verstärkung wird erhöht, bis sie die kritische Verstärkung $K_{u}$ erreicht, bei der der Ausgang des Regelkreises dauerhaft zu schwingen beginnt. $K_{u}$ und die Schwingungsdauer $T_{u}$ werden verwendet, um die Verstärkungen wie folgt einzustellen:




![Abstimmung nach Ziegler und Nichols.](images/screens60/table1_pid.png)

*Abstimmung nach Ziegler und Nichols.*



Diese Verstärkungen gelten für die ideale, parallele Form des PID-Reglers. Bei der Anwendung auf die Standardform des PID-Reglers hängen nur die Zeitparameter ${\displaystyle T_{i}}$ und $T_{d}$ des Integral- und des Differentialanteils von der Schwingungsdauer $T_{u}$ ab.

##### Umsetzung in DWSIM

Mit dem Modell „PID-Regler“ (*PID Controller*) in DWSIM können Sie $K_{p}$ , $K_{i}$ und $K_{d}$ konfigurieren, die Wirkungsrichtung (direkt oder invers) festlegen, den Wert des Anti-Windup-Schutzes (*Integral Wind-Up Guard*) setzen und den Regler aktivieren oder deaktivieren. Im Modus „Bedienfeld“ (*Control Panel*) (Echtzeit) zeigt ein Klick auf das Symbol des PID-Reglers ein kleines Panel an, in dem Sie ihn aktivieren oder deaktivieren, den Betriebsmodus AUTO oder MANUAL wählen und die Werte von SP und/oder MV ändern können.

###### PID-Formen

DWSIM unterstützt zwei Formen des PID-Reglers. Die **Parallel**-Form (Standard) berechnet die drei Anteile unabhängig voneinander:



\[
u=K_{p}\,e+K_{i}\int e\,dt+K_{d}\,\frac{de}{dt}+\mathrm{offset}
\]


Die **ISA/Standard**-Form drückt den Regler durch die proportionale Verstärkung $K_{p}$ , die Integralzeit $T_{i}=K_{p}/K_{i}$ und die Differentialzeit $T_{d}=K_{d}/K_{p}$ aus:



\[
u=K_{p}\left(\beta\,e+\frac{1}{T_{i}}\int e\,dt+T_{d}\,\frac{de}{dt}\right)+\mathrm{offset}
\]


wobei $\beta$ die Sollwertgewichtung für den proportionalen Anteil ist (siehe unten).

###### Verbesserungen am Differentialanteil

Zwei Optionen verringern die Rauschempfindlichkeit und den Differentialstoß (Derivative Kick) im Differentialanteil:

- **Derivative Filter Coefficient** ( $\alpha$ , Bereich 0 bis 1): wendet ein exponentielles Filter erster Ordnung auf die rohe Ableitung an. $D_{\mathrm{filt}}=\alpha\,D_{\mathrm{filt}}+(1-\alpha)\,D_{\mathrm{raw}}$ . Der Wert 0 deaktiviert das Filter (Standard).

- **Derivative on PV**: Wenn diese Option aktiviert ist, wird der Differentialanteil aus der Änderung der Prozessgröße statt aus der Änderung des Fehlersignals berechnet. Dadurch entfällt der Differentialstoß, wenn sich der Sollwert abrupt ändert.

###### Sollwertgewichtung

Zwei Gewichtungsfaktoren erlauben es dem Regler, auf Sollwertänderungen anders zu antworten als auf Laststörungen:

- **Setpoint Weight P** ( $\beta$ , Standard 1.0): skaliert den Sollwertbeitrag im proportionalen Anteil. Wenn Sie $\beta$ unter 1.0 verringern, wird die anfängliche Antwort auf Sollwertänderungen abgeschwächt. Das verringert das Überschwingen, während die Störungsunterdrückung voll erhalten bleibt.

- **Setpoint Weight D** ( $\gamma$ , Standard 1.0): skaliert den Sollwertbeitrag im differentialen Anteil und bietet zusätzliche Kontrolle über die transiente Antwort.

###### Stoßfreie Umschaltung

Wenn der Regler vom Handbetrieb (Manual) in den Automatikbetrieb (Auto) wechselt, wird der Integralanteil automatisch so neu berechnet, dass der Reglerausgang im Moment der Umschaltung dem aktuellen Wert des Handausgangs entspricht. Das verhindert abrupte Sprünge des Ausgangs bei Moduswechseln.

###### Ausgangsgrenzen

Der Reglerausgang kann zwischen konfigurierbaren Mindest- und Höchstwerten begrenzt werden. Außerdem begrenzt der Anti-Windup-Schutz den aufsummierten Integralanteil, um übermäßiges Überschwingen nach großen Sollwertänderungen oder anhaltenden Fehlern zu verhindern.

###### Kaskadenregelung

DWSIM unterstützt die Kaskadenregelung, indem zwei PID-Regler miteinander verknüpft werden. Setzen Sie die Eigenschaft **Kaskaden-Master-ID** (*Cascade Master ID*) des inneren (Slave-)Reglers auf den Namen des äußeren (Master-)Reglers. Der Ausgang des Master-Reglers wird dann in jedem Zeitschritt zum Sollwert des Slave-Reglers. Verwenden Sie die Eigenschaft **Ausführungsreihenfolge** (*Execution Order*), damit der Master-Regler vor dem Slave ausgeführt wird.

###### Vorsteuerung (Feedforward)

Zu jedem PID-Regler kann ein Vorsteuerungspfad hinzugefügt werden, um die Störungsunterdrückung zu verbessern. Konfigurieren Sie dazu die folgenden Eigenschaften:

- **Störgröße** (*Disturbance Variable*): die gemessene Störung (Simulationsobjekt und Eigenschaft).

- **Feedforward-Verstärkung** (*Feedforward Gain*): die statische Verstärkung, die die Änderung der Störung mit der erforderlichen Korrektur des Ausgangs verknüpft.

- **Feedforward Lag Time**: wendet ein Verzögerungsfilter erster Ordnung auf die Messung der Störung an, um die Vorsteuerung zu glätten.

Der Ausgang der Vorsteuerung wird zum PID-Ausgang addiert, bevor die Ausgangsbegrenzung angewendet wird.




![Parameter des PID-Reglers.](images/screens60/pid_props.png)

*Parameter des PID-Reglers.*






![PID-Editor im Modus „Bedienfeld“ (Echtzeit).](images/screens60/pid_cp.png)

*PID-Editor im Modus „Bedienfeld“ (Echtzeit).*



#### MPC-Regler

##### Einführung

Die modellprädiktive Regelung (Model Predictive Control, MPC) ist eine fortgeschrittene Regelungsstrategie, die ein dynamisches Modell des Prozesses verwendet, um das künftige Verhalten vorherzusagen und die Stellbewegungen über einen endlichen Zeithorizont zu optimieren. Anders als PID-Regler mit einem einzelnen Regelkreis kann MPC Systeme mit mehreren Eingängen und mehreren Ausgängen (MIMO) behandeln, bei denen Beschränkungen für Eingänge und Ausgänge gleichzeitig gelten.

DWSIM implementiert den Algorithmus Dynamic Matrix Control (DMC), eine der am weitesten verbreiteten MPC-Formulierungen in der Prozessindustrie. Der Regler verwendet Sprungantwortmodelle, um Änderungen der Stellgrößen (MVs) mit ihren Auswirkungen auf die Regelgrößen (CVs) zu verknüpfen. Gemessene Störungen (DVs) mit eigenen Modellen fügen eine Vorsteuerung hinzu.

##### Konfigurationsparameter

Der MPC-Regler hat die folgenden wichtigen Abstimmungsparameter:

- **Prädiktionshorizont** (*Prediction Horizon*) ( $P$ ): die Anzahl künftiger Zeitschritte, über die der Regler den Prozessausgang vorhersagt. Ein längerer Horizont erfasst mehr von der Prozessdynamik, erhöht aber den Rechenaufwand. Standard: 30.

- **Stellhorizont** (*Control Horizon*) ( $M$ ): die Anzahl künftiger Stellbewegungen, die der Optimierer berechnet. Nach $M$ Schritten wird die Stellbewegung für den Rest des Prädiktionshorizonts konstant gehalten. Standard: 5.

- **Abtastzeit** (*Sample Time*): das Zeitintervall in Sekunden zwischen aufeinanderfolgenden Stelleingriffen. In einem dynamischen Lauf greift der Regler zu ganzzahligen Vielfachen des Regelintervalls des Integrators ein (der Integrationsschritt mal die Rate der Regelberechnung): Die Abtastzeit wird auf das nächste Vielfache gerundet, und wenn die Abtastzeit kürzer als ein Intervall ist, greift der Regler in jedem Intervall ein. Die Koeffizienten der Sprungantwort werden für das tatsächlich verwendete Intervall erzeugt. Standard: 1.0 s.

- **Gewicht der Stellbewegungsunterdrückung** (*Move Suppression Weight*) ( $\lambda$ ): bestraft große Stellbewegungen, um glattere MV-Verläufe zu erzeugen. Höhere Werte ergeben eine vorsichtigere, langsamere Regelung. Das Gewicht bezieht sich auf die mittlere Diagonale von $A^{T}QA$ für jede MV, sodass es keine Einheit hat und seine Bedeutung unabhängig von der Größe der Prozessverstärkung behält. Werte zwischen 0.1 und 1 passen für die meisten Regelkreise; $\lambda=0$ ergibt die schnellste Antwort und ist für integrierende Prozesse zu aggressiv. Standard: 0.1.

- **Gemessene Störgrößen verwenden** (*Use Measured Disturbances*): schaltet die Vorsteuerung aus den Störungsmodellen ein oder aus. Wenn sie ausgeschaltet ist, liest und speichert der Regler die Störungen trotzdem. Standard: ein.

Der Prädiktionshorizont mal die Abtastzeit sollte den größten Teil der Prozessantwort abdecken (Totzeit plus drei bis vier Zeitkonstanten). Ein Stellhorizont von 1 ergibt eine glatte, langsamere Antwort; 3 bis 5 Stellbewegungen ergeben eine schnellere.

##### Regelgrößen und Stellgrößen

Jede Regelgröße (CV) ist mit einer Eigenschaft eines Simulationsobjekts verknüpft und kann mit Folgendem konfiguriert werden:

- **Min/Max Value**: der gewünschte Betriebsbereich der CV. Der Regler steuert die CV auf die Mitte dieses Bereichs zu.

- **Gewichtung** (*Weight*): die relative Bedeutung dieser CV im Regelziel. CVs mit höherer Gewichtung werden bevorzugt, wenn der Regler Kompromisse eingehen muss.

Jede Stellgröße (MV) ist ebenfalls mit einer Eigenschaft eines Simulationsobjekts verknüpft und kann mit Mindest- und Höchstgrenzen konfiguriert werden, die den physikalischen Bereich der MV einschränken.

##### Sprungantwortmodelle

Der MPC-Regler benötigt für jedes CV-MV-Paar ein Sprungantwortmodell, das beschreibt, wie sich eine Einheitssprungänderung der MV im Zeitverlauf auf die CV auswirkt. Jedes Modell wird durch eine Übertragungsfunktion erster Ordnung mit Totzeit (FOPDT) definiert:



\[
G(s)=\frac{K}{\tau\,s+1}\,e^{-\theta\,s}
\]


wobei $K$ die Prozessverstärkung, $\tau$ die Zeitkonstante und $\theta$ die Totzeit ist. Die Koeffizienten der Sprungantwort werden aus diesen Parametern automatisch erzeugt, und zwar mit:



\[
y(t)=K\left(1-e^{-(t-\theta)/\tau}\right),\quad t\geq\theta
\]


Um die FOPDT-Parameter für ein gegebenes CV-MV-Paar zu ermitteln, führen Sie einen Sprungversuch durch: Ändern Sie die MV um einen kleinen Sprung und zeichnen Sie die Antwort der CV über die Zeit auf. Bestimmen Sie aus der Antwortkurve die Verstärkung (das Verhältnis der stationären Änderung der CV zur Änderung der MV), die Zeitkonstante (die Zeit, bis nach Beginn der Antwort 63.2 % des Endwerts erreicht sind) und die Totzeit (die anfängliche Verzögerung, bevor die CV zu reagieren beginnt).

Ein Füllstand, der durch ein Austrittsventil verändert wird, steigt oder fällt nach einem Sprung der MV weiter. Markieren Sie das Modell für eine solche CV als **Integrierend** (*Integrating*): Die Verstärkung ist dann die Steigung der Antwort in CV-Einheiten je MV-Einheit und Sekunde (bei einem Füllstand: minus die Änderung des Abflusses je Einheit der Öffnung, geteilt durch die Flüssigkeitsdichte und die Querschnittsfläche des Tanks), die Zeitkonstante ist eine optionale Verzögerung vor der Rampe, und die Sprungantwort wird zu



\[
y(t)=K\left[(t-\theta)-\tau\left(1-e^{-(t-\theta)/\tau}\right)\right],\quad t\geq\theta
\]


Der Regler behandelt außerdem den Modellfehler einer integrierenden CV als Rampe, sodass der Füllstand nach einer Änderung des Zuflusses auf seinen Sollwert zurückkehrt.

##### Regelgesetz

In jedem Regelschritt $k$ hält der Regler $\hat{y}(k+i)$ bereit, die CV-Werte, die aus allen vergangenen MV-Bewegungen vorhergesagt werden. Die Vorhersage wird um einen Abtastschritt verschoben, mit den seit dem letzten Schritt gemessenen MV-Bewegungen aktualisiert und durch den Modellfehler $d(k)=y(k)-\hat{y}(k)$ auf die Messung gelegt. Die freie Antwort über den Prädiktionshorizont ist



\[
\hat{y}^{0}(k+i)=\hat{y}(k+i)+d(k)\quad\left(+\,i\,d(k)\ \text{for an integrating CV}\right),\quad i=1\ldots P
\]


Die $M$ künftigen Bewegungen $\Delta u$ minimieren $\left\Vert r-\hat{y}^{0}-A\Delta u\right\Vert _{Q}^{2}+\Delta u^{T}R\,\Delta u$ , wobei $r$ der Sollwert (die Mitte des CV-Bereichs), $A$ die aus den Koeffizienten der Sprungantwort aufgebaute dynamische Matrix ( $A_{ij}=s_{i-j+1}$ für $i\geq j$ , sonst null), $Q$ die CV-Gewichte enthält und $R$ gleich $\lambda$ mal die mittlere Diagonale von $A^{T}QA$ ist:



\[
\Delta u=\left(A^{T}QA+R\right)^{-1}A^{T}Q\left(r-\hat{y}^{0}\right)
\]


Nur die erste Bewegung jeder MV wird angewendet, auf die MV-Grenzen begrenzt, und die Berechnung wird im nächsten Schritt wiederholt. Bewegungen, die der Bediener vornimmt oder die durch die Begrenzung eingeschränkt werden, gehen so in die Vorhersage ein, wie sie gemessen wurden.

##### Gemessene Störgrößen

Eine gemessene Störgröße (DV) ist eine Eigenschaft des Fließbilds, die der Regler liest und nicht verändert, etwa der Zulauf zu einem Tank. Wenn sie über ein Störungsmodell mit einer CV verknüpft ist, wirkt sie als Vorsteuerung: Der Regler verändert die MVs, sobald sich die Störung ändert, noch bevor die CV von ihrem Ziel abgewichen ist.

Ein Störungsmodell hat dieselbe Form wie ein Sprungantwortmodell, nämlich erster Ordnung mit Totzeit oder integrierend, mit der Verstärkung in CV-Einheiten je DV-Einheit (je DV-Einheit und Sekunde bei einem integrierenden Modell). In jedem Regelschritt geht die Änderung jeder DV seit dem letzten Schritt, $\Delta v(k)=v(k)-v(k-1)$ , genauso in die Vorhersage ein wie eine MV-Bewegung:



\[
\hat{y}(k+i)\leftarrow\hat{y}(k+i)+s_{i+1}^{d}\,\Delta v(k),\quad i=0,1,\ldots
\]


wobei $s^{d}$ die Koeffizienten der Sprungantwort des Störungsmodells sind. Die Störung wird über den Horizont konstant gehalten, sodass die freie Antwort die gesamte vorhergesagte Wirkung ihrer vergangenen Änderungen enthält und der Modellfehler $d(k)$ nur das behält, was die Modelle nicht erklären. Die dynamische Matrix und das Regelgesetz bleiben unverändert, weil eine Störung keine Entscheidungsvariable ist. Ein integrierendes Störungsmodell macht seine CV zu einer integrierenden CV, mit der Rampenextrapolation des Modellfehlers. Die Änderung wird, wie eine MV-Bewegung, einen Abtastschritt in der Vergangenheit angesetzt. Das ist exakt, wenn die Abtastzeit dem Integrationsschritt entspricht: Die Ereignisse eines dynamischen Zeitplans werden unmittelbar nach den Reglern angewendet.

Die Vorsteuerung lohnt sich, wenn die Störung die CV über eine Verzögerung oder eine Totzeit erreicht. Bei einem Füllstand, der direkt vom Störungsstrom gespeist wird, erkennt die Rampenextrapolation des Modellfehlers die neue Steigung bereits einen Abtastschritt nach einem Sprung, und der Regler bewegt das Ventil mit oder ohne Störungsmodell auf dieselbe Weise. Mit einem zweiten Tank vor dem geregelten, mit einer Verzögerung von etwa 115 s, senkte das Störungsmodell die größte Füllstandabweichung nach einem Sprung des Zulaufs von 10 auf 15 kg/s von 0.027 m auf 0.009 m.

Wenn eine Störung kein Modell hat oder Gemessene Störgrößen verwenden (*Use Measured Disturbances*) ausgeschaltet ist, bleiben die Bewegungen genau so, wie sie ohne Störungen wären. Eine Störung, die nicht gelesen werden kann (ihr Objekt wurde entfernt), bewirkt keine Bewegung. Das Diagramm DV Trends zeigt die Werte der Störungen, die in jedem Regelschritt aufgezeichnet wurden.

##### Umsetzung in DWSIM

Der MPC-Regler (*MPC Controller*) steht in der Palette Dynamic Simulation Flowsheet Blocks zur Verfügung. So richten Sie einen MPC-Regler ein:

1.  Fügen Sie Regelgrößen (CVs) hinzu, indem Sie Simulationsobjekte und ihre Eigenschaften auswählen. Legen Sie für jede CV den gewünschten Betriebsbereich (Min/Max) und die relative Gewichtung fest.

2.  Fügen Sie Stellgrößen (MVs) hinzu, indem Sie die Simulationsobjekte und Eigenschaften auswählen, die der Regler verstellen wird. Legen Sie für jede MV die physikalischen Grenzen (Min/Max) fest.

3.  Fügen Sie für jedes CV-MV-Paar ein Sprungantwortmodell hinzu. Geben Sie die FOPDT-Parameter (Verstärkung, Zeitkonstante, Totzeit) ein, die Sie aus Sprungversuchen oder aus Prozesswissen erhalten haben, und markieren Sie das Modell als integrierend, wenn es um einen Füllstand oder eine andere CV geht, die die MV integriert. Der Regler erzeugt die diskreten Koeffizienten der Sprungantwort automatisch.

4.  Fügen Sie optional gemessene Störgrößen (DVs) und für jede CV, auf die eine Störung wirkt, ein Störungsmodell hinzu, mit Verstärkung, Zeitkonstante, Totzeit und der Option „integrierend“, wie bei den Sprungantwortmodellen.

5.  Konfigurieren Sie den Prädiktionshorizont, den Stellhorizont, die Abtastzeit und das Gewicht der Stellbewegungsunterdrückung.

Der MPC-Regler wird bei jeder Regelberechnung des dynamischen Integrators aufgerufen und greift zur Abtastzeit ein. Er liest die aktuellen CV-Werte, berechnet anhand der Sprungantwortmodelle sowie der konfigurierten Gewichte und Beschränkungen die optimalen MV-Bewegungen und wendet die erste Stellbewegung auf die Simulation an. Die Eigenschaft Ausführungsreihenfolge (*Execution Order*) bestimmt die Reihenfolge, in der mehrere Regler ausgewertet werden, wenn mehr als einer im Fließbild vorhanden ist. Die Variablen, die Sprungantwort- und Störungsmodelle sowie die Abstimmung werden mit der Simulationsdatei gespeichert.

#### Python-Regler

Der **Python-Regler** (*Python Controller*) ist ein benutzerdefinierter Regler für den dynamischen Modus, bei dem die Beziehung zwischen der Prozessgröße, dem Sollwert und der Stellgröße (*Manipulated Variable*) durch ein IronPython-Skript definiert wird.

Weitere Informationen finden Sie im Beispiel *Dynamic Water Tank Level Control with Custom Controller*.




![Beispielcode eines Python-Reglers.](images/screens83/v83-5.png)

*Beispielcode eines Python-Reglers.*



#### Eingabefeld

Das Eingabefeld (*Input Box*) kann einer Eigenschaft eines Objekts im Fließbild zugeordnet werden. Ein Klick auf das Feld zeigt ein Eingabefeld an, in dem der Benutzer den Wert der Eigenschaft direkt ändern kann.

#### Schalter

Der Schalter kann einer Eigenschaft eines Objekts im Fließbild zugeordnet werden. Wenn Sie den Wert des Schalters ändern, wird die zugeordnete Eigenschaft zwischen zwei vordefinierten Werten umgeschaltet.

