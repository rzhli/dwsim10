# Visão geral

A ferramenta Acoplamento com Reservatório (*Reservoir Coupling*) executa uma simulação de reservatório junto com a rede de coleta e a planta de processo de um fluxograma do DWSIM. O reservatório é resolvido pelo OPM Flow, o simulador black-oil de código aberto da iniciativa Open Porous Media, a partir de um arquivo comum de modelo de reservatório, que os engenheiros de reservatório chamam de deck (arquivo `.DATA`). A superfície é o fluxograma aberto: uma Rede de Tubulações (*Pipe Network*) que reúne os poços, seguida de todos os equipamentos que a simulação tiver.

Os dois modelos trocam informações uma vez por passo de relatório do modelo de reservatório:

1.  O reservatório executa um passo de relatório com um limite de pressão na cabeça do poço (THP) em cada produtor e retorna as vazões de óleo, gás e água de cada poço.

2.  As vazões se tornam uma corrente composicional em cada cabeça de poço, o fluxograma é resolvido, e a Rede de Tubulações retorna a pressão de que cada cabeça de poço precisa para entregar sua produção.

3.  Essa pressão, sub-relaxada, é o limite de THP do poço no próximo passo de relatório.

4.  Os valores lidos do fluxograma resolvido também podem ser enviados ao reservatório para o próximo passo: uma vazão de injeção, um limite de produção de um grupo ou o gás de elevação disponível para os poços.

A troca é explícita: cada lado vê o outro com um atraso de um passo de relatório. Passos de relatório curtos e o fator de relaxação mantêm os dois consistentes.

A ferramenta faz parte da edição Patreon, para membros Premium+. Ela é o item **Acoplamento com Reservatório (OPM Flow)** (*Reservoir Coupling (OPM Flow)*) do menu **Ferramentas** (*Tools*) do fluxograma, nas interfaces Clássica e Multiplataforma.

#### O que é necessário

Um ambiente Linux para o OPM Flow:  
no Windows, o simulador de reservatório roda dentro do Subsistema do Windows para Linux (WSL), que precisa ser instalado com uma distribuição como o Ubuntu. No Linux, ele roda diretamente. O OPM Flow não tem um pacote para macOS.

Python 3 nesse ambiente:  
com o módulo `venv` (`sudo apt install python3 python3-venv` no Ubuntu).

OPM Flow:  
instalado pela própria ferramenta, a partir do Python Package Index, em um ambiente Python próprio (cerca de 300 MB). O OPM Flow é software livre sob a GPL e não é distribuído com o DWSIM.

Um modelo de reservatório:  
em que cada produtor a ser acoplado tem um limite de THP e uma tabela de elevação (`VFPPROD`) atribuídos em `WCONPROD`.

Um fluxograma:  
com uma Rede de Tubulações (*Pipe Network*) que tem um bloco Fonte (*Source*) por produtor, cada um ligado a uma corrente de matéria, e duas correntes de matéria que fornecem a composição do óleo de tanque e do gás do separador.

