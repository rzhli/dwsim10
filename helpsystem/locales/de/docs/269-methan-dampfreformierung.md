# Methan-Dampfreformierung

#### Einführung

Dieses Tutorial beruht auf dem Dokument mit dem Titel ”Simulation of a Methane Steam Reforming Reactor”, das [here](http://www.chem.mtu.edu/~jmkeith/fuel_cell_curriculum/kinetics/module8/ALL.doc) zu finden ist.

Es zeigt, wie ein Simulationsmodell aufgebaut wird, das den Methanumsatz und die Wasserstoffausbeute in einem katalytischen Dampfreformierungsreaktor vorhersagt.

#### Hintergrund

Erdgas wird wegen der vorhandenen Verteilungsinfrastruktur häufig als Wasserstoffquelle für Brennstoffzellen und industrielle Anwendungen verwendet. Bei der Dampfreformierung reagiert Erdgas (hauptsächlich Methan) mit Wasserdampf an einem Katalysator zu einem Synthesegas (Syngas), das reich an Wasserstoff und Kohlenmonoxid ist, mit Kohlendioxid als Nebenprodukt. Überschüssiger, nicht umgesetzter Wasserdampf ist im Reformatstrom typischerweise vorhanden.

Die Dampfreformierungsreaktion lautet:

CH4 + H2O ↔ 3 H2 + CO (1)

Im Dampfreformer läuft außerdem die Wassergas-Shift-Reaktion ab:

CO + H2O ↔ H2 + CO2 (2)

Die Addition der Dampfreformierungs- und der Wassergas-Shift-Reaktion ergibt die Gesamtreaktion:

CH4 + 2 H2O ↔ 4 H2 + CO2 (3)

Die Gleichgewichtskonstanten lassen sich durch Partialdrücke (in atm) und die Temperatur in Kelvin ausdrücken. Der Index der folgenden Gleichgewichtskonstanten bezieht sich auf die oben angegebene Gleichungsnummer:

<span class="image placeholder" original-image-src="screens58/eq1.png" original-image-title="" width="40%">image</span>

Im Reaktor werden Methan (CH4) und Wasser (H2O) als Edukte zugeführt, und Kohlendioxid (CO2), Kohlenmonoxid (CO) und Wasserstoff (H2) entstehen an einem Nickelkatalysator auf einem Aluminiumoxidträger.

In Laborversuchen kann außerdem ein nicht reagierendes Inertgas wie Helium (He) vorhanden sein. In der allgemeinsten Form lauten die maßgeblichen Erhaltungsgleichungen für jede dieser Spezies wie unten angegeben, wobei ***Fi*** den Molenstrom der Spezies i in mol/h bezeichnet, ***W*** die Katalysatormasse in g und ***Ri*** die Reaktionsgeschwindigkeit der Gleichung i in der Einheit mol/(g-h):

<span class="image placeholder" original-image-src="screens58/eq2.png" original-image-title="" width="50%">image</span>

Die Reaktionsgeschwindigkeiten sind gegeben durch:

<span class="image placeholder" original-image-src="screens58/eq3.png" original-image-title="" width="50%">image</span>

Außerdem sind die Koeffizienten in den obigen Gleichungen durch die folgenden Arrhenius-Beziehungen gegeben:

<span class="image placeholder" original-image-src="screens58/eq4.png" original-image-title="" width="40%">image</span>

Beachten Sie, dass in den obigen Ausdrücken R = 8.314 J/(mol-K) die Gaskonstante ist.

#### Aufgabenstellung

Betrachten Sie einen Zulauf von 10000 mol/h CH4, 10000 mol/h H2O und 100 mol/h H2 zu einem Dampfreformierungsreaktor, der bei 1000 K und einem Zulaufdruck von 1 atm arbeitet. Bestimmen Sie den Gesamtumsatz von Methan als Funktion der Katalysatormasse bis zu 382 g.

Der Gesamtumsatz von Methan, wie er in der Originalquelle angegeben ist, beträgt **76 %**. Wir versuchen, dasselbe Ergebnis in DWSIM zu erhalten.

#### DWSIM-Modell (klassische Oberfläche)

1.  Erstellen Sie eine neue stationäre Simulation (*New Steady-State Simulation*). Klicken Sie im Assistenten Neue Simulation (*New Simulation*) auf Abbrechen (*Cancel*).

    > 
    >
    > | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Denken Sie daran, Ihre Simulation am Ende jedes Schritts mit* **Speichern <span class="sans-serif"></span>(Save**) zu speichern.</span> |
    > |:---|:--:|

2.  Gehen Sie zu **Bearbeiten** \> **Simulationseinstellungen** \> **Komponenten** (*Edit \> Simulation Settings \> Compounds*) und wählen Sie Methan, Wasserstoff, Wasser, Kohlenmonoxid und Kohlendioxid (*Methane, Hydrogen, Water, Carbon Monoxide and Carbon Dioxide*) aus, um diese Komponenten der Simulation hinzuzufügen. Fügen Sie Methan vor Wasser hinzu: Die Ausdrücke für die Reaktionsgeschwindigkeit verweisen auf die Edukte und Produkte über ihre Position in der Komponentenliste.

    


![Auswahl der Komponenten](images/screens58/tut1/tut1-1.png)

*Auswahl der Komponenten*



3.  Gehen Sie zur Registerkarte **Thermodynamik** (*Thermodynamics*) und wählen Sie in der Liste der Stoffdatenpakete **Peng-Robinson (PR)** aus. DWSIM fügt es sofort zur Simulation hinzu, und es erscheint unter **Hinzugefügte Stoffdatenpakete** (*Added Property Packages*).

    


![Auswahl des Stoffdatenpakets](images/screens58/tut1/tut1-2.png)

*Auswahl des Stoffdatenpakets*



4.  Gehen Sie zur Registerkarte **Einheitensystem** (*System of Units*) und legen Sie ein neues Einheitensystem mit der folgenden Einrichtung an:

    


![Neues Einheitensystem](images/screens58/tut1/tut1-6.png)

*Neues Einheitensystem*



5.  Wählen Sie diesen Einheitensatz nach dem Anlegen im Kombinationsfeld Einheitensystem (*System of Units*) aus.

6.  Gehen Sie zu **Reaktionen** (*Reactions*) und legen Sie drei Reaktionen vom Typ Heterogen katalytisch (*Heterogeneous Catalytic*) mit der folgenden Konfiguration an (Basis: Partial Pressures, Phase: Dampf, Mengeneinheiten (*Amount Units*): atm, Geschwindigkeitseinheiten (*Rate Units*): kmol/\[kg.h\]; die Zähler sind in den Abbildungen dargestellt). Jede Reaktion hat ihren eigenen Nenner: Die Variablen R1, R2 (Edukte) und P1, P2 (Produkte) sind in der Reihenfolge der Komponenten in der Liste nummeriert, und eine Komponente, die an einer Reaktion nicht teilnimmt, hat keine Variable, sodass ihr Adsorptionsterm entfällt. Die Abbildungen schneiden die Nenner ab. Geben Sie sie wie folgt ein. Overall Reaction: (1+6.65E-4\*exp(38280/8.314/T)\*R1+1.77E+5\*exp(-88680/8.314/T)\*R2/P1+6.12E-9\*exp(82900/8.314/T)\*P1)^2. Steam Reforming: (1+8.23E-5\*exp(70650/8.314/T)\*P2+6.65E-4\*exp(38280/8.314/T)\*R1+1.77E+5\*exp(-88680/8.314/T)\*R2/P1+6.12E-9\*exp(82900/8.314/T)\*P1)^2. Water Gas Shift: **(1+1.77E+5\*exp(-88680/8.314/T)\*R1/P1+6.12E-9\*exp(82900/8.314/T)\*P1+8.23E-5\*exp(70650/8.314/T)\*R2)^2**

    


![Einrichtung der Gesamtreaktion](images/screens58/tut1/tut1-3.png)

*Einrichtung der Gesamtreaktion*



    


![Einrichtung der Dampfreformierungsreaktion](images/screens58/tut1/tut1-4.png)

*Einrichtung der Dampfreformierungsreaktion*



    


![Einrichtung der Wassergas-Shift-Reaktion](images/screens58/tut1/tut1-5.png)

*Einrichtung der Wassergas-Shift-Reaktion*



7.  Schließen Sie den Bereich Einstellungen (*Settings*) und ziehen Sie zwei Stoffströme, einen Energiestrom und einen PFR in das Fließbild-PFD. Verbinden Sie die Ströme wie in der folgenden Abbildung gezeigt mit dem PFR:

    


![Einrichtung des PFD](images/screens58/tut1/tut1-19.png)

*Einrichtung des PFD*



8.  Konfigurieren Sie den Eintrittsstrom (MSTR-000) wie folgt: Temperatur 726.85 C (1000 K), Druck 1.01325 bar (1 atm) und die Mengen der Komponenten auf der Registerkarte Mengen der Komponenten (*Compound Amounts*) mit Basis (*Basis*) auf Molenströme (*Mole Flows*) gesetzt (klicken Sie auf Änderungen übernehmen (*Accept Changes*)):

    


![Einrichtung des Eintrittsstroms](images/screens58/tut1/tut1-9.png)

*Einrichtung des Eintrittsstroms*



9.  Konfigurieren Sie den PFR wie folgt. Setzen Sie auf der Registerkarte Allgemein (*General*) den Berechnungsmodus (*Calculation Mode*) auf Isotherm. Behalten Sie die Standardwerte der Registerkarte Abmessungen (*Dimensions*) bei (Reaktionsvolumen (*Reactive Volume*) 1 m3, Rohrlänge (*Tube Length*) 1 m). Geben Sie auf der Registerkarte Katalysatorinformationen (*Catalyst Info*) eine Katalysatorbeladung (*Catalyst Loading*) von 0.386 kg/m3, einen Durchmesser der Katalysatorpartikel (*Catalyst Particle Diameter*) von 2 mm und einen Lückenvolumenanteil des Katalysators (*Catalyst Void Fraction*) von 0.4 ein. Die Katalysatormasse ist die Katalysatorbeladung mal das Reaktionsvolumen, 0.386 kg, nahe an den 382 g der Aufgabenstellung:

    


![Einrichtung des PFR](images/screens58/tut1/tut1-7.png)

*Einrichtung des PFR*



10. **Hinweis:** Wenn Sie neue Reaktionen anlegen, werden sie automatisch dem **Standard-Reaktionssatz** (*Default Reaction Set*) hinzugefügt. Wenn Sie dem Fließbild neue Reaktoren hinzufügen, werden sie automatisch so konfiguriert, dass sie alle unterstützten und aktiven Reaktionen des Standard-Reaktionssatzes verwenden. Sie können Reaktionssätze jederzeit anlegen, bearbeiten und entfernen und die einzelnen Reaktoren auch anderen Reaktionssätzen zuordnen.

11. Starten Sie die Simulation (drücken Sie F5 oder klicken Sie in der Symbolleiste auf die Schaltfläche Lösen (*Solve*)). Warten Sie, bis die Berechnung abgeschlossen ist.

12. Danach sollten Sie die folgenden Ergebnisse erhalten (Methanumsatz ~ **76.1 %**):

    


![Endgültiger Methanumsatz](images/screens58/tut1/tut1-11.png)

*Endgültiger Methanumsatz*



13. Legen Sie einen neuen Fall der Sensitivitätsanalyse an, um den Einfluss der Temperatur auf den Methanumsatz von 700 bis 1000 C zu untersuchen. Gehen Sie zu **Analyse** \> **Sensitivitätsanalyse** (*Flowsheet Analysis \> Sensitivity Analysis*) und klicken Sie auf **New Case**.

14. Richten Sie die unabhängige Variable (*Independent Variable*) (MSTR-000, Temperature, Untergrenze (*Lower Limit*) 700, Obergrenze (*Upper Limit*) 1000, 5 Punkte) und die abhängige Variable (*Dependent Variable*) (PFR-000, Methane: Conversion) wie folgt ein:

    


![Einrichtung des Falls der Sensitivitätsanalyse](images/screens58/tut1/tut1-13.png)

*Einrichtung des Falls der Sensitivitätsanalyse*



15. Gehen Sie zur Registerkarte Ergebnisse (*Results*) und klicken Sie auf Start Sensitivity Analysis. Warten Sie, bis die Berechnungen abgeschlossen sind.

16. Klicken Sie nach Abschluss auf **Send Data to New Worksheet**.

    


![Analyseergebnisse](images/screens58/tut1/tut1-15.png)

*Analyseergebnisse*



17. Klicken Sie bei ausgewähltem Datenbereich im Tabellenblatt mit der rechten Maustaste darauf und wählen Sie **2D-XY-Diagramm aus der Auswahl erstellen** (*Create 2D XY Chart from Selection*).

    


![Diagramm aus Tabellenblattbereich erstellen](images/screens58/tut1/tut1-17.png)

*Diagramm aus Tabellenblattbereich erstellen*



    


![Erstelltes Diagramm](images/screens58/tut1/tut1-18.png)

*Erstelltes Diagramm*



18. Mit dem Werkzeug Diagramme können Sie auch das Konzentrationsprofil des PFR ansehen. Gehen Sie zur Registerkarte Diagramme (*Charts*) des Fließbildfensters und klicken Sie auf **Neues 2D-XY-Diagramm hinzufügen** (*Add New 2D XY Chart*). Stellen Sie in den Diagrammeigenschaften Data Source auf FlowsheetObject und Quellobjekt (*Source Object*) auf PFR-000 ein, wählen Sie *Konzentrationsprofil* (*Concentration Profile*) als **Chart Type** aus und klicken Sie auf **Diagrammdaten aktualisieren** (*Update Chart Data*):

    


![Konzentrationsprofil des PFR](images/screens58/tut1/tut1-12.png)

*Konzentrationsprofil des PFR*



