# O assistente de importação

O assistente tem o mesmo layout do Assistente de Simulação (*Simulation Wizard*): as etapas são listadas à esquerda, e Voltar (*Back*) e Avançar (*Next*) passam de uma a outra. O assistente só constrói a simulação na última etapa.

#### Arquivo da simulação

Escolha o arquivo com **Procurar** (*Browse*). O assistente mostra qual simulador e qual versão o escreveram e se ele está pronto para ser lido. **Ler o arquivo** (*Read the file*) lê o caso e prepara a conversão. A tabela abaixo dele lista o que o leitor e o conversor têm a dizer sobre o caso como um todo: seções que foram ignoradas, componentes sem correspondência, unidades de medida que foram assumidas.

A mesma página mostra o modelo com que o Assistente de IA responde e um link para suas configurações. Com **Perguntar ao Assistente de IA sobre o que não pôde ser convertido** (*Ask the AI Assistant about what could not be converted*) marcado, o Assistente é consultado sobre os itens que o importador deixou em aberto: um componente que ele não conseguiu associar, um método de propriedades sem um pacote definido, a cinética de uma reação, uma unidade sem equivalente. Suas respostas entram na conversão como sugestões e são listadas na tabela. A opção vem marcada quando o Assistente está configurado com um modelo que não roda no computador; um modelo local raramente responde bem a essas perguntas.

#### Unidades

Uma linha para cada operação unitária da origem: seu nome, seu tipo, o que ela se torna no DWSIM, o estado da conversão e as observações. Leia as observações das linhas coloridas: elas dizem o que foi assumido e o que precisa ser verificado ou definido manualmente após a importação.

Desmarque a caixa na coluna **Construir** (*Build*) para deixar uma unidade de fora. Isso é útil quando se sabe que uma unidade é problemática, ou para importar primeiro uma parte de um fluxograma grande.

#### Correntes

As correntes de matéria, de onde cada uma vem e para onde vai, e sua temperatura, pressão e vazão molar. Uma alimentação mostra o que a origem especifica. As outras correntes mostram o que a origem calculou, quando o arquivo tem resultados.

#### Termodinâmica

A tabela superior associa os componentes da origem aos componentes do DWSIM. A maioria é associada pelo número CAS ou pelo nome. Se um componente não foi associado, digite na linha o nome que ele tem no DWSIM ou seu número CAS.

A tabela inferior mostra o pacote de propriedades escolhido para o método de propriedades da origem. Escolha outro pacote na lista para alterá-lo.

#### Construção

Escolha onde a simulação do DWSIM é salva e clique em **Construir e resolver** (*Build and solve*). A tabela mostra o resultado: quantos objetos foram construídos, se o fluxograma é resolvido, os erros do solver, e a temperatura e a vazão das correntes ao lado dos valores da origem.

Com **Tentar reparar o que não for resolvido** (*Try to repair what does not solve*) marcado, o importador faz várias tentativas antes de mostrar o resultado. Ele pode redesenhar o fluxograma quando a origem não tem um desenho utilizável, dar mais tempo ao solver, dar a uma coluna mais iterações, pedir um reparo ao Assistente de IA e, como último recurso, deixar de fora a unidade que falha. Cada tentativa é listada, e a melhor é mantida. Esses reparos nunca alteram dados de processo: as condições de uma alimentação e as especificações de uma unidade ficam como estão na origem. Quando o Assistente considera que uma delas está errada, ele diz isso em uma proposta que é mostrada e deixada para você aplicar.

**Concluir** (*Finish*) fecha o assistente e abre a simulação salva.

