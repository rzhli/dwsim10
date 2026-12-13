# Tutorial zur grundlegenden dynamischen Simulation

#### Einführung

In diesem Tutorial lernen wir, wie man einen Wassertank dynamisch simuliert. Dazu fügen wir einen PID-Regler (*PID Controller*) hinzu, der den Flüssigkeitsstand im Tank um einen gewünschten Wert hält.

#### DWSIM-Modell (klassische Oberfläche)

Erstellen und konfigurieren Sie eine neue Simulation. Fügen Sie Wasser als einzige Komponente hinzu und verwenden Sie das Stoffdatenpaket „Steam Tables“.

##### Aufbau des Modells

1.  Bauen Sie Ihr Modell wie auf dem folgenden Bild auf:

    


![Modell des Wassertanks](images/screens60/dynmodel1.png)

*Modell des Wassertanks*



2.  Aktivieren Sie den **Dynamischen Modus** (*Dynamic Mode*).

3.  Stellen Sie am Eintrittsstrom den Druck auf 130000 Pa und den Massenstrom (*Mass Flow*) auf 10 kg/s ein. Stellen Sie auf der Registerkarte Strombedingungen (*Stream Conditions*) die Dynamische P/F-Spez. (*Dynamic P/F Spec*) auf Flow ein.

    


![Eigenschaften des Eintrittsstroms.](images/screens60/dynmodel2.png)

*Eigenschaften des Eintrittsstroms.*



4.  Stellen Sie bei V-01 die Berechnungsart (*Calculation Type*) auf Liquid Service Kv/Cv (Deprecated) und Kv\[Cv\](max) (IEC 60534) auf 100 ein, wobei Kv ausgewählt ist. Lassen Sie das Kontrollkästchen „Use Opening (%) versus Kv\[Cv\]/Kv\[Cv\]max (%) relationship“ deaktiviert und stellen Sie die Ventilöffnung (%) auf 50 ein. Der Zulauf ist fest vorgegeben, daher legt V-01 nur den Druck von ms02 fest. Wenn das Kontrollkästchen aktiviert ist, lässt das Ventil die Hälfte seines Kv-Werts durch, und im stationären Zustand liegt der Druck von ms02 unter dem Atmosphärendruck (0.78 bar).

5.  Stellen Sie bei T-01 das Volumen auf 2 m3 und im Bereich Eigenschaften des dynamischen Modus (*Dynamic Mode Properties*) die Höhe auf 2 m ein. Lassen Sie „Reset Content“ deaktiviert. Jeder Durchlauf dieses Tutorials beginnt mit dem gespeicherten Zustand NewState1, der bei leerem Tank aufgenommen wurde, sodass der Tank jedes Mal leer startet.

6.  Stellen Sie bei V-02 die Berechnungsart auf Liquid Service Kv/Cv (Deprecated) und Kv\[Cv\](max) (IEC 60534) auf 400 ein, wobei Kv ausgewählt ist. Aktivieren Sie „Use Opening (%) versus Kv\[Cv\]/Kv\[Cv\]max (%) relationship“ mit dem Typ „Opening/Kv\[Cv\] rel. type“ Linear und stellen Sie die Ventilöffnung (%) auf 50 ein.

7.  Stellen Sie am Austrittsstrom den Druck auf 101325 Pa ein. Stellen Sie dessen Dynamische P/F-Spez. auf Pressure ein.

Mit den obigen Einstellungen ist der Wasserstrom, der in den Tank eintritt, auf 10 kg/s festgelegt. Das dynamische Modell des Tanks berücksichtigt für den Druck des Austrittsstroms den Beitrag der Flüssigkeitshöhe (statischer Druck). Da der Druck des Austrittsstroms von V-02 fest vorgegeben ist, berechnet das Ventil den tatsächlichen Austrittsstrom aus der aktuellen Öffnung und den Drücken der angeschlossenen Ströme. Dadurch ändert sich der Flüssigkeitsstand im Tank entsprechend der Differenz zwischen Zu- und Ablauf.

##### Dynamische Simulation

1.  Fügen Sie eine Füllstandanzeige (*Level Gauge*) hinzu und verknüpfen Sie sie mit der Eigenschaft Flüssigkeitsstand des Tanks. Stellen Sie ihren Maximalwert auf 3 m ein.

2.  Klicken Sie auf Aktuellen speichern (*Store Current*) (Gruppe Fließbild-Zustände (*Flowsheet States*) der Symbolleiste des Fließbilds) und speichern Sie den aktuellen Zustand des Fließbilds als **NewState1**.

3.  Öffnen Sie den **Dynamik-Manager** (*Dynamics Manager*) und erstellen Sie einen neuen Integrator (Int1) mit einem Integrationsschritt (ms) (*Integration Step*) von 5000 und einer Dauer von 10 Minuten. Fügen Sie diesem Integrator zuerst den Flüssigkeitsstand des Tanks und danach die Öffnungen der beiden Ventile als überwachte Variablen (*Monitored Variables*) hinzu.

4.  Erstellen Sie einen neuen Zeitplan (Sch1), wählen Sie Int1 als zugeordneten Integrator (*Associated Integrator*), lassen Sie „Aktuellen Zustand verwenden“ (*Use Current State*) deaktiviert und wählen Sie NewState1 als Anfangszustand des Fließbilds (*Initial Flowsheet State*).

5.  Öffnen Sie die Integratorsteuerung (*Integrator Controls*), wählen Sie im Feld Zeitplan Sch1 aus und klicken Sie auf Zeitplan ausführen (*Run Schedule*). Der Flüssigkeitsstand im Tank steigt zunächst schnell an (0.23 m nach 1 Minute) und stabilisiert sich nach etwa 7 Minuten bei 0.33 Metern. Dort drückt die Flüssigkeitssäule genau 10 kg/s durch V-02.

6.  Klicken Sie in der Integratorsteuerung auf die Schaltfläche **Ergebnisse anzeigen** (*View Results*). Markieren Sie im erzeugten Tabellenblatt die Spalten A und B (Zeit und Flüssigkeitsstand), klicken Sie mit der rechten Maustaste und wählen Sie 2D-XY-Diagramm aus der Auswahl erstellen (*Create 2D XY Chart from Selection*). Sehen Sie sich das erzeugte Diagramm an.

    


![Flüssigkeitsstand in Abhängigkeit von der Zeit.](images/screens60/dynmodel3.png)

*Flüssigkeitsstand in Abhängigkeit von der Zeit.*



##### Hinzufügen eines PID-Reglers

1.  Fügen Sie dem Fließbild einen PID-Regler hinzu und legen Sie die Öffnung von V-02 als Stellgröße (*Manipulated Variable*) und den Flüssigkeitsstand des Tanks als Regelgröße fest. Der Sollwert soll 1 (m) betragen. Stellen Sie Kp auf 100 und Ki und Kd auf 0 ein (ein neuer Regler startet mit Kp 10, Ki 2 und Kd 2) und aktivieren Sie die inverse Wirkrichtung (*Reverse Acting*). Lassen Sie den Bereich der Stellgröße (*Manipulated Variable Span*) auf der Registerkarte Advanced bei 0. Der Regler skaliert seinen Ausgang dann mit dem Sollwert. Bei einem Sollwert von 1 m beträgt die Ventilöffnung daher 1 % plus Kp % pro Meter Füllstandsabweichung (mit Kp 100 öffnet sich V-02 um 100 % pro Meter).

2.  Fügen Sie dem Fließbild ein neues Diagramm hinzu und verknüpfen Sie es mit dem Eintrag „History“ des PID-Reglers.

3.  Öffnen Sie die Integratorsteuerung und führen Sie Sch1 erneut aus. V-02 bleibt geschlossen, während sich der Tank füllt, und der Flüssigkeitsstand stabilisiert sich nach 3 Minuten bei etwa 1.25 Metern, wobei V-02 etwa 26 % geöffnet ist. Mit rein proportionaler Wirkung benötigt der Regler eine bleibende Regelabweichung, um das Ventil geöffnet zu halten. Das ist die bleibende Abweichung der Proportionalregelung.

4.  Stellen Sie nun Ki des Reglers auf 10 ein und führen Sie Sch1 erneut aus. Der Integralanteil beseitigt die bleibende Abweichung: Der Flüssigkeitsstand steigt auf etwa 1.6 Meter, schwingt um den Sollwert, während V-02 zwischen geschlossen und vollständig geöffnet wechselt, und stellt sich nach etwa 8 Minuten bei 1.0 Meter ein, wobei V-02 etwa 29 % geöffnet ist.

    


![Flüssigkeitsstand in Abhängigkeit von der Zeit bei aktivem Regler.](images/screens60/dynmodel4.png)

*Flüssigkeitsstand in Abhängigkeit von der Zeit bei aktivem Regler.*



##### PID-Reglerabstimmung

1.  Öffnen Sie das Werkzeug zur Abstimmung von PID-Reglern (*PID Controller Tuning* im Menü Dynamik), wählen Sie unter Zeitplan Sch1 aus, aktivieren Sie unter Regler den Regler, den Sie der Simulation hinzugefügt haben, belassen Sie Max. Iterationen (*Max Iterations*) bei 30 und klicken Sie auf Abstimmung starten (*Start Tuning*). Das Werkzeug stellt den Anfangszustand des Zeitplans wieder her und führt den Zeitplan bei jeder Iteration einmal aus. Dabei sucht es nach Kp, Ki und Kd mit dem kleinsten Gesamtfehler und schreibt dann die besten Verstärkungen in den Regler. Ausgehend von Kp 100, Ki 10 und Kd 0 endet es bei etwa Kp 159, Ki 5.6 und Kd 15.8, und der Gesamtfehler sinkt von 21.4 auf 15.5. Die Suche enthält keinen Zufallsanteil: Dieselben Startwerte ergeben dasselbe Ergebnis, und andere Startwerte ergeben ein anderes, ähnliches Ergebnis.

    


![Werkzeug zur Abstimmung von PID-Reglern.](images/screens60/dynmodel5.png)

*Werkzeug zur Abstimmung von PID-Reglern.*



2.  Öffnen Sie die Integratorsteuerung und führen Sie die dynamische Simulation aus. Der Flüssigkeitsstand erreicht etwa 2.5 Minuten nach dem Start mit rund 1.5 Metern sein Maximum und stabilisiert sich nach 4 bis 5 Minuten bei 1 Meter. Beachten Sie, dass der Flüssigkeitsstand selbst nach der PID-Abstimmung noch sehr stark überschwingt. Die Ursache ist der Integralanteil: Mit den voreingestellten Ausgangsgrenzen (-1000 und 1000) sieht der Regler nie, dass V-02 in die Sättigung geht. Während sich der Tank füllt, läuft das Integral daher bis zu seiner Grenze des Anti-Windup-Schutzes (*Wind-Up Guard*) herunter und hält V-02 geschlossen, bis der Füllstand deutlich über dem Sollwert liegt. Vielleicht können Sie versuchen, die Abstimmung mit anderen Anfangswerten für Kp, Ki und Kd erneut durchzuführen und/oder die Anzahl der Optimierungsläufe zu erhöhen. Wenn Sie Min. Ouput (Absolute) und Max Output (Absolute) auf 0 und 100 setzen, also auf den Bereich der Ventilöffnung, verhindern Sie das Windup: Mit denselben abgestimmten Verstärkungen erreicht der Füllstand dann sein Maximum bei etwa 1.14 Metern und stellt sich nach 3 Minuten ein.

    


![Flüssigkeitsstand in Abhängigkeit von der Zeit bei aktivem Regler.](images/screens60/dynmodel6.png)

*Flüssigkeitsstand in Abhängigkeit von der Zeit bei aktivem Regler.*



#### Echtzeitmodus

1.  Schalten Sie das Fließbild in den **Bedienfeldmodus** (*Control Panel Mode*). Es wird dunkel und schreibgeschützt, d. h., Sie können keine neuen Objekte ziehen und/oder hinzufügen.

2.  Führen Sie die dynamische Simulation im Echtzeitmodus aus, indem Sie in der Integratorsteuerung auf die Schaltfläche Echtzeit (Uhr) klicken. Ein Echtzeitlauf beginnt mit dem Anfangszustand des Zeitplans, sodass sich der Tank wieder aus dem leeren Zustand füllt, und schreitet pro Sekunde um eine Sekunde Prozesszeit voran.

3.  Klicken Sie nach einiger Zeit auf den PID-Regler und setzen Sie den Wert SP auf 1.7 (m). Beobachten Sie, wie das System auf diese Änderung reagiert: V-02 schließt, der Füllstand schwingt bis auf etwa 2.1 Meter über, also über die Höhe des Tanks von 2 m (der Tank schreibt eine Warnung ins Protokoll, da dieses Modell keinen Überlauf hat), und stellt sich etwa 3 Minuten nach der Änderung bei 1.7 Metern ein, wobei V-02 etwa 22 % geöffnet ist.

    


![Bedienfeldmodus mit Änderungen an den PID-Parametern.](images/screens60/dynmodel7.png)

*Bedienfeldmodus mit Änderungen an den PID-Parametern.*



4.  Denken Sie daran, dass Sie nach jedem Lauf des Integrators auf **Ergebnisse anzeigen** klicken und die Werte der überwachten Variablen dieses Laufs prüfen können.

