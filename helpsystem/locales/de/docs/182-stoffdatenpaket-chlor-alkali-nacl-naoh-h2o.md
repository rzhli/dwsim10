# Stoffdatenpaket Chlor-Alkali (NaCl-NaOH-H2O)

#### Flüssigkeit

Wasser, Sodium Hydroxide und Sodium Chloride bilden die Flüssigkeit. Die Wasseraktivität und die Löslichkeit von Halit stammen aus dem Pitzer-Modell von Lach et al. (2015), das das Ionenpaar $\ce{NaOH^0}$ enthält und von 0 bis 250 °C für NaOH und bis 150 °C für die NaOH-NaCl-Gemische gilt. Die Aktivitätskoeffizienten und die Wasseraktivität sind Ableitungen einer einzigen Exzess-Gibbs-Energie, daher stimmen sie miteinander überein. Sodium Chloride oberhalb der Sättigung geht als Halit in die feste Phase über: Der Flash verschiebt die Menge an Halit, die die Flüssigkeit gesättigt zurücklässt.

Die übrigen Salze und Gelösten (Chlorat, Sulfat, Carbonat, Sulfit, Hypochlorit, unterchlorige Säure, HCl, die Calcium- und Magnesiumchloride) bleiben gelöst und verdampfen nicht. Calcit, Baryt, Witherit, Gips, Anhydrit, Fluorit und Magnesiumhydroxid bleiben fest. Chlor löst sich nach dem Henry-Gesetz mit der Konstante aus NBS 1982 (6.08 $\times$ 10<sup>-4</sup> mol/(m<sup>3</sup> Pa) bei 25 °C und -23.4 kJ/mol), und die übrigen Gase folgen den Henry-Konstanten von DWSIM oder ihrem Dampfdruck.

Zuerst wurde das vorhandene Stoffdatenpaket Extended UNIQUAC getestet. Es gibt NaCl-Sole richtig wieder, aber für starke Lauge gelingt das nicht: 50%ige NaOH siedet 5.6 K zu kalt, ihre Verdünnungswärme fällt 60 % zu niedrig aus, und der mittlere Aktivitätskoeffizient bei 20 mol/kg fällt 46 % zu niedrig aus. Deshalb verwendet das neue Stoffdatenpaket das Modell von Lach.

#### Enthalpie

Lach et al. haben nur Wasseraktivitäten angepasst, und die Wärmekapazitäten ihres Modells bei 40 bis 50 % NaOH sind unregelmäßig. Das Stoffdatenpaket baut die Enthalpie der Flüssigkeit daher aus Daten auf: die Bildungsenthalpie von NaOH und NaCl, gelöst in $n$ mol Wasser bei 25 °C (NBS 1982), plus die fühlbare Wärme bei konstanter Zusammensetzung aus den spezifischen Wärmen eines Handbuchs für Natronlauge (0 bis 50 % NaOH, 16 bis 149 °C) und den spezifischen Enthalpien von NaCl-Lösungen von Pitzer, Peiper und Busey (1984, 0 bis 6 mol/kg, 0 bis 170 °C). Es zieht die Bildungsenthalpie ab, die DWSIM für jede Komponente führt, wie es die Stoffdatenpakete für Schwefel- und Phosphorsäure tun, sodass die Lösungs-, Verdünnungs- und Verdampfungswärmen herauskommen und ein Reaktor oder der Elektrolyseur, der die Reaktionswärme aus diesen Bildungsenthalpien addiert, die wahre Wärme erhält. Halit nimmt seine Kristallenthalpie aus NBS 1982.

#### Prüfungen







| Größe | Stoffdatenpaket | Referenz |
|:---|:---|:---|
| NaCl, 1 bis 6.1 mol/kg, 25 °C: $\gamma_\pm$ | innerhalb von 0.2 % | Hamer und Wu (1972) |
| NaOH, 0.1 bis 29 mol/kg, 25 °C: $\gamma_\pm$ | innerhalb von 2.5 % | Hamer und Wu (1972) |
| NaCl, 3 bis 6 mol/kg, 25 bis 100 °C: $\phi$ | innerhalb von 0.006 | PPB (1984) |
| 10, 20, 30 % NaOH, Sieden bei 1 atm | -1.2, -0.4, +0.7 K | Handbuch für Natronlauge |
| 40, 50 % NaOH, Sieden bei 1 atm | +3.4, +3.2 K | Handbuch für Natronlauge |
| Sole mit 210 g/L, Sieden bei 49 und 60 kPa | 84.9 und 90.1 °C | 85 und 90 °C |
| NaCl-Löslichkeit bei 25, 60, 90 °C | innerhalb von 0.11 Gew.-% | Potter et al. (1977) |
| 50%ige NaOH bei 120 °F, mit Wasser von 80 °F auf 20 % verdünnt | 143.1 °F | 143 °F (Diagramm im Handbuch) |
| 32%ige NaOH und Sole mit 300 g/L, von 25 auf 90 °C erwärmt | innerhalb von 0.06 % | Handbuch, PPB |
| Lösungswärme von NaCl in 555 H<sub>2</sub>O | 4.25 kJ/mol | 4.22 (NBS 1982) |
| Wasser in Chlor, gekühlt auf 15 und 20 °C bei 1 atm | 1.68, 2.31 Vol.-% | 1.7 bis 2.3 (BREF) |



