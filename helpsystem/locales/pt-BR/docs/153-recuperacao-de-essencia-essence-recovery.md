# Recuperação de Essência (*Essence Recovery*)

O bloco recebe o condensado do primeiro efeito do evaporador e produz a essência aquosa e o óleo de essência. O condensado de essência e o calor do refervedor (uma corrente de energia) entram; a essência aquosa, o óleo de essência e a água esgotada saem.

- **Coluna:** uma coluna de destilação com refervedor e condensador total, com 10 estágios de retificação e 6 de esgotamento por padrão. O bloco resolve os balanços por componente dos estágios com vazões molares constantes, um componente de cada vez, e atualiza os valores de K de cada estágio a partir do seu líquido.

- **Valores de K:** o bloco calcula pontos de bolha do pacote em 14 teores de etanol do líquido, da água pura até 55 % de etanol, e cada estágio usa os valores de K no seu próprio teor de etanol.

- **Componentes do óleo:** os terpenos, o linalol e os aldeídos são destilados por arraste a vapor. O óleo livre acima da sua solubilidade ferve com a água, por isso eles saem com o destilado.

- **Especificação:** o etanol da essência aquosa (13 % por padrão; 12 a 15 % nas plantas \[11\]) ou o fator de concentração (fold) sobre a alimentação. A vazão de vapor do refervedor define o esgotamento e o refluxo.

- **Resfriador e decantador:** o destilado é resfriado a 4 °C \[14\], e um decantador separa a essência aquosa do óleo de essência pelo equilíbrio líquido-líquido do pacote. A fase oleosa leva parte do etanol, por isso o bloco corrige a coluna até que a essência aquosa atenda à especificação.

#### Resultados {#resultados-27-.unnumbered}

O bloco informa as cargas térmicas do refervedor, do condensador e do resfriador, a vazão de vapor do refervedor e a razão de refluxo, as temperaturas de topo e de fundo, as vazões e o fator de concentração, o etanol da essência e da água esgotada, a recuperação de cada componente do aroma, as razões acetaldeído/etanol e butirato de etila/etanol da essência, o d-limoneno do óleo de essência e o tamanho da coluna.







| Essência aquosa com 13 % de etanol           | Bloco | Referência     |
|:---------------------------------------------|:------|:---------------|
| Fator de concentração em volume sobre o suco |       | a 150 \[15\]   |
| Acetaldeído/etanol                           |       | a 0.05 \[16\]  |
| Butirato de etila/etanol                     |       | a 0.005 \[16\] |
| Metanol/etanol                               |       | \[11\]         |
| d-Limoneno do óleo de essência               | %     | % \[11\]       |



O fator de concentração é maior que o valor típico de 150 porque o condensado de essência do evaporador do DOE leva 76 % do etanol do suco; se o condensado levasse todo o etanol, a mesma essência teria um fator de cerca de 145 vezes.

