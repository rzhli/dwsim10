# Modèles de coefficients d’activité

Pour un modèle de coefficient d’activité, le logarithme du coefficient de fugacité du liquide et ses dérivées sont



<a id="eq:d-act-split"></a>

\[
\begin{aligned}\ln\varphi_{i}^{L} & =\ln\gamma_{i}+\ln\frac{P_{i}^{\mathrm{sat}}}{P}+\ln\mathrm{Poy}_{i}\\
\frac{\partial\ln\varphi_{i}^{L}}{\partial T} & =\frac{\partial\ln\gamma_{i}}{\partial T}+\frac{d\ln P_{i}^{\mathrm{sat}}}{dT},\qquad\frac{\partial\ln\varphi_{i}^{L}}{\partial n_{j}}=\frac{\partial\ln\gamma_{i}}{\partial n_{j}}
\end{aligned}\tag{1}
\]


avec le terme de pression de vapeur pris dans la corrélation du composé. Les dérivées du coefficient d’activité suivent. Les dérivées par rapport à la composition sont données par rapport à $x_{k}$ et sont converties en nombres de moles par la projection de la section « Portée et notation ».

#### NRTL

En écrivant le coefficient d’activité NRTL avec les sommes par colonne



<a id="eq:d-nrtl-lng"></a>

\[
\begin{aligned}\ln\gamma_{i} & =\frac{S_{1i}}{S_{2i}}+\sum_{j}\frac{x_{j}G_{ij}}{D_{j}}\!\left(\tau_{ij}-E_{j}\right)\\
S_{1i} & =\sum_{j}x_{j}\tau_{ji}G_{ji},\quad S_{2i}=\sum_{j}x_{j}G_{ji},\quad D_{j}=\sum_{k}x_{k}G_{kj}\\
N_{j} & =\sum_{m}x_{m}\tau_{mj}G_{mj},\quad E_{j}=N_{j}/D_{j}
\end{aligned}\tag{2}
\]




<a id="eq:d-nrtl-tau"></a>

\[
\begin{aligned}\tau_{ij} & =\frac{A_{ij}+B_{ij}T+C_{ij}T^{2}}{RT},\qquad G_{ij}=e^{-\alpha_{ij}\tau_{ij}}\\
\frac{\partial\tau_{ij}}{\partial T} & =\frac{B_{ij}+2C_{ij}T}{RT}-\frac{A_{ij}+B_{ij}T+C_{ij}T^{2}}{RT^{2}}\\
\frac{\partial G_{ij}}{\partial T} & =-\alpha_{ij}G_{ij}\frac{\partial\tau_{ij}}{\partial T}
\end{aligned}\tag{3}
\]


La dérivée par rapport à la température (composition fixée) est



<a id="eq:d-nrtl-dt"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}}{\partial T} & =\frac{S_{1i}'S_{2i}-S_{1i}S_{2i}'}{S_{2i}^{2}}\\
 & \quad{}+\sum_{j}x_{j}\!\left[\frac{G_{ij}'D_{j}-G_{ij}D_{j}'}{D_{j}^{2}}(\tau_{ij}-E_{j})+\frac{G_{ij}}{D_{j}}(\tau_{ij}'-E_{j}')\right]
\end{aligned}\tag{4}
\]


où un prime désigne $\partial/\partial T$ , $S_{1i}'=\sum_{j}x_{j}(\tau_{ji}'G_{ji}+\tau_{ji}G_{ji}')$ , $S_{2i}'=\sum_{j}x_{j}G_{ji}'$ , $D_{j}'=\sum_{k}x_{k}G_{kj}'$ , $N_{j}'=\sum_{m}x_{m}(\tau_{mj}'G_{mj}+\tau_{mj}G_{mj}')$ et $E_{j}'=(N_{j}'D_{j}-N_{j}D_{j}')/D_{j}^{2}$ . La dérivée par rapport à la composition (température fixée, de sorte que $\tau$ et $G$ sont constants) est



<a id="eq:d-nrtl-dx"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}}{\partial x_{k}} & =\frac{G_{ki}}{S_{2i}}\!\left(\tau_{ki}-\frac{S_{1i}}{S_{2i}}\right)+\frac{G_{ik}}{D_{k}}(\tau_{ik}-E_{k})\\
 & \quad{}-\sum_{j}x_{j}\frac{G_{ij}G_{kj}}{D_{j}^{2}}\!\left[(\tau_{ij}-E_{j})+(\tau_{kj}-E_{j})\right]
\end{aligned}\tag{5}
\]


#### UNIQUAC

UNIQUAC se décompose en une partie combinatoire, qui ne dépend de la composition qu’à travers $S_{r}=\sum_{k}r_{k}x_{k}$ et $S_{q}=\sum_{k}q_{k}x_{k}$ , et une partie résiduelle construite à partir de $\tau_{ji}=e^{-a_{ji}/T}$ (avec $z=10$ et $l_{i}=\tfrac{z}{2}(r_{i}-q_{i})-(r_{i}-1)$ ) :



<a id="eq:d-uniq-lng"></a>

\[
\begin{aligned}\ln\gamma_{i}^{C} & =\ln\frac{r_{i}}{S_{r}}+\frac{z}{2}q_{i}\ln\frac{q_{i}S_{r}}{r_{i}S_{q}}+l_{i}-\frac{r_{i}}{S_{r}}\sum_{j}x_{j}l_{j}\\
\ln\gamma_{i}^{R} & =q_{i}\!\left[1-\ln S_{i}-\sum_{j}\frac{\theta_{j}\tau_{ij}}{S_{j}}\right]
\end{aligned}\tag{6}
\]


avec $\theta_{i}=q_{i}x_{i}/S_{q}$ et $S_{i}=\sum_{j}\theta_{j}\tau_{ji}$ . Seule la partie résiduelle dépend de la température, à travers $\partial\tau_{ji}/\partial T=\tau_{ji}\,a_{ji}/T^{2}$ , ce qui donne



<a id="eq:d-uniq-dt"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}^{R}}{\partial T} & =q_{i}\!\left[-\frac{S_{i}'}{S_{i}}-\sum_{j}\theta_{j}\frac{\tau_{ij}'S_{j}-\tau_{ij}S_{j}'}{S_{j}^{2}}\right],\qquad S_{i}'=\sum_{j}\theta_{j}\frac{\partial\tau_{ji}}{\partial T}\end{aligned}\tag{7}
\]


Les dérivées par rapport à la composition sont



<a id="eq:d-uniq-dxC"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}^{C}}{\partial x_{k}} & =-\frac{r_{k}}{S_{r}}+\frac{z}{2}q_{i}\!\left(\frac{r_{k}}{S_{r}}-\frac{q_{k}}{S_{q}}\right)+\frac{r_{i}r_{k}}{S_{r}^{2}}\sum_{j}x_{j}l_{j}-\frac{r_{i}}{S_{r}}l_{k}\end{aligned}\tag{8}
\]




<a id="eq:d-uniq-dxR"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}^{R}}{\partial x_{k}} & =-\frac{q_{i}}{S_{i}}\frac{\partial S_{i}}{\partial x_{k}}-q_{i}\sum_{j}\tau_{ij}\frac{(\partial\theta_{j}/\partial x_{k})S_{j}-\theta_{j}(\partial S_{j}/\partial x_{k})}{S_{j}^{2}}\\
\frac{\partial\theta_{j}}{\partial x_{k}} & =\frac{q_{j}\delta_{jk}-\theta_{j}q_{k}}{S_{q}},\qquad\frac{\partial S_{i}}{\partial x_{k}}=\sum_{j}\frac{\partial\theta_{j}}{\partial x_{k}}\tau_{ji}
\end{aligned}\tag{9}
\]


#### Wilson

Avec $s_{i}=\sum_{j}x_{j}\Lambda_{ij}$ et $\Lambda_{ij}=(V_{j}/V_{i})\,e^{-a_{ij}/(RT)}$ (volumes molaires à une température de référence fixe, de sorte que $\partial\Lambda_{ij}/\partial T=\Lambda_{ij}\,a_{ij}/(RT^{2})$ ) :



<a id="eq:d-wil-lng"></a>

\[
\ln\gamma_{i}=1-\ln s_{i}-\sum_{k}\frac{x_{k}\Lambda_{ki}}{s_{k}}\tag{10}
\]




<a id="eq:d-wil-dt"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}}{\partial T} & =-\frac{s_{i}'}{s_{i}}-\sum_{k}x_{k}\frac{\Lambda_{ki}'s_{k}-\Lambda_{ki}s_{k}'}{s_{k}^{2}},\qquad s_{i}'=\sum_{j}x_{j}\frac{\partial\Lambda_{ij}}{\partial T}\end{aligned}\tag{11}
\]




<a id="eq:d-wil-dx"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial x_{m}}=-\frac{\Lambda_{im}}{s_{i}}-\frac{\Lambda_{mi}}{s_{m}}+\sum_{k}x_{k}\frac{\Lambda_{ki}\Lambda_{km}}{s_{k}^{2}}\tag{12}
\]


#### Modèles à contribution de groupes (UNIFAC, UNIFAC modifié)

UNIFAC est la somme d’une partie combinatoire et d’une partie résiduelle (solution de groupes), $\ln\gamma_{i}=\ln\gamma_{i}^{C}+\ln\gamma_{i}^{R}$ . Avec $J_{i}=r_{i}/\sum_{k}x_{k}r_{k}$ et $L_{i}=q_{i}/\sum_{k}x_{k}q_{k}$ , la partie combinatoire est



<a id="eq:d-uni-comb"></a>

\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}\!\left(1-\frac{J_{i}}{L_{i}}+\ln\frac{J_{i}}{L_{i}}\right)\tag{13}
\]


La partie résiduelle utilise la fraction de surface des groupes $\Theta_{m}=\Big(\sum_{i}x_{i}q_{i}\nu_{m}^{(i)}\Big)/\sum_{k}x_{k}q_{k}$ , la somme de groupes par composé $\beta_{im}=\sum_{k}\nu_{k}^{(i)}\tau_{km}$ et $s_{m}=\sum_{l}\Theta_{l}\tau_{lm}$ , où $\nu_{k}^{(i)}$ est le nombre de groupes de type $k$ dans la molécule $i$ :



<a id="eq:d-uni-res"></a>

\[
\ln\gamma_{i}^{R}=q_{i}\!\left[1-\sum_{m}\!\left(\frac{\Theta_{m}\beta_{im}}{s_{m}}-\nu_{m}^{(i)}\ln\frac{\beta_{im}}{s_{m}}\right)\right]\tag{14}
\]


Seul $\tau_{km}$ dépend de la température. Pour l’UNIFAC d’origine, $\tau_{km}=e^{-a_{km}/T}$ et $d\tau_{km}/dT=-\tau_{km}\ln\tau_{km}/T$ ; la partie combinatoire est indépendante de la température. Avec $\beta_{im}'=\sum_{k}\nu_{k}^{(i)}\,d\tau_{km}/dT$ et $s_{m}'=\sum_{l}\Theta_{l}\,d\tau_{lm}/dT$ ,



<a id="eq:d-uni-dt"></a>

\[
\frac{\partial\ln\gamma_{i}^{R}}{\partial T}=-q_{i}\sum_{m}\!\left[\Theta_{m}\frac{\beta_{im}'s_{m}-\beta_{im}s_{m}'}{s_{m}^{2}}-\nu_{m}^{(i)}\!\left(\frac{\beta_{im}'}{\beta_{im}}-\frac{s_{m}'}{s_{m}}\right)\right]\tag{15}
\]


Pour la dérivée par rapport à la composition, les rapports combinatoires et la fraction de groupes varient selon



<a id="eq:d-uni-dxfrac"></a>

\[
\begin{aligned}\frac{\partial J_{i}}{\partial x_{p}} & =-\frac{r_{i}r_{p}}{\left(\sum_{k}x_{k}r_{k}\right)^{2}},\qquad\frac{\partial L_{i}}{\partial x_{p}}=-\frac{q_{i}q_{p}}{\left(\sum_{k}x_{k}q_{k}\right)^{2}}\\
\frac{\partial\Theta_{m}}{\partial x_{p}} & =\frac{q_{p}\left(\nu_{m}^{(p)}-\Theta_{m}\right)}{\sum_{k}x_{k}q_{k}},\qquad\frac{\partial s_{m}}{\partial x_{p}}=\sum_{l}\frac{\partial\Theta_{l}}{\partial x_{p}}\tau_{lm}
\end{aligned}\tag{16}
\]


( $\beta_{im}$ est indépendant de la composition). En écrivant $R_{i}=J_{i}/L_{i}$ avec $\partial R_{i}/\partial x_{p}=\big[(\partial J_{i}/\partial x_{p})L_{i}-J_{i}(\partial L_{i}/\partial x_{p})\big]/L_{i}^{2}$ , les dérivées combinatoire et résiduelle par rapport à la composition sont



<a id="eq:d-uni-dx"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}^{C}}{\partial x_{p}} & =-\frac{\partial J_{i}}{\partial x_{p}}+\frac{1}{J_{i}}\frac{\partial J_{i}}{\partial x_{p}}-5q_{i}\!\left(-\frac{\partial R_{i}}{\partial x_{p}}+\frac{1}{R_{i}}\frac{\partial R_{i}}{\partial x_{p}}\right)\\
\frac{\partial\ln\gamma_{i}^{R}}{\partial x_{p}} & =-q_{i}\sum_{m}\!\left[\frac{\partial\Theta_{m}}{\partial x_{p}}\frac{\beta_{im}}{s_{m}}-\Theta_{m}\frac{\beta_{im}}{s_{m}^{2}}\frac{\partial s_{m}}{\partial x_{p}}+\nu_{m}^{(i)}\frac{1}{s_{m}}\frac{\partial s_{m}}{\partial x_{p}}\right]
\end{aligned}\tag{17}
\]


Les deux parties sont additionnées puis projetées sur la base des nombres de moles. Pour l’UNIFAC modifié (Dortmund et NIST), le terme combinatoire de volume utilise $r_{i}^{3/4}$ dans $J_{i}$ , et l’interaction entre groupes dépend de la température, $\Psi_{km}=\exp\!\big[-(a_{km}+b_{km}T+c_{km}T^{2})/T\big]$ , avec



<a id="eq:d-mod-dpsidt"></a>

\[
\frac{d\ln\Psi_{km}}{dT}=\frac{a_{km}-c_{km}T^{2}}{T^{2}}\tag{18}
\]


tout le reste étant identique.

