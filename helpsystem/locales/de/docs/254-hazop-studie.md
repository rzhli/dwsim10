# HAZOP-Studie

#### Überblick {#überblick-73}

Eine Gefahren- und Betriebsfähigkeitsstudie (HAZOP) geht eine Anlage Teil für Teil durch und fragt für jede Prozessgröße, was geschieht, wenn sie von der Auslegungsabsicht abweicht: mehr Druck, weniger Durchfluss, kein Füllstand, Rückfluss. Für jede Abweichung schreibt das Team die Ursachen, die Folgen, die Schutzmaßnahmen, die sie erkennen oder stoppen, das Risiko und die Empfehlungen auf. Die Methode ist in IEC 61882 \[1\] beschrieben, und die CCPS-Richtlinien \[2\] sowie der HAZOP-Leitfaden von Crawley und Tyler \[3\] beschreiben, wie ein Team sie durchführt.

Ein HAZOP-Team verbringt viel Zeit damit, Informationen zu kopieren, die bereits in der Simulation stehen: die Betriebsbedingungen jeder Leitung, die Regelkreise, die Alarmgrenzen, die Verriegelungen und die Sicherheitsventile. Die HAZOP-Studie von DWSIM geht von diesen Informationen aus. DWSIM schlägt die Knoten vor, schreibt die Ursachen, die es im Fließbild finden kann, mit ihren Schutzmaßnahmen auf und gibt jeder Ursache ihre Zahlen aus dem stationären Modell und, wenn das Fließbild ein dynamisches Setup hat, aus einem dynamischen Lauf. Das Team liest, korrigiert und ergänzt das Arbeitsblatt, stuft die Risiken ein und schreibt die Empfehlungen. Was das Programm oder der KI-Assistent vorschlägt, bleibt ein Entwurf, bis das Team es übernimmt.

Die HAZOP-Studie gehört zu DWSIM Patreon, Stufe 2 (Premium), in der klassischen Oberfläche und in der plattformübergreifenden Oberfläche. Sobald das Abonnement aktiv ist, erscheint in der Hauptmenüleiste ein Menü **Prozesssicherheit** (*Process Safety*) mit dem Eintrag **HAZOP-Studie** (*HAZOP Study*). Die Studien werden in der Simulationsdatei gespeichert, sodass sie mit dem Fließbild wandern, und ein Fließbild kann mehrere Studien enthalten. Die graue Zeile am unteren Rand des Fensters zeigt, wo die Studie steht: die Knoten, die Abweichungen ohne Ursache, die zu prüfenden Entwürfe, die Ursachen ohne Einstufung und die offenen Aktionen.

#### Die Studie und ihre Vorlage

Die Registerkarte **Studie** (*Study*) enthält den Namen der Studie, die Anlage, den Umfang, die Grundlage (den Auslegungsfall und seine Revision), das Team und die Sitzungen. **Neue Studie** (*New study*) startet eine Studie mit der Vorlage nach IEC 61882 auf Englisch, und die Liste **Vorlage** (*Template*) mit **Diese Vorlage verwenden** (*Use this template*) ändert sie. Eine Vorlage legt die Sprache der Studie, ihre Prozessparameter, die Leitwörter jedes Parameters, die Spalten des Arbeitsblatts und die Risikomatrix fest.

DWSIM liefert die Vorlage nach IEC 61882 auf Englisch und auf Portugiesisch aus. Sie enthält die elf Leitwörter aus IEC 61882:2016 (kein, mehr, weniger, sowohl als auch, teilweise, umgekehrt, anders als, früh, spät, vor, nach), zehn Parameter (Durchfluss, Druck, Temperatur, Füllstand, Zusammensetzung, Reaktion, Phase, Hilfsmedien, An- und Abfahren, Instandhaltung), die dreizehn Spalten des Standard- Arbeitsblatts und eine 5x5-Risikomatrix mit den Kategorien Niedrig, Mittel, Hoch und Sehr hoch. Ein Unternehmen kann die Vorlage kopieren, ändern und als JSON-Datei exportieren, die andere importieren. Sobald eine Studie Knoten hat, behält sie ihre Vorlage, weil die Abweichungen des Arbeitsblatts ihr folgen.



<a id="fig:hazop_study"></a>
![Die Registerkarte Studie der Beispielstudie: Details, Vorlage, Team und Sitzungen.](images/screens_hazop/hazop_en_01_study.png)

*Abbildung 1: Die Registerkarte Studie der Beispielstudie: Details, Vorlage, Team und Sitzungen.*



#### Knoten

**Knoten vorschlagen** (*Propose nodes*) teilt das Fließbild in Knoten auf. Jeder Knoten beginnt an einem Hauptanlagenteil (einem Behälter, Tank, einer Kolonne, einem Wärmeübertrager, Erhitzer oder Kühler, Reaktor, einer Pumpe, einem Verdichter oder Expander) und umfasst die Leitungen um ihn herum bis zu einer Grenze. Eine Grenze ist ein Regelventil, ein Ventil, dessen Druckverlust über einem Grenzwert liegt (standardmäßig 3 bar), ein Sicherheitsventil oder ein anderes Hauptanlagenteil. Das Ventil an einer Grenze gehört zum Knoten stromaufwärts, ein Mischer gehört zu dem Knoten, den er speist, und ein Teiler gehört zu dem Knoten, der ihn speist. Die Regler und die Instrumente gehören zum Knoten dessen, was sie messen, und DWSIM schreibt für jeden Knoten aus seinen Betriebsbedingungen eine Auslegungsabsicht.

Danach gestaltet das Team die Knoten. Es kann Knoten zusammenführen, aus einigen Objekten eines anderen einen neuen Knoten bilden (**Aus diesen einen Knoten bilden**), sie umbenennen, ihre Auslegungsabsicht und Farbe ändern und Objekte hinzufügen oder entfernen. Die Objekte des Fließbilds, die in keinem Knoten sind, werden unter dem Knotenraster aufgelistet. Wenn ein Knoten ausgewählt ist, erscheint er in seiner Farbe im 2D-Fließbild, im 3D-Fenster (**In 3D anzeigen**) und im R&I-Fließbild (**P&ID des Knotens**, das CADCraft mit jedem Knoten in seiner Farbe und Nummer zeichnet).

Unter den Objekten hat die Registerkarte Knoten die Auslegungsgrenzen der Ausrüstung des Knotens. Bis das Team die Werte der Datenblätter einträgt, schätzt DWSIM sie als das 1.1-fache des Betriebsdrucks (mindestens 1 bar darüber) und die Betriebstemperatur plus 25 °C und kennzeichnet sie als Schätzwerte. Unter den Auslegungsgrenzen gibt das Raster der manuellen Isolierung die Ventile an, an denen der Feldbediener den Knoten isolieren kann, und den Weg zu jedem (Abschnitt [Manuelle Isolierung und das 3D-Fenster](#sec:hazop_3d)).



<a id="fig:hazop_nodes"></a>
![Die Registerkarte Knoten mit der Gasleitung von V-100, einem Knoten, den das Team aus dem Knoten V-100 gebildet hat.](images/screens_hazop/hazop_en_03_gas_node.png)

*Abbildung 2: Die Registerkarte Knoten mit der Gasleitung von V-100, einem Knoten, den das Team aus dem Knoten V-100 gebildet hat.*



#### Abweichungen, Ursachen und Schutzmaßnahmen

**Aus dem Modell vorschlagen** (*Suggest from the model*) in der Registerkarte Arbeitsblatt füllt die Abweichungen des Knotens aus der Vorlage aus und fügt die Ursachen hinzu, die das Modell per Regel finden kann:

- ein Regelventil, das in geschlossener oder offener Stellung ausfällt, klemmt oder durchlässt, am Gas- oder Flüssigkeitsaustritt eines Behälters oder an seinem Zulauf;

- ein Handventil, das irrtümlich geschlossen oder zu weit geöffnet wird;

- ein Ventil des Knotens stromaufwärts, das offen ausfällt und Gas in den Knoten durchblasen lässt;

- eine Pumpe oder ein Verdichter, die stehen bleiben, was auch Rückfluss mit sich bringt;

- der Verlust der Kühlung oder Heizung in einem Kühler oder Erhitzer sowie Verschmutzung oder ein Rohrleck in einem Wärmeübertrager;

- ein Regelkreissensor, der zu niedrig oder zu hoch misst, wodurch der Regler sein Ventil in die falsche Richtung bewegt;

- eine Änderung des Feeds, der Ausfall der Instrumentenluft oder der Energieversorgung und ein Lachenbrand unter jedem Behälter.

Jede Ursache kommt mit den Schutzmaßnahmen, die das Fließbild für ihre Abweichung enthält: die Alarme H, HH, L und LL der Messgeräte, die Regler, die Verriegelungen des Bedienertrainingssimulators (*Operator Training Simulator*) und die Sicherheitsventile. Eine Schutzmaßnahme, die von dem ausgefallenen Objekt abhängt, bleibt unberücksichtigt. Die Messgeräte, die einen Knoten überwachen, sind seine eigenen und jedes Messgerät, das eines seiner Objekte oder ein damit verbundenes Objekt misst, sodass ein Drucktransmitter eines Behälters den Behälter weiterhin schützt, wenn das Team ihn in den Knoten der Gasleitung des Behälters legt. Zum Beispiel zählt eine Verriegelung, die dasselbe Ventil schließt, das offen ausgefallen ist, nicht, und ein Regler schützt nicht vor dem Ausfall seines eigenen Ventils oder seines eigenen Sensors.

Die Ursachen des Modells kommen als Entwürfe in Kursivschrift mit der Quelle “Modell” herein. Das Team übernimmt sie einzeln (**Übernehmen**) oder alle auf einmal (**Alle Entwürfe übernehmen**), entfernt diejenigen, die nicht zutreffen, bearbeitet ihren Text und fügt eigene Ursachen hinzu, die die Regeln nicht sehen können: menschliches Versagen, Instandhaltung, Korrosion, äußere Ereignisse, die Gefahren der Stoffe. Eine Abweichung, die auf den Knoten nicht zutrifft, kann als solche markiert werden, und das Arbeitsblatt blendet sie aus.

Die Schaltflächen über dem Arbeitsblatt bilden vier Gruppen: **Modell** für das, was DWSIM berechnet (**Aus dem Modell vorschlagen**, **Mit dem Modell quantifizieren** und **Dynamischer Lauf...**), **Ursachen** für das, was das Team mit den Zeilen macht (**Ursache hinzufügen**, **Ursache entfernen** und **Nicht zutreffend**), **Entwürfe** für die Ursachen, die die Regeln geschrieben haben, und **Assistent** für die Vorschläge des KI-Assistenten.

#### Stationäre Quantifizierung

**Mit dem Modell quantifizieren** (*Quantify with the model*) gibt jeder Ursache des Knotens ihre Zahlen aus dem stationären Modell. Die Ergebnisse gehen in die Spalte Modellergebnis und in den Bericht.

Blockierter Austritt:  
Der Behälter kann den höchsten Druck stromaufwärts erreichen (den Ausgleichsdruck), den die Studie mit seinem Auslegungsdruck vergleicht. Wenn der Druck über den Auslegungsdruck steigt, ist die Abblaselast der Durchfluss der blockierten Leitung, und DWSIM dimensioniert die Öffnung nach API 520 Teil I \[4\] für den Ansprechdruck bei 10 % Überdruck. Bei einem Flüssigkeitsaustritt gibt die Studie außerdem die Zeit an, die der Füllstand braucht, um die Oberkante des Behälters zu erreichen.

Ventil ganz offen:  
Der Durchfluss ergibt sich aus dem Kv des Ventils mit den Gleichungen von IEC 60534-2-1 \[6\]. Am Flüssigkeitsaustritt eines Behälters bläst das Gas in den Behälter stromabwärts durch, und die Studie gibt den Gasdurchfluss an, das Wievielfache er vom normalen Gasdurchfluss dieses Behälters ist, und die Abblaselast, wenn der Druck stromaufwärts über seinem Auslegungsdruck liegt.

Verlust der Kühlung oder Heizung:  
DWSIM löst das Fließbild erneut mit der Leistung null, gibt die Austrittstemperatur vorher und nachher an und stellt das Fließbild wieder her, wie es war.

Lachenbrand:  
Der Wärmeeintrag auf die benetzte Fläche des Behälters und die Abblaselast folgen API 521 \[5\].

#### Dynamische Läufe

Wenn das Fließbild einen Dynamikplan mit einem Integrator hat, führt **Im dynamischen Modell ausführen** (*Run in the dynamic model*) jede Ursache des Knotens im dynamischen Modell aus, über die Sitzung des Bedienertrainingssimulators, während der Bediener nicht eingreift. **Dynamischer Lauf...** in der Gruppe Modell über dem Arbeitsblatt zeigt die Einstellungen der Läufe. Sie wählen den Plan, den gespeicherten Zustand, von dem die Läufe ausgehen, die Dauer jedes Laufs (standardmäßig 30 min), wann der Fehler beginnt (standardmäßig 1 min) und die Zeit, die der Bediener braucht, um auf einen Alarm zu reagieren (standardmäßig 10 min). Jeder Fehler läuft einmal, auch wenn sich mehrere Abweichungen ihn teilen, und die Anlage kehrt nach jedem Lauf in ihren Zustand zurück.

Der Lauf zeichnet die Alarme und die Abschaltungen mit ihren Zeiten auf. Die Prozesssicherheitszeit einer Abweichung reicht von ihrem ersten Alarm (H oder L) bis zu ihrer Grenze, die der Alarm HH oder LL oder eine Abschaltung ist, deren Bedingung dieselbe Größe überwacht. Das Arbeitsblatt markiert die Ursachen rot, bei denen diese Zeit kürzer ist als die Reaktionszeit des Bedieners, sowie die Ursachen, deren Grenze ohne einen Alarm davor eintritt. Beim klemmenden Füllstandventil LV-100 der zweistufigen Trennanlage erreicht der Füllstand H bei 17:05 und HH bei 27:00 des Laufs: Der Bediener hat 9.9 Minuten, weniger als die 10 Minuten der Reaktionszeit.



<a id="fig:hazop_dynamic"></a>
![Das Arbeitsblatt des Knotens V-100 mit dem Ergebnis eines dynamischen Laufs.](images/screens_hazop/hazop_en_05_worksheet_dynamic.png)

*Abbildung 3: Das Arbeitsblatt des Knotens V-100 mit dem Ergebnis eines dynamischen Laufs.*



#### Manuelle Isolierung und das 3D-Fenster {#sec:hazop_3d}

Das Raster der manuellen Isolierung der Registerkarte Knoten listet die Ventile auf, an denen der Feldbediener den Knoten isolieren kann: seine Handventile, die Bypassstation jedes Regelventils und die Ventile, die nur im 3D-Feld existieren. Für jedes gibt es den Weg vom Kontrollraum an. Sobald das 3D-Fenster für das Fließbild geöffnet wurde, meldet es die Türen seiner Kontrollräume, und DWSIM schätzt den Weg als kürzesten Pfad entlang der Achsen der Anlage von der nächsten Tür aus mit 1.2 m/s. Wenn jemand im Feldbedienermodus des 3D-Fensters von der Tür zu einem Ventil im Feld geht und es dreht, misst das Fenster die Zeit des Weges, und diese Zeit ersetzt den Schätzwert.

Sobald der Weg bekannt ist, erhält jede Ursache des Modells eine Schutzmaßnahme “Manuelle Isolierung”, die angibt, was der Feldbediener tut (den Bypass eines klemmenden Ventils öffnen, die Absperrventile eines offen ausgefallenen Ventils schließen, ein Handventil schließen oder öffnen) und wie lange der Weg dauert. Der dynamische Lauf vergleicht den Weg plus eine Minute Vorbereitung mit der Zeit, die der Prozess erlaubt: die Prozesssicherheitszeit oder die Zeit vom Fehler bis zur Grenze, wenn davor kein Alarm kommt.

Wenn eine Zeile des Arbeitsblatts ausgewählt ist, setzt das 3D-Fenster Markierungen über den Ort der Folge (den Behälter, dessen Füllstand oder Druck seine Grenze erreicht), die Entlastungsstelle, das ausfallende Objekt und das Ventil der manuellen Isolierung mit seinem Weg.



<a id="fig:hazop_3d"></a>
![Das 3D-Fenster mit dem Knoten V-100 in seiner Farbe und den Markierungen des klemmenden LV-100: die Füllstandsgrenze von V-100 und die Ursache mit dem Weg zum Bypass von LV-100.](images/screens_hazop/hazop_3d_pins.jpg)

*Abbildung 4: Das 3D-Fenster mit dem Knoten V-100 in seiner Farbe und den Markierungen des klemmenden LV-100: die Füllstandsgrenze von V-100 und die Ursache mit dem Weg zum Bypass von LV-100.*



#### Einstufungen, Empfehlungen und Aktionen

Jede Ursache hat einen Schweregrad und eine Wahrscheinlichkeit vor den Empfehlungen und noch einmal danach, und die Matrix der Vorlage gibt die Risikokategorie jedes Paares an. Das Arbeitsblatt färbt die Risikozellen nach Kategorie. Jede Zeile der Spalte Empfehlungen wird zu einer Aktion mit einer Nummer, einem Verantwortlichen, einem Fälligkeitsdatum, einem Status (offen, in Arbeit, abgeschlossen) und einer Antwort. Die Registerkarte **Aktionen** (*Actions*) listet sie mit Filtern nach Knoten, Risiko und Status auf, und die Registerkarte **Risiko- matrix** zählt die Ursachen in jeder Zelle der Matrix, vor und nach den Empfehlungen.



<a id="fig:hazop_actions"></a>
![Die Aktionsliste der Beispielstudie.](images/screens_hazop/hazop_en_06_actions.png)

*Abbildung 5: Die Aktionsliste der Beispielstudie.*





<a id="fig:hazop_matrix"></a>
![Die Risikomatrix der Beispielstudie vor und nach den Empfehlungen.](images/screens_hazop/hazop_en_07_matrix.png)

*Abbildung 6: Die Risikomatrix der Beispielstudie vor und nach den Empfehlungen.*



#### Berichte

**Bericht exportieren** (*Export report*) schreibt in einen Ordner den Bericht in Word und in PDF, die Excel-Arbeitsmappe mit der Studie, ein Blatt je Knoten und die Aktionsliste, die Aktionsliste allein und die R&I-Fließbilder mit den Knoten in ihren Farben (eines mit allen Knoten und eines je Knoten). Der Bericht enthält die Details der Studie, das Team und die Sitzungen, die Vorlage, ein Bild des Fließbilds mit den Knoten, ein Arbeitsblatt je Knoten mit den Zahlen des Modells, die Szenarien der dynamischen Läufe nach Fehler gruppiert mit ihren Verläufen, die Risikomatrix und die Aktionsliste. Wenn der KI-Assistent Elemente in die Studie eingebracht hat, endet der Bericht mit ihnen und mit der Antwort des Teams auf jedes (Abschnitt [Hinweise und Prüfungen](#sec:hazop_hints)). **Dokumentformular...** (*Document form...*) wählt das Formular des Berichts, Petrobras N-381 oder ISO 7200, und füllt seine Felder aus (Abschnitt [Dokumentformulare](247-zeichnungen-mit-cadcraft.md#sec:document_forms)).

Die HAZOP-Studien gehen auch in den Simulationsbericht. Wenn das Fließbild eine HAZOP-Studie hat und das Abonnement Premium ist, bietet das Fenster Bericht des Menüs Ergebnisse den Abschnitt **HAZOP-Studie** (*HAZOP Study*) an, in dem Sie die Studien ankreuzen, die der Bericht enthält. Der Abschnitt wird mit den anderen Abschnitten des Berichts geschrieben, als PDF, Word, Excel oder HTML.

#### Der KI-Assistent

Der KI-Assistent von DWSIM hat Werkzeuge für die HAZOP-Studie. Er liest die Studie, die Knoten und die Zahlen des Modells und entwirft, was die Regeln nicht sehen können. Eine Ursache, die der Assistent hinzufügt, kommt als Entwurf mit der Quelle “Assistent” herein. Bei einer Ursache, die das Arbeitsblatt bereits hat, wartet das, was der Assistent vorschlägt (Folgen, Schutzmaßnahmen, Empfehlungen und Einstufungen), in dieser Ursache, bis das Team auf **Vorschlag übernehmen** (*Accept proposal*) oder **Vorschlag ablehnen** klickt.

#### Hinweise und Prüfungen {#sec:hazop_hints}

Das HAZOP-Fenster hat neben seinen Registerkarten ein Feld **Hinweise** (*Hints*). Wenn eine Zeile des Arbeitsblatts oder der Knotenliste offene Hinweise hat, erscheint in ihrem Kopf eine Glühbirne: gelb für Information, orange, wenn einer der Hinweise eine Warnung ist. Das Feld zeigt die Hinweise der ausgewählten Zeile (der Ursache, ihrer Abweichung und ihres Knotens) oder der gesamten Studie in den Registerkarten ohne Auswahl. Die Schaltfläche **Hinweise** oben zählt die offenen Hinweise und blendet das Feld aus oder ein, und die Liste über den Hinweisen zeigt alle, nur die Warnungen oder nur die vom Assistenten. Wenn das Team einen Hinweis auswählt, zeigt das Feld seinen Text, seinen Beleg und seine Herkunft, und drei Schaltflächen beantworten ihn: **Übernehmen** (oder **Den Vorschlag übernehmen**, was den Vorschlag des Hinweises in die Ursache schreibt), **Zurückstellen** und **Zeile anzeigen**.

##### Die Prüfungen von DWSIM

DWSIM prüft die Studie bei jeder Änderung selbst, ohne den KI-Assistenten und ohne Kosten. Die Prüfungen finden:

- eine Schutzmaßnahme, die das ausgefallene Objekt braucht, oder einen Alarm oder eine Abschaltung, die denselben Transmitter lesen wie der ausfallende Regelkreis;

- einen Alarm, der dem Bediener vor der Abschaltung, der Entlastung oder der Auslegungsgrenze weniger Zeit lässt als die Reaktionszeit des Bedieners der Studie;

- einen Spitzendruck über dem Auslegungsdruck ohne Entlastungseinrichtung;

- übernommene Ursachen ohne Einstufung, hohe Risiken ohne Empfehlung und Einstufungen nach den Empfehlungen, die schlechter sind als vorher;

- Abweichungen ohne Ursachen und Knoten mit nur Anlagenursachen;

- Auslegungsgrenzen, die noch Schätzwerte sind;

- Aktionen ohne Verantwortlichen oder Fälligkeitsdatum, überfällige oder vage formulierte.

Ein Befund kann nicht übernommen werden. Er verschwindet, wenn das Team die Studie ändert oder wenn das Team ihn zurückstellt, weil es ihm nicht zustimmt.

##### Prüfungen durch den Assistenten

Die Schaltflächen **Diesen Knoten prüfen** (*Review this node*), **Was fehlt?** und **Diese Rangfolge hinterfragen** senden eine Anfrage zum ausgewählten Knoten oder zur ausgewählten Ursache an den KI-Assistenten, der sich im Fließbild mit der Anfrage als Frage des Benutzers öffnet. Der Assistent liest die Befunde von DWSIM und das Arbeitsblatt und schreibt seine Punkte als Hinweise in das Feld, jeden mit seinem Beleg und, bei einer Ursache, mit einem optionalen Vorschlag. Seine Hinweise gehen nur dann in die Studie ein, wenn das Team sie übernimmt.

Die Tiefe der Prüfung richtet sich nach dem KI-Modell. Ein Modell auf dem Computer des Benutzers mit weniger als 30 Milliarden Parametern prüft in der einfachen Tiefe: Es erklärt die Befunde von DWSIM im Chat und schreibt höchstens zwei Hinweise ohne Vorschläge. Ein größeres lokales Modell oder ein gehostetes Modell (Claude, GPT, Gemini) prüft in der vollen Tiefe: Es liest außerdem die Alarme und Modellergebnisse des Knotens, durchsucht seine Wissensbasis nach der Checkliste der Ausrüstung, den Kriterien der unabhängigen Schutzschichten und den Ursachen durch menschliches Versagen und Instandhaltung und schreibt Hinweise mit Vorschlägen. Die Einstellungsseite des Assistenten hat die Option **Safety review depth**, um die Tiefe festzulegen.

Für die Ursache “LV-100 fällt geschlossen aus” des Beispiels schrieb eine volle Prüfung mit claude-opus-5-5 vier Hinweise (Abbildung [7](#fig:hazop_hints)). Der erste besagt, dass der manuelle Bypass von LV-100 nicht als unabhängige Schutzschicht zählen kann, weil im dynamischen Lauf kein Alarm den Bediener dorthin ruft. Der zweite besagt, dass die Folgen die 37.1 bar g des Laufs auslassen. Der dritte schlägt die Einstufungen 4D vorher und 4B nachher vor, mit einer Abschaltung bei sehr hohem Füllstand und einem Sicherheitsventil. Der vierte besagt, dass LIC-100 und die Füllstandsalarme denselben Transmitter lesen.



<a id="fig:hazop_hints"></a>
![Die Hinweise zur Ursache “LV-100 fällt geschlossen aus”: die Befunde von DWSIM (gelb und orange) und die Prüfung des KI-Assistenten (blau).](images/screens_hazop/hazop_en_08_hints.png)

*Abbildung 7: Die Hinweise zur Ursache “LV-100 fällt geschlossen aus”: die Befunde von DWSIM (gelb und orange) und die Prüfung des KI-Assistenten (blau).*



##### Die vorläufige Gefahrenanalyse

Das Fenster der vorläufigen Gefahrenanalyse (PrHA, auf Portugiesisch APR) hat dasselbe Feld, mit den Glühbirnen an den Zeilen seines Arbeitsblatts und an den Gebäuden seiner Platzierung. Seine Prüfungen finden ein belegtes Gebäude, das die Platzierung zu verstärken oder zu verlegen verlangt, während die Empfehlungen des Arbeitsblatts es nicht nennen, jeden Sammelplatz innerhalb der Gefahrenzone eines Szenarios, einen größten Brand, der mehr Wasser braucht, als die Löschwasserentnahmestellen liefern, Kategorien nach den Empfehlungen, die schlechter als vorher oder ohne Notiz niedriger sind, eine Zeile mit dem höchsten Schweregrad ohne eine Empfehlung, die das Inventar isoliert, Kategorien des Teams, die zwei oder mehr Stufen von denen von DWSIM abweichen, und HAZOP-Empfehlungen für einen Knoten, den die PrHA-Zeilen nicht erwähnen. Ein Hinweis des Assistenten zu einer Zeile kann eine Änderung an ihr enthalten, die DWSIM in die Zeile schreibt, wenn das Team sie übernimmt.

##### Der Nachweis im Bericht

Wenn die Studie Elemente vom Assistenten enthält, endet der Bericht mit einem Abschnitt **Von der KI unterstützte Elemente** (*Items assisted by the AI*). Er listet jede Ursache, die der Assistent entworfen hat, jeden Vorschlag und jeden Hinweis, den er geschrieben hat, mit dem Modell, dem Datum und der Antwort des Teams (übernommen, zurückgestellt oder wartet auf das Team), sowie die Befunde der Prüfungen von DWSIM, die das Team zurückgestellt hat, auf. Die HAZOP-Arbeitsmappe und die PrHA-Arbeitsmappe haben dieselbe Liste in einem Blatt, und in den Arbeitsblättern tragen die Ursachen, die der Assistent entworfen hat, die Kennzeichnung (KI).

#### Beispiel: die zweistufige Trennanlage

Die Tutorials von DWSIM enthalten eine Beispielstudie der zweistufigen Trennanlage aus dem Kurs Bedienertraining (*Operator Training*) in der Datei `hazop_two_stage_separation.dwxmz`, die dieselbe Studie auf Englisch und auf Portugiesisch enthält. Ein Feed von 10800 kg/h gelangt über das Handventil FV-100 mit 30 bar in den Abscheider V-100. PIC-100 hält den Druck von V-100 mit PV-100 am Gasaustritt, und LIC-100 hält seinen Füllstand mit LV-100, das die Flüssigkeit in den Abscheider V-200 mit 8 bar entspannen lässt.

DWSIM schlug zwei Knoten vor, V-100 und V-200, und das Team bildete aus dem Knoten V-100 einen dritten für die Gasleitung (Ströme 3 und 4, PV-100 und sein Regelkreis). Das Modell fand 55 Ursachen in den drei Knoten, und das Team fügte zwei hinzu: einen Hydratpfropfen in der Gasleitung an einem kalten Tag und den Ablass von V-100, der nach der Instandhaltung offen geblieben ist. Eine Tür des Kontrollraums wurde 25 m und 20 m von der Ecke der Anlage entfernt platziert, und ein Weg zum Bypass von LV-100 wurde im Feld mit 96 s gemessen. Tabelle [1](#tab:hazop_example) gibt einige der Zahlen der Studie an.



<a id="tab:hazop_example"></a>



| **Ursache** | **Was das Modell liefert** |
|:---|:---|
| PV-100 fällt geschlossen aus | V-100 kann 44 bar g erreichen, über seinem Auslegungsdruck von 31.9 bar g (geschätzt); eine Abblaselast von 1.13 t/h braucht 0.07 in$^2$ (API 520, Öffnung D). PIT-100 erreicht H bei 02:25 und HH bei 03:40 des Laufs, und die Hochdruckabschaltung greift bei 03:45 ein: 1.3 min für den Bediener. |
| LV-100 fällt offen aus | 2.62 t/h Gas blasen in V-200 durch, das 3.9-Fache seines normalen Gasdurchflusses; V-200 würde 0.596 in$^2$ (Öffnung H) bei 8 bar g brauchen. LIT-100 erreicht L bei 04:45 und LL bei 06:55, und die Niedrigfüllstandsabschaltung greift bei 07:00 ein. |
| LV-100 klemmt | LIT-100 erreicht H bei 17:05 und HH bei 27:00: 9.9 min, weniger als die 10 min Reaktionszeit des Bedieners. Der Feldbediener öffnet den Bypass von LV-100 in etwa 2.6 min (der gemessene Weg plus 1 min). |
| LV-100 fällt geschlossen aus | Der Füllstand von V-100 erreicht die Oberkante in etwa 15 min (4.2 m$^3$ frei bei 16.3 m$^3$/h). |
| Lachenbrand unter V-100 | 8.3 m$^2$ benetzte Fläche nehmen 245 kW auf; eine Abblaselast von 2.8 t/h braucht 0.158 in$^2$ (API 521 und API 520, Öffnung E). |

Tabelle 1: Zahlen der Beispielstudie aus dem stationären und dem dynamischen Modell.



Das Team stufte acht Ursachen ein. Vor den Empfehlungen waren sechs davon Hoch und zwei Mittel; mit den umgesetzten Empfehlungen sind alle acht Mittel. Der Bericht der Beispielstudie (60 Seiten) wird mit den Tutorials veröffentlicht, zusammen mit der Excel-Arbeitsmappe.

#### Einschränkungen

- Die Regeln finden nur die Ursachen, die das Fließbild zeigen kann (Ausrüstung, Ventile, Instrumente und Hilfsmedien). Menschliches Versagen, Instandhaltung, Korrosion, äußere Ereignisse und die Gefahren der Stoffe bleiben dem Team und dem KI-Assistenten überlassen.

- Die stationären Zahlen eines blockierten Austritts sind Schätzwerte einer Entlastungsstudie: der höchste Druck stromaufwärts des Behälters und der Durchfluss der blockierten Leitung. Die dynamischen Läufe liefern die Zeiten, und sie brauchen einen Dynamikplan mit einem Integrator.

- Die Auslegungsgrenzen sind Schätzwerte, bis das Team die Werte der Datenblätter einträgt.

- Die Hinweise des KI-Assistenten sind so gut wie das Modell, das sie schreibt. Ein kleines lokales Modell erklärt die Befunde von DWSIM, und das Team wägt einen Hinweis wie jeden anderen Beitrag zur Studie ab.

- Die Schätzung des Wegs folgt den Achsen der Anlage und kennt die Hindernisse zwischen der Tür und dem Ventil nicht; ein im Feld gemessener Weg ist die bessere Zahl.

#### Literatur

IEC 61882:2016, Hazard and operability studies (HAZOP studies), Application guide, International Electrotechnical Commission, Geneva, 2016.

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3rd ed., Wiley/AIChE, New York, 2008.

F. Crawley, B. Tyler, HAZOP: Guide to Best Practice, 3rd ed., Elsevier, Amsterdam, 2015.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10th ed., American Petroleum Institute, Washington, 2020.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

IEC 60534-2-1:2011, Industrial-process control valves, Part 2-1, Flow capacity, Sizing equations for fluid flow under installed conditions, International Electrotechnical Commission, Geneva, 2011.

