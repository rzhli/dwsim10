# Análise de Correntes de Celulose

**Utilitários \> Análise de Correntes de Celulose** (*Utilities \> Pulp Stream Analysis*) lista as correntes do fluxograma que usam o pacote Licores Kraft (*Kraft Liquors*) e mostra, para cada uma:

- a **umidade**, a **consistência** (sólidos de madeira e de polpa) e os **sólidos de cal**;

- os **sólidos secos** do licor e a sua massa específica;

- o **álcali** em g/L como $\ce{Na2O}$: TTA (NaOH + $\ce{Na2S}$ + $\ce{Na2CO3}$), AA (NaOH + $\ce{Na2S}$), EA (NaOH + $\ce{Na2S}$/2) e cada sal;

- a **sulfidez** sobre AA e sobre TTA, a **causticidade** NaOH/(NaOH + $\ce{Na2CO3}$) e a **redução** $\ce{Na2S}$/($\ce{Na2S}$ + $\ce{Na2SO4}$);

- os orgânicos e o **poder calorífico superior** dos sólidos secos;

- o ponto de ebulição e a elevação do ponto de ebulição na pressão da corrente;

- a composição dos sólidos de madeira ou de polpa e o **número kappa** a partir da sua lignina (0.15 % de lignina por unidade kappa).

A mesma janela grava cinco tipos de corrente a partir das grandezas da fábrica: cavacos de madeira, suspensão de polpa, licor branco, licor verde e licor preto. Os valores predefinidos vêm de dados publicados (cavacos de eucalipto e de pinus, polpa marrom, licor branco e verde de Sanchez \[20\], licores pretos fraco e forte de Persson e Energiforsk \[22\]), e a janela pede ao usuário que os substitua pelos dados da fábrica. O pacote também grava essas grandezas na corrente como propriedades chamadas *Pulp: ...*, que os ajustes, as especificações e a planilha podem ler.

