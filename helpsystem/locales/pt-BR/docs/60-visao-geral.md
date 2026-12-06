# Visão geral

A ferramenta Solubilidade e Triagem de Solventes (*Solubility and Solvent Screening*) calcula quanto de um componente sólido se dissolve nos outros componentes de um fluxograma, com o pacote de propriedades da simulação. Ela responde às perguntas que surgem quando uma cristalização está sendo projetada: qual solvente dissolve melhor o produto quando quente e pior quando frio, como a solubilidade varia com a temperatura, e quanto produto um antissolvente retira da solução.

A ferramenta não precisa de correntes nem de operações unitárias. Ela trabalha com os componentes e com um pacote de propriedades do fluxograma aberto, e não altera a simulação.

A ferramenta faz parte da edição Patreon, para membros Premium+. Ela é o item **Solubilidade e Triagem de Solventes** do menu **Utilitários** (*Utilities*) do fluxograma, nas interfaces Clássica e Multiplataforma.

#### O que é necessário

Um soluto com dados de fusão:  
o componente precisa ter um ponto de fusão e uma entalpia de fusão. A lista de solutos mostra somente os componentes que têm ambos, com o maior ponto de fusão primeiro.

Os solventes como componentes da simulação:  
a ferramenta faz a triagem dos componentes que já estão no fluxograma. Adicione os solventes candidatos à simulação antes de abrir a ferramenta.

Um pacote de propriedades que descreva o líquido:  
um modelo de coeficiente de atividade (NRTL, UNIQUAC, UNIFAC e semelhantes) ou uma equação de estado. Com NRTL e UNIQUAC, o resultado depende dos parâmetros de interação de cada par de soluto e solvente.

