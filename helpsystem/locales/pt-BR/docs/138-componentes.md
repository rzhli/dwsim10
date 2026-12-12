# Componentes

A planta usa glicose e maltose do FoodProp, água, etanol, $\ce{CO2}$, glicerol e ácido acético do ChemSep, ácido L-lático do FoodProp, a fibra como os componentes adicionais *Cellulose* e *Xylan*, a levedura como *Biomass_Yeast* e o óleo de milho como trilinoleína e trioleína. Os componentes que os bancos de dados não têm estão na pasta de componentes adicionais, com a etiqueta *Corn*:







| Componente | Fórmula | Tipo | Entalpia de formação |
|:---|:---|:---|:---|
| Corn Starch | $\ce{C6H10O5}$ (unidade de anidroglicose) | sólido | ancorada na glicose \[1\] |
| Corn Protein | por 100 g, 16.0 % de N | sólido | combustão do glúten \[2\] |
| Corn Ash | $\ce{K2O}$ | sólido | NBS 1982 |
| Corn Dextrins (DP10) | $\ce{C60H102O51}$ | dissolvido | ancorada na glicose \[1\] |
| Maltotriose (DP3) | $\ce{C18H32O16}$ | dissolvido | ancorada na glicose \[1\] |
| Succinic acid | $\ce{C4H6O4}$ | dissolvido | NIST WebBook |



- **Entalpias dos carboidratos:** as entalpias de formação do amido, das dextrinas e da maltotriose são ancoradas na glicose cristalina ($-$<!-- -->1271.1 kJ/mol) e nos calores de hidrólise calorimétricos de Goldberg e Tewari \[1\], $-$<!-- -->4.31 kJ/mol por ligação glicosídica. Se a entalpia do amido viesse do seu calor de combustão, a hidrólise liberaria $-$<!-- -->43.8 kJ/mol, dez vezes o calor medido. O amido ancorado ainda queima com 17.33 kJ/g, 1.4 % abaixo do valor de Domalski \[2\].

- **Açúcares dos bancos de dados:** a glicose e a maltose dos bancos de dados têm entalpias de formação que não são as dos sólidos ($-$<!-- -->1035.0 kJ/mol para a glicose), por isso os blocos de milho calculam seus calores de reação a partir dos valores ancorados a 25 °C e das extensões de reação.

- **Dextrinas:** as dextrinas agrupadas são uma cadeia linear de 10 unidades de glicose com DE de 10.99. Com 1 % de glicose, 4 % de maltose e 6 % de maltotriose, elas dão um liquefeito de DE 15.

- **Maltotriose:** o registro do FoodProp chamado Maltotriose é uma maltotriose permetilada ($\ce{C29H54O16}$), por isso o componente de milho tem seu próprio nome, Maltotriose (DP3).

- **Sólidos:** o amido, a proteína e as cinzas usam a capacidade calorífica e a densidade dos componentes carboidrato, proteína e cinzas de Choi e Okos \[3\]. O amido nativo e o gelatinizado não são distinguidos, porque as fontes abertas não fornecem um calor de gelatinização.

