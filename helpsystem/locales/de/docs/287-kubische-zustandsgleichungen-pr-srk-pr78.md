# Kubische Zustandsgleichungen (PR, SRK, PR78)

Peng-Robinson, SRK und Peng-Robinson (1978) verwenden eine gemeinsame verallgemeinerte kubische Gleichung mit den Konstanten $(\epsilon_{1},\epsilon_{2})=(1+\sqrt{2},\,1-\sqrt{2})$ für die Peng-Robinson-Familie und $(1,0)$ für SRK. Wir schreiben $u=\epsilon_{1}+\epsilon_{2}$ , $w=\epsilon_{1}\epsilon_{2}$ , $\delta=\epsilon_{1}-\epsilon_{2}$ . Der Fugazitätskoeffizient lautet



<a id="eq:d-cub-lnphi"></a>

\[
\ln\varphi_{i}=\frac{b_{i}}{b}(Z-1)-\ln(Z-B)-D\,q_{i}\,L\tag{1}
\]


mit den Abkürzungen $D=\dfrac{A}{B\delta}$ , $q_{i}=\dfrac{2\bar{a}_{i}}{a}-\dfrac{b_{i}}{b}$ , $L=\ln\dfrac{Z+\epsilon_{1}B}{Z+\epsilon_{2}B}$ , den Gemischparametern $a=\sum_{i}\sum_{j}x_{i}x_{j}a_{ij}$ , $b=\sum_{i}x_{i}b_{i}$ , $\bar{a}_{i}=\sum_{j}x_{j}a_{ij}$ sowie $A=aP/(RT)^{2}$ , $B=bP/(RT)$ . Der Kompressibilitätsfaktor $Z$ ist die gewählte Wurzel von



<a id="eq:d-cub-cubic"></a>

\[
\begin{aligned}Z^{3}+c_{2}Z^{2}+c_{1}Z+c_{0} & =0\\
c_{2}=(u-1)B-1,\quad c_{1} & =A+wB^{2}-uB(1+B)\\
c_{0} & =-AB-wB^{2}(1+B)
\end{aligned}\tag{2}
\]


#### Temperaturableitung

Die Temperatur geht über den Anziehungsparameter ein. Mit der Alpha-Funktion



<a id="eq:d-cub-a"></a>

\[
\begin{aligned}a_{i} & =\Omega_{a}\frac{R^{2}T_{c,i}^{2}}{P_{c,i}}\alpha_{i},\qquad\alpha_{i}=\left[1+\kappa_{i}\!\left(1-\sqrt{T/T_{c,i}}\right)\right]^{2}\\
a_{ij} & =\sqrt{a_{i}a_{j}}\,(1-k_{ij})
\end{aligned}\tag{3}
\]




<a id="eq:d-cub-dadt"></a>

\[
\begin{aligned}\frac{da_{i}}{dT} & =-\Omega_{a}\frac{R^{2}T_{c,i}^{2}}{P_{c,i}}\frac{\kappa_{i}\sqrt{\alpha_{i}}}{\sqrt{T\,T_{c,i}}}\\
\frac{da_{ij}}{dT} & =\frac{1-k_{ij}}{2\sqrt{a_{i}a_{j}}}\!\left(a_{i}\frac{da_{j}}{dT}+a_{j}\frac{da_{i}}{dT}\right)
\end{aligned}\tag{4}
\]


sodass $\partial a/\partial T=\sum_{i}\sum_{j}x_{i}x_{j}\,da_{ij}/dT$ und $\partial\bar{a}_{i}/\partial T=\sum_{j}x_{j}\,da_{ij}/dT$ gilt. Die dimensionslosen Gruppen und der Kompressibilitätsfaktor ergeben sich dann als



<a id="eq:d-cub-dABdt"></a>

\[
\frac{\partial B}{\partial T}=-\frac{B}{T},\qquad\frac{\partial A}{\partial T}=\frac{P}{(RT)^{2}}\!\left(\frac{\partial a}{\partial T}-\frac{2a}{T}\right)\tag{5}
\]




<a id="eq:d-cub-dcdt"></a>

\[
\begin{aligned}\frac{\partial c_{2}}{\partial T} & =(u-1)\frac{\partial B}{\partial T}\\
\frac{\partial c_{1}}{\partial T} & =\frac{\partial A}{\partial T}+\left[2wB-u(1+2B)\right]\frac{\partial B}{\partial T}\\
\frac{\partial c_{0}}{\partial T} & =-B\frac{\partial A}{\partial T}-\left[A+w(2B+3B^{2})\right]\frac{\partial B}{\partial T}
\end{aligned}\tag{6}
\]




<a id="eq:d-cub-dZdt"></a>

\[
\frac{\partial Z}{\partial T}=-\frac{Z^{2}\,\partial c_{2}/\partial T+Z\,\partial c_{1}/\partial T+\partial c_{0}/\partial T}{3Z^{2}+2c_{2}Z+c_{1}}\tag{7}
\]


Die vollständige Temperaturableitung des Fugazitätskoeffizienten lautet dann



<a id="eq:d-cub-dlnphidt"></a>

\[
\begin{aligned}\frac{\partial\ln\varphi_{i}}{\partial T} & =\frac{b_{i}}{b}\frac{\partial Z}{\partial T}-\frac{\partial Z/\partial T-\partial B/\partial T}{Z-B}\\
 & \quad{}-\frac{\partial D}{\partial T}q_{i}L-D\frac{\partial q_{i}}{\partial T}L-Dq_{i}\frac{\partial L}{\partial T}
\end{aligned}\tag{8}
\]


mit den Ableitungen der Bausteine



<a id="eq:d-cub-dtblocks"></a>

\[
\begin{aligned}\frac{\partial D}{\partial T} & =D\!\left(\frac{1}{A}\frac{\partial A}{\partial T}-\frac{1}{B}\frac{\partial B}{\partial T}\right),\qquad\frac{\partial q_{i}}{\partial T}=\frac{2}{a}\!\left(\frac{\partial\bar{a}_{i}}{\partial T}-\frac{\bar{a}_{i}}{a}\frac{\partial a}{\partial T}\right)\\
\frac{\partial L}{\partial T} & =\frac{\partial Z/\partial T+\epsilon_{1}\partial B/\partial T}{Z+\epsilon_{1}B}-\frac{\partial Z/\partial T+\epsilon_{2}\partial B/\partial T}{Z+\epsilon_{2}B}
\end{aligned}\tag{9}
\]


#### Ableitung nach der Zusammensetzung

Auf der Basis von einem Mol lauten die partiellen molaren Ableitungen (Michelsen-Mollerup) der Gemischparameter



<a id="eq:d-cub-dan"></a>

\[
\begin{aligned}\frac{\partial b}{\partial n_{j}} & =b_{j}-b,\quad\frac{\partial a}{\partial n_{j}}=2\bar{a}_{j}-2a,\quad\frac{\partial\bar{a}_{i}}{\partial n_{j}}=a_{ij}-\bar{a}_{i}\\
\frac{\partial A}{\partial n_{j}} & =\frac{A}{a}\frac{\partial a}{\partial n_{j}},\qquad\frac{\partial B}{\partial n_{j}}=\frac{B}{b}\frac{\partial b}{\partial n_{j}}
\end{aligned}\tag{10}
\]


Die Ableitungen der kubischen Koeffizienten und des Kompressibilitätsfaktors haben dieselbe Form wie im Fall der Temperatur, wobei die Temperaturableitung durchgehend durch die Ableitung nach der Stoffmenge ersetzt wird. Die vollständige Ableitung des Fugazitätskoeffizienten nach der Zusammensetzung lautet



<a id="eq:d-cub-dlnphidn"></a>

\[
\begin{aligned}\frac{\partial\ln\varphi_{i}}{\partial n_{j}} & =\frac{b_{i}}{b}\!\left(\frac{\partial Z}{\partial n_{j}}-\frac{Z-1}{b}\frac{\partial b}{\partial n_{j}}\right)-\frac{\partial Z/\partial n_{j}-\partial B/\partial n_{j}}{Z-B}\\
 & \quad{}-\frac{\partial D}{\partial n_{j}}q_{i}L-D\frac{\partial q_{i}}{\partial n_{j}}L-Dq_{i}\frac{\partial L}{\partial n_{j}}
\end{aligned}\tag{11}
\]


mit



<a id="eq:d-cub-dnblk"></a>

\[
\begin{aligned}\frac{\partial D}{\partial n_{j}} & =D\!\left(\frac{1}{A}\frac{\partial A}{\partial n_{j}}-\frac{1}{B}\frac{\partial B}{\partial n_{j}}\right)\\
\frac{\partial q_{i}}{\partial n_{j}} & =\frac{2}{a}\!\left(\frac{\partial\bar{a}_{i}}{\partial n_{j}}-\frac{\bar{a}_{i}}{a}\frac{\partial a}{\partial n_{j}}\right)+\frac{b_{i}}{b^{2}}\frac{\partial b}{\partial n_{j}}\\
\frac{\partial L}{\partial n_{j}} & =\frac{\partial Z/\partial n_{j}+\epsilon_{1}\partial B/\partial n_{j}}{Z+\epsilon_{1}B}-\frac{\partial Z/\partial n_{j}+\epsilon_{2}\partial B/\partial n_{j}}{Z+\epsilon_{2}B}
\end{aligned}\tag{12}
\]


Eine nützliche Kontrolle ist die Maxwell-Symmetrie $\partial\ln\varphi_{i}/\partial n_{j}=\partial\ln\varphi_{j}/\partial n_{i}$ .

