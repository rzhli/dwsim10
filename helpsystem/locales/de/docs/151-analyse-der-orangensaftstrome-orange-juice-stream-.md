# Analyse der Orangensaftströme (*Orange Juice Stream Analysis*)

Das Hilfsprogramm befindet sich im Menü Hilfsprogramme (*Utilities*). Es arbeitet mit der Gesamtzusammensetzung eines Stroms und braucht daher keinen berechneten Strom. Es gibt Folgendes aus:

- **Das Serum (Wasser und lösliche Feststoffe):** der Brix, der alle löslichen Feststoffe zählt und damit der säurekorrigierte Brix des Anlagenlabors ist; die Gesamtzucker, Saccharose, Glucose und Fructose; die Acidität als Zitronensäure; die Nichtzucker; und das Brix/Säure-Verhältnis. Die Pulpe ist kein gelöster Stoff.

- **Die Dichte des Serums bei 20 °C:** die der Saccharoselösung mit demselben Brix.

- **Der Strom:** Wasser, lösliche Feststoffe, unlösliche Feststoffe, Öl (die Terpene, Linalool und die Aldehyde) und Ethanol, in %.

- **Gewinnbares Öl:** das Volumen des Öls bei 845 kg/m$^3$ bezogen auf das Volumen des Stroms bei 20 °C und der Anteil von d-Limonen am Öl.

- **Aroma:** Ethanol, Methanol, Acetaldehyd, die Ester, die Aldehyde und Linalool, in mg/kg.

- **Ströme:** die löslichen Feststoffe und das Konzentrat mit 66 Brix, das sie ergeben.

Das Hilfsprogramm schreibt auch einen Strom aus den Größen des Anlagenlabors: den Brix oder die Feuchte, die Acidität, die Nichtzucker, die Zuckerverteilung, die unlöslichen Feststoffe, das Öl und sein Profil (kaltgepresstes Schalenöl oder Aromaöl, Orange Book Tabelle 8.1 \[11\]), Ethanol und vier Aromakomponenten. Neun Voreinstellungen decken eine Anlage ab: die Frucht (Zusammensetzung nach USDA), den Direktsaft mit 11.5 Brix, FCOJ mit 66 Brix, die wässrige Aromaphase, das Aromaöl, das kaltgepresste Schalenöl, die Extraktoremulsion, den Schalenrückstand und die Pellets. Ersetzen Sie sie durch die Daten der Anlage.

Wie die anderen Stromanalysewerkzeuge kopiert das Hilfsprogramm die Tabelle des ausgewählten Stroms, exportiert sie in eine CSV- oder Textdatei und exportiert eine Tabelle mit einer Spalte für jeden Stoffstrom.

