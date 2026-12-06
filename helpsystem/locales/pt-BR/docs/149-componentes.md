# Componentes

A planta usa sacarose, glicose e frutose do FoodProp, e água, etanol, metanol, acetaldeído, acetato de etila, hexanal, octanal e decanal do ChemSep. Os componentes que os bancos de dados não têm estão na pasta de componentes adicionais, com a etiqueta *Orange*:







| Componente | Fórmula | Tipo | Pressão de vapor |
|:---|:---|:---|:---|
| d-Limonene | $\ce{C10H16}$ | líquido | Stejfa et al. e Clara et al. \[1, 2\] |
| alpha-Pinene | $\ce{C10H16}$ | líquido | Antoine do NIST WebBook |
| Myrcene | $\ce{C10H16}$ | líquido | Antoine do NIST WebBook |
| Valencene | $\ce{C15H24}$ | líquido | a verificar (ponto de ebulição de Joback) |
| Linalool (aroma) | $\ce{C10H18O}$ | líquido | Zaitsau et al. e Clara et al. \[2, 3\] |
| Ethyl butyrate | $\ce{C6H12O2}$ | líquido | Antoine do NIST WebBook |
| Citric acid (juice) | $\ce{C6H8O7}$ | dissolvido | não volátil |
| Orange Juice Non-Sugars | por 100 g | dissolvido | não volátil |
| Orange Pulp Solids | $\ce{C6H10O5}$ | sólido | não volátil |



- **Líquidos do óleo e do aroma:** cada um é um registro do ChemSep de um componente semelhante (p-cimeno para os terpenos, 1-decanol para o linalol, acetato de n-butila para o butirato de etila) em que a identidade, a pressão de vapor, as constantes críticas, o calor de vaporização, a densidade e a entalpia de formação foram substituídos. A pressão de vapor é a equação 101 do DIPPR ajustada aos dados de cada fonte, com desvio rms de até 3 %. O FoodProp já tem Limonene, Linalool e Beta-myrcene sem constantes de pressão de vapor, por isso esses componentes recebem outros nomes.

- **Ácido cítrico:** a entalpia de formação do sólido ($-$<!-- -->1543.8 kJ/mol), a sua capacidade calorífica (226.51 J/(mol K) a 300 K) e a sua densidade (1665 kg/m$^3$) vêm do NIST WebBook e do CRC Handbook.

- **Não açúcares do suco:** os sólidos solúveis que não são açúcares nem ácido cítrico, os aminoácidos e os minerais, agrupados por 100 g na proporção da proteína e das cinzas do suco de laranja cru (USDA).

- **Sólidos da polpa:** as paredes celulares da polpa, do bagaço e da casca, como unidades de anidroglicose com as propriedades de fibra de Choi e Okos \[4\]. Eles são sempre sólidos e não contam no Brix.

