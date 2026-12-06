# Ajuste do NRTL aos pontos medidos

Um modelo preditivo raramente dá a solubilidade de uma molécula nova com a exatidão de que um projeto de cristalização precisa. Quando algumas solubilidades foram medidas, o modelo NRTL pode ser ajustado a elas e depois usado no fluxograma.

Com um pacote de propriedades NRTL selecionado e as solubilidades medidas digitadas, **Ajustar o NRTL aos pontos medidos** (*Fit NRTL to measured points*) ajusta as duas energias de interação do soluto com cada solvente que tem pontos medidos. A aba Mensagens (*Messages*) mostra, para cada par, as energias ajustadas, as que o pacote tinha, o desvio antes e depois, e a solubilidade do modelo em cada temperatura medida ao lado do valor medido. Um solvente com um único ponto recebe um só valor para as duas energias. O fator de não aleatoriedade mantém o valor que o par já tem, ou 0.3.

O ajuste é feito em uma cópia privada do pacote, de modo que o fluxograma não muda neste momento. **Gravar no pacote** (*Store in package*) grava os pares ajustados no pacote de propriedades do fluxograma, substituindo os parâmetros que esses pares tinham. Depois, pressione **Executar** (*Run*) para ver as novas curvas, e salve o fluxograma para manter os parâmetros.

Algumas regras práticas:

- Duas energias ajustadas a dois ou três pontos reproduzem esses pontos e dizem pouco sobre o que está entre eles e além deles. Cinco ou mais pontos na faixa de temperatura do processo dão uma curva confiável dentro dessa faixa.

- O ajuste segue as temperaturas medidas. Acima da mais alta, a curva ajustada pode subir mais rápido que a real; verifique-a antes de usar o modelo para dimensionar uma etapa de dissolução.

- O ajuste toma como dados fixos os dados de fusão do soluto, ou da forma sólida selecionada. Um erro na entalpia de fusão é absorvido pelas energias de interação dentro da faixa ajustada e aparece fora dela.

- Somente o par do soluto com cada solvente é ajustado. Os pares entre solventes mantêm os parâmetros do pacote.

