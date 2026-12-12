# Komponenten

Das Öl wird als die fünf einfachen Triglyceride der ChemSep-Datenbank geschrieben (Tripalmitin, Tristearin, Triolein, Trilinolein und Trilinolenin, das letzte als *Trilenollenin* geschrieben) und den fünf entsprechenden freien Fettsäuren. Das Lösungsmittel ist n-Hexan. Die Komponenten, die die Datenbanken nicht enthalten, liegen im Ordner für zusätzliche Komponenten, mit dem Tag *Soybean*:







| Komponente | Formel | Hauptquelle |
|:---|:---|:---|
| Soybean Protein | je 100 g, 16 % N | Domalski \[1\]; Choi und Okos \[2\] |
| Soybean Soluble Sugars | $\ce{C12H22O11}$ | Saccharose-Einheiten; Choi und Okos \[2\] |
| Soybean Fibre | $\ce{C6H10O5}$ | Cellulose-Einheiten; Choi und Okos \[2\] |
| Soybean Ash | $\ce{K2O}$ | zusammengefasste Minerale; Choi und Okos \[2\] |
| Squalene | $\ce{C30H50}$ | Dampfdruck nach Zafar und Chickos \[3\] |
| alpha-Tocopherol, gamma-Tocopherol | $\ce{C29H50O2}$, $\ce{C28H48O2}$ | Siedepunkte nach Damaceno et al. \[4\] |
| beta-Sitosterol | $\ce{C29H50O}$ | Dampfdruck nach Analogie (zu prüfen) |
| Linoleic and Linolenic acid (Wilson-Chickos) | $\ce{C18H32O2}$, $\ce{C18H30O2}$ | Dampfdruck nach Wilson und Chickos \[5\] |
| Soybean Phosphatides | Mischung aus PC, PE, PI und PA | Sojalecithin, AOCS \[6\] |
| Soybean Sodium Soaps | Natriumlinoleat |  |
| Caustic Soda, Phosphoric Acid, Sodium Phosphate | $\ce{NaOH}$, $\ce{H3PO4}$, $\ce{Na3PO4}$ | NBS 1982 \[7\] |
| Bleaching Earth | $\ce{Al2Si4O10(OH)2}$ | säureaktivierter Bentonit |



- **Schrotfeststoffe:** Das Protein, die löslichen Zucker, die Faser und die Asche übernehmen die Polynome für Wärmekapazität und Dichte von Choi und Okos \[2\]. Sie sind immer fest und reagieren in der Anlage nicht.

- **Fettsäuren:** Die Linolsäure und die Linolensäure von ChemSep ergeben bei 250 °C das 2.40- und das 2.26-Fache des Dampfdrucks nach Wilson und Chickos \[5\], was im Desodorierer eine Rolle spielt. Die beiden Wilson-Chickos-Kopien tragen die korrigierte Kurve, und jede andere Eigenschaft stammt von ChemSep. Wenn ein Fließbild beide Kopien enthält, verwenden der Stromeditor und die Blöcke die korrigierte Kopie.

- **Phosphatide:** Ein ppm Phosphor entspricht 25.13 ppm Soybean Phosphatides, gegenüber dem Faktor von etwa 25 der AOCS \[6\]. Sie sind ein nichtflüchtiges Lipid.

- **Raffinationschemikalien:** Die Seife, das Ätznatron, die Säure, das Phosphat und die Bleicherde sind immer fest, sodass der Flash sie aus dem Phasengleichgewicht herauslässt. Die Elektrolytdatenbank enthält bereits *Sodium Hydroxide* und *Trisodium Phosphate*, deshalb tragen diese Dateien andere Namen.

- **Glycerin** stammt von ChemSep. Der Neutralisator und der Bleicher brauchen es, wenn sie Öl verseifen oder hydrolysieren.

