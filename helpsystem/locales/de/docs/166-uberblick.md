# Überblick

Die Düngemittelwerkzeuge bilden die drei großen Stickstoff- und Phosphatverfahren ab: Harnstoff mit dem CO<sub>2</sub>-Strippkreislauf, Nassphosphorsäure nach dem Dihydratverfahren und Ammoniumnitrat vom Neutralisator bis zu den Prills. Sie sind Teil der Patreon-Edition für Premium-Mitglieder, in der klassischen und in der plattformübergreifenden Oberfläche:

- vier Stoffdatenpakete in der Plus-Elektrolyt-Erweiterung: **Urea (Synthesis Loop)**, **Urea (Recirculation and Finishing)**, **Phosphoric Acid (H3PO4-H2O)** und **Ammonium Nitrate (NH4NO3-H2O)**;

- sechs Grundoperationen: der **Harnstoffreaktor** (*Urea Reactor*), der **Harnstoff-Stripper** (*Urea Stripper*), der **Prillturm** (*Prill Tower*), der **Phosphorsäure-Aufschlussreaktor** (*Phosphoric Acid Digester*), der **Phosphogipsfilter** (*Phosphogypsum Filter*) und der **AN-Neutralisator** (*AN Neutralizer*);

- die Fälle *Urea CO2 stripping plant* und *Phosphoric acid dihydrate plant* der Fallbibliothek (*Case Library*) sowie das fortgeschrittene Tutorial zu einer Ammoniumnitratanlage.

Die Blöcke befinden sich in der Palette unter *Chemikalien und Polymere* (*Chemicals and Polymers*). Der Carbamatkondensator, die Wäscher, die Verdampfer, die Flashbehälter und der Konzentrator verwenden die DWSIM-Blöcke Kühler, Erhitzer, Flash und Umsatzreaktor (*Conversion Reactor*) mit den neuen Stoffdatenpaketen, sodass sie keine eigenen Blöcke benötigen.

#### Komponenten

Acht Komponenten mit dem Tag *Fertilizers* befinden sich im Ordner der zusätzlichen Komponenten. Jeder Wert darin stammt aus NBS 1982 oder dem NIST WebBook.







| Komponente | Formel | Art | Bildungsenthalpie (kJ/mol) |
|:---|:---|:---|:---|
| Fluorapatite | $\ce{Ca10(PO4)6F2}$ | Feststoff | -13744 (Kristall) |
| Hydroxyapatite | $\ce{Ca10(PO4)6(OH)2}$ | Feststoff | -13477 (Kristall) |
| Calcium Sulfate Hemihydrate | $\ce{CaSO4.0.5H2O}$ | Feststoff | -1576.74 (alpha) |
| Orthophosphoric Acid | $\ce{H3PO4}$ | Gelöstes | -1266.9 (flüssig) |
| Fluorosilicic Acid | $\ce{H2SiF6}$ | Gelöstes | -2389.1 (wässrig) |
| Biuret | $\ce{C2H5N3O2}$ | Schmelze | -437.0 (ideales Gas) |
| Ammonium Nitrate (AN) | $\ce{NH4NO3}$ | Schmelze | -181.17 (NH3 + HNO3 Gas) |
| Silicon Tetrafluoride | $\ce{SiF4}$ | Gas | -1614.94 (ideales Gas) |



**Arten:** Ein Feststoff bleibt immer fest und behält die Bildungsenthalpie des Kristalls. Ein Gelöstes bleibt in der Flüssigkeit, mit vernachlässigbarem Dampfdruck und einer Wärmekapazität des idealen Gases, die der der Flüssigkeit entspricht. Eine Schmelze wird vom Harnstoff- oder vom Ammoniumnitrat-Stoffdatenpaket getragen, das die Flüssigkeit und den Kristall aus den Kristallwerten in den Kommentaren der Datei aufbaut.

**Ammoniumnitrat:** Die Elektrolytdatenbank enthält bereits ein Salz Ammoniumnitrat (*Ammonium Nitrate*) für die Elektrolyt-Stoffdatenpakete, und es bleibt unverändert. Die neue Komponente ist molekular, damit ein Stoffdatenpaket sie von der Lösung über die Schmelze bis zu den Prills führen kann. Ihr ideales Gas ist das dissoziierte Gas, weil Ammoniumnitrat als NH<sub>3</sub> und HNO<sub>3</sub> verdampft; vom Kristall zu diesem Gas braucht es 184.39 kJ/mol, den NBS-Wert.

**Bildungsenthalpien der Datenbanken:** DWSIM führt -245.62 kJ/mol für Harnstoff (NIST: -237.61), -272.60 für HF (NBS: -271.1) und -801.14 für Schwefelsäure (JANAF: -735.13). Jedes neue Stoffdatenpaket berechnet die wahre Enthalpie einer Phase aus seinen eigenen Referenzdaten und zieht dann die Bildungsenthalpie ab, die DWSIM für jede Komponente führt. Ein Block, der die Reaktionswärme aus den DWSIM-Bildungsenthalpien addiert, erhält daher die wahre Reaktionswärme, unabhängig vom Wert in der Datenbank.

