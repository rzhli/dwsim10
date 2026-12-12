# Observações e limitações

- O digestor não modela os orgânicos da bauxita nem a digestão a alta temperatura da boehmita.

- A reversão no decantador e nos lavadores e a soda adsorvida na lama não são modeladas.

- A precipitação usa uma superfície de semente agrupada, sem uma distribuição de tamanho de partículas, e a nucleação não é modelada. No fim de uma batelada, o kernel de aglomeração superestima a aglomeração.

- O pacote mantém o oxalato de sódio como um componente dissolvido, de modo que a torta de oxalato o mostra no seu licor.

- O equilíbrio de caustificação Bayer (o maior C/S que a cal pode atingir) não é modelado; a eficiência da cal e o C/S alvo são entradas.

- Os reatores de conversão do DWSIM com pacotes de coeficiente de atividade, incluindo o Licores Bayer, colocam a água líquida com entalpia zero a 25 °C, de modo que uma reação que forma água líquida nessa condição deixa de contar 44 kJ por mol de água. Os blocos Bayer fazem essa correção por conta própria.

