# Das Fenster

Die Eingaben stehen links und die Ergebnisse rechts. **Fall laden** (*Load case*) und **Fall speichern** (*Save case*) lesen und schreiben alles, was das Fenster enthält, in eine Datei mit der Erweiterung `.dwrsc`. Eine Falldatei mit dem Namen des Fließbildes, die daneben gespeichert ist, wird geladen, wenn sich das Fenster öffnet.

#### Lagerstättensimulator

**Prüfung** (*Check*) sucht in der Python-Umgebung, deren Pfad angegeben ist, nach der Linux-Shell, nach Python und nach den OPM-Paketen und sagt, was fehlt. **Installieren** (*Install*) erstellt die Umgebung und lädt OPM Flow herunter. Der Pfad liegt innerhalb der Linux-Umgebung (standardmäßig `~/dwsim-opm/venv`) und darf Buchstaben, Ziffern und die Zeichen `/ . _ - ~` enthalten.

#### Lagerstättenmodell

Das Lagerstättenmodell wird über seinen Windows-Pfad angegeben oder über einen Pfad innerhalb von WSL, wenn er mit `/` oder `~` beginnt. Der Ausgabeordner des Lagerstättensimulators ist `rc_out` neben dem Lagerstättenmodell, falls kein anderer angegeben ist. **Lagerstättenmodell lesen** (*Read the reservoir model*) startet den Simulator, listet die Einheiten des Lagerstättenmodells, seine Berichtsschritte, Bohrungen und Gruppen auf und beendet ihn wieder.

Das Werkzeug führt eine Kopie des Lagerstättenmodells aus (mit `_RC` im Namen), die die Ergebnisvektoren anfordert, die die Kopplung liest. Die Originaldatei bleibt unverändert.

#### Fließbild

Rohrnetz der Bohrungen:  
das Netz, dessen Source-Blöcke für die Förderbohrungen stehen.

Zusammensetzung des Stocktank-Öls aus, Zusammensetzung des Separatorgases aus:  
zwei Stoffströme des Fließbildes. Es werden nur ihre Zusammensetzungen verwendet. Die Öl- und Gasraten der Lagerstätte sind Volumina unter Standardbedingungen; sie werden zu Molmengen dieser beiden Gemische und zu Wasser, wenn die Bohrung welches fördert.

Wasserkomponente:  
die Komponente, die das geförderte Wasser erhält.

Dichte des Stocktank-Öls:  
rechnet das Ölvolumen in Masse um. Es muss die Dichte sein, die das Lagerstättenmodell verwendet (Schlüsselwort `DENSITY`). Bei Null wird sie dem Stoffdatenpaket des Fließbildes entnommen.

#### Bohrungen

Jede Förderbohrung des Lagerstättenmodells wird einem Source-Block des Netzes zugeordnet. **Bohrungen anhand des Namens den Quellen zuordnen** (*Map the wells to the sources by name*) füllt die Tabelle für die Quellen, deren Tag den Namen der Bohrung enthält. Während des Laufs wird die Quelle auf den Massenstrom der Bohrung gesetzt, und der Druck, den das Netz dort findet, geht an die Lagerstätte zurück.

#### Kopplung

Relaxation der THP-Grenze:  
der Bruchteil des Abstands zwischen der aktuellen Grenze und dem Druck des Netzes, um den sich die Grenze in jedem Schritt bewegt. Ein Wert von 0.5 ist ein guter Anfang; bei 1 wird der Druck des Netzes unverändert übernommen.

Größte Änderung der THP-Grenze pro Schritt:  
in der Druckeinheit des Lagerstättenmodells. Eine Grenze, die über das springt, was eine Bohrung liefern kann, veranlasst den Lagerstättensimulator, die Bohrung zu schließen, und die Bohrung bleibt geschlossen, wenn die Grenze wieder sinkt. Eine Schranke von wenigen bar pro Schritt lässt die Rate der Grenze folgen. Bei Null gibt es keine Schranke.

Fließbildlösung wiederverwenden:  
überspringt die Lösung des Fließbildes in einem Schritt, in dem sich die Raten jeder Bohrung seit der letzten Lösung um weniger als diesen Bruchteil geändert haben.

Zeitlimit einer Fließbildlösung:  
Ein Schritt, dessen Fließbild sich in dieser Zeit nicht löst, gilt als fehlgeschlagen.

Auszuführende Berichtsschritte:  
Bei Null wird das Lagerstättenmodell bis zu seinem Ende ausgeführt.

Lagerstätte allein ausführen:  
behält die THP-Grenzen des Lagerstättenmodells bei und lässt das Fließbild weg. Das ist die Referenz, mit der ein gekoppelter Lauf verglichen wird.

#### Rückführungen vom Fließbild zur Lagerstätte

Eine Rückführung liest nach jedem Schritt einen Wert aus dem Fließbild und setzt ihn für den nächsten Schritt in der Lagerstätte.







| **Rückführung** (*Return*) | **Was sie setzt** |
|:---|:---|
| Gas injection, Water injection | Die Injektionsrate einer Gruppe (`GCONINJE`; die Injektionsbohrungen der Gruppe gehen in die Gruppenregelung über) oder einer einzelnen Injektionsbohrung (`WCONINJE`). |
| Oil, Gas, Water or Liquid production limit | Die Grenze einer Gruppe (`GCONPROD`). Der Lagerstättensimulator verteilt die Kürzung nach den Gruppenregeln des Lagerstättenmodells auf die Bohrungen. |
| Lift gas supply | Die Lift-Gas-Rate jeder Förderbohrung einer Gruppe (`WELTARG ... LIFT`), gleichmäßig oder nach den angegebenen Gewichten aufgeteilt. Die Lift-Tabellen der Bohrungen benötigen die Lift-Gas-Achse. |



Der Wert stammt aus einem Stoffstrom, der als Gas, als Wasser oder als Stocktank-Öl (Standardvolumen) gelesen wird, aus einer Eigenschaft eines beliebigen Objekts oder aus einer Konstanten. Er wird mit dem Faktor multipliziert, zwischen dem Minimum und dem Maximum gehalten und kann untergedämpft werden. Konstanten und Schranken stehen in den Einheiten des Lagerstättenmodells; ein Maximum von Null bedeutet unbegrenzt. Das Ziel ist eine Gruppe des Lagerstättenmodells oder, bei den Injektions-Rückführungen, eine Injektionsbohrung.

#### Tabellen für das Lagerstättenmodell

Zwei Tabellen lassen sich aus dem Fluid des Fließbildes erzeugen, damit die Lagerstätte und die Oberfläche mit demselben Fluid arbeiten.

Black-Oil-PVT:  
die Schlüsselwörter `DENSITY`, `PVTO`, `PVDG` und `PVTW`, erzeugt durch Rekombination des Stocktank-Öls mit dem Separatorgas bei jedem Gas-Öl-Verhältnis, bis zum Blasenpunkt bei der Lagerstättentemperatur gebracht mit dem Stoffdatenpaket des Fließbildes. Die Dichte des Stocktank-Öls der Tabelle wird in das Fenster kopiert.

Lift-Tabelle:  
eine `VFPPROD`-Tabelle für ein Steigrohr, das durch seine Länge, seinen vertikalen Anstieg und seinen Durchmesser gegeben ist, berechnet mit der Grundoperation Rohr über die aufgeführten Ölraten, Bohrlochkopfdrücke, Wasseranteile, Gas-Öl-Verhältnisse und Lift-Gas-Raten. Punkte, bei denen die Bohrung nicht fließen kann, werden extrapoliert und in der Statuszeile gezählt.

Jede Tabelle wird als Include-Datei gespeichert. Die PVT-Tabelle kommt in den Abschnitt `PROPS` des Lagerstättenmodells, an die Stelle der Schlüsselwörter, die sie ersetzt; die Lift-Tabelle kommt in den Abschnitt `SCHEDULE`, vor die Bohrungsregelungen, die sie verwenden.

#### Ausführung und Ergebnisse

**Ausführen** (*Run*) speichert eine private Kopie des Fließbildes und arbeitet auf ihr, sodass das geöffnete Fließbild unverändert bleibt und während des Laufs benutzbar ist. **Anhalten** (*Stop*) beendet den Lauf nach dem aktuellen Schritt und behält, was berechnet wurde. Die Ergebnisse folgen dem Lauf:

Zusammenfassung:  
kumulatives Öl, Endrate und Enddruck, die Fließbildlösungen, die gelungen und die fehlgeschlagen sind, und die Hinweise zum Lauf.

Feld:  
Öl, Gas und Wasser der gekoppelten Bohrungen über der Zeit, mit der Injektion und dem mittleren Lagerstättendruck.

Bohrungen:  
Ölrate und THP-Grenze jeder Bohrung über der Zeit und eine Tabelle mit dem Gas-Öl-Verhältnis, dem Wasseranteil, dem Bohrlochsohlendruck, der THP-Grenze und dem Druck des Netzes je Schritt.

Rückführungen:  
der Wert, der bei jeder Rückführung galt, und der aus dem Fließbild gelesene Wert, Schritt für Schritt.

Protokoll:  
die Meldungen des Laufs.

**CSV exportieren** (*Export CSV*) schreibt die drei Tabellen in eine Datei.

#### Hinweise zu einem Lauf

Die Hinweise auf der Registerkarte Zusammenfassung zeigen, was einen Blick verdient:

Das Fließbild hat sich in einigen Schritten nicht gelöst:  
In diesen Schritten behielten die THP-Grenzen und die Rückführungen die Werte des letzten guten Schrittes. Die Kopie des Fließbildes wird vor dem nächsten Schritt erneut geladen. Ein Rohrnetz löst sich bei sehr kleinen Raten schlecht; Bohrungen, die das Lagerstättenmodell auf eine kleine Rate kürzt, können Förderung verlieren, während die Grenze auf dem Wert des letzten guten Schrittes bleibt.

Die Lagerstätte hat weniger als das Ziel injiziert:  
Die Injektionsbohrung ist geschlossen oder an ihrer Druckgrenze.

Die Grenze hat nie gewirkt:  
Die Gruppe blieb während des gesamten Laufs unter der Grenze.

Bohrungen haben aufgehört zu fördern:  
mit dem Schritt, in dem jede aufgehört hat.

