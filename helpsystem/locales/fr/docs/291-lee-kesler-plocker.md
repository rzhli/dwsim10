# Lee-Kesler-Plocker

Le paquet Lee-Kesler-Plocker est un modèle d’états correspondants : le mélange est représenté par un fluide simple et un fluide de référence, chacun obéissant à une équation de Benedict-Webb-Rubin, et ses propriétés sont interpolées avec le facteur acentrique du mélange. Ses dérivées sont les plus complexes de tous les paquets, c’est pourquoi chaque ingrédient est écrit ci-dessous.

#### Règles pseudo-critiques du mélange

Avec les grandeurs de paire



<a id="eq:d-lkp-pair"></a>

\[
v_{cjk}=\tfrac{1}{8}\!\left(V_{c,j}^{1/3}+V_{c,k}^{1/3}\right)^{3},\qquad t_{cjk}=\sqrt{T_{c,j}T_{c,k}}\;k_{jk}\tag{1}
\]


les propriétés critiques du mélange sont



<a id="eq:d-lkp-mix"></a>

\[
\begin{aligned}w_{m} & =\sum_{i}x_{i}w_{i},\qquad V_{cm}=\sum_{j}\sum_{k}x_{j}x_{k}v_{cjk},\qquad T_{cm}=V_{cm}^{-1/4}\sum_{j}\sum_{k}x_{j}x_{k}\,v_{cjk}^{1/4}\,t_{cjk}\\
P_{cm} & =(0.2905-0.085\,w_{m})\frac{RT_{cm}}{V_{cm}},\qquad z_{cm}=\frac{P_{cm}V_{cm}}{RT_{cm}}
\end{aligned}\tag{2}
\]


L’hydrogène entre dans ces règles avec les constantes effectives (corrigées des effets quantiques) de Gunn, Chueh et Prausnitz, évaluées à la température du calcul avec la masse molaire $M$ (g/mol) :



<a id="eq:d-lkp-h2"></a>

\[
T_{c}=\frac{43.6}{1+21.8/(MT)}\ \mathrm{K},\qquad P_{c}=\frac{20.5}{1+44.2/(MT)}\ \mathrm{atm},\qquad V_{c}=\frac{51.5}{1-9.91/(MT)}\ \mathrm{cm^{3}/mol},\qquad w=0\tag{3}
\]


Les $k_{jk}$ de l’hydrogène du tableau vont avec ces constantes. Une paire d’hydrogène absente du tableau prend



<a id="eq:d-lkp-h2kij"></a>

\[
k_{\mathrm{H_{2}},k}=0.2036+0.002246\,T_{c,k}+0.8364\,w_{k}+1.2111\,V_{c,k}^{1/3}\tag{4}
\]


avec $T_{c,k}$ en K et $V_{c,k}$ en m3/kmol, ajusté sur les onze paires d’hydrogène du tableau et sur les solubilités de l’hydrogène dans le n-dodécane, le benzène, le toluène, le cyclohexane et le méthylcyclohexane. Les valeurs du tableau et celles définies par l’utilisateur sont conservées. Comme les constantes de l’hydrogène dépendent de la température, les dérivées des coefficients de fugacité par rapport à la température sont prises par différences finies lorsque de l’hydrogène est présent.

Les autres paires absentes du tableau reçoivent une estimation lorsqu’un composé est un hydrocarbure (éléments C et H seulement, ou une coupe pétrolière) et l’autre un hydrocarbure plus léger, l’azote ou le monoxyde de carbone, à condition que $T_{c2}/T_{c1}\geq1.3$ (le composé 2 étant le plus lourd) :



<a id="eq:d-lkp-hckij"></a>

\[
k_{12}=1+0.2802\,\ln\frac{T_{c2}}{T_{c1}}\,\ln\frac{V_{c2}}{V_{c1}}-0.0561\,\ln\frac{T_{c2}}{T_{c1}}\tag{5}
\]


Le dioxyde de carbone avec un hydrocarbure de $T_{c}\geq304.21$ K prend



<a id="eq:d-lkp-co2kij"></a>

\[
k_{\mathrm{CO_{2}},k}=0.9276+0.10719\,X+0.04505\,X^{2},\qquad X=\ln\frac{T_{c,k}}{304.21}\,\ln\frac{V_{c,k}}{0.094}\tag{6}
\]


avec $V_{c,k}$ en m3/kmol, et le sulfure d’hydrogène prend la valeur du dioxyde de carbone moins 0.027. L’équation [5](#eq:d-lkp-hckij) ajuste les 87 paires d’hydrocarbures du tableau avec un écart quadratique moyen de 0.011, et la ligne de l’azote à moins de 0.02 ; les deux corrélations ont été ajustées sur le tableau et sur des paramètres régressés à partir d’environ 800 points de solubilité du méthane, de l’éthane, de l’azote, du monoxyde de carbone, du dioxyde de carbone et du sulfure d’hydrogène dans des alcanes lourds, des aromatiques et des naphtènes. Toutes les autres paires prennent 1. Les valeurs du tableau et celles définies par l’utilisateur ne sont jamais remplacées, et l’éditeur de paramètres affiche les estimations.

#### Compressibilité et coefficient de fugacité

Chaque fluide (simple $s$ et de référence $h$ , avec son propre jeu de constantes) donne un facteur de compressibilité à partir du volume réduit $V_{r}=P_{c}V/(RT_{c})$ , et le mélange interpole avec $w_{h}=0.3978$ :



<a id="eq:d-lkp-bwr"></a>

\[
\begin{aligned}z=\frac{P_{r}V_{r}}{T_{r}} & =1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\!\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)e^{-\gamma/V_{r}^{2}}\\
z_{m} & =z^{(s)}+\frac{w_{m}}{w_{h}}\!\left(z^{(h)}-z^{(s)}\right)
\end{aligned}\tag{7}
\]


avec $B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}$ , $C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}$ , $D=d_{1}+d_{2}/T_{r}$ (les deux jeux de constantes des fluides sont le tableau standard de Lee-Kesler). Le coefficient de fugacité d’un composé est construit à partir des dérivées des règles de mélange par rapport à la composition,



<a id="eq:d-lkp-lnphi"></a>

\[
\ln\varphi_{i}=\ln\varphi_{m}-\frac{\hat{H}}{T}\,S_{i}^{a}+\frac{z_{m}-1}{P_{cm}}\,S_{i}^{b}-\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)S_{i}^{c}\tag{8}
\]


où $\ln\varphi_{m}$ est le coefficient de fugacité du mélange (états correspondants), $\hat{H}=H_{m}^{\mathrm{dep}}M_{m}/(RT_{cm})$ l’écart d’enthalpie réduit, $\partial\ln\varphi_{m}/\partial w_{m}=(\ln\varphi^{(h)}-\ln\varphi^{(s)})/w_{h}$ , et



<a id="eq:d-lkp-S"></a>

\[
S_{i}^{a}=\sum_{j\neq i}x_{j}\,T_{cm}^{(ij)},\qquad S_{i}^{b}=\sum_{j\neq i}x_{j}\,P_{cm}^{(ij)},\qquad S_{i}^{c}=\sum_{j\neq i}x_{j}(w_{j}-w_{i})\tag{9}
\]


Les dérivées des règles de mélange par paire sont



<a id="eq:d-lkp-pairderiv"></a>

\[
\begin{aligned}V_{cm}^{(ij)} & =2\sum_{l}x_{l}(v_{clj}-v_{cli}),\qquad Z_{cm}^{(ij)}=-0.085\,(w_{j}-w_{i})\\
T_{cm}^{(ij)} & =V_{cm}^{-1/4}\!\left[2\sum_{l}x_{l}\!\left(v_{clj}^{1/4}t_{clj}-v_{cli}^{1/4}t_{cli}\right)-\tfrac{1}{4}V_{cm}^{-3/4}V_{cm}^{(ij)}T_{cm}\right]\\
P_{cm}^{(ij)} & =P_{cm}\!\left(\frac{Z_{cm}^{(ij)}}{z_{cm}}+\frac{T_{cm}^{(ij)}}{T_{cm}}-\frac{V_{cm}^{(ij)}}{V_{cm}}\right)
\end{aligned}\tag{10}
\]


#### Dérivée par rapport à la température

Comme $T_{r}=T/T_{cm}$ et que $P_{r}=P/P_{cm}$ est constant en $T$ , chaque fluide demande les dérivées de Benedict-Webb-Rubin à $P_{r}$ fixé. En écrivant le résidu $\mathcal{R}=P_{r}V_{r}/T_{r}-1-B/V_{r}-C/V_{r}^{2}-D/V_{r}^{5}-\phi_{4}=0$ avec $\phi_{4}=(c_{4}/T_{r}^{3}V_{r}^{2})(\beta+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}$ , la dérivation implicite donne



<a id="eq:d-lkp-dVr"></a>

\[
\begin{aligned}\frac{dV_{r}}{dT_{r}} & =-\frac{\partial\mathcal{R}/\partial T_{r}}{\partial\mathcal{R}/\partial V_{r}},\qquad\frac{dz}{dT_{r}}=\frac{P_{r}}{T_{r}}\frac{dV_{r}}{dT_{r}}-\frac{P_{r}V_{r}}{T_{r}^{2}}\\
\frac{\partial\mathcal{R}}{\partial V_{r}} & =\frac{P_{r}}{T_{r}}+\frac{B}{V_{r}^{2}}+\frac{2C}{V_{r}^{3}}+\frac{5D}{V_{r}^{6}}-\frac{\partial\phi_{4}}{\partial V_{r}}\\
\frac{\partial\mathcal{R}}{\partial T_{r}} & =-\frac{P_{r}V_{r}}{T_{r}^{2}}-\frac{B'}{V_{r}}-\frac{C'}{V_{r}^{2}}-\frac{D'}{V_{r}^{5}}+\frac{3\phi_{4}}{T_{r}}
\end{aligned}\tag{11}
\]


avec $B'=b_{2}/T_{r}^{2}+2b_{3}/T_{r}^{3}+3b_{4}/T_{r}^{4}$ , $C'=c_{2}/T_{r}^{2}-3c_{3}/T_{r}^{4}$ , $D'=-d_{2}/T_{r}^{2}$ . Le coefficient de fugacité d’un fluide seul et sa dérivée par rapport à la température sont



<a id="eq:d-lkp-dlnfug"></a>

\[
\begin{aligned}\ln\varphi & =z-1-\ln z+\frac{B}{V_{r}}+\frac{C}{2V_{r}^{2}}+\frac{D}{5V_{r}^{5}}+E\\
\frac{d\ln\varphi}{dT_{r}} & =\frac{dz}{dT_{r}}\!\left(1-\frac{1}{z}\right)+\Big(\frac{B'}{V_{r}}-\frac{B}{V_{r}^{2}}\frac{dV_{r}}{dT_{r}}\Big)+\Big(\frac{C'}{2V_{r}^{2}}-\frac{C}{V_{r}^{3}}\frac{dV_{r}}{dT_{r}}\Big)\\
 & \quad{}+\Big(\frac{D'}{5V_{r}^{5}}-\frac{D}{V_{r}^{6}}\frac{dV_{r}}{dT_{r}}\Big)+\frac{dE}{dT_{r}}
\end{aligned}\tag{12}
\]


où $E=\dfrac{c_{4}}{2T_{r}^{3}\gamma}\big[\beta+1-(\beta+1+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}\big]$ . Les dérivées du mélange interpolent les deux fluides, $dz_{m}/dT_{r}=dz^{(s)}/dT_{r}+(w_{m}/w_{h})(dz^{(h)}/dT_{r}-dz^{(s)}/dT_{r})$ et de même pour $d\ln\varphi_{m}/dT_{r}$ , et la dérivée par rapport à un composé s’assemble comme



<a id="eq:d-lkp-dT"></a>

\[
\frac{\partial\ln\varphi_{i}}{\partial T}=\frac{1}{T_{cm}}\frac{d\ln\varphi_{m}}{dT_{r}}+S_{i}^{a}\!\left(\frac{\hat{H}}{T^{2}}-\frac{1}{T}\frac{d\hat{H}}{dT}\right)+\frac{S_{i}^{b}}{P_{cm}T_{cm}}\frac{dz_{m}}{dT_{r}}-\frac{S_{i}^{c}}{T_{cm}}\frac{d}{dT_{r}}\!\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)\tag{13}
\]


La dérivée de l’écart d’enthalpie réduit est le seul ingrédient non analytique et elle est prise par une différence finie centrée serrée. La dérivée par rapport à la composition dérive la même expression de fugacité à travers les règles de mélange pseudo-critiques ; comme ces règles interviennent à la fois directement et à travers les fonctions d’états correspondants, quelques termes du mélange sont eux aussi pris par différences finies, de sorte que le paquet utilise une dérivée hybride par rapport à la composition.

