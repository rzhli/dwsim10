# Modelo e dados

O modelo é o COSMO-SAC \[1\] com a parametrização GMHB1808 do Laboratório Virtual de Predição de Propriedades da UFRGS (LVPP) \[2\]. A superfície de cada molécula é dividida em segmentos. Dois segmentos em contato têm uma energia que cresce com a diferença entre as suas densidades de carga $\sigma_{m}$ e $\sigma_{n}$,



\[
\Delta W_{mn}=\frac{f_{pol}\,\alpha}{2}\left(\sigma_{m}+\sigma_{n}\right)^{2}+c_{HB}\,\max\left(0,\sigma_{acc}-\sigma_{HB}\right)\min\left(0,\sigma_{don}+\sigma_{HB}\right)
\]


onde o segundo termo é somado quando um segmento pertence a um doador de ligação de hidrogênio e o outro a um aceptor. Os doadores são os átomos de hidrogênio ligados a oxigênio, com uma classe para a água e outra para os demais componentes. Os aceptores são átomos de oxigênio, nitrogênio e flúor, em quatro classes: água, átomos ligados a hidrogênio, átomos ligados a um único átomo (como em cetonas e nitrilas) e átomos ligados a dois ou mais átomos (como em éteres, ésteres e aminas terciárias). Cada par de classes tem a sua própria constante $c_{HB}$. O coeficiente de atividade de um componente é a soma, sobre os seus segmentos, da diferença entre os coeficientes de atividade dos segmentos na mistura e no componente puro, mais um termo de Flory-Huggins construído sobre os volumes moleculares.

Os perfis sigma são os do banco de dados de perfis sigma do LVPP, versão 20.06, calculados com o GAMESS no nível HF/TZVP \[2\]. O banco de dados é distribuído sob a licença MIT e contém 1,755 moléculas, entre elas os solventes comuns, a água, gases leves, o ibuprofeno e o paracetamol.

A fase vapor, as entalpias e as demais propriedades são calculadas como nos outros pacotes de coeficiente de atividade. A entalpia de excesso vem da derivada dos coeficientes de atividade em relação à temperatura.

