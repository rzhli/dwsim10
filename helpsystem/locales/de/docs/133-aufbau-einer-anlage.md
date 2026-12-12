# Aufbau einer Anlage

Der Fall *Soybean crushing plant with an oil refinery* der Fallbibliothek (*Case Library*) verarbeitet 3000 t/d Bohnen zu Hipro-Schrot und Rohöl und raffiniert 330 t/d des Öls:

- Die Bohnen werden getrocknet, geschält, konditioniert und mit Hexan extrahiert;

- das Lex durchläuft den Desolventizer-Toaster und den Schrot-Trockner-Kühler (*Meal Dryer-Cooler*), und ein Teil der Schalen wird dem Schrot wieder zugemischt, um 48 % Protein zu halten;

- die Miscella durchläuft einen mit dem DT-Dampf beheizten Vorverdampfer, einen zweiten Verdampfer und den Ölstripper, und das Hexan wird kondensiert, dekantiert und mit einem Make-up zurückgeführt;

- das Rohöl wird mit Wasser entschleimt, und ein Teil davon wird neutralisiert, gebleicht und desodoriert.







| Größe | Fall | Referenz |
|:---|:--:|:--:|
| Rohöl, t/t Bohnen | 0.191 | 0.198 (NOPA \[23\]) |
| Schrotprotein, Feuchte, Öl | 48.0, 11.95, 0.53 % | mindestens 48, 12 bis 12.5, etwa 0.5 % |
| Hexan im Rohöl | 1448 ppm | 1360 ppm (Paraíso et al. \[22\]) |
| RBD-Öl FFA, Phosphor | 0.034 %, 2 ppm | höchstens 0.05 %, 5 ppm |
| RBD-Ausbeute bezogen auf das Rohöl | 0.956 | 0.9645 (NOPA \[23\]) |
| DT-Dampf, kg/t Bohnen | 122 | 90 bis 190 (EU BREF \[21\]) |
| Wärme der Ölgewinnung, MJ/t Bohnen | 772 | 691 (NOPA \[23\]) |
| Ölgewinnung und Raffination, MWh/t Öl | 1.23 | 0.65 bis 1.65 (EU BREF \[21\]) |



Zwei Punkte erfordern beim Aufbau einer Anlage Sorgfalt:

- DWSIM gibt den Druck eines Vakuumbehälters nach unten weiter. Pumpen Sie das Lösungsmittel aus dem Dekanter, bevor es erhitzt wird, und pumpen Sie das Rohöl aus dem Stripper, sonst arbeiten die Erhitzer und der Neutralisator unter Vakuum und bringen das Hexan oder das Waschwasser zum Sieden.

- Wenn Dampf genau bei seiner Sättigungstemperatur zugeführt wird, kann der Flash flüssiges Wasser daraus machen. Führen Sie den Einblas- und den Strippdampf leicht überhitzt zu.

