# Caractérisation de l’affluent

Le bloc **Affluent d’eaux usées** (*Wastewater Influent*) écrit les fractions d’une eau usée à partir de son analyse : DCO, DCO filtrée, DBO$_5$, MES, NTK, ammoniac, nitrate, phosphore total et phosphate, alcalinité, pH, oxygène dissous, sulfate et coliformes fécaux. Il répartit la DCO selon un jeu de fractions :

- **BSM1 :** les fractions de l’affluent moyen de BSM1 ; à ses valeurs par défaut, le bloc écrit exactement l’affluent de BSM1 ;

- **STR 9 :** l’effluent primaire typique du rapport ASM2d de l’IWA, avec 40 % de la DCO facilement biodégradable sous forme d’acétate ;

- **STOWA :** les inertes solubles à partir de la DCO filtrée de l’effluent et la répartition biodégradable à partir de la DBO (STOWA 1996) ;

- **Utilisateur :** les parts que l’utilisateur saisit.

Avec ASM1, l’azote organique est un état soluble et un état particulaire ; avec ASM2d, les fractions portent des teneurs fixes en N et en P, et le bloc avertit lorsque les totaux tombent en dessous de ce que les fractions organiques contiennent. Les solides inorganiques sont les MES moins 0.75 g par g de DCO particulaire. Le carbone inorganique se déduit de l’alcalinité et du pH ; lorsque ceux-ci impliquent plus de $\ce{CO2}$ dissous que n’en contient de l’eau saturée en $\ce{CO2}$ pur (environ 34 mmol/L à 25 C), le bloc avertit, parce qu’un pH bas dû aux acides organiques relève de la DCO.

