# Saftströme im Paket Zuckerlösungen (*Sugar Solutions*)

Orangensaft braucht kein eigenes Paket. Das Paket Zuckerlösungen erkennt die Saftkomponenten an ihren Rollen:







| Rolle | Komponenten | Behandlung |
|:---|:---|:---|
| Zitronensäure | Citric acid (juice) | gelöster Feststoff, Margules-Term mit Wasser |
| Nichtzucker des Safts | Orange Juice Non-Sugars | gelöster Feststoff, Margules-Term mit Wasser |
| Unlösliche Feststoffe | Orange Pulp Solids | immer fest, außerhalb des Flüssigkeitsmodells |
| Aroma | Methanol, Acetaldehyd, die Ester, die Aldehyde, Linalool und die Terpene, wenn die Komponente einen Dampfdruck hat | gelöster Stoff nach Henry im Saftwasser |



Wasser, die Zucker und Ethanol behalten ihre Rollen, und Ethanol behält sein NRTL mit Wasser, sodass sich die Zuckerrohr- und Maisfälle nicht ändern. Zitronensäure und die Nichtzucker zählen zum Brix.

**Zitronensäure:** eine Margules-Konstante mit Wasser, $g/RT = x_w x_c A (x_w + x_c)$ mit $A = -3.9624$, angepasst an die Wasseraktivität bei den 28 Gefrierpunkten von Apelblat und Manzurola \[5\] von 0.05 bis 4.5 mol/kg. Die Wasseraktivität weicht im Mittel um 0.0013 und höchstens um 0.0034 ab.

**Nichtzucker des Safts:** Ein Saft wird mit den Zuckern und der Säure des Florida-Valencia-Konzentrats von Chen et al. \[6\] als 94 % seiner löslichen Feststoffe und 6 % Nichtzucker geschrieben. Ihre Konstante, $A = -0.5587$, ist an die Siedepunktserhöhung von Orangensaft von Moresi und Spinosi \[7\] von 40 bis 65 Brix angepasst:







| Brix |  Paket  | Moresi und Spinosi \[7\] | Chen-Gefrierkurve \[6\] |
|:----:|:-------:|:------------------------:|:-----------------------:|
|  12  | 0.27 °C |         0.37 °C          |         0.30 °C         |
|  40  | 1.51 °C |         1.79 °C          |         1.56 °C         |
|  60  | 4.01 °C |         4.07 °C          |         3.68 °C         |
|  65  | 5.21 °C |         4.90 °C          |         4.61 °C         |



**Aromakomponenten:** Die Aromakomponenten und das wässrige Lösungsmittel $S$ (Wasser und jeder gelöste Feststoff) bilden einen Term der Excess-Gibbs-Energie,


\[
\frac{G^E}{RT} = \sum_a A_a(T)\, x_a x_S,\qquad
A_a(T) = \ln H_{px,a}(T) - \ln p^*_a(T),
\]


wobei $H_{px}$ die Henry-Konstante auf Basis des Stoffmengenanteils und $p^*$ der Dampfdruck der Komponente ist. Bei unendlicher Verdünnung in Wasser beträgt der Partialdruck der Komponente $x_a H_{px,a}$, unabhängig von ihrem eigenen Dampfdruck. In einer Ölphase ($x_S$ nahe null) mischen sich die Aromakomponenten ideal und weisen das Wasser ab, sodass sich d-Limonen und Wasser in zwei Flüssigkeiten trennen. Die Henry-Konstanten von Methanol, Ethylacetat und Ethylbutyrat sind Anpassungen an gemessene Aktivitätskoeffizienten bei unendlicher Verdünnung \[8, 9\]; die übrigen folgen van ’t Hoff aus den empfohlenen Werten von Sander \[10\].

Oberhalb von 330 K extrapolieren die Henry-Konstanten ihre Steigung bei 298 K, was die Flüchtigkeit der Alkohole in der ersten Stufe eines Verdampfers um 27 bis 51 % überschätzt. Die Blöcke weisen in ihren Hinweisen darauf hin.

Wenn ein Strom Orangensaftkomponenten führt, schreibt das Paket nach jeder Berechnung die Stromeigenschaften *Orange: ...* (den Brix des Serums, die Acidität, das Brix/Säure-Verhältnis, die unlöslichen Feststoffe, das gewinnbare Öl, den Ethanol- und den Strom der löslichen Feststoffe), damit Anpassungen, Spezifikationen und das Tabellenblatt sie lesen können.

