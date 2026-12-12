# Was konvertiert wird

#### Grundoperationen

Die Tabellen führen die Einheiten jedes Simulators auf, für die es eine Entsprechung gibt. Alles andere wird zu einem Platzhalter.

###### Aspen Plus







| **Aspen-Plus-Block** | **DWSIM-Objekt** (*DWSIM object*) |
|:---|:---|
| Mixer, FSplit | Mischer, Teiler |
| Heater | Erhitzer oder Kühler. Zwei Erhitzer, die durch einen Wärmestrom verbunden sind, werden zu einem Wärmeübertrager. |
| Flash2, Flash3 | Abscheidebehälter |
| Valve, Pump, Compr | Ventil, Pumpe, Verdichter oder Expander |
| HeatX | Wärmeübertrager |
| RadFrac | Destillationskolonne oder Absorptionskolonne |
| RStoic | Umsatzreaktor |
| RYield | Umsatzreaktor, wobei die Reaktionen von Hand einzugeben sind: Der Block liefert Ausbeuten und keine Stöchiometrie |
| REquil | Gleichgewichtsreaktor |
| RGibbs | Gibbs-Reaktor |
| RPlug, RCSTR | PFR, CSTR, mit Potenzansatz-Kinetik |
| Sep | Komponentenseparator |



###### Aspen HYSYS







| **HYSYS-Operation** | **DWSIM-Objekt** (*DWSIM object*) |
|:---|:---|
| Mixer, Tee | Mischer, Teiler |
| Valve, Pump, Compressor, Expander | dasselbe Objekt |
| Cooler, Heater, Heat Exchanger | Kühler, Erhitzer, Wärmeübertrager |
| Separator, 3-Phase Separator, Tank | Abscheidebehälter |
| Conversion, Equilibrium and Gibbs Reactor | derselbe Reaktor, mit den Reaktionen seines Satzes |
| Plug Flow Reactor, CSTR | PFR, CSTR, mit ihrer Größe |
| Component Splitter | Komponentenseparator |
| Distillation, Absorber, Reboiled and Refluxed Absorber | Destillationskolonne oder Absorptionskolonne |
| Recycle | ein Recycle-Block von DWSIM am selben Strom |
| Sub-flowsheet (template) | seine Einheiten, auf das Hauptfließbild hochgezogen |



###### AVEVA Process Simulation







| **AVEVA-Modell** | **DWSIM-Objekt** (*DWSIM object*) |
|:---|:---|
| Source, Sink | die Zulauf- und Produktströme selbst |
| Mix, Split, Header | Mischer, Teiler |
| Valve, Pump, Compressor, Expander, Turbine, Pipe | Ventil, Pumpe, Verdichter, Expander |
| HX, HXU, HXTR | Erhitzer, Kühler oder Wärmeübertrager |
| Drum, Separator | Abscheidebehälter |
| CompSplit | Komponentenseparator |
| Column | Destillationskolonne oder Absorptionskolonne |
| CNVR, EQR, GMR | Umsatz-, Gleichgewichts- und Gibbs-Reaktor |
| PFR, CSTR | PFR, CSTR, mit ihrer Größe |



###### COCO







| **COCO-Einheit** | **DWSIM-Objekt** (*DWSIM object*) |
|:---|:---|
| Mixer, Splitter, Heater/Cooler, Flash, Valve, Pump, Compressor, Expander, Heat Exchanger, Compound Splitter | dasselbe Objekt |
| Fixed Conversion Reactor, Gibbs Reactor, PFR, CSTR | derselbe Reaktor |
| ChemSep column | Destillationskolonne oder Absorptionskolonne |
| Flowsheet unit operation | seine Einheiten, auf das Hauptfließbild hochgezogen |



###### CHEMCAD







| **CHEMCAD-Einheit** | **DWSIM-Objekt** (*DWSIM object*) |
|:---|:---|
| Mixer (MIXE), Divider (DIVI) | Mischer, Teiler |
| Flash (FLAS) | Abscheidebehälter |
| Valve (VALV), Pump (PUMP) | dasselbe Objekt |
| Compressor (COMP), Expander (EXPN) | Verdichter oder Expander |
| Heat Exchanger (HTXR) | Erhitzer, Kühler oder Wärmeübertrager |
| Fired Heater (FIRE) | Erhitzer |
| SCDS- und Tower-Kolonnen (TOWR) | Destillationskolonne oder Absorptionskolonne |
| Equilibrium Reactor (EREA) | Umsatzreaktor oder Gleichgewichtsreaktor |
| Gibbs Reactor (GIBS) | Gibbs-Reaktor |



Eine CHEMCAD-Simulation wird mit ihren Ergebnissen gespeichert, sodass die Ströme des importierten Fließbildes mit diesen verglichen werden. Regler und Stromverweise werden als nicht konvertiert aufgeführt.

###### PRO/II







| **PRO/II-Einheit** | **DWSIM-Objekt** (*DWSIM object*) |
|:---|:---|
| Mixer, Splitter | Mischer, Teiler |
| Flash | Abscheidebehälter |
| Valve, Pump, Compressor, Expander | dasselbe Objekt |
| HX | Erhitzer, Kühler oder Wärmeübertrager |
| Column | Destillationskolonne oder Absorptionskolonne |



#### Stoffdatenpakete

Die Berechnungsmethode der Quelle wird in das DWSIM-Paket übersetzt, das ihr entspricht. Peng-Robinson, Soave-Redlich-Kwong, NRTL, UNIQUAC, Wilson, UNIFAC, Chao-Seader, Grayson-Streed und die Dampftafeln gehen auf das Paket mit demselben Namen. Eine Variante einer Methode (eine modifizierte Alpha-Funktion, eine eigene Mischungsregel, ein anderes Modell der Dampfphase) geht auf das Standardpaket und wird als näherungsweise gekennzeichnet. Amin- und Sauergaspakete gehen auf das Paket CO2 Capture, Sauerwassermethoden auf Saures Wasser (*Sour Water*), Glykolpakete auf Glycol (NRTL) und Elektrolytmethoden auf Elektrolyt-NRTL (*Electrolyte NRTL*). Diese Pakete erfordern die Mitgliedsstufe, die sie enthält.

Wechselwirkungsparameter werden ausgelassen: DWSIM verwendet die Werte seiner eigenen Datenbanken, und die Seite Erstellen sagt, wie viele Parameter die Quelldatei hatte. Prüfen Sie nach dem Import die binären Parameter der Paare, die für den Prozess wichtig sind.

#### Logische Operationen

Designspezifikationen, Rechenblöcke, Tabellenblätter, Set- und Adjust-Operationen sowie Regler werden auf der Seite Einheiten als nicht konvertiert aufgeführt, zusammen mit dem, was jede davon in der Quelle tut. Der Wert, den eine solche Operation gefunden hat, steht meist schon in der Datei, nämlich als Spezifikation der Einheit, auf die sie wirkt, sodass sich das importierte Fließbild im selben Punkt löst. Damit DWSIM einer Änderung so folgt wie die Quelle, fügen Sie nach dem Import eine Anpassung, einen Spezifikationsblock oder ein Skript hinzu.

