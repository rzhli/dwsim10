# CAPE-OPEN-Subsystem

#### Einführung

CAPE-OPEN (Computer-Aided Process Engineering – Open) ist ein internationaler Satz von Schnittstellenstandards für die Interoperabilität zwischen Softwarekomponenten der Prozessmodellierung. CAPE-OPEN baut auf der Middleware COM (und historisch CORBA) auf und ermöglicht es, thermodynamische Stoffdatenpakete, Modelle von Grundoperationen und Objekte zur Überwachung von Fließbildern verschiedener Hersteller in einer einzigen Simulation zu kombinieren. Die Standards sind offen, plattformunabhängig und kostenlos verfügbar.

DWSIM unterstützt eine Reihe von CAPE-OPEN-Funktionen, darunter:

###### Stoffdatenpakete (Thermo Specs 1.0 und 1.1) {#stoffdatenpakete-thermo-specs-1.0-und-1.1}

Sie können externe CAPE-OPEN-Rechner für thermodynamische Gleichgewichte und Eigenschaften in DWSIM als Stoffdatenpakete verwenden. Die Integration erfolgt transparent. Sie müssen lediglich die Komponenten und Phasen des externen Stoffdatenpakets den Komponenten und Phasen der internen Datenbanken von DWSIM zuordnen.




![](images/screens64/Snap0038.png)



###### Grundoperationen

CAPE-OPEN-Grundoperationen können den Fließbildern von DWSIM hinzugefügt und wie normale Grundoperationen von DWSIM mit Energie- und Stoffströmen verbunden werden. DWSIM implementiert außerdem die CAPE-OPEN-Schnittstellen für Reaktionen, sodass Sie Ihr CAPE-OPEN-Reaktormodell zusammen mit DWSIM verwenden und Ihre Reaktionen wie gewohnt mit der Reaktionsverwaltung (*Reactions Manager*) verwalten können.




![](images/screens64/Snap0042.png)



###### Objekte zur Überwachung von Fließbildern

DWSIM unterstützt CAPE-OPEN-Objekte zur Überwachung von Fließbildern (Flowsheet Monitoring Objects, FMOs), wie das WAR-Add-in von William Barrett, USEPA:




![](images/screens64/Snap0043.png)



CAPE-OPEN-Stoffdatenpakete, CAPE-OPEN-Grundoperationen, Stoffdatenpakete von DWSIM und Grundoperationen von DWSIM können in jeder möglichen Kombination zusammenarbeiten. Sie können zum Beispiel ein Stoffdatenpaket von DWSIM als Thermodynamik-Anbieter für eine CAPE-OPEN-Grundoperation verwenden, genauso wie Sie ein CAPE-OPEN-Stoffdatenpaket als Thermodynamik-Anbieter für eine Grundoperation von DWSIM verwenden können.

#### Verwendung externer Komponenten

##### Stoffdatenpakete

Um externe CAPE-OPEN-Stoffdatenpakete in DWSIM zu verwenden, fügen Sie dem Fließbild ein Stoffdatenpaket vom Typ „CAPE-OPEN“ hinzu:




![](images/screens64/Snap0051.png)



Klicken Sie danach auf „Konfigurieren“ (*Configure*), um Ihr Stoffdatenpaket einzurichten. Wählen Sie im angezeigten Fenster je nach der gewählten CAPE-Version einen Thermo-Server oder einen Property Package Manager aus. Nach der Auswahl des Servers sollte im Kombinationsfeld PP eine Liste der für diesen Server bzw. Anbieter verfügbaren Stoffdatenpakete zur Auswahl stehen:




![](images/screens64/Snap0052.png)



Nachdem Sie Ihr Stoffdatenpaket ausgewählt haben, können Sie es mit der Schaltfläche „Bearbeiten“ (*Edit*) bearbeiten. Wenn das Paket gerade erst ausgewählt wurde oder Sie Änderungen an seinen Komponenten oder Phasen vorgenommen haben, MÜSSEN Sie die Komponenten und Phasen den Entsprechungen in DWSIM auf den Registerkarten „Zuordnung der Stoffe/Komponenten“ (*Compound/Component Mapping*) und „Phasenzuordnung“ (*Phase Mapping*) zuordnen:




![](images/screens64/Snap0053.png)






![](images/screens64/Snap0054.png)



**Achtung:** Wenn Ihr Stoffdatenpaket „Overall“ oder „Mixture“ als Phase auflistet, sollten Sie sie keiner Phase von DWSIM zuordnen. Wenn eine Phase von DWSIM im Stoffdatenpaket nicht existiert, wählen Sie „Disable“ als ihre Bezeichnung aus und lassen Sie sie NICHT leer! DWSIM und das CAPE-OPEN-Stoffdatenpaket sollten genau dieselbe Anzahl an Komponenten haben, auch wenn einige davon von DWSIM oder vom Stoffdatenpaket nicht verwendet werden. Klicken Sie nach der Zuordnung der Komponenten und Phasen auf „OK“, dann ist alles bereit.

##### Grundoperationen

Um CAPE-OPEN-Grundoperationen zu den Fließbildern von DWSIM hinzuzufügen, ziehen Sie das Symbol „CAPEOPEN Unit Operation“ per Drag-and-drop in das Fließbild. Es erscheint ein Auswahlfenster, in dem Sie wählen, welche Operation hinzugefügt werden soll:




![](images/screens64/Snap0048.png)



Nachdem die Einheit hinzugefügt wurde, funktioniert sie genauso wie eine Grundoperation von DWSIM. Sie können ihre Verbindungen zu Stoff- und Energieströmen sowie ihre Parameter bearbeiten und über den Eigenschaftseditor auf ihr Fenster „Bearbeiten“ zugreifen.

**Achtung:** Die Einstellung „Stoffdatenpaket“ der CAPE-OPEN-Grundoperation hat keine Wirkung. Die Grundoperation greift für die Berechnungen auf die Stoffdatenpakete zu, die mit den Stoffströmen verknüpft sind. Es wird empfohlen, dass allen Strömen, die mit einer CAPE-OPEN-Grundoperation verbunden sind, dasselbe Stoffdatenpaket zugeordnet ist, damit die Ergebnisse nach der Berechnung des Fließbilds konsistent sind.

##### Objekte zur Überwachung von Fließbildern

Auf CAPE-OPEN-Add-ins können Sie über den Menüpunkt „Plugins“ zugreifen:




![](images/screens64/Snap0050.png)



#### Weitere Funktionen

##### Verwendung von DWSIM als CAPE-OPEN-Property-Package-Manager (Thermo 1.1) {#verwendung-von-dwsim-als-cape-open-property-package-manager-thermo-1.1}

Wenn Sie die Typen von DWSIM während der Installation registriert haben, stellt DWSIM seine Stoffdatenpakete CAPE-OPEN-konformen Simulatoren über die Schnittstellen von Thermo 1.1 zur Verfügung. Wenn Ihr Simulator nur Thermo 1.0 unterstützt, kann der DWSIM Thermo Server nicht ausgewählt werden. Im Konfigurationsfenster können Sie Komponenten hinzufügen oder entfernen, Flash-Einstellungen konfigurieren, die Sprache der Oberfläche festlegen sowie Modellparameter und binäre Wechselwirkungsparameter (BIPs) bearbeiten. Auf SourceForge können Sie ein Beispiel herunterladen, in dem die Stoffdatenpakete von DWSIM als Rechner für Eigenschaften und Gleichgewichte in COCO/COFE verwendet werden.




![](images/screens64/Snap0045.png)



##### Verwendung der Skript-Grundoperation in CAPE-OPEN-konformen Simulatoren

Wenn Sie die Typen von DWSIM während der Installation registriert haben, wird die benutzerdefinierte Grundoperation (*Custom Unit Operation*) CAPE-OPEN-konformen Simulatoren als „IronPython Script Unit Operation“ zur Verfügung gestellt. Auf SourceForge können Sie ein Beispiel herunterladen, in dem die Skript-Grundoperation verwendet wird, um einen einfachen Membrantrennprozess in COCO/COFE zu modellieren.




![](images/screens64/Snap0056.png)






![](images/screens64/Snap0044.png)



