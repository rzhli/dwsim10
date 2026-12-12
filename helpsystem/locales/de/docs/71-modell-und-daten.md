# Modell und Daten

Das Modell ist COSMO-SAC \[1\] mit der Parametrisierung GMHB1808 des Virtual Laboratory for Properties Prediction der UFRGS (LVPP) \[2\]. Die Oberfläche jedes Moleküls wird in Segmente unterteilt. Zwei Segmente in Kontakt haben eine Energie, die mit der Abweichung zwischen ihren Ladungsdichten $\sigma_{m}$ und $\sigma_{n}$ wächst,



\[
\Delta W_{mn}=\frac{f_{pol}\,\alpha}{2}\left(\sigma_{m}+\sigma_{n}\right)^{2}+c_{HB}\,\max\left(0,\sigma_{acc}-\sigma_{HB}\right)\min\left(0,\sigma_{don}+\sigma_{HB}\right)
\]


wobei der zweite Term hinzukommt, wenn ein Segment zu einem Wasserstoffbrücken-Donor und das andere zu einem Akzeptor gehört. Donoren sind die an Sauerstoff gebundenen Wasserstoffatome, mit einer Klasse für Wasser und einer anderen für die übrigen Komponenten. Akzeptoren sind Sauerstoff-, Stickstoff- und Fluoratome in vier Klassen: Wasser, an Wasserstoff gebundene Atome, an ein einziges Atom gebundene Atome (wie in Ketonen und Nitrilen) und an zwei oder mehr Atome gebundene Atome (wie in Ethern, Estern und tertiären Aminen). Jedes Klassenpaar hat seine eigene Konstante $c_{HB}$. Der Aktivitätskoeffizient einer Komponente ist die Summe über ihre Segmente der Differenz zwischen den Segmentaktivitätskoeffizienten im Gemisch und in der reinen Komponente, plus ein Flory-Huggins-Term, der auf den Molekülvolumina aufbaut.

Die Sigma-Profile sind die der LVPP-Sigma-Profil-Datenbank, Version 20.06, berechnet mit GAMESS auf dem Niveau HF/TZVP \[2\]. Die Datenbank wird unter der MIT-Lizenz vertrieben und enthält 1,755 Moleküle, darunter die gängigen Lösungsmittel, Wasser, leichte Gase, Ibuprofen und Paracetamol.

Die Dampfphase, die Enthalpien und die übrigen Eigenschaften werden wie bei den anderen Aktivitätskoeffizientenpaketen berechnet. Die Excess-Enthalpie ergibt sich aus der Temperaturableitung der Aktivitätskoeffizienten.

