# Análise do fluxograma com IA

O DWSIM integra o Assistente de IA diretamente ao fluxo de trabalho da simulação em vários pontos importantes. Quando o Assistente de IA está instalado, o assistente Nova Simulação (*New Simulation*) pode pedir a ele um fluxograma inicial do processo escolhido, ou uma simulação inteira montada a partir de uma descrição do processo (Seção [Assistente Nova Simulação](06-simulacao.md#sec:new-simulation-wizard)).

Em qualquer fluxograma aberto, os botões **Obter Insights** (*Get Insights*) e **Solucionar Problemas** (*Troubleshoot*) da barra de ferramentas enviam o estado completo do fluxograma ao Assistente e exibem uma análise estruturada em um visualizador Markdown; o primeiro se concentra em oportunidades de otimização, e o segundo no diagnóstico de problemas de convergência ou de configuração.




![Insights da IA para o fluxograma atual.](images/screens100/a4.png)

*Insights da IA para o fluxograma atual.*



As duas ações também estão disponíveis com o botão direito no diagrama (PFD) para operações unitárias individuais. Além disso, se você clicar com o botão direito em um objeto específico e selecionar **Obter Insights**, o Assistente produz uma análise focada nessa operação unitária ou corrente. Todos esses recursos exigem que o servidor do Assistente do DWSIM (*DWSIM Assistant*) esteja em execução e que pelo menos um backend de LLM esteja configurado.




![Insights da IA para a operação unitária atual.](images/screens100/14.png)

*Insights da IA para a operação unitária atual.*



