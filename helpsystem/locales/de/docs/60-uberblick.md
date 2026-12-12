# Überblick

Das Werkzeug Löslichkeit und Lösungsmittel-Screening (*Solubility and Solvent Screening*) berechnet, wie viel einer festen Komponente sich in den anderen Komponenten eines Fließbildes löst, mit dem Stoffdatenpaket der Simulation. Es beantwortet die Fragen, die beim Entwurf einer Kristallisation auftreten: welches Lösungsmittel das Produkt in der Hitze am besten und in der Kälte am schlechtesten löst, wie sich die Löslichkeit mit der Temperatur ändert und wie viel Produkt ein Antisolvent aus der Lösung ausfällt.

Das Werkzeug braucht weder Ströme noch Grundoperationen. Es arbeitet mit den Komponenten und einem Stoffdatenpaket des geöffneten Fließbildes und ändert die Simulation nicht.

Das Werkzeug gehört zur Patreon-Edition für Premium+-Mitglieder. Es ist der Eintrag **Löslichkeit und Lösungsmittel-Screening** (*Solubility and Solvent Screening*) im Menü **Hilfsprogramme** (*Utilities*) des Fließbildes, in der klassischen und in der plattformübergreifenden Oberfläche.

#### Was benötigt wird

Ein gelöster Stoff mit Schmelzdaten:  
Die Komponente muss einen Schmelzpunkt und eine Schmelzenthalpie haben. Die Liste der gelösten Stoffe zeigt nur die Komponenten, die beides haben, mit dem höchsten Schmelzpunkt zuerst.

Die Lösungsmittel als Komponenten der Simulation:  
Das Werkzeug untersucht die Komponenten, die bereits im Fließbild sind. Fügen Sie die Kandidaten für Lösungsmittel der Simulation hinzu, bevor Sie es öffnen.

Ein Stoffdatenpaket, das die Flüssigkeit beschreibt:  
ein Aktivitätskoeffizientenmodell (NRTL, UNIQUAC, UNIFAC und dergleichen) oder eine Zustandsgleichung. Bei NRTL und UNIQUAC hängt das Ergebnis von den Wechselwirkungsparametern jedes Paares aus gelöstem Stoff und Lösungsmittel ab.

