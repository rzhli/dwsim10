# Überblick

Die Zement- und Kalkwerkzeuge bilden eine Zementofenlinie im Trockenverfahren und die Kalköfen ab, die Kalkstein und Dolomit brennen. Sie sind Teil der Patreon-Edition für Premium-Mitglieder, in der klassischen und in der plattformübergreifenden Oberfläche:

- die Grundoperationen **Zyklonvorwärmer** (*Cyclone Preheater*), **Kalzinator** (*Calciner*), **Drehrohrofen** (*Rotary Kiln*) und **Rostkühler** (*Grate Cooler*);

- der **Kalkofen** (*Lime Kiln*) der Zellstoff- und Papierwerkzeuge, erweitert auf Kalkstein und Dolomit;

- zehn zusätzliche Komponenten und neue Wärmekapazitäten von Calciumoxid, Quarz und Hämatit bis 1800 K;

- eine Änderung im Flash von DWSIM, der die immer festen Komponenten jetzt in der festen Phase eines Gemischs hält;

- der Fall *Dry-process cement clinker plant* der Fallbibliothek (*Case Library*) und das fortgeschrittene Tutorial zu einer Zementofenlinie.

Die vier Blöcke der Ofenlinie befinden sich in der Palette unter *Alumina and Minerals*, und sie arbeiten mit jedem Stoffdatenpaket (die Fälle verwenden Peng-Robinson), weil die Mineralien immer feste Komponenten sind. Die Blöcke nehmen jede Reaktionswärme aus den Bildungsenthalpien, die DWSIM führt: Die Enthalpie eines Zustands ist die Feststoffenthalpie der Feststoffe und die Enthalpie des idealen Gases der Gase ab 25 °C, plus die Bildungsenthalpie jeder Komponente. Ein Brennstoff ist jede Komponente mit C, H, O, N und S, etwa Petroleum Coke, mit ihrer Feuchte als Water und ihrer Asche als Oxide; ihr Heizwert ergibt sich ebenfalls aus den Bildungsenthalpien.

#### Komponenten

Zehn Komponenten mit dem Tag *Cement* befinden sich im Ordner der zusätzlichen Komponenten. Die Wärmekapazitäten der Mineralien wurden an die tabellierte Enthalpie $H(T)-H(298.15)$ von Robie und Hemingway (1995) angepasst, sodass die Wärmen der Umwandlungen (Quarz bei 844 K, Hämatit bei 950 K, die Polymorphe von Belit) in der Enthalpie enthalten sind; C3A und C4AF nehmen die Wärmekapazität von Hanein et al. (2020).







| Komponente | Formel | $\Delta_f H$ (kJ/mol) | Größter Fehler in $H(T)$ |
|:---|:---|:---|:---|
| Calcium Carbonate (Limestone) | $\ce{CaCO3}$ | -1207.4 | 0.41 % bis 1200 K |
| Magnesium Carbonate (Magnesite) | $\ce{MgCO3}$ | -1113.3 | 0.34 % bis 1000 K |
| Calcium Magnesium Carbonate (Dolomite) | $\ce{CaMg(CO3)2}$ | -2324.5 | 0.22 % bis 1100 K |
| Magnesium Oxide (Periclase) | $\ce{MgO}$ | -601.6 | 0.77 % bis 1800 K |
| Tricalcium Silicate (Alite) | $\ce{Ca3SiO5}$ | -2933.1 | 0.53 % bis 1800 K |
| Dicalcium Silicate (Belite) | $\ce{Ca2SiO4}$ | -2306.7 | 0.45 % bis 1700 K |
| Dicalcium Ferrite | $\ce{Ca2Fe2O5}$ | -2138.3 | 1.00 % bis 1700 K |
| Tricalcium Aluminate | $\ce{Ca3Al2O6}$ | -3587.8 | exakt (Hanein) |
| Tetracalcium Aluminoferrite | $\ce{Ca4Al2Fe2O10}$ | -5076.0 | exakt (Hanein) |
| Petroleum Coke | C, H, S, O, N | +10.31 | aus dem Heizwert |



Die Komponente für Kalkstein ist von *Calcium Carbonate (Calcite)* der Elektrolytdatenbank getrennt, die eine konstante Wärmekapazität hat. Petroleum Coke ist der trockene aschefreie Anteil eines grünen Kokses in Ofenqualität (Paula et al. 2010); seine Bildungsenthalpie ergibt den veröffentlichten Heizwert von 33974 kJ/kg im Lieferzustand. Calcium Oxide, Silicon Dioxide (Quartz) und Iron(III) Oxide (Hematite) erhielten an Robie und Hemingway angepasste Wärmekapazitäten bis 1800 K; unterhalb von 520 K, wo die Bayer-Fälle sie verwenden, ändern sich ihre Enthalpien um weniger als 0.5 %.

**Immer feste Komponenten in einem Gemisch:** Vor dieser Version ging eine als immer fest markierte Komponente nur dann in die feste Phase, wenn sie allein in einem Strom war. In einem Gemisch mit Gasen legte der Flash sie mit der Flüssigkeitsenthalpie in die flüssige Phase, sodass ein Strom aus Calcit, C3S und Stickstoff, auf 1000 K erhitzt, in Peng-Robinson 3 % zu niedrig, im Raoultschen Gesetz 69 % zu niedrig und in NRTL 60 % zu hoch herauskam. Der Flash behandelt nun jede immer feste Komponente, die ein Strom enthält, als erzwungenen Feststoff, und derselbe Strom erwärmt sich in allen drei Stoffdatenpaketen auf 0.01 % genau wie die Summe seiner Komponenten. Die 162 Beispiele und die Fälle der Fallbibliothek ergaben vor und nach der Änderung identische Ergebnisse.







| Reaktion oder Größe bei 25 °C | DWSIM | Referenz |
|:---|:---|:---|
| $\ce{CaCO3 -> CaO + CO2}$ | 178.80 kJ/mol | 3.2 GJ/t CaO (BREF) |
| $\ce{CaMg(CO3)2 -> CaO + MgO + 2 CO2}$ | 300.79 kJ/mol | 300.8 (Robie und Hemingway) |
| $\ce{3 CaO + SiO2 -> C3S}$, $\ce{2 CaO + SiO2 -> C2S}$ | -117.13, -125.82 | -117.1, -125.8 |
| theoretische Wärme des CEMCAP-Klinkers, Rohmehl aus Oxiden | 1782 kJ/kg | 1650 bis 1800 (ECRA) |
| dasselbe mit dem Aluminiumoxid aus Kaolinit | 1859 kJ/kg |  |
| Petroleum Coke, Heizwert im Lieferzustand | 33974 kJ/kg | 33974 (Paula et al.) |



