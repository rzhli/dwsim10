# Überschreiben berechneter Eigenschaften

Einführung: Ab DWSIM Version 5.1 können Sie die berechneten Phaseneigenschaften über Python-Skripte überschreiben. Das kann nützlich sein, wenn die berechnete Eigenschaft weit vom erwarteten Wert abweicht oder wenn Sie bei der Berechnung von Eigenschaften gemischter Phasen fortgeschrittene Mischungsregeln berücksichtigen müssen.

#### Zugriff auf die Funktion

###### Klassische Oberfläche (*Classic UI*)

Klicken Sie auf den Menüpunkt „Bearbeiten“ \> „Simulationseinstellungen“ (*Simulation Settings*) \> „Basis“, wählen Sie im Abschnitt Hinzugefügte Stoffdatenpakete (*Added Property Packages*) ein hinzugefügtes Stoffdatenpaket aus, klicken Sie auf „Einstellungen“ und wechseln Sie zu „Eigenschaftsüberschreibungen“ (*Property Overrides*).

###### Plattformübergreifende Oberfläche (*Cross-Platform UI*)

Klicken Sie auf den Menüpunkt „Bearbeiten“ \> „Simulationseinstellungen“ (*Simulation Settings*), wechseln Sie zur Registerkarte „Thermodynamik“, klicken Sie bei einem hinzugefügten Stoffdatenpaket auf „Konfigurieren“ und wechseln Sie zu „Erweiterte Einstellungen“ (*Advanced Settings*) \> „Phaseneigenschaften überschreiben“ (*Override Phase Properties*).




![](images/screens64/Propovrr.jpg)



#### Beispielskripte zum Überschreiben

##### Feststoffdichte

Wenn Ihre Simulation eine feste Phase enthält, probieren Sie Folgendes:




![](images/screens64/Propovrr2.jpg)



Klicken Sie auf „Speichern“, um das Überschreibungsskript im Stoffdatenpaket abzulegen. Lösen Sie die Simulation und prüfen Sie den berechneten Wert. Diese Überschreibung wirkt auf alle Stoffströme, die dem geänderten Stoffdatenpaket zugeordnet sind.




![](images/screens64/Propovrr3.jpg)



#### Viskosität einer Wasser/Kohlenwasserstoff-Emulsion

In diesem Beispiel verwenden wir ein Skript, um das Berechnungsverfahren für die Viskosität der gesamten flüssigen Phase zu aktualisieren, wenn das Gemisch zwei flüssige Phasen hat. So berücksichtigen wir die Emulsionseffekte bei der Simulation einer Rohrströmung.

Wir ersetzen das aktuelle Verfahren für die Viskosität von Flüssigkeitsgemischen (einen einfachen, mit dem Massenanteil gewichteten Mittelwert) durch diese Emulsionsgleichung:

$μ=(μ_{w}/δ_{w})[1+1.5μ_{h}δ_{h}(μ_{w}+μ_{h})]$

wobei $μ$ die Viskosität und $δ$ der Volumenanteil ist. Die Indizes $w$ und $h$ beziehen sich auf die Wasserphase bzw. die Kohlenwasserstoffphase.

Öffnen Sie den Editor für Eigenschaftsüberschreibungen und geben Sie das folgende Skript für die Eigenschaft „OverallLiquid/viscosity“ ein:

    # properties are nullable values, so we need to check if they have a value first.
     
    viscobj = matstr.GetPhase('OverallLiquid').Properties.viscosity
     
    if (viscobj <> None):
     
        currval = viscobj
         
        # write current value to the flowsheet (Pa.s)
        flowsheet.WriteMessage('current liquid mixture viscosity value (Pa.s): ' + str(currval))
         
        # get viscosity of the liquid hydrocarbon phase
        mu_h = matstr.GetPhase('Liquid1').Properties.viscosity
         
        # get viscosity of the liquid water phase
        mu_w = matstr.GetPhase('Liquid2').Properties.viscosity
     
        # get volumetric flow of the liquid hydrocarbon phase
        vflow_h = matstr.GetPhase('Liquid1').Properties.volumetric_flow
     
        # get volumetric flow of the liquid water phase
        vflow_w = matstr.GetPhase('Liquid2').Properties.volumetric_flow
     
        # calculate volumetric fraction of the liquid hydrocarbon phase
        vf_h = matstr.GetPhase('Liquid1').Properties.volumetric_flow / (vflow_h + vflow_w)
     
        # calculate volumetric fraction of the liquid water phase
        vf_w = matstr.GetPhase('Liquid2').Properties.volumetric_flow / (vflow_h + vflow_w)
     
        # update liquid mixture viscosity with the result from emulsion equation (Pa.s)
        propval = (mu_w/vf_w)*(1.0+1.5*mu_h*vf_h/(mu_w+mu_h))
     
        flowsheet.WriteMessage('updated liquid mixture (emulsion) viscosity value (Pa.s): ' + str(propval))
     
    else:
     
        propval = 0.0




![](images/screens64/Propovrr4.jpg)



Führen Sie die Simulation erneut aus und speichern Sie die Ergebnisse. Sie können die Auswirkung der aktualisierten Viskosität auf das Druckprofil im Rohr ansehen:




![](images/screens64/Propovrr5.jpg)



