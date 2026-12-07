# Komponenten

Die Anlage bezieht Saccharose, Glucose und Fructose aus FoodProp sowie Wasser, Ethanol, Methanol, Acetaldehyd, Ethylacetat, Hexanal, Octanal und Decanal aus ChemSep. Die Komponenten, die die Datenbanken nicht enthalten, liegen im Ordner für zusätzliche Komponenten, mit dem Tag *Orange*:







| Komponente | Formel | Art | Dampfdruck |
|:---|:---|:---|:---|
| d-Limonene | $\ce{C10H16}$ | flüssig | Stejfa et al. und Clara et al. \[1, 2\] |
| alpha-Pinene | $\ce{C10H16}$ | flüssig | Antoine aus dem NIST WebBook |
| Myrcene | $\ce{C10H16}$ | flüssig | Antoine aus dem NIST WebBook |
| Valencene | $\ce{C15H24}$ | flüssig | zu prüfen (Siedepunkt nach Joback) |
| Linalool (aroma) | $\ce{C10H18O}$ | flüssig | Zaitsau et al. und Clara et al. \[2, 3\] |
| Ethyl butyrate | $\ce{C6H12O2}$ | flüssig | Antoine aus dem NIST WebBook |
| Citric acid (juice) | $\ce{C6H8O7}$ | gelöst | nichtflüchtig |
| Orange Juice Non-Sugars | je 100 g | gelöst | nichtflüchtig |
| Orange Pulp Solids | $\ce{C6H10O5}$ | fest | nichtflüchtig |



- **Öl- und Aromaflüssigkeiten:** Jede ist ein ChemSep-Eintrag einer ähnlichen Komponente (p-Cymol für die Terpene, 1-Decanol für Linalool, n-Butylacetat für Ethylbutyrat), bei dem die Identität, der Dampfdruck, die kritischen Konstanten, die Verdampfungswärme, die Dichte und die Bildungsenthalpie ersetzt wurden. Der Dampfdruck ist die DIPPR-Gleichung 101, angepasst an die Daten jeder Quelle, innerhalb von 3 % RMS. FoodProp enthält bereits Limonene, Linalool und Beta-myrcene ohne Dampfdruckkonstanten, deshalb tragen diese Komponenten andere Namen.

- **Zitronensäure:** Die Bildungsenthalpie des Feststoffs ($-$<!-- -->1543.8 kJ/mol), seine Wärmekapazität (226.51 J/(mol K) bei 300 K) und seine Dichte (1665 kg/m$^3$) stammen aus dem NIST WebBook und dem CRC Handbook.

- **Nichtzucker des Safts:** die löslichen Feststoffe, die weder Zucker noch Zitronensäure sind, die Aminosäuren und die Minerale, zusammengefasst je 100 g im Verhältnis des Proteins und der Asche von rohem Orangensaft (USDA).

- **Pulpefeststoffe:** die Zellwände der Pulpe, des Rags und der Schale, als Anhydroglucose-Einheiten mit den Fasereigenschaften von Choi und Okos \[4\]. Sie sind immer fest und zählen nicht zum Brix.

