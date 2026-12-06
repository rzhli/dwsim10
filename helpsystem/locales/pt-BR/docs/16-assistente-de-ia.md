# Assistente de IA

#### Visão geral

O Assistente de IA do DWSIM (*DWSIM AI Assistant*) é uma interface de inteligência artificial integrada diretamente ao DWSIM que permite aos usuários interagir com suas simulações de processo em linguagem natural. Baseado em grandes modelos de linguagem (LLMs), o Assistente entende o estado atual do fluxograma aberto (correntes, operações unitárias, composições e condições termodinâmicas) e pode responder a perguntas, modificar parâmetros, executar o solver e gerar relatórios profissionais, tudo por uma interface de chat conversacional acessível na janela principal do DWSIM.




![Assistente de IA do DWSIM (<em>DWSIM AI Assistant</em>).](images/screens100/a11.png)

*Assistente de IA do DWSIM (<em>DWSIM AI Assistant</em>).*



#### Backends de LLM

O Assistente suporta vários provedores de IA, que podem ser trocados durante a execução sem reiniciar o aplicativo. Os backends são organizados em dois grupos:

**Backends locais** (toda a inferência roda na máquina do usuário, por isso os dados não são enviados a servidores externos):

- **Ollama**: executor de modelos gratuito e de código aberto. O Assistente detecta automaticamente a memória da GPU e recomenda modelos, desde modelos leves com menos de 1B de parâmetros (apenas CPU) até modelos de 32B de parâmetros que exigem 14 GB ou mais de VRAM.

- **LM Studio**: motor de LLM local popular, com interface gráfica (porta padrão 1234). O Assistente pode listar, baixar, carregar e descarregar modelos pela API REST do LM Studio.

- **llama.cpp (llama-server)**: motor de inferência de alto desempenho. O Assistente inclui um **llama-server embutido (incorporado)** que pode ser baixado e iniciado automaticamente no painel de configurações, sem precisar de nenhuma instalação externa. Como alternativa, os usuários podem se conectar a uma instância externa do llama-server. Os arquivos de modelo GGUF podem ser baixados diretamente do Hugging Face pelo catálogo embutido.

**Backends na nuvem** (exigem uma chave de API ou credenciais):

- **OpenAI**: séries GPT-4.1, GPT-4o, o3 e o4-mini.

- **Anthropic Claude**: claude-sonnet-4-6, claude-opus-4-6, claude-haiku-4-5.

- **Google Gemini**: gemini-3-pro, gemini-3-flash, gemini-3-flash-lite.

- **AWS Bedrock**: usa a Converse API e suporta as famílias de modelos Claude, Nova, Llama e Mistral.

- **Azure OpenAI**: exige uma licença válida de DWSIM Premium Supporter e uma implantação do Azure já configurada.

- **Custom Endpoint**: qualquer endpoint compatível com a OpenAI, como vLLM ou NVIDIA NIM.




![LLMs locais (Ollama).](images/screens100/06.png)

*LLMs locais (Ollama).*






![Configurações de LLMs na nuvem.](images/screens100/07.png)

*Configurações de LLMs na nuvem.*



##### Configuração do Ollama para IA local (modo offline)

###### O que é o Ollama?

O Ollama é uma ferramenta gratuita e de código aberto que permite executar grandes modelos de linguagem (LLMs) inteiramente no seu próprio computador, sem conexão com a internet, sem chave de API e sem enviar dados a servidores externos. Quando ele é configurado como backend ativo no Assistente do DWSIM (*DWSIM Assistant*), todo o processamento de IA acontece localmente: os dados do seu fluxograma, os prompts e as respostas nunca saem da sua máquina. Por isso, o Ollama é a escolha recomendada para usuários que trabalham em ambientes isolados da rede (air-gapped), com dados de processo confidenciais, ou que simplesmente preferem evitar serviços em nuvem.

###### Passo 1: instalar o Ollama

1.  Abra um navegador e acesse **https://ollama.com**.

2.  Clique em **Download** e selecione o instalador do seu sistema operacional (Windows, macOS ou Linux).

3.  Execute o instalador e siga as instruções na tela. A instalação não exige nenhuma configuração especial.

4.  Depois de instalado, o Ollama roda automaticamente como um serviço em segundo plano. Por padrão, ele escuta em **http://localhost:11434**.

Para verificar se o Ollama está rodando, abra um terminal (Prompt de Comando ou PowerShell no Windows) e execute:

    ollama list

Se o Ollama estiver rodando corretamente, o comando mostra os modelos que você já baixou (a lista pode estar vazia em uma instalação nova).

###### Passo 2: baixar um modelo

O Ollama precisa de pelo menos um modelo baixado antes de processar solicitações. O Assistente do DWSIM funciona com qualquer modelo que suporte chamada de ferramentas (function calling). Os modelos recomendados e os requisitos de hardware deles estão listados abaixo.

Para baixar um modelo, abra um terminal e execute:

    ollama pull <model-name>

Por exemplo:

    ollama pull qwen3.5:4b

O download pode levar vários minutos, dependendo da sua conexão com a internet e do tamanho do modelo.

###### Modelos recomendados

Os seguintes modelos têm suporte oficial e foram testados com o Assistente do DWSIM. Os modelos que suportam aceleração por GPU rodam bem mais rápido quando há uma GPU NVIDIA ou AMD compatível disponível.



<a id="tab:ollama-models"></a>



| **Modelo** | **Tamanho** | **RAM mín.** | **VRAM mín.** | **Observações** |
|:---|:--:|:--:|:--:|:---|
| `qwen3.5:0.8b` | $\sim$<!-- -->500 MB | 2 GB | 1 GB (opcional) | Ultraleve; roda em qualquer hardware, inclusive notebooks antigos |
| `qwen3:1.7b` | $\sim$<!-- -->1.1 GB | 4 GB | 2 GB (opcional) | Qwen3 leve, com chamada de ferramentas nativa |
| `qwen3.5:2b` | $\sim$<!-- -->1.5 GB | 4 GB | 2 GB (opcional) | Leve e rápido na CPU |
| `ministral-3:3b` | $\sim$<!-- -->2 GB | 4 GB | 2 GB (opcional) | Mistral compacto, rápido |
| `qwen3.5:4b` | $\sim$<!-- -->2.3 GB | 8 GB | 4 GB (opcional) | **Padrão**: roda bem só com CPU; bom equilíbrio para a maioria dos usuários |
| `qwen3:4b` | $\sim$<!-- -->2.6 GB | 8 GB | 4 GB (opcional) | Chamada de ferramentas nativa, 4 bilhões de parâmetros |
| `mistral:7b` | $\sim$<!-- -->4 GB | 8 GB | 6 GB (opcional) | Modelo sólido de uso geral |
| `qwen3:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (opcional) | Qwen3 versátil, de boa qualidade |
| `qwen3.5:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (opcional) | Bom equilíbrio entre velocidade e qualidade |
| `llama3.1:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (opcional) | Llama 3.1 para uso geral |
| `qwen3:14b` | $\sim$<!-- -->9 GB | 16 GB | 10 GB (obrigatória) | Alta qualidade; requer uma GPU dedicada |
| `qwen3:32b` | $\sim$<!-- -->20 GB | 32 GB | 20 GB (obrigatória) | Excelente qualidade; requer uma GPU potente |

Tabela 1: Modelos do Ollama recomendados para o Assistente do DWSIM



**Nota:** os modelos marcados como "GPU opcional" podem rodar usando apenas a CPU e a RAM do sistema, mas respondem mais devagar. Os modelos marcados como "GPU obrigatória" ficam lentos demais para uso prático sem uma GPU compatível.

Se você não tiver certeza de qual modelo escolher, `qwen3.5:4b` é um bom ponto de partida para a maioria dos computadores. Os usuários com uma GPU NVIDIA dedicada e 8 GB ou mais de VRAM terão um desempenho bem melhor com `qwen3:8b` ou `qwen3.5:8b` .

###### Passo 3: configurar o Assistente do DWSIM

Depois que o Ollama estiver instalado e um modelo tiver sido baixado:

1.  Abra o DWSIM e inicie o Assistente de IA (pelo menu **Ferramentas** (*Tools*) ou pelo botão do assistente na barra de ferramentas).

2.  Abra o painel **Configurações** (*Settings*) dentro da janela do Assistente.

3.  Vá para a aba **Geral** (*General*).

4.  Em **Active Backend**, selecione **Local (Ollama)**.

5.  O seletor de modelos é preenchido automaticamente com todos os modelos que você instalou. Selecione o modelo que você baixou no passo 2.

6.  Clique em **Save Settings**.

O Assistente passa a usar a sua instalação local do Ollama para todas as solicitações de IA.

###### Alteração da porta do Ollama {#alteração-da-porta-do-ollama-.unnumbered}

Se você configurou o Ollama para rodar em uma porta diferente da padrão, 11434 (por exemplo, para evitar conflitos com outros programas), pode atualizar a porta na aba Ollama do painel Configurações. Informe o número da porta personalizada no campo **Ollama Port** e clique em **Save Settings**.

###### Gerenciamento de modelos dentro do DWSIM

A aba **Ollama** do painel Configurações inclui um gerenciador de modelos embutido que permite baixar, instalar e remover modelos sem sair do DWSIM. O gerenciador mostra todos os modelos suportados, com o tamanho do download, os requisitos de memória e se eles já estão instalados. Ele também detecta automaticamente a VRAM disponível na sua GPU e destaca os modelos compatíveis com o seu hardware. Para instalar um modelo, basta clicar no botão Instalar (*Install*) ao lado do nome dele; para remover um modelo e liberar espaço em disco, clique em Remover (*Remove*).

###### Solução de problemas

###### O Assistente mostra "Server not running" ou não consegue se conectar. {#o-assistente-mostra-server-not-running-ou-não-consegue-se-conectar.-.unnumbered}

Verifique se o Ollama está rodando abrindo um terminal e executando `ollama list` . Se o comando não for reconhecido, reinstale o Ollama. Se o comando funcionar, mas o DWSIM ainda não conseguir se conectar, verifique se algum firewall ou antivírus está bloqueando a porta 11434.

###### O modelo responde muito devagar. {#o-modelo-responde-muito-devagar.-.unnumbered}

Isso é normal quando o modelo roda apenas na CPU. Considere baixar um modelo menor, como `qwen3.5:0.8b` ou `qwen3.5:2b` , ou passar para um computador com uma GPU compatível.

###### O seletor de modelos não mostra nenhum modelo. {#o-seletor-de-modelos-não-mostra-nenhum-modelo.-.unnumbered}

Pelo menos um modelo precisa ser baixado com\
`ollama pull <model-name>`\
antes de aparecer no DWSIM. O gerenciador de modelos da aba de configurações do Ollama também pode ser usado para instalar modelos diretamente.

###### Recebo um erro dizendo que a chamada de ferramentas não é suportada. {#recebo-um-erro-dizendo-que-a-chamada-de-ferramentas-não-é-suportada.-.unnumbered}

Alguns poucos modelos do Ollama não suportam a chamada de ferramentas exigida pelo Assistente do DWSIM. Use um dos modelos listados na tabela acima, porque todos eles foram verificados quanto a esse recurso.

##### Configuração do LM Studio para IA local

O LM Studio é um aplicativo de desktop gratuito para executar LLMs locais com uma interface gráfica. Para usá-lo com o Assistente do DWSIM (*DWSIM Assistant*):

1.  Baixe e instale o LM Studio a partir de **https://lmstudio.ai**.

2.  Abra o LM Studio, baixe um modelo do catálogo embutido e carregue-o.

3.  Verifique se o servidor local está rodando (o LM Studio o inicia automaticamente na porta 1234).

4.  No Assistente do DWSIM, abra **Configurações → LM Studio** (*Settings → LM Studio*), verifique a porta, selecione o modelo carregado e clique em **Salvar** (*Save*).

5.  Defina o backend ativo como **LM Studio** na aba Geral.

A aba LM Studio inclui um gerenciador de modelos que pode listar os modelos disponíveis, baixar novos modelos e carregar/descarregar modelos diretamente dentro do DWSIM.

##### Configuração do llama.cpp (llama-server) para IA local {#configuração-do-llama.cpp-llama-server-para-ia-local}

O llama.cpp é um motor de inferência em C/C++ de alto desempenho que executa modelos no formato GGUF. O Assistente do DWSIM (*DWSIM Assistant*) oferece duas formas de usá-lo:

###### Opção A: servidor embutido (recomendada)

O Assistente pode baixar automaticamente o binário do llama-server e um modelo recomendado, e depois gerenciar o processo do servidor internamente:

1.  Abra **Configurações → llama.cpp** (*Settings → llama.cpp*).

2.  Na seção **Embedded Server**, clique em **Download llama-server** se o binário ainda não estiver presente. A versão correta para o seu sistema operacional (Windows, Linux ou macOS) e para a arquitetura da sua GPU é selecionada automaticamente.

3.  Clique em **Download Recommended Model** para obter um modelo GGUF compacto do Hugging Face.

4.  Selecione o modelo baixado e clique em **Iniciar Servidor** (*Start Server*).

5.  Defina o backend ativo como **llama.cpp** na aba Geral.

As configurações avançadas (camadas de GPU, tamanho do contexto, porta) podem ser ajustadas na seção expansível antes de iniciar o servidor.

###### Opção B: servidor externo

Se você já tem uma instância do llama-server ou do llamafile rodando externamente:

1.  Inicie o llama-server com a opção`--jinja` (necessária para a chamada de ferramentas).

2.  Em **Configurações → llama.cpp**, defina a porta (padrão 8080) e o diretório GGUF.

3.  Selecione o modelo ativo e clique em **Salvar** (*Save*).

A aba llama.cpp também inclui um catálogo de modelos GGUF para baixar modelos do Hugging Face diretamente no diretório de modelos configurado.

#### Interação com o fluxograma

O Assistente tem acesso direto, de leitura e escrita, à simulação ativa. Ele pode obter um resumo completo de todos os objetos do fluxograma, consultar propriedades de correntes e de operações unitárias individuais, modificar temperaturas, pressões, vazões molares e composições, adicionar componentes químicos a correntes de matéria e acionar o solver do DWSIM, tudo como parte de uma conversa em linguagem natural. Os resultados e as alterações aparecem imediatamente no fluxograma aberto. Quando o usuário faz uma pergunta sobre o desempenho do processo (como conversões, rendimentos, purezas ou balanços de energia), o Assistente consulta diretamente os dados do fluxograma em vez de depender de conhecimento geral, para que as respostas sempre se baseiem no estado atual da simulação.

#### Geração de relatórios

O Assistente pode exportar relatórios profissionais de processo nos formatos texto simples (TXT), PDF e Microsoft Word (DOCX). Os relatórios incluem um inventário completo de todas as correntes de matéria (temperatura, pressão, vazões molares e mássicas, composições, entalpia, entropia e fração de vapor), todos os parâmetros e dados de dimensionamento das operações unitárias, indicadores de desempenho do processo, estimativas de consumo de energia, sugestões de otimização e uma seção de estimativa de custos que cobre o investimento de capital (CAPEX), o custo operacional (OPEX) e o custo anual total (TAC). Uma captura de tela em PNG do diagrama de fluxo do processo (PFD) também pode ser exportada diretamente.

#### Integração com dados da planta

Opcionalmente, o Assistente se integra ao OSIsoft/AVEVA PI Data Archive e a servidores OPC UA, para que os usuários possam consultar dados da planta em tempo real e históricos como parte do fluxo de trabalho da simulação. A integração com o PI permite busca de tags, leituras instantâneas em tempo real, séries temporais arquivadas e interpoladas e resumos estatísticos (média, mínimo, máximo, desvio padrão). A integração com o OPC UA permite navegar pelos nós, ler valores em tempo real, obter dados históricos e buscar nós de forma recursiva. Essas integrações só são ativadas quando o usuário menciona explicitamente PI ou OPC UA na solicitação; elas não interferem nas consultas normais à simulação.

#### Configuração e ajustes

Todas as configurações ficam acessíveis no painel de configurações embutido, que é organizado em dez abas:

- **Geral** (*General*): backend ativo, idioma e seleção do modelo.

- **Ollama**: porta, modelo e gerenciador de modelos embutido (baixar / instalar / remover).

- **LM Studio**: porta, modelo ativo e gerenciador de modelos (baixar, carregar/descarregar).

- **llama.cpp**: servidor embutido (download automático do binário e do modelo recomendado), porta, modelo ativo, diretório GGUF e catálogo de modelos para download do Hugging Face.

- **Cloud APIs**: chaves de API da OpenAI, do Anthropic Claude, do Google Gemini, do AWS Bedrock e de endpoints personalizados.

- **License**: credenciais de DWSIM Premium Supporter para desbloquear o Azure GPT e o modo de projeto de fluxogramas (Flowsheet Design Mode).

- **PI SDK**: nome do host do servidor PI Data Archive e credenciais do Windows.

- **OPC UA**: URL do servidor OPC UA, credenciais e política de segurança.

- **Certificates**: pacote de CAs (CA bundle) e certificados de cliente para ambientes corporativos com CAs internas.

- **Avançado** (*Advanced*): estimativa de tokens, formatação de relatórios, compartilhamento de dados, execução de scripts, compactação de prompts e Local-Only Mode (firewall de privacidade).

O backend ativo e o modelo podem ser alterados a qualquer momento. A interface está disponível em doze idiomas: inglês, português (pt-BR), espanhol, chinês, francês, alemão, russo, árabe, hindi, japonês, coreano e italiano.

#### Extensões de ferramentas MCP

Os usuários avançados podem ampliar os recursos do Assistente conectando ferramentas externas pelo Model Context Protocol (MCP), o mesmo padrão aberto usado pelo Claude Desktop. Se editarem o arquivo de configuração mcp_servers.json, os usuários podem conectar o Assistente a qualquer servidor compatível com MCP (como conectores de banco de dados, ferramentas de busca na web, acesso ao sistema de arquivos ou ferramentas internas personalizadas), e essas ferramentas ficam disponíveis automaticamente para o LLM durante a conversa.

#### Backend AWS Bedrock

O AWS Bedrock é suportado como backend com streaming completo pela Converse API. Isso permite que o Assistente use qualquer modelo disponível no Bedrock, incluindo Claude (Anthropic), Nova (Amazon), Llama (Meta) e Mistral, sem rodar infraestrutura local. A autenticação usa as credenciais padrão da AWS: um Access Key ID e uma Secret Access Key informados na aba Cloud APIs, ou a cadeia de credenciais padrão (funções IAM no EC2, funções de tarefa do ECS ou variáveis de ambiente). A região padrão da AWS é**us-east-1**, mas ela pode ser alterada nas configurações. O Bedrock é uma boa escolha para equipes corporativas que já têm uma conta da AWS e querem evitar o gerenciamento de chaves de API de provedores individuais.

#### Backend Google Gemini

O Assistente suporta os modelos Google Gemini pelo endpoint compatível com a OpenAI. Há três níveis de modelo disponíveis:**gemini-3-pro** (o mais inteligente, melhor para raciocínio complexo),**gemini-3-flash** (rápido e eficiente, padrão) e**gemini-3-flash-lite** (o mais rápido e de menor custo). Para usar o Gemini, informe uma chave de API do Google AI na aba Cloud APIs e selecione o modelo desejado.

#### Base de conhecimento (RAG)

O Assistente inclui um sistema embutido de geração aumentada por recuperação (Retrieval-Augmented Generation, RAG) que busca em uma base de conhecimento local antes de responder a perguntas que exigem dados específicos do domínio. Os documentos ficam no diretório`knowledge/`, ao lado do executável do servidor (ou na árvore do código-fonte, quando o servidor é executado a partir do código-fonte). A base de conhecimento vem com material de referência pronto sobre propriedades físicas e químicas de componentes, regras de dimensionamento de equipamentos, correlações termodinâmicas, limites de segurança e trechos de scripts em IronPython.

Quando o usuário faz uma pergunta factual sobre dados de processo, o Assistente chama automaticamente a ferramenta`dwsim_search_knowledge`, que faz uma busca ranqueada por BM25 em todos os arquivos`.md` e`.txt` do diretório de conhecimento e retorna os trechos mais relevantes. Assim, as respostas se baseiam em dados de referência selecionados, em vez de depender apenas dos dados de treinamento do LLM. Os usuários podem ampliar a base de conhecimento adicionando seus próprios arquivos Markdown ou de texto simples à pasta`knowledge/`; o Assistente os indexa automaticamente na inicialização.

#### Anexos de arquivos

A interface de chat aceita anexos de arquivos. Os usuários podem anexar imagens, documentos ou outros arquivos às suas mensagens clicando no botão de anexo na área de entrada da mensagem. Os arquivos anexados aparecem como chips com o nome e o tamanho do arquivo, e o conteúdo deles é incluído na solicitação ao LLM para que o Assistente possa fazer referência a eles na resposta. O recurso de estimativa de tokens (veja Configurações avançadas) considera o tamanho dos anexos ao calcular o custo total da solicitação.

#### Gerenciamento de certificados SSL / TLS {#gerenciamento-de-certificados-ssl-tls}

Para organizações que usam proxies corporativos, autoridades certificadoras internas ou autenticação TLS mútua (mTLS), o Assistente oferece uma aba dedicada,**Certificates**, no painel de configurações. Há três campos disponíveis:

- **CA Bundle** (`.pem` /`.crt`): caminho de um arquivo PEM com os certificados de CA confiáveis. É necessário quando a rede usa um proxy corporativo ou uma CA interna.

- **Client Certificate** (`.pem` /`.crt`): caminho de um arquivo PEM com o certificado do cliente. É exigido por servidores que impõem TLS mútuo.

- **Client Private Key** (`.pem` /`.key`): caminho da chave privada do certificado do cliente. Pode ser omitido se a chave estiver incorporada ao arquivo do certificado do cliente.

Cada campo tem um botão**Procurar** (*Browse*) que abre uma caixa de diálogo nativa de seleção de arquivos. Depois que você salva, todas as conexões com servidores MCP (transportes SSE e HTTP) e as chamadas de API de saída são reconfiguradas automaticamente com os novos certificados. As variáveis de ambiente`SSL_CERT_FILE`,`REQUESTS_CA_BUNDLE` e`NODE_EXTRA_CA_CERTS` também são definidas, por isso qualquer processo filho herda a configuração de certificados. Um botão**Test Certificates** verifica se os arquivos configurados podem ser carregados corretamente.

#### Modo de projeto de fluxogramas

O modo de projeto de fluxogramas (Flowsheet Design Mode) é um modo de operação especial em que o Assistente pode criar, modificar e otimizar fluxogramas de processo completos do zero, a partir de instruções em linguagem natural. Ele é ativado automaticamente quando o usuário pede ao Assistente para projetar, criar, montar ou otimizar um novo fluxograma, desde que haja uma licença válida de DWSIM Premium Supporter ativa. Nesse modo, o Assistente tem acesso a ferramentas adicionais:`dwsim_build_flowsheet` (para adicionar e conectar operações unitárias),`dwsim_clear_flowsheet` (para reiniciar a simulação),`dwsim_add_section` (para organizar o PFD em seções lógicas da planta) e`dwsim_solve_and_score` (para resolver o fluxograma e avaliar o seu desempenho econômico com estimativas de CAPEX e OPEX baseadas em correlações de custo CEPCI). O Assistente trabalha de forma iterativa: monta e ajusta o fluxograma em etapas, resolve-o depois de cada alteração e ajusta os parâmetros para atingir as metas de projeto especificadas.

#### Configurações avançadas

A aba**Avançado** (*Advanced*) do painel de configurações oferece um controle detalhado do comportamento do Assistente por meio de seis chaves:

- **Confirm before sending**: quando esta opção está habilitada, uma caixa de diálogo com a contagem estimada de tokens e o detalhamento do custo aparece antes de cada mensagem ser enviada ao LLM, para que o usuário possa revisar ou cancelar a solicitação.

- **Normalise AI response formatting**: remove as tags`<think>` (produzidas pelo raciocínio em cadeia de alguns modelos) e padroniza os marcadores e os títulos nos relatórios exportados. Habilitada por padrão.

- **Share anonymized conversation data**: chave opcional (opt-in) que envia logs anonimizados das conversas para a instância Supabase da equipe de desenvolvimento, para ajudar a melhorar o Assistente. Desabilitada por padrão.

- **Enable IronPython script execution**: permite que o Assistente execute scripts IronPython arbitrários dentro do DWSIM pela ferramenta`generic_script`. Desabilitada por padrão, por segurança. Só deve ser habilitada quando o usuário confia nos prompts enviados.

- **Compact prompts**: reduz as descrições das ferramentas, trunca os resultados de ferramentas muito grandes e resume os turnos mais antigos da conversa, para que as solicitações fiquem dentro dos limites de tokens por chamada. Habilitada por padrão. Se esta chave for desabilitada, o contexto completo é enviado sem compressão, e ele pode exceder a janela de contexto do modelo em conversas longas.

- **Local-Only Mode (privacy firewall)**: quando esta opção está habilitada, toda comunicação de saída com a internet é bloqueada na camada do aplicativo. Só os backends locais (Ollama, LM Studio, llama.cpp) são permitidos. A telemetria do Supabase é suprimida, a verificação de licença é pulada e as chamadas de API na nuvem são rejeitadas. Um selo de escudo aparece na barra da sessão para indicar que o modo está ativo. Esta é a garantia de privacidade mais forte que o Assistente oferece: os dados nunca saem da máquina do usuário. É ideal para ambientes isolados da rede, processos sensíveis ou usuários que querem controle total sobre o fluxo de dados. Desabilitada por padrão.

#### Histórico do chat e registro em log

O Assistente registra todas as conversas localmente, em formato JSONL, no diretório`logs/`. Dois arquivos são mantidos:`conversations.jsonl` (registra cada mensagem do usuário, cada resposta do assistente e cada par de chamada/resultado de ferramenta) e`feedback.jsonl` (registra as avaliações que o usuário envia sobre respostas individuais). O registro local está sempre ativo e funciona totalmente offline. Quando a chave de compartilhamento de dados da aba Avançado está habilitada, os logs também são sincronizados com um banco de dados Supabase na nuvem; isso é opcional (opt-in) e desabilitado por padrão.

