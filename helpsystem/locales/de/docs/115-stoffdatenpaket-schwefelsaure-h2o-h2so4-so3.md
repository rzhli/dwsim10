# Stoffdatenpaket Schwefelsäure (H2O-H2SO4-SO3)

#### Komponenten und Modell {#komponenten-und-modell-.unnumbered}

Das Fließbild enthält drei scheinbare Komponenten: Wasser, Schwefelsäure und Schwefeltrioxid. Eine Flüssigkeit kann als $\ce{H2SO4}$ und Wasser oder als Wasser und $\ce{SO3}$ geschrieben werden, weil das Paket nur ihre $\ce{H2O}$- und $\ce{SO3}$-Einheiten liest. In der Flüssigkeit teilt ein Chemical-NRTL-Modell die Säure in acht wahre Spezies auf: $\ce{H2O}$, $\ce{H2SO4}$, $\ce{H3O+}$, $\ce{HSO4-}$, $\ce{SO4^2-}$, $\ce{H5O2+}$, $\ce{SO3}$ und $\ce{H2S2O7}$, die letzte für Oleum. Die Gleichgewichtskonstanten und die NRTL-Parameter wurden an offenen Daten regressiert: den Aktivitäten von Zeleznik \[1\], den Partialdrücken von Gmitro und Vermeulen \[2\], den Siedepunkten von Li et al. \[3\], den Verdünnungswärmen der NBS \[4\] und den Oleum-Dampfdrücken aus einem Produktdatenblatt \[5\]. Unterhalb von 5 mol/kg (etwa 33 Gew.-%) geht die Gibbs-Energie der Mischung glatt in das Pitzer-Modell von Sippola \[6\] über, das den langreichweitigen elektrostatischen Term enthält, den verdünnte Säure braucht.

#### Dampf {#dampf-.unnumbered}

Der Dampf ist ein ideales Gas, in dem $\ce{H2SO4 <=> H2O + SO3}$ im Gleichgewicht steht, mit der Konstante von Gmitro und Vermeulen \[2\]. Deshalb setzt ein Strom aus Wasser und $\ce{H2SO4}$ allein $\ce{SO3}$ in seinen Dampf, wie es auch starke Säure tut. Das Paket hat einen eigenen Flash, der die Stärke der Flüssigkeit sucht und die Bilanzen der $\ce{H2O}$- und $\ce{SO3}$-Einheiten schließt. Anschließend schreibt er den Dampf mit den Komponenten des Zulaufs, sodass jede Komponente bilanziert ist.

#### Enthalpie {#enthalpie-.unnumbered}

Die Enthalpie der Flüssigkeit ist die ihrer reinen Flüssigkeiten (Wasser und 100-prozentige Säure aus JANAF \[7\], flüssiges $\ce{SO3}$ aus NBS \[4\]) plus die Mischungsenthalpie des Modells. Die Enthalpie des Dampfes ist die Bildungsenthalpie des reagierten Gases plus seine Wärme als ideales Gas. Beide werden anschließend auf die Idealgas-Referenz von DWSIM bezogen, sodass die Absorptions- und Verdünnungswärmen in jedem Block auftreten, der das Paket verwendet. Zum Beispiel setzt $\ce{SO3(g) + H2O(l) -> H2SO4(l)}$ 132.39 kJ/mol frei, wie NBS und JANAF es angeben.

#### Weitere Eigenschaften {#weitere-eigenschaften-.unnumbered}

- **Dichte:** die Tabellen von Domke für Säure und von Knietsch für Oleum.

- **Wärmekapazität:** die Ableitung der Enthalpie.

- **Viskosität und Wärmeleitfähigkeit:** die Basismethoden von DWSIM, die nicht an Säuredaten angepasst sind.

- **Weitere Komponenten:** $\ce{N2}$, $\ce{O2}$, $\ce{SO2}$ und die übrigen folgen im Dampf dem idealen Gas und in der Flüssigkeit dem Henry-Gesetz oder ihrem Dampfdruck.

#### Was zu erwarten ist {#was-zu-erwarten-ist-4-.unnumbered}







| Prüfung | Paket | Referenz |
|:---|:--:|:--:|
| Azeotrop bei 1 atm | 98.5 Gew.-%, 322 °C | Gmitro und Vermeulen \[2\] |
| Siedepunkte, 8.9 und 28.2 Gew.-% | innerhalb von 0.4 K | Li et al. \[3\] |
| Lösungswärme bei 25 °C, n = 1, 10, 1000 | $-$<!-- -->29.2, $-$<!-- -->66.9, $-$<!-- -->77.8 kJ/mol | $-$<!-- -->27.8, $-$<!-- -->66.5, $-$<!-- -->78.4 \[4\] |
| $\ce{SO3(g) + H2O(l)}$ bei 25 °C | $-$<!-- -->132.39 kJ/mol | $-$<!-- -->132.4 \[4, 7\] |
| Wärmekapazität von 96-prozentiger Säure bei 60 °C | 1.544 J/(g K) | 1.523 (Savarizky) |
| Luft mit 3 % Wasser über 96-prozentiger Säure bei 40 °C | 1.9 mg $\ce{H2O}$/Nm<sup>3</sup> | unter 50 \[8\] |
| 65-prozentiges Oleum bei 30 °C | 199 mm Hg | 186.5 (Miles et al.) \[5\] |
| 20-prozentiges Oleum bei 1 atm | siedet bei 144 °C | 142 °C \[5\] |



Zwischen 88 und 96 Gew.-% und unterhalb von 75 °C liegt der Wasserdruck um das 1.1- bis 1.5-Fache über dem von Zeleznik, weil die Quellen dort voneinander abweichen und das Modell der Azeotropseite folgt. Die Oleum-Daten wurden aus Diagrammen abgelesen, sodass die Oleum-Drücke auf etwa 20 % genau sind.

