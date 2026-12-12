# Montagem de uma planta

O caso *Corn-only dry-grind ethanol plant* da Biblioteca de Casos (*Case Library*) mói 143 t/h de milho (1.2 Mt por ano), o porte de uma planta brasileira só de milho que queima cavacos de eucalipto:

- o milho é misturado com água de cozimento e backset até 32 % de sólidos, liquefeito até DE 15 e fermentado em bateladas de 60 h;

- a coluna de vinho esgota o vinho com vapor direto, e a retificadora e a peneira molecular produzem etanol anidro;

- peneiras de pás retiram a fibra da vinhaça integral, um decantador separa o restante na torta de proteína e na vinhaça fina \[9\], 30 % da vinhaça fina retornam como backset, e o restante é evaporado até xarope, do qual uma centrífuga retira o óleo de milho;

- um secador produz o DDG de alta proteína a partir da torta, e outro seca a fibra com o xarope em um produto de fibra.







| Grandeza | Caso | Referência |
|:---|:---|:---|
| Etanol anidro, L/t de milho |  | a 445 (plantas brasileiras 420 a 440) |
| Etanol do vinho, % v/v do líquido |  | \[13\] |
| Óleo de milho, kg/t de milho |  | (formulário da RenovaCalc \[20\]) |
| DDG de alta proteína, kg/t e proteína bruta na base úmida | , 42.9 % | \[20\], 42.9 % \[19\] |
| Produto de fibra, kg/t e proteína bruta na base úmida | , 12.4 % | \[20\], 13.9 % \[19\] |
| Coprodutos em base seca, kg/t de milho |  | \[20\] |
| Energia térmica, MJ/L de etanol |  | para uma planta que seca todo o seu DG \[18\] |
| Cavacos de eucalipto com 35 % de umidade, kg/t de milho |  | a 464 no Brasil |



Três pontos exigem cuidado quando uma planta é montada:

- As colunas do DWSIM não transportam sólidos. Retire os sólidos não voláteis ao redor da coluna de vinho com um separador de componentes, aqueça-os até a temperatura do fundo e junte-os ao produto de fundo como vinhaça integral.

- A retificadora converge melhor com as alimentações líquidas, por isso condense a flegma e a corrente de regeneração da peneira molecular. A energia de uma planta então precisa deixar de fora a vaporização que o modelo repete: em uma planta, o vapor da retificadora vai direto para as peneiras.

- Se a regeneração da peneira for fechada com um reciclo enquanto a retificadora tem uma especificação de vazão de fundo, a água que a regeneração traz de volta vai para o destilado, e o laço deriva para etanol hidratado úmido. O caso mantém a regeneração como uma alimentação no seu valor convergido.

