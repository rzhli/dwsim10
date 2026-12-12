# Integração TEA/LCA

#### Visão geral

A extensão **Integração TEA/LCA** (*TEA/LCA Integration*) fornece uma interface de configurações unificada e a execução automática após o cálculo para as extensões TEA e LCA. Quando ela está habilitada, as análises TEA e/ou LCA são executadas automaticamente após cada cálculo do fluxograma, o que mantém todos os resultados atualizados sem intervenção manual.

A integração pode ser acessada pelo menu **Editar** (*Edit*) da janela do fluxograma, em **Integração TEA/LCA $\rightarrow$ Configurações da Integração TEA/LCA** (*TEA/LCA Integration*, *TEA/LCA Integration Settings*).

#### Configurações

A caixa de diálogo de configurações é dividida em quatro seções:

- **Execução Automática Após o Cálculo do Fluxograma** (*Auto-Run After Flowsheet Solve*): caixas de seleção individuais para habilitar ou desabilitar a execução automática da TEA e da LCA depois que cada cálculo do fluxograma termina.

- **Parâmetros Comuns** (*Common Parameters*): configurações compartilhadas entre a TEA e a LCA: seleção da corrente de produto, horas de operação por ano e alíquota do imposto sobre carbono.

- **Parâmetros de TEA** (*TEA Parameters*): taxa de desconto, vida útil da planta, alíquota de imposto, período de construção, fração de capital de giro, anos de depreciação, valor residual, preço de venda do produto e produção anual (kg/ano).

- **Parâmetros de LCA** (*LCA Parameters*): quantidade da unidade funcional, fronteira do sistema, método de alocação, região da matriz elétrica e opções de inclusão das emissões (a montante, diretas, de utilidades).

Todas as configurações são salvas com o arquivo do fluxograma e restauradas automaticamente quando o fluxograma é aberto novamente.

#### ExtraProperties para otimização e sensibilidade {#sec:tealca_extraprops}

Quando a execução automática está habilitada, cada cálculo do fluxograma atualiza automaticamente todos os indicadores-chave de desempenho (KPIs) da TEA e da LCA em `ExtraProperties` do fluxograma. Isso os torna disponíveis como funções objetivo ou restrições nas ferramentas internas de otimização e de análise de sensibilidade do DWSIM.

###### KPIs da TEA gravados em ExtraProperties

As chaves a seguir são atualizadas após cada cálculo quando a execução automática da TEA está habilitada (ver §[API programática](18-analise-tecnoeconomica-tea.md#sec:tea_api) para a lista completa):







| **Chave**                        | **Uso típico**                         |
|:---------------------------------|:---------------------------------------|
| `TEA_NPV_USD`                    | Função objetivo (maximizar)            |
| `TEA_IRR`                        | Função objetivo (maximizar)            |
| `TEA_PaybackPeriod_Years`        | Restrição (minimizar)                  |
| `TEA_ROI`                        | Função objetivo (maximizar)            |
| `TEA_ProductionCost_PerKg`       | Função objetivo (minimizar)            |
| `TEA_TotalCapitalInvestment_USD` | Restrição (limite de orçamento)        |
| `TEA_AnnualOperatingCosts_USD`   | Restrição ou variável de sensibilidade |
| `TEA_AnnualRevenue_USD`          | Variável de sensibilidade              |



###### KPIs da LCA gravados em ExtraProperties

As chaves a seguir são atualizadas após cada cálculo quando a execução automática da LCA está habilitada (ver §[API programática](19-avaliacao-do-ciclo-de-vida-lca.md#sec:lca_api) para a lista completa):







| **Chave**        | **Uso típico**                           |
|:-----------------|:-----------------------------------------|
| `LCA_GWP_PerFU`  | Função objetivo (minimizar) ou restrição |
| `LCA_GWP_Annual` | Restrição (limite de emissões)           |
| `LCA_AP_PerFU`   | Otimização multiobjetivo                 |
| `LCA_EP_PerFU`   | Otimização multiobjetivo                 |
| `LCA_ADP_PerFU`  | Métrica de eficiência energética         |



###### Uso na otimização do DWSIM

Nas ferramentas Análise de Sensibilidade (*Sensitivity Analysis*) ou Otimização (*Optimization*) do DWSIM, essas chaves de `ExtraProperties` podem ser referenciadas como variáveis objetivo. Por exemplo, para minimizar o custo de produção variando a temperatura de um reator:

1.  Habilite a execução automática da TEA em Configurações da Integração TEA/LCA (*Integration Settings*).

2.  Na ferramenta de otimização do DWSIM, defina o objetivo como minimizar `TEA_ProductionCost_PerKg`.

3.  Adicione as variáveis de decisão (por exemplo, temperatura e pressão do reator).

4.  Cada iteração da otimização calcula o fluxograma, o que dispara a execução automática da TEA e atualiza os KPIs antes que o otimizador os leia.

Os estudos multiobjetivo podem combinar KPIs da TEA e da LCA, minimizando ao mesmo tempo `TEA_ProductionCost_PerKg` e `LCA_GWP_PerFU` para encontrar projetos ótimos de Pareto.

#### Interoperação TEA–LCA {#sec:tea_lca_interop}

Quando as duas extensões estão ativas, elas interoperam automaticamente:

- A extensão TEA lê os valores de GWP dos resultados da LCA para calcular uma linha “Carbon Tax” (imposto sobre carbono) no detalhamento do OPEX, usando o preço do carbono definido pelo usuário (\$/t CO$_2$-eq).

- O índice de ecoeficiência no resumo dos resultados da TEA combina o custo de produção da TEA com o potencial de aquecimento global da LCA (ver §[Índice de ecoeficiência](18-analise-tecnoeconomica-tea.md#sec:tea_ecoeff)).

As duas extensões funcionam de forma independente; os recursos de interoperação só ficam disponíveis quando as duas tiverem sido executadas.

