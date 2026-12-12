# Visão geral

As ferramentas de alumina modelam uma refinaria Bayer para bauxita gibbsítica com digestão a baixa temperatura, da bauxita à alumina calcinada e ao longo do circuito de licor. Elas fazem parte da edição Patreon, para membros Premium e Premium+, nas interfaces Clássica e Multiplataforma:

- **Licores Bayer** (*Bayer Liquors*), um pacote de propriedades para os licores cáusticos de aluminato, os minerais da bauxita, a lama vermelha, o hidrato e a alumina;

- o utilitário **Análise de Correntes Bayer** (*Bayer Stream Analysis*), que lê uma corrente nas grandezas de uma refinaria e grava uma corrente a partir delas;

- oito operações unitárias: **Digestor de Bauxita** (*Bauxite Digester*), **Decantador de Lama** (*Mud Settler*), **Trem de Lavadores de Lama** (*Mud Washer Train*), **Trem de Precipitadores** (*Precipitator Train*), **Calcinador de Hidrato** (*Hydrate Calciner*), **Evaporador de Licor** (*Liquor Evaporator*), **Caustificador Bayer** (*Bayer Causticizer*) e a **Remoção de Oxalato** (*Oxalate Removal*), que se baseiam nas operações unitárias de celulose e papel;

- o caso *Gibbsitic bauxite alumina refinery* da Biblioteca de Casos (*Case Library*), que as reúne.

As ferramentas cobrem a bauxita gibbsítica e a digestão a cerca de 140 a 150 °C. A digestão a alta temperatura de bauxitas boehmíticas e diaspóricas, a distribuição de tamanho de partículas do hidrato, a moagem e a classificação não são modeladas.

#### Convenções do licor {#convenções-do-licor-.unnumbered}

As grandezas do licor seguem a convenção norte-americana, todas a 25 °C:

- **C (cáustico):** NaOH e aluminato de sódio, como g/L de $\ce{Na2CO3}$;

- **A (alumina):** a alumina dissolvida, como g/L de $\ce{Al2O3}$;

- **S (soda total):** C mais o carbonato de sódio, como g/L de $\ce{Na2CO3}$;

- **A/C** e **C/S**, e a razão molar $\alpha_{c}=0.96197/(A/C)$.

