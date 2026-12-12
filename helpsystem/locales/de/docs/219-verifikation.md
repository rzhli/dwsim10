# Verifikation

Jede Phase der Arbeit hat ein Validierungsskript in den Patreon-Quellen (`plus/DWSIM.Extensions.Wastewater/validation`). Die wichtigsten Ergebnisse:







| Prüfung | Ergebnis |
|:---|:---|
| BSM1 mit offenem Regelkreis (Alex et al. 2008, Anhang 4) | jeder Zustand der fünf Becken und der zehn Schichten innerhalb von $2\times10^{-4}$ |
| ASM1 bei 10 und 20 C, BSM- und Henze-Satz | 225 Prüfungen gegen ein unabhängiges Python-Modell |
| BSM2 anlagenweit, konstanter Zulauf | Ablauf innerhalb von 0.3 % des Matlab-Modells aus Lund nach 200 Tagen |
| ADM1-Faulbehälter von BSM2 | 21 Zustände innerhalb der gedruckten Stellen, pH-Wert 7.264 (7.263) |
| ASM2d-Matrix und Anlage | Matrix innerhalb von $4\times10^{-4}$ von STR 9; Anlage innerhalb von 0.05 % einer unabhängigen Lösung |
| UASB mit brasilianischem Abwasser | innerhalb der Bereiche von Saliba (2016), Souza (2010), Lobato und UFMG |
| API, DAF, Koagulation, Neutralisation | Beispiel aus API 421, BREF-Bänder, Beispiel 9-2 der US EPA |
| Chlor und UV | Daten von Kesar und Bhatti (2022) innerhalb von 4 %, WSA 2008 |
| Dynamisches BSM1, tageszeitlicher Zulauf | Ammoniak im Ablauf innerhalb von 0.001 mg N/L einer genauen Lösung mit Schritten von 15 min |
| BSM1 bei trockenem und regnerischem Wetter (Alex et al. 2008, offener Regelkreis) | Mittelwerte, EQ, Schlammproduktion und 95.-Perzentile innerhalb von 0.5 % |
| BSM1 mit geschlossenem Regelkreis, Anhang 5 und die Wetterdateien | stationärer Zustand innerhalb von 0.002 %; Mittelwerte und Indizes innerhalb von 0.2 % eines Python-Modells |
| BSM-Zulaufgenerator | die Python-Referenz auf $1.3\times10^{-7}$; Frachten über 609 Tage innerhalb von 0.2 % der Datei aus Lund |
| ASM3, BSM1-Ringversuch (Saagi 2014) | Ablauf innerhalb von 0.0015 % |
| NDHA-$\ce{N2O}$-Modell | Raten und Matrix gegen eine Python-Referenz; N-Bilanz mit $\ce{N2}$ und den Gasen |
| IWA-Biofilm-Benchmark BM1 | Substrat im Hauptstrom und Flüsse innerhalb von 3 % |
| MBR, Umlaufbecken, SBR | Python-Modelle auf $4\times10^{-12}$ und 0.03 %; Membranauslegung nach Lehrbuch exakt |
| Speziation, Mineralien, Chemie des Faulbehälters | minteq.v4 gegen Referenzen im Stil von PHREEQC; Faulbehälter nach Flores-Alsina (2016) |
| Biogasnutzung | bsm2-python-BHKW (248.9 kW$_{el}$), Ausbeuten nach Probiogas |
| Belebtschlamm-Auslegung (*Activated Sludge Designer*) | die Rechenbeispiele von A 131, Metcalf und Eddy und NBR 12209 im Rahmen ihrer Rundung |
| Unsicherheit und Schätzung | Statistik gegen numpy und scipy; synthetische BSM1-Parameter zurückgewonnen |



Über die BSM1-Sturmwetterdatei stimmen DWSIM und ein unabhängiges Python-Modell auf 0.4 % überein, aber beide ergeben ein Ammoniak im Ablauf, das etwa 6 % unter dem BSM1- Bericht liegt (5.36 gegenüber 5.68 mg N/L), und einen Ablaufqualitätsindex, der 2 % darunter liegt, während die Feststoffe, der CSB und das Nitrat auf 1.6 % übereinstimmen. Die Datei ergibt den veröffentlichten Zulaufqualitätsindex, und die Ursache ist nicht identifiziert.

Das ASM2d-Regressionsfließbild von WaterTAP weicht in fünf Zuständen vom veröffentlichten Modell ab (lösliches Substrat, Phosphat, PHA und Alkalinität), und die unabhängige Lösung stimmt bei ihnen mit DWSIM überein; der WaterTAP-Code schreibt die Alkalinitätskoeffizienten in Masse und lässt in zwei Zeilen einen Faktor 1.5 weg.

