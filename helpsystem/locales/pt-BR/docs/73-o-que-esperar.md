# O que esperar

A tabela compara a solubilidade do ibuprofeno a 282 K prevista pelo pacote com as medições e com as predições de outros três modelos publicadas no mesmo artigo \[3\], como frações molares.







| Solvente              | Medido | COSMO-SAC | COSMO-RS(Ol) | UNIFAC | UNIFAC Mod. |
|:----------------------|:------:|:---------:|:------------:|:------:|:-----------:|
| 3-Metil-2-butanona    | 0.148  |   0.258   |    0.231     | 0.161  |    0.127    |
| 2-Butanona            | 0.148  |   0.280   |    0.234     | 0.161  |    0.125    |
| Acetato de isopropila | 0.126  |   0.249   |    0.206     | 0.134  |    0.091    |
| 2-Propanol            | 0.122  |   0.291   |    0.169     | 0.082  |    0.055    |
| Acetonitrila          | 0.017  |   0.158   |    0.072     | 0.032  |    0.023    |
| n-Heptano             | 0.010  |   0.002   |    0.004     | 0.023  |    0.014    |



O pacote se comporta como o outro modelo da mesma família: ele classifica os solventes oxigenados acima da acetonitrila e do n-heptano, como nas medições, e superestima a solubilidade do ácido nos solventes polares por um fator de cerca de dois, e por mais na acetonitrila. Para o paracetamol a 298.15 K, ele dá 0.038 em etanol e 0.063 em acetona, contra 0.057 e 0.033 medidos \[3\]. Onde os grupos existem, o UNIFAC costuma ficar mais próximo; o valor do COSMO-SAC está nas moléculas e nos solventes que os métodos de grupos não cobrem.

Para o equilíbrio líquido-vapor de misturas comuns, o pacote fica próximo de um modelo ajustado. Os pontos de bolha de etanol e água a 1 atm ficam a até 1.7 K dos pontos do NRTL com os seus parâmetros ajustados.

