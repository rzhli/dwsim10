# Descripción general

Las herramientas de soja modelan una planta de extracción por solvente para soja, desde las hojuelas acondicionadas hasta la harina y el aceite crudo, y una refinería química que lleva el aceite crudo hasta aceite refinado, blanqueado y desodorizado (RBD). Forman parte de la edición Patreon, para los miembros Premium y Premium+, en las interfaces Clásica y Multiplataforma:

- **Aceites vegetales (NRTL)** (*Vegetable Oils (NRTL)*), un paquete de propiedades para el aceite, la miscela, la harina, los vapores de hexano y de agua y las corrientes de refinación;

- la utilidad **Análisis de corrientes de soja** (*Soybean Stream Analysis*), que lee una corriente en las magnitudes de una planta de molienda y de una refinería y escribe una corriente a partir de ellas;

- siete operaciones unitarias: **Extractor por percolación** (*Percolation Extractor*), **Desolventizador-tostador** (*Desolventizer-Toaster*), **Secador-enfriador de harina** (*Meal Dryer-Cooler*), **Desgomador de aceite** (*Oil Degummer*), **Neutralizador cáustico** (*Caustic Neutralizer*), **Blanqueador de aceite** (*Oil Bleacher*) y **Desodorizador de aceite** (*Oil Deodorizer*), que se construyen sobre la base de las operaciones unitarias de celulosa y papel y están en *Farmacéutica y alimentos* (*Pharma and Food*) en la paleta;

- el caso *Soybean crushing plant with an oil refinery* de la Biblioteca de casos (*Case Library*), que los une.

Los evaporadores, los condensadores, el decantador de agua y hexano y las bombas de una planta de molienda son los calentadores, recipientes, enfriadores y bombas de DWSIM, y el despojador de aceite es el Desodorizador de aceite operado como una columna en contracorriente. El quebrado, el laminado, los expansores, el tamaño de partícula de la harina y el desgomado enzimático no se modelan.

