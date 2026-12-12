# Parâmetros

| Grupo | Parâmetros |
|:---|:---|
| Tipo | leito (agitado ou em repouso), solventes |
| Dryer and Batch | área aquecida em contato com o leito, sólido seco por batelada, tempo de carga e descarga |
| Operação | temperatura da parede, pressão da câmara, solvente alvo no produto, temperatura limite do produto |
| Leito | densidade aparente e condutividade térmica do leito seco, capacidade calorífica do sólido, diâmetro da partícula |
| Agitation | rotação do agitador, número de mistura (informado ou obtido de uma correlação), diâmetro do secador |
| Contact | coeficiente de contato (zero para que ele seja calculado), cobertura da superfície, coeficiente de acomodação, condutividade térmica e capacidade calorífica do vapor |

O número de mistura pertence a um secador e ao seu agitador. Ele pode ser informado, quando foi ajustado a uma curva de secagem do equipamento, ou obtido das leis de potência do trabalho original \[1\], que o correlacionam com o número de Froude do agitador:



\[
N_{mix}=C\,\mathrm{Fr}^{x}\qquad\mathrm{Fr}=\frac{\left(2\pi n\right)^{2}D}{2g}
\]


em que $D$ é o diâmetro do disco ou do tambor.

| Secador                      | $C$ | $x$ |
|:-----------------------------|:-----:|:-----:|
| Secadores de discos          |  25   | 0.20  |
| Secadores de tambor rotativo |  16   | 0.20  |
| Secadores de pás             |   9   | 0.05  |

Os valores encontrados nesse trabalho vão de 2 a 25. Um valor constante de 7 descreve as suas curvas de taxa de secagem com desvio de até cerca de 50 %, por isso o número de mistura importa menos do que o coeficiente de contato e o teor de solvente. O padrão do bloco é um valor informado de 10.

