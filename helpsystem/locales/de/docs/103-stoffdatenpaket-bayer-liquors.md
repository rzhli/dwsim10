# Stoffdatenpaket Bayer Liquors

Das Paket baut auf der Aktivitätskoeffizienten-Basis von DWSIM auf. Es liest die Lauge als Wasser und gelöste Salze (NaOH, Natriumaluminat, $\ce{Na2CO3}$, $\ce{Na2SO4}$, NaCl, Natriumoxalat und die organischen Salze) und die Minerale, das Hydrat und die Tonerde als Feststoffe.

#### Eigenschaften {#eigenschaften-.unnumbered}

- **Dichte:** Wasser plus die scheinbaren molaren Volumina von NaOH und Natriumaluminat (Regel von Young), angepasst an die Daten von Königsberger et al. \[5\] und Hnědkovský et al. \[6\]. Die übrigen Natriumsalze übernehmen das Volumen von NaOH je Mol Natrium.

- **Wärmekapazität:** die Korrelation von Langa \[3\], über SysCAD.

- **Lösungswärmen:** die NaOH-Tabelle der NBS \[4\] in Abhängigkeit vom Verhältnis von Wasser zu Salz, und die Lösungswärmen der übrigen Salze. Die Lösungswärme von $\ce{NaAlO2}$ in verdünnter NaOH stimmt mit Coulier und Tremaine \[7\] auf 3 kJ/mol überein.

- **Siedepunktserhöhung und Wasseraktivität:** Dewey \[3\], über SysCAD, bezogen auf die Molalität der Salze je kg freies Wasser. Eine Lauge der Temperatur T siedet bei dem Sättigungsdruck von Wasser bei T abzüglich der Siedepunktserhöhung.

- **Löslichkeit von Gibbsit:** die Gleichgewichts-Tonerde $A^{*}$ nach Rosenberg und Healy \[8\], mit dem Einfluss von Carbonat, Chlorid, Sulfat und organischem Kohlenstoff. Misra \[9\] steht als Kontrolle zur Verfügung.

- **Löslichkeit von Oxalat:** Beckham und Grocott \[10\], über SysCAD.

- **Viskosität:** die EMA-Korrelation mit dem Alexandrov-Verhältnis für die kaustische Molalität und einem Benutzerfaktor.

#### Was zu erwarten ist {#was-zu-erwarten-ist-3-.unnumbered}







| Prüfung | Ergebnis | Quelle |
|:---|:--:|:--:|
| Dichte, 124 Punkte | 2.4 kg/m<sup>3</sup> RMS | \[5\] |
| Dichte bis 573 K | 4.7 kg/m<sup>3</sup> RMS | \[6\] |
| Wärmekapazität, fünf Laugen | innerhalb von 0.001 kJ/(kg K) | \[3\] |
| Löslichkeit von Gibbsit, Modellspalte von Tabelle 6 | innerhalb von 0.4 g/L | \[8\] |
| Löslichkeit von Gibbsit, 13 gemessene Laugen | 1.0 g/L RMS (Veröffentlichung: 1.2) | \[8\] |
| Siedepunktserhöhung des Flashs, 0.2 bis 5 bar | innerhalb von 0.02 K von Dewey | \[3\] |



