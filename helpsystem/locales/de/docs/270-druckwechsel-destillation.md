# Druckwechsel-Destillation

#### Einführung

Diese Simulation ist ein Beispiel für die Druckwechsel-Azeotropdestillation. Testfall aus dem COCO Simulator ([link](http://www.cocosimulator.org/down.php?dl=CScasebook_MA.fsd)) (ursprünglicher Autor: Harry Kooijman - [www.chemsep.org](http://www.chemsep.org)). Angepasst nach dem Druckwechsel-Fließbild in W. L. Luyben, Comparison of Extractive Distillation and Pressure-Swing Distillation for Acetone-Methanol Separation, Ind. Eng. Chem. Res. (2008) 47 pp. 2696-2707, doi:10.1021/ie701695u.

#### Hintergrund

Methanol und Aceton bilden ein Azeotrop mit Temperaturminimum, aber die Zusammensetzung dieses Azeotrops hängt empfindlich vom Druck ab. Das können wir nutzen, um die beiden Komponenten in reine Produkte zu trennen, indem wir zwei Kolonnen bei unterschiedlichen Drücken betreiben.




![Prozessfließbild.](images/screens58/tut2/Pressure_Swing_MA_iecr47p2696.png)

*Prozessfließbild.*



#### DWSIM-Modell (klassische Oberfläche)

1.  Erstellen Sie eine neue stationäre Simulation (*New Steady-State Simulation*). Klicken Sie im Assistenten Neue Simulation (*New Simulation*) auf Abbrechen (*Cancel*).

    > 
    >
    > | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Denken Sie daran, Ihre Simulation am Ende jedes Schritts mit* **Speichern <span class="sans-serif"></span>(Save**) zu speichern.</span> |
    > |:---|:--:|

2.  Gehen Sie zu **Bearbeiten** \> **Simulationseinstellungen** \> **Komponenten** (*Edit \> Simulation Settings \> Compounds*) und wählen Sie Methanol und Aceton aus, um diese Komponenten der Simulation hinzuzufügen.

    


![Auswahl der Komponenten](images/screens58/tut2/tut2-1.png)

*Auswahl der Komponenten*



3.  Gehen Sie zur Registerkarte **Thermodynamik** (*Thermodynamics*) und wählen Sie in der Liste am oberen Rand der Registerkarte **NRTL** aus (Wählen Sie ein Stoffdatenpaket aus der Liste aus, um es der Simulation hinzuzufügen). DWSIM fügt es sofort dem Raster Hinzugefügte Stoffdatenpakete (*Added Property Packages*) hinzu, als **NRTL (1)**. Klicken Sie in seiner Zeile auf Kopieren (*Copy*), um eine zweite Kopie hinzuzufügen, klicken Sie dann im Raster Hinzugefügte Stoffdatenpakete auf den Namen der Kopie und benennen Sie sie in **NRTL (Inside-Out)** um, klicken Sie dann dort auf **Konfigurieren** (*Configure*) und stellen Sie auf der Registerkarte **Einstellungen der Gleichgewichtsberechnung** (*Equilibrium Calculation Settings*) das **Numerische Verfahren** (*Numerical Method*) auf **Inside-Out** ein. Der Flash-Algorithmus ist eine Einstellung des Stoffdatenpakets, sodass eine zweite Kopie es ermöglicht, dass ein Teil des Fließbilds einen anderen verwendet.

    


![Auswahl des Stoffdatenpakets](images/screens58/tut2/tut2-30.png)

*Auswahl des Stoffdatenpakets*



4.  Prüfen Sie, ob die Wechselwirkungsparameter (*Interaction Parameters*) von NRTL alle gesetzt sind (klicken Sie im Bereich Hinzugefügte Stoffdatenpakete (*Added Property Packages*) auf **Konfigurieren** (*Configure*)).

    


![NRTL-Wechselwirkungsparameter für Methanol/Aceton](images/screens58/tut2/tut2-3.png)

*NRTL-Wechselwirkungsparameter für Methanol/Aceton*



5.  Gehen Sie zur Registerkarte **Einheitensystem** (*System of Units*) und legen Sie ein neues Einheitensystem mit der folgenden Einrichtung an (klicken Sie auf Neu erstellen (*Create New*)..., geben Sie einen Namen ein, wählen Sie die Einheiten und klicken Sie auf Erstellen und hinzufügen (*Create and Add*)). Die hier wichtigen Einheiten sind C für die Temperatur, bar für den Druck, kmol/h für den Molenstrom (*Molar Flow Rate*) und MW für den Energiestrom (*Energy Flow*), sodass die Wärmeleistungen in den Einheiten der ursprünglichen Aufgabe herauskommen:

    


![Neues Einheitensystem](images/screens58/tut2/tut2-4.png)

*Neues Einheitensystem*



6.  Wählen Sie diesen Einheitensatz nach dem Anlegen im Kombinationsfeld Einheitensystem (*System of Units*) aus.

7.  Fügen Sie dem Fließbild die Objekte (Ströme, Pumpe, Ventil, Recycle und Destillationskolonnen) wie in der folgenden Abbildung dargestellt hinzu und benennen Sie sie nach Bedarf um. Die Verbindungen zwischen ihnen richten Sie später in diesem Tutorial ein.

    


![Prozessfließbild](images/screens58/tut2/tut2-24.png)

*Prozessfließbild*



8.  Deaktivieren Sie die automatische Berechnung des Fließbilds.

    


![Rechner/Löser des Fließbilds aktivieren/deaktivieren](images/screens58/tut2/tut2-23.png)

*Rechner/Löser des Fließbilds aktivieren/deaktivieren*



9.  Richten Sie die Kolonnen und ihre Verbindungen wie folgt ein:

    1.  Methanol Column: Auf der Registerkarte Allgemein (*General*) 52 Stufen, Kolonnen-Solver für den stationären Zustand (*Steady-State Column Solver*) Wang-Henke (Bubble Point), Maximale Anzahl an Iterationen (*Maximum Number of Iterations*) 1000, Kondensator-/Kopfdruck 1.01325 bar und Druckverlust der Kolonne (*Column Pressure Drop*) 0. Auf der Registerkarte Spezifikationen (*Specifications*) ein vollständiger Kondensator (*Total condenser*) mit Rücklaufverhältnis (*Reflux Ratio*) 2.36 und ein Verdampfer mit Molenstrom des Produkts (*Product Molar Flow*) 269 kmol/h. Auf der Registerkarte Verbindungen (*Connections*) wird Methanol Column Inlet auf Stage37 eingespeist, Methanol Recycle auf Stage41, MSTR-001 als Destillat, Methanol Product als Sumpfprodukt, C. Duty 1 und R. Duty 1 als Wärmeleistungen von Kondensator und Verdampfer. Diese Kolonne braucht etwa 140 Iterationen, sobald sich der Recycle seiner endgültigen Zusammensetzung nähert, daher sollten Sie das Limit deutlich über dem Standardwert von 100 halten.

        


![Konfiguration der Methanol Column](images/screens58/tut2/tut2-25.png)

*Konfiguration der Methanol Column*



    2.  Acetone Column: 61 Stufen, Wang-Henke (Bubble Point), Maximale Anzahl an Iterationen (*Maximum Number of Iterations*) 1000, Kondensator-/Kopfdruck 10 bar und Druckverlust der Kolonne (*Column Pressure Drop*) 0. Ein vollständiger Kondensator (*Total condenser*) mit Rücklaufverhältnis (*Reflux Ratio*) 3.11 und ein Verdampfer mit Molenstrom des Produkts (*Product Molar Flow*) 271 kmol/h. Acetone Column Inlet wird auf Stage41 eingespeist, Recycle (3) als Destillat, Acetone Product als Sumpfprodukt, C. Duty 2 und R. Duty 2 als Wärmeleistungen von Kondensator und Verdampfer.

        


![Konfiguration der Acetone Column](images/screens58/tut2/tut2-33.png)

*Konfiguration der Acetone Column*



10. Geben Sie auf der Registerkarte Startwerte (*Estimates*) des Editors der Acetone Column Startwerte für das Temperaturprofil ein und haken Sie das Kontrollkästchen **Temperaturen** (*Temperatures*) an, damit DWSIM sie verwenden kann. Tragen Sie nur die Randwerte ein (133 C für den Kondensator und 142 C für den Verdampfer, nahe an der Lösung bei 10 bar) und klicken Sie auf die Schaltfläche **Temperatur interpolieren (leere Zellen)** (*Interpolate Temperature (empty cells)*), um die Werte der inneren Stufen zu berechnen.

    


![Startwerte der Acetone Column für das Temperaturprofil](images/screens58/tut2/tut2-31.png)

*Startwerte der Acetone Column für das Temperaturprofil*



11. Nachdem die Kolonnen richtig konfiguriert und mit den zugehörigen Strömen verbunden sind, richten Sie die Verbindungen von Pumpe, Ventil und Recycle über deren Editor-Fenster ein.

12. Richten Sie die Eigenschaften von Pumpe und Ventil wie folgt ein: PUMP-003 mit Berechnungsart (*Calculation Type*) Austrittsdruck (*Outlet Pressure*), 10 bar, Wirkungsgrad (*Efficiency*) 75 % und ESTR-011 als Energiestrom (*Energy Stream*). VALV-018 mit Berechnungsart Austrittsdruck, 1.0325 bar.

    


![Eigenschaften von Pumpe und Ventil](images/screens58/tut2/tut2-21.png)

*Eigenschaften von Pumpe und Ventil*



13. Konfigurieren Sie den Strom Methanol Column Inlet wie folgt: 43 C, 1.01325 bar, 540 kmol/h, Molanteile 0.5 Methanol und 0.5 Aceton.

    


![Konfiguration des Eintrittsstroms der Methanol-Kolonne](images/screens58/tut2/tut2-35.png)

*Konfiguration des Eintrittsstroms der Methanol-Kolonne*



14. Konfigurieren Sie den Strom Methanol Recycle (Startwerte für den Recycle) wie folgt: 54 C, 1.01325 bar, 187 kmol/h, Molanteile 0.61 Methanol und 0.39 Aceton. Beginnen Sie mit einer Zusammensetzung nahe der endgültigen: Mit reinem Methanol, wie in älteren Versionen dieses Tutorials, schickt der erste Durchlauf einen Zulauf an die Acetone Column, für dessen Lösung sie Stunden braucht.

    


![Konfiguration des Stroms Methanol Recycle](images/screens58/tut2/tut2-17.png)

*Konfiguration des Stroms Methanol Recycle*



15. Weisen Sie das Stoffdatenpaket **NRTL (Inside-Out)** den folgenden Strömen zu, und zwar im Abschnitt **Einstellungen des Stoffdatenpakets** (*Property Package Settings*) des jeweiligen Editors: **MSTR-001**, **Methanol Product**, **Acetone Product** und **Recycle (3)**. Ältere Versionen benötigten diesen Schritt, um Fehler bei der PH-Flash-Berechnung zu vermeiden. DWSIM 10.2.10 löst den Fall auch mit NRTL an jedem Strom und liefert dieselben Ergebnisse, sodass dieser Schritt nur noch zeigt, wie ein Strom sein eigenes Stoffdatenpaket verwenden kann.

    


![Zuweisung des Inside-Out-Stoffdatenpakets zu den Strömen](images/screens58/tut2/tut2-34.png)

*Zuweisung des Inside-Out-Stoffdatenpakets zu den Strömen*



16. Aktivieren Sie den Löser wieder (drücken Sie F6) und berechnen Sie das Fließbild (drücken Sie F5). Warten Sie, bis die Rückführung konvergiert. Dazu sind zwei Durchläufe der Rückführung und einige Sekunden nötig.

17. Fügen Sie nach der Lösung des Fließbilds eine neue Eigenschaftstabelle (*Property Table*) ein:

    


![Einfügen einer Eigenschaftstabelle](images/screens58/tut2/tut2-28.png)

*Einfügen einer Eigenschaftstabelle*



18. Doppelklicken Sie auf die eingefügte Tabelle, suchen Sie die Spalte der Energieströme und wählen Sie für alle den Eintrag Energiestrom (*Energy Flow*), damit diese Werte in der Eigenschaftstabelle angezeigt werden.

    


![Einrichten einer Eigenschaftstabelle](images/screens58/tut2/tut2-36.png)

*Einrichten einer Eigenschaftstabelle*



19. Vergleichen Sie die erhaltenen Ergebnisse mit den Wärmeleistungen, die in der ursprünglichen Aufgabenstellung vorgegeben waren.

    


![Endergebnisse](images/screens58/tut2/tut2-29.png)

*Endergebnisse*



