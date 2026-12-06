# Correntes de milho no pacote Soluções Açucaradas

O mosto de milho não precisa de um pacote próprio. O pacote Soluções Açucaradas (*Sugar Solutions*) reconhece os componentes de milho pelos seus papéis:







| Papel | Componentes | Tratamento |
|:---|:---|:---|
| Maltose, maltotriose, dextrinas | Maltose, Maltotriose (DP3), Corn Dextrins (DP10) | sólidos dissolvidos, termo de Margules com a água |
| Sólidos insolúveis | todo componente marcado como sólido (amido, proteína, cinzas, celulose, xilana) e as células de levedura | sempre sólidos, fora do modelo do líquido |



A glicose, a água e o etanol mantêm seus papéis, e o glicerol e os ácidos orgânicos ficam na parte NRTL. Os oligossacarídeos contam como sólidos dissolvidos para a densidade, a capacidade calorífica, a viscosidade, a condutividade térmica e a tensão superficial da solução, como as impurezas da cana, e nunca cristalizam.

**Atividade da água:** quando eram escritos como glucanos nos grupos do S-UNIFAC, os oligossacarídeos ficavam ideais demais, e uma cadeia DP10 levava a atividade da água para acima de 1. Por isso cada um recebe um termo de Margules com a água, $g/RT = x_w x_s (A_{21} x_w + A_{12} x_s)$, com uma constante $A_{12} = A_{21} = -4.4679$ ajustada aos 25 pontos de maltose de Jamehbozorg e Sadeghi \[4\] (298 a 308 K, até 1.8 mol/kg). A maltotriose e as dextrinas usam 1.5 e 5 vezes a constante da maltose, porque a hidratação de uma cadeia cresce com o seu comprimento. As fontes abertas não fornecem atividades da água para essas duas, por isso elas ficam a verificar.

**Levedura:** os componentes de biomassa de levedura (números CAS que começam com *BIO-*) são sólidos insolúveis, por isso a levedura do vinho, de cana ou de milho, fica na fase sólida. Os casos de cana das versões anteriores dão o mesmo etanol com essa mudança.







| Verificação | Pacote | Referência |
|:---|:---|:---|
| Atividade da água da maltose, desvio médio e maior desvio | e 0.0013 | Jamehbozorg e Sadeghi \[4\] |
| Ponto de ebulição de um vinho com 14 % de etanol e 4.3 % de sólidos dissolvidos | K acima do de água e etanol |  |
| Densidade de soluções de dextrina a 7 e 26 % a 25 °C | dentro de 3 % | vinhaça fina e xarope \[21\] |



Quando uma corrente contém componentes de milho, o pacote escreve as propriedades de corrente *Corn: ...* após cada cálculo (sólidos totais e em suspensão, umidade, amido, proteína bruta e óleo em base seca, etanol em g/L e em % em volume, glicose, glicerol e o equivalente de dextrose), para que ajustes, especificações e a planilha possam lê-las. Um fluxograma de cana não recebe essas propriedades.

