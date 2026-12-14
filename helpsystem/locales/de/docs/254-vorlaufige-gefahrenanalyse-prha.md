# Vorläufige Gefahrenanalyse (PrHA)

#### Überblick {#überblick-73}

Eine vorläufige Gefahrenanalyse (PrHA, in Brasilien APR genannt) fragt, was in der Anlage gelagert wird, wie es austreten kann und was mit den Menschen, den Gebäuden und den Anlagen in der Umgebung geschieht, wenn es austritt. Jede Zeile ihres Arbeitsblatts ist eine Unfallhypothese: ein Leck bestimmter Größe an einem bestimmten Anlagenteil mit seinen Ursachen, der Art, wie das Bedienpersonal es erkennt, seinen Auswirkungen, seiner Häufigkeit, seiner Schwere und dem Risiko, das sich aus beiden ergibt. Die CCPS-Richtlinien \[1\] beschreiben die Methode.

Ein PrHA-Team füllt die Auswirkungen und die Häufigkeiten üblicherweise aus Erfahrung aus. Die PrHA von DWSIM berechnet sie aus dem Fließbild. Sie übernimmt den Inhalt und die Bedingungen jedes Behälters und jeder Leitung aus der Simulation, öffnet die Standardlecks in ihnen, führt die Freisetzungs- und die Auswirkungsmodelle aus und schreibt das Arbeitsblatt aus den Ergebnissen. Wenn das Fließbild ein 3D-Anlagenmodell hat, kennt DWSIM die Position jedes Anlagenteils und gibt daher auch an, welche Gebäude eine Auswirkung erreicht, welche Bereiche explosionsgefährdet sind, ob das Löschwasser jedes Anlagenteil erreicht und ob die Menschen die Anlage zu Fuß verlassen können. Das 3D-Fenster zeigt jedes dieser Ergebnisse über der Anlage. Alles, was DWSIM vorschlägt, ist ein Entwurf: Das Team liest das Arbeitsblatt, ändert, womit es nicht einverstanden ist, und priorisiert die Empfehlungen.

Die PrHA ist Teil von DWSIM Patreon, Stufe 2 (Premium), in der klassischen Oberfläche und in der plattformübergreifenden Oberfläche. Sobald das Abonnement aktiv ist, enthält das Menü **Prozesssicherheit** (*Process Safety*) den Eintrag **Vorläufige Gefahrenanalyse (PrHA)** (*Preliminary Hazard Analysis (PrHA)*). Ein Fließbild enthält eine PrHA, die in der Simulationsdatei gespeichert wird. DWSIM speichert die PrHA jedes Mal im Fließbild, wenn das Team sie ändert, und **Speichern** (*Save*) oben tut dasselbe auf Anforderung; die Simulationsdatei muss trotzdem gespeichert werden, damit die PrHA erhalten bleibt. Das Fenster und die Texte, die DWSIM in die Studie schreibt (die Gefahren, die Ursachen, die Auswirkungen und die Empfehlungen), folgen der Sprache der Oberfläche.

#### Das Fenster

Die Schaltflächen oben sind **Inventar erstellen** (*Build the inventory*), **Speichern** (*Save*) und **Nach Excel exportieren...** (*Export to Excel...*), und die Schaltfläche **Hinweise** (*Hints*) daneben blendet den Hinweisbereich rechts von den Registerkarten ein und aus (Abschnitt [Hinweise und Prüfungen](#sec:pha_hints)). Die graue Zeile am unteren Rand des Fensters zeigt den Stand der Studie: die Elemente, die Unfallhypothesen und wie viele davon nach den Empfehlungen in jede Risikokategorie fallen. Die Registerkarten bilden sechs Gruppen, in der Reihenfolge der Arbeit (Tabelle [1](#tab:pha_tabs)). Wenn dieser Abschnitt eine Registerkarte nennt, liegt die Registerkarte in ihrer Gruppe.



<a id="tab:pha_tabs"></a>



| **Gruppe** | **Registerkarten** | **Was sie enthalten** |
|:---|:---|:---|
| Anlage | Bestand, Bereiche, Stoffdaten | Was die Anlage enthält und wo |
| Freisetzungen und Auswirkungen | Freisetzungen, Auswirkungen, Gebäude | Was austreten kann, wie weit seine Auswirkungen reichen und welche Gebäude sie erreichen |
| Aufstellung | Lageplan, Explosionsgefährdete Bereiche, Gebäudestandorte, Brandschutzabdeckung, Fluchtwege, Risikokarte | Die Studien, die von der Position der Apparate und der Gebäude abhängen, und die Risikokarte der Anlage |
| Risiko | PrHA-Arbeitsblatt, Risikomatrix, Risikokonturen | Die Unfallhypothesen mit ihrer Häufigkeit, Schwere und ihrem Risiko sowie das individuelle und das gesellschaftliche Risiko der Anlage |
| Arbeitsmedizin | Arbeitsplätze und Gruppen, Lärm, Chemikalien, Wärme, Handventile, Arbeiten in der Höhe, Risikoinventar | Die tägliche Exposition der Personen, die in der Anlage arbeiten |
| Einstellungen |  | Die Annahmen der Studie |

Tabelle 1: Die Gruppen von Registerkarten des PrHA-Fensters.



Wenn eine Tabelle des Fensters breiter ist als der verfügbare Platz, lässt sie sich seitlich scrollen und behält die Kopfzeilen ihrer Spalten vollständig bei. Auf einem Bildschirm, der schmaler ist als 1400 Pixel, öffnet sich das Fenster mit verborgenem Hinweisfeld, damit die Tabellen die gesamte Breite haben.

#### Das Inventar, die Bereiche und die Stoffdaten

Das Fenster öffnet sich auf der Registerkarte **Sachbilanz** (*Inventory*). Wenn die Studie neu ist, klicken Sie auf **Inventar erstellen** (*Build the inventory*): DWSIM liest das Fließbild, teilt es in Anlagenteile auf und führt alle Modelle der Studie aus. Die Statuszeile unten zeigt, wann das Inventar erstellt wurde. Klicken Sie erneut auf die Schaltfläche, wenn sich das Fließbild oder der 3D-Standort ändert, damit die PrHA den neuen Bedingungen folgt.

Die Tabelle hat eine Zeile pro Anlagenteil. Ein Behälter ist ein Anlagenteil, und ebenso jede Leitung des 3D-Anlagenmodells, die ihn verlässt. Für jedes Anlagenteil gibt DWSIM sein Volumen, die Flüssigkeit und den Dampf, die es enthält, wie viel davon brennbar oder giftig ist, seinen Druck und seine Temperatur, die Energie, die der Druck speichert, und die Gefahren an, die es findet. Wenn DWSIM ein Volumen schätzen muss (zum Beispiel bei einer Leitung, deren Länge aus dem 3D-Layout stammt), markiert es das Volumen mit einem Sternchen. Wenn Sie eine Zeile auswählen, erklärt das Feld darunter jede Gefahr mit den Zahlen des Anlagenteils, und die Tabelle rechts listet die Komponenten im Anlagenteil und ihre Klasse auf.



<a id="fig:pha_inventory"></a>
![Die Registerkarte Sachbilanz des Beispiels: 12 Anlagenteile in 2 Bereichen enthalten 1945 kg, alles davon brennbar.](images/screens_pha/pha_00_inventory.png)

*Abbildung 1: Die Registerkarte Sachbilanz des Beispiels: 12 Anlagenteile in 2 Bereichen enthalten 1945 kg, alles davon brennbar.*



Die Registerkarte **Bereiche** (*Areas*) gruppiert die Anlagenteile. Die Bereiche sind die Knoten einer HAZOP-Studie (Abschnitt [§](255-hazop-studie.md#sec:hazop)): Wenn das Fließbild eine HAZOP-Studie hat, übernimmt die PrHA die Knoten der ersten; andernfalls nimmt sie die Knoten, die DWSIM vorschlägt. Die Liste **Bereiche** der Registerkarte Einstellungen wählt eine andere Studie oder die vorgeschlagenen Knoten. Das Arbeitsblatt, der Aufstellungsplan und die Fluchtwege verwenden die Bereiche.

Die Auswirkungsmodelle benötigen die Zündgrenzen, den Flammpunkt und die Selbstentzündungstemperatur jeder Komponente, und die Toxizitätsmodelle benötigen die Expositionsgrenzwerte und die Probit-Konstanten. Die Registerkarte **Stoffdaten** (*Compound data*) zeigt sie mit ihrer Quelle. Die Werte stammen aus der mit DWSIM ausgelieferten Tabelle (NIOSH, EPA AEGL, DOE PAC und PubChem), und die Probits stammen aus dem niederländischen Green Book \[2\]. Die Tabelle lässt die AIHA-ERPGs leer, weil AIHA sie nur für nichtkommerzielle Nutzung lizenziert. Geben Sie in einer Zelle einen Wert ein, um den der Tabelle für dieses Fließbild zu ersetzen, und leeren Sie die Zelle, um wieder den Wert der Tabelle zu verwenden.

#### Freisetzungen

Die Registerkarte **Freisetzungen** (*Releases*) öffnet die Standardlecks in jedem Anlagenteil: ein kleines Leck von 6.4 mm, ein mittleres Leck von 25 mm, ein großes Leck von 102 mm und den Bruch (406 mm oder die Nennweite einer Leitung, wenn diese kleiner ist). Ein Behälter leckt aus seinem Gasraum und aus seinem Flüssigkeitsraum, und eine Leitung leckt an einer Stelle. Für jedes Leck gibt DWSIM die austretende Phase, die Rate, den Druck am Leck, wenn die Strömung drosselt, den Inhalt, der austreten kann, die Dauer, die er dafür braucht, den weiter nachströmenden Feed und die Art der Freisetzung an. Ein Gas oder ein Zweiphasenfluid strömt durch die Düse im homogenen Gleichgewicht des Stoffdatenpakets, sodass die Rate und der Flash am Leck aus derselben Thermodynamik stammen wie das Fließbild. Eine Flüssigkeit folgt Bernoulli mit ihrer statischen Höhe und verdampft dann teilweise (Flash). Eine Freisetzung ist augenblicklich, wenn sie 4536 kg in weniger als 3 Minuten freisetzt (API RP 581 \[3\]).

Die letzte Spalte ist die Häufigkeit der Freisetzung pro Jahr aus den Tabellen des niederländischen Purple Book \[4\]: Tabelle 3.3 für die Behälter und Tabelle 3.7 für die Leitungen. Das Purple Book gibt den mittleren und großen Lecks eines Behälters keine Häufigkeit, deshalb haben diese Zeilen eine Häufigkeit von null. DWSIM berechnet ihre Auswirkungen dennoch, aber sie zählen nicht zum Risiko und werden nicht zu Zeilen des Arbeitsblatts.

#### Auswirkungen

Die Registerkarte **Auswirkungen** (*Effects*) verfolgt jede Freisetzung in jedem Wetterfall. Eine sofortige Zündung ergibt einen Strahlbrand (Chamberlain), einen Lachenbrand oder einen Feuerball (Yellow Book \[5\]). Bei einer verzögerten Zündung verbrennt die Wolke als Flash-Fire bis zu ihrer unteren Zündgrenze, und der Teil der Wolke zwischen den Grenzen explodiert (TNO Multi-Energy). Wenn das Fluid giftig ist, erreicht die Wolke die Toxizitätsgrenze der kritischsten Komponente. Die Registerkarte Einstellungen definiert die Wetterfälle.

Für jede Auswirkung gibt die Tabelle das Modell, die Größe der Flamme, der Lache oder des Feuerballs, die beteiligte Masse, die Entfernungen zu den Stufen der Studie (37.5, 12.5 und 5 kW/m$^{2}$ für die Wärme, 0.3, 0.1 und 0.03 bar für den Überdruck, die UEG und die Hälfte davon für die Wolke), die Entfernungen zu 1 % und 50 % Letalität, die Schwere und die Häufigkeit an. Die Spalte **Notizen** (*Notes*) erklärt das Ergebnis, zum Beispiel, warum die Auswirkung ihre Schwere hat.



<a id="fig:pha_effects"></a>
![Die Registerkarte Auswirkungen mit ausgewähltem Feuerball des großen Lecks im Gasraum von V-100.](images/screens_pha/pha_04b_effects_fireball.png)

*Abbildung 2: Die Registerkarte Auswirkungen mit ausgewähltem Feuerball des großen Lecks im Gasraum von V-100.*



Wählen Sie eine Zeile aus und klicken Sie auf **In 3D anzeigen** (*Show in 3D*), oder doppelklicken Sie auf die Zeile, um die Auswirkung im 3D-Fenster zu sehen. Wenn das 3D-Fenster nicht geöffnet ist, öffnet DWSIM es. Das Fenster zeichnet die Flamme, die Lache, den Feuerball oder die Wolke an dem Anlagenteil, das leckt, legt Ringe auf den Boden bei den Stufen der Studie und schreibt den Namen der Auswirkung darüber (Abbildung [3](#fig:pha_3d_fireball)). Die Auswirkung bleibt im Fenster, bis Sie eine andere anzeigen oder auf **3D-Ansicht leeren** (*Clear the 3D view*) klicken. Eine Wolke driftet in die Richtung, die **Wind toward, in the 3D drawings** der Registerkarte Einstellungen angibt, in Grad von der +X-Achse des 3D-Modells und gegen den Uhrzeigersinn.



<a id="fig:pha_3d_fireball"></a>
![Der Feuerball des großen Gaslecks von V-100 im 3D-Fenster mit den Ringen bei 37.5, 12.5 und 5 kW/m<span class="math inline">\(^{2}\)</span>.](images/screens_pha/pha_3d_fireball.jpg)

*Abbildung 3: Der Feuerball des großen Gaslecks von V-100 im 3D-Fenster mit den Ringen bei 37.5, 12.5 und 5 kW/m<span class="math inline">\(^{2}\)</span>.*



#### Der Standort, die Gebäude und der Aufstellungsplan

Die PrHA platziert die Auswirkungen in der Anlage mit dem 3D-Anlagenmodell, das DWSIM aus dem Fließbild erstellt. Die Gebäude, die Hydranten, die Sammelplätze und der Zaun stammen vom Standort des 3D-Fensters, wo die Bauleiste sie platziert. Die PrHA übernimmt die Auswirkungen an jedem Gebäude und seiner Platzierung, zählt die Strahlrohre jedes **Hydranten** (*Fire Hydrant*), nimmt jeden **Sammelplatz** (*Assembly Point*) als Sammelplatz der Fluchtwege und nimmt den Zaun als Standortgrenze und seine Tore als Ausgänge. Sobald sich der Standort ändert, klicken Sie erneut auf **Inventar erstellen**, damit die Studie ihn einliest.

Die Registerkarte **Gebäude** (*Buildings*) listet für jedes Gebäude jede Auswirkung auf, die es erreicht, die schlimmste zuerst. Die Spalten geben das Leck, die Auswirkung, das Wetter, die Entfernung vom Leck zum Gebäude, die Auswirkung am Gebäude (die Wärme, den Überdruck oder die Konzentration), die Todeswahrscheinlichkeit für die Menschen im Gebäude und im Freien sowie die Wahrscheinlichkeit schwerer Schäden am Gebäude bei einer Explosion an.

Die Registerkarte **Aufstellungsplan** (*Plot plan*) zeichnet die Anlage von oben mit den Anlagen und den Leitungen des 3D-Anlagenmodells sowie den Gebäuden und dem Zaun des Standorts. Die Schaltflächen oben wählen, was sie zeigt (Tabelle [2](#tab:pha_plot)), und **PNG speichern...** (*Save PNG...*) schreibt das Bild in eine Datei. In jedem Modus ist ein rot umrandetes Gebäude mit 1 % Letalität oder schweren Schäden betroffen.



<a id="tab:pha_plot"></a>



| **Schaltfläche** | **Was sie zeichnet** |
|:---|:---|
| Überblick | Die weiteste 1 %-Letalität jedes Anlagenteils über alle seine Lecks mit Häufigkeit und alle Wetterfälle |
| In der Registerkarte Auswirkungen gewählte Auswirkung | Die Stufen und die 1 %-Letalität der in der Registerkarte Auswirkungen ausgewählten Auswirkung |
| Explosionsgefährdete Bereiche | Die Zonen der Klassifizierung explosionsgefährdeter Bereiche |
| Gebäudeplatzierung | Die nach ihrer Entscheidung eingefärbten Gebäude und die Zone 1 nach API RP 753 |
| Löschwasserabdeckung | Die Reichweite der Hydranten, Monitore und Sprühsysteme und der Status jedes Anlagenteils |
| Fluchtwege | Die Wege von jedem Gebäude und Prozessbereich zum Sammelplatz |

Tabelle 2: Die Modi des Aufstellungsplans.





<a id="fig:pha_plot"></a>
![Der Aufstellungsplan einer Auswirkung: der Feuerball des großen Gaslecks von V-100 mit den Gebäuden und dem Zaun des Standorts.](images/screens_pha/pha_06_plot_effect.png)

*Abbildung 4: Der Aufstellungsplan einer Auswirkung: der Feuerball des großen Gaslecks von V-100 mit den Gebäuden und dem Zaun des Standorts.*



#### Explosionsgefährdete Bereiche

Die Registerkarte **Explosionsgefährdete Bereiche** (*Hazardous areas*) klassifiziert die Anlage nach IEC 60079-10-1 \[6\]. Die Freisetzungsquellen sind die Flansche, die Instrumentenanschlüsse, die Ventilspindeln und die Dichtungen jedes Anlagenteils, alle vom sekundären Grad (ein Leck, das nur im anormalen Betrieb auftritt). Für jede Quelle nimmt DWSIM die Öffnung aus Anhang B, berechnet die Freisetzungsrate des Fluids bei den Bedingungen des Anlagenteils und danach die charakteristische Freisetzung. Die Lüftungsgeschwindigkeit aus Anhang C ergibt die Verdünnung (hoch, mittel oder niedrig), und die Verdünnung und die Verfügbarkeit der Lüftung ergeben die Zone (Anhang D). Die Kurve aus Bild D.1, die zur Freisetzung passt (Strahl, diffus oder Schwergas), ergibt die Ausdehnung der Zone. Die Spalte **Notizen** (*Notes*) erklärt die Entscheidungen der Norm, und die Registerkarte Einstellungen enthält den Ausflusskoeffizienten, den Sicherheitsfaktor auf die UEG, die Verfügbarkeit der Lüftung und ob die Anlage den Wind behindert.

**Zonen in 3D anzeigen** (*Show the zones in 3D*) zeichnet jede Zone 2 als gelbes Volumen um ihre Quelle. Die Klassifizierung ist ein erster Vorschlag für die Zeichnungen der Bereichsklassifizierung. Das Team prüft weiterhin die Lüftung, den Grad jeder Quelle und die Zonen, die sich überlappen, wie es die Norm verlangt.

#### Gebäudeplatzierung

Die Registerkarte **Gebäudeplatzierung** (*Building siting*) prüft jedes Gebäude des 3D-Standorts gegen jedes Szenario mit Häufigkeit, wie es API RP 752 \[7\] (dauerhafte Gebäude) und API RP 753 \[8\] (mobile Gebäude) verlangen. Für jedes Gebäude ermittelt DWSIM den schlimmsten Überdruck, die schlimmste Wärme und Toxizitätsdosis, das individuelle Risiko der Menschen im Gebäude pro Jahr, den potenziellen Verlust von Menschenleben (PLL) des Gebäudes und eine Entscheidung. Die Explosionsanfälligkeit stammt aus den Kurven von API RP 752 (2003) und der CIA, wie AIGA 093/16 \[9\] sie wiedergibt. Die Kriterien sind die der HSE \[10\]: Ein individuelles Risiko über $10^{-3}$ pro Jahr ist untragbar, und unter $10^{-6}$ pro Jahr ist es weitgehend akzeptabel. Dazwischen muss das Risiko so weit gesenkt werden, wie es vernünftigerweise praktikabel ist (ALARP).

Die ersten Spalten beschreiben jedes Gebäude, und Sie können sie bearbeiten: die Bauweise (API B1, ein Holzcontainer, bis API B5, ein explosionsgeschütztes Gebäude), ob das Gebäude mobil ist, die Anzahl der Personen, die Stunden pro Woche, die das Gebäude belegt ist, und die Stunden pro Woche, die jede Person darin verbringt. DWSIM schlägt Werte für jede Art von Gebäude vor. Die Spalte **Gründe** (*Reasons*) erklärt jede Entscheidung, und die Spalte **Verlegen** (*Move away*) gibt an, um wie viel weiter von der Anlage entfernt das Gebäude stehen müsste, um $10^{-6}$ pro Jahr zu erreichen.



<a id="fig:pha_siting"></a>
![Die Registerkarte Gebäudeplatzierung des Beispiels.](images/screens_pha/pha_08_siting.png)

*Abbildung 5: Die Registerkarte Gebäudeplatzierung des Beispiels.*



**Gebäude in 3D anzeigen** (*Show the buildings in 3D*) färbt die Gebäude des Standorts nach ihrer Entscheidung ein: grün, wenn das Risiko akzeptabel ist, bernsteinfarben für ALARP, orange, wenn das Gebäude verstärkt werden muss, rot, wenn es verlegt werden muss, und grau, wenn das Gebäude nicht belegt ist. Jedes Gebäude trägt ein Label mit seiner Entscheidung und seinem individuellen Risiko.

#### Löschwasserabdeckung

Die Registerkarte **Brandschutzabdeckung** (*Fire coverage*) prüft die Hydranten, Schlauchhaspeln, Monitore und Sprühdüsen der Löschwassernetze des Fließbilds und die Hydranten des 3D-Standorts gegen die Anlagenteile und die Brände der PrHA. Für jedes Anlagenteil ermittelt DWSIM die schlimmste Wärme, die die Brände der anderen Anlagenteile und seine eigenen Brände auf es einwirken lassen. Wenn die Wärme den Kühlschwellenwert überschreitet, braucht das Anlagenteil Kühlwasser auf seiner Oberfläche. Wenn sie 32 kW/m$^{2}$ überschreitet, reichen Schlauchstrahlen nicht aus, und das Anlagenteil braucht eine fest installierte Wassersprühanlage. DWSIM zählt dann die Strahlen der Hydranten und Monitore, die das Anlagenteil erreichen, entlang des tatsächlichen Wegs des Schlauchs und mit der Reichweite des Strahls.

Die Tabelle in der Mitte gibt das Löschwasser jedes Brandes mit einer Häufigkeit an: die Kühlung jedes Anlagenteils, das er über den Schwellenwert erhitzt, plus die Schlauchstrahlen. Der größte ist der Auslegungsbedarf der Anlage, und die Tabelle hebt ihn hervor. Die letzte Tabelle listet die Entnahmestellen auf, die DWSIM vorschlägt: einen Hydranten für ein Anlagenteil mit zu wenigen Strahlen, einen Monitor, wo die Brände zu heiß für eine Schlauchmannschaft sind, und eine Sprühanlage für ein Anlagenteil, das eine feste Kühlung braucht. **Abdeckung in 3D anzeigen** (*Show the coverage in 3D*) zeichnet die Reichweite jedes Hydranten als blauen Kreis auf den Boden und färbt die Anlagenteile nach ihrem Status ein.



<a id="fig:pha_coverage"></a>
![Die Registerkarte Brandschutzabdeckung des Beispiels mit dem Löschwasser jedes Brandes und den vorgeschlagenen Entnahmestellen.](images/screens_pha/pha_09_coverage.png)

*Abbildung 6: Die Registerkarte Brandschutzabdeckung des Beispiels mit dem Löschwasser jedes Brandes und den vorgeschlagenen Entnahmestellen.*



Die PrHA und das Löschwassernetz der Anlage, das ein Rohrnetz von DWSIM ist, teilen ihre Ergebnisse über das Fließbild. **An das Brandschutznetz senden** (*Send to the fire network*) schreibt die Brände der PrHA, die Entnahmestellen, die jeder Brand öffnet, mit ihren Durchflüssen und die Vorschläge in das Fließbild. Im Fenster **Brandschutz** (*Fire Protection*) des Rohrnetzes zeichnet **Plant from the 3D Model** die Anlagenbereiche des 3D-Modells in den Plan des Netzes, **Add PrHA Suggestions** fügt jede vorgeschlagene Entnahmestelle mit einem neuen Zweig vom nächsten Knoten hinzu, und **Import PrHA Fires** macht aus jedem Brand der PrHA ein Szenario des Netzes, mit den Entnahmestellen dieses Brandes geöffnet bei den Durchflüssen, die er braucht. Wenn Sie danach das Inventar der PrHA erneut erstellen, zählt die Abdeckung die Entnahmestellen des Netzes und ihre berechneten Durchflüsse.

#### Brand- und Gaserfassung

Die Registerkarte **Brand und Gas** (*Fire and gas*) ordnet die Gas- und Flammenmelder der Anlage ihren Freisetzungen zu, nach ISA TR84.00.07 \[35\]. **Erfassung starten** (*Start the mapping*) weist jedem Bereich des Inventars, der ein brennbares oder toxisches Fluid enthält, eine abgestufte Zone zu: den Umriss um seine Ausrüstung, 3 m darüber hinaus, in der Höhe der Freisetzungen. Eine Zone erhält den Grad A, wenn eines ihrer Ergebnisse katastrophal ist, den Grad B, wenn eines kritisch ist, und sonst den Grad C, und eine Zone des Grads A oder B benötigt zwei Melder zum Ansprechen (2ooN). Für Bereiche, deren Risiko mehr als den Grad A verlangt, können Sie einer Zone auch den Grad A\* geben; der technische Bericht verlangt dann außerdem eine quantitative Risikoanalyse. Die Verdämmung einer Zone (hoch, mittel oder gering) legt die Größe ihrer Auslegungsgaswolke fest, und sie folgt dem Grad, solange Sie sie nicht selbst festlegen: A und A\* gelten als hoch verdämmt, B als mittel verdämmt und C als offen. Wenn Sie den Grad, die Abstimmung, die Höhe, die Verdämmung oder die toxische Wolke einer Zone ändern, bleibt die Zone so, wie Sie sie eingestellt haben, und **Zurück zu den Zonen von DWSIM** (*Go back to DWSIM’s zones*) schlägt sie erneut aus den Freisetzungen vor.

Die Melder sind punktförmige Gasmelder für ein brennbares oder ein toxisches Gas, Open-Path-Gasmelder und Flammenmelder. Ein Punktmelder hat einen Vor- und einen Hauptalarm, in % LFL oder in ppm seiner Komponente; ein Open-Path-Melder hat sie in LFL$\cdot$m; und ein Flammenmelder hat seine Ausrichtung, seinen Sichtkegel und die Reichweite, in der er den Referenzbrand sieht. Sie fügen die Melder einzeln hinzu, oder **Melder vorschlagen** (*Propose detectors*) legt Kandidatenpositionen in jeder Zone fest (ein Raster in der Höhe der Freisetzungen und auf der Seite, zu der das Gas strömt, Ringe um jedes Anlagenteil und Flammenmelder an den Ecken und Seiten der Zone) und fügt nacheinander den Melder hinzu, der die Abdeckung dort am stärksten erhöht, wo die Zone zu kurz kommt. Der Vorschlag hält die punktförmigen Gasmelder mindestens 1,5 m von der Ausrüstung entfernt, weil ein Melder an einer Leckquelle dazu neigt, die Wolke zu verfehlen, die von ihr wegtreibt. Die Vorschläge warten in Violett in der Registerkarte **Melder** (*Detectors*), bis Sie sie annehmen oder verwerfen.

DWSIM gibt für jede Zone und jede Gefahr zwei Abdeckungen an, mit der Abstimmung der Zone:

- **Geografische Abdeckung:** der Anteil der Ebene der Zone, in dem eine Gaswolke mit dem Auslegungsdurchmesser der Zone oder ein Brand der Auslegungsgröße des Grads der Zone erkannt würde. Die Auslegungsgaswolke ist bei hoher Verdämmung 5 m breit, bei mittlerer 7,5 m und bei geringer 10 m. Die toxische Auslegungswolke ist so breit wie die Entfernung von der kleinsten toxischen Freisetzung der Zone bis zum toxischen Grenzwert im häufigsten Wetter, sofern Sie ihre Größe nicht eingeben. Ein Punktmelder erkennt eine Wolke, deren Kugel ihn erreicht, ein Open-Path-Melder eine Wolke, deren Sehne entlang seines Strahls seinen Alarmwert in LFL$\cdot$m erreicht, während die Wolke die Konzentration der LFL hat, und ein Flammenmelder einen Brand innerhalb seines Kegels und seiner Reichweite, wenn die Sichtlinie frei von der Ausrüstung des 3D-Anlagenmodells ist. Die Auslegungsbrände sind Strahlungsleistungen: 50 kW für die Grade A\* und A, 100 kW für B und 250 kW für C. Die Reichweite eines Flammenmelders ist seine Nennreichweite für den Prüfbrand nach FM 3260, eine Wanne mit n-Heptan von 1 ft mal 1 ft, die etwa 45 kW abstrahlt, und sie wächst mit der Quadratwurzel der Strahlungsleistung des Brands. In den Graden A\* und A muss ein Melder außerdem einen kleineren Brand von 10 kW erkennen, der den Alarm auslöst; die Spalte **Brandalarm** (*Fire alarm*) gibt diese Abdeckung an.

- **Szenarioabdeckung:** der Anteil der Häufigkeit der Freisetzungen der Zone, den die Melder erkennen. DWSIM nimmt jede Freisetzung des Inventars mit jedem Wetterfall und jeder Richtung der Windrose. Ein Gasmelder erkennt die Freisetzung, wenn die Konzentration ihrer Wolke am Melder den Voralarm erreicht, und ein Open-Path-Melder, wenn das Integral entlang seines Strahls ihn erreicht. Ein Flammenmelder erkennt einen Strahl- oder Lachenbrand, wenn irgendein Punkt entlang seiner Flamme im Sichtfeld liegt, innerhalb der Reichweite für die Strahlungsleistung des Brands.

- **FGS-Wirksamkeit:** die Abdeckung (die Szenarioabdeckung, wenn die Zone Freisetzungen hat, sonst die geografische) mal der Sicherheitsverfügbarkeit der FGS-Funktionen der Zone und der Wirksamkeit ihrer Maßnahmen, die Sie für jede Zone festlegen (standardmäßig 99 % und 90 %). Die Spalte gibt auch die Risikominderung an, die diese Wirksamkeit erlaubt, 1 / (1 $-$ Wirksamkeit). Bei einer Abdeckung unter 90 % bleibt die Risikominderung unter 10, unabhängig von der Verfügbarkeit, und die Zusammenfassung nennt diese Zonen.



<a id="fig:pha_firegas"></a>
![Die Registerkarte Brand und Gas des Beispiels nach der Annahme der Vorschläge: die geografische und die Szenario-Abdeckung jeder Zone.](images/screens_pha/pha_firegas_tab.png)

*Abbildung 7: Die Registerkarte Brand und Gas des Beispiels nach der Annahme der Vorschläge: die geografische und die Szenario-Abdeckung jeder Zone.*



Die Registerkarte **Nicht erkannte Freisetzungen** listet die häufigsten Freisetzungen auf, die die Melder nicht erkennen, mit dem Wetter und dem Wind. **In 3D anzeigen** zeichnet die Zonen, eine Karte der Ebene nach der Anzahl der Melder, die dort eine Gaswolke erkennen, und jeden Melder mit dem, was er erkennt: die Kugel der Referenzwolke, den Strahl eines Open-Path-Melders oder den Kegel eines Flammenmelders. Im Bearbeitungsmodus (F3) ziehen Sie einen Melder im 3D-Fenster, und die PrHA verschiebt ihn und berechnet die Abdeckung neu. Die Legende der Erfassung hat außerdem eine Schaltfläche für jede Art von Melder: Klicken Sie auf eine davon und dann auf den Boden, wo der Melder stehen soll. Die Ziele, die Auslegungsbrände, die Auslegungswolken und die Einstellungen der Erfassung stehen in der Registerkarte **Ziele und Einstellungen**. Ihre Standardwerte stammen aus den Beispielen von ISA TR84.00.07: die Ziele aus Anhang A.8, die Auslegungsbrände aus Tabelle 5 und die Gaswolken aus Tabelle 6. Der technische Bericht überlässt die endgültigen Werte dem Betreiber der Anlage; legen Sie daher die Werte Ihres Unternehmens fest. Das Fenster „Bericht“ hat einen Abschnitt **Brand- und Gaserfassung**.



<a id="fig:pha_3d_firegas"></a>
![Die Brand- und Gaserfassung im 3D-Fenster: die nach der Gasabdeckung gefärbten Zonen, die Gasmelder mit ihren Kugeln und die Flammenmelder mit ihren Kegeln.](images/screens_pha/pha_3d_firegas.jpg)

*Abbildung 8: Die Brand- und Gaserfassung im 3D-Fenster: die nach der Gasabdeckung gefärbten Zonen, die Gasmelder mit ihren Kugeln und die Flammenmelder mit ihren Kegeln.*



Wenn die Fahne eines kleinen Lecks schmal ist, können wenige Melder das geografische Ziel erfüllen und trotzdem nur einen kleinen Anteil dieser Lecks erkennen, weil die Gauß-Wolke wenige Meter von der Freisetzung entfernt weniger als 1 m breit ist. Der Vorschlag endet, wenn ein weiterer Melder weniger als 2 % zur Abdeckung der Zone beiträgt, und die Meldung listet die Zonen auf, die unter ihren Zielen bleiben.

#### Fluchtwege

Die Registerkarte **Fluchtwege** (*Escape routes*) führt die Menschen von jedem belegten Gebäude und jedem Prozessbereich zu den Sammelplätzen des 3D-Standorts. Der Weg führt um die Anlagen, die Gebäude und den Zaun herum und verlässt den Standort durch die Tore. DWSIM berechnet den Weg zunächst ohne Gefahr und dann in jeder Gefahrenzone, die den Posten oder seinen Weg berührt: die Wärme eines Brandes über 4.73 kW/m$^{2}$ (der Grenzwert der API-Norm 521 \[11\] für eine Person, die flieht), einen Feuerball oder eine brennbare oder giftige Wolke, die mit dem Wind in Richtung des Postens gezeichnet wird. Die Menschen gehen mit 1.2 m/s nach 60 s Reaktionszeit. Jeder Weg endet mit einem Status (Tabelle [3](#tab:pha_escape)).



<a id="tab:pha_escape"></a>



| **Status** | **Was es bedeutet** |
|:---|:---|
| Frei | Der Weg berührt keine Gefahrenzone |
| Umweg | Der Weg führt um die Zone herum, und die Spalte Umweg gibt an, wie viel länger er ist |
| Quert die Zone | Der einzige Weg quert die Zone |
| Keine Zeit zum Verlassen | Die Menschen beginnen innerhalb der Zone und brauchen mehr Zeit, sie zu verlassen, als die Auswirkung ihnen lässt |
| Kein sicherer Sammelplatz | Die Zone deckt jeden Sammelplatz ab |
| Schutz im Gebäude | Die Menschen bleiben im Gebäude, während ein Feuerball oder eine Wolke vorbeizieht, und die Gebäudeplatzierung zählt ihr Risiko |

Tabelle 3: Der Status eines Fluchtwegs.



**Wege in 3D anzeigen** (*Show the routes in 3D*) zeichnet die Wege über den Standort: grün für die Wege ohne Gefahr, orange für die Umwege und rot für die Wege, die eine Zone queren oder zu spät aufbrechen. Die Schaltfläche **Fluchtwege** (*Escape routes*) des Aufstellungsplans zeichnet dieselben Wege von oben (Abbildung [9](#fig:pha_escape)).



<a id="fig:pha_escape"></a>
![Die Fluchtwege des Beispiels im Aufstellungsplan.](images/screens_pha/pha_06_plot_escape.png)

*Abbildung 9: Die Fluchtwege des Beispiels im Aufstellungsplan.*



#### Das Arbeitsblatt und die Risikomatrix

Die Registerkarte **PrHA-Arbeitsblatt** (*PrHA worksheet*) hat eine Zeile pro Unfallhypothese: jedes Leck jedes Anlagenteils, das eine Häufigkeit hat. DWSIM schlägt jede Spalte aus den Ergebnissen der anderen Registerkarten vor (Tabelle [4](#tab:pha_columns)).



<a id="tab:pha_columns"></a>



| **Spalte** | **Was DWSIM hineinschreibt** |
|:---|:---|
| Gefahr (Unfallhypothese) | Die Öffnung, das Fluid, wo es austritt, und die Freisetzungsrate |
| Ursachen | Die typischen Ursachen einer Öffnung dieser Größe und die Quelle ihrer generischen Häufigkeit im Purple Book |
| Erkennung | Die Instrumente des Fließbilds am Anlagenteil, die das Leck sehen würden, der Feldbediener und die Gasdetektoren, wo sie installiert sind |
| Auswirkungen | Die Auswirkungen des Lecks mit ihren Entfernungen zu 5 kW/m$^{2}$, zu 1 % Letalität, zur Hälfte der UEG und zu 0.03 bar |
| Häufigkeit, Schweregrad, Risiko | Die Häufigkeitskategorie des Lecks, der schlimmste Schweregrad seiner Auswirkungen und das Risiko, das die Matrix dem Paar zuordnet |
| Empfehlungen | Die Maßnahmen, die zu den Auswirkungen und den Gebäuden passen, die sie erreichen |
| Häufigkeit nachher, Schweregrad nachher, Risiko nachher | Die Einstufung, sobald die Empfehlungen umgesetzt sind |

Tabelle 4: Die Spalten des PrHA-Arbeitsblatts.





<a id="fig:pha_worksheet"></a>
![Das PrHA-Arbeitsblatt des Beispiels.](images/screens_pha/pha_11_worksheet.png)

*Abbildung 10: Das PrHA-Arbeitsblatt des Beispiels.*



Die Vorschläge sind ein Entwurf. Geben Sie in einer Zelle einen Text ein, um den Vorschlag durch den Text des Teams zu ersetzen: Die Zellen, die noch einen Vorschlag enthalten, zeigen ihn in Blau. Leeren Sie eine Zelle, um den Vorschlag wieder zu übernehmen. Die Studie behält, was das Team schreibt, und sie behält es auch, wenn Sie das Inventar erneut erstellen.

Die Standardmatrix der Studie hat fünf Häufigkeitskategorien und vier Schweregradkategorien (Tabelle [5](#tab:pha_matrix)). Das Risiko ist *Tolerierbar*, *Mittel* oder *Nicht tolerierbar*. Bei einem tolerierbaren Risiko bleiben die vorhandenen Schutzmaßnahmen bestehen, ein mittleres wird gesenkt, wo es praktikabel ist, und ein nicht tolerierbares Risiko muss gesenkt werden, bevor die Anlage in Betrieb geht. Die Grenzen der Häufigkeitskategorien stehen in der Registerkarte Einstellungen.



<a id="tab:pha_matrix"></a>



| **Häufigkeit** | **Pro Jahr** | **Schweregrad** | **Was es bedeutet** |
|:---|:---|:---|:---|
| A, äußerst selten | unter $10^{-4}$ | I, vernachlässigbar | Es kommt nicht zu Verletzungen, und der Schaden bleibt in der Anlage |
| B, selten | $10^{-4}$ bis $10^{-3}$ | II, geringfügig | Verletzungen ohne Todesfolge (die Auswirkung erreicht Menschen unterhalb von 1 % Letalität) |
| C, unwahrscheinlich | $10^{-3}$ bis $10^{-2}$ | III, kritisch | Letalität von 1 % oder mehr innerhalb des Standorts |
| D, wahrscheinlich | $10^{-2}$ bis $10^{-1}$ | IV, katastrophal | Letalität von 1 % oder mehr jenseits der Standortgrenze oder in einem belegten Gebäude |
| E, häufig | $10^{-1}$ oder mehr |  |  |

Tabelle 5: Die Häufigkeits- und Schweregradkategorien der Standardmatrix.



DWSIM kann nicht wissen, um wie viel jede Empfehlung die Häufigkeit oder den Schweregrad senkt, deshalb beginnen die Spalten *nachher* mit denselben Kategorien wie die Spalten davor. Das Team legt sie fest, sobald es die Empfehlungen akzeptiert. Die Registerkarte **Risikomatrix** (*Risk matrix*) zählt die Hypothesen in jeder Zelle, vor und nach den Empfehlungen, und die Legende darunter gibt die Kategorien an.

#### Risikokonturen und F-N-Kurve {#sec:pha_risk}

Das Arbeitsblatt stuft jede Unfallhypothese für sich ein. Die Registerkarte **Risikokonturen** (*Risk contours*) der Gruppe **Risiko** (*Risk*) summiert alle Szenarien, wie es eine quantitative Risikoanalyse tut \[4, 12\]. Für jeden Ort in der Umgebung der Anlage summiert sie die Todeswahrscheinlichkeit einer Person, die sich ständig dort aufhält, über jedes Leck, jeden Ereignisausgang und jeden Wetterfall, was das Individualrisiko pro Jahr ergibt. Ein Strahlfeuer, ein Lachenbrand, ein Feuerball und eine Explosion wirken rund um das Element. Eine Flammenfront und eine toxische Wolke ziehen mit dem Wind, daher hängt ihr Risiko an einem Ort davon ab, wie oft der Wind in seine Richtung weht, was die Windrose der Einstellungen angibt. DWSIM summiert das Risiko auf einem Gitter und zeichnet die Konturen bei jeder Dekade von $10^{-3}$ bis $10^{-9}$ pro Jahr.

Die Tabelle links in der Registerkarte gibt das Risiko am Zaun und an jedem Gebäude an: das Ortsrisiko einer Person im Freien, das Personenrisiko der Insassen eines Gebäudes, so wie die Gebäudeplatzierung es zählt, das Kriterium und die Klasse (nicht tolerierbar, reduzieren (ALARP) oder vernachlässigbar). Die Tabelle darunter listet die Menschen in der Umgebung der Anlage auf: die besetzten Gebäude des Geländes, drinnen, jeden Prozessbereich, im Freien, und die Orte, die das Team hinzufügt, etwa ein Dorf, eine Straße oder einen Parkplatz, mit ihrer Position, ihrem Radius, ihren Personen, ihrer Anwesenheit und der Angabe, ob sie drinnen sind. Das Diagramm rechts ist die F-N-Kurve, die Häufigkeit pro Jahr eines Unfalls, der $N$ oder mehr Menschen tötet, verglichen mit den Linien des nicht tolerierbaren und des vernachlässigbaren Gruppenrisikos, und die Tabelle darunter listet die Ereignisse auf, die die Kurve bilden. DWSIM verfolgt jede Auswirkung bis zu einer Todeswahrscheinlichkeit von eins zu einer Million, daher lässt sich ein Risiko unterhalb der Summe der Häufigkeiten mal $10^{-6}$ nicht von null unterscheiden, und die Konturen unterhalb dieser Auflösung entfallen.



<a id="fig:pha_risk"></a>
![Die Registerkarte Risikokonturen (<em>Risk contours</em>) des Beispiels: das Risiko am Zaun und an den Gebäuden, die Menschen in der Umgebung der Anlage und die F-N-Kurve.](images/screens_pha/pha_15_risk.png)

*Abbildung 11: Die Registerkarte Risikokonturen (<em>Risk contours</em>) des Beispiels: das Risiko am Zaun und an den Gebäuden, die Menschen in der Umgebung der Anlage und die F-N-Kurve.*



**Im Aufstellungsplan zeigen** (*Show on the plot plan*) zeichnet die Bänder jeder Dekade mit den Konturlinien, dem Zaun und den Orten, und **Konturen in 3D zeigen** (*Show the contours in 3D*) zeichnet dieselben Bänder auf den Boden des 3D-Fensters (Abbildung [12](#fig:pha_3d_risk)). Die Einstellungen des Risikos sind die Windrose (der Zeitanteil, in dem der Wind aus jeder der 8 Richtungen weht), der Norden des 3D-Geländes, die Zelle des Gitters, das Individualrisiko der Öffentlichkeit (standardmäßig $10^{-5}$ nicht tolerierbar und $10^{-6}$ vernachlässigbar pro Jahr) und die F-N-Linien (standardmäßig $F = 10^{-3}/N^{2}$ und $F = 10^{-5}/N^{2}$). Die Standardwerte der Kriterien sind die der CETESB P4.261 \[12\], wie Sekundärquellen sie zitieren, daher sollten Sie sie anhand der Ausgabe prüfen, die für die Anlage gilt.



<a id="fig:pha_3d_risk"></a>
![Die Konturen des Individualrisikos des Beispiels im 3D-Fenster.](images/screens_pha/pha_3d_risk.jpg)

*Abbildung 12: Die Konturen des Individualrisikos des Beispiels im 3D-Fenster.*



#### Integrität und Inspektion {#sec:pha_integrity}

Die Registerkarte **Integrität** ist eine risikobasierte Inspektion der Anlage nach dem Vorbild von API RP 580 und API RP 581. Sie gliedert die Leitungen und die Ausrüstung in Korrosionskreise, setzt Wanddickenmessstellen darauf und ermittelt aus den Messwerten für jede Messstelle die Korrosionsrate, die Restlebensdauer, das Risiko in einer 5x5-Matrix und das Datum der nächsten Inspektion. **Studie starten** schlägt die Korrosionskreise vor und setzt eine Wanddickenmessstelle auf jede Leitung des 3D-Anlagenmodells und auf jeden Mantel eines Behälters, eines Tanks, einer Kolonne oder eines Wärmeübertragers.

- **Korrosionskreise:** DWSIM prüft jeden Strom auf freies Wasser, CO2, H2S, Sauerstoff und Chloride sowie auf seinen Temperaturbereich (unter 60 °C, 60 bis 260 °C, über 260 °C). Eine Grundoperation übernimmt die Umgebung ihres ersten Eintritts, und zwei Nachbarn teilen sich einen Korrosionskreis, wenn ihre Umgebungen gleich sind. Ein Korrosionskreis erhält Kohlenstoffstahl (kaltzähen Kohlenstoffstahl unter -29 °C oder 304L unter -46 °C) und einen Korrosionszuschlag von 3 mm, oder 1,5 mm, wenn er trocken ist; das Team kann beides ändern. **Korrosionskreise erneut vorschlagen** schlägt die Korrosionskreise aus den Strömen in ihrem aktuellen Zustand vor, und Sie können sie übernehmen oder verwerfen.

- **Schädigungsmechanismen:** Korrosion durch nasses CO2, H2S und Sauerstoff sowie Sulfidspannungsrisskorrosion (NACE MR0175 / ISO 15156) bei Kohlenstoffstählen und niedriglegierten Stählen, chloridinduzierte Spannungsrisskorrosion austenitischer nichtrostender Stähle über 60 °C, Hochtemperatur-Sulfidierung über 260 °C mit H2S, Sprödbruch unterhalb der Grenze des Werkstoffs, eine verminderte zulässige Spannung oberhalb seiner Temperaturgrenze und Erosion oberhalb der Erosionsgeschwindigkeit nach API RP 14E. Die vorhergesagte Rate von Kohlenstoffstahl und niedriglegiertem Stahl stammt aus den CO2-, H2S- und Sauerstoffmodellen der Erweiterung Korrosions- und Belagsanalyse am ungünstigsten Strom des Korrosionskreises, und das Team kann eine eigene Rate für den Korrosionskreis eingeben.

- **Wanddickenmessstellen:** Die Nenndicke einer Leitung ist ihre Wand im 3D-Modell, und die eines Mantels ist die nächste Blechdicke über der erforderlichen Dicke zuzüglich des Korrosionszuschlags. Die erforderliche Dicke folgt der Druckauslegung nach ASME B31.3 für Rohrleitungen und nach ASME VIII UG-27 für Mäntel, beim 1,1-Fachen des Betriebsdrucks, mit einer konstruktiven Mindestdicke von 1,8 mm für Rohrleitungen und 2,5 mm für Mäntel. Die Messwerte enthalten ihr Datum, wer sie gemessen hat und die Methode, und **Messwerte importieren...** liest sie aus einer Textdatei mit einem Messwert pro Zeile (Messstelle; Datum; Dicke in mm; gemessen von; Methode).

- **Raten und Restlebensdauer:** Die Langzeitrate reicht vom ersten Messwert (oder von der Nenndicke und dem Inbetriebnahmedatum) bis zum letzten, und die Kurzzeitrate reicht vom vorletzten Messwert bis zum letzten (API 570). Eine Messstelle übernimmt den größten Wert aus diesen beiden Raten und der Rate ihres Korrosionskreises. Ihre Dicke am Datum der Studie ist der letzte Messwert abzüglich der Rate über die seitdem vergangenen Jahre, und ihre Restlebensdauer ist die Dicke oberhalb der erforderlichen Dicke geteilt durch die Rate.

- **Risiko:** Die Wahrscheinlichkeitskategorie ergibt sich aus der Restlebensdauer (Kategorie 1 ab 20 Jahren, 2 ab 10, 3 ab 5, 4 ab 2 und 5 darunter). Sie steigt um eine Kategorie, wenn Messwerte fehlen oder der letzte Messwert älter als das längste Intervall ist, und sie ist bei einem Rissmechanismus mindestens Kategorie 3. Die Auswirkungskategorie ergibt sich aus der Fläche, in der die Freisetzungen des Anlagenteils in der PrHA im Freien 1 % Letalität erreichen, gewichtet mit ihren Häufigkeiten, von A (bis 100 ft$^2$, 9,3 m$^2$) bis E (über 10000 ft$^2$, 929 m$^2$). Die Summe der beiden Kategorien ergibt die Risikostufe: bis 4 niedrig, 5 und 6 mittel, 7 und 8 mittelhoch und 9 und 10 hoch.

- **Inspektionsplan:** Die nächste Inspektion fällt auf das Datum des letzten Messwerts plus den kleineren Wert aus dem längsten Intervall der Risikostufe (10, 5, 3 und 1 Jahre) und der halben Restlebensdauer (API 510, API 570). Eine Messstelle ohne Messwerte braucht einen Ausgangsmesswert, und für eine Messstelle bei oder unter ihrer erforderlichen Dicke verlangt DWSIM eine Bewertung der Eignung für den weiteren Betrieb (API 579-1) oder eine Reparatur. Die Spalte **Methode** schlägt Ultraschall-Wanddickenmessung bei allgemeiner Abzehrung vor, Ultraschall-Scanning oder Profilradiografie bei örtlicher Abzehrung und die Prüfung der Schweißnähte bei Rissbildung.



<a id="fig:pha_integrity"></a>
![Die Wanddickenmessstellen des Beispiels mit ihren Raten, Restlebensdauern, Risiken und nächsten Inspektionen sowie die Messwerte des Mantels von V-100.](images/screens_pha/integrity_points.png)

*Abbildung 13: Die Wanddickenmessstellen des Beispiels mit ihren Raten, Restlebensdauern, Risiken und nächsten Inspektionen sowie die Messwerte des Mantels von V-100.*



**In 3D anzeigen** zeichnet jeden Korrosionskreis in der Farbe des höchsten Risikos seiner Messstellen und jede Wanddickenmessstelle als Markierung, die der Benutzer an ihre Stelle an der Rohrleitung ziehen kann. Das Fenster „Bericht“ hat den Abschnitt **Integrität und Inspektion**, der KI-Assistent liest und ändert die Studie mit seinen Integritätswerkzeugen, und das Tutorial *Integrität und Inspektion der Anlage* arbeitet das Beispiel durch. Die Grenzen der Kategorien, die Flächen und die Intervalle sind Standardwerte von DWSIM aus öffentlichen Zusammenfassungen von API 580/581, API 510 und API 570, und in der Registerkarte **Einstellungen** der Studie kann das Team eigene Werte festlegen; die Wahrscheinlichkeit ist eine halbquantitative Skala aus der Restlebensdauer und ersetzt nicht die Schadensfaktoren von API 581.

#### Arbeitsschutz {#sec:pha_health}

Unfälle sind seltene Ereignisse. Die Menschen, die die Anlage betreiben, begegnen ihren Einwirkungen aber auch jeden Tag, in kleinen Dosen: dem Lärm der Ventile und der Maschinen, den Dämpfen, die aus den Armaturen und Verbindungen austreten, der Wärme der heißen Ausrüstung und der Anstrengung beim Betätigen der Handventile. Die Gruppe **Arbeitsschutz** (*Occupational health*) des Fensters schätzt diese Expositionen aus demselben Fließbild, demselben 3D-Anlagenmodell und demselben Gelände ab. Die Ergebnisse sind Abschätzungen aus Modellen, die dazu dienen, die Messungen und die Schutzmaßnahmen zu planen, und sie ersetzen nicht die Messungen, die die Normen verlangen.

##### Die Normen der Studie

Die Einstellung **Arbeitsmedizin: angewandte und zitierte Normen** (*Occupational health: standards applied and cited*) wählt die Normen, die die Registerkarten anwenden und zitieren (Tabelle [6](#tab:pha_frames)). Eine neue Studie wählt den Rahmen Brasilien, wenn die Oberfläche auf brasilianischem Portugiesisch ist, und den Rahmen International in den anderen Sprachen. Die Physik des Lärms, der Ausbreitung und der Wärme ändert sich nicht mit dem Rahmen, und nur die Kriterien, die Namen und die Zitate ändern sich.



<a id="tab:pha_frames"></a>



| **Rahmen** | **Lärm** | **Wärme** | **Inventar und Karte** |
|:---|:---|:---|:---|
| Brasilien | NR-15 Anexo 1 ($q=5$) und NHO-01 ($q=3$) \[15, 17\] | IBUTG nach NHO-06, NR-15 Anexo 3 und der Auslösewert der NR-09 \[15, 16, 18\] | PGR-Inventar der NR-1, Risikokarte der NR-5 \[24, 25\] |
| International | 85 dB(A), $q=3$ (ACGIH TLV, ISO 9612) \[26\] | WBGT nach ISO 7243, ACGIH TLV \[19, 26\] | Risikoinventar nach ISO 45001 \[27\] |
| Vereinigte Staaten | OSHA PEL ($q=5$) und NIOSH REL ($q=3$) | WBGT nach ISO 7243, NIOSH REL \[19\] | Risikoinventar nach ISO 45001 \[27\] |

Tabelle 6: Die Normenrahmen der Arbeitsschutzstudie.



##### Arbeitsplätze und Expositionsgruppen

Ein Arbeitsplatz ist ein Ort, an dem Menschen Zeit verbringen, und eine homogene Expositionsgruppe ist eine Gruppe von Beschäftigten mit denselben Aufgaben und daher derselben Exposition. Jede Gruppe hat eine Basis, an der sie die Zeit verbringt, die ihre Aufgaben frei lassen, und ihre Aufgaben: einen Aufenthalt an einem Punkt oder einen Rundgang über mehrere Punkte, mit den Minuten an jedem Punkt, der Anzahl pro Schicht und dem Abstand in Schichten. Eine Aufgabe kann den Prozess öffnen (Probenahme, Entleeren, Filterwechsel, Molchen, Wartung oder Verladen) und hat eine Tätigkeit, von Ruhe bis zu sehr schwerer Arbeit. **Aus der Anlage vorschlagen** (*Propose from the plant*) in der Registerkarte **Arbeitsplätze und Gruppen** (*Work points and groups*) fügt einen Punkt in jedem besetzten Gebäude des Geländes und neben jedem Element hinzu, das eine Person aufsucht, sowie die Gruppe der Leitstandsfahrer und die Gruppe der Anlagenfahrer vor Ort, die zweimal pro Schicht die Elemente abgehen. Wenn die Schaltfläche erneut gedrückt wird, fügt DWSIM nur hinzu, was fehlt, und die Punkte, die das Team entfernt oder verschoben hat, bleiben so, wie das Team sie hinterlassen hat.

Die Registerkarte **Stoffdaten** (*Compound data*) enthält die Arbeitsplatzgrenzwerte, die die Gefahrstoffexposition verwendet: NR-15 Anexo 11, den NIOSH REL und den OSHA PEL. Die ACGIH TLVs sind urheberrechtlich durch die ACGIH geschützt, daher liefert DWSIM sie nicht mit, und das Team kann sie eingeben.

##### Lärm

Die Registerkarte **Lärm** (*Noise*) berechnet die Schallleistung der Regelventile des Fließbilds mit IEC 60534-8-3 für Gas und IEC 60534-8-4 für Flüssigkeit \[13, 14\], der Pumpen, Verdichter und Expander nach ihrer Leistung (Bies und Hansen) und der Luftkühler nach der Umfangsgeschwindigkeit ihrer Ventilatoren. Dann berechnet sie die Ausbreitung des Schalls bis zum Boden mit ISO 9613-2 \[20\], in Oktaven von 63 Hz bis 8 kHz, mit dem Abstand, der Luftabsorption, dem Boden und der Abschirmung durch die große Ausrüstung und die Gebäude. Das Team kann die Schallleistung des Herstellers eingeben, eine Quelle auslassen oder eine Quelle hinzufügen, die DWSIM nicht modelliert, etwa eine Fackel oder einen befeuerten Erhitzer. Die Tagesdosis jeder Gruppe folgt ihrer Schicht an einem Tag, an dem jede Aufgabe anfällt, verglichen mit den Kriterien des Rahmens, und der Auslösewert ist eine Dosis von 50 %. Der Aufstellungsplan und das 3D-Fenster zeichnen die Lärmkarte in Bändern von 5 dB(A).



<a id="fig:pha_noise"></a>
![Die Registerkarte Lärm (<em>Noise</em>) des Beispiels: die Quellen, die Tagesdosis der Gruppen und der Pegel an den Arbeitsplätzen.](images/screens_pha/pha_17_noise.png)

*Abbildung 14: Die Registerkarte Lärm (<em>Noise</em>) des Beispiels: die Quellen, die Tagesdosis der Gruppen und der Pegel an den Arbeitsplätzen.*



##### Gefahrstoffe

Die Registerkarte **Gefahrstoffe** (*Chemicals*) schätzt die diffusen Emissionen jedes Elements aus seinen Bauteilen ab (Ventile, Pumpen- und Verdichterdichtungen, Sicherheitsventile, Verbindungen, offene Leitungsenden und Probenahmeanschlüsse), aus ihrem Medium und aus den mittleren Emissionsfaktoren von EPA-453/R-95-017 \[21\]. Sie verteilt die Emissionen auf die Arbeitsplätze im Freien mit einer Gaußschen Fahne im Wetter mit dem schwächsten Wind und der ungünstigsten Richtung für jeden Punkt und in einem Gebäude mit Ausrüstung mit einem ideal durchmischten Raum. Eine Aufgabe, die den Prozess öffnet, addiert ihre Spitze im Nahfeld des Beschäftigten, nach dem Zwei-Zonen-Modell der AIHA. Die Exposition einer Gruppe ist ihr zeitgewichteter Mittelwert über die Schicht mit ihren 15-Minuten-Spitzen, und bei einer Schicht von mehr als 8 Stunden sinkt der Grenzwert nach Brief und Scala. Bei einem Gemisch werden die Verhältnisse jeder Komponente zu ihrem Grenzwert addiert. Die Bewertung vergleicht die Exposition mit den Grenzwerten des Rahmens: über dem Grenzwert, über dem Auslösewert (die Hälfte des Grenzwerts) oder darunter.

##### Wärme

Die Registerkarte **Wärme** (*Heat*) findet die heißen Oberflächen des 3D-Anlagenmodells, die mehr als 5 °C wärmer sind als die Luft, mit ihrer Dämmung, und berechnet an jedem Arbeitsplatz die Lufttemperatur, die mittlere Strahlungstemperatur, die Globetemperatur (ISO 7726) und die natürliche Feuchttemperatur (Liljegren et al.) und daraus den WBGT \[19\]. Ein Punkt im Freien erhält die Sonne, wenn die Einstellungen die Sonneneinstrahlung angeben, und ein Punkt in einem Gebäude mit heißer Ausrüstung erhält dessen wärmere Luft. Die Grenzwerte beziehen sich auf die heißeste Stunde der Arbeit, daher nimmt DWSIM die 60 Minuten der Schicht jeder Gruppe, die am weitesten über dem Grenzwert ihrer eigenen Tätigkeit liegen, und vergleicht ihren mittleren WBGT und Energieumsatz $M$ (in W) mit dem Grenzwert, $56.7 - 11.5\log_{10}M$, und dem Auslösewert, $59.9 - 14.1\log_{10}M$. Das sind die Zahlen von NR-15 Anexo 3 und NR-09, des TLV und des Action Limit der ACGIH sowie des REL und des RAL des NIOSH, daher sind sie in den drei Rahmen gleich.



<a id="fig:pha_heat"></a>
![Die Registerkarte Wärme (<em>Heat</em>) des Beispiels: die heiße Oberfläche, die heißeste Stunde jeder Gruppe und das Klima an den Arbeitsplätzen.](images/screens_pha/pha_19_heat.png)

*Abbildung 15: Die Registerkarte Wärme (<em>Heat</em>) des Beispiels: die heiße Oberfläche, die heißeste Stunde jeder Gruppe und das Klima an den Arbeitsplätzen.*



##### Handventile

Die Registerkarte **Handventile** (*Manual valves*) prüft die Handventile des 3D-Anlagenmodells nach dem ABS Guide for Ergonomic Notations \[22\] und EN 12570 \[23\]. Für jedes Ventil findet DWSIM die Fläche, auf der der Bediener steht, den Boden oder eine Plattform innerhalb von 600 mm vom Ventil, und ob der Bediener über ein Geländer greifen muss. Es vergleicht die Höhe des Handrads oder des Hebels über dieser Fläche mit den Bereichen der Kategorie des Ventils und die Kraft am Rand mit 450 N zum Losbrechen des Ventils und mit der Betätigungskraft nach EN 12570. Die Kraft stammt aus einer Screening-Abschätzung des Drehmoments aus dem Druck am geschlossenen Ventil, bis das Team die Angabe des Herstellers eingibt. Die Bewertung lautet *Änderung nötig*, *Sollte verbessert werden* oder *In Ordnung*, und die Befunde sagen, was das Ventil in Ordnung bringt.

Wenn die Entwässerung der Anlage im 3D-Fenster gezeichnet ist, sind ihre Entleerungsventile handbetätigte Ventile wie die anderen. Eine Entleerung wird selten geöffnet, nämlich zur Wartung, deshalb gehören ihre Ventile zur Kategorie 3. Das erste Ventil jeder Entleerung zeigt außerdem, was die Entleerung aufnimmt und wohin sie geht. Ein Fluid, das brennt oder vergiftet und in einen offenen Trichter geleitet wird, und eine gefährliche Entleerung über dem Druck der Doppelabsperrung mit nur einem Ventil brauchen eine Änderung, weil die geschlossene Entwässerung und zwei Ventile in Reihe die übliche Praxis sind. Eine Entleerung, die heißer als 60 °C ist, sollte verbessert werden, weil das Fluid die Haut verbrennt, auf die es spritzt (ISO 13732-1 \[32\]): Der Bediener braucht Handschuhe und einen Gesichtsschutz, oder die Entleerung braucht einen Kühler.

Eine Entleerung, die kälter als 0 °C ist, sollte verbessert werden, weil das Ventil und seine Leitung vereisen und die Kälte die Haut verbrennt (ISO 13732-3 \[33\]): Der Bediener braucht isolierte Handschuhe und einen Gesichtsschutz. Eine Entleerung, die kälter als $-29$ °C ist, muss geändert werden, weil der Kohlenstoffstahl einer üblichen Entwässerung unter der Grenze spröde wird, die ASME B31.3 \[34\] für ihn ohne Kerbschlagprüfung festlegt. Eine solche Entleerung braucht eine Kaltentwässerungstrommel oder einen Verdampfer, oder der Behälter erwärmt sich, bevor er entleert wird.

##### Arbeiten in der Höhe

Die Registerkarte **Arbeiten in der Höhe** (*Work at height*) listet die Bühnen, die Leitern und die Treppen des 3D-Anlagenmodells auf: die Ringe der hohen Behälter, die Bühnen, die DWSIM an den Ventilen höher als 1.83 m hinzufügt, und den Zugang, den der Benutzer zeichnet, aus einem Vorschlag übernimmt oder in einem importierten Modell oder einer Punktwolke findet. Die Spalte Quelle sagt, woher jeder Ort stammt. Eine Bühne, an der ein Absturz höher als 0.5 m ist, braucht einen Handlauf auf 1.1 m, eine Knieleiste und eine Fußleiste (ISO 14122-3 \[29\]). Eine Leiter, die höher als 3 m steigt, braucht einen Rückenschutz oder eine Absturzsicherung, und über 10 m steigt sie in versetzten Abschnitten von höchstens 6 m (ISO 14122-4). Eine Treppe hat eine Neigung von 20 bis 45 Grad und ist mindestens 600 mm breit. Ein Ventil, das drosselt, wird oft bedient, deshalb erreicht man es besser über eine Treppe als über eine Leiter (ISO 14122-1). Arbeit an einem Ort höher als 2 m ist nach NR-35 \[30\] Arbeit in der Höhe. Die Zeit, um einen Ort und jedes Handventil zu erreichen, ist ein Screening-Wert: ein Weg von der Leitwarte auf einer um 30 % längeren Strecke als die Luftlinie, 5 s, um eine Leiter zu nehmen, und ein Aufstieg mit 0.25 m/s auf einer Leiter oder 0.35 m/s auf einer Treppe.

Wenn das Entlastungssystem der Anlage gezeichnet ist, gibt die Spalte Fackel die Strahlung ihrer Hochfackel an jedem Ort an, während sie die Spitzenentlastung verbrennt, nach dem einfachen Ansatz von API 521 \[31\]: 20 % der Wärme des Gases strahlen von einem Punkt an der Spitze des Schornsteins aus, ohne Wind und ohne Sonne. Personen können sich dort aufhalten, wo die Strahlung bis zu 1.58 kW/m$^2$ beträgt, 2 bis 3 Minuten lang handeln bis zu 4.73 kW/m$^2$ und bis zu 30 s lang handeln bis zu 6.31 kW/m$^2$. Deshalb braucht ein Ort über 4.73 kW/m$^2$ eine Änderung, und ein Ort über 1.58 kW/m$^2$ sollte verbessert werden. Eine geschlossene Bodenfackel hält ihre Flamme in ihrem Mantel, deshalb zählt die Studie ihre Strahlung nicht. Die Entlüftung eines Sicherheitsventils in die Atmosphäre endet 3 m über den Bühnen im Umkreis von 15 m, und eine Bühne, die das nicht erfüllt, braucht eine Änderung.

##### Das Risikoinventar

Die Registerkarte **Risikoinventar** (*Risk inventory*) (**PGR-Inventar** (*PGR inventory*) im brasilianischen Rahmen) fasst die Ergebnisse der anderen Registerkarten in einem Inventar zusammen: für jede Gruppe ihren Lärm, ihre Wärme, jede Verbindung, die sie einatmet, deren Gemisch, die Handventile, das Arbeiten in der Höhe, die Entleerungen und die Strahlung der Fackel, wenn die Gruppe in der Anlage arbeitet, mit der Quelle, dem möglichen Schaden und der Exposition gegenüber ihrem Grenzwert. DWSIM bewertet die Wahrscheinlichkeit von 1 bis 4 aus der Exposition über dem Grenzwert nach den Expositionskategorien der AIHA-Strategie \[28\] und die Schwere von 1 bis 4 aus dem Schaden des Stoffs nach den Einstufungen der Gesundheitswirkungen derselben Strategie. Die Stufe ist ihr Produkt: niedrig bis 3, mäßig bis 6, hoch bis 9 und kritisch ab 12. Das Team gibt seine eigenen Bewertungen ein, wo die von DWSIM nicht zutreffen, außerdem die vorhandenen Maßnahmen und die Maßnahme des Plans, und die Studie behält nur, was das Team eingegeben hat, damit das Inventar jeder Änderung der anderen Registerkarten folgt.



<a id="fig:pha_pgr"></a>
![Das Risikoinventar des Beispiels mit seiner Matrix aus Wahrscheinlichkeit und Schweregrad.](images/screens_pha/pha_21_pgr.png)

*Abbildung 16: Das Risikoinventar des Beispiels mit seiner Matrix aus Wahrscheinlichkeit und Schweregrad.*



#### Die Risikokarte {#sec:pha_riskmap}

Eine Risikokarte ist eine Zeichnung der Anlage mit einem Kreis an jedem Ort, an dem Menschen einem Risiko begegnen, und sie wird am Eingang jedes Bereichs ausgehängt. Ihre Farben stammen aus der Portaria 25/1994 der NR-5 \[25\]: Grün für physikalische, Rot für chemische, Braun für biologische, Gelb für ergonomische und Blau für Unfallrisiken. Jeder Kreis ist je nach Schweregrad des Risikos klein, mittel oder groß, und die Risiken eines Orts und einer Größe teilen sich einen Kreis in Sektoren. Die Registerkarte **Risikokarte** (*Risk map*) der Gruppe **Layout**, die im Rahmen Brasilien **Risikokarte (NR-5)** (*Risk map (NR-5)*) heißt, schlägt die Risiken aus dem vor, was die Studie bereits hat: die Lärmquellen, die heißen und kalten Oberflächen, die toxischen und ätzenden Komponenten der Elemente, die Exposition an den Arbeitsplätzen, die Handventile, Brand und Explosion jedes Elements mit brennbarem Material, den Druck jedes Behälters nach seinem TNT-Äquivalent, die rotierenden Maschinen, die Ausrüstung, die höher als 4 m ist, sowie den Kontrollraum, das Lager, die Werkstatt, das Umspannwerk und das Tor des Geländes. Der Sicherheitsausschuss (in Brasilien die CIPA) prüft die Karte: Er ändert die Größe oder den Text eines Risikos, legt die Risiken beiseite, die nicht zutreffen, und fügt eigene hinzu.



<a id="fig:pha_riskmap"></a>
![Die Registerkarte Risikokarte (<em>Risk map</em>) des Beispiels: die 10 Risiken, die DWSIM an 6 Orten vorschlägt.](images/screens_pha/pha_22_risk_map.png)

*Abbildung 17: Die Registerkarte Risikokarte (<em>Risk map</em>) des Beispiels: die 10 Risiken, die DWSIM an 6 Orten vorschlägt.*



**Im Aufstellungsplan zeigen** (*Show on the plot plan*) zeichnet die Kreise unter jedem Ort, und **In 3D anzeigen** (*Show in 3D*) zeichnet für jedes Risiko einen Ring auf den Boden in der Farbe seiner Gruppe (Abbildung [18](#fig:pha_3d_riskmap)). **Plakat speichern...** (*Save the poster...*) schreibt die Karte auf A3-Seiten im Querformat, als PDF oder PNG, mit dem Plan und der Tabelle der Risiken (Abbildung [19](#fig:pha_poster)). **Dokumentformular...** (*Document form...*) neben **Nach Excel exportieren...** wählt das Formular der Arbeitsmappe und des Plakats, Petrobras N-381 oder ISO 7200, und füllt seine Felder aus (Abschnitt [Dokumentformulare](247-zeichnungen-mit-cadcraft.md#sec:document_forms)).



<a id="fig:pha_3d_riskmap"></a>
![Die Risikokarte des Beispiels im 3D-Fenster.](images/screens_pha/pha_3d_risk_map.jpg)

*Abbildung 18: Die Risikokarte des Beispiels im 3D-Fenster.*





<a id="fig:pha_poster"></a>
![Das Plakat der Risikokarte des Beispiels auf einer A3-Seite.](images/screens_pha/pha_22b_poster.png)

*Abbildung 19: Das Plakat der Risikokarte des Beispiels auf einer A3-Seite.*



#### Einstellungen und Export

Die Registerkarte **Einstellungen** (*Settings*) enthält jede Annahme der Studie: die Temperaturen, bei denen eine Oberfläche heiß oder kalt ist, das toxische Kriterium, die Flächen, die Lochdurchmesser, die Ausflusskoeffizienten, die Wetterfälle, die Umgebungstemperatur und -feuchte, die Freisetzungshöhe, die Wärme- und Überdruckniveaus, die Explosionsstärke, die Tiefe einer Lache ohne Auffangwanne, die längste Freisetzung und die längste Exposition, die Luftwechsel eines Gebäudes, die Geländegrenze, die Windrichtung der 3D-Zeichnungen und die Grenzen der Häufigkeitskategorien. Weiter unten stehen die Einstellungen der explosionsgefährdeten Bereiche, der Gebäudeplatzierung, des Löschwassers, der Fluchtwege, der Risikokonturen und der Arbeitsschutzstudie. Klicken Sie auf **Anwenden und neu erstellen** (*Apply and build again*), um die Studie mit den neuen Werten auszuführen.

**Nach Excel exportieren...** (*Export to Excel...*) schreibt die ganze Studie in eine Arbeitsmappe, mit einem Blatt für jeden Teil: das Inventar, die Bereiche, die Komponenten nach Element, die Stoffdaten, die Freisetzungen, die Auswirkungen und ihre Zonen, die Gebäude, das PrHA-Arbeitsblatt, die Risikomatrix, die explosionsgefährdeten Bereiche, die Gebäudeplatzierung und ihre Beiträge, die Brandschutzabdeckung, den Löschwasserbedarf, die Fluchtwege und die vorgeschlagenen Ausgänge, das Individualrisiko, die Bevölkerung und die F-N-Kurve, die Lärmquellen und -dosen, die Gefahrstoffquellen und die Gefahrstoffexposition, die Wärmequellen und die Hitzebelastung, die Handventile, das Risikoinventar und die Risikokarte. Wenn die Studie Elemente vom KI-Assistenten enthält, listet die Arbeitsmappe sie in einem Blatt **KI-unterstützte Elemente** (*AI-assisted items*) auf.

Das Fenster Bericht (*Report*) des Menüs Ergebnisse (*Results*) hat einen Abschnitt für jeden Teil der Studie, der ein Ergebnis hat: **Quantitatives Risiko** (*Quantitative risk*), **Lärm am Arbeitsplatz** (*Occupational noise*), **Berufliche Gefahrstoffexposition** (*Occupational chemical exposure*), **Hitzebelastung am Arbeitsplatz** (*Occupational heat stress*), **Ergonomie der Handventile** (*Ergonomics of the manual valves*), **Inventar der Arbeitsplatzrisiken** (*Occupational risk inventory*) und **Risikokarte der Anlage** (*Risk map of the plant*), jeweils mit seinem Aufstellungsplan, seinen Tabellen und seiner Methode.

#### Hinweise und Prüfungen {#sec:pha_hints}

Das PrHA-Fenster hat dasselbe Feld **Hinweise** (*Hints*) wie das HAZOP-Fenster (Abschnitt [Hinweise und Prüfungen](255-hazop-studie.md#sec:hazop_hints)). Wenn eine Zeile des Arbeitsblatts oder ein Gebäude der Platzierung offene Hinweise hat, erscheint in ihrem Zeilenkopf eine Glühbirne: gelb für Information, orange, wenn einer der Hinweise eine Warnung ist. Das Feld zeigt die Hinweise der ausgewählten Zeile in der Registerkarte PrHA-Arbeitsblatt und des ausgewählten Gebäudes in der Registerkarte Gebäudeplatzierung, und in den anderen Registerkarten zeigt es die Hinweise der gesamten Studie. Die Schaltfläche **Hinweise** oben zählt die offenen Hinweise.

Die Prüfungen von DWSIM finden ein belegtes Gebäude, das die Platzierung zu verstärken oder zu verlegen verlangt, während die Empfehlungen des Arbeitsblatts es nicht nennen, jeden Sammelplatz innerhalb der Gefahrenzone eines Szenarios, einen größten Brand, der mehr Wasser braucht, als die Löschwasserentnahmestellen liefern, Kategorien nach den Empfehlungen, die schlechter als vorher oder ohne Notiz niedriger sind, eine Zeile mit dem höchsten Schweregrad ohne eine Empfehlung, die das Inventar isoliert, Kategorien des Teams, die zwei oder mehr Stufen von denen von DWSIM abweichen, und HAZOP-Empfehlungen für einen Knoten, den die PrHA-Zeilen nicht erwähnen. **Zurückstellen** (*Set aside*) verwirft einen Befund, den das Team abgewogen hat, und **Zeile anzeigen** (*Show the row*) springt zur Zeile oder zum Gebäude des Hinweises.

Die Schaltflächen unter dem Feld senden eine Anfrage an den KI-Assistenten von DWSIM über das Ausgewählte: **Diese Hypothese prüfen** (*Review this hypothesis*) (oder **Dieses Gebäude prüfen**, **Studie prüfen**), **Was fehlt?** und **Die Kategorien hinterfragen**. Der Assistent schreibt seine Punkte als Hinweise in das Feld, jeden mit seinem Beleg. Ein Hinweis des Assistenten zu einer Zeile kann eine Änderung an ihr enthalten: Text, den DWSIM zu den Ursachen, der Erkennung, den Empfehlungen oder den Notizen hinzufügt, und die Kategorien, die er festlegt. DWSIM schreibt die Änderung nur dann in die Zeile, wenn das Team auf **Die Änderung übernehmen** klickt.



<a id="fig:pha_hints"></a>
![Der Hinweis zu Hypothese 3 des Beispiels: eine Zeile mit Schweregrad IV ohne eine Empfehlung, die das Inventar isoliert.](images/screens_pha/pha_14_hints.png)

*Abbildung 20: Der Hinweis zu Hypothese 3 des Beispiels: eine Zeile mit Schweregrad IV ohne eine Empfehlung, die das Inventar isoliert.*



#### Beispiel: die zweistufige Trennanlage

Das Beispiel ist die zweistufige Trennanlage der HAZOP-Studie (Abschnitt [§](255-hazop-studie.md#sec:hazop)): Der Feed mit 30 bar geht zu V-100, und seine Flüssigkeit geht über LV-100 zu V-200 mit 8 bar. Ihr Standort, im 3D-Fenster gebaut, hat einen Kontrollraum 36 m östlich von V-100, ein Anlagenbüro in einem Container 45 m nördlich, ein Lager 32 m westlich, ein Verwaltungsgebäude 130 m entfernt im Südosten, zwei Hydranten, einen Sammelplatz 90 m westlich und einen Zaun von 120 m mal 120 m mit einem Tor auf der Westseite.

Das Inventar hat 12 Anlagenteile in 2 Bereichen, die 1945 kg enthalten, alles davon brennbar (Abbildung [1](#fig:pha_inventory)). V-100 enthält 1067 kg Flüssigkeit und 117 kg Dampf bei 29 bar g und 31.5 °C, und seine Gefahren sind *Brennbar*, *Über dem Flammpunkt*, *Entspannungsverdampfung* und *Druck*. Das kleine Leck im Gasraum von V-100 setzt 0.18 kg/s frei mit $7.4\times10^{-5}$ pro Jahr, und der Bruch setzt 707 kg/s in 0.2 s frei mit $3.5\times10^{-6}$ pro Jahr. Tabelle [7](#tab:pha_example_effects) gibt einige der Auswirkungen an.



<a id="tab:pha_example_effects"></a>



| **Auswirkung** | **Was sie erreicht** | **Schweregrad** |
|:---|:---|:---|
| Strahlbrand, kleines Leck im Gasraum von V-100, D 5 m/s | 5 kW/m$^{2}$ bei 2.6 m (Flamme von 6.5 m) | II Geringfügig |
| Lachenbrand, kleines Leck im Flüssigkeitsraum von V-100, D 5 m/s | 12.5 kW/m$^{2}$ bei 9.7 m, 1 % Letalität bei 10.5 m | III Kritisch |
| Feuerball, großes Leck im Gasraum von V-100 | 12.5 kW/m$^{2}$ bei 47.1 m, 5 kW/m$^{2}$ bei 81 m | III Kritisch |
| Flash-Fire, kleines Leck im Gasraum von V-200, F 1.5 m/s | UEG (3.31 %) bei 11.7 m, halbe UEG bei 16.5 m | III Kritisch |
| Explosion, kleines Leck im Gasraum von V-100, D 5 m/s | 0.1 bar bei 8.7 m, 0.03 bar bei 23.8 m | II Geringfügig |

Tabelle 7: Einige Auswirkungen des Beispiels.



Die Klassifizierung der explosionsgefährdeten Bereiche findet 35 Freisetzungsquellen: 22 davon ergeben eine Zone 2, die bis zu 3.6 m reicht, und 13 sind von vernachlässigbarer Ausdehnung. In der Gebäudeplatzierung (Abbildung [5](#fig:pha_siting)) hat der Kontrollraum ein individuelles Risiko von $1.6\times10^{-5}$ pro Jahr und die Entscheidung *Reduzieren (ALARP)*; die Explosionen machen 99 % seines Risikos aus. Das Anlagenbüro ist ein leichter Holzcontainer innerhalb der Zone 1 nach API RP 753, und seine Entscheidung lautet *Verlegen*. Das Lager ist nicht belegt, und das Verwaltungs- gebäude hat $2.0\times10^{-6}$ pro Jahr und *Reduzieren (ALARP)*. Der potenzielle Verlust von Menschenleben aller Gebäude beträgt $4.7\times10^{-4}$ pro Jahr.

Beide Hydranten erreichen V-100 und V-200, aber der Lachenbrand von V-100 bringt 139.1 kW/m$^{2}$ auf V-100 und der Strahlbrand von V-200 bringt 149.5 kW/m$^{2}$ auf V-200, sodass beide Behälter eine feste Kühlung brauchen und DWSIM an jedem eine Sprühanlage vorschlägt. Der Auslegungsbrand ist der Feuerball des Bruchs des Gasraums von V-100, der 223 L/min Kühlung und 1900 L/min Schlauchstrahlen verlangt, oder 255 m$^{3}$ Wasser für die 120 Minuten des Brandes (Abbildung [6](#fig:pha_coverage)). Die Fluchtwege haben 5 Posten, 1 Sammelplatz und 24 Gefahrenzonen. Das Flash-Fire eines Bruchs von Leitung 8 deckt den einzigen Sammelplatz bei Wetter F ab, deshalb ist ein zweiter Sammelplatz auf der anderen Seite der Anlage die Empfehlung.

Das Arbeitsblatt hat 28 Unfallhypothesen (Abbildung [10](#fig:pha_worksheet)): 7 sind tolerierbar und 21 sind mittel, und die Matrix enthält kein Risiko, das nicht tolerierbar ist. Für den Bruch des Gasraums von V-100 mit Häufigkeit A und Schweregrad IV empfiehlt DWSIM brennbare Gasdetektoren mit Alarm, ein fernbetätigtes Absperrventil zur Isolierung des Inventars von V-100, passiven Brandschutz und die Kühlung der benachbarten Anlagen, eine Überprüfung der Platzierung des Kontrollraums und eine quantitative Risikoanalyse des Risikos für die Öffentlichkeit jenseits der Standortgrenze. Die Prüfungen des Hinweisfelds stellen fest, dass das Anlagenbüro verlegt werden muss, dass das Flash-Fire von Leitung 8 den einzigen Sammelplatz abdeckt und dass vier Leitungen mit Schweregrad IV kein fernbetätigtes Absperrventil unter ihren Empfehlungen haben.

Die Risikokonturen zählen 172 Szenarien mit einer Häufigkeit (Abbildung [11](#fig:pha_risk)). Das höchste Individualrisiko beträgt $1.7\times10^{-4}$ pro Jahr, an den Elementen, und am Zaun erreicht es $6.9\times10^{-6}$ pro Jahr, was im ALARP-Bereich des Kriteriums für die Öffentlichkeit liegt. Der Kontrollraum hat ein Ortsrisiko von $2.2\times10^{-5}$ und ein Personenrisiko von $5.1\times10^{-6}$ pro Jahr. Die F-N-Kurve reicht bis 6 Todesopfer, durch die Explosionen der Leitungsbrüche im Wetter F, und bleibt im ALARP-Bereich, und der potenzielle Verlust an Menschenleben beträgt $1.9\times10^{-4}$ pro Jahr.

Wenn DWSIM die Arbeitsplätze und Gruppen vorschlägt, fügt es 5 Punkte und die beiden Gruppen hinzu. Die fünf Regelventile sind die einzigen Lärmquellen: PV-200 ist die lauteste mit 89.7 dB(A) Schallleistung, und der höchste Pegel der Karte beträgt 80.1 dB(A) daneben (Abbildung [14](#fig:pha_noise)). Die 17 Emissionsstellen geben insgesamt 0.632 kg/h ab, und die Gruppen atmen 0.076 und 0.078 ppm n-Hexan ein, bei einem NIOSH REL von 50 ppm. V-100 ist die einzige heiße Oberfläche, mit 31.5 °C, und die heißeste Stunde beider Gruppen hat einen WBGT von 22.5 °C bei Grenzwerten von 30.8 und 30.0 °C (Abbildung [15](#fig:pha_heat)). Das einzige Handventil, FV-100, hat sein Handrad 2020 mm über dem Boden, was außer Reichweite ist, daher braucht es eine Plattform, ein Kettenrad oder eine Spindelverlängerung. Das Risikoinventar hat 17 Risiken, die alle niedrig sind außer den Handventilen der Anlagenfahrer vor Ort, die hoch sind (Abbildung [16](#fig:pha_pgr)). Die Risikokarte hat 10 Risiken an 6 Orten: 2 große, 5 mittlere und 3 kleine (Abbildung [17](#fig:pha_riskmap)).

#### Einschränkungen

- Die Häufigkeiten sind die generischen aus dem Purple Book. Die mittleren und großen Lecks eines Behälters haben dort keine Häufigkeit, deshalb werden sie nicht zu Zeilen des Arbeitsblatts.

- Die Wirkungsmodelle sind Screening-Modelle über ebenem Gelände. Die Wolken folgen einer Gauß-Fahne, und die Explosionen folgen der TNO-Multi-Energy-Methode mit einer Explosionsstärke für die ganze Anlage.

- Die Positionen stammen aus dem 3D-Anlagenmodell und vom Standort des 3D-Fensters. Ein Volumen oder eine Länge, die DWSIM aus dem Layout schätzt, trägt ein Sternchen.

- Die Einteilung der explosionsgefährdeten Bereiche ist ein erster Vorschlag, und das Team prüft sie an der Norm, bevor sie in die Zeichnungen übernommen wird.

- DWSIM weiß nicht, wie stark eine Empfehlung die Häufigkeit oder die Schwere senkt, deshalb legt das Team die Kategorien nach den Empfehlungen fest.

- Das Arbeitsblatt der PrHA wird in eine Excel-Arbeitsmappe exportiert. Das Fenster „Bericht“ hat Abschnitte für das quantitative Risiko, die arbeitsmedizinische Studie und die Risikokarte, aber keinen für das Arbeitsblatt.

- Das individuelle Risiko wird für eine Person im Freien berechnet, die nicht flieht, mit den Screening-Modellen über ebenem Gelände; die Konturen sind daher eine erste Schätzung für die Standortwahl und die Flächennutzungsplanung.

- Die arbeitsplatzbezogenen Expositionen sind Schätzungen aus Modellen für eine Anlage im Normalbetrieb. Die Emissionsfaktoren beschreiben eine Anlage ohne Leckerkennungs- und Reparaturprogramm, die Registerkarte für Hitze nimmt einen Satz Wetterbedingungen, und das Drehmoment eines Ventils ist eine Screening-Schätzung. Das Team prüft die hohen und kritischen Risiken mit Messungen, bevor es danach handelt.

- Das Risikoinventar und die Risikokarte decken die Agenzien ab, die DWSIM in der Studie, im 3D-Anlagenmodell und am Standort finden kann. Vibration, Strahlung, enge Räume, Hautkontakt und die Risiken der Tätigkeiten sind darin nicht enthalten, deshalb ergänzt das Team sie.

- Die Brand- und Gaserfassung nimmt die Wolken der Screening-Modelle in der Freisetzungshöhe der Einstellungen, ohne Hindernisse oder Einschluss, und die Reichweite eines Flammenmelders aus der Quadratwurzel der Wärmefreisetzung. Ihre Ziele und Bemessungsbrände sind Standardwerte, die das Team festlegt.

#### Literatur

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3rd ed., Wiley/AIChE, New York, 2008.

Committee for the Prevention of Disasters, Methods for the Determination of Possible Damage (Green Book), CPR 16E, The Hague, 1992.

API Recommended Practice 581, Risk-Based Inspection Methodology, 3rd ed., American Petroleum Institute, Washington, 2016.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, The Hague, 1999.

Committee for the Prevention of Disasters, Methods for the Calculation of Physical Effects (Yellow Book), CPR 14E, 3rd ed., The Hague, 1997.

IEC 60079-10-1:2020, Explosive atmospheres, Part 10-1: Classification of areas, Explosive gas atmospheres, International Electrotechnical Commission, Geneva, 2020.

API Recommended Practice 752, Management of Hazards Associated with Location of Process Plant Permanent Buildings, American Petroleum Institute, Washington.

API Recommended Practice 753, Management of Hazards Associated with Location of Process Plant Portable Buildings, American Petroleum Institute, Washington.

AIGA 093/16, Guideline for the Location of Occupied Buildings in Industrial Gas Plants, Asia Industrial Gases Association, Singapore, 2016.

Health and Safety Executive, Reducing Risks, Protecting People (R2P2), HSE Books, Sudbury, 2001.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

CETESB, Norma P4.261, Risco de Acidente de Origem Tecnológica: Método para Decisão e Termos de Referência, Companhia Ambiental do Estado de São Paulo, São Paulo.

IEC 60534-8-3, Industrial-process control valves, Part 8-3: Noise considerations, Control valve aerodynamic noise prediction method, International Electrotechnical Commission, Genf.

IEC 60534-8-4, Industrial-process control valves, Part 8-4: Noise considerations, Prediction of noise generated by hydrodynamic flow, International Electrotechnical Commission, Genf.

Ministério do Trabalho e Emprego, NR-15, Atividades e Operações Insalubres, Anexos 1, 3 e 11, Brasília.

Ministério do Trabalho e Emprego, NR-09, Avaliação e Controle das Exposições Ocupacionais a Agentes Físicos, Químicos e Biológicos, Anexo 3, Brasília.

FUNDACENTRO, NHO 01, Avaliação da Exposição Ocupacional ao Ruído, São Paulo, 2001.

FUNDACENTRO, NHO 06, Avaliação da Exposição Ocupacional ao Calor, 2. Aufl., São Paulo, 2017.

ISO 7243:2017, Ergonomics of the thermal environment, Assessment of heat stress using the WBGT index, International Organization for Standardization, Genf, 2017.

ISO 9613-2:1996, Acoustics, Attenuation of sound during propagation outdoors, Part 2: General method of calculation, International Organization for Standardization, Genf, 1996.

U.S. Environmental Protection Agency, Protocol for Equipment Leak Emission Estimates, EPA-453/R-95-017, Research Triangle Park, 1995.

American Bureau of Shipping, Guide for Ergonomic Notations, Houston, 2021.

EN 12570, Industrial valves, Method for sizing the operating element, European Committee for Standardization, Brüssel.

Ministério do Trabalho e Emprego, NR-1, Disposições Gerais e Gerenciamento de Riscos Ocupacionais, Brasília.

Ministério do Trabalho e Emprego, NR-5, Comissão Interna de Prevenção de Acidentes, und Portaria 25 vom 29. Dezember 1994 (Risikokarte), Brasília.

ACGIH, TLVs and BEIs, American Conference of Governmental Industrial Hygienists, Cincinnati.

ISO 45001:2018, Occupational health and safety management systems, Requirements with guidance for use, International Organization for Standardization, Genf, 2018.

Jahn, S. D., Bullock, W. H., Ignacio, J. S., A Strategy for Assessing and Managing Occupational Exposures, 4. Aufl., AIHA, Falls Church, 2015.

ISO 14122, Safety of machinery, Permanent means of access to machinery, Parts 1, 3 and 4, International Organization for Standardization, Geneva, 2016.

Ministério do Trabalho e Emprego, NR-35, Trabalho em Altura.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

ISO 13732-1:2006, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 1: Hot surfaces, International Organization for Standardization, Geneva, 2006.

ISO 13732-3:2005, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 3: Cold surfaces, International Organization for Standardization, Geneva, 2005.

ASME B31.3-2022, Process Piping, The American Society of Mechanical Engineers, New York, 2022.

ISA-TR84.00.07-2026, Guidance on the Evaluation of Fire, Combustible Gas, and Toxic Gas System Effectiveness, International Society of Automation, Research Triangle Park, 2026.

