# Caracterização do afluente

O bloco **Afluente de Águas Residuárias** (*Wastewater Influent*) escreve as frações de um efluente a partir da sua análise: DQO, DQO filtrada, DBO$_5$, SST, NTK, amônia, nitrato, fósforo total e fosfato, alcalinidade, pH, oxigênio dissolvido, sulfato e coliformes fecais. Ele divide a DQO por um conjunto de frações:

- **BSM1:** as frações do afluente médio do BSM1; nos seus valores padrão, o bloco escreve exatamente o afluente do BSM1;

- **STR 9:** o efluente primário típico do relatório ASM2d da IWA, com 40 % da DQO rapidamente biodegradável como acetato;

- **STOWA:** os inertes solúveis a partir da DQO filtrada do efluente e a divisão da parte biodegradável a partir da DBO (STOWA 1996);

- **Usuário** (*User*): as frações que o usuário informa.

Com o ASM1, o nitrogênio orgânico é um estado solúvel e um particulado; com o ASM2d, as frações carregam teores fixos de N e P, e o bloco avisa quando os totais ficam abaixo do que as frações orgânicas contêm. Os sólidos inorgânicos são os SST menos 0.75 g por g de DQO particulada. O carbono inorgânico decorre da alcalinidade e do pH; quando eles implicam mais $\ce{CO2}$ dissolvido do que a água saturada com $\ce{CO2}$ puro contém (cerca de 34 mmol/L a 25 C), o bloco avisa, porque um pH baixo que vem de ácidos orgânicos pertence à DQO.

