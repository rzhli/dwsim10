# Propriétés thermiques

#### Conductivité thermique

###### *Phase liquide* {#phase-liquide-2-.unnumbered}

Lorsque des données expérimentales ne sont pas disponibles, la contribution de chaque composant à la conductivité thermique de la phase liquide est calculée par la méthode de *Latini* *,*



\[
\begin{eqnarray}
\lambda_{i} & = & \frac{A(1-T_{r})^{0.38}}{T_{r}^{1/6}}
\end{eqnarray}
\]




\[
\begin{eqnarray}
A & = & \frac{A^{*}T_{b}^{0.38}}{MM^{\beta}T_{c}^{\gamma}},
\end{eqnarray}
\]


où $A^{*},\:\alpha,\:\beta$ et $\gamma$ dépendent de la nature du liquide (hydrocarbure saturé, aromatique, eau, etc.). La conductivité thermique de la phase liquide est calculée à partir des valeurs individuelles par la méthode de *Li* ,



\[
\begin{eqnarray}
\lambda_{L} & =\sum\sum\phi_{i}\phi_{j}\lambda_{ij}
\end{eqnarray}
\]




\[
\begin{eqnarray}
\lambda_{ij} & = & 2(\lambda_{i}^{-1}+\lambda_{j}^{-1})^{-1}
\end{eqnarray}
\]




\[
\phi_{i}=\frac{x_{i}V_{c_{i}}}{\sum x_{i}V_{c_{i}}},
\]








où

<span class="roman">$\lambda_{L}$ conductivité thermique de la phase liquide (W/\[m.K\])</span>



###### *Phase vapeur* {#phase-vapeur-2-.unnumbered}

Lorsque des données expérimentales ne sont pas disponibles, la conductivité thermique de la phase vapeur est calculée par la méthode d’*Ely et Hanley* ,



\[
\lambda_{V}=\lambda^{*}+\frac{1000\eta^{*}}{MM}1.32\left(C_{v}-\frac{3R}{2}\right),
\]








où

<span class="roman">$\lambda_{V}$ conductivité thermique de la phase vapeur (W/\[m.K\])</span>

<span class="roman">$C_{v}$ capacité calorifique à volume constant (J/\[mol.K\])</span>



$\lambda^{*}$ et $\eta^{*}$ sont définis par :



\[
\lambda^{*}=\lambda_{0}H
\]




\[
H=\left(\frac{16.04E-3}{MM/1000}\right)^{1/2}f^{1/2}/h^{2/3}
\]




\[
\lambda_{0}=1944\eta_{0}
\]




\[
f=\frac{T_{0}\theta}{190.4}
\]




\[
h=\frac{V_{c}}{99.2}\phi
\]




\[
\theta=1+(\omega-0.011)(0.56553-0.86276\ln T^{+}-0.69852/T^{+}
\]




\[
\phi=\left[1+(\omega-0.011)(0.38650-1.1617\ln T^{+})\right]0.288/Z_{c}
\]


Si $T_{r}\leqslant2,\:T^{+}=T_{r}$ . Si $T_{r}>2,\:T^{+}=2$ .



\[
h=\frac{V_{c}}{99.2}\phi
\]




\[
\eta^{*}=\eta_{0}H\frac{MM/1000}{16.04E-3}
\]




\[
\eta_{0}=10^{-7}\sum_{n=1}^{9}C_{n}T_{0}^{(n-4)/3}
\]




\[
T_{0}=T/f
\]

