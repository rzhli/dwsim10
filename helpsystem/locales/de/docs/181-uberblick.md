# Überblick

Die Chloralkali-Werkzeuge bilden eine Membran-Chloralkali-Anlage ab: die Sole, die Elektrolysezellen, die Chlor-, Wasserstoff- und Laugenstränge sowie den Solekreislauf, der die abgereicherte Sole zu den Zellen zurückführt. Sie sind Teil der Patreon-Edition für Premium-Mitglieder, in der klassischen und in der plattformübergreifenden Oberfläche:

- das Stoffdatenpaket **Chlor-Alkali (NaCl-NaOH-H2O)** in der Plus-Elektrolyt-Erweiterung;

- die Grundoperation **Membranelektrolyseur** (*Membrane Electrolyzer*);

- vier zusätzliche Komponenten und eine Korrektur des kritischen Drucks und des azentrischen Faktors von Chlor in der Komponentendatenbank;

- eine neue Option der **Verdampferstraße** (*Evaporator Train*), die den Siedepunkt aus dem Stoffdatenpaket statt aus der Korrelation für Schwarzlauge nimmt;

- der Fall *Membrane chlor-alkali plant* der Fallbibliothek (*Case Library*) und das fortgeschrittene Tutorial zu einem Chloralkali-Zellensaal.

Der Membranelektrolyseur befindet sich in der Palette unter *Chemikalien und Polymere* (*Chemicals and Polymers*). Der Sättiger, die Solereinigung, der Dechlorierer, die Sulfitnachbehandlung, die Chlorkühler, die Verdichter und der Verflüssiger verwenden die DWSIM-Blöcke Mischer, Erhitzer, Kühler, Umsatzreaktor (*Conversion Reactor*), Feststoffabscheider (*Solids Separator*), Ventil, Abscheider und Verdichter. Der Trockenturm ist der Starksäureturm (*Strong Acid Tower*) der Schwefelsäure-Werkzeuge, und der Laugenverdampfer ist die Verdampferstraße.

#### Komponenten

Vier Komponenten mit dem Tag *Chlor-Alkali* befinden sich im Ordner der zusätzlichen Komponenten. Ihre Bildungsenthalpien stammen aus NBS 1982, abgelesen an den Seitenbildern der Tabellen.







| Komponente | Formel | Art | Bildungsenthalpie (kJ/mol) |
|:---|:---|:---|:---|
| Hypochlorous Acid | $\ce{HClO}$ | Gelöstes | -120.9 (gelöst, undissoziiert) |
| Sodium Hypochlorite | $\ce{NaClO}$ | Gelöstes | -347.3 (gelöst, ionisiert) |
| Sodium Bisulfite | $\ce{NaHSO3}$ | Gelöstes | -866.34 (gelöst, ionisiert) |
| Magnesium Hydroxide (Brucite) | $\ce{Mg(OH)2}$ | Feststoff | -924.54 (Kristall) |



Ein Gelöstes bleibt in der Flüssigkeit und verdampft nicht; ein Feststoff bleibt immer fest. Die Wärmekapazitäten der drei Gelösten stehen nicht in den offenen Tabellen, daher enthalten ihre Dateien grobe Werte, die in ihren Kommentaren gekennzeichnet sind.

Die Komponentendatenbank enthielt für Chlor einen kritischen Druck von 77.0 bar und einen azentrischen Faktor von 0.073. Die IUPAC-Tabellen (Angus et al. 1984) geben 79.914 bar an, und der azentrische Faktor, der zu diesem Druck und zum Dampfdruck nach Stull passt, beträgt 0.090. Mit beiden korrigierten Werten gibt Peng-Robinson den Dampfdruck von Chlor von 240 bis 380 K auf 0.9 % genau an, wo er zuvor um -2.4 bis +5.2 % abwich. Ein vor der Änderung gespeichertes Fließbild behält seine eigene Kopie der Chlordaten.

