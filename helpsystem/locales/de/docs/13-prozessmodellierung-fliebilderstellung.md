# Prozessmodellierung (Fließbilderstellung)

#### Einfügen von Fließbildobjekten

Ein Objekt wird auf eine von drei Arten zum Fließbild hinzugefügt:

- Ziehen Sie sein Symbol aus der Palette **Objekte** (***Objects***) auf das Diagramm.

- Doppelklicken Sie auf sein Symbol in der Palette, wodurch das Objekt in der Mitte der aktuellen Ansicht abgelegt wird.

- Klicken Sie mit der rechten Maustaste auf einen leeren Bereich des Diagramms und wählen Sie es unter **Neues Objekt hinzufügen** (***Add New Object***) aus.

Stoff- und Energieströme, Eigenschaftstabellen, Diagramme und Textblöcke finden Sie auch im Menü **Einfügen** (***Insert***), das sie in der Mitte der Ansicht platziert. Die Palette gruppiert die Objekte nach Kategorien. Die Kategorie wird am oberen Rand des Bereichs gewählt.

Die Elemente einer Simulation (Objekte), die dem Fließbild hinzugefügt werden können, sind:

- **Stoffstrom (*Material Stream*):** stellt Materie dar, die die Grenzen der Simulation überschreitet und durch die Grundoperationen fließt. Der Benutzer sollte ihre Bedingungen und ihre Zusammensetzung festlegen, damit DWSIM ihre Eigenschaften entsprechend berechnen kann;

- **Energiestrom (*Energy Stream*):** stellt Energie dar, die die Grenzen der Simulation überschreitet und durch die Grundoperationen fließt;

- **Mischer (*Mixer*):** mischt bis zu drei Stoffströme zu einem einzigen und führt dabei alle Massen- und Energiebilanzen aus;

- **Teiler (*Splitter*):** Grundoperation der Massenbilanz, die einen Stoffstrom in zwei oder drei andere Ströme aufteilt;

- **Ventil (*Valve*):** wirkt im Prozess wie ein fester Druckverlust, wobei die Eigenschaften des austretenden Stoffstroms unter der Annahme berechnet werden, dass die Entspannung ein isenthalper Vorgang ist;

- **Rohr (*Pipe*):** simuliert einen Strömungsvorgang eines Fluids (ein- oder zweiphasig). Die Rohrimplementierung in DWSIM bietet dem Benutzer verschiedene Konfigurationsoptionen, einschließlich Wärmeübertragung an die Umgebung oder sogar an das Erdreich bei erdverlegten Rohren. Für die Berechnung des Druckverlusts stehen zwei Korrelationen zur Verfügung: Beggs und Brill sowie Lockhart und Martinelli. Beide reduzieren sich bei einphasiger Strömung auf die Darcy-Gleichung;

- **Pumpe (*Pump*):** führt einem flüssigen Strom Energie in Form von Druck zu. Der Vorgang ist isenthalp, und die Nichtidealitäten werden anhand des Wirkungsgrads der Pumpe berücksichtigt, den der Benutzer festlegt;

- **Abscheidebehälter (*Separator Vessel*):** trennt die Dampf- und die Flüssigphase eines Stroms in zwei andere, getrennte Ströme;

- **Verdichter (*Compressor*):** führt einem Dampfstrom Energie in Form von Druck zu. Der ideale Vorgang ist isentrop (konstante Entropie), und die Nichtidealitäten werden anhand des Wirkungsgrads des Verdichters berücksichtigt, den der Benutzer festlegt;

- **Expander:** Der Expander dient dazu, einem Dampfstrom unter hohem Druck Energie zu entziehen. Der ideale Vorgang ist isentrop (konstante Entropie), und die Nichtidealitäten werden anhand des Wirkungsgrads des Expanders berücksichtigt, den der Benutzer festlegt;

- **Erhitzer (*Heater*):** simuliert das Erwärmen eines Stroms;

- **Kühler (*Cooler*):** simuliert das Abkühlen eines Stroms;

- **Umsatzreaktor (*Conversion Reactor*):** simuliert einen Reaktor, in dem Umsatzreaktionen ablaufen;

- **Gleichgewichtsreaktor (*Equilibrium Reactor*):** simuliert einen Reaktor, in dem Gleichgewichtsreaktionen ablaufen;

- **PFR:** simuliert einen Rohrreaktor (*Plug Flow Reactor*, PFR);

- **CSTR:** simuliert einen kontinuierlichen Rührkesselreaktor (*Continuous-Stirred Tank Reactor*, CSTR);

- **Shortcut-Kolonne (*Shortcut Column*):** simuliert eine einfache Destillationskolonne mit Näherungsergebnissen anhand von Shortcut-Berechnungen;

- **Destillationskolonne (*Distillation Column*):** simuliert eine Destillationskolonne mit rigorosen thermodynamischen Modellen;

- **Absorptionskolonne (*Absorption Column*):** simuliert eine Absorptionskolonne mit rigorosen thermodynamischen Modellen;

- **Wärmeübertrager (*Heat Exchanger*):** simuliert einen Gegenstrom-Wärmeübertrager mit rigorosen thermodynamischen Modellen.

- **Komponententrenner (*Component Separator*):** Modell zur Simulation eines allgemeinen Prozesses zur Trennung von Komponenten.

- **Feststoffabscheider (*Solids Separator*):** Modell zur Simulation eines allgemeinen Prozesses zur Abtrennung fester Komponenten.

Zusätzlich stehen in DWSIM die folgenden logischen Operationen zur Verfügung:

- **Anpassung (*Adjust*):** bringt eine Variable auf einen vom Benutzer vorgegebenen Wert, indem der Wert einer anderen (unabhängigen) Variable geändert wird;

- **Rückführung (*Recycle*):** mischt im Fließbild stromabwärts liegendes Material mit stromaufwärts liegendem Material.

#### Verbinden und Trennen von Objekten

Die Stoff- und Energieströme stellen Masse und Energie dar, die zwischen Grundoperationen fließen. Es gibt zwei Möglichkeiten, sie anzuschließen:

- Wählen Sie das Objekt aus und verwenden Sie die Kombinationsfelder auf der Registerkarte **Verbindungen** (***Connections***) des Bereichs Editor. Für jeden Ein- und Austrittsanschluss gibt es ein Kombinationsfeld, das die Ströme auflistet, die daran angeschlossen werden können. Wenn Sie den leeren Eintrag wählen, wird der Anschluss getrennt.

- Klicken Sie in der Symbolleiste auf **Objekte verbinden** und klicken Sie dann nacheinander auf das Quellobjekt und das Zielobjekt. Der Modus bleibt eingeschaltet, bis Sie die Schaltfläche erneut anklicken oder Esc drücken.

Wenn Sie beim Doppelklick auf ein Objekt die Umschalttaste gedrückt halten, öffnet sich direkt seine Registerkarte Verbindungen. **Alle trennen** (***Disconnect All***) im Menü Bearbeiten und im Kontextmenü des Fließbildes entfernt auf einmal alle Verbindungen des ausgewählten Objekts.




![Die Registerkarte Verbindungen des Bereichs Editor.](images/screens102/Captura de tela 2026-08-21 101928.png)

*Die Registerkarte Verbindungen des Bereichs Editor.*



#### Verwaltung der Prozessdaten

##### Eingabe von Prozessdaten

Die Prozessdaten eines Objekts (Temperatur, Druck, Durchfluss, Zusammensetzung und alle weiteren Parameter) werden im Bereich **Editor** eingegeben, der links im Fenster angedockt ist. Wenn Sie ein Objekt im Diagramm anklicken, öffnet sich sein Editor, ebenso bei einem Doppelklick oder über **Bearbeiten/Anzeigen** (***Edit/View***) im Kontextmenü des Objekts. Ströme und Grundoperationen öffnen einen Editor, der wie der in der Klassischen Oberfläche (*Classic UI*) aufgebaut ist: Eine Grundoperation zeigt ihre Verbindungen, ihre Berechnungsparameter und ihre Ergebnisse als Abschnitte einer einzigen Seite, und ein Stromeditor hat die Registerkarten Eingabedaten (*Input Data*), Ergebnisse, Anmerkungen, Schwebende Tabellen (*Floating Tables*) und Hilfsprogramme. Andere Objekte verwenden einen allgemeinen Editor, der in Registerkarten unterteilt ist:

- **Verbindungen** - die Ein- und Austrittsanschlüsse.

- **Eigenschaften** (***Properties***) - der Berechnungsmodus und die Eingabedaten, die er benötigt, sowie das Stoffdatenpaket, das dem Objekt zugewiesen ist.

- **Benutzerdefinierte Eigenschaften** - die Eigenschaften, die von einer an das Objekt angefügten Erweiterung hinzugefügt wurden.

- **Dynamik** - die Parameter, die nur im dynamischen Modus verwendet werden.

- **Ergebnisse** - die berechneten Werte, die verfügbar sind, sobald das Objekt gelöst wurde.

- **Darstellung** (***Appearance***) - die Größe, die Drehung, die Farben und die Beschriftung der Zeichnung im Diagramm.

Es werden nur die Registerkarten angezeigt, die auf das ausgewählte Objekt zutreffen. Mit **Ansicht \> Alle geöffneten Editoren schließen** (*View \> Close All Opened Editors*) leeren Sie den Bereich.




![Der Bereich Editor.](images/screens102/Captura de tela 2026-08-21 101949.png)

*Der Bereich Editor.*



#### Ausführen einer Simulation

DWSIM ist ein sequenziell-modularer Prozesssimulator, das heißt, alle Berechnungen erfolgen modulweise entsprechend den Verbindungen zwischen den Objekten. Der Rechner prüft, ob für ein Objekt alle Eigenschaften definiert sind, und wenn das der Fall ist, gibt er die Daten an das nachgeschaltete Objekt weiter und berechnet es. Diesen Vorgang wiederholt er in einer Schleife, bis er ein Objekt erreicht, bei dem keine seiner nachgeschalteten Verbindungen mit einem Objekt verbunden ist. Auf diese Weise kann das gesamte Fließbild beliebig oft berechnet werden, ohne dass DWSIM „mitgeteilt“ werden muss, welches Objekt berechnet werden soll. Tatsächlich geschieht das indirekt, wenn der Benutzer alle Eigenschaften definiert und alle Verbindungen zwischen den Objekten korrekt herstellt.

Um das Fließbild zu lösen, drücken Sie F5, klicken Sie in der Symbolleiste auf **Berechnen** (***Solve***) oder verwenden Sie **Löser \> Berechnen** (*Solver \> Solve*). Während der Löser von DWSIM arbeitet, werden im Bereich Protokoll Meldungen angezeigt. Diese Meldungen teilen dem Benutzer mit, ob das Objekt erfolgreich berechnet wurde oder ob bei der Berechnung ein Fehler aufgetreten ist, und ein Objekt, bei dem ein Fehler aufgetreten ist, wird im Diagramm rot markiert.

Drei weitere Befehle befinden sich daneben:

- **Abbrechen** (***Abort***) stoppt einen laufenden Durchlauf.

- **Berechnung erzwingen** (***Force Solve***) berechnet jedes Objekt neu, auch die Objekte, die der Löser als aktuell ansieht.

- **Fließbild-Rechner aktiv** (***Flowsheet Calculator Active***) (F6) setzt die automatische Neuberechnung aus. Schalten Sie ihn aus, während Sie eine Reihe von Änderungen vornehmen, schalten Sie ihn dann wieder ein und lösen Sie einmal.

Wenn die Berechnung ohne Fehler abgeschlossen wird, können Sie mit der Ansicht der Ergebnisse fortfahren.




![Der Fließbildlöser bei der Arbeit.](images/screens58/cpui_solving.png)

*Der Fließbildlöser bei der Arbeit.*



#### Anzeige der Ergebnisse

Ergebnisse können an vier Stellen abgelesen werden:

- Der Bereich **Ergebnisse** (***Results***): Wählen Sie ein Objekt aus der Liste am oberen Rand aus und lesen Sie seine berechneten Eigenschaften ab, entweder als Raster aus Eigenschaft, Wert und Einheit oder als Textbericht.

- Der Bereich **Stoffströme** (***Material Streams***): alle Stoffströme nebeneinander, jeweils eine Spalte, mit einer Zeile pro Eigenschaft. Die vorgegebenen Eigenschaften der Zulaufströme können hier auch bearbeitet werden.

- Die Registerkarte **Ergebnisse** des Bereichs Editor für das aktuell ausgewählte Objekt.

- **Ergebnisse \> Markdown-Berichtsanzeige** (*Results \> Markdown Report Viewer*), die einen Bericht über die Objekte und Eigenschaften erstellt, die Sie auswählen.

Das Diagramm selbst können Sie über **Datei \> Fließbild exportieren** (*File \> Export Flowsheet*) als PNG-Bild, SVG-Zeichnung oder PDF-Datei ausgeben.




![Der Bereich Ergebnisse.](images/screens58/cpui_results.png)

*Der Bereich Ergebnisse.*






![Die Registerkarte Ergebnisse des Bereichs Editor.](images/screens58/cpui_objresults.png)

*Die Registerkarte Ergebnisse des Bereichs Editor.*



#### Fließbild-Zustände

Die Gruppe **Fließbild-Zustände** (***Flowsheet States***) in der Symbolleiste bewahrt benannte Momentaufnahmen des gelösten Fließbildes auf. **Aktuellen speichern** (***Store Current***) speichert die aktuelle Lösung unter einem Namen, **Ausgewählten wiederherstellen** (***Restore Selected***) stellt sie wieder her, und **Ausgewählte entfernen** (***Remove Selected***) verwirft sie. Das ist ein schneller Weg, Betriebsfälle zu vergleichen, ohne mehrere Dateien aufzubewahren.

#### Das Tabellenblatt

Der Bereich **Tabellenblatt** (***Spreadsheet***) ist ein gewöhnliches Tabellenblatt, dessen Zellen auch aus dem Fließbild lesen und in das Fließbild schreiben können. Sechs Funktionen stellen die Verbindung her:

- **GETOBJID** und **GETOBJNAME** - die Kennung und der Name eines Objekts.

- **GETNAME** - der Name des Objekts mit einer bestimmten Kennung.

- **GETPROPVAL** und **GETPROPUNITS** - der Wert einer Eigenschaft eines Objekts und die Einheit, in der er ausgedrückt ist.

- **SETPROPVAL** - schreibt einen Wert in eine Eigenschaft eines Objekts.

Werte, die über diese Funktionen gelesen und geschrieben werden, werden in das Einheitensystem der Simulation und aus ihm heraus umgerechnet, sodass ein Tabellenblatt weiter funktioniert, wenn die Einheiten geändert werden.

Die Symbolleiste über dem Blatt fügt Arbeitsblätter hinzu, benennt sie um und entfernt sie, berechnet sie neu, importiert und exportiert Daten gegenüber dem Fließbild, erstellt aus dem ausgewählten Bereich ein Diagramm, öffnet und speichert das Blatt als eigene Datei und legt Ausrichtung, Anzahl der Dezimalstellen und das Verbinden von Zellen fest. Der Inhalt wird in der Simulationsdatei gespeichert.

#### Skripte

Skripte gehören zur Simulation und werden mit ihr gespeichert. Sie werden unter **Extras \> Skript-Verwaltung** (*Tools \> Script Manager*) in Python, C# oder Visual Basic geschrieben und ausgeführt, mit Syntaxhervorhebung, einer bearbeitbaren Liste von Code-Schnipseln und einem Link zur Dokumentation der Skript-API. Python-Skripte laufen entweder auf dem IronPython-Interpreter, der mit DWSIM ausgeliefert wird, oder auf der CPython-Installation, die im Fenster Einstellungen konfiguriert ist.

Ein Skript wird mit **Ausführen** (***Run***) oder mit **Async ausführen** ausgeführt, wodurch die Oberfläche bedienbar bleibt, während ein langes Skript arbeitet. Es kann auch an ein Fließbildereignis angehängt werden (das Kontrollkästchen **Bei Ereignis ausführen** (***Run on event***) und die Auswahlfelder für Objekt und Ereignis daneben), sodass es von selbst läuft, wenn dieses Ereignis eintritt.

#### Analyse (*Flowsheet Analysis*)

Das Menü **Analyse** enthält die Studien, die den Löser wiederholt ansteuern:

- **Sensitivitätsanalyse** (***Sensitivity Analysis***) - variiert eine unabhängige Variable zwischen zwei Grenzen über eine Anzahl von Punkten, löst das Fließbild an jedem Punkt und zeichnet die Variablen auf, die zur Beobachtung gewählt wurden.

- **Mehrgrößen-Optimierer** (***Multivariate Optimizer***) - minimiert oder maximiert eine Zielfunktion, indem er einen Satz von Entscheidungsvariablen innerhalb ihrer Grenzen anpasst.

- **Zusammenfassung der Massen- und Energiebilanzen** (***Mass and Energy Balance Summary***) - was in die Fließbildgrenze eintritt und was sie verlässt, sowie die daraus folgende Unausgeglichenheit.

- **Eigenschafts-Diagramm** (***Property Chart***) - ein Diagramm einer Eigenschaft über alle Objekte eines bestimmten Typs.

Sensitivitäts- und Optimierungsfälle werden in der Simulationsdatei gespeichert, sodass eine einmal eingerichtete Studie beim nächsten Öffnen der Datei noch vorhanden ist.

#### Der Inspektor

Der **Inspektor** zeichnet auf, was innerhalb jeder Berechnung geschehen ist: welche Routine mit welchen Argumenten aufgerufen wurde und welche Zwischenwerte sie erzeugt hat. Er wird mit der Lupen-Schaltfläche in der Symbolleiste eingeschaltet und unter **Extras \> Inspektor-Berichte** (*Tools \> Inspector Reports*) gelesen, wo der Bericht des links ausgewählten Objekts angezeigt wird. Weil er jeden Aufruf vollständig mitschreibt, verlangsamt er den Löser und sollte wieder ausgeschaltet werden, sobald die Frage beantwortet ist, für die er geöffnet wurde.

#### Hilfsprogramme des Fließbildes

DWSIM enthält eine Reihe von Hilfsprogrammen, die dem Benutzer weitere Informationen über den simulierten Prozess liefern. Sie sind im Menü **Hilfsprogramme** (***Utilities***) zusammengefasst:

- **Phasenhüllkurve** (***Phase Envelope***) - die Phasengleichgewichtshüllkurve eines Stoffstroms in einem von zwölf Eigenschaftspaaren.

- **Binäre Hüllkurve** (***Binary Envelope***) - Txy-, Pxy- und xy-Diagramme für ein binäres Gemisch.

- **Ternäres Diagramm (LLE)** (***Ternary Envelope (LLE)***) - die Flüssig-Flüssig-Hüllkurve eines ternären Gemischs bei fester Temperatur und festem Druck.

- **Echter kritischer Punkt** (***True Critical Point***) - der echte kritische Punkt eines Gemischs (nur Peng-Robinson und Soave-Redlich-Kwong).

- **Erdgas-Hydrate** (***Natural Gas Hydrates***) - die Bedingungen der Hydratbildung eines Stroms.

- **Kälteflusseigenschaften von Erdöl** (***Petroleum Cold Flow Properties***) - die Kälteflusseigenschaften eines Erdölstroms.

- **Destillationskurven** (***Distillation Curves***) - die Destillationskurven eines Stroms und die Eigenschaften eines Erdölprodukts. Jeder Kurvenpunkt und jede Eigenschaft wird zu einer Eigenschaft des Stroms.

- **Auslegung von Sicherheitsventilen** (***Pressure Safety Valve Sizing***) - die Öffnungsfläche, die ein Entlastungsventil benötigt.

- **Auslegung von Gas-Flüssigkeits-Abscheidern** (***Gas-Liquid Separator Sizing***) - Abmessungen stehender und liegender Abscheider.

- **Druckentlastung von Behältern** (***Vessel Depressurization***) - der Verlauf von Druck, Temperatur, abgeführtem Durchfluss und Wandtemperatur eines Behälters, der über eine Blende oder ein Ventil entspannt wird oder bei einem Poolfeuer entlastet; sie befindet sich im Menü Dynamik (siehe Abschnitt[Druckentlastung von Behältern (Blowdown)](23-grundoperationen.md#sec:vessel_depressurization)).

- **Kolonneneinbauten** (***Column Internals***) - der Flutanteil, der Druckverlust, das Weeping, das Mitreißen und der Ablaufschachtrückstau der Böden oder der Druckverlust, der Holdup, die HETP und die Betthöhe der Packungen einer gelösten rigorosen Kolonne, Stufe für Stufe, mit einer Auslegung für einen Ziel-Flutanteil (siehe Abschnitt[Kolonneneinbauten (Böden und Packungen)](23-grundoperationen.md#sec:column_internals)).

**Eigenschaften reiner Komponenten** (***Pure Compound Properties***), das überhaupt keinen Strom benötigt, befindet sich im Menü **Extras** (***Tools***) zusammen mit den Werkzeugen zur Komponentenerstellung und zur Erdölcharakterisierung.

Hilfsprogramme berechnen ihre Eigenschaften nur für einen einzelnen Strom. In den meisten Fällen muss dieses Objekt berechnet sein, damit es im Fenster des Hilfsprogramms zur Auswahl zur Verfügung steht.

##### Eigenschaften reiner Komponenten

Das Hilfsprogramm Eigenschaften reiner Komponenten dient dazu, die Konstanten reiner Komponenten anzuzeigen und zu bearbeiten, molekulare Eigenschaften anzuzeigen und allgemeine temperaturabhängige Eigenschaften wie Cp im idealen Gaszustand, Dampfdruck, Flüssigkeitsviskosität und Verdampfungsenthalpie anzuzeigen.




![Pure Compound Property Viewer.](images/screens58/cpui_pcpv.png)

*Pure Compound Property Viewer.*



##### Phasenhüllkurve (*Phase Envelope*)

Das Hilfsprogramm Phasenhüllkurve ermöglicht die Visualisierung der bestehenden Beziehungen zwischen thermodynamischen Eigenschaften eines Gemischs aus Komponenten in einem Stoffstrom. In DWSIM können die folgenden Phasenhüllkurven erzeugt werden: Druck-Temperatur, Druck-Enthalpie, Druck-Entropie, Druck-Volumen, Temperatur-Druck, Temperatur-Enthalpie, Temperatur-Entropie, Temperatur-Volumen, Volumen-Druck, Volumen-Temperatur, Volumen-Enthalpie und Volumen-Entropie.

###### Hüllkurvenoptionen

Für den Hüllkurventyp Druck-Temperatur können auf der Registerkarte Hüllkurvenoptionen die folgenden zusätzlichen Kurven und Überlagerungen aktiviert werden:

- **Qualitätslinie** (***Quality Line***) - fügt innerhalb des Zweiphasengebiets eine Linie gleicher Qualität (konstanter Dampfanteil) hinzu. Der Wert des Dampf-Stoffmengenanteils ist zwischen 0 und 1 einstellbar.

- **Stabilitätskurve** (***Stability Curve***) - zeichnet die Instabilitätsgrenze des Flüssig-Flüssig-Gleichgewichts (LLE). Funktioniert mit den Stoffdatenpaketen Peng-Robinson (PR) und Soave-Redlich-Kwong (SRK).

- **Phasenidentifikationskurve** (***Phase Identification Curve***) - trennt flüssigkeitsähnliches von dampfähnlichem einphasigem Verhalten mit der Peng-Robinson-Zustandsgleichung. Das Gebiet oberhalb der Kurve entspricht einer flüssigkeitsähnlichen Phase.

- **Betriebspunkt** (***Operating Point***) - markiert die aktuelle Temperatur und den aktuellen Druck des Stoffstroms im Diagramm.

- **Fest-Flüssig-Gleichgewicht** (***Solid-Liquid Equilibrium***) - zeichnet Solidus- und Liquiduskurven, die zeigen, wo sich feste Phasen zu bilden beginnen und wo die vollständige Erstarrung eintritt. Erfordert Komponenten mit Schmelzdaten (Schmelztemperatur und Schmelzenthalpie).

- **Widom-Linie** (***Widom Line***) - zeichnet die Orte der Maxima der Wärmekapazität (Cp) und der isothermen Kompressibilität im überkritischen Bereich, die sich vom kritischen Punkt aus erstrecken. Außerdem wird eine gemittelte Kurve der beiden angezeigt. Diese Linien teilen den überkritischen Bereich in flüssigkeitsähnliche und dampfähnliche Zonen.

###### Füllungen der Phasengebiete

Das Druck-Temperatur-Diagramm zeigt halbtransparente, farbige Gebiete mit Beschriftungen, die den thermodynamischen Zustand kennzeichnen: Fest (S), Fest+Flüssig (S+L), Flüssig (L), Dampf+Flüssig (V+L), Dampf (V) und Fest+Dampf+Flüssig (S+V+L). Wenn die Widom-Linie aktiviert ist, wird der überkritische Bereich weiter in flüssigkeitsähnliche (L-like) und dampfähnliche (V-like) Zonen unterteilt.

###### Benutzerdefinierte Initialisierung (*Custom Initialization*)

Die Registerkarten BP-Initialisierung und DP-Initialisierung erlauben benutzerdefinierte Startparameter (Anfangstemperatur, Druck, Schrittweiten und maximale Punktzahl) für die Algorithmen, die die Siedepunkt- und die Taupunktkurve verfolgen. Verwenden Sie diese Optionen, wenn die automatische Standardinitialisierung unvollständige oder ungültige Kurven liefert.




![Hilfsprogramm Phasenhüllkurve.](images/screens58/cpui_penv.png)

*Hilfsprogramm Phasenhüllkurve.*



##### Binäre Hüllkurve (*Binary Envelope*)

Das Hilfsprogramm Binäre Hüllkurve ist ein spezialisierter Hüllkurven-Generator zur Anzeige bestimmter Zweikomponentendiagramme (T-x-y, P-x-y usw.). Für den Diagrammtyp T-x-y können je nach Auswahl des Stoffdatenpakets (*Property Package*) und des Flash-Algorithmus verschiedene Gleichgewichtslinien berechnet werden.




![Hilfsprogramm Binäre Hüllkurve.](images/screens58/cpui_benv.png)

*Hilfsprogramm Binäre Hüllkurve.*



#### Hilfsprogramme für Elektrolyte

DWSIM wird mit drei Hilfsprogrammen auf Fließbildebene ausgeliefert, die wässrigen Elektrolytsystemen gewidmet sind. Sie werden dem Menü **Hilfsprogramme** (***Utilities***) hinzugefügt, sobald das Erweiterungspaket Electrolytes installiert ist. Die Hilfsprogramme sind unabhängig von dem Stoffdatenpaket, das dem Fließbild aktuell zugewiesen ist: Sie arbeiten mit ihren eigenen Sidecar-Parameterdatenbanken, sodass die kanonischen JSON-Dateien, die mit DWSIM ausgeliefert werden, nie verändert werden.

- Elektrolyt-Phasendiagramm (*Electrolyte Phase Diagram*): erzeugt Löslichkeits- und Phasendiagramme von Salzen für binäre und ternäre wässrige Elektrolytsysteme, entweder mit dem Modell eNRTL oder mit Extended UNIQUAC.

- Extended-UNIQUAC-Parameteranpassung: regressiert die UNIQUAC-Volumen-/Oberflächenparameter (r, q) und die binären Wechselwirkungsenergien (u<sup>0</sup>, u<sup>T</sup>) anhand von Daten zum mittleren ionischen Aktivitätskoeffizienten, zum osmotischen Koeffizienten und zur Löslichkeit.

- eNRTL-Parameteranpassung: regressiert die Wechselwirkungsparameter von Wasser und Elektrolyt ( $\tau_{w,ca}$ , $\tau_{ca,w}$ ) und optional den Parameter der Nicht-Zufälligkeit $\alpha$ anhand derselben Datentypen.

##### Elektrolyt-Phasendiagramm

Das Hilfsprogramm Elektrolyt-Phasendiagramm zeichnet Löslichkeitskurven von Salzen und Diagramme des Flüssigphasengleichgewichts bei vom Benutzer vorgegebenen Temperaturen für binäre Salz/Wasser-Systeme und ausgewählte ternäre Systeme. Als Engine für die Aktivitätskoeffizienten können sowohl das eNRTL- als auch das Extended-UNIQUAC-Modell gewählt werden. In beiden Fällen liest das Hilfsprogramm die Parameterwerte direkt aus den JSON-Datenbanken der Erweiterung Electrolytes. Die Diagramme werden mit OxyPlot dargestellt und können als PNG-Bilder oder als kommagetrennte Tabellendaten zur Verwendung in externen Werkzeugen exportiert werden.

Typischer Arbeitsablauf:

1.  Wählen Sie das Aktivitätskoeffizientenmodell (eNRTL oder Extended UNIQUAC).

2.  Wählen Sie das gewünschte Salz (oder Salzpaar) aus der eingebauten Datenbank.

3.  Wählen Sie den Diagrammtyp (Löslichkeit über Temperatur, isothermes ternäres Diagramm, mittlerer Aktivitätskoeffizient über Molalität, osmotischer Koeffizient über Molalität).

4.  Legen Sie die Temperatur (oder den Temperaturbereich) und den Molalitätsbereich fest.

5.  Klicken Sie auf**Erzeugen** (***Generate***), um das Diagramm zu erstellen.

##### Extended-UNIQUAC-Parameteranpassung

Das Werkzeug Extended-UNIQUAC-Anpassung regressiert die Parameter des Extended-UNIQUAC-Modells anhand experimenteller Daten für ein einzelnes binäres Salz/Wasser-System bei einer einzelnen Temperatur. Jede Kombination der folgenden Datentypen kann gleichzeitig verwendet werden:

- Mittlerer ionischer Aktivitätskoeffizient $\gamma_{\pm}$ als Funktion der Molalität.

- Osmotischer Koeffizient $\phi$ als Funktion der Molalität.

- Löslichkeitsprodukt $K_{\mathrm{sp}}$ bei Sättigung (Residuum im logarithmischen Raum).

Der Benutzer gibt die Stöchiometrie des Salzes (Speziesnamen, Ladungen, stöchiometrische Koeffizienten), die UNIQUAC-Parameter $r$ und $q$ der Ionen, einen Basisdatensatz der Wechselwirkungsparameter und die Liste der Wechselwirkungspaare ein, die angepasst werden sollen (Basisenergie $u_{ij}^{0}$ und/oder Temperaturkoeffizient $u_{ij}^{T}$ , siehe Gl. $u_{ij}(T)=u_{ij}^{0}+u_{ij}^{T}(T-298.15)$ ). Die Messpunkte werden in einem tabellarischen Raster eingegeben, mit Gewichten für jeden Punkt und mit Kennzeichen, die angeben, welche der Größen $\gamma_{\pm}$ , $\phi$ und $K_{\mathrm{sp}}$ gelten.

Die Optimierung erfolgt mit einem Nelder-Mead-Simplex-Verfahren mit Schranken, das die Summe der quadrierten relativen Residuen über alle aktivierten Datentypen minimiert. Der Fortschritt wird in einem laufenden Protokoll angezeigt, und die experimentellen und berechneten Kurven von $\gamma_{\pm}$ und $\phi$ werden zusammen mit den Messpunkten nebeneinander dargestellt. Der Befehl **Sidecar speichern…** (*Save sidecar…*) schreibt die angepassten Parameter in eine vom Benutzer gewählte JSON-Datei (Sidecar), damit die mit DWSIM ausgelieferte kanonische Datenbank `ExtendedUNIQUAC_Parameters.json` nie überschrieben wird. Sidecar-Dateien kann das Stoffdatenpaket Extended UNIQUAC zur Laufzeit als Überschreibungen laden.

##### Anpassung der eNRTL-Parameter

Das eNRTL-Anpassungswerkzeug ist das Gegenstück des Extended-UNIQUAC-Werkzeugs für das Elektrolyt-NRTL-Modell und verwendet dieselbe Benutzeroberfläche sowie dieselben Konventionen für Löser, Diagramme und die Speicherung in Sidecar-Dateien. Die anpassbaren Parameter sind die beiden asymmetrischen Wechselwirkungsenergien zwischen Wasser und Elektrolyt $\tau_{w,ca}$ (Wasser um das Kation-Anion-Paar) und $\tau_{ca,w}$ (Ionenpaar um Wasser) sowie optional der Nichtzufälligkeitsparameter $\alpha$ . Basiswerte können über die Schaltfläche **Populate** aus der eingebauten Datenbank `ENRTL_Parameters.json` geladen werden. Startwerte, untere und obere Schranken sowie ein Kennzeichen, das angibt, ob der Parameter an der Regression beteiligt ist, kann der Benutzer jeweils selbst bearbeiten.

Wie beim Extended-UNIQUAC-Werkzeug ist die Zielfunktion die Summe der quadrierten relativen Residuen über die im Raster der Messdaten aktivierten Daten für $\gamma_{\pm}$ , $\phi$ und $K_{\mathrm{sp}}$ , die mit einem Nelder-Mead-Simplex-Verfahren mit Schranken minimiert wird. Die angepassten Parameter werden in eine JSON-Sidecar-Datei geschrieben, die das eNRTL-Stoffdatenpaket zur Laufzeit übernehmen kann.

