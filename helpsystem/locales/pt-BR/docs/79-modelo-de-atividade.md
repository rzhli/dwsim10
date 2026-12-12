# Modelo de atividade

A energia de Gibbs de excesso do líquido é dada pelo modelo S-UNIFAC de Spiliotis e Tassios \[1\] para a água, o etanol e os açúcares, mais termos de Margules ajustados para soluções de cana:



\[
\frac{G^{E}}{RT}=x_{U}\,\frac{G^{E}_{\text{S-UNIFAC}}}{RT}\Big|_{x'}+\sum_{\text{pairs }i,j}x_{i}x_{j}\left(A_{ji}x_{i}+A_{ij}x_{j}\right)
\]


O S-UNIFAC é o UNIFAC-LLE com dois novos grupos principais: CHOH$_\text{sugar}$, com os subgrupos CH$_{2}$OH, CHOH$_\text{axial}$, CHOH$_\text{equatorial}$ e os subgrupos COH das cetoses, e CH-O-CH para a ligação glicosídica dos dissacarídeos. Ele é aplicado à água, ao etanol e aos açúcares renormalizados entre si ($x'$), e $x_{U}$ é a fração molar total deles. As cinzas e os não açúcares orgânicos entram apenas pelos termos de Margules. Cada parâmetro de par varia com a temperatura como



\[
A=a+b\,\tau,\qquad\tau=\frac{1000}{T}-\frac{1000}{348.15}
\]








| Par $i$/$j$ | $a_{ij}$ | $b_{ij}$ | $a_{ji}$ | $b_{ji}$ |
|:---|:--:|:--:|:--:|:--:|
| Água / sacarose | $-2.7108$ | $-4.1875$ | $1.0568$ | $0.1547$ |
| Água / cinzas, água / não açúcares orgânicos | $-19.5941$ | $-9.4816$ | $-1.7995$ | 0 |
| Sacarose / cinzas, sacarose / não açúcares orgânicos | $-32.3125$ | $-21.937$ | $-3.5614$ | 0 |



Os termos água-sacarose foram ajustados à solubilidade da sacarose em água de 0 a 100 °C \[2\], à elevação do ponto de ebulição de xaropes de sacarose pura nas condições de cozimento (65 a 85 °C e 3 a 4.5 kg de sacarose por kg de água) \[3\] e à atividade da água de soluções diluídas \[4\]. Os termos das impurezas foram ajustados ao coeficiente de solubilidade de melaços de cana australianos (a correlação SC-1 de Miller e Beath, conforme apresentada por Broadfoot e Fraga \[6\]) e à elevação do ponto de ebulição de xaropes de cana de pureza 60 a 90 \[3\]. A impureza é dividida entre as cinzas e os não açúcares orgânicos da cana, e os açúcares redutores em metade glicose e metade frutose.

#### Cristalização {#cristalização-.unnumbered}

A sacarose cristaliza quando a sua atividade no líquido atinge a do sólido,



\[
\ln\left(x\gamma\right)=-\frac{\Delta H_{f}}{RT}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta c_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)
\]


com $T_{f}=459.15$ K, $\Delta H_{f}=57$ kJ/mol e $\Delta c_{p}=200.1$ J/(mol K), os valores do modelo S-UNIFAC. O flash padrão trata o sólido, o líquido e o vapor em conjunto: um aquecedor na temperatura de ebulição de um cozedor dá a massa cozida com os seus cristais, o seu licor-mãe e o vapor que sai dela.

