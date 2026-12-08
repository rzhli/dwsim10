# Komponenten-Editor

#### Einführung

Der neue Komponenten-Editor (*Compound Creator*) ist ein Komplettersatz für die Werkzeuge User Compound und Hypothetical Creator in DWSIM. Er ermöglicht es, experimentelle Daten sowie UNIFAC-Strukturinformationen zu verwenden, um alle konstanten und temperaturabhängigen Eigenschaften einer Komponente zu berechnen und/oder zu schätzen, die in keiner der Standarddatenbanken (DWSIM und ChemSep) verfügbar ist.




![](images/screens64/Img_v43_030.png)



Um das Werkzeug zu öffnen, können Sie die Karte Komponenten und Daten (*Compounds and Data*) des Startbildschirms verwenden oder zu Datei \> Neu \> Komponenten-Editor-Studie (*File \> New \> Compound Creator Study*) gehen.

#### Dateneingabe der konstanten Eigenschaften

Geben Sie eine eindeutige ID für die Komponente ein. Es kann eine beliebige ganze Zahl sein (eine zufällige fünfstellige ganze Zahl genügt). Geben Sie einen Namen für die Komponente ein.

DWSIM erleichtert die Berechnung der meisten Eigenschaften, wenn Sie einige UNIFAC-Strukturinformationen eingeben. Mit den UNIFAC-Strukturinformationen berechnet DWSIM alle Eigenschaften, bei denen das danebenstehende Kontrollkästchen aktiviert ist. Nichts hindert Sie daran, in diese Textfelder Ihren eigenen Wert einzugeben, aber wenn das Kontrollkästchen aktiviert ist und Sie die UNIFAC-Strukturinformationen ändern, aktualisiert DWSIM den Wert mit seiner eigenen Berechnung.




![](images/screens64/Compcreator0005.png)






![](images/screens64/Compcreator0016.png)



Eigenschaftsfelder mit blauem Hintergrund sind nicht zwingend erforderlich, werden aber benötigt, wenn Sie Ihre Komponente zum Beispiel in einer Simulation mit den Modellen PC-SAFT, Chao-Seader und/oder Grayson-Streed verwenden möchten.

#### Temperaturabhängige Eigenschaften

Standardmäßig werden die temperaturabhängigen Eigenschaften von den internen Routinen von DWSIM berechnet. Wenn Sie aber tabellierte Daten haben, können Sie damit DWSIM veranlassen, Koeffizienten zu erzeugen und stattdessen diese zu verwenden.

Nehmen wir zum Beispiel an, Sie haben einige Daten zur Flüssigkeitsdichte. Sie können sie in die Tabelle Flüssigkeitsdichte (*Liquid Density*) eingeben (achten Sie nur darauf, dass die aktuellen Einheiten mit Ihren übereinstimmen) und auf „Regressieren“ (*Regress*) klicken. Falls bei der Regression etwas schiefgelaufen ist, teilt DWSIM Ihnen das im Textfeld unter den Schaltflächen mit.




![](images/screens64/Compcreator0006.png)






![](images/screens64/Compcreator0007.png)



Um die regressierten Daten anzuzeigen, klicken Sie auf „Regression anzeigen“. Sie sollten Ihre Punkte und eine Linie sehen, die die angepasste Gleichung darstellt, die DWSIM in Ihren Simulationen verwenden wird.




![](images/screens64/Compcreator0008.png)



#### Import von Daten aus Online-Quellen

Sie können Komponentendaten aus einigen Online-Quellen wie der Datenbank Cheméo importieren. Gehen Sie zu Komponente \> Daten aus Online-Quellen importieren und probieren Sie die verfügbaren Optionen aus.

Nachdem Sie den Import der Daten aus den Online-Quellen abgeschlossen haben, werden alle zuvor in die Textfelder eingegebenen Daten für die Eigenschaften überschrieben, die Sie ausgewählt haben.




![](images/screens64/Img_v43_030.png)



#### Import von Reinstoffdaten aus NIST ThermoML

DWSIM wird mit einem Offline-Cache von experimentellen Reinstoffdaten ausgeliefert, die aus dem NIST ThermoML Archive extrahiert wurden. Damit erhalten Sie eine vollständig ausgefüllte Komponente (kritische Eigenschaften, Normalsiede- und Schmelzpunkt, Schmelzenthalpie, Wärmekapazität im idealen Gaszustand und Korrelationen des Dampfdrucks), ohne dass Sie eine Internetverbindung oder ein Cheméo-Konto benötigen.

Der Import wird an zwei Stellen gestartet: über den Eintrag **Lokaler ThermoData-Index...** (*Local ThermoData Index...*) des Menüs **Aus anderen Quellen hinzufügen** (*Add From Other Sources*) im Schritt Komponenten (*Compounds*) des Assistenten Neue Simulation (*New Simulation*) und über **Einstellungen \> Allgemeine Einstellungen \> Komponenten** (*Settings \> General Settings \> Compounds*) in einer bereits geladenen Simulation.

Geben Sie einen Namen, eine CAS-Nummer oder einen InChIKey in das Suchfeld ein und wählen Sie eine Komponente aus der Ergebnisliste. Der Import führt dann die folgenden Schritte aus:

1.  Er sammelt alle ThermoML-Datensätze der ausgewählten Komponente aus dem lokalen LiteDB-Cache über alle Quellen und wählt für jede Eigenschaft den besten Datensatz aus (bevorzugt werden von der Quelle bereitgestellte Anpassungen, dann mehr Datenpunkte, dann die jüngste Veröffentlichung).

2.  Für Eigenschaften, die nur als (T, Wert)-Punktmengen vorliegen, passt er eine DIPPR-101-Gleichung für den Dampfdruck an, wenn genügend Punkte verfügbar sind.

3.  Wenn der Datensatz keine SMILES-Zeichenfolge enthält (bei ThermoML üblich), ermittelt er eine aus PubChem anhand des InChIKey, der CAS-Nummer oder des Namens der Komponente.

4.  Er zerlegt die SMILES-Zeichenfolge automatisch in Joback-, UNIFAC- und Modified-UNIFAC-Gruppen (Dortmund).

5.  Er füllt alle verbleibenden Lücken über eine Kette von Schätzverfahren: Joback für kritische Eigenschaften, Siede- und Schmelzpunkte, Bildungsenergien, Schmelzwärme und Cp im idealen Gaszustand; Lee-Kesler für den azentrischen Faktor; Rackett für die Flüssigkeitsdichte. Wenn der Dampfdruck weder bereitgestellt noch angepasst wurde, greift DWSIM zur Laufzeit auf seine eingebaute Lee-Kesler-Pvp-Korrelation zurück.

Experimentelle Werte aus ThermoML haben immer Vorrang vor geschätzten Werten. Das Feld **Kommentare** (*Comments*) der entstehenden Komponente wird mit einem Herkunftsblock gefüllt, der für jede Eigenschaft angibt, ob der Wert aus einer Quelle stammt (mit DOI-Zitat), aus einer lokalen Kurvenanpassung oder welches Schätzverfahren ihn erzeugt hat. So können Sie die Herkunft jeder Zahl prüfen, nachdem die Komponente Ihrer Simulation hinzugefügt wurde.

Das Offline-Paket wird bei der ersten Verwendung des Imports automatisch von einem öffentlichen Spiegelserver heruntergeladen und unter` %LOCALAPPDATA%/DWSIM/PureCompound` gespeichert (oder im XDG-Äquivalent unter Linux/macOS). Spätere Suchen greifen nur auf die lokale Datenbank zu.

#### Erstellen der Komponente




![](images/screens64/Img_v43_031.png)



Wenn alles in Ordnung ist, können Sie die Daten Ihrer Komponente in einer XML-Datenbankdatei speichern. Gehen Sie zu Komponente \> Daten in XML-Datenbank exportieren (*Export Data to XML Database*). Die XML-Datenbank hat den Vorteil, dass sie mehrere Komponenten in einer einzigen Datei verwalten kann.

Sie können Ihre Komponente auch in eine einzelne JSON-Datei exportieren. Das JSON-Dateiformat lässt sich bei Bedarf sehr einfach bearbeiten:




![](images/screens64/Img_v43_032.png)



Sie können die Daten Ihres Komponenten-Editors außerdem in einer Datei speichern, wenn Sie sie später ändern müssen oder als Ausgangspunkt für eine andere Komponente verwenden möchten (Datei \> Speichern unter (*File \> Save As*)):




![](images/screens64/Compcreator0016.png)



#### Hinzufügen der Komponente zu einer Simulation

##### Laden von Komponenten aus XML-Datenbanken

Um Ihre Komponente in eine Simulation zu laden, gehen Sie zu Einstellungen \> Allgemeine Einstellungen \> Benutzerdefinierte Datensätze und klicken Sie auf Benutzerdatensatz hinzufügen (*Add User Dataset*). Wählen Sie Ihre XML-Datenbankdatei aus und klicken Sie auf Öffnen. Erstellen Sie eine neue Simulation und prüfen Sie, ob Ihre Komponente in der Liste steht (sie sollte die letzte sein):




![](images/screens64/Img_v43_034.png)



##### Laden von Komponenten aus JSON-Dateien

Sie können eine Komponente direkt über das Menü Aus anderen Quellen hinzufügen (*Add From Other Sources*) im Schritt Komponenten (*Compounds*) des Assistenten Neue Simulation (*New Simulation*) und über den Bereich Simulationseinstellungen (*Simulation Settings*) aus einer JSON-Datei laden.




![](images/screens64/Img_v43_001.png)



##### Hinweise

Wenn Sie Ihre Komponente zur Simulation hinzugefügt haben, können Sie die Daten mit dem Hilfsprogramm Reinstoffeigenschaften bearbeiten, aber diese Änderungen gelten nur für die aktuelle Simulation. Wenn Sie dauerhafte Änderungen vornehmen müssen, müssen Sie Ihre Komponente mit dem Komponenten-Editor (*Compound Creator*) speichern oder die XML- oder die JSON-Datei direkt bearbeiten und neu laden.

Wenn Sie tabellierte Daten zur Flüssigkeitsdichte eingeben, um eine experimentelle Kurve zu erstellen, denken Sie daran, die Option „Experimentelle Daten zur Flüssigkeitsdichte verwenden“ im Konfigurationsfenster des Stoffdatenpakets zu aktivieren, weil DWSIM sonst für die Schätzung der Flüssigkeitsdichte die Rackett-Korrelation verwendet.




![](images/screens64/Compcreator0020.png)



