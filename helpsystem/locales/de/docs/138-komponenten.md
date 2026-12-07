# Komponenten

Die Anlage bezieht Glucose und Maltose aus FoodProp, Wasser, Ethanol, $\ce{CO2}$, Glycerin und Essigsäure aus ChemSep, L-Milchsäure aus FoodProp, die Faser als die zusätzlichen Komponenten *Cellulose* und *Xylan*, die Hefe als *Biomass_Yeast* und das Maisöl als Trilinolein und Triolein. Die Komponenten, die die Datenbanken nicht enthalten, liegen im Ordner für zusätzliche Komponenten, mit dem Tag *Corn*:







| Komponente | Formel | Art | Bildungsenthalpie |
|:---|:---|:---|:---|
| Corn Starch | $\ce{C6H10O5}$ (Anhydroglucose-Einheit) | fest | an Glucose verankert \[1\] |
| Corn Protein | je 100 g, 16.0 % N | fest | Verbrennung von Gluten \[2\] |
| Corn Ash | $\ce{K2O}$ | fest | NBS 1982 |
| Corn Dextrins (DP10) | $\ce{C60H102O51}$ | gelöst | an Glucose verankert \[1\] |
| Maltotriose (DP3) | $\ce{C18H32O16}$ | gelöst | an Glucose verankert \[1\] |
| Succinic acid | $\ce{C4H6O4}$ | gelöst | NIST WebBook |



- **Enthalpien der Kohlenhydrate:** Die Bildungsenthalpien von Stärke, den Dextrinen und Maltotriose sind an kristalline Glucose ($-$<!-- -->1271.1 kJ/mol) und an die kalorimetrischen Hydrolysewärmen von Goldberg und Tewari \[1\] verankert, $-$<!-- -->4.31 kJ/mol je glucosidischer Bindung. Wenn die Enthalpie der Stärke aus ihrer Verbrennungswärme stammte, würde die Hydrolyse $-$<!-- -->43.8 kJ/mol freisetzen, das Zehnfache der gemessenen Wärme. Die verankerte Stärke verbrennt dennoch mit 17.33 kJ/g, 1.4 % unter dem Wert von Domalski \[2\].

- **Zucker der Datenbanken:** Die Glucose und die Maltose der Datenbanken tragen Bildungsenthalpien, die nicht die der Feststoffe sind ($-$<!-- -->1035.0 kJ/mol für Glucose), sodass die Maisblöcke ihre Reaktionswärmen aus den verankerten Werten bei 25 °C und den Reaktionsumfängen berechnen.

- **Dextrine:** Die zusammengefassten Dextrine sind eine lineare Kette aus 10 Glucoseeinheiten mit einer DE von 10.99. Mit 1 % Glucose, 4 % Maltose und 6 % Maltotriose ergeben sie ein Verflüssigungsprodukt mit DE 15.

- **Maltotriose:** Der FoodProp-Eintrag mit dem Namen Maltotriose ist eine permethylierte Maltotriose ($\ce{C29H54O16}$), sodass die Maiskomponente einen eigenen Namen trägt, Maltotriose (DP3).

- **Feststoffe:** Stärke, Protein und Asche übernehmen die Wärmekapazität und Dichte der Kohlenhydrat-, Protein- und Aschekomponenten von Choi und Okos \[3\]. Native und verkleisterte Stärke werden nicht unterschieden, weil die offenen Quellen keine Verkleisterungswärme angeben.

