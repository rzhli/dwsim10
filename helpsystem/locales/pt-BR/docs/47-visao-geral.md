# Visão geral

A ferramenta Análise PVT (*PVT Analysis*) leva um fluido de reservatório de seu relatório PVT de laboratório a um modelo de equação de estado que o fluxograma e um simulador de reservatório podem usar. Ela faz quatro coisas:

1.  Ela caracteriza o fluido: a fração pesada da composição informada (C7+ ou uma fração posterior) é dividida em frações de número de carbono único, cada uma recebe propriedades críticas, e as frações são agrupadas em alguns pseudocomponentes.

2.  Ela simula os experimentos do relatório PVT com uma equação de estado cúbica: pressão de saturação, expansão a composição constante, liberação diferencial, depleção a volume constante, teste de separador e teste de inchamento, com as viscosidades do óleo e do gás.

3.  Ela ajusta propriedades das frações pesadas aos dados medidos por regressão, e informa o quanto os dados determinam cada variável ajustada.

4.  Ela calcula a pressão mínima de miscibilidade do fluido com um gás de injeção.

5.  Ela envia o fluido ao fluxograma (componentes, pacote de propriedades e uma corrente) e o grava para um simulador de reservatório, como um modelo composicional ou como tabelas black-oil.

A ferramenta faz parte da edição Patreon, para membros Premium e Premium+. Ela é o item **Análise PVT** (*PVT Analysis*) do menu **Ferramentas** (*Tools*) do fluxograma, nas interfaces Clássica e Multiplataforma. A janela abre para qualquer usuário; **Executar** (*Run*), **Ajustar** (*Fit*), **Enviar ao fluxograma** (*Send to flowsheet*) e **Exportar** (*Export*) exigem a assinatura.

A ferramenta tem seus próprios cálculos de equilíbrio de fases. Eles não dependem do algoritmo de flash selecionado no fluxograma, e a ferramenta não o altera.

