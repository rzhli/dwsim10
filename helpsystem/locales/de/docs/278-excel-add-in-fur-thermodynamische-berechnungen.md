# Excel-Add-In für thermodynamische Berechnungen

#### Einführung

Das DWSIM-Excel-Add-In stellt Microsoft Excel einige der internen Routinen zur Berechnung thermodynamischer Eigenschaften zur Verfügung, darunter:

- Eigenschaften einzelner Komponenten (z. B. Siedepunkt, Wärmekapazität, Viskosität ...)

- Eigenschaften von Gemischen in einer Phase (z. B. Enthalpie, Entropie, molare Masse, Wärmeleitfähigkeit, Viskosität ...)

- Flash-Rechner für Druck-Temperatur, Druck-Enthalpie, Druck-Entropie, Druck-Dampfanteil und Temperatur-Dampfanteil mit einem Algorithmus Ihrer Wahl

- Weitere Hilfsfunktionen

Die Berechnung von Eigenschaften und Gleichgewichten steht Excel jetzt wie jede andere Add-In-Funktion zur Verfügung.

#### Installation

Das Excel-Add-In ist Teil des DWSIM Simulator für Windows Desktop. Sie müssen diesen zuerst installieren.

Merken Sie sich den Ort, an dem DWSIM installiert wurde, denn Sie benötigen ihn, um die XLL-Datei des Add-Ins zu finden.

Öffnen Sie nach der Installation von DWSIM Excel und gehen Sie zu Datei \> Optionen \> Add-Ins \> Verwalten (Excel-Add-Ins) \> Gehe zu \> Durchsuchen. Weitere Informationen: Hinzufügen oder Entfernen von Add-Ins in Excel

Suchen Sie im Installationsverzeichnis von DWSIM nach **DWSIM.xll**, wenn Sie die 32-Bit-Version von Excel verwenden, und andernfalls nach **DWSIM_64.xll**, wenn Sie die 64-Bit-Version verwenden.

#### Verwendung

Die von diesem Add-In bereitgestellten Funktionen werden in einer Kategorie mit dem Namen DWSIM zusammengefasst:




![](images/screens64/Excel03.png)



Die Funktionen zur Berechnung von Eigenschaften und Gleichgewichten benötigen Parameter, die einer oder mehreren Rückgaben von **GetPropPackList**, **GetCompoundList**, **GetPropList**, **GetCompoundPropList** und **GetPhaseList** entsprechen müssen. Die Funktionen sind selbsterklärend und geben Werte zurück, die in einer einzigen Spalte aufgelistet sind. Wahrscheinlich müssen Sie daher einige Zellen in einer einzigen Spalte markieren und die Funktionen mit Strg+Umschalt+Eingabe aufrufen:




![](images/screens64/Excel04.png)



Die Funktion **PTFlash** benötigt zum Beispiel den Namen des zu verwendenden Stoffdatenpakets, die Namen und Stoffmengenanteile der Komponenten, die Temperatur in K und den Druck in Pa. Optional können Sie neue Wechselwirkungsparameter angeben, welche die intern von DWSIM verwendeten überschreiben. Die Berechnungsergebnisse werden als (n+2) x (4)-Matrix zurückgegeben, wobei n die Anzahl der Komponenten ist. Die erste Zeile enthält die Namen der Phasen (in dieser Reihenfolge Vapor, Liquid, Liquid2 und Solid), die zweite die Stoffmengenanteile der Phasen, und die übrigen Zeilen enthalten die Stoffmengenanteile der Komponenten in den jeweiligen Phasen:




![](images/screens64/Excel05.png)



Bei den Flash-Berechnungsfunktionen PH, PS, TVF und PVF wird eine zusätzliche Zeile zurückgegeben, die in der ersten Spalte die Temperatur in K oder den Druck in Pa enthält.

#### Überschreiben von Wechselwirkungsparametern

Sie können die Wechselwirkungsparameter (*Interaction Parameters*), die von den Stoffdatenpaketen verwendet werden, direkt überschreiben, wenn Sie Berechnungen aus Excel aufrufen. Dazu geben Sie n x n-Matrizen mit den Werten an, wobei n die Anzahl der Komponenten ist. Diese Funktion ist optional und sollte nur verwendet werden, wenn Sie genau wissen, was Sie tun.

Die folgende Tabelle zeigt die vom Benutzer definierbaren Wechselwirkungsparameter für jedes Stoffdatenpaket:




![](images/screens64/excel1.png)



