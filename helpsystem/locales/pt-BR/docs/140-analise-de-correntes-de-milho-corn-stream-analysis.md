# Análise de Correntes de Milho (*Corn Stream Analysis*)

O utilitário fica no menu Utilitários (*Utilities*). Ele trabalha com a composição global de uma corrente, por isso não precisa que a corrente esteja calculada, e informa:

- **Composição, % da corrente:** umidade, etanol, outros voláteis, sólidos totais (o que fica quando a amostra é seca), sólidos em suspensão, sólidos dissolvidos, óleo, amido e proteína bruta.

- **Base seca, % dos sólidos totais:** amido, proteína bruta, óleo, fibra, cinzas e células de levedura. A proteína bruta é o nitrogênio dos componentes não voláteis vezes 6.25, como em uma análise Kjeldahl, por isso ela conta a proteína do milho e a levedura.

- **O líquido a 20 °C, como uma amostra centrifugada de HPLC:** densidade, etanol em g/L e em % em volume, DP1 (glicose), DP2 (maltose), DP3, DP4+ (as dextrinas), glicerol e ácidos lático, acético e succínico, em g/L. Uma corrente com menos da metade de água e etanol, como o milho ou o DDG, não recebe esses valores.

- **Carboidrato:** o DE do carboidrato dissolvido pela fórmula de Murthy ($100 \times 180.16/M$ para cada cadeia, ponderado pela massa), seu perfil de DP1 a DP4+, o amido e os açúcares como glicose, e o etanol teórico a 0.511 kg por kg de glicose.

O utilitário também escreve uma corrente a partir das grandezas do laboratório da planta: a umidade ou os sólidos totais, o etanol e o ácido acético, e o amido, a proteína, o óleo, a fibra, as cinzas, a levedura, os açúcares e os subprodutos como % dos sólidos totais. A fibra é escrita como 42 % de celulose e 58 % de xilana, e o óleo como 51 % de trilinoleína e 49 % de trioleína. Dez predefinições vêm de um único balanço de massa do milho de projeto, por isso são coerentes entre si: milho (14 % de umidade; 72 % de amido, 9.5 % de proteína, 4.0 % de óleo, 11.0 % de fibra, 1.5 % de cinzas e 2.0 % de açúcares em base seca \[5, 6\]), mosto, liquefeito, vinho, vinhaça integral e fina, torta úmida, xarope, um DDG de alta proteína \[8\] e um DDGS \[7\]. Substitua-as pelos dados da planta.

Como as outras ferramentas de análise de correntes, o utilitário copia a tabela da corrente selecionada, exporta-a para um arquivo CSV ou de texto e exporta uma tabela com uma coluna para cada corrente de matéria.







| Verificação | Utilitário | Referência |
|:---|:---|:---|
| Etanol teórico do milho de projeto | L/t | L/t nas plantas brasileiras (94.1 %) |
| Predefinição de vinho, etanol no líquido | % v/v | % com 32 % de sólidos \[13\] |
| Predefinição de DDG de alta proteína, proteína bruta e óleo na base úmida | e 11.09 % | Embrapa \[8\] |
| Densidade do líquido da vinhaça fina a 20 °C | kg/m$^3$ | a 1030 kg/m$^3$ com os sólidos \[21\] |



