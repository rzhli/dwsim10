# Aufbau einer Anlage

Der Fall *Corn-only dry-grind ethanol plant* der Fallbibliothek (*Case Library*) vermahlt 143 t/h Mais (1.2 Mt pro Jahr), die Größe einer brasilianischen reinen Maisanlage, die Eukalyptus-Hackschnitzel verbrennt:

- Der Mais wird mit Kochwasser und Backset auf 32 % Feststoffe aufgeschlämmt, auf DE 15 verflüssigt und in 60-h-Chargen vergoren;

- die Bierkolonne strippt das Bier mit Frischdampf, und der Rektifikator und das Molekularsieb erzeugen wasserfreies Ethanol;

- Paddelsiebe nehmen die Faser aus der Vollschlempe, ein Dekanter teilt den Rest in den Proteinkuchen und die Dünnschlempe \[9\], 30 % der Dünnschlempe kehren als Backset zurück, und der Rest wird zu Sirup eingedampft, aus dem eine Zentrifuge das Maisöl abtrennt;

- ein Trockner erzeugt aus dem Kuchen das proteinreiche DDG, und ein anderer trocknet die Faser mit dem Sirup zu einem Faserprodukt.







| Größe | Fall | Referenz |
|:---|:---|:---|
| Wasserfreies Ethanol, L/t Mais |  | bis 445 (brasilianische Anlagen 420 bis 440) |
| Ethanol im Bier, % v/v der Flüssigkeit |  | \[13\] |
| Maisöl, kg/t Mais |  | (RenovaCalc-Formular \[20\]) |
| Proteinreiches DDG, kg/t und Rohprotein wie eingesetzt | , 42.9 % | \[20\], 42.9 % \[19\] |
| Faserprodukt, kg/t und Rohprotein wie eingesetzt | , 12.4 % | \[20\], 13.9 % \[19\] |
| Koppelprodukte auf Trockenbasis, kg/t Mais |  | \[20\] |
| Wärmeenergie, MJ/L Ethanol |  | für eine Anlage, die ihr gesamtes DG trocknet \[18\] |
| Eukalyptus-Hackschnitzel mit 35 % Feuchte, kg/t Mais |  | bis 464 in Brasilien |



Drei Punkte erfordern beim Aufbau einer Anlage Sorgfalt:

- DWSIM-Kolonnen führen keine Feststoffe. Führen Sie die nichtflüchtigen Feststoffe mit einem Komponententrenner um die Bierkolonne herum, erwärmen Sie sie auf die Sumpftemperatur und führen Sie sie dem Sumpf als Vollschlempe wieder zu.

- Der Rektifikator konvergiert am besten, wenn seine Zuläufe flüssig sind, kondensieren Sie also das Phlegma und den Regenerationsstrom des Molekularsiebs. Die Energie einer Anlage muss dann die Verdampfung auslassen, die das Modell wiederholt: In einer Anlage geht der Dampf des Rektifikators direkt zu den Sieben.

- Wenn die Siebregeneration mit einer Rückführung geschlossen wird, während der Rektifikator eine Sumpfstrom-Spezifikation hat, geht das Wasser, das die Regeneration zurückbringt, in das Destillat, und die Schleife driftet zu nassem, hydratisiertem Ethanol. Der Fall hält die Regeneration als Zulauf bei ihrem konvergierten Wert.

