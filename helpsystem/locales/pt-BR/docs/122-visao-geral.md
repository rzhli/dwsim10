# Visão geral

As ferramentas de soja modelam uma planta de extração por solvente para soja, dos flocos condicionados ao farelo e ao óleo bruto, e uma refinaria química que leva o óleo bruto a óleo refinado, clarificado e desodorizado (RBD). Elas fazem parte da edição Patreon, para membros Premium e Premium+, nas interfaces Clássica e Multiplataforma:

- **Óleos Vegetais (NRTL)** (*Vegetable Oils (NRTL)*), um pacote de propriedades para o óleo, a miscela, o farelo, os vapores de hexano e de água e as correntes do refino;

- o utilitário **Análise de Correntes de Soja** (*Soybean Stream Analysis*), que lê uma corrente nas grandezas de uma planta de esmagamento e de uma refinaria e grava uma corrente a partir delas;

- sete operações unitárias: **Extrator por Percolação** (*Percolation Extractor*), **Dessolventizador-Tostador** (*Desolventizer-Toaster*), **Secador-Resfriador de Farelo** (*Meal Dryer-Cooler*), **Degomador de Óleo** (*Oil Degummer*), **Neutralizador Cáustico** (*Caustic Neutralizer*), **Branqueador de Óleo** (*Oil Bleacher*) e **Desodorizador de Óleo** (*Oil Deodorizer*), que se baseiam nas operações unitárias de celulose e papel e ficam em *Farmacêutica e Alimentos* (*Pharma and Food*) na paleta;

- o caso *Soybean crushing plant with an oil refinery* da Biblioteca de Casos (*Case Library*), que os reúne.

Os evaporadores, os condensadores, o decantador de água e hexano e as bombas de uma planta de esmagamento são os aquecedores, vasos, resfriadores e bombas do DWSIM, e o retificador (stripper) de óleo é o Desodorizador de Óleo operado como uma coluna em contracorrente. A quebra, a laminação, os expanders, o tamanho de partícula do farelo e a degomagem enzimática não são modelados.

