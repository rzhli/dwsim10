# Overview

The soybean tools model a solvent extraction plant for soybean, from the conditioned flakes to the meal and the crude oil, and a chemical refinery that takes the crude oil to refined, bleached and deodorized (RBD) oil. They are part of the Patreon edition, for Premium and Premium+ members, in the Classic and in the Cross-Platform interfaces:

- **Vegetable Oils (NRTL)**, a property package for the oil, the miscella, the meal, the hexane and water vapours and the refining streams;

- the **Soybean Stream Analysis** utility, which reads a stream in the quantities of a crushing plant and a refinery and writes a stream from them;

- seven unit operations: **Percolation Extractor**, **Desolventizer-Toaster**, **Meal Dryer-Cooler**, **Oil Degummer**, **Caustic Neutralizer**, **Oil Bleacher** and **Oil Deodorizer**, which build on the base of the pulp and paper unit operations and sit under *Pharma and Food* in the palette;

- the *Soybean crushing plant with an oil refinery* case of the Case Library, which joins them.

The evaporators, the condensers, the water and hexane decanter and the pumps of a crushing plant are the DWSIM heaters, vessels, coolers and pumps, and the oil stripper is the Oil Deodorizer run as a counter-current column. Cracking, flaking, expanders, the particle size of the meal and enzymatic degumming aren’t modeled.

