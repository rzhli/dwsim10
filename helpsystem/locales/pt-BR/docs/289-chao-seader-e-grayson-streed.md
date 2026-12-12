# Chao-Seader e Grayson-Streed

Estes dois modelos são correlações semiempíricas, e não equações de estado, e ambos são explícitos na temperatura: do lado do líquido não há raiz cúbica a acompanhar nem iteração a desfazer, o que torna suas derivadas as mais diretas deste apêndice. O coeficiente de fugacidade do líquido é o produto de um termo de componente puro e de um coeficiente de atividade de solução regular,



<a id="eq:d-cs-phi"></a>

\[
\varphi_{i}^{L}=\nu_{i}\,\gamma_{i},\qquad\log_{10}\nu_{i}=\log_{10}\nu_{i}^{(0)}+\omega_{i}^{\mathrm{CS}}\log_{10}\nu_{i}^{(1)}\tag{1}
\]


em que $\log_{10}\nu_{i}^{(0)}$ é um polinômio na temperatura reduzida $T_{r,i}$ com termos finais dependentes da pressão, $\log_{10}\nu_{i}^{(1)}$ é um segundo polinômio apenas em $T_{r,i}$ , e $\omega_{i}^{\mathrm{CS}}$ é o fator acêntrico de Chao-Seader. Essa última grandeza é tabelada separadamente do fator acêntrico comum, e as duas não podem ser trocadas: se uma for usada no lugar da outra, os próprios coeficientes de fugacidade não se alteram, mas a derivada do líquido passa a ter um erro sistemático de dezenas por cento, que é exatamente o tipo de defeito que uma verificação contra diferenças finitas existe para detectar. Derivando termo a termo e convertendo do logaritmo decimal,



<a id="eq:d-cs-dnudt"></a>

\[
\frac{\partial\ln\nu_{i}}{\partial T}=\frac{\ln10}{T_{c,i}}\left(\frac{d\log_{10}\nu_{i}^{(0)}}{dT_{r,i}}+\omega_{i}^{\mathrm{CS}}\frac{d\log_{10}\nu_{i}^{(1)}}{dT_{r,i}}\right)\tag{2}
\]


O coeficiente de atividade é a expressão de solução regular $\ln\gamma_{i}=V_{i}\left(\delta_{i}-\bar{\delta}\right)^{2}/(RT)$ , com $\bar{\delta}=\sum_{j}x_{j}V_{j}\delta_{j}\big/\sum_{j}x_{j}V_{j}$ . Os volumes molares e os parâmetros de solubilidade são tomados como constantes, de modo que toda a dependência com a temperatura está em $1/T$ e



<a id="eq:d-cs-dgammadt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{\ln\gamma_{i}}{T}\tag{3}
\]


A fase vapor das duas correlações é Redlich-Kwong, e duas propriedades dessa equação fazem a maior parte do trabalho. Primeiro, $a_{i}\propto T^{-1/2}$ enquanto $b_{i}$ é constante, de modo que o $a_{m}$ da mistura herda a mesma potência e



<a id="eq:d-cs-dabdt"></a>

\[
\frac{\partial A}{\partial T}=-\frac{5A}{2T},\qquad\frac{\partial B}{\partial T}=-\frac{B}{T}\tag{4}
\]


Segundo, a razão $a_{i}/a_{m}$ que aparece sob a raiz quadrada da expressão da fugacidade não depende da temperatura, porque o fator $T^{-1/2}$ se cancela exatamente entre numerador e denominador. Escrevendo o termo da fugacidade que a contém como $t_{i}=(A/B)\left(b_{i}/b_{m}-2\sqrt{a_{i}/a_{m}}\right)$ , o colchete é pura composição e apenas $A/B$ varia, o que dá $\partial t_{i}/\partial T=-3t_{i}/(2T)$ em um único passo. A derivada do fator de compressibilidade segue da diferenciação implícita da cúbica exatamente como nas seções anteriores, tomada na mesma raiz que a rotina de fugacidade selecionou.

Apenas as derivadas em relação à temperatura são fornecidas para esses dois pacotes; a derivada em relação à composição recorre a diferenças finitas.

