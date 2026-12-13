# Ecuaciones de estado cúbicas (PR, SRK, PR78)

Peng-Robinson, SRK y Peng-Robinson (1978) comparten una ecuación cúbica generalizada, con las constantes $(\epsilon_{1},\epsilon_{2})=(1+\sqrt{2},\,1-\sqrt{2})$ para la familia Peng-Robinson y $(1,0)$ para SRK. Se definen $u=\epsilon_{1}+\epsilon_{2}$ , $w=\epsilon_{1}\epsilon_{2}$ , $\delta=\epsilon_{1}-\epsilon_{2}$ . El coeficiente de fugacidad es



<a id="eq:d-cub-lnphi"></a>

\[
\ln\varphi_{i}=\frac{b_{i}}{b}(Z-1)-\ln(Z-B)-D\,q_{i}\,L\tag{1}
\]


con las abreviaturas $D=\dfrac{A}{B\delta}$ , $q_{i}=\dfrac{2\bar{a}_{i}}{a}-\dfrac{b_{i}}{b}$ , $L=\ln\dfrac{Z+\epsilon_{1}B}{Z+\epsilon_{2}B}$ , los parámetros de mezcla $a=\sum_{i}\sum_{j}x_{i}x_{j}a_{ij}$ , $b=\sum_{i}x_{i}b_{i}$ , $\bar{a}_{i}=\sum_{j}x_{j}a_{ij}$ , y $A=aP/(RT)^{2}$ , $B=bP/(RT)$ . La compresibilidad $Z$ es la raíz seleccionada de



<a id="eq:d-cub-cubic"></a>

\[
\begin{aligned}Z^{3}+c_{2}Z^{2}+c_{1}Z+c_{0} & =0\\
c_{2}=(u-1)B-1,\quad c_{1} & =A+wB^{2}-uB(1+B)\\
c_{0} & =-AB-wB^{2}(1+B)
\end{aligned}\tag{2}
\]


#### Derivada con respecto a la temperatura

La temperatura entra a través del parámetro atractivo. Con la función alfa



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


de modo que $\partial a/\partial T=\sum_{i}\sum_{j}x_{i}x_{j}\,da_{ij}/dT$ y $\partial\bar{a}_{i}/\partial T=\sum_{j}x_{j}\,da_{ij}/dT$ . Los grupos adimensionales y la compresibilidad se obtienen como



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


La derivada completa del coeficiente de fugacidad con respecto a la temperatura es entonces



<a id="eq:d-cub-dlnphidt"></a>

\[
\begin{aligned}\frac{\partial\ln\varphi_{i}}{\partial T} & =\frac{b_{i}}{b}\frac{\partial Z}{\partial T}-\frac{\partial Z/\partial T-\partial B/\partial T}{Z-B}\\
 & \quad{}-\frac{\partial D}{\partial T}q_{i}L-D\frac{\partial q_{i}}{\partial T}L-Dq_{i}\frac{\partial L}{\partial T}
\end{aligned}\tag{8}
\]


con las derivadas de los bloques constitutivos



<a id="eq:d-cub-dtblocks"></a>

\[
\begin{aligned}\frac{\partial D}{\partial T} & =D\!\left(\frac{1}{A}\frac{\partial A}{\partial T}-\frac{1}{B}\frac{\partial B}{\partial T}\right),\qquad\frac{\partial q_{i}}{\partial T}=\frac{2}{a}\!\left(\frac{\partial\bar{a}_{i}}{\partial T}-\frac{\bar{a}_{i}}{a}\frac{\partial a}{\partial T}\right)\\
\frac{\partial L}{\partial T} & =\frac{\partial Z/\partial T+\epsilon_{1}\partial B/\partial T}{Z+\epsilon_{1}B}-\frac{\partial Z/\partial T+\epsilon_{2}\partial B/\partial T}{Z+\epsilon_{2}B}
\end{aligned}\tag{9}
\]


#### Derivada con respecto a la composición

En la base de un mol, las derivadas molares parciales (Michelsen-Mollerup) de los parámetros de mezcla son



<a id="eq:d-cub-dan"></a>

\[
\begin{aligned}\frac{\partial b}{\partial n_{j}} & =b_{j}-b,\quad\frac{\partial a}{\partial n_{j}}=2\bar{a}_{j}-2a,\quad\frac{\partial\bar{a}_{i}}{\partial n_{j}}=a_{ij}-\bar{a}_{i}\\
\frac{\partial A}{\partial n_{j}} & =\frac{A}{a}\frac{\partial a}{\partial n_{j}},\qquad\frac{\partial B}{\partial n_{j}}=\frac{B}{b}\frac{\partial b}{\partial n_{j}}
\end{aligned}\tag{10}
\]


Las derivadas de los coeficientes de la cúbica y de la compresibilidad tienen la misma forma que en el caso de la temperatura, si se sustituye en todas partes la derivada con respecto a la temperatura por la derivada con respecto al número de moles. La derivada completa del coeficiente de fugacidad con respecto a la composición es



<a id="eq:d-cub-dlnphidn"></a>

\[
\begin{aligned}\frac{\partial\ln\varphi_{i}}{\partial n_{j}} & =\frac{b_{i}}{b}\!\left(\frac{\partial Z}{\partial n_{j}}-\frac{Z-1}{b}\frac{\partial b}{\partial n_{j}}\right)-\frac{\partial Z/\partial n_{j}-\partial B/\partial n_{j}}{Z-B}\\
 & \quad{}-\frac{\partial D}{\partial n_{j}}q_{i}L-D\frac{\partial q_{i}}{\partial n_{j}}L-Dq_{i}\frac{\partial L}{\partial n_{j}}
\end{aligned}\tag{11}
\]


con



<a id="eq:d-cub-dnblk"></a>

\[
\begin{aligned}\frac{\partial D}{\partial n_{j}} & =D\!\left(\frac{1}{A}\frac{\partial A}{\partial n_{j}}-\frac{1}{B}\frac{\partial B}{\partial n_{j}}\right)\\
\frac{\partial q_{i}}{\partial n_{j}} & =\frac{2}{a}\!\left(\frac{\partial\bar{a}_{i}}{\partial n_{j}}-\frac{\bar{a}_{i}}{a}\frac{\partial a}{\partial n_{j}}\right)+\frac{b_{i}}{b^{2}}\frac{\partial b}{\partial n_{j}}\\
\frac{\partial L}{\partial n_{j}} & =\frac{\partial Z/\partial n_{j}+\epsilon_{1}\partial B/\partial n_{j}}{Z+\epsilon_{1}B}-\frac{\partial Z/\partial n_{j}+\epsilon_{2}\partial B/\partial n_{j}}{Z+\epsilon_{2}B}
\end{aligned}\tag{12}
\]


Una verificación útil es la simetría de Maxwell $\partial\ln\varphi_{i}/\partial n_{j}=\partial\ln\varphi_{j}/\partial n_{i}$ .

