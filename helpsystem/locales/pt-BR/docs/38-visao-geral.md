# Visão geral

O importador de simulações lê um caso feito em outro simulador de processos e constrói o mesmo fluxograma no DWSIM: os componentes, o pacote de propriedades, as correntes com suas condições, as operações unitárias com suas especificações e as conexões entre elas. Em seguida, ele resolve o fluxograma e, quando o arquivo de origem traz resultados, compara as duas soluções corrente por corrente.

O importador faz parte da edição Patreon e está disponível para todos os níveis de assinatura. Ele é o item **Importar arquivos de outros simuladores de processos** (*Import files from other process simulators*) do menu **Arquivo** (*File*), nas interfaces Clássica e Multiplataforma. Na interface Multiplataforma, o menu pertence à janela da simulação, portanto o item aparece quando um fluxograma está aberto.

O importador lê os próprios arquivos. Ele foi construído sem a interface de programação (API) de qualquer um dos outros programas, e não precisa que algum deles esteja instalado no computador. Os nomes dos simuladores são marcas registradas de seus proprietários.

#### Arquivos que podem ser importados







| **Simulador** | **Arquivo** | **Como obtê-lo** |
|:---|:---|:---|
| Aspen Plus | `.bkp` | No Aspen Plus, salve o caso como arquivo de backup. O formato de documento (`.apw`) é binário e precisa ser exportado primeiro como backup. |
| Aspen HYSYS | `.xml` | No HYSYS, salve o caso como XML. O formato de caso (`.hsc`) é binário e precisa ser salvo primeiro como XML. |
| AVEVA Process Simulation | `.simx` | O arquivo da simulação como está. |
| CHEMCAD | `.cc7`, `.xlsx` | O arquivo da simulação do CHEMCAD 7 como está. Para o CHEMCAD 8 e o NXT, cujo arquivo de simulação (`.ccsim`) não pode ser lido, envie o relatório da simulação para o Excel com a topologia, a termodinâmica, os resumos dos equipamentos e as composições das correntes, e importe a pasta de trabalho. |
| COCO (COFE) | `.fsd` | O documento do fluxograma como está. |
| PRO/II | `.prz`, `.inp` | O arquivo compactado do caso, que traz seu arquivo de palavras-chave, ou o arquivo de palavras-chave exportado do PRO/II. |



O importador reconhece o formato pelo conteúdo do arquivo, portanto um arquivo renomeado ainda é reconhecido. Quando um arquivo é de um programa conhecido e não pode ser lido como está, a primeira página do assistente diz como exportá-lo.

#### O que uma conversão fornece

Um caso convertido é uma simulação comum do DWSIM, salva como um arquivo `.dwxmz`. O arquivo de origem não é alterado. Cada decisão da conversão é mostrada antes de qualquer coisa ser construída, com um de quatro estados:

Converted:  
a unidade tem um equivalente direto no DWSIM e recebe a especificação da origem como está.

Approximate:  
a unidade foi convertida com uma diferença que as observações explicam, por exemplo uma equação de estado modificada substituída pela padrão, ou uma especificação tirada das correntes resolvidas da origem.

Suggested:  
a escolha veio do Assistente de IA e deve ser revisada.

Not converted:  
o DWSIM não tem um equivalente definido para a unidade, ou sua especificação não pôde ser traduzida. Um marcador de posição ocupa seu lugar.

Uma unidade que fica como marcador de posição não é calculada. As correntes que saem dela mantêm os valores que o arquivo de origem tem para elas, para que o resto do fluxograma ainda possa ser construído e resolvido.

