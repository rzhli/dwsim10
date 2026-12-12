# Einschränkungen

- Ein Fließbild, das sich in der Quelle löst, kann in DWSIM Nacharbeit erfordern, damit es sich löst. Die beiden Programme unterscheiden sich in ihren Kolonnenalgorithmen, in der Konvergenz von Rückführungen und in den Parametern ihrer Stoffdatenpakete. Lesen Sie zuerst die Fehler auf der Seite Erstellen und die Anmerkungen auf der Seite Einheiten.

- Die Ergebnisse unterscheiden sich dort, wo sich die Stoffmodelle unterscheiden. Der Vergleich auf der Seite Erstellen zeigt, um wie viel.

- Eine PRO/II-Schlüsselwortdatei enthält die Eingabe des Falls und keine Ergebnisse, sodass es nichts gibt, womit sich die Lösung vergleichen lässt, und eine Einheit, die als Platzhalter geblieben ist, keine Werte hat, die sie stromabwärts weitergeben kann.

- Hypothetische Komponenten und Erdölkomponenten werden aus den Eigenschaften in der Datei erzeugt, wenn Molmasse, Siedepunkt und Dichte alle vorhanden sind. Andernfalls müssen sie von Hand erstellt werden.

- Die Kinetik wird für Reaktionen mit Potenzansatz konvertiert. Andere Geschwindigkeitsausdrücke bleiben in der Konvertierung als Text erhalten, damit Sie sie in DWSIM eingeben können.

- Kolonnen mit Seitenabzügen, Pumparounds oder Seitenstrippern bleiben als Platzhalter.

- Dynamische Daten, Kostenrechnung, Apparateauslegung und die Studien der Quelle (Sensitivität, Optimierung, Fallstudien) werden ausgelassen.

- Die Positionen der Einheiten in der Zeichnung bleiben erhalten, wenn die Datei sie enthält. Wenn sie sie nicht enthält, ordnet die Reparaturoption der Seite Erstellen das Fließbild an.

