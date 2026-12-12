# Componentes

O óleo é escrito como os cinco triglicerídeos simples do banco de dados do ChemSep (tripalmitina, triestearina, trioleína, trilinoleína e trilinolenina, a última grafada *Trilenollenin*) e os cinco ácidos graxos livres correspondentes. O solvente é o n-hexano. Os componentes que os bancos de dados não têm estão na pasta de componentes adicionais, com a etiqueta *Soybean*:







| Componente | Fórmula | Fonte principal |
|:---|:---|:---|
| Proteína de soja | por 100 g, 16 % de N | Domalski \[1\]; Choi e Okos \[2\] |
| Açúcares solúveis de soja | $\ce{C12H22O11}$ | unidades de sacarose; Choi e Okos \[2\] |
| Fibra de soja | $\ce{C6H10O5}$ | unidades de celulose; Choi e Okos \[2\] |
| Cinzas de soja | $\ce{K2O}$ | minerais agrupados; Choi e Okos \[2\] |
| Esqualeno | $\ce{C30H50}$ | pressão de vapor de Zafar e Chickos \[3\] |
| alfa-Tocoferol, gama-Tocoferol | $\ce{C29H50O2}$, $\ce{C28H48O2}$ | pontos de ebulição de Damaceno et al. \[4\] |
| beta-Sitosterol | $\ce{C29H50O}$ | pressão de vapor por analogia (a verificar) |
| Ácidos linoleico e linolênico (Wilson-Chickos) | $\ce{C18H32O2}$, $\ce{C18H30O2}$ | pressão de vapor de Wilson e Chickos \[5\] |
| Fosfatídeos de soja | mistura de PC, PE, PI e PA | lecitina de soja, AOCS \[6\] |
| Sabões sódicos de soja | linoleato de sódio |  |
| Soda cáustica, ácido fosfórico, fosfato de sódio | $\ce{NaOH}$, $\ce{H3PO4}$, $\ce{Na3PO4}$ | NBS 1982 \[7\] |
| Terra clarificante | $\ce{Al2Si4O10(OH)2}$ | bentonita ativada com ácido |



- **Sólidos do farelo:** a proteína, os açúcares solúveis, a fibra e as cinzas usam os polinômios de capacidade calorífica e de massa específica de Choi e Okos \[2\]. Eles são sempre sólidos e não reagem na planta.

- **Ácidos graxos:** os ácidos linoleico e linolênico do ChemSep dão 2.40 e 2.26 vezes a pressão de vapor de Wilson e Chickos \[5\] a 250 °C, o que importa no desodorizador. As duas cópias Wilson-Chickos trazem a curva corrigida, e todas as outras propriedades são as do ChemSep. Se um fluxograma tiver as duas cópias, o compositor de correntes e os blocos usam a corrigida.

- **Fosfatídeos:** um ppm de fósforo corresponde a 25.13 ppm de fosfatídeos de soja, contra o fator de cerca de 25 da AOCS \[6\]. Eles são um lipídio não volátil.

- **Reagentes de refino:** o sabão, a soda cáustica, o ácido, o fosfato e a terra clarificante são sempre sólidos, de modo que o flash os mantém fora do equilíbrio de fases. O banco de dados de eletrólitos já tem *Sodium Hydroxide* e *Trisodium Phosphate*, por isso estes arquivos têm outros nomes.

- O **glicerol** vem do ChemSep. O neutralizador e o branqueador precisam dele quando saponificam ou hidrolisam óleo.

