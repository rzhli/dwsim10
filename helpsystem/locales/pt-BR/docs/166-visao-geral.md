# Visão geral

As ferramentas de fertilizantes modelam os três grandes processos de nitrogênio e de fosfato: a ureia no ciclo de stripping com CO<sub>2</sub>, o ácido fosfórico por via úmida no processo di-hidrato e o nitrato de amônio, do neutralizador às pérolas. Elas fazem parte da edição Patreon, para os membros Premium, nas interfaces Clássica e Multiplataforma:

- quatro pacotes de propriedades na extensão de eletrólitos do Plus: **Urea (Synthesis Loop)**, **Urea (Recirculation and Finishing)**, **Phosphoric Acid (H3PO4-H2O)** e **Ammonium Nitrate (NH4NO3-H2O)**;

- seis operações unitárias: o **Reator de Ureia** (*Urea Reactor*), o **Stripper de Ureia** (*Urea Stripper*), a **Torre de Perolação** (*Prill Tower*), o **Digestor de Ácido Fosfórico** (*Phosphoric Acid Digester*), o **Filtro de Fosfogesso** (*Phosphogypsum Filter*) e o **Neutralizador de AN** (*AN Neutralizer*);

- os casos *Urea CO2 stripping plant* e *Phosphoric acid dihydrate plant* da Biblioteca de Casos (*Case Library*), e o tutorial avançado sobre uma planta de nitrato de amônio.

Os blocos ficam em *Produtos Químicos e Polímeros* (*Chemicals and Polymers*) na paleta. O condensador de carbamato, os lavadores, os evaporadores, os vasos de flash e o concentrador usam os blocos Resfriador (*Cooler*), Aquecedor (*Heater*), Flash e Reator de Conversão (*Conversion Reactor*) do DWSIM com os novos pacotes, por isso não precisam de blocos próprios.

#### Componentes

Oito componentes com a etiqueta *Fertilizers* vêm na pasta de componentes adicionais. Todos os valores deles vêm do NBS 1982 ou do NIST WebBook.







| Componente | Fórmula | Tipo | Entalpia de formação (kJ/mol) |
|:---|:---|:---|:---|
| Fluorapatite | $\ce{Ca10(PO4)6F2}$ | sólido | -13744 (cristal) |
| Hydroxyapatite | $\ce{Ca10(PO4)6(OH)2}$ | sólido | -13477 (cristal) |
| Calcium Sulfate Hemihydrate | $\ce{CaSO4.0.5H2O}$ | sólido | -1576.74 (alfa) |
| Orthophosphoric Acid | $\ce{H3PO4}$ | soluto | -1266.9 (líquido) |
| Fluorosilicic Acid | $\ce{H2SiF6}$ | soluto | -2389.1 (aquoso) |
| Biuret | $\ce{C2H5N3O2}$ | fundido | -437.0 (gás ideal) |
| Ammonium Nitrate (AN) | $\ce{NH4NO3}$ | fundido | -181.17 (NH3 + HNO3 gasosos) |
| Silicon Tetrafluoride | $\ce{SiF4}$ | gás | -1614.94 (gás ideal) |



**Tipos:** um sólido é sempre sólido e mantém a entalpia de formação do cristal. Um soluto fica no líquido, com pressão de vapor desprezível e capacidade calorífica de gás ideal igual à do líquido. Um fundido é tratado pelo pacote de ureia ou pelo de nitrato de amônio, que constrói o líquido e o cristal a partir dos valores do cristal nos comentários do arquivo.

**Nitrato de amônio:** o banco de dados de eletrólitos já tem um sal Ammonium Nitrate para os pacotes de eletrólitos, e ele fica como está. O novo componente é molecular, para que um único pacote possa levá-lo da solução ao fundido e às pérolas. O seu gás ideal é o gás dissociado, porque o nitrato de amônio vaporiza como NH<sub>3</sub> e HNO<sub>3</sub>; do cristal até esse gás, ele consome 184.39 kJ/mol, o valor do NBS.

**Entalpias de formação dos bancos de dados:** o DWSIM guarda -245.62 kJ/mol para a ureia (NIST: -237.61), -272.60 para o HF (NBS: -271.1) e -801.14 para o ácido sulfúrico (JANAF: -735.13). Cada novo pacote calcula a entalpia verdadeira de uma fase a partir dos seus próprios dados de referência e então subtrai a entalpia de formação que o DWSIM guarda para cada componente. Por isso, um bloco que soma o calor de reação a partir das entalpias de formação do DWSIM obtém o calor de reação verdadeiro, qualquer que seja o valor que o banco de dados guarda.

