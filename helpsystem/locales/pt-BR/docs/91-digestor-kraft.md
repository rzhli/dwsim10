# Digestor Kraft

Os cavacos, o licor branco e um licor de diluição opcional passam pelas zonas de um digestor contínuo: aquecimento dos cavacos com o álcali de impregnação, impregnação, aquecimento, cozimento, uma segunda zona de cozimento opcional e uma zona de lavagem opcional. Cada zona é uma rampa de temperatura, e uma fração do licor branco entra no seu início. O bloco integra a cinética em escoamento pistonado e grava a polpa e, se a sua saída estiver conectada, o licor preto; a polpa sai então com a consistência de saída. A porta de calor recebe a carga térmica que leva as saídas até a temperatura final do programa.

**Especificação** (*Specification*): o tempo de cozimento informado, o tempo de cozimento que dá um número kappa alvo, ou o que dá um fator H alvo.

**Deslignificação:** três fases (Gustafson, por meio de Rantanen et al. \[4\]), com o tempo em minutos e as concentrações em mol/L de licor livre:



\[
\begin{align}
\text{initial:}\quad & k=\exp(17.5-8760/T)\quad\text{down to 82 \% of the wood lignin [2]}\\
\text{bulk:}\quad & k=F_{b}\,k_{150}\,e^{-\frac{E_{a}}{R}\left(\frac{1}{T}-\frac{1}{423.15}\right)}\left(\frac{[\ce{OH-}]}{1.129}\right)^{0.5636}\left(\frac{[\ce{HS-}]}{0.161}\right)^{0.4}\quad\text{down to 3 \%}\\
\text{residual:}\quad & k=2.2\,\exp(19.64-10804/T)\,[\ce{OH-}]^{0.7}
\end{align}
\]


com $k_{150}=2.14\times10^{-2}$ min$^{-1}$, a taxa do E. urograndis a 150 °C \[3\], $E_{a}=134$ kJ/mol e $F_{b}=1.0992$. A glucana e a xilana se dissolvem em primeira ordem com as taxas de Santos et al. \[3\] (0.136 e $0.245\times10^{-2}$ min$^{-1}$ a 150 °C), escaladas por fatores e expoentes de álcali ajustados nos cozimentos de Wedin et al. \[5\] e Gomide et al. \[1\]. Os carboidratos dissolvidos tornam-se lactato de sódio (2 NaOH por $\ce{C6}$), o que coloca o seu consumo de álcali nos 0.49 g/g que Kron et al. \[7\] mediram. O número kappa soma os ácidos hexenurônicos, 4.1 $\mu$mol/g por ponto percentual de hemiceluloses na polpa \[5\]. As coníferas recebem fatores calibrados em um cozimento de P. taeda \[25\].

**Resultados:** número kappa (com e sem os ácidos hexenurônicos), fator H, rendimento depurado, lignina e hemiceluloses na polpa, cargas de álcali e álcali residual, sólidos do licor preto, carga térmica, o calor que leva os cavacos e os licores à temperatura de cozimento, calor de reação e produção de polpa, com o perfil do cozimento nas notas.







| Caso | Modelo | Medido |
|:---|:--:|:--:|
| Gomide, dez clones (ajustado): desvio médio de kappa / rendimento | -0.70 / -0.33 pontos | \[1\] |
| Segura AA 17.5 %, 151 °C (não ajustado): kappa / rendimento | 16.3 / 55.1 | 17.7 / 56.1 \[6\] |
| Segura AA 19.0 %, 153 °C (não ajustado): kappa / rendimento | 14.6 / 52.3 | 14.9 / 55.0 \[6\] |
| P. taeda, fator H 1760 (calibrado): kappa / rendimento | 30.8 / 47.3 | 31.3 / 47.7 \[25\] |



