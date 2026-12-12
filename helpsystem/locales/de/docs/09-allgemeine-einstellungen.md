# Allgemeine Einstellungen

Auf die Einstellungen der Anwendung greifen Sie über den Menüpunkt **Bearbeiten \> Allgemeine Einstellungen** (*Edit \> General Settings*) zu (Abbildung [1](#fig:generalconfig1)):



<a id="fig:generalconfig1"></a>
![<span id="fig:generalconfig1" data-label="fig:generalconfig1"></span>Abschnitt Allgemeine Einstellungen.](images/screens58/cui_gensettings.png)

*Abbildung 1: <span id="fig:generalconfig1" data-label="fig:generalconfig1"></span>Abschnitt Allgemeine Einstellungen.*



#### Löser

Die Registerkarte Löser zeigt eine Gruppe von Einstellungen an, mit denen das Verhalten des Lösers von DWSIM gesteuert wird. Weitere Einzelheiten finden Sie im Wiki-Artikel[Solver Configuration](http://dwsim.inforside.com.br/wiki/index.php?title=Solver_Configuration).

#### Fließbild

##### Fließbildobjekte ausschneiden, kopieren und einfügen

- **Komponenten** (*Compounds*): steuert, wie Komponenten beim Ausschneiden, Kopieren und Einfügen behandelt werden.

- **Stoffdatenpakete** (*Property Packages*): steuert, wie Stoffdatenpakete beim Ausschneiden, Kopieren und Einfügen behandelt werden.

##### Rückgängig/Wiederholen

- **Fließbild neu berechnen**: legt fest, ob das Fließbild nach dem Rückgängigmachen und Wiederholen neu berechnet wird.

##### Objekteditoren

- **Mehrere Editoren aktivieren** (*Enable multiple editors*): erlaubt die gleichzeitige Anzeige mehrerer Objekteditoren.

- **Editoren beim Aufheben der Auswahl schließen** (*Close editors on deselecting*): schließt die Editoren, sobald die Auswahl des bearbeiteten Objekts aufgehoben wird.

- **Standard-Anfangsplatzierung** (*Default initial placement*): Standardort für die Anzeige der Objekteditoren.

#### Benutzerdatensätze

Auf der Registerkarte Datenbank haben Sie Optionen, um benutzerdefinierte Datensätze für Komponenten und Wechselwirkungsparameter zu entfernen, hinzuzufügen und zu bearbeiten.

#### Benutzerkomponenten

Fügen Sie Verweise auf JSON-Dateien mit Reinstoffdaten hinzu, damit sie beim Start für alle vorhandenen und neuen Fließbilder verfügbar sind:




![](images/screens88/Captura de tela 2024-07-09 141433.png)



#### Sicherung

Die Registerkarte Sicherung hat Optionen, mit denen Sie die Häufigkeit des Speicherns der Sicherungsdatei steuern. Sie können außerdem festlegen, dass eine vorhandene Datei unter einem anderen Namen gespeichert wird, anstatt sie zu überschreiben.

#### <span id="subsec:Other" label="subsec:Other"></span>Sonstiges

##### Meldungen

- **Tipps anzeigen**: zeigt kontextabhängige Tipps im Informationsfenster (Protokoll) des Fließbildes an.

- **Anzeigen ”Neuigkeiten”**: zeigt ein Fenster mit Informationen darüber an, was in der laufenden Version neu ist.

##### Debug-Modus

- **Debug-Stufe**: steuert die Menge der Informationen, die beim Lösen der Simulation in das Informationsfenster (Protokoll) des Fließbildes geschrieben werden.

- **Konsolenausgabe umleiten**: leitet die Ausgabe der Konsole in das Konsolenfenster innerhalb von DWSIM um.

##### Sprache der Benutzeroberfläche

- **Sprache** (*Language*): legt die Sprache der Benutzeroberfläche fest. Erfordert einen Neustart.

##### CAPE-OPEN

- **Feste Phasen entfernen...**: Das dient der Kompatibilität mit ChemSep. Wenn diese Option aktiviert ist, blendet DWSIM die feste Phase in Stoffströmen vor CAPE-OPEN-Grundoperationen (*CAPE-OPEN Unit Operations*) aus.

##### Stoffkonstanten der Komponenten (*Compound Constant Properties*)

- **Stoffkonstanten der Komponenten ignorieren...**: Wenn diese Option aktiviert ist, verwendet DWSIM nicht die Stoffkonstanten aus den geladenen Simulationsdateien, sondern die Daten aus den Komponentendatenbanken selbst.

##### Einstellungen der DWSIM/Python-Bridge

- **Pfad der Python-Binärdateien**: Legt den Pfad fest, in dem sich die GNU-Octave-Binärdateien befinden. Das ist nur erforderlich, wenn Sie DWSIM unter Windows ausführen.

- **Zeitlimit des Python-Prozesses**: Legt das Zeitlimit für die Octave-Prozesse in Minuten fest.

