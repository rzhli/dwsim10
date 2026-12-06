# Decantador de Lama e Trem de Lavadores de Lama

O **Decantador de Lama** (*Mud Settler*) divide uma suspensão em um overflow com um teor de sólidos definido (g/L) e um underflow com um teor de sólidos definido (%), com o mesmo licor em ambos. Ele também serve como filtro de hidrato. O **Trem de Lavadores de Lama** (*Mud Washer Train*) é um trem de decantação em contracorrente com uma eficiência de mistura por lavador. Ele resolve todos os lavadores juntos e grava as saídas na temperatura adiabática.

Com lavadores ideais, a soda que fica com a lama é igual ao resultado da lavagem em contracorrente $(R-1)/(R^{N+1}-1)$, com $R$ a razão de lavagem, até 1e-12. Com o digestor do caso do oeste do Pará e seis lavadores a 2.8 t de água de lavagem por t de lama \[14\], o fator de lama é 1.36 t/t, dentro da faixa de 0.7 a 2 t/t do IAI \[15\], e os lavadores recuperam 98.9 % da soda solúvel. A reversão (gibbsita que precipita sobre a lama nos lavadores) não é modelada; em vez disso, os blocos informam a supersaturação.

