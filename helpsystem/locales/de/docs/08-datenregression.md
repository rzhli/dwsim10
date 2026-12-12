# Datenregression

![](images/screens64/Regression01.png)



Das Werkzeug Datenregression (*Data Regression*) unterstützt die Regression experimenteller Binärdaten zur Bestimmung von Wechselwirkungsparametern für die folgenden Modelle:

- PC-SAFT

- Peng-Robinson

- Peng-Robinson-Stryjek-Vera 2

- Soave-Redlich-Kwong

- UNIQUAC

- NRTL

- Lee-Kesler-Plöcker

Der Standardbereich des Lee-Kesler-Plöcker-Parameters ist 0.5 bis 4, was Wasserstoff und leichte Gase mit schweren Kohlenwasserstoffen abdeckt. Beginnen Sie mit dem Wert, den der Parametereditor anzeigt.

Die folgenden Datensätze werden unterstützt:

- VLE Temperatur und Stoffmengenanteile (Txy)

- VLE Druck und Stoffmengenanteile (Pxy)

- VLE Temperatur, Druck und Stoffmengenanteile (TPxy)

- LLE Temperatur und Stoffmengenanteile (Txx)

- LLE Druck und Stoffmengenanteile (Pxx)

- LLE Temperatur, Druck und Stoffmengenanteile (TPxx)

Das Werkzeug Datenregression (*Data Regression*) bietet außerdem einige nützliche Zusatzfunktionen wie:

- Berechnung von Startwerten für die Binärparameter anhand von UNIFAC/MODFAC-Strukturinformationen

- Berechnung fehlender experimenteller Daten mit bekannten Modellen und Binärparametern, um Parameter für andere Modelle zu bestimmen

- Auswahl des Optimierungsverfahrens

- Auswahl der Zielfunktion (kleinste Fehlerquadrate von Temperatur/Druck plus Dampfanteilen)

Das Werkzeug Datenregression unterstützt außerdem das Laden und Speichern einer Regressionsstudie beziehungsweise eines Regressionsfalls zur späteren Verwendung. Derzeit gibt es keine Möglichkeit, die erzeugten Binärparameter für eine Simulation oder eine Datenbank zu exportieren, das müssen Sie von Hand erledigen.

#### Datenregression - Anleitung

In diesem Beispiel regressieren wir experimentelle Txy-Daten, um die UNIQUAC-Wechselwirkungsparameter für das Binärsystem 1-Propanol/Wasser zu bestimmen.

###### Titel und Beschreibung

Geben Sie einen Titel und eine Beschreibung für Ihren Regressionsfall ein.




![](images/screens64/Regression002.png)



###### Auswahl der Komponenten

Wählen Sie in den entsprechenden Kombinationsfeldern die Komponenten 1-Propanol und Wasser aus.




![](images/screens64/Regression003.png)



###### Modellauswahl (*Model Selection*)

Wählen Sie UNIQUAC im Kombinationsfeld für das thermodynamische Modell aus. In der Tabelle darunter können Sie eigene Startschätzwerte für die Binärparameter eingeben, damit der Optimierer die Werte leichter findet, die die Differenz zwischen berechneten und experimentellen Werten minimieren. Sie können auch die UNIFAC-Strukturinformationen verwenden, um Startwerte mit den Modellen UNIFAC und/oder Modified UNIFAC zu schätzen.

Wenn ***Ideales Dampfphasenmodell verwenden*** (***Use Ideal Vapor Phase Model***) aktiviert ist, berechnet DWSIM die Fugazitäten der Dampfphase mit dem idealen Modell ( $\phi=1$ ), andernfalls mit der Peng-Robinson-Zustandsgleichung.




![](images/screens64/Regression004.png)



###### Eingabe der experimentellen Daten (*Experimental Data*)

Wählen Sie im Abschnitt „Experimentelle Daten“ Ihren Datentyp (Txy) und die Einheiten für Temperatur und Druck aus. x1, x2 und y1 sind immer Stoffmengenanteile.

Geben Sie Ihre experimentellen Daten in die Tabelle darunter ein. Wenn Sie den Datentyp Txy gewählt haben, muss der Druck nur in der ersten Zelle der entsprechenden Spalte angegeben werden. Dasselbe gilt für Pxy-Daten: Sie geben alle Drücke ein, und die Temperatur muss nur in der ersten Zelle angegeben werden.




![](images/screens64/Regression005.png)



###### Zellen und Zeilen leeren

DWSIM akzeptiert nur die letzte Zeile als leere Zeile. Wenn Sie Daten aus der Tabelle entfernen möchten, drücken Sie die Taste „Entf“, nachdem Sie die Zellen ausgewählt haben, die geleert werden sollen. Um eine ganze Zeile zu entfernen, wählen Sie alle Zellen der Zeile aus und drücken Sie „Umschalt+Entf“.

###### Fehlende Daten berechnen

DWSIM kann Ihren experimentellen Datensatz mit Modellen, deren Wechselwirkungsparameter bekannt sind, „vervollständigen“. Nehmen wir zum Beispiel an, Sie möchten einige Datenpaare hinzufügen, haben aber nur den Stoffmengenanteil der flüssigen Phase und den Druck. In diesem Fall können Sie mit DWSIM den fehlenden Stoffmengenanteil der Dampfphase und die fehlende Temperatur schätzen.




![](images/screens64/Regression009.png)



Um die fehlenden Daten zu schätzen, wählen Sie einfach die entsprechenden Zellen aus, klicken mit der rechten Maustaste und wählen das Modell aus, mit dem die Werte berechnet werden sollen. DWSIM füllt die ausgewählten Zellen dann mit den berechneten Daten.




![](images/screens64/Regression008.png)



###### Daten regressieren

Wählen Sie im Abschnitt „Regressionsparameter“ (*Regression Parameters*) das Optimierungsverfahren im Kombinationsfeld „Methode“ und die Zielfunktion (*Objective Function*) im entsprechenden Kombinationsfeld aus. Derzeit steht nur die Zielfunktion der kleinsten Fehlerquadrate zur Verfügung. Dabei haben Sie die folgenden Optionen:

- Least Squares (min T/P): minimiert NUR die Differenz zwischen berechneten und experimentellen Drücken/Temperaturen

- Least Squares (min y): minimiert NUR die Differenz zwischen berechneten und experimentellen Stoffmengenanteilen der Dampfphase

- Least Squares (min T/P+y): minimiert die Differenz zwischen berechneten und experimentellen Drücken/Temperaturen plus Stoffmengenanteilen der Dampfphase

  


![](images/screens64/Regression006.png)



Klicken Sie nun auf „Regression ausführen“ (*Run Regression*). DWSIM führt dann den Optimierer aus, um mit den von Ihnen angegebenen Daten die optimalen Werte für die Binärparameter zu finden. DWSIM teilt Ihnen mit, wann der Vorgang abgeschlossen ist, und danach können Sie Ihren Regressionsfall zur späteren Verwendung speichern.

WICHTIG: Die berechneten Wechselwirkungsparameter werden nicht in die BIP-Datenbanken kopiert, ihre Werte werden nur im Ergebnistextfeld „angezeigt“. Sie müssen sie von Hand in Ihre Simulation eingeben.




![](images/screens64/Regression009.png)



Dateien der DWSIM-Datenregression haben die Dateiendung „.dwrsd“.




![](images/screens64/Regression010.png)



#### Suche nach Daten zum binären Phasengleichgewicht

Das Werkzeug Datenregression enthält eine eingebaute Suche nach experimentellen Datensätzen zum binären Phasengleichgewicht, die auf einem Offline-Cache der NIST-ThermoML-Gemischdaten beruht. Sie öffnen sie im Fenster Datenregression über **Online suchen \> ThermoML-Archiv durchsuchen**.

Sie können mit einer oder zwei Komponentenkennungen (Name, CAS-Nummer oder InChIKey) suchen und optional nach Datentyp (VLE / LLE / SLE), Messmethode (statische Zelle, Ebulliometer, Headspace-GC, DSC usw.) und Temperatur- oder Druckbereich filtern. Die Ergebnisse werden nach der Anzahl der experimentellen Punkte geordnet, sodass die informativsten Datensätze zuerst erscheinen.

Jedes Ergebnis zeigt das Komponentenpaar, die Art des Phasengleichgewichts, die Anzahl der Punkte, die T/P-Bereiche, die Messmethode und das vollständige, mit Crossref angereicherte bibliografische Zitat (Autoren, Zeitschrift, Jahr, DOI). Ein Doppelklick auf ein Ergebnis lädt den gesamten Satz der experimentellen Punkte direkt in das Regressionsraster: Temperatur, Druck, Stoffmengenanteile der flüssigen Phase (x) und, bei VLE-Datensätzen, Stoffmengenanteile der Dampfphase (y). Das Raster ist dann bereit für die Parameteranpassung mit jedem der unterstützten thermodynamischen Modelle (PC-SAFT, Peng-Robinson, PRSV2, SRK, UNIQUAC, NRTL, Lee-Kesler-Plöcker).

Wie beim Import von Reinstoffen wird das zugrunde liegende LiteDB-Archiv lokal unter` %LOCALAPPDATA%/DWSIM/PhaseEquilibrium` zwischengespeichert und bei der ersten Verwendung heruntergeladen. Danach arbeiten die Suchen vollständig offline.

